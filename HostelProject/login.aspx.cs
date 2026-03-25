using System;
using System.Data;

public partial class Cp_login : System.Web.UI.Page
{

    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {

        Show.Attributes["style"] = "display:none";
        //System.Web.UI.Page pg = new Page();
        //pg.Page = this.Page;
        //sqlinjection sqlinject = new sqlinjection(ref  pg); sqlinject = null; Sql_Injection_Decode dec = new Sql_Injection_Decode(ref pg);
    }
    protected void button1_Click(object sender, EventArgs e)
    {
        string Username = txtName.Text.Trim();
        string Password = txtPassword.Text.Trim();
        DataTable dt = new DataTable();
        if (!String.IsNullOrEmpty(Username) && !String.IsNullOrEmpty(Password))
        {
            dt = dl.loginuser(Username, Password);
            if (dt.Rows.Count > 0)
            {
                Response.Cookies["WareHouseID"].Value = dt.Rows[0]["WareHouseID"].ToString();
                Response.Cookies["UserID"].Value = dt.Rows[0]["UserID"].ToString();
                Response.Cookies["AdminID"].Value = dt.Rows[0]["id"].ToString();
                Response.Redirect("DashBoard.aspx");
                //Session.RemoveAll();
            }
            else
            {
                Show.Visible = true;
                Show.Attributes["style"] = "display:block";
                showMes.InnerText = "Invalid Userid OR PASSWORD";
            }
        }
        else
        {
            Show.Visible = true;
            Show.Attributes["style"] = "display:block";
            showMes.InnerText = "Username or Password Cannot be empty.";
        }
    }
}
