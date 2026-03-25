using System;
using System.Data;
using System.Web.UI;

public partial class ShowComplaints : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    string Total = "";
    string SOlved = "";
    string Pending = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        Total = Request.QueryString["Temp"].ToString();
        SOlved = Request.QueryString["Temp"].ToString();
        Pending = Request.QueryString["Temp"].ToString();

        if (!Page.IsPostBack)
        {
            if (Request.QueryString["Temp"].ToString() == "Total")
            {
                bindgrid();
            }
            if (Request.QueryString["Temp"].ToString() == "Solved")
            {
                bindgrid();
            }
            if (Request.QueryString["Temp"].ToString() == "Pending")
            {
                bindgrid();
            }
        }
    }
    public void bindgrid()
    {
        DataTable dt = new DataTable();
        dt = dl.getComplaints();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
}