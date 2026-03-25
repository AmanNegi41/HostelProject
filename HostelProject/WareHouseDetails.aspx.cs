using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class WareHouseDetails : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            bindgrid();
            btnSubmit.Visible = true;
            btnUpdate.Visible = false;
        }
    }
    public void bindgrid()
    {
        if (Request.Cookies["AdminID"] != null)
        {
            string id = Request.Cookies["AdminID"].Value;
            DataTable dt = new DataTable();
            dt = dl.getwarehousedetails(id);
            gvdata.DataSource = dt;
            gvdata.DataBind();
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!String.IsNullOrEmpty(txtc_name.Text))
        {
            DataTable dt = new DataTable();
            if (Request.Cookies["AdminID"] != null)
            {
                string id = Request.Cookies["AdminID"].Value;
                int inserted = dl.insertwarehousedetail(txtc_name.Text, txtc_add.Text, txtcontact_no.Text, id);
                if (inserted > 0)
                {
                    bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
                }
            }
        }
    }
    public void clear()
    {
        btnSubmit.Visible = true;
        btnUpdate.Visible = false;
        txtc_name.Text = "";
        txtc_add.Text = "";
        txtcontact_no.Text = "";
    }
    protected void btnCAncel_Click(object sender, EventArgs e)
    {
        clear();
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        int inserted = dl.updatewarehousedetail(txtc_name.Text, txtc_add.Text, txtcontact_no.Text, HDNID.Value);
        if (inserted > 0)
        {
            clear();
            bindgrid();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
        }
    }
    protected void gvdata_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "editRecord")
        {
            string ID = Convert.ToString(e.CommandArgument.ToString());
            HDNID.Value = ID;
            DataTable dt = new DataTable();
            dt = dl.getwarehousebyid(ID);
            if (dt.Rows.Count > 0)
            {
                txtc_name.Text = dt.Rows[0]["WareHouseName"].ToString();
                txtc_add.Text = dt.Rows[0]["WareHouseAddress"].ToString();
                txtcontact_no.Text = dt.Rows[0]["MobileNo"].ToString();
                btnUpdate.Visible = true;
                btnSubmit.Visible = false;
            }
        }

        if (e.CommandName == "removeRecord")
        {
            string ID = Convert.ToString(e.CommandArgument.ToString());
            int inserted = dl.deletewarehousebyid(ID);
            if (inserted > 0)
            {
                bindgrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Delete", "alert('Record Not Deleted !');", true);
            }
        }
    }
}