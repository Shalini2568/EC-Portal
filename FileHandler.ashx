<%@ WebHandler Language="C#" Class="ecportal.FileHandler" %>

using System;
using System.Web;
using System.IO;

namespace ecportal
{
    public class FileHandler : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            context.Response.Clear();

            try 
            {
                string fileName = context.Request.QueryString["file"];
                string folder = context.Request.QueryString["folder"];
                string type = context.Request.QueryString["type"]?.ToLower() ?? "city";
                bool isDownload = context.Request.QueryString["download"] == "1";

                if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folder))
                {
                    ShowError(context, 400, "Missing Parameters", "File or folder name was not provided.");
                    return;
                }

                // Sanitize filename and folder to prevent directory traversal
                fileName = Path.GetFileName(fileName);
                folder = Path.GetFileName(folder); // Limit folder to a single level for safety

                string configKey = "InvoiceBasePath";
                string defaultPath = @"\\10.20.1.17\cmdata\CM Inoices\";

                if (type == "water")
                {
                    configKey = "WaterInvoiceBasePath";
                    defaultPath = @"\\10.20.1.17\cmdata\Water Invoices\";
                }
                else if (type == "water_receipt")
                {
                    configKey = "WaterReceiptBasePath";
                    defaultPath = @"\\10.20.1.17\cmdata\CM&Wtr_Payment\Water_Payment\";
                }
                else if (type == "cm_receipt")
                {
                    configKey = "CMReceiptBasePath";
                    defaultPath = @"\\10.20.1.17\cmdata\CM&Wtr_Payment\CMO_Payment\";
                }
                else if (type == "ndc")
                {
                    configKey = "NDCBasePath";
                    defaultPath = @"\\10.20.1.17\cmdata\NDC Invoices\";
                }
                else if (type == "nominee")
                {
                    configKey = "NomineePhotoBasePath";
                    defaultPath = @"\\10.4.1.18\Nominees\";
                }

                string baseNetworkPath = System.Configuration.ConfigurationManager.AppSettings[configKey] ?? defaultPath;
                
                // Construct the full path
                string fullPath = (folder == "." || string.IsNullOrEmpty(folder)) 
                    ? Path.Combine(baseNetworkPath, fileName)
                    : Path.Combine(baseNetworkPath, folder, fileName);

                // Flexible lookup for nominee photos (fallback to common extensions)
                if (!File.Exists(fullPath) && type == "nominee")
                {
                    string[] extensions = { ".jpg", ".jpeg", ".png" };
                    foreach (string ext in extensions)
                    {
                        string testPath = fullPath + ext;
                        if (File.Exists(testPath))
                        {
                            fullPath = testPath;
                            fileName = fileName + ext; // Update filename for GetContentType
                            break;
                        }
                    }
                }

                if (File.Exists(fullPath))
                {
                    FileInfo fileInfo = new FileInfo(fullPath);
                    context.Response.ContentType = GetContentType(fileName);
                    
                    string disposition = isDownload ? "attachment" : "inline";
                    context.Response.AddHeader("Content-Disposition", disposition + "; filename=\"" + fileName + "\"");
                    context.Response.AddHeader("Content-Length", fileInfo.Length.ToString());
                    
                    // TransmitFile is more efficient for large files and UNC paths
                    context.Response.TransmitFile(fullPath);
                    context.Response.Flush();
                    context.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    string details = "Type: " + type + "\n" +
                                     "Folder: " + folder + "\n" +
                                     "File: " + fileName + "\n" +
                                     "Config Key: " + configKey + "\n" +
                                     "Constructed Path: " + fullPath;
                    ShowError(context, 404, "File Not Found", details);
                }
            }
            catch (Exception ex)
            {
                ShowError(context, 500, "Server Error", ex.Message + "\n\nStack: " + ex.StackTrace);
            }
        }

        private void ShowError(HttpContext context, int statusCode, string title, string message)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "text/plain";
            context.Response.Write("--- " + title + " ---\n\n");
            context.Response.Write(message);
            context.Response.Write("\n\nTip: If you see 'Access Denied', ensure the IIS AppPool user has 'Read' permissions to: " + 
                (context.Request.QueryString["type"] == "water" ? @"\\10.20.1.17\cmdata\Water Invoices\" : @"\\10.20.1.17\cmdata\CM Inoices\"));
        }

        private string GetContentType(string fileName)
        {
            string ext = Path.GetExtension(fileName).ToLower();
            switch (ext)
            {
                case ".pdf": return "application/pdf";
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                case ".png": return "image/png";
                default: return "application/octet-stream";
            }
        }

        public bool IsReusable => false;
    }
}
