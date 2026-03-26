using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Web;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using PdfSharp.Fonts;
using PdfSharp.Pdf;

namespace ecportal
{
    /// <summary>
    /// Summary description for PaymentInvoice
    /// </summary>
    public class PaymentInvoice : IHttpHandler
    {

       
            
        
            private static string connectionString = ConfigurationManager.ConnectionStrings["PMSConnection"].ConnectionString;

            // Custom Font Resolver for PDFSharp - Using direct font files from Static/Font
            public class CustomFontResolver : IFontResolver
            {
                public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
                {
                    string lowerName = familyName.ToLower();
                    string fontFileName = "arial.ttf";

                    if (lowerName.Contains("arial"))
                    {
                        if (isBold && isItalic) fontFileName = "arialbi.ttf";
                        else if (isBold) fontFileName = "arialbd.ttf";
                        else if (isItalic) fontFileName = "ariali.ttf";
                        else fontFileName = "arial.ttf";
                    }
                    else if (lowerName.Contains("times"))
                    {
                        if (isBold && isItalic) fontFileName = "TIMESBI.TTF";
                        else if (isBold) fontFileName = "TIMESBD.TTF";
                        else if (isItalic) fontFileName = "TIMESI.TTF";
                        else fontFileName = "TIMES.TTF";
                    }

                    return new FontResolverInfo(fontFileName);
                }

                public byte[] GetFont(string faceName)
                {
                    try
                    {
                        // Direct path from current application context
                        string fontPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Static", "Font", faceName);
                        if (File.Exists(fontPath))
                        {
                            return File.ReadAllBytes(fontPath);
                        }

                        // Fallback using Server.MapPath if context is available
                        if (HttpContext.Current != null)
                        {
                            string fallbackPath = HttpContext.Current.Server.MapPath("~/Static/Font/" + faceName);
                            if (File.Exists(fallbackPath))
                            {
                                return File.ReadAllBytes(fallbackPath);
                            }
                        }
                    }
                    catch { }
                    return null;
                }
            }

            public void ProcessRequest(HttpContext context)
            {
                string cpIdStr = context.Request.QueryString["cpId"];
                string paymentIdStr = context.Request.QueryString["paymentId"];
                string category = context.Request.QueryString["category"];

                if (int.TryParse(cpIdStr, out int cpId) && int.TryParse(paymentIdStr, out int paymentId) && !string.IsNullOrEmpty(category))
                {
                    try
                    {
                        string filePath = GenerateAndSaveReceipt(cpId, paymentId, category);
                        context.Response.ContentType = "application/pdf";
                        context.Response.WriteFile(filePath);
                    }
                    catch (Exception ex)
                    {
                        context.Response.ContentType = "text/plain";
                        context.Response.Write("Error: " + ex.Message);
                    }
                }
                else
                {
                    context.Response.ContentType = "text/plain";
                    context.Response.Write("Invalid parameters.");
                }
            }

            public static string GenerateAndSaveReceipt(int cpId, int paymentId, string category)
            {
                // Setup Font Resolver if not already set
                if (GlobalFontSettings.FontResolver == null || !(GlobalFontSettings.FontResolver is CustomFontResolver))
                {
                    GlobalFontSettings.FontResolver = new CustomFontResolver();
                }

                DataTable dtPayment = GetPaymentDetails(paymentId, category);
                if (dtPayment.Rows.Count == 0) throw new Exception("Payment details not found.");

                DataTable dtCustomer = GetCustomerDetails(cpId);
                if (dtCustomer.Rows.Count == 0) throw new Exception("Customer details not found.");

                DataRow payment = dtPayment.Rows[0];
                DataRow customer = dtCustomer.Rows[0];

                DateTime tranDate = Convert.ToDateTime(payment["tranDate"]);
                string monthName = tranDate.ToString("MMM");
                int year = tranDate.Year;

                // Folder and File Name logic
                string chkNo = payment["chequeNo"]?.ToString() ?? "";
                bool isOnline = chkNo.StartsWith("WP-");

                string baseDir = isOnline ? @"\\10.4.1.18\Invoices" : @"\\10.20.1.17\cmdata\CM&Wtr_Payment";
                string categoryFolder = "";

                if (isOnline)
                {
                    categoryFolder = (category == "City Maintenance" || category == "NDC") ? "CM Payment Reciept" : "Water Payment Recipts";
                }
                else
                {
                    if (category == "City Maintenance") categoryFolder = "CMO_Payment";
                    else if (category == "NDC") categoryFolder = "NDC_Payment";
                    else categoryFolder = "Water_Payment";
                }

                // Month and Year Folder Rule
                string fullFolderPath = "";
                if (isOnline)
                {
                    string monthYearFolder = tranDate.ToString("MMM-yyyy");
                    fullFolderPath = Path.Combine(baseDir, categoryFolder, monthYearFolder);
                }
                else
                {
                    // Manual payments stay in the top category folder (Simple as it is)
                    fullFolderPath = Path.Combine(baseDir, categoryFolder);
                }

                if (!Directory.Exists(fullFolderPath)) Directory.CreateDirectory(fullFolderPath);

                string fileCategoryCode = "";
                if (category == "City Maintenance") fileCategoryCode = "Cmo";
                else if (category == "NDC") fileCategoryCode = "Ndc";
                else fileCategoryCode = "Wtr";

                string fileName = $"{cpId}_{paymentId}_{monthName.ToLower()}_{year}_Receipt_for_{fileCategoryCode}.pdf";
                string fullFilePath = Path.Combine(fullFolderPath, fileName);

                // Create PDF
                PdfDocument document = new PdfDocument();
                PdfPage page = document.AddPage();
                page.Width = XUnit.FromInch(8.5);
                page.Height = XUnit.FromInch(11);
                XGraphics gfx = XGraphics.FromPdfPage(page);

                XFont fontTitle = new XFont("Arial", 14, XFontStyleEx.Bold);
                XFont fontBold10 = new XFont("Arial", 10, XFontStyleEx.Bold);
                XFont fontNormal9 = new XFont("Arial", 9, XFontStyleEx.Regular);
                XFont fontBold9 = new XFont("Arial", 9, XFontStyleEx.Bold);
                XFont fontSmall8 = new XFont("Arial", 8, XFontStyleEx.Regular);
                XFont fontBoldSmall8 = new XFont("Arial", 8, XFontStyleEx.Bold);

                double yPos = 20;
                double leftMargin = 50;
                double rightMargin = page.Width.Point - 50;
                double pageWidth = page.Width.Point;

                // 1. Logo
                string logoPath = HttpContext.Current.Server.MapPath("~/Static/images/Aamby logo.png");
                if (File.Exists(logoPath))
                {
                    XImage logo = XImage.FromFile(logoPath);
                    double logoWidth = 100;
                    double logoHeight = 35;
                    gfx.DrawImage(logo, (pageWidth - logoWidth) / 2, yPos, logoWidth, logoHeight);
                    yPos += logoHeight + 5;
                }

                // 2. Receipt Header
                gfx.DrawString("Receipt", fontTitle, XBrushes.Black, new XRect(0, yPos, pageWidth, 20), XStringFormats.TopCenter);
                gfx.DrawLine(XPens.Black, (pageWidth / 2) - 30, yPos + 18, (pageWidth / 2) + 30, yPos + 18);
                yPos += 30;

                // 3. Date and Receipt No (Right aligned)
                string displayDate = Convert.ToDateTime(payment["chequeDate"]).ToString("dd MMM yyyy");
                gfx.DrawString("DATE: " + displayDate, fontBold9, XBrushes.Black, new XRect(leftMargin, yPos, rightMargin - leftMargin, 15), XStringFormats.TopRight);
                yPos += 15;
                gfx.DrawString(paymentId.ToString(), fontBold9, XBrushes.Black, new XRect(leftMargin, yPos, rightMargin - leftMargin, 15), XStringFormats.TopRight);
                yPos += 20;

                // 4. "To" Section
                gfx.DrawString("To", fontBold9, XBrushes.Black, leftMargin, yPos);
                yPos += 15;
                gfx.DrawString(customer["CustomerName"].ToString().ToLower(), fontBold9, XBrushes.Black, leftMargin, yPos);
                yPos += 12;

                if (!string.IsNullOrEmpty(customer["PermanentAddressLine1"]?.ToString()))
                {
                    gfx.DrawString(customer["PermanentAddressLine1"].ToString().ToLower() + " ,", fontNormal9, XBrushes.Black, leftMargin, yPos);
                    yPos += 12;
                }
                if (!string.IsNullOrEmpty(customer["PermanentAddressLine2"]?.ToString()))
                {
                    gfx.DrawString(customer["PermanentAddressLine2"].ToString().ToLower(), fontNormal9, XBrushes.Black, leftMargin, yPos);
                    yPos += 12;
                }

                string cityPin = "";
                if (!string.IsNullOrEmpty(customer["CityName"]?.ToString())) cityPin += customer["CityName"].ToString().ToLower();
                if (!string.IsNullOrEmpty(customer["PermanentPinCode"]?.ToString())) cityPin += ", pin-" + customer["PermanentPinCode"].ToString();

                if (!string.IsNullOrEmpty(cityPin))
                {
                    gfx.DrawString(cityPin, fontNormal9, XBrushes.Black, leftMargin, yPos);
                    yPos += 12;
                }

                gfx.DrawString("Villa / Plot No " + customer["PlotNo"].ToString() + " at Aamby Valley City", fontBold9, XBrushes.Black, leftMargin, yPos);
                yPos += 12;
                gfx.DrawString("GSTIN is " + (customer["GSTIN"] != DBNull.Value ? customer["GSTIN"].ToString() : ""), fontBold9, XBrushes.Black, leftMargin, yPos);
                yPos += 12;

                // Dotted Separator line
                yPos += 5;
                DrawDottedLine(gfx, leftMargin, yPos, rightMargin);
                yPos += 15;

                // 5. Amount in Words
                decimal amount = Convert.ToDecimal(payment["chequeAmount"]);
                string amountWords = NumberToWords((int)amount);
                gfx.DrawString($"Rs. {amount:0}( In words:- {amountWords} Only)", fontBold9, XBrushes.Black, leftMargin, yPos);
                yPos += 15;

                string adjustmentCategory = category;
                if (category == "City Maintenance") adjustmentCategory = "City Maintenance";
                else if (category == "NDC") adjustmentCategory = "Non-Development Charges (NDC)";
                else adjustmentCategory = "Water";

                gfx.DrawString($"Towards payment adjusted against {adjustmentCategory} billing for plot no: [{customer["PlotNo"]}].", fontNormal9, XBrushes.Black, leftMargin, yPos);
                yPos += 40;

                // 6. Table Header
                gfx.DrawString("The cheque details are as under:-", fontBold10, XBrushes.Black, leftMargin, yPos);
                gfx.DrawLine(XPens.Black, leftMargin, yPos + 2, leftMargin + 160, yPos + 2);
                yPos += 10;

                // 7. Details Table
                double tableWidth = rightMargin - leftMargin;
                double[] colWidths = { tableWidth * 0.08, tableWidth * 0.38, tableWidth * 0.25, tableWidth * 0.17, tableWidth * 0.12 };
                string[] headers = { "Sr. No", "Chq / DD No / Inward Remittance No", "Chq / DD No / Inward Remittance Date", "Bank Name", "Amount" };

                // Draw Header
                double xPos = leftMargin;
                double headerHeight = 30;
                for (int i = 0; i < headers.Length; i++)
                {
                    XRect cellRect = new XRect(xPos, yPos, colWidths[i], headerHeight);
                    gfx.DrawRectangle(XPens.Black, cellRect);
                    DrawWrappedText(gfx, headers[i], fontBoldSmall8, XBrushes.Black, cellRect);
                    xPos += colWidths[i];
                }
                yPos += headerHeight;

                // Draw One Data Row
                xPos = leftMargin;
                double rowHeight = 35;
                string bankName = payment["bankName"] != DBNull.Value ? payment["bankName"].ToString().ToLower() : "";
                string[] rowData = {
                "1",
                payment["chequeNo"].ToString(),
                Convert.ToDateTime(payment["chequeDate"]).ToString("dd MMM yyyy"),
                    bankName,
                    amount.ToString("0")
                };

                for (int i = 0; i < rowData.Length; i++)
                {
                    XRect cellRect = new XRect(xPos, yPos, colWidths[i], rowHeight);
                    gfx.DrawRectangle(XPens.Black, cellRect);

                    // Add top padding for wrapped text to look vertically balanced
                    XRect textRect = new XRect(cellRect.X + 2, cellRect.Y + 5, cellRect.Width - 4, cellRect.Height - 5);
                    DrawWrappedText(gfx, rowData[i], fontSmall8, XBrushes.Black, textRect);

                    xPos += colWidths[i];
                }
                yPos += rowHeight + 30;

                // 8. PS and Note
                gfx.DrawString("P.S.: - This receipt is issued subject to encashment / realisation of cheque(s).", fontBoldSmall8, XBrushes.Black, leftMargin, yPos);
                yPos += 15;
                gfx.DrawString("NOTE: This is a System Generated Receipt, No Signature Required.", fontBoldSmall8, XBrushes.Black, leftMargin, yPos);
                yPos += 40;

                // 9. Footer
                DrawFooter(gfx, yPos, leftMargin, rightMargin, fontSmall8, fontBoldSmall8);

                document.Save(fullFilePath);
                document.Close();
                return fullFilePath;
            }

            private static void DrawDottedLine(XGraphics gfx, double xStart, double y, double xEnd)
            {
                XPen pen = new XPen(XColors.Black, 1);
                pen.DashStyle = XDashStyle.Dash;
                gfx.DrawLine(pen, xStart, y, xEnd, y);
            }

            private static void DrawWrappedText(XGraphics gfx, string text, XFont font, XBrush brush, XRect rect)
            {
                XTextFormatter tf = new XTextFormatter(gfx);
                tf.Alignment = XParagraphAlignment.Center;
                tf.DrawString(text, font, brush, rect);
            }

            private static void DrawFooter(XGraphics gfx, double yPos, double leftMargin, double rightMargin, XFont fontSmall, XFont fontBold)
            {
                double pageWidth = rightMargin - leftMargin;
                double currentY = yPos;

                string line1 = "Registered Office: Hotel Sahara Star, Opp. Domestic Airport, Vile Parle (East), Mumbai - 400099.Phone: 022-3989 5000 Fax: 022-3980 7077";
                string line2 = "Project Office: Aamby Valley City, Site Office Complex, Post - Ambavane, District - Pune, Lonavala 410401, (Maharashtra), India.";
                string line3 = "Tel: +91-20-2296 5111  Fax: 020-2296 5038. Website: www.aambyvalleycity.com";

                gfx.DrawString(line1, fontBold, XBrushes.Black, new XRect(leftMargin, currentY, pageWidth, 10), XStringFormats.TopCenter);
                currentY += 10;
                gfx.DrawString(line2, fontBold, XBrushes.Black, new XRect(leftMargin, currentY, pageWidth, 10), XStringFormats.TopCenter);
                currentY += 10;
                gfx.DrawString(line3, fontBold, XBrushes.Black, new XRect(leftMargin, currentY, pageWidth, 10), XStringFormats.TopCenter);
            }

            private static DataTable GetPaymentDetails(int paymentId, string category)
            {
                string tableName = "";
                if (category == "City Maintenance") tableName = "CMO_CMPayment";
                else if (category == "NDC") tableName = "CMO_NDCPayment";
                else tableName = "CMO_Water_Payment";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = $"SELECT * FROM {tableName} WHERE paymentId = @paymentId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@paymentId", paymentId);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }

            private static DataTable GetCustomerDetails(int cpId)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"SELECT t1.*, cm.PermanentAddressLine1, cm.PermanentAddressLine2, cm.PermanentPinCode, cm.GSTIN, t2.CityName 
                               FROM CP_tblPlotCustomerAssignment t1
                               INNER JOIN CP_CustomerMaster cm ON t1.CustomerId = cm.CustomerId
                               LEFT JOIN CP_CityMaster t2 ON cm.PermanentCityId = t2.CityID
                               WHERE t1.CPID = @cpId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@cpId", cpId);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }

            public static string NumberToWords(int number)
            {
                if (number == 0) return "Zero";
                if (number < 0) return "Minus " + NumberToWords(Math.Abs(number));

                string words = "";

                if ((number / 10000000) > 0)
                {
                    words += NumberToWords(number / 10000000) + " Crore ";
                    number %= 10000000;
                }

                if ((number / 100000) > 0)
                {
                    words += NumberToWords(number / 100000) + " Lakh ";
                    number %= 100000;
                }

                if ((number / 1000) > 0)
                {
                    words += NumberToWords(number / 1000) + " Thousand ";
                    number %= 1000;
                }

                if ((number / 100) > 0)
                {
                    words += NumberToWords(number / 100) + " Hundred ";
                    number %= 100;
                }

                if (number > 0)
                {
                    var unitsMap = new[] { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
                    var tensMap = new[] { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

                    if (number < 20)
                        words += unitsMap[number];
                    else
                    {
                        words += tensMap[number / 10];
                        if ((number % 10) > 0) words += " " + unitsMap[number % 10];
                    }
                }

                return words.Trim();
            }

            public bool IsReusable => false;
        }
    }