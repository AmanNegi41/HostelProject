using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class Complaints : System.Web.UI.Page
{

    //DataLayer dl = new DataLayer();
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            btnsubmit.Visible = true;
            btnUpdate.Visible = false;
            bindHostel();
            bindgrid();
        }
    }
    public void bindgrid()
    {
        DataTable dt = new DataTable();
        dt = dl.getComplaints();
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

    private void bindName()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dl.getNameByRoomNo(ddlRoomNo.SelectedValue);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr[0] = "0";
                dr[1] = "--Select Name--";
                dt.Rows.InsertAt(dr, 0);
                ddlName.DataSource = dt;
                ddlName.DataValueField = "NewJoiningID";
                ddlName.DataTextField = "TenantName";
                ddlName.DataBind();
            }
            else
            {
                ddlName.DataSource = null;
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
            int inserted = dl.insertComplaints(ddlHostelID.SelectedValue, ddlRoomNo.SelectedValue, ddlName.SelectedValue, txtComplaints.Text, txtSubject.Text, ddlPriority.SelectedItem.Text, dtDate);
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

        ddlHostelID.SelectedIndex = 0;
        ddlRoomNo.SelectedIndex = 0;
        //ddlName.SelectedIndex = 0;
        ddlPriority.SelectedIndex = 0;
        txtComplaints.Text = "";
        txtSubject.Text = "";
        ddlPriority.SelectedIndex = 0;
        txtDate.Text = "";
    }
    protected void btnDel_Click1(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            int inserted = dl.deleteComplains(id);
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
                dt = dl.EditComplains(id);
                if (dt.Rows.Count > 0)
                {
                    ddlHostelID.SelectedValue = dt.Rows[0]["PropertyID"].ToString();
                    ddlRoomNo.SelectedValue = dt.Rows[0]["RoomNo"].ToString();
                    ddlName.SelectedValue = dt.Rows[0]["Name"].ToString();
                    txtComplaints.Text = dt.Rows[0]["Complaints"].ToString();
                    txtSubject.Text = dt.Rows[0]["Subject"].ToString();
                    ddlPriority.SelectedValue = dt.Rows[0]["Priority"].ToString();
                    txtDate.Text = dt.Rows[0]["ComplaintsDate"].ToString();

                    btnsubmit.Visible = false;
                    btnUpdate.Visible = true;
                    ViewState["ComplaintsID"] = dt.Rows[0]["ComplaintsID"].ToString();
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
        int inserted = dl.updateComplains(ddlHostelID.SelectedValue, ddlRoomNo.SelectedValue, ddlName.SelectedValue, txtComplaints.Text, txtSubject.Text, ddlPriority.SelectedItem.Text, dtDate, ViewState["ComplaintsID"].ToString());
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
        bindName();
    }
}