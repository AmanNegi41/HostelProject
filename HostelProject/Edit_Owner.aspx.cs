using System;
using System.Data;
using System.Web.UI;
//using MLM.App_Code;


public partial class Edit_Owner : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!Page.IsPostBack)
        {
            if (Request.QueryString["temp"] != null)
            {
                BindTextBoxvalues(Request.QueryString["temp"].ToString());
            }
        }
        //if (Request.Cookies["NewMemberID"] != null)
        //{
        //    BindTextBoxvalues(Request.Cookies["NewMemberID"].Value);
        //    ViewState["ID"] = Request.Cookies["NewMemberID"].Value;
        //}


        //    databind();
        //    bindproperty();
        //}
    }

    private void BindTextBoxvalues(string id)
    {

        DataTable dt = new DataTable();
        dt = dl.getownerbyid(id);

        if (!String.IsNullOrEmpty(dt.Rows[0]["OwnerName"].ToString()))
        {
            txtOwnerName.Text = dt.Rows[0]["OwnerName"].ToString();
        }
        if (!String.IsNullOrEmpty(dt.Rows[0]["Address"].ToString()))
        {
            txtAddress.Text = dt.Rows[0]["Address"].ToString();
        }
        if (!String.IsNullOrEmpty(dt.Rows[0]["PanCardNO"].ToString()))
        {
            txtPanCardNO.Text = dt.Rows[0]["PanCardNO"].ToString();
        }
        if (!String.IsNullOrEmpty(dt.Rows[0]["AdharCardNO"].ToString()))
        {
            txtAdharCardNO.Text = dt.Rows[0]["AdharCardNO"].ToString();
        }
        if (!String.IsNullOrEmpty(dt.Rows[0]["IFSC_Code"].ToString()))
        {
            txtIFSC_Code.Text = dt.Rows[0]["IFSC_Code"].ToString();
        }
        if (!String.IsNullOrEmpty(dt.Rows[0]["AccountNo"].ToString()))
        {
            txtAccountNo.Text = dt.Rows[0]["AccountNo"].ToString();
        }
        if (!String.IsNullOrEmpty(dt.Rows[0]["BankName"].ToString()))
        {
            txtBankName.Text = dt.Rows[0]["BankName"].ToString();
        }
        if (!String.IsNullOrEmpty(dt.Rows[0]["MobileNO"].ToString()))
        {
            txtMobileNO.Text = dt.Rows[0]["MobileNO"].ToString();
        }
        if (!String.IsNullOrEmpty(dt.Rows[0]["AmountOfProperty"].ToString()))
        {
            txtAmountOfProperty.Text = dt.Rows[0]["AmountOfProperty"].ToString();
        }
        if (!String.IsNullOrEmpty(dt.Rows[0]["PeriodTime"].ToString()))
        {
            txtPeriodTime.Text = dt.Rows[0]["PeriodTime"].ToString();
        }
        if (!String.IsNullOrEmpty(dt.Rows[0]["CopyOfAgreement"].ToString()))
        {
            txtCopyOfAgreement.Text = dt.Rows[0]["CopyOfAgreement"].ToString();

        }

    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            //    ViewState["ID"] = Request.QueryString["temp"].ToString();
            //    if (ViewState["ID"] != null)
            //    {
            int inserted = dl.UpdateOwner(txtOwnerName.Text, txtAddress.Text, txtPanCardNO.Text, txtAdharCardNO.Text, txtIFSC_Code.Text, txtAccountNo.Text, txtBankName.Text, txtMobileNO.Text, txtAmountOfProperty.Text, txtPeriodTime.Text, txtCopyOfAgreement.Text, Request.QueryString["temp"].ToString());
            if (inserted > 0)
            {
                btnUpdate.Visible = false;
            }

            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
            }
            Response.Redirect("Owner.aspx");
        }

        catch { }
    }
}





