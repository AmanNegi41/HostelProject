using System;
using System.Data;
using System.Web.UI;

public partial class SecurityPassbook : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            BindData();
            bindgrid();
        }
    }

    private void bindgrid()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dl.GetTenantSecuritybyID(Request.QueryString["ID"].ToString());
            gvdata.DataSource = dt;
            gvdata.DataBind();
        }
        catch { }
    }
    public void BindData()
    {
        DataTable dt = new DataTable();
        dt = dl.GetTenantListbyID(Request.QueryString["ID"].ToString());
        if (dt.Rows.Count > 0)
        {
            if (!String.IsNullOrEmpty(dt.Rows[0]["TenantName"].ToString()))
            {
                txtusername.Text = dt.Rows[0]["TenantName"].ToString();
            }
            if (!String.IsNullOrEmpty(dt.Rows[0]["PhoneNo1"].ToString()))
            {
                txtusermobile.Text = dt.Rows[0]["PhoneNo1"].ToString();
            }
        }
    }
}
