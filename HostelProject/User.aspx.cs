using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class User : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            bindHostel();
            bindgrid();
            btnSubmit.Visible = true;
        }
    }
    public void bindHostel()
    {
        DataTable dt = new DataTable();
        dt = dl.getpropertylist();
        if (dt.Rows.Count > 0)
        {
            DataRow dw = dt.NewRow();
            dw[0] = "0";
            dw[1] = "--Select Hostel--";
            dt.Rows.InsertAt(dw, 0);
            ddlHostels.DataSource = dt;
            ddlHostels.DataValueField = "PropertyID";
            ddlHostels.DataTextField = "PropertyName";
            ddlHostels.DataBind();
        }
    }
    public void bindgrid()
    {
        DataTable dt = new DataTable();
        dt = dl.getUser();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {

        if (!String.IsNullOrEmpty(txtName.Text))
        {
            DataTable dtuser = new DataTable();
            if (btnSubmit.Text == "Update")
            {
                int inserted = dl.updateUserbyid(txtName.Text, txtPhoneNumber.Text, txtemailID.Text, txtPassword.Text, Request.Cookies["AdminID"].Value, ddlHostels.SelectedValue, ViewState["UserID"].ToString());
                if (inserted > 0)
                {
                    btnSubmit.Text = "Submit";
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
                int inserted = dl.insertUser(txtName.Text, txtPhoneNumber.Text, txtemailID.Text, txtPassword.Text, Request.Cookies["AdminID"].Value, ddlHostels.SelectedValue);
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
        txtPasswordConfimation.Text = "";
        txtName.Text = "";
        txtPhoneNumber.Text = "";
        txtemailID.Text = "";
        txtPassword.Text = "";
        //cbRegionalUser.Checked = false;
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
            dt = dl.getUsereditbyid(id);
            if (dt.Rows.Count > 0)
            {
                ddlHostels.SelectedValue = dt.Rows[0]["HostalId"].ToString();
                txtName.Text = dt.Rows[0]["Name"].ToString();
                txtPhoneNumber.Text = dt.Rows[0]["PhoneNumber"].ToString();
                // txtUserID.Text = dt.Rows[0]["UserID"].ToString();
                txtPassword.Text = dt.Rows[0]["pwd"].ToString();
                txtemailID.Text = dt.Rows[0]["EmailID"].ToString();
                btnSubmit.Text = "Update";
                ViewState["UserID"] = dt.Rows[0]["UserID"].ToString();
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
            int inserted = dl.deleteUser(id);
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