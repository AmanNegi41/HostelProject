using System;
using System.Data;
using System.Globalization;
using System.Web.UI;

public partial class RevenueReport : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            bindHostel();
        }
    }

    public void bindHostel()
    {
        DataTable dt = new DataTable();
        dt = dl.getHostelbindRevenueReport();
        if (dt.Rows.Count > 0)
        {
            DataRow dr = dt.NewRow();
            dr[0] = "0";
            dr[1] = "--Select Property--";
            dt.Rows.InsertAt(dr, 0);
            ddlHostelID.DataSource = dt;
            ddlHostelID.DataValueField = "PropertyID";
            ddlHostelID.DataTextField = "HostelName";
            ddlHostelID.DataBind();

        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!String.IsNullOrEmpty(ddlHostelID.SelectedValue))
        {
            DateTime dtStartDate = DateTime.Now,
            dtEndDate = DateTime.Now;
            try
            {
                dtStartDate = DateTime.ParseExact(txtStartDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                dtEndDate = DateTime.ParseExact(txtEndDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            catch
            {

            }
            DataTable dt = new DataTable();
            dt = dl.getRevenueReport(ddlHostelID.SelectedValue, dtStartDate, dtEndDate);
            gvdata.DataSource = dt;
            gvdata.DataBind();
        }
    }
    public void clear()
    {
        btnSubmit.Visible = true;

        ddlHostelID.SelectedIndex = 0;
        txtStartDate.Text = "";
        txtEndDate.Text = "";

    }
    protected void btnCAncel_Click(object sender, EventArgs e)
    {
        clear();
    }
}