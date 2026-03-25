using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CompanyRate : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //bindgrid();
            //btnSubmit.Visible = true;
            //btnUpdate.Visible = false;

            bindHostel();
            bindCompany();
            bindgrid();
            bindgrd();
            bindgridview();
        }
    }

    public void bindgrid()
    {
        if (Request.Cookies["WareHouseID"] != null)
        {
            string warehouseid = Request.Cookies["WareHouseID"].Value;
            DataTable dt = new DataTable();
            dt = dl.getCompanyRate(ddlHostels.SelectedValue, ddlCompanyName.SelectedValue);
            gvdata.DataSource = dt;
            gvdata.DataBind();
        }
    }

    public void bindgrd()
    {
        if (Request.Cookies["WareHouseID"] != null)
        {
            string warehouseid = Request.Cookies["WareHouseID"].Value;
            DataTable dt = new DataTable();
            dt = dl.getAddCompanyRate(ddlhostel2.SelectedValue);
            grd.DataSource = dt;
            grd.DataBind();
        }
    }


    public void bindgridview()
    {
        if (Request.Cookies["WareHouseID"] != null)
        {
            string warehouseid = Request.Cookies["WareHouseID"].Value;
            DataTable dt = new DataTable();
            dt = dl.getaddeditCompanyRate();
            gridview.DataSource = dt;
            gridview.DataBind();
        }
    }

    public void bindHostel()
    {
        DataTable dt = new DataTable();
        dt = dl.getHostelName();
        if (dt.Rows.Count > 0)
        {
            DataRow dw = dt.NewRow();
            dw[0] = "0";
            dw[1] = "--Select Hostel--";
            dt.Rows.InsertAt(dw, 0);
            ddlHostels.DataSource = dt;
            ddlHostels.DataValueField = "PropertyID";
            ddlHostels.DataTextField = "HostelName";
            ddlHostels.DataBind();

            ddlhostel2.DataSource = dt;
            ddlhostel2.DataValueField = "PropertyID";
            ddlhostel2.DataTextField = "HostelName";
            ddlhostel2.DataBind();
            try
            {
                ddlhostel2.SelectedIndex = 1;
            }
            catch { }
        }
    }

    public void bindCompany()
    {
        DataTable dt = new DataTable();
        dt = dl.getCompanyName();
        if (dt.Rows.Count > 0)
        {
            DataRow dw = dt.NewRow();
            dw[0] = "0";
            dw[1] = "--Select Company--";
            dt.Rows.InsertAt(dw, 0);
            ddlCompanyName.DataSource = dt;
            ddlCompanyName.DataValueField = "CompanyID";
            ddlCompanyName.DataTextField = "CompanyName";
            ddlCompanyName.DataBind();
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {

    }

    public void clear()
    {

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
        //    int id = Convert.ToInt32(lnkbtn.CommandArgument);
        //    DataTable dt = new DataTable();
        //    dt = dl.EditAddPromotionbyid(id);
        //    if (dt.Rows.Count > 0)
        //    {
        //        txtName.Text = dt.Rows[0]["Name"].ToString();
        //        txtValidFrom.Text = dt.Rows[0]["ValidFrom"].ToString();
        //        ddlStatus.SelectedValue = dt.Rows[0]["Status"].ToString();
        //        ddlDiscount.SelectedValue = dt.Rows[0]["Discount"].ToString();
        //        txtValidTo.Text = dt.Rows[0]["ValidTo"].ToString();
        //        btnSubmit.Visible = false;
        //        btnUpdate.Visible = true;
        //        ViewState["PromotionID"] = dt.Rows[0]["PromotionID"].ToString();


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
            int inserted = dl.deletecompanyratebyid(id,0,0,0,0);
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
        //int inserted = dl.updateAddPromotionbyid(txtName.Text, txtValidFrom.Text, ddlStatus.SelectedValue, ddlDiscount.SelectedValue, txtValidTo.Text, ViewState["PromotionID"].ToString());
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


    protected void btnAdd_Click(object sender, EventArgs e)
    {
        DataTable dtuser = new DataTable();
        if (Request.Cookies["WareHouseID"] != null)
        {
            string warehouseid = Request.Cookies["WareHouseID"].Value;
            foreach (GridViewRow dr in gvdata.Rows)
            {
                TextBox txtPriceWithFood = (TextBox)dr.FindControl("txtPriceWithFood");
                TextBox txtPriceWithoutFood = (TextBox)dr.FindControl("PriceWithOutFood");
                HiddenField hdf = (HiddenField)dr.FindControl("HiddenField1");
                Label RoomName = (Label)dr.FindControl("Label1");
                decimal PriceWithFood = 0, PriceWithoutFood = 0;
                try
                {
                    if (!string.IsNullOrEmpty(txtPriceWithFood.Text))
                    {
                        PriceWithFood = Convert.ToDecimal(txtPriceWithFood.Text);
                    }
                    if (!string.IsNullOrEmpty(txtPriceWithoutFood.Text))
                    {
                        PriceWithoutFood = Convert.ToDecimal(txtPriceWithoutFood.Text);
                    }
                }
                catch
                {

                }
                int inserted = dl.insertCompanyRate(hdf.Value, PriceWithFood, PriceWithoutFood, ddlHostels.SelectedValue, ddlCompanyName.SelectedValue);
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
    protected void btnaction_Click(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument) && !String.IsNullOrEmpty(lnkbtn.CommandName))
        {
            ddlHostels.SelectedValue = lnkbtn.CommandName;
            ddlCompanyName.SelectedValue = lnkbtn.CommandArgument;
            ddlCompanyName_SelectedIndexChanged(sender, e);
            ClientScript.RegisterStartupScript(GetType(), "", "showmodal();", true);
        }
    }
    protected void ddlCompanyName_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindgrid();
    }

    protected void ddlhostel2_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindgrd();
    }
}