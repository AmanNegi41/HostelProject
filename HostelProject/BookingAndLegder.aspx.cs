using System;
using System.Data;
using System.Web.UI;

public partial class BookingAndLegder : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            bindAccountID();
            bindvendorName();
            bindNumberOfStaff();
            bindUtilitiesBills();
        }
    }

    public void bindAccountID()
    {
        DataTable dt = new DataTable();
        dt = dl.getBindAccountID();
        if (dt.Rows.Count > 0)
        {
            DataRow dr = dt.NewRow();
            dr[0] = "0";
            dr[1] = "--Select Property--";
            dt.Rows.InsertAt(dr, 0);
            ddlAccountID.DataSource = dt;
            ddlAccountID.DataValueField = "ExpansesID";
            ddlAccountID.DataTextField = "AccountID";
            ddlAccountID.DataBind();

        }
    }

    private void bindvendorName()
    {
        DataTable dt = new DataTable();
        dt = dl.BookAndLegdervendorName();
        if (dt.Rows.Count > 0)
        {
            DataRow dw = dt.NewRow();
            dw[0] = "0";
            dw[1] = "--Select Vendor--";
            dt.Rows.InsertAt(dw, 0);
            ddlVenderName.DataSource = dt;
            ddlVenderName.DataTextField = "VendorName";
            ddlVenderName.DataValueField = "VendorID";
            ddlVenderName.DataBind();
        }
        else
        {
            ddlVenderName.DataSource = null;
            ddlVenderName.DataBind();
        }
    }

    public void bindNumberOfStaff()
    {
        DataTable dt = new DataTable();
        dt = dl.getBindStaff();
        if (dt.Rows.Count > 0)
        {
            DataRow dr = dt.NewRow();
            dr[0] = "0";
            dr[1] = "--Select Property--";
            dt.Rows.InsertAt(dr, 0);
            ddlNumberOfStaff.DataSource = dt;
            ddlNumberOfStaff.DataValueField = "ExpansesID";
            ddlNumberOfStaff.DataTextField = "NumberOfStaff";
            ddlNumberOfStaff.DataBind();

        }
    }

    public void bindUtilitiesBills()
    {
        DataTable dt = new DataTable();
        dt = dl.getBindBills();
        if (dt.Rows.Count > 0)
        {
            DataRow dr = dt.NewRow();
            dr[0] = "0";
            dr[1] = "--Select Property--";
            dt.Rows.InsertAt(dr, 0);
            ddlUtilitiesBills.DataSource = dt;
            ddlUtilitiesBills.DataValueField = "ExpansesID";
            ddlUtilitiesBills.DataTextField = "BillAndRecharge";
            ddlUtilitiesBills.DataBind();

        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {

    }


    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!String.IsNullOrEmpty(ddlAccountID.SelectedValue))
        {
            //DateTime dtStartDate = DateTime.Now,
            //dtEndDate = DateTime.Now;
            //try
            //{
            //    dtStartDate = DateTime.ParseExact(txtStartDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            //    dtEndDate = DateTime.ParseExact(txtEndDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            //}
            //catch { }
            DataTable dt = new DataTable();
            dt = dl.getBookingLegder(ddlAccountID.SelectedValue, ddlVenderName.SelectedValue, ddlNumberOfStaff.SelectedValue, ddlUtilitiesBills.SelectedValue);
            gvdata.DataSource = dt;
            gvdata.DataBind();
        }
    }
    public void clear()
    {
        btnSubmit.Visible = true;

        ddlAccountID.SelectedIndex = 0;
        ddlVenderName.SelectedIndex = 0;
        ddlNumberOfStaff.SelectedIndex = 0;
        ddlUtilitiesBills.SelectedIndex = 0;
    }
    protected void btnCAncel_Click(object sender, EventArgs e)
    {
        clear();
    }
}