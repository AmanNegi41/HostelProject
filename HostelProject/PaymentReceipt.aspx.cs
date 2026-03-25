using System;
using System.Data;
using System.Globalization;
using System.Linq;


public partial class PaymentReceipt : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["temp"] != null && Request.QueryString["date"] != null && Request.QueryString["Type"] != null)
            {
                binddata();
                lbldate.Text = dl.GetIndianDate().ToString("dd/MM/yyyy");
            }
        }
    }

    private void binddata()
    {
        try
        {
            string dtcurrent = "";
            try
            {
                dtcurrent = Convert.ToDateTime(DateTime.ParseExact(Request.QueryString["date"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture)).ToString("yyyy-MM-dd");
            }
            catch { }
            DataSet ds = new DataSet();
            ds = dl.getreceiptdetail(Request.QueryString["temp"], Request.QueryString["Type"].ToString() + " Receipt", dtcurrent);
            if (ds.Tables[0].Rows.Count > 0 && ds.Tables[1].Rows.Count > 0)
            {
                lblpaymentof.Text = ds.Tables[0].Rows[0]["TowardPayment"].ToString();
                lblproperty.Text = ds.Tables[0].Rows[0]["PropertyName"].ToString();
                lblreceiptno.Text = ds.Tables[1].Rows[0]["InvoiceNo"].ToString();
                lblreceivedby.Text = ds.Tables[1].Rows[0]["Username"].ToString();
                lblreceivedfrom.Text = ds.Tables[0].Rows[0]["Name"].ToString();
                if (Request.QueryString["Type"].ToString() + " Receipt" == "Rent Receipt")
                {
                    lblrentperiod.Text = ds.Tables[1].Rows[0]["Rentdesc"].ToString() + ds.Tables[1].Rows[0]["pmtmode"].ToString();
                    trrent.Style.Add("display", "block");
                }
                else
                {
                    trrent.Style.Add("display", "none");
                    lblrentperiod.Text = "";
                }

                if (!string.IsNullOrEmpty(ds.Tables[1].Rows[0]["Description"].ToString()))
                {
                    lblchequeno.Text = ds.Tables[1].Rows[0]["Description"].ToString();
                }
                else lblchequeno.Text = "&nbsp;&nbsp;- ";
                try
                {
                    int value = 0;
                    if ((ds.Tables[1].Rows[0]["Amount"].ToString().Contains('.')))
                    {
                        string[] str = ds.Tables[1].Rows[0]["Amount"].ToString().Split('.');
                        string amt1 = ConvertNumbertoWords(Convert.ToInt64(str[0]));
                        string amt2 = ConvertNumbertoWords(Convert.ToInt64(str[1]));
                        lblamount.Text = amt1 + " & " + amt2 + " PAISE ONLY";
                    }
                    else
                    {
                        value = (int)Convert.ToDecimal(ds.Tables[1].Rows[0]["Amount"].ToString());
                        lblamount.Text = ConvertNumbertoWords(value) + " ONLY";
                    }
                }
                catch { }
            }
        }
        catch { }
    }
    public string ConvertNumbertoWords(long number)
    {
        if (number == 0) return "ZERO";
        if (number < 0) return "minus " + ConvertNumbertoWords(Math.Abs(number));
        string words = "";
        if ((number / 100000) > 0)
        {
            words += ConvertNumbertoWords(number / 100000) + " LAKES ";
            number %= 100000;
        }
        if ((number / 1000) > 0)
        {
            words += ConvertNumbertoWords(number / 1000) + " THOUSAND ";
            number %= 1000;
        }
        if ((number / 100) > 0)
        {
            words += ConvertNumbertoWords(number / 100) + " HUNDRED ";
            number %= 100;
        }
        //if ((number / 10) > 0)  
        //{  
        // words += ConvertNumbertoWords(number / 10) + " RUPEES ";  
        // number %= 10;  
        //}  
        if (number > 0)
        {
            if (words != "") words += " ";
            var unitsMap = new[]
        {
            "ZERO", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN", "TWELVE", "THIRTEEN", "FOURTEEN", "FIFTEEN", "SIXTEEN", "SEVENTEEN", "EIGHTEEN", "NINETEEN"
        };
            var tensMap = new[]
        {
            "ZERO", "TEN", "TWENTY", "THIRTY", "FORTY", "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY"
        };
            if (number < 20) words += unitsMap[number];
            else
            {
                words += tensMap[number / 10];
                if ((number % 10) > 0) words += " " + unitsMap[number % 10];
            }
        }
        return words;
    }
}