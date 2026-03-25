using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class VerifyMembers : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            bindgrid();
        }
    }

    private void bindgrid()
    {
        DataTable dt = new DataTable();
        dt = dl.GetMembers();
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
    protected void lnksale_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtn = sender as LinkButton;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            DataTable dt = new DataTable();
            dt = dl.getmembersByID(id);
            if (dt.Rows.Count > 0)
            {

                txtname.Text = dt.Rows[0]["Name"].ToString();
                txtnumber.Text = dt.Rows[0]["Number"].ToString();
                ViewState["DisctID"] = dt.Rows[0]["ID"].ToString();
                btnsubmit.Text = "Update";
                ClientScript.RegisterStartupScript(GetType(), "", "showmodal();", true);
            }
        }
    }
    protected void lnkdelete_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtn = sender as LinkButton;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            int inserted = dl.deletemembersbyid(id);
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
    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        string Name = ""; string Number = "";
        try
        {
            if (!string.IsNullOrEmpty(txtname.Text))
            {
                Name = txtname.Text;
            }
        }
        catch { }
        try
        {
            if (!string.IsNullOrEmpty(txtnumber.Text))
            {
                Number = txtnumber.Text;
            }
        }
        catch { }

        if (btnsubmit.Text == "Update")
        {
            int inserted = dl.updateMembersbyid(Name, Number, ViewState["ID"].ToString());
            if (inserted > 0)
            {

                btnsubmit.Text = "Submit";
                bindgrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Updated !');", true);
            }
        }
        else
        {
            int inserted = dl.insertMembers(txtname.Text, txtnumber.Text);
            if (inserted > 0)
            {
                bindgrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Added !');", true);
            }
        }
    }
}




















