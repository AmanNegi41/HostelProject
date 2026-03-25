using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
//using MLM.App_Code;

public partial class Owner : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            databind();
            bindproperty();
        }
    }
    private void databind()
    {
        DataTable dt = new DataTable();
        dt = dl.getowner();
        if (dt.Rows.Count > 0)
        {
            gvsale.DataSource = dt;
            gvsale.DataBind();
        }
        else
        {
            gvsale.DataSource = null;
            gvsale.DataBind();
        }
    }
    private void bindproperty()
    {
        DataTable dt = new DataTable();
        dt = dl.getpropertylist();
        if (dt.Rows.Count > 0)
        {
            DataRow dw = dt.NewRow();
            dw[0] = "0";
            dw[1] = "--Select Property--";
            dt.Rows.InsertAt(dw, 0);
            ddlhostelID.DataSource = dt;
            ddlhostelID.DataTextField = "PropertyName";
            ddlhostelID.DataValueField = "PropertyID";
            ddlhostelID.DataBind();
        }
        else
        {
            ddlhostelID.DataSource = null;
            ddlhostelID.DataBind();
        }

    }
    protected void txtNumberofowners_TextChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("SN");
            dt.Columns.Add("OwnerName");
            dt.Columns.Add("Address");
            dt.Columns.Add("PanCardNO");
            dt.Columns.Add("AdharCardNO");
            dt.Columns.Add("IFSC_Code");
            dt.Columns.Add("AccountNo");
            dt.Columns.Add("BankName");
            dt.Columns.Add("MobileNO");
            dt.Columns.Add("AmountOfProperty");
            dt.Columns.Add("PeriodTime");
            dt.Columns.Add("CopyOfAgreement");
            if (!String.IsNullOrEmpty(txtNumberofowners.Text))
            {
                for (int i = 0; i < Convert.ToInt32(txtNumberofowners.Text); i++)
                {
                    dt.Rows.Add();
                    dt.Rows[dt.Rows.Count - 1]["SN"] = (i + 1).ToString();
                }
                gvdata.DataSource = dt;
                gvdata.DataBind();
            }
            databind();
        }
        catch (Exception ex)
        {
            Console.Write(ex.ToString());
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        int inserted = 0;
        DateTime dtDate = DateTime.Now;
        foreach (GridViewRow dr in gvdata.Rows)
        {

            TextBox txtOwnerName = (TextBox)dr.FindControl("txtOwnerName");
            TextBox txtAddress = (TextBox)dr.FindControl("txtAddress");
            TextBox txtPanCardNO = (TextBox)dr.FindControl("txtPanCardNO");
            TextBox txtAdharCardNO = (TextBox)dr.FindControl("txtAdharCardNO");
            TextBox txtIFSC_Code = (TextBox)dr.FindControl("txtIFSC_Code");
            TextBox txtAccountNo = (TextBox)dr.FindControl("txtAccountNo");
            TextBox txtBankName = (TextBox)dr.FindControl("txtBankName");
            TextBox txtMobileNO = (TextBox)dr.FindControl("txtMobileNO");
            TextBox txtAmountOfProperty = (TextBox)dr.FindControl("txtAmountOfProperty");
            TextBox txtPeriodTime = (TextBox)dr.FindControl("txtPeriodTime");
            TextBox txtCopyOfAgreement = (TextBox)dr.FindControl("txtCopyOfAgreement");
            if (!string.IsNullOrEmpty(ddlhostelID.SelectedItem.Text) && !string.IsNullOrEmpty(txtOwnerName.Text))
            {

                inserted = dl.insertowner(txtOwnerName.Text, txtAddress.Text, txtPanCardNO.Text, txtAdharCardNO.Text, txtIFSC_Code.Text, txtAccountNo.Text, txtBankName.Text, txtMobileNO.Text, txtAmountOfProperty.Text, txtPeriodTime.Text, txtCopyOfAgreement.Text, ddlhostelID.SelectedValue);
                databind();
            }
        }
        if (Convert.ToInt32(inserted) > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Added !');", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
        }
    }
    protected void btnDel_Click(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            int inserted = dl.deleteowner(id);
            if (inserted > 0)
            {
                databind();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Deleted !');", true);
            }
        }

    }
}




