using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CategoryMaster : System.Web.UI.Page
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
            ddlhostel.DataSource = dt;
            ddlhostel.DataTextField = "HostelName";
            ddlhostel.DataValueField = "PropertyID";
            ddlhostel.DataBind();
        }
        else
        {
            ddlhostel.DataSource = null;
            ddlhostel.DataBind();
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
    private void bindgrid()
    {
        DataTable dt = new DataTable();
        dt = dl.getroomlist();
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
        try
        {
            LinkButton lnkbtn = sender as LinkButton;
            if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
            {
                int id = Convert.ToInt32(lnkbtn.CommandArgument);
                DataTable dt = new DataTable();
                dt = dl.getroomdetailbyid(id);
                if (dt.Rows.Count > 0)
                {
                    txtamenities.Text = dt.Rows[0]["Amenities"].ToString();
                    txtroomno.Text = dt.Rows[0]["RoomNo"].ToString();
                    ddlhostel.SelectedValue = dt.Rows[0]["HostalID"].ToString();
                    ddlroomtype.SelectedValue = dt.Rows[0]["RoomTypeID"].ToString();
                    ViewState["RoomID"] = dt.Rows[0]["RoomID"].ToString();
                    btnsubmit.Text = "Update";
                    ClientScript.RegisterStartupScript(GetType(), "", "showmodal();", true);
                }
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    protected void lnkdelete_Click(object sender, EventArgs e)
    {
        LinkButton lnkbtn = sender as LinkButton;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            int inserted = dl.deleteroombyid(id);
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
        try
        {
            string bedcount = "0";
            try
            {
                bedcount = dl.getbedcount(ddlroomtype.SelectedValue);
            }
            catch { }
            string alphabet = GetAlphabets(Convert.ToInt32(bedcount) - 1);
            alphabet = String.Join<char>(",", alphabet);
            if (btnsubmit.Text == "Update")
            {
                int inserted = dl.updateroomdetail(ddlroomtype.SelectedValue, ddlhostel.SelectedValue, txtroomno.Text, txtamenities.Text, ViewState["RoomID"].ToString());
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
                int inserted = dl.insertroomdetail(ddlhostel.SelectedValue, ddlroomtype.SelectedValue, txtamenities.Text, txtfoodprice.Text, txtpricewtfood.Text, txtroomno.Text);

                if (inserted > 0)
                {
                    string[] str = alphabet.Split(',');
                    for (int i = 0; i < str.Length; i++)
                    {
                        //int updated = dl.insertbed(txtroomno.Text + "-" + str[i], ddlroomtype.SelectedValue, ddlhostel.SelectedValue,txtroomno.Text);
                    }
                    clear();
                    bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Added !');", true);
                }
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    private void clear()
    {
        ddlhostel.SelectedIndex = -1;
        ddlroomtype.SelectedIndex = -1;
        txtroomno.Text = "";
        txtpricewtfood.Text = "";
        txtfoodprice.Text = "";
        txtamenities.Text = "";
    }
    protected void ddlroomtype_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindroomprice();
    }
    private void bindroomprice()
    {
        DataTable dt = new DataTable();
        dt = dl.getroomprice(ddlhostel.SelectedValue, ddlroomtype.SelectedValue);
        if (dt.Rows.Count > 0)
        {
            txtfoodprice.Text = dt.Rows[0]["PriceWithFood"].ToString();
            txtpricewtfood.Text = dt.Rows[0]["PriceWithoutFood"].ToString();
        }
        else
        {
            txtfoodprice.Text = "";
            txtpricewtfood.Text = "";
        }
    }
    private string GetAlphabets(int bedcount)
    {
        string strAlpha = "";
        for (int i = 65; i <= 65 + bedcount; i++) //
        {
            strAlpha += ((char)i).ToString();
        }
        return strAlpha;
    }
}

