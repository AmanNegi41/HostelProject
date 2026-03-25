using System;
using System.Data;
using System.Web.UI;

public partial class ShowTenants : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    string Monthly = "";
    string ShortStay = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        Monthly = Request.QueryString["Temp"].ToString();
        ShortStay = Request.QueryString["Temp"].ToString();

        if (!Page.IsPostBack)
        {
            if (Request.QueryString["Temp"].ToString() == "Monthly")
            {
                ShowMonthlyTenant();
            }
            if (Request.QueryString["Temp"].ToString() == "Short")
            {
                ShowShortStayTenant();
            }
        }
    }
    public void ShowMonthlyTenant()
    {
        DataTable dt = new DataTable();
        dt = dl.MonthlyTenant();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
    public void ShowShortStayTenant()
    {
        DataTable dt = new DataTable();
        dt = dl.ShortStayTenant();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
}



