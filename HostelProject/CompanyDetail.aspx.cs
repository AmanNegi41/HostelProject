using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CompanyDetail : System.Web.UI.Page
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
        dt = dl.getcompanydetail();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!String.IsNullOrEmpty(txtcompanyName.Text))
        {
            DataTable dtuser = new DataTable();
            // string warehouseid = Request.Cookies["WareHouseID"].Value;
            int inserted = dl.insertcompanydetail(txtcompanyName.Text, txtContactName.Text, ddlStateID.SelectedValue, txtAddress.Text, txtEmailID.Text, txtContactNo.Text, ddlCityID.SelectedValue, "1");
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
    public void clear()
    {
        btnSubmit.Visible = true;
        btnUpdate.Visible = false;
        txtcompanyName.Text = "";
        txtContactName.Text = "";
        ddlStateID.SelectedValue = "";
        txtAddress.Text = "";
        txtEmailID.Text = "";
        txtContactNo.Text = "";
        ddlCityID.SelectedValue = "";

    }
    protected void btnCAncel_Click(object sender, EventArgs e)
    {
        clear();
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        //int inserted = dl.updatecustomer(txtc_name.Text, txtc_add.Text, txtcontact_no.Text, HDNID.Value);
        //if (inserted > 0)
        //{
        //    clear();
        //    bindgrid();          
        //}
        //else
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
        //}
    }
    protected void gvdata_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //if (e.CommandName == "editRecord")
        //{
        //    if (Request.Cookies["WareHouseID"] != null)
        //    {
        //        string warehouseid = Request.Cookies["WareHouseID"].Value;
        //        string ID = Convert.ToString(e.CommandArgument.ToString());
        //        HDNID.Value = ID;
        //        DataTable dt = new DataTable();
        //        dt = dl.getcustomerbyid(ID, warehouseid);
        //        if (dt.Rows.Count > 0)
        //        {
        //            txtc_name.Text = dt.Rows[0]["Name"].ToString();
        //            txtc_add.Text = dt.Rows[0]["Address"].ToString();
        //            txtcontact_no.Text = dt.Rows[0]["MobileNo"].ToString();
        //            btnUpdate.Visible = true;
        //            btnSubmit.Visible = false;
        //        }
        //    }
        //}

        //    if (e.CommandName == "removeRecord")
        //    {
        //        string ID = Convert.ToString(e.CommandArgument.ToString());
        //        int inserted = dl.removecustomer(ID);
        //        if (inserted > 0)
        //        {
        //            bindgrid();
        //        }
        //        else
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Delete", "alert('Record Not Deleted !');", true);
        //        }
        //    }
    }
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        //Button lnkbtn = sender as Button;
        //if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        //{
        //   int id = Convert.ToInt32(lnkbtn.CommandArgument);
        //    DataTable dt = new DataTable();
        //    dt = dl.getcompdetailbyid(id);
        //    if (dt.Rows.Count > 0)
        //    {
        //        txtcompanyName.Text = dt.Rows[0]["CompanyName"].ToString();
        //        txtContactName.Text = dt.Rows[0]["ContactName"].ToString();
        //        ddlStateID.SelectedValue = dt.Rows[0]["StateID"].ToString();
        //        txtAddress.Text = dt.Rows[0]["Address"].ToString();
        //        txtEmailID.Text = dt.Rows[0]["EmailID"].ToString();
        //        txtContactNo.Text = dt.Rows[0]["ContactNo"].ToString();
        //        ddlCityID.SelectedValue = dt.Rows[0]["CityID"].ToString();
        //        btnSubmit.Visible = false;
        //        btnUpdate.Visible = true;
        //        ViewState["CompanyID"] = dt.Rows[0]["CompanyID"].ToString();
        //        ClientScript.RegisterStartupScript(GetType(), "", "showmodal();", true);

        //    }
        //    else
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Edited !');", true);
        //    }
        //}
    }
    protected void btnDel_Click(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            int inserted = dl.deletecompdetailbyid(id);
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
    protected void btnUpdate_Click1(object sender, EventArgs e)
    {
        int inserted = dl.updatecompanydetail(txtcompanyName.Text, txtContactName.Text, ddlStateID.SelectedValue, txtAddress.Text, txtEmailID.Text, txtContactNo.Text, ddlCityID.SelectedValue, ViewState["CompanyID"].ToString());
        if (inserted > 0)
        {
            btnSubmit.Visible = true;
            btnUpdate.Visible = false;
            clear();
            bindgrid();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
        }
    }

    protected void btnEdit_Click1(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            DataTable dt = new DataTable();
            dt = dl.getcompdetailbyid(id);
            if (dt.Rows.Count > 0)
            {
                txtcompanyName.Text = dt.Rows[0]["CompanyName"].ToString();
                txtContactName.Text = dt.Rows[0]["ContactName"].ToString();
                ddlStateID.SelectedValue = dt.Rows[0]["StateID"].ToString();
                txtAddress.Text = dt.Rows[0]["Address"].ToString();
                txtEmailID.Text = dt.Rows[0]["EmailID"].ToString();
                txtContactNo.Text = dt.Rows[0]["ContactNo"].ToString();
                ddlCityID.SelectedValue = dt.Rows[0]["CityID"].ToString();
                btnSubmit.Visible = false;
                btnUpdate.Visible = true;
                ViewState["CompanyID"] = dt.Rows[0]["CompanyID"].ToString();
                ClientScript.RegisterStartupScript(GetType(), "", "showmodal();", true);

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Edited !');", true);
            }
        }
    }
}