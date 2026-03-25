using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Roomrate : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            bindgrid();
            bindroomtype();
            bindproperty();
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
            ddlproperty.DataSource = dt;
            ddlproperty.DataTextField = "HostelName";
            ddlproperty.DataValueField = "PropertyID";
            ddlproperty.DataBind();
        }
        else
        {
            ddlproperty.DataSource = null;
            ddlproperty.DataBind();
        }
    }

    private void bindroomtype()
    {
        DataTable dt = new DataTable();
        dt = dl.getroomtypelist();
        if (dt.Rows.Count > 0)
        {
            DataRow dw = dt.NewRow();
            dw[0] = "0";
            dw[1] = "--Select Type--";
            dt.Rows.InsertAt(dw, 0);
            ddlroomtype.DataSource = dt;
            ddlroomtype.DataTextField = "RoomName";
            ddlroomtype.DataValueField = "RoomTypeID";
            ddlroomtype.DataBind();
        }
        else
        {
            ddlroomtype.DataSource = null;
            ddlroomtype.DataBind();
        }
    }

    protected void lnksale_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtn = sender as LinkButton;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            DataTable dt = new DataTable();
            dt = dl.getroomratebyid(id);

            if (dt.Rows.Count > 0)
            {
                ViewState["RoomRateID"] = dt.Rows[0]["RoomRateID"].ToString();
                ddlroomtype.SelectedValue = dt.Rows[0]["RoomTypeID"].ToString();
                ddlproperty.SelectedValue = dt.Rows[0]["PropertyID"].ToString();
                txtpricewithfood.Text = dt.Rows[0]["PriceWithFood"].ToString();
                txtpricewithoutfood.Text = dt.Rows[0]["PriceWithoutFood"].ToString();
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
            int inserted = dl.deleteroomratebyid(id);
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
        decimal pricefood = 0, pricewtfood = 0;
        if (!string.IsNullOrEmpty(txtpricewithfood.Text))
        {
            pricefood = Convert.ToDecimal(txtpricewithfood.Text);
        }
        if (!string.IsNullOrEmpty(txtpricewithoutfood.Text))
        {
            pricewtfood = Convert.ToDecimal(txtpricewithoutfood.Text);
        }
        if (btnsubmit.Text == "Update")
        {
            if (ViewState["RoomRateID"] != null)
            {
                int inserted = dl.updateroomrate(ddlroomtype.SelectedValue, ddlproperty.SelectedValue, pricefood, pricewtfood, ViewState["RoomRateID"].ToString());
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
        }
        else
        {
            int inserted = dl.insertroomrate(ddlroomtype.SelectedValue, ddlproperty.SelectedValue, pricefood, pricewtfood);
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

    public void bindgrid()
    {
        DataTable dt = new DataTable();
        dt = dl.getroomratelist();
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

    private void clear()
    {
        ddlproperty.SelectedIndex = 0;
        ddlroomtype.SelectedIndex = 0;
        txtpricewithfood.Text = "";
        txtpricewithoutfood.Text = "";
    }
}



