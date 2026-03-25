using System;
using System.Data;
using System.Web.UI;

public partial class ShowTenantSecurity : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    string OldSecurity = "";
    string CurrentSecurity = "";
    string TotalDeposit = "";
    string BalanceLeft = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        OldSecurity = Request.QueryString["Temp"].ToString();
        CurrentSecurity = Request.QueryString["Temp"].ToString();
        TotalDeposit = Request.QueryString["Temp"].ToString();
        BalanceLeft = Request.QueryString["Temp"].ToString();

        if (!Page.IsPostBack)
        {
            if (Request.QueryString["Temp"].ToString() == "OldSecurity")
            {
                gvdata.Columns[6].HeaderText = "Total Deposit";
                //  gvdata.Columns[6].Visible = false;

                ShowOldSecurity();
            }
            if (Request.QueryString["Temp"].ToString() == "CurrentSecurity")
            {
                ShowCurrentSecurity();
            }
            if (Request.QueryString["Temp"].ToString() == "TotalDeposit")
            {
                gvdata.Columns[6].HeaderText = "Total Deposit Received";
                ShowTotalDeposit();
            }
            if (Request.QueryString["Temp"].ToString() == "BalanceLeft")
            {
                gvdata.Columns[6].HeaderText = "Balance";
                ShowLeftBalance();
            }
        }
    }
    public void ShowOldSecurity()
    {
        DataTable dt = new DataTable();
        dt = dl.OldSecurity();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
    public void ShowCurrentSecurity()
    {
        DataTable dt = new DataTable();
        dt = dl.OldSecurity();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
    public void ShowTotalDeposit()
    {
        DataTable dt = new DataTable();
        dt = dl.TotalDeposit();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
    public void ShowLeftBalance()
    {
        DataTable dt = new DataTable();
        dt = dl.LeftBalance();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
}




