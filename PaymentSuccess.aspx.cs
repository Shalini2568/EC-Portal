using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ecportal
{
    public partial class PaymentSuccess : System.Web.UI.Page
    {
   
 protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["OnlinePayment_TxnId"] != null)
                {
                    litTxnId.Text = Session["OnlinePayment_TxnId"].ToString();
                    litAmount.Text = Session["OnlinePayment_Amount"]?.ToString() ?? "0.00";
                    litPaymentId.Text = Session["OnlinePayment_EasepayId"]?.ToString() ?? "N/A";
                    litDate.Text = DateTime.Now.ToString("dd MMM yyyy  HH:mm tt");
                }
                else
                {
                    litTxnId.Text = Request.QueryString["txnid"] ?? "N/A";
                    litAmount.Text = Request.QueryString["amount"] ?? "0.00";
                    litPaymentId.Text = Request.QueryString["easepayid"] ?? "N/A";
                    litDate.Text = DateTime.Now.ToString("dd MMM yyyy  HH:mm tt");
                }

                if (Session["OnlinePayment_CPID"] != null)
                {
                    lnkBack.NavigateUrl = "Payment.aspx?cpid=" + Session["OnlinePayment_CPID"].ToString();
                }

                // Wire up receipt download links
                bool hasAnyReceipt = false;

                string waterPath = Session["OnlinePayment_WaterReceiptPath"]?.ToString();
                if (!string.IsNullOrEmpty(waterPath))
                {
                    // Create a handler URL to stream the file (use inline download handler)
                    lnkWaterReceipt.NavigateUrl = "~/DownloadReceipt.ashx?path=" + HttpUtility.UrlEncode(waterPath);
                    lnkWaterReceipt.Visible = true;
                    hasAnyReceipt = true;
                }

                string cmoPath = Session["OnlinePayment_CMOReceiptPath"]?.ToString();
                if (!string.IsNullOrEmpty(cmoPath))
                {
                    lnkCMOReceipt.NavigateUrl = "~/DownloadReceipt.ashx?path=" + HttpUtility.UrlEncode(cmoPath);
                    lnkCMOReceipt.Visible = true;
                    hasAnyReceipt = true;
                }

                pnlReceipts.Visible = hasAnyReceipt;
            }
        }
    }
}
