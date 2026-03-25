using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class AC_Unit_Master : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            bindgrid();
            bindHostel();
        }
    }
    public void bindgrid()
    {
        DataTable dt = new DataTable();
        dt = dl.GetAcAmountMaster();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }

    public void bindHostel()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dl.getpropertylist();
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr[0] = "0";
                dr[1] = "--Select Property--";
                dt.Rows.InsertAt(dr, 0);
                ddlProperty.DataSource = dt;
                ddlProperty.DataValueField = "PropertyID";
                ddlProperty.DataTextField = "PropertyName";
                ddlProperty.DataBind();
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            if (!String.IsNullOrEmpty(ddlProperty.SelectedValue))
            {
                decimal AcAmount = 0;
                int propertyID = 0;
                propertyID = Convert.ToInt32(ddlProperty.SelectedValue);

                try
                {
                    if (!string.IsNullOrEmpty(txtAcAmount.Text))
                    {
                        AcAmount = Convert.ToDecimal(txtAcAmount.Text);
                    }
                }
                catch
                {
                }
                if (btnSubmit.Text == "Update")
                {
                    int inserted = dl.UpdateAcAmountMaster(propertyID, AcAmount, ViewState["AcUnitMasterID"].ToString());
                    if (inserted > 0)
                    {
                        ViewState["AcUnitMasterID"] = null;
                        btnSubmit.Text = "Save";
                        //  clear();
                        bindgrid();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
                    }
                }
                else
                {
                    int inserted = dl.InsertAcAmountMaster(propertyID, AcAmount);
                    if (inserted > 0)
                    {
                        //clear();
                        bindgrid();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
                    }
                }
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
        ddlProperty.SelectedIndex = 0;
        txtAcAmount.Text = "";
    }
    protected void btnCAncel_Click(object sender, EventArgs e)
    {
        clear();
    }
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        try
        {
            if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
            {
                int id = Convert.ToInt32(lnkbtn.CommandArgument);
                DataTable dt = new DataTable();
                dt = dl.EditAcAmountMaster(id);
                if (dt.Rows.Count > 0)
                {
                    ddlProperty.SelectedValue = dt.Rows[0]["PropertyID"].ToString();
                    txtAcAmount.Text = dt.Rows[0]["AcAmount"].ToString();
                    btnSubmit.Text = "Update";
                    ViewState["AcUnitMasterID"] = dt.Rows[0]["AcUnitMasterID"].ToString();

                    ClientScript.RegisterStartupScript(GetType(), "", "showmodal();", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Edited !');", true);
                }
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    protected void btnDel_Click(object sender, EventArgs e)
    {
        try
        {

            Button lnkbtn = sender as Button;
            if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
            {
                int id = Convert.ToInt32(lnkbtn.CommandArgument);
                int inserted = dl.DeleteAcAmountMaster(id);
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
        catch (Exception)
        {

            throw;
        }
    }

}