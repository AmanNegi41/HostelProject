using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TermCondition : System.Web.UI.Page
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
        dt = dl.GetTermsandcondition();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string CkEditorText = ((CKEditor.NET.CKEditorControl)CKEditor1).Text;
        if (btnSubmit.Text == "Update")
        {
            int inserted = dl.UpdateTermsandcondition(((CKEditor.NET.CKEditorControl)CKEditor1).Text, ViewState["ID"].ToString());
            if (inserted > 0)
            {
                ViewState["AcUnitMasterID"] = null;
                btnSubmit.Text = "Save";
                clear();
                bindgrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
            }
        }
        else
        {
            int inserted = dl.InsertTermsCondition(((CKEditor.NET.CKEditorControl)CKEditor1).Text);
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
        //string str = CKEditor1.Text;
        //string str1 = Server.HtmlEncode(str);
        //string str2 = Server.HtmlDecode(str);
        //lbltext.Text = str2;
    }

    public void clear()
    {
        ((CKEditor.NET.CKEditorControl)CKEditor1).Text = "";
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
                dt = dl.EditTermsandcondition(id);
                if (dt.Rows.Count > 0)
                {
                    ((CKEditor.NET.CKEditorControl)CKEditor1).Text = dt.Rows[0]["Termsandcondition"].ToString();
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
    protected void btnDel_Click(object sender, EventArgs e)
    {
        try
        {

            Button lnkbtn = sender as Button;
            if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
            {
                int id = Convert.ToInt32(lnkbtn.CommandArgument);
                int inserted = dl.DeleteTermsandcondition(id);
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
        catch (Exception)
        {

            throw;
        }
    }

}