using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RoomType : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            bindgrid();
            //  bindRooms();
            BindHostel();
        }
    }
    private void bindgrid()
    {
        DataTable dt = new DataTable();
        dt = dl.GetRoomDetails1(Request.QueryString["temp"]);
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
    private void BindHostel()
    {
        DataTable dt = new DataTable();
        dt = dl.getpropertylist();
        if (dt.Rows.Count > 0)
        {
            DataRow dw = dt.NewRow();
            dw[0] = "0";
            dw[1] = "--Select Hostel--";
            dt.Rows.InsertAt(dw, 0);
            ddlhostel.DataSource = dt;
            ddlhostel.DataTextField = "propertyName";
            ddlhostel.DataValueField = "PropertyID";
            ddlhostel.DataBind();
        }
        else
        {
            ddlhostel.DataSource = null;
            ddlhostel.DataBind();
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
                dt = dl.GetRoomByID(id);
                if (dt.Rows.Count > 0)
                {
                    ddlhostel.SelectedValue = dt.Rows[0]["HostelId"].ToString();
                    ddlRoomType.SelectedItem.Text = dt.Rows[0]["RoomTypeName"].ToString();
                    txtroomNo.ReadOnly = true;
                    txtroomNo.Text = dt.Rows[0]["RoomNo"].ToString();
                    txtbedcount.Text = dt.Rows[0]["Bed"].ToString();
                    txtpricewithfood.Text = dt.Rows[0]["pricewithfood"].ToString();
                    txtpricewithoutfood.Text = dt.Rows[0]["pricewithoutfood"].ToString();
                    txtdescription.Text = dt.Rows[0]["description"].ToString();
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
        try
        {
            LinkButton lnkbtn = sender as LinkButton;
            if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
            {
                int id = Convert.ToInt32(lnkbtn.CommandArgument);
                int inserted = dl.deleteroomtypebyid(id);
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
    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        try
        {
            int propertyID = Convert.ToInt32(ddlhostel.SelectedValue);
            if (btnsubmit.Text == "Update")
            {
                int inserted = dl.updateRoom(propertyID, ddlRoomType.SelectedItem.Text, txtroomNo.Text, txtbedcount.Text, txtpricewithfood.Text, txtpricewithoutfood.Text, txtdescription.Text, ViewState["RoomID"].ToString());
                if (inserted > 0)
                {
                    for (int i = 0; i < Convert.ToInt32(txtbedcount.Text); i++)
                    {
                        int updated = dl.insertbed((i + 1).ToString(), ViewState["RoomID"].ToString(), ddlhostel.SelectedValue);
                    }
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
                string inserted = dl.InsertRoom(propertyID, ddlRoomType.SelectedItem.Text, txtroomNo.Text, txtbedcount.Text, txtpricewithfood.Text, txtpricewithoutfood.Text, txtdescription.Text);

                if (Convert.ToInt32(inserted) > 0)
                {
                    for (int i = 0; i < Convert.ToInt32(txtbedcount.Text); i++)
                    {
                        int updated = dl.insertbed((i + 1).ToString(), inserted, ddlhostel.SelectedValue);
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
        txtbedcount.Text = "";
        ddlhostel.SelectedIndex = 0;
        txtdescription.Text = "";
        txtpricewithfood.Text = "";
        txtpricewithoutfood.Text = "";
        txtroomNo.Text = "";
        ddlRoomType.SelectedIndex = 0;
    }

}