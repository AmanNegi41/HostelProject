using System;
using System.Data;
using System.Globalization;
using System.Web.UI;

public partial class VacatedList : System.Web.UI.Page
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
        dt = dl.getHostelbindVacatedList();
        if (dt.Rows.Count > 0)
        {
            DataRow dr = dt.NewRow();
            dr[0] = "0";
            dr[1] = "--Select Property--";
            dt.Rows.InsertAt(dr, 0);
            ddlHostelID.DataSource = dt;
            ddlHostelID.DataValueField = "PropertyID";
            ddlHostelID.DataTextField = "Propertyname";
            ddlHostelID.DataBind();
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (!String.IsNullOrEmpty(ddlHostelID.SelectedValue))
            {
                DateTime dtStartDate = dl.GetIndianDate();
                DateTime dtEndDate = dl.GetIndianDate();
                try
                {
                    dtStartDate = DateTime.ParseExact(txtStartDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    dtEndDate = DateTime.ParseExact(txtEndDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                catch
                {

                }
                DataTable dt = new DataTable();
                dt = dl.getVacatedList(ddlHostelID.SelectedValue, dtStartDate, dtEndDate);
                gvdata.DataSource = dt;
                gvdata.DataBind();
            }

        }
        catch (Exception)
        {

            throw;
        }
    }
    public void clear()
    {
        btnSubmit.Visible = true;
        //btnUpdate.Visible = false;
        ddlHostelID.SelectedIndex = 0;
        txtStartDate.Text = "";
        txtEndDate.Text = "";
    }
    protected void btnCAncel_Click(object sender, EventArgs e)
    {
        clear();
    }
}