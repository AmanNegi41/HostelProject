using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LeaveMaster : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            btnsubmit.Visible = true;
            btnUpdate.Visible = false;
            bindHostel();
            bindgrid();
            // bindTenant();
        }
    }
    public void bindgrid()
    {
        DataTable dt = new DataTable();
        dt = dl.getleave();
        gvdata.DataSource = dt;
        gvdata.DataBind();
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
    private void bindTenant()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dl.getBindTenant(ddlRoomNo.SelectedValue);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr[0] = "0";
                dr[1] = "--Select Name--";
                dt.Rows.InsertAt(dr, 0);
                ddltenantName.DataSource = dt;
                ddltenantName.DataValueField = "NewJoiningID";
                ddltenantName.DataTextField = "TenantName";
                ddltenantName.DataBind();
            }
            else
            {
                ddltenantName.DataSource = null;
                // ddlName.DataBind();
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    private void bindbed()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dl.getbedbyRoomNo(ddlRoomNo.SelectedValue, ddlHostelID.SelectedValue);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr[0] = "0";
                dr[1] = "--Select Bed--";
                dt.Rows.InsertAt(dr, 0);
                ddlBed.DataSource = dt;
                ddlBed.DataValueField = "BedID";
                ddlBed.DataTextField = "BedName";
                ddlBed.DataBind();
            }
            else
            {
                ddlBed.DataSource = null;
                ddlBed.DataBind();
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    private void bindName()
    {
        try
        {
            DataTable dt = new DataTable();
            int bed = Convert.ToInt32(ddlBed.SelectedItem.Text);
            dt = dl.getBedByTenantName(bed);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr[0] = "0";
                dr[1] = "--Select Name--";
                dt.Rows.InsertAt(dr, 0);
                ddltenantName.DataSource = dt;
                ddltenantName.DataValueField = "NewJoiningID";
                ddltenantName.DataTextField = "TenantName";
                ddltenantName.DataBind();
            }
            else
            {
                ddltenantName.DataSource = null;
                // ddlName.DataBind();
            }
        }
        catch (Exception)
        {
            throw;
        }
    }
    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        DateTime dtDate = DateTime.Now;
        if (!String.IsNullOrEmpty(ddlHostelID.SelectedValue))
        {
            DataTable dtuser = new DataTable();
            try
            {
                dtDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                //dtValidTo = DateTime.ParseExact(txtValidTo.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            catch
            { }
            int inserted = dl.insertleave(ddlHostelID.SelectedValue, ddlRoomNo.SelectedValue, ddlBed.SelectedValue, ddltenantName.SelectedValue, dtDate, txtNumber.Text);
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
    public void clear()
    {
        btnsubmit.Visible = true;
        btnUpdate.Visible = false;

        //ddlHostelID.SelectedIndex = 0;
        //ddlRoomNo.SelectedIndex = 0;
        //ddlName.SelectedIndex = 0;
        //ddlBed.SelectedIndex = 0;
        //ddltenantName.SelectedIndex = 0;
        //txtDate.Text = "";
        //txtNumber.Text= "";

    }
    protected void btnDel_Click1(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            int inserted = dl.deleteLeave(id);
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
    protected void btnEdit_Click1(object sender, EventArgs e)
    {
        try
        {
            Button lnkbtn = sender as Button;
            if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
            {
                int id = Convert.ToInt32(lnkbtn.CommandArgument);
                DataTable dt = new DataTable();
                dt = dl.editleave(id);
                if (dt.Rows.Count > 0)
                {
                    ddlHostelID.SelectedValue = dt.Rows[0]["PropertyID"].ToString();
                    ddlRoomNo.SelectedValue = dt.Rows[0]["RoomNo"].ToString();
                    ddlBed.SelectedValue = dt.Rows[0]["tenantbed"].ToString();
                    ddltenantName.SelectedItem.Text = dt.Rows[0]["TenantName"].ToString();
                    txtDate.Text = dt.Rows[0]["DateOfLeaving"].ToString();
                    txtNumber.Text = dt.Rows[0]["NumberOfDay"].ToString();
                    btnsubmit.Visible = false;
                    btnUpdate.Visible = true;
                    ViewState["Leave_id"] = dt.Rows[0]["Leave_id"].ToString();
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
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        DateTime dtDate = DateTime.Now;
        try
        {
            dtDate = DateTime.ParseExact(txtDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            //dtValidTo = DateTime.ParseExact(txtValidTo.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
        catch
        { }
        int inserted = dl.updateLeave(ddlHostelID.SelectedValue, ddlRoomNo.SelectedValue, ddlBed.SelectedValue, ddltenantName.SelectedValue, dtDate, txtNumber.Text, ViewState["Leave_id"].ToString());
        if (inserted > 0)
        {
            btnsubmit.Visible = true;
            btnUpdate.Visible = false;
            clear();
            bindgrid();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
        }
    }
    protected void ddlHostelID_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindRoomNo();

    }
    protected void ddlRoomNo_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindbed();
    }

    protected void ddlBed_SelectedIndexChanged(object sender, EventArgs e)
    {
        //        bindTenant();
        bindName();
    }
}