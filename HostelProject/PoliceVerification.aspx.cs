using System;
using System.Data;


public partial class PoliceVerification : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        Binddata();
    }
    public void Binddata()
    {
        string File = "~/uploade/" + img1.ImageUrl;
        DataTable dt = new DataTable();
        dt = dl.GetAddmissionList(Request.QueryString["ID"]);
        if (dt.Rows.Count > 0)
        {
            lbltenantname.Text = dt.Rows[0]["Tenantname"].ToString();
            lbloccupation.Text = dt.Rows[0]["Location"].ToString();
            lblFathersname.Text = dt.Rows[0]["FathersName"].ToString();
            lblvillage.Text = dt.Rows[0]["Village"].ToString();
            lblhno.Text = dt.Rows[0]["Hno"].ToString();
            lblps.Text = dt.Rows[0]["PS"].ToString();
            lbltehsil.Text = dt.Rows[0]["Tehsil"].ToString();
            lbldist.Text = dt.Rows[0]["cityname"].ToString();
            lblstate.Text = dt.Rows[0]["Statename"].ToString();
            lblNationality.Text = dt.Rows[0]["Name"].ToString();
            lblphone.Text = dt.Rows[0]["PhoneNo1"].ToString();
            lblheight.Text = dt.Rows[0]["Height"].ToString();
            lblweight.Text = dt.Rows[0]["Weight"].ToString();
            lblhair.Text = dt.Rows[0]["Hair"].ToString();
            lbleyes.Text = dt.Rows[0]["Eyes"].ToString();
            lblface.Text = dt.Rows[0]["Face"].ToString();
            lblcomplexion.Text = dt.Rows[0]["Complexion"].ToString();
            lblmark.Text = dt.Rows[0]["IdentificationMark"].ToString();
            lblsex.Text = dt.Rows[0]["Gender"].ToString();
            lblage.Text = dt.Rows[0]["Age"].ToString();
            //  lblimage.Text = dt.Rows[0]["Photo"].ToString();
            //img1.ImageUrl = Server.MapPath(dt.Rows[0]["Photo"].ToString());
            img1.ImageUrl = dt.Rows[0]["Photo"].ToString();

        }
    }
}