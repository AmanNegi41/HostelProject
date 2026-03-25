using System;
using System.Data;
using System.Globalization;
using System.Web.UI;


public partial class Edit_TenantList : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();

    protected void Page_Load(object sender, EventArgs e)
    {
        //bindgrid();

        if (!Page.IsPostBack)
        {
            if (Request.QueryString["temp"] != null)
            {
                BindTextBoxvalues(Request.QueryString["temp"].ToString());

            }
            bindstate();
        }
        //if (!IsPostBack)
        //{

        //    if (Request.QueryString["temp"] != null)
        //    {
        //        BindTextBoxvalues(Request.QueryString["temp"].ToString());
        //        ViewState["ID"] = Request.QueryString["temp"].ToString();
        //    }
        //    if (Request.Cookies["NewJoiningID"] != null)
        //    {
        //        BindTextBoxvalues(Request.Cookies["NewJoiningID"].Value);
        //        ViewState["ID"] = Request.Cookies["NewJoiningID"].Value;

        //    }
        //}
    }


    private void bindstate()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dl.getstatebycontryid();
            if (dt.Rows.Count > 0)
            {
                ddlstate.DataSource = dt;
                ddlstate.DataTextField = "name";
                ddlstate.DataValueField = "id";
                ddlstate.DataBind();
            }
        }
        catch { }
    }
    private void BindTextBoxvalues(string id)
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dl.EditTenantList(id);

            if (!String.IsNullOrEmpty(dt.Rows[0]["TenantName"].ToString()))
            {
                txtTenantName.Text = dt.Rows[0]["TenantName"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["DOB1"].ToString()))
            {
                txtDOB.Text = dt.Rows[0]["DOB1"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["Age"].ToString()))
            {
                txtAge.Text = dt.Rows[0]["Age"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["Gender"].ToString()))
            {
                txtGender.Text = dt.Rows[0]["Gender"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["PhoneNo1"].ToString()))
            {
                txtMobileNumber.Text = dt.Rows[0]["PhoneNo1"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["PhoneNo2"].ToString()))
            {
                txtPhoneNumber.Text = dt.Rows[0]["PhoneNo2"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["EmailID"].ToString()))
            {
                txtEmailID.Text = dt.Rows[0]["EmailID"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["FathersName"].ToString()))
            {
                txtFathersName.Text = dt.Rows[0]["FathersName"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["Occupation"].ToString()))
            {
                ddloccupation.SelectedValue = dt.Rows[0]["Occupation"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["ContactNo1"].ToString()))
            {
                txtMobileNumber1.Text = dt.Rows[0]["ContactNo1"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["ContactNo2"].ToString()))
            {
                txtPhoneNumber1.Text = dt.Rows[0]["ContactNo2"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["PurposeinDelhi"].ToString()))
            {
                ddlpurpose.SelectedValue = dt.Rows[0]["PurposeinDelhi"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["Location"].ToString()))
            {
                txtNameofCollege.Text = dt.Rows[0]["Location"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["Nationality"].ToString()))
            {
                ddlCountry.SelectedValue = dt.Rows[0]["Nationality"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["State"].ToString()))
            {
                ddlstate.SelectedValue = dt.Rows[0]["State"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["Distt"].ToString()))
            {
                ddldistt.SelectedValue = dt.Rows[0]["Distt"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["Tehsil"].ToString()))
            {
                txtTehsil.Text = dt.Rows[0]["Tehsil"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["PS"].ToString()))
            {
                txtPS.Text = dt.Rows[0]["PS"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["Village"].ToString()))
            {
                txtVillage.Text = dt.Rows[0]["Village"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["HNo"].ToString()))
            {
                txtHNo.Text = dt.Rows[0]["HNo"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["IDProof"].ToString()))
            {
                ddladdressidproof.SelectedValue = dt.Rows[0]["IDProof"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["Descriptions"].ToString()))
            {
                txtDescription.Text = dt.Rows[0]["Descriptions"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["AccountName"].ToString()))
            {
                txtAccountName.Text = dt.Rows[0]["AccountName"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["BankName"].ToString()))
            {
                txtBankName.Text = dt.Rows[0]["BankName"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["BranchName"].ToString()))
            {
                txtBranchName.Text = dt.Rows[0]["BranchName"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["IFSCCode"].ToString()))
            {
                txtIFSCCode.Text = dt.Rows[0]["IFSCCode"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["AccountNo"].ToString()))
            {
                txtAccountNo.Text = dt.Rows[0]["AccountNo"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["Remark"].ToString()))
            {
                txtRemark.Text = dt.Rows[0]["Remark"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["RentBillNumber"].ToString()))
            {
                txtInvoiceNumber.Text = dt.Rows[0]["RentBillNumber"].ToString();
            }
        }
        catch { }
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {

        DateTime dtdob = DateTime.Now;

        try
        {
            dtdob = DateTime.ParseExact(txtDOB.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
        catch
        { }

        int inserted = dl.updateTenantList(txtTenantName.Text, dtdob, txtAge.Text, txtGender.Text, txtMobileNumber.Text, txtPhoneNumber.Text, txtEmailID.Text, txtFathersName.Text, ddloccupation.SelectedValue, txtMobileNumber1.Text, txtPhoneNumber1.Text, ddlpurpose.SelectedValue, txtNameofCollege.Text, ddlCountry.SelectedValue, ddlstate.SelectedValue, ddldistt.SelectedValue, txtTehsil.Text, txtPS.Text, txtVillage.Text, txtHNo.Text, ddladdressidproof.SelectedValue, txtDescription.Text, txtAccountName.Text, txtBankName.Text, txtBranchName.Text, txtAccountNo.Text, txtIFSCCode.Text, txtRemark.Text, txtInvoiceNumber.Text, Request.QueryString["temp"].ToString());
        if (inserted > 0)
        {
            btnUpdate.Visible = false;
        }

        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
        }
        Response.Redirect("TenantList.aspx");
    }


    protected void ddlstate_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dl.bindcity(ddlstate.SelectedValue);
            if (dt.Rows.Count > 0)
            {
                ddldistt.DataSource = dt;
                ddldistt.DataTextField = "name";
                ddldistt.DataValueField = "id";
                ddldistt.DataBind();
            }
        }
        catch { }
    }
}

