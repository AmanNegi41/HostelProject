using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class NoticeMaster : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            bindgrid();
        }
    }
    public void bindgrid()
    {
        DataTable dt = new DataTable();
        dt = dl.GetNoticeMaster();
        gvdata.DataSource = dt;
        gvdata.DataBind();

    }
    public void clear()
    {
        txtreason.Text = "";
        txtcharges.Text = "";

    }
    protected void btnCAncel_Click(object sender, EventArgs e)
    {
        clear();
    }
    protected void btnDel_Click(object sender, EventArgs e)
    {
        Button btn = sender as Button;
        if (!String.IsNullOrEmpty(btn.CommandArgument))
        {
            int id = Convert.ToInt32(btn.CommandArgument);
            int inserted = dl.DeleteNoticeMaster(id);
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
    protected void btnSubmit_Click1(object sender, EventArgs e)
    {
        try
        {
            decimal charges = 0;
            try
            {

                if (!string.IsNullOrEmpty(txtcharges.Text))
                {
                    charges = Convert.ToDecimal(txtcharges.Text);
                }

            }
            catch
            {

            }

            if (btnSubmit.Text == "Update")
            {
                int inserted = dl.UpdateNoticeMaster(txtreason.Text, charges, ViewState["ID"].ToString());
                if (inserted > 0)
                {
                    clear();
                    btnSubmit.Text = "Submit";
                    bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Updated !');", true);
                }
            }
            else
            {
                int inserted = dl.InsertNoticeMaster(txtreason.Text, charges);
                if (inserted > 0)
                {
                    clear();
                    bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Added !');", true);
                }
            }
        }
        catch (Exception)
        {

            throw;
        }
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
                dt = dl.GetNoticeMasterByID(id);
                if (dt.Rows.Count > 0)
                {
                    //decimal charges;
                    //charges = Convert.ToInt32(txtcharges.Text);


                    txtreason.Text = dt.Rows[0]["Reason"].ToString();
                    txtcharges.Text = dt.Rows[0]["Charges"].ToString();
                    btnSubmit.Text = "Update";
                    ViewState["ID"] = dt.Rows[0]["ID"].ToString();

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
}