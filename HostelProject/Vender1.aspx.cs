using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Vender1 : System.Web.UI.Page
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
        //            string warehouseid = Request.Cookies["WareHouseID"].Value;
        DataTable dt = new DataTable();
        dt = dl.getVendor();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!String.IsNullOrEmpty(txtVendorName.Text))
        {
            if (btnSubmit.Text == "Update")
            {
                int inserted = dl.updateVender1(txtVendorName.Text, ddlCategry.SelectedValue, txtContactName.Text, txtMobileNumber.Text, ViewState["VendorID"].ToString());
                if (inserted > 0)
                {
                    ViewState["VendorID"] = null;
                    btnSubmit.Text = "Save";
                    clear();
                    bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
                }
            }
            else
            {
                int inserted = dl.insertVendor1(txtVendorName.Text, ddlCategry.SelectedValue, txtContactName.Text, txtMobileNumber.Text);
                if (inserted > 0)
                {
                    clear();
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
        txtVendorName.Text = "";
        ddlCategry.SelectedIndex = 0;
        txtContactName.Text = "";
        txtMobileNumber.Text = "";
    }
    protected void btnCAncel_Click(object sender, EventArgs e)
    {
        clear();
    }


    protected void btnEdit_Click(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            DataTable dt = new DataTable();
            dt = dl.EditAddVender1(id);
            if (dt.Rows.Count > 0)
            {
                txtVendorName.Text = dt.Rows[0]["VendorName"].ToString();
                ddlCategry.Text = dt.Rows[0]["Categry"].ToString();
                txtContactName.Text = dt.Rows[0]["ContactName"].ToString();
                txtMobileNumber.Text = dt.Rows[0]["MobileNumber"].ToString();
                btnSubmit.Text = "Update";
                ViewState["VendorID"] = dt.Rows[0]["VendorID"].ToString();

                ClientScript.RegisterStartupScript(GetType(), "", "showmodal();", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Edited !');", true);
            }
        }
    }
    protected void btnDel_Click(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            int inserted = dl.deleteVender1(id);
            if (inserted > 0)
            {
                bindgrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Deleted !');", true);
            }
        }
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        //int inserted = dl.updateVender1(txtVendorName.Text, ddlCategry.SelectedValue, txtContactName.Text, txtMobileNumber.Text, ViewState["VendorID"].ToString());
        //if (inserted > 0)
        //{
        //    btnSubmit.Visible = true;
        //    btnUpdate.Visible = false;
        //    clear();
        //    bindgrid();
        //}
        //else
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
        //}
    }
}