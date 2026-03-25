using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Notice : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            bindgrid();
            bindHostel();
            btnSubmit.Visible = true;
            btnUpdate.Visible = false;
        }
    }
    public void bindgrid()
    {
        DataTable dt = new DataTable();
        dt = dl.GetNotice();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
    public void bindRoomNo()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dl.GetRoomNoByHostel(ddlHostelID.SelectedValue);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr[0] = "0";
                dr[1] = "--Select Room No--";
                dt.Rows.InsertAt(dr, 0);
                ddlRoomNo.DataSource = dt;
                ddlRoomNo.DataValueField = "RoomID";
                ddlRoomNo.DataTextField = "RoomNo";
                ddlRoomNo.DataBind();
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    public void bindHostel()
    {
        DataTable dt = new DataTable();
        dt = dl.getpropertylist();
        if (dt.Rows.Count > 0)
        {
            DataRow dr = dt.NewRow();
            dr[0] = "0";
            dr[1] = "--Select Property--";
            dt.Rows.InsertAt(dr, 0);
            ddlHostelID.DataSource = dt;
            ddlHostelID.DataValueField = "PropertyID";
            ddlHostelID.DataTextField = "PropertyName";
            ddlHostelID.DataBind();
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {

            if (!String.IsNullOrEmpty(txtName.Text))
            {
                DateTime dtdateOfLeaving = DateTime.Now;
                try
                {
                    dtdateOfLeaving = DateTime.ParseExact(txtdateOfLeaving.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                catch { }

                if (btnSubmit.Text == "Update")
                {
                    int inserted = dl.UpdateNotice(ddlHostelID.SelectedValue, ddlRoomNo.SelectedValue, txtName.Text, txtnotice.Text, dtdateOfLeaving, ddlreason.SelectedItem.Text, ViewState["NoticeID"].ToString());
                    if (inserted > 0)
                    {
                        ViewState["NoticeID"] = null;
                        btnSubmit.Text = "Save";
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
                    int inserted = dl.InsertNotice(ddlHostelID.SelectedValue, ddlRoomNo.SelectedValue, txtName.Text, txtnotice.Text, dtdateOfLeaving, ddlreason.SelectedItem.Text);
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
        catch (Exception)
        {

            throw;
        }
    }
    public void clear()
    {
        btnSubmit.Visible = true;
        btnUpdate.Visible = false;
        txtName.Text = "";
        //txtroomNo.Text = "";
        txtnotice.Text = "";
        txtdateOfLeaving.Text = "";
    }
    protected void btnCAncel_Click(object sender, EventArgs e)
    {
        clear();
    }
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        try
        {
            if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
            {
                int id = Convert.ToInt32(lnkbtn.CommandArgument);
                DataTable dt = new DataTable();
                dt = dl.EditNotice(id);
                if (dt.Rows.Count > 0)
                {
                    ddlHostelID.SelectedValue = dt.Rows[0]["PropertyID"].ToString();
                    ddlRoomNo.SelectedValue = dt.Rows[0]["RoomNo"].ToString();
                    txtName.Text = dt.Rows[0]["Name"].ToString();
                    txtnotice.Text = dt.Rows[0]["Notice"].ToString();
                    txtdateOfLeaving.Text = dt.Rows[0]["Date"].ToString();
                    ddlreason.SelectedItem.Text = dt.Rows[0]["ReasonforLeaving"].ToString();
                    btnSubmit.Text = "Update";
                    ViewState["NoticeID"] = dt.Rows[0]["NoticeID"].ToString();

                    ClientScript.RegisterStartupScript(GetType(), "", "showmodal();", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Edited !');", true);
                }
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    protected void btnDel_Click(object sender, EventArgs e)
    {
        try
        {

            Button lnkbtn = sender as Button;
            if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
            {
                int id = Convert.ToInt32(lnkbtn.CommandArgument);
                int inserted = dl.DeleteNotice(id);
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

    protected void ddlHostelID_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindRoomNo();
    }

}