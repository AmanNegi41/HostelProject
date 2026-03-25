using System;

public partial class AdminMaster : System.Web.UI.MasterPage
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {

    }

    protected void Timer1_Tick(object sender, EventArgs e)
    {
        try
        {
            automaticrentservice.Service1 srv = new automaticrentservice.Service1();
            srv.InsertRentData();
        }
        catch { }
    }
}
