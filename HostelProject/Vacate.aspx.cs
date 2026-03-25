using System;
using System.Data;
using System.Globalization;
using System.Web.UI;

public partial class Vacate : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            BindData();
            getpaymentdetail();
        }
    }
    public void getpaymentdetail()
    {
        decimal lastmonthamt = 0;
        DateTime dtleaving = dl.GetIndianDate();
        if (!string.IsNullOrEmpty(txtDateofleaving.Text))
        {
            try
            {
                dtleaving = DateTime.ParseExact(txtDateofleaving.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            catch { }
            DataTable dt = new DataTable();
            dt = dl.getuserpayment(Request.QueryString["ID"].ToString(), DateTime.Now.Month, DateTime.Now.Year, "Debit");
            if (dt.Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(dt.Rows[0]["DepositPaid"].ToString()))
                {
                    txtsecurity.Text = dt.Rows[0]["DepositPaid"].ToString();
                    string val = dl.checkpaymentmonthexists(dtleaving, Request.QueryString["ID"].ToString());
                    if (!String.IsNullOrEmpty(val))
                    {
                        if (val == "0")
                        {
                            try
                            {
                                int lastdays = 0;
                                lastdays = DateTime.DaysInMonth(dtleaving.Year, dtleaving.Month);
                                lastmonthamt = (Decimal.Round(((dtleaving.Day) * (Convert.ToDecimal(dt.Rows[0]["OriginalRent"].ToString()) / lastdays)), 0, MidpointRounding.AwayFromZero));
                            }
                            catch { }
                            txtamtcollected.Text = (Convert.ToDecimal(dt.Rows[0]["AgreedRentDue"].ToString()) + Convert.ToDecimal(dt.Rows[0]["AgreedDepositDue"].ToString()) + lastmonthamt).ToString();
                        }
                        else if (val == "1")
                        {
                            txtamtcollected.Text = (Convert.ToDecimal(dt.Rows[0]["AgreedRentDue"].ToString()) + Convert.ToDecimal(dt.Rows[0]["AgreedDepositDue"].ToString())).ToString();
                        }
                    }
                }
            }
        }
    }
    public void BindData()
    {
        DataTable dt = new DataTable();
        dt = dl.GetTenantListbyID(Request.QueryString["ID"]);
        if (dt.Rows.Count > 0)
        {
            txtsecurity.Text = dt.Rows[0]["DepositPaid"].ToString();
            txtamtcollected.Text = dt.Rows[0]["Balance"].ToString();
            txtname.Text = dt.Rows[0]["AccountName"].ToString();
            txtbank.Text = dt.Rows[0]["BankName"].ToString();
            txtIFSC.Text = dt.Rows[0]["IFSCCode"].ToString();
            txtacno.Text = dt.Rows[0]["AccountNo"].ToString();
        }
    }

    public void clear()
    {
        btnSubmit.Visible = true;
        txtDateofleaving.Text = "";
        ddlreason.SelectedValue = "";
        txtsecurity.Text = "";
        txtamtcollected.Text = "";
        txtnoticecharges.Text = "";
        txtname.Text = "";
        txtbank.Text = "";
        txtIFSC.Text = "";
        txtacno.Text = "";
        txtamount.Text = "";
    }
    protected void btnCAncel_Click(object sender, EventArgs e)
    {
        clear();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        decimal SecurityDeposit = 0, BalanceAmount = 0, Amount = 0;
        SecurityDeposit = Convert.ToDecimal(txtsecurity.Text);
        BalanceAmount = Convert.ToDecimal(txtamtcollected.Text);
        Amount = Convert.ToDecimal(txtamount.Text);

        int Update = dl.UpdateVacate(Request.QueryString["ID"]);

        DateTime dtleaving = dl.GetIndianDate();

        if (!string.IsNullOrEmpty(txtDateofleaving.Text))
        {
            try
            {
                dtleaving = DateTime.ParseExact(txtDateofleaving.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            catch { }
            int inserted = dl.InsertVacate(dtleaving, ddlreason.SelectedItem.Text, SecurityDeposit, BalanceAmount, txtnoticecharges.Text, txtname.Text, txtbank.Text, txtIFSC.Text, txtacno.Text, Amount);
            if (inserted > 0)
            {
                clear();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Vacated", "alert('User Vacated!');", true);

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Vacate", "alert('User Not Vacated!');", true);
            }
        }
    }
    protected void txtDateofleaving_TextChanged(object sender, EventArgs e)
    {
        try
        {
            getpaymentdetail();
        }
        catch { }
    }
}