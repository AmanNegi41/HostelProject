using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
//using MLM.App_Code;

public partial class PaymentDetail : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected string PreviousBalance = "0", month = "0", year = "0";
    protected void Page_Load(object sender, EventArgs e)
    {
        txtyear.Text = DateTime.Now.Year.ToString();
        year = txtyear.Text;
        if (!Page.IsPostBack)
        {
            LotNo();
            DateTime dtcurrent = new DateTime();
            dtcurrent = dl.GetIndianDate();
            txtuserpaidondate.Text = dtcurrent.ToString("dd/MM/yyyy");
            txtduedate.Text = dtcurrent.ToString("dd/MM/yyyy");
            ddlmonth.SelectedValue = dtcurrent.Month.ToString();
            month = ddlmonth.SelectedValue;
            montlyamount();
            ddlmonth_SelectedIndexChanged(sender, e);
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
                    decimal payrent = 0, balance = 0, discount = 0, totalrent = 0, prevbalance = 0;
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
                        if (!String.IsNullOrEmpty(txtdiscount.Text))
                        {
                            discount = Convert.ToDecimal(txtdiscount.Text);
                        }
                        if (!String.IsNullOrEmpty(txttotalamount.Text))
                        {
                            totalrent = Convert.ToDecimal(txttotalamount.Text);
                        }
                        if (ViewState["PreviousBalance"].ToString() == "0")
                        {
                            prevbalance = Convert.ToDecimal(txtbalance.Text);
                        }
                        else
                        {
                            prevbalance = Convert.ToDecimal(ViewState["PreviousBalance"].ToString());
                        }
                        if (Request.Cookies["AdminID"] != null)
                        {
                            paymentby = Request.Cookies["AdminID"].Value;
                        }
                    }
                    catch { }
                    int inserted = dl.insertuserpayment(payrent, balance, dtpaidon, Request.QueryString["ID"], ddlpaymentmode.SelectedItem.Text, ddlpayment.SelectedItem.Text, txtdescription.Text, discount, "Credit", Convert.ToInt32(ddlmonth.SelectedValue), Convert.ToInt32(txtyear.Text), txtinvoiceno.Text, "Receipt", prevbalance, paymentby);
                    if (inserted > 0)
                    {
                        montlyamount();
                        ddlpaymentmode.SelectedIndex = 0;
                        LotNo();
                        string number = txtusermobile.Text;
                        HostelProject.Demo.SendSms sm = new HostelProject.Demo.SendSms();
                        string msg = "You have successfully credited amount of " + txtuserrentpayamount.Text + "  for period of " + lblduedate.Text + " .Balance amount for this month is " + txtbalance.Text + " ";
                        sm.SendSMSToClient(number, msg);
                        // ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Your Password Has Been Changed Successfully')", true);         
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
        if (ViewState["PreviousBalance"] != null)
        {
            PreviousBalance = ViewState["PreviousBalance"].ToString();
        }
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
            if (ViewState["PreviousBalance"] != null)
            {
                PreviousBalance = ViewState["PreviousBalance"].ToString();
            }
            if (!string.IsNullOrEmpty(txtuserrentpayamount.Text))
            {
                txtbalance.Text = (Convert.ToDecimal(ViewState["TotalRent"].ToString()) - Convert.ToDecimal(txtuserrentpayamount.Text)).ToString();
            }
        }
        catch { }
    }

    protected void ddlmonth_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            month = ddlmonth.SelectedValue;
            montlyamount();
            //getlatecharge();
        }
        catch { }
    }

    private void montlyamount()
    {
        DateTime dtentry = new DateTime();
        dtentry = dl.GetIndianDate();
        int inserted = 0;
        decimal oldbalance = 0;
        try
        {
            DataTable dtbillcycle = new DataTable();
            dtbillcycle = dl.getbillingcycle(Request.QueryString["ID"].ToString());
            string rentdescription = "";
            try
            {
                if (dtbillcycle.Rows[0]["BillingCycle"].ToString() == "One to One")
                {
                    hfbillingcycle.Value = "One to One";
                    string lastdays = DateTime.DaysInMonth(Convert.ToInt32(txtyear.Text), Convert.ToInt32(ddlmonth.SelectedValue)).ToString();
                    rentdescription = "To Rent" + " (01/" + ddlmonth.SelectedValue + "/" + txtyear.Text + " to " + lastdays + "/" + ddlmonth.SelectedValue + "/" + txtyear.Text + ")";
                }
                else if (dtbillcycle.Rows[0]["BillingCycle"].ToString() == "Shifting Date 30 Days")
                {
                    hfbillingcycle.Value = "Shifting Date 30 Days";
                    DateTime dtbill = Convert.ToDateTime(DateTime.ParseExact(dtbillcycle.Rows[0]["BillingCycle"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture)).AddDays(30);
                    rentdescription = "To Rent" + " (" + dtbillcycle.Rows[0]["JoinDate"].ToString() + " to " + dtbill.ToString("dd/MM/yyyy") + ")";
                }
            }
            catch { }
            inserted = dl.insertmonthlyamount(Request.QueryString["ID"].ToString(), dtentry, Convert.ToInt32(ddlmonth.SelectedValue), Convert.ToInt32(txtyear.Text), "Debit", rentdescription, txtinvoiceno.Text, "Invoice");
        }
        catch { }
        try
        {
            DataTable dtoldbalance = new DataTable();
            dtoldbalance = dl.getoldbalance(Request.QueryString["ID"].ToString(), ddlmonth.SelectedValue, txtyear.Text);
            foreach (DataRow dr in dtoldbalance.Rows)
            {
                DataTable dtbalance = new DataTable();
                dtbalance = dl.getoldbalbymonth(Request.QueryString["ID"].ToString(), dr["Monthval"].ToString(), dr["Yearval"].ToString());
                if (dtbalance.Rows.Count > 0)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(dtbalance.Rows[0]["Balance"].ToString()))
                        {
                            oldbalance += Convert.ToDecimal(dtbalance.Rows[0]["Balance"].ToString());
                        }
                    }
                    catch { }
                }
            }
            if (!string.IsNullOrEmpty(oldbalance.ToString()))
            {
                PreviousBalance = oldbalance.ToString();
                ViewState["PreviousBalance"] = oldbalance.ToString();
            }
            DataTable dt = new DataTable();
            dt = dl.getrentamount(Request.QueryString["ID"].ToString(), ddlmonth.SelectedValue, txtyear.Text);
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
                if (!String.IsNullOrEmpty(dt.Rows[0]["AgreedRent"].ToString()))
                {
                    txtuseragreedrent.Text = dt.Rows[0]["AgreedRent"].ToString();
                }
                if (!String.IsNullOrEmpty(dt.Rows[0]["Discountval"].ToString()))
                {
                    txtdiscount.Text = dt.Rows[0]["Discountval"].ToString();
                    if (!String.IsNullOrEmpty(dt.Rows[0]["TotalRent"].ToString()))
                    {
                        txttotalamount.Text = (Convert.ToDecimal(dt.Rows[0]["TotalRent"].ToString()) - Convert.ToDecimal(dt.Rows[0]["Discountval"].ToString())).ToString();
                        ViewState["TotalRent"] = txttotalamount.Text;
                    }
                }
                else
                {
                    txtdiscount.Text = "0";
                }
                if (!String.IsNullOrEmpty(dt.Rows[0]["pmtdate"].ToString()))
                {
                    txtuserlastpaymentdate.Text = dt.Rows[0]["pmtdate"].ToString();
                }
                if (!String.IsNullOrEmpty(dt.Rows[0]["ACRent"].ToString()))
                {
                    //txtACbill.Text = dt.Rows[0]["ACRent"].ToString();
                }
                else
                {
                    //txtACbill.Text = "0";
                }
                if (!String.IsNullOrEmpty(dt.Rows[0]["Balance"].ToString()))
                {
                    if (Convert.ToDecimal(dt.Rows[0]["Balance"].ToString()) != 0)
                    {
                        txtbalance.Text = dt.Rows[0]["Balance"].ToString();
                        txttotalamount.Text = txtbalance.Text;
                        if (!String.IsNullOrEmpty(dt.Rows[0]["LateCharge"].ToString()))
                        {
                            txtlatecharge.Text = dt.Rows[0]["LateCharge"].ToString();
                        }
                        ViewState["TotalRent"] = dt.Rows[0]["Balance"].ToString();
                    }
                    else if (dt.Rows[0]["Balance"].ToString() == "0.00")
                    {
                        txtbalance.Text = dt.Rows[0]["Balance"].ToString();
                        txttotalamount.Text = txtbalance.Text;
                        txtduedate.Text = "";
                        if (!String.IsNullOrEmpty(dt.Rows[0]["LateCharge"].ToString()))
                        {
                            txtlatecharge.Text = dt.Rows[0]["LateCharge"].ToString();
                        }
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
                    txtuserrentpaid.Text = dt.Rows[0]["PaidRent"].ToString();
                    ViewState["RentPaid"] = dt.Rows[0]["PaidRent"].ToString();
                }
                else
                {
                    txtuserrentpaid.Text = "0";
                }
                if (!String.IsNullOrEmpty(dt.Rows[0]["joindate"].ToString()))
                {
                    hfjoindate.Value = dt.Rows[0]["joindate"].ToString();
                }
                else
                {
                    hfjoindate.Value = null;
                }
                if (!String.IsNullOrEmpty(dt.Rows[0]["RentDescription"].ToString()))
                {
                    lblduedate.Text = dt.Rows[0]["RentDescription"].ToString().Replace("To Rent", "");
                }
                if (!String.IsNullOrEmpty(dt.Rows[0]["DiscountPeriod"].ToString()))
                {
                    try
                    {
                        if (dt.Rows[0]["DiscountPeriod"].ToString() == "Monthly")
                        {
                            int insertdiscount = 0;
                            insertdiscount = dl.insertdiscountamount(Request.QueryString["ID"].ToString(), dtentry, Convert.ToInt32(ddlmonth.SelectedValue), Convert.ToInt32(txtyear.Text), txtinvoiceno.Text);
                        }
                    }
                    catch { }
                }
            }
        }
        catch { }

    }

    protected void txtduedate_TextChanged(object sender, EventArgs e)
    {
        if (!String.IsNullOrEmpty(txtduedate.Text))
        {
            getlatecharge();
        }
    }
    private void getlatecharge()
    {
        try
        {
            DateTime currentdate = dl.GetIndianDate(); int noofdays = 0; DateTime dtentrydate = new DateTime();
            try
            {
                dtentrydate = Convert.ToDateTime(DateTime.ParseExact(txtduedate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture));
            }
            catch { }
            if (!string.IsNullOrEmpty(hfbillingcycle.Value) && !string.IsNullOrEmpty(hfjoindate.Value))
            {
                if (hfbillingcycle.Value == "One to One")
                {
                    string monthval = "";
                    int month = currentdate.Month;
                    if (month.ToString().Length == 1)
                    {
                        monthval = "0" + month;
                    }
                    else
                    {
                        monthval = month.ToString();
                    }
                    DateTime previousdate = Convert.ToDateTime("01" + "/" + monthval + "/" + currentdate.Year.ToString());
                    TimeSpan t = dtentrydate - previousdate;
                    double NrOfDays = t.TotalDays;
                    noofdays = Convert.ToInt32(NrOfDays);
                }
                else if (hfbillingcycle.Value == "Shifting Date 30 Days")
                {
                    DateTime previousdate = Convert.ToDateTime(DateTime.ParseExact(hfjoindate.Value, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                    TimeSpan t = dtentrydate - previousdate;
                    double NrOfDays = t.TotalDays;
                    noofdays = Convert.ToInt32(NrOfDays);
                }
                DataTable dtlatepmt = new DataTable();
                dtlatepmt = dl.GetNoticeMaster();
                foreach (DataRow dr in dtlatepmt.Rows)
                {
                    try
                    {
                        if (!String.IsNullOrEmpty(dr["Reason"].ToString()))
                        {
                            string[] str = dr["Reason"].ToString().Split('-');
                            if (noofdays >= Convert.ToInt32(str[0]) && noofdays <= Convert.ToInt32(str[1]))
                            {
                                txtlatecharge.Text = dr["Charges"].ToString();
                                try
                                {
                                    txtrentaftlpsc.Text = (Convert.ToDecimal(txtlatecharge.Text) + Convert.ToDecimal(txtuseragreedrent.Text)).ToString();
                                }
                                catch { }
                                break;
                            }
                            else
                            {
                                txtlatecharge.Text = null;
                                txtrentaftlpsc.Text = null;
                            }
                        }
                    }
                    catch { }
                }
            }
            int inserted = 0;
            decimal amount = 0;
            try
            {
                amount = Convert.ToDecimal(txtlatecharge.Text);
            }
            catch { }
            inserted = dl.insertlateamount(Request.QueryString["ID"].ToString(), dtentrydate, Convert.ToInt32(ddlmonth.SelectedValue), Convert.ToInt32(txtyear.Text), "Debit", "To L.P.S.C." + " (" + txtduedate.Text + ")", amount, txtinvoiceno.Text, "Invoice");
            montlyamount();
        }
        catch { }
    }
}