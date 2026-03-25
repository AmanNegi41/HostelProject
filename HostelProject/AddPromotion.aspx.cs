using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AddPromotion : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            bindgrid();
        }
    }
    public void bindgrid()
    {
        if (Request.Cookies["WareHouseID"] != null)
        {
            string warehouseid = Request.Cookies["WareHouseID"].Value;
            DataTable dt = new DataTable();
            dt = dl.getAddPromotion(warehouseid);
            gvdata.DataSource = dt;
            gvdata.DataBind();
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!String.IsNullOrEmpty(txtName.Text))
        {
            DataTable dtuser = new DataTable();

            //string warehouseid = Request.Cookies["WareHouseID"].Value;
            DateTime dtValidFrom = DateTime.Now, dtValidTo = DateTime.Now;
            try
            {
                dtValidFrom = DateTime.ParseExact(txtValidFrom.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                dtValidTo = DateTime.ParseExact(txtValidTo.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            catch
            {

            }
            if (btnSubmit.Text == "Update")
            {
                int inserted = dl.updateAddPromotionbyid(txtName.Text, dtValidFrom, ddlStatus.SelectedValue, ddlDiscount.SelectedValue, dtValidTo, ViewState["PromotionID"].ToString());
                if (inserted > 0)
                {
                    btnSubmit.Text = "Save";
                    ViewState["PromotionID"] = null;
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
                int inserted = dl.insertAddPromotion(txtName.Text, dtValidFrom, ddlStatus.SelectedValue, ddlDiscount.SelectedValue, dtValidTo);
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
        txtName.Text = "";
        txtValidFrom.Text = "";
        ddlStatus.SelectedValue = "";
        ddlDiscount.SelectedValue = "";
        txtValidTo.Text = "";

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
            dt = dl.EditAddPromotionbyid(id);
            if (dt.Rows.Count > 0)
            {
                txtName.Text = dt.Rows[0]["Name"].ToString();
                txtValidFrom.Text = dt.Rows[0]["Validfrom"].ToString();
                ddlStatus.SelectedValue = dt.Rows[0]["Status"].ToString();
                ddlDiscount.SelectedValue = dt.Rows[0]["Discount"].ToString();
                txtValidTo.Text = dt.Rows[0]["Validto"].ToString();
                btnSubmit.Text = "Update";
                ViewState["PromotionID"] = dt.Rows[0]["PromotionID"].ToString();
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
            int inserted = dl.deleteAddPromotion(id);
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
}