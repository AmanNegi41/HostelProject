using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AddonService : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            bindgrid();
            try
            {
                ddlservicetype.SelectedIndex = 1;
            }
            catch
            {
            }
            bindproperty();
        }
    }
    public void bindproperty()
    {
        DataTable dt = new DataTable();
        dt = dl.getpropertylist();
        if (dt.Rows.Count > 0)
        {
            DataRow dw = dt.NewRow();
            dw[0] = "0";
            dw[1] = "--Select Property--";
            dt.Rows.InsertAt(dw, 0);
            ddlhostalName.DataSource = dt;
            ddlhostalName.DataValueField = "PropertyID";
            ddlhostalName.DataTextField = "HostelName";
            ddlhostalName.DataBind();
        }
        else
        {
            ddlhostalName.DataSource = null;
            ddlhostalName.DataBind();
        }
    }

    private void bindgrid()
    {
        DataTable dt = new DataTable();
        dt = dl.getaddonservicelist();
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
            dt = dl.getservicedetailbyid(id);
            if (dt.Rows.Count > 0)
            {
                txtservicename.Text = dt.Rows[0]["ServiceName"].ToString();
                txtprice.Text = dt.Rows[0]["Price"].ToString();
                ddlhostalName.SelectedValue = dt.Rows[0]["HostelID"].ToString();
                ddlservicetype.SelectedValue = dt.Rows[0]["ServiceType"].ToString();
                ViewState["AddonServiceID"] = dt.Rows[0]["AddonServiceID"].ToString();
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
            int inserted = dl.deleteservicetypebyid(id);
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

        if (btnsubmit.Text == "Update")
        {
            int inserted = dl.updateaddonservicebyid(ddlhostalName.SelectedValue, ddlservicetype.SelectedValue, txtprice.Text, txtservicename.Text, ViewState["AddonServiceID"].ToString());
            if (inserted > 0)
            {
                clear();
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
            int inserted = dl.insertaddonservice(ddlhostalName.SelectedValue, ddlservicetype.SelectedValue, txtprice.Text, txtservicename.Text);
            if (inserted > 0)
            {
                clear();
                bindgrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Added !');", true);
            }
        }
    }

    private void clear()
    {
        ddlhostalName.SelectedIndex = -1;
        ddlservicetype.SelectedIndex = -1;
        txtprice.Text = "";
        txtservicename.Text = "";
    }
    protected void ddlservicetype_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlservicetype.SelectedItem.Text == "Electricity")
        {
            lblprice.Visible = false;
            txtprice.Visible = false;
        }
        else
        {
            lblprice.Visible = true;
            txtprice.Visible = true;
        }
    }
}

