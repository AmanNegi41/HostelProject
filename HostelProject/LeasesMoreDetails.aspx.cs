using System;
using System.Web.UI;

public partial class LeasesMoreDetails : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //bindgrid();
            //btnSubmit.Visible = true;
            btnUpdate.Visible = false;
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {



        int inserted = dl.tblBookingExtra(txtdob.Text, ddlgender.SelectedValue, txtemail.Text, ddlbloodgroup.SelectedValue, txtaddress.Text, txtaddress1.Text, ddlStatestate.SelectedValue, txtcity.Text, txtmealtype.Text, txtproofdetails.Text, txtIdproof.Text);
        if (inserted > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Added !');", true);

            clear();

        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
        }
    }
    public void clear()
    {
        btnSubmit.Visible = true;
        btnUpdate.Visible = false;
        txtdob.Text = "";
        ddlgender.SelectedValue = "";
        ddlbloodgroup.SelectedValue = "";
        txtaddress.Text = "";
        txtaddress1.Text = "";
        ddlStatestate.SelectedValue = "";
        txtcity.Text = "";

        txtmealtype.Text = "";
        txtproofdetails.Text = "";
        txtIdproof.Text = "";

    }
}



