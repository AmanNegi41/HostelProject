using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ShowBedStatus : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    string name = "";
    string occupiedbed = "";
    string Emptybed = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        name = Request.QueryString["Temp"].ToString();
        occupiedbed = Request.QueryString["Temp"].ToString();
        Emptybed = Request.QueryString["Temp"].ToString();

        if (!Page.IsPostBack)
        {
            if (Request.QueryString["Temp"].ToString() == "Totalbed")
            {
                SHowtotalbed();
            }
            if (Request.QueryString["Temp"].ToString() == "occupied")
            {
                showoccupiedbed();
            }
            if (Request.QueryString["Temp"].ToString() == "Empty")
            {
                showEmptyBeds();
            }
            bindHostel();
            SHowtotalbed();
            showoccupiedbed();
            showEmptyBeds();
        }
    }
    public void SHowtotalbed()
    {
        if (name == "Totalbed")
        {
            bindrepeater1();
        }
    }
    public void showoccupiedbed()
    {
        if (occupiedbed == "occupied")
        {
            ddlBedsStatus.SelectedValue = "2";
            ddlHostels_SelectedIndexChanged(ddlHostels, EventArgs.Empty);
            bindrepeater1();
            //            ddlHostels_SelectedIndexChanged(ddlHostels, e);       
        }
    }
    public void showEmptyBeds()
    {
        if (Emptybed == "Empty")
        {
            ddlBedsStatus.SelectedValue = "3";
            ddlHostels_SelectedIndexChanged(ddlHostels, EventArgs.Empty);
            bindrepeater1();
            //            ddlHostels_SelectedIndexChanged(ddlHostels, e);       
        }
    }
    private void bindrepeater1()
    {
        DataTable dt = new DataTable();
        dt = dl.getbedstatus();
        if (dt.Rows.Count > 0)
        {
            rptrmain.DataSource = dt;
            rptrmain.DataBind();
        }
        else
        {
            rptrmain.DataSource = null;
            rptrmain.DataBind();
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
            dw[1] = "--Select Property--";
            dt.Rows.InsertAt(dw, 0);
            ddlHostels.DataSource = dt;
            ddlHostels.DataTextField = "PropertyName";
            ddlHostels.DataValueField = "PropertyID";
            ddlHostels.DataBind();
        }
        else
        {
            ddlHostels.DataSource = null;
            ddlHostels.DataBind();
        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        dt = dl.GetStatusByID(ddlHostels.SelectedValue, txtroomno.Text);
        if (dt.Rows.Count > 0)
        {
            rptrmain.DataSource = dt;
            rptrmain.DataBind();

        }
        else
        {
            rptrmain.DataSource = null;
            rptrmain.DataBind();
        }
    }
    public void clear()
    {
        ddlHostels.SelectedIndex = -1;
        ddlBedsStatus.SelectedIndex = -1;
    }
    protected void btnCAncel_Click(object sender, EventArgs e)
    {
        clear();
    }
    protected void ddlHostels_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            bindrepeater();
            //bindrepeater1();
            //  BindRoom();
        }
        catch { }
    }
    private void bindrepeater()
    {
        DataTable dt = new DataTable();
        dt = dl.getbedstatusbyid(ddlHostels.SelectedValue);
        if (dt.Rows.Count > 0)
        {
            rptrmain.DataSource = dt;
            rptrmain.DataBind();
        }
        else
        {
            rptrmain.DataSource = null;
            rptrmain.DataBind();
        }
    }
    protected void rptrmain_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        try
        {
            Control ctl = e.Item.FindControl("rptrsubmain");
            Repeater rptr = (Repeater)ctl;
            Control ctl1 = e.Item.FindControl("hfroomtypeid");
            HiddenField hfroomtypectl = (HiddenField)ctl1;
            Control ctl2 = e.Item.FindControl("hfhostelid");
            HiddenField hfhostelidctl = (HiddenField)ctl2;
            DataTable dtbed = new DataTable();
            if (ddlBedsStatus.SelectedValue == "0")
            {
                dtbed = bindbedsatus(hfroomtypectl.Value, hfhostelidctl.Value);
                rptr.DataSource = dtbed;
                rptr.DataBind();
            }
            else if (ddlBedsStatus.SelectedValue == "1")
            {
                dtbed = bindbedbysatus(hfroomtypectl.Value, hfhostelidctl.Value, "0");
                rptr.DataSource = dtbed;
                rptr.DataBind();
            }
            else if (ddlBedsStatus.SelectedValue == "2")
            {
                dtbed = bindbedbysatus(hfroomtypectl.Value, hfhostelidctl.Value, "1");
                rptr.DataSource = dtbed;
                rptr.DataBind();
            }
            else if (ddlBedsStatus.SelectedValue == "3")
            {
                dtbed = bindbedbysatus(hfroomtypectl.Value, hfhostelidctl.Value, "2");
                rptr.DataSource = dtbed;
                rptr.DataBind();
            }
        }
        catch { }
    }
    private DataTable bindbedbysatus(string roomtypeid, string hostelid, string status)
    {
        DataTable dt = new DataTable();
        dt = dl.getbedbysatus(roomtypeid, hostelid, status);
        return dt;

    }
    private DataTable bindbedsatus(string roomid, string hostelid)
    {
        DataTable dt = new DataTable();
        dt = dl.getbedsatus(roomid, hostelid);
        return dt;
    }
    protected void ddlBedsStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            bindrepeater1();
        }
        catch { }
    }
}