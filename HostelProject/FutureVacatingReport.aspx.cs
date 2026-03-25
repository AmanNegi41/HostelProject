using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class FutureVacatingReport : System.Web.UI.Page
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

        }
    }
    //public void bindgrid()
    //{
    //    if (Request.Cookies["WareHouseID"] != null)
    //    {
    //        string warehouseid = Request.Cookies["WareHouseID"].Value;
    //        DataTable dt = new DataTable();
    //        dt = dl.getFutureVacatingReport(warehouseid);
    //        gvdata.DataSource = dt;
    //        gvdata.DataBind();
    //    }
    //}
    public void bindHostel()
    {
        DataTable dt = new DataTable();
        dt = dl.HostelBindFutureVacatingReport();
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
            dt = dl.getFutureVacatingReport(ddlHostelID.SelectedValue, dtStartDate, dtEndDate);
            gvdata.DataSource = dt;
            gvdata.DataBind();
        }

        //if (!String.IsNullOrEmpty(ddlHostelID.SelectedValue))
        //{
        //    DataTable dtuser = new DataTable();
        //    if (Request.Cookies["WareHouseID"] != null)
        //    {
        //        string warehouseid = Request.Cookies["WareHouseID"].Value;
        //        DateTime dtStartDate = DateTime.Now,
        //        dtEndDate = DateTime.Now;
        //        try
        //        {
        //            dtStartDate = DateTime.ParseExact(txtStartDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        //            dtEndDate = DateTime.ParseExact(txtEndDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        //        }
        //        catch
        //        {

        //        }

        //        int inserted = dl.getFutureVacatingReport(ddlHostelID.SelectedValue, dtStartDate, dtEndDate);
        //        if (inserted > 0)
        //        {
        //            clear();
        //            bindgrid();
        //        }
        //        else
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
        //        }
        //    }
        //}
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
        //Button lnkbtn = sender as Button;
        //if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        //{
        //    int id = Convert.ToInt32(lnkbtn.CommandArgument);
        //    int inserted = dl.deleteAddPromotion(id);
        //    if (inserted > 0)
        //    {
        //        bindgrid();
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Deleted !');", true);
        //    }
        //}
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

}