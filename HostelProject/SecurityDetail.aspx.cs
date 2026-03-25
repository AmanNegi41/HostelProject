using System;
using System.Data;
using System.Globalization;
using System.Web.UI;

public partial class SecurityDetail : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            LotNo();
            DateTime dtcurrent = new DateTime();
            dtcurrent = dl.GetIndianDate();
            txtuserpaidondate.Text = dtcurrent.ToString("dd/MM/yyyy");
            montlyamount();
        }
    }
    public void LotNo()
    {
        try
        {
            string lotNo = "1";
            DataTable dt = new DataTable();
            dt = dl.GetPaymentinvoiceNo();
            if (dt.Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(dt.Rows[0][0].ToString()))
                {
                    string str = dt.Rows[0][0].ToString();
                    lotNo = (Convert.ToInt32(str) + 1).ToString();
                }
            }
            txtinvoiceno.Text = lotNo.ToString();
        }
        catch
        { }
    }
    protected void btnpaymentsubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                if (!String.IsNullOrEmpty(txtuserpaidondate.Text))
                {
                    decimal payrent = 0, balance = 0, discount = 0, totalrent = 0;
                    string paymentby = "";
                    DateTime dtpaidon = dl.GetIndianDate();
                    try
                    {
                        dtpaidon = DateTime.ParseExact(txtuserpaidondate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        if (!String.IsNullOrEmpty(txtuserrentpayamount.Text))
                        {
                            payrent = Convert.ToDecimal(txtuserrentpayamount.Text);
                        }
                        if (!String.IsNullOrEmpty(txtbalance.Text))
                        {
                            balance = Convert.ToDecimal(txtbalance.Text);
                        }

                        if (!String.IsNullOrEmpty(txttotalamount.Text))
                        {
                            totalrent = Convert.ToDecimal(txttotalamount.Text);
                        }
                        if (Request.Cookies["AdminID"] != null)
                        {
                            paymentby = Request.Cookies["AdminID"].Value;
                        }
                    }
                    catch { }
                    int inserted = dl.insertuserdeposit(payrent, balance, dtpaidon, Request.QueryString["ID"], ddlpaymentmode.SelectedItem.Text, ddlpayment.SelectedItem.Text, txtdescription.Text, discount, "Credit", txtinvoiceno.Text, "Receipt", paymentby);
                    if (inserted > 0)
                    {
                        LotNo();
                        montlyamount();
                        ddlpayment.SelectedIndex = 0;
                        txtuserrentpayamount.Text = "";
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Payment Successful!')", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Payment Not Successfull !');", true);
                    }
                }
            }
        }
        catch { }
    }

    protected void ddlpaymentmode_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlpaymentmode.SelectedItem.Text == "Account")
        {
            ddlpayment.Enabled = true;
        }
        else
        {
            ddlpayment.SelectedIndex = -1;
            ddlpayment.Enabled = false;
        }
    }

    protected void txtuserrentpayamount_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(txtuserrentpayamount.Text))
            {
                txtbalance.Text = (Convert.ToDecimal(ViewState["TotalRent"].ToString()) - Convert.ToDecimal(txtuserrentpayamount.Text)).ToString();
            }
            else
            {
                if (ViewState["TotalRent"] != null)
                {
                    txtbalance.Text = ViewState["TotalRent"].ToString();
                }
            }
        }
        catch { }
    }
    private void montlyamount()
    {
        DateTime dtentry = new DateTime();
        dtentry = dl.GetIndianDate();
        try
        {
            DataTable dt = new DataTable();
            dt = dl.getdepositamount(Request.QueryString["ID"].ToString());
            if (dt.Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(dt.Rows[0]["TenantName"].ToString()))
                {
                    txtusername.Text = dt.Rows[0]["TenantName"].ToString();
                }
                if (!String.IsNullOrEmpty(dt.Rows[0]["PhoneNo1"].ToString()))
                {
                    txtusermobile.Text = dt.Rows[0]["PhoneNo1"].ToString();
                }

                if (!String.IsNullOrEmpty(dt.Rows[0]["pmtdate"].ToString()))
                {
                    txtuserlastpaymentdate.Text = dt.Rows[0]["pmtdate"].ToString();
                }
                if (!String.IsNullOrEmpty(dt.Rows[0]["Balance"].ToString()))
                {
                    if (Convert.ToDecimal(dt.Rows[0]["Balance"].ToString()) != 0)
                    {
                        txtbalance.Text = dt.Rows[0]["Balance"].ToString();
                        txttotalamount.Text = txtbalance.Text;
                        ViewState["TotalRent"] = dt.Rows[0]["Balance"].ToString();
                    }
                    else if (dt.Rows[0]["Balance"].ToString() == "0.00")
                    {
                        txtbalance.Text = dt.Rows[0]["Balance"].ToString();
                        txttotalamount.Text = txtbalance.Text;
                    }
                    else
                    {
                        txtbalance.Text = dt.Rows[0]["Balance"].ToString();
                    }
                }
                else
                {
                    txtbalance.Text = "0";
                }
                if (!String.IsNullOrEmpty(dt.Rows[0]["PaidRent"].ToString()))
                {
                    txtuserdepositpaid.Text = dt.Rows[0]["PaidRent"].ToString();
                    ViewState["RentPaid"] = dt.Rows[0]["PaidRent"].ToString();
                }
                else
                {
                    txtuserdepositpaid.Text = "0";
                }
                if (!String.IsNullOrEmpty(dt.Rows[0]["SecurityDeposit"].ToString()))
                {
                    txtuseragreeddeposit.Text = dt.Rows[0]["SecurityDeposit"].ToString();
                }
                else
                {
                    txtuseragreeddeposit.Text = "0";
                }
            }
        }
        catch { }
    }
}