using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Discount : System.Web.UI.Page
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
        dt = dl.getdiscountlist();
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
            dt = dl.getdiscountbtid(id);
            if (dt.Rows.Count > 0)
            {

                txtdiscount.Text = dt.Rows[0]["Discount"].ToString();
                if (dt.Rows[0]["DiscountType"].ToString().Trim() == "Percentage")
                {
                    rbpercentage.Checked = true;
                }
                else if (dt.Rows[0]["DiscountType"].ToString().Trim() == "Amount")
                {
                    rbamount.Checked = true;
                }
                ViewState["DisctID"] = dt.Rows[0]["DiscountID"].ToString();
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
            int inserted = dl.deletediscountbyid(id);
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
        string discount = ""; string discounttype = "";
        try
        {
            if (!string.IsNullOrEmpty(txtdiscount.Text))
            {
                discount = txtdiscount.Text;
            }
        }
        catch { }
        if (rbpercentage.Checked == true)
        {
            discounttype = rbpercentage.Text;
        }
        else if (rbamount.Checked == true)
        {
            discounttype = rbamount.Text;
        }
        if (btnsubmit.Text == "Update")
        {
            int inserted = dl.updatediscountbyid(discounttype, discount, ViewState["DisctID"].ToString());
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
            int inserted = dl.insertdiscount(discounttype, discount);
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
        rbamount.Checked = false;
        rbpercentage.Checked = false;
        txtdiscount.Text = "";
    }
}

