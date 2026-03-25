using System;
using System.Data;
using System.Web.UI;

public partial class AdmissionForm : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            BindAdmissionList();
        }
    }

    public void BindAdmissionList()
    {
        DataTable dt = new DataTable();
        dt = dl.GetAdmissionList(Request.QueryString["ID"]);
        if (dt.Rows.Count > 0)
        {
            lblname.Text = dt.Rows[0]["TenantName"].ToString();
            lblpresentaddress.Text = dt.Rows[0]["localaddress"].ToString();
            lblpermanentaddress.Text = dt.Rows[0]["PermanentAddress"].ToString();
            lblphoneno.Text = dt.Rows[0]["PhoneNo"].ToString();
            lblemailid.Text = dt.Rows[0]["EmailID"].ToString();
            lblpropertyname.Text = dt.Rows[0]["Property"].ToString();
            lblroomtype.Text = dt.Rows[0]["RoomType"].ToString();
            lblroomno.Text = dt.Rows[0]["RoomNo"].ToString();
            lblbed.Text = dt.Rows[0]["Bed"].ToString();
            lblsecuritydeposite.Text = dt.Rows[0]["SecurityDeposit"].ToString();
            lbljoiningdate.Text = dt.Rows[0]["JoiningDate"].ToString();
        }
    }
}



