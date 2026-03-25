using System;
using System.Data;
using System.IO;
using System.Web.UI;

public partial class OtherPassageCreation : System.Web.UI.Page
{
    // Ensure this matches the class name in your DAL.cs file exactly
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["Id"] != null)
            {
                ViewState["OtherPassageId"] = Request.QueryString["Id"].ToString();
                FillSubjctCategory(ViewState["OtherPassageId"].ToString());
                AutogenrateOtherPassageInvoiceNo();
            }
        }
    }

    // Handles visibility for all radio buttons
    protected void Mode_Changed(object sender, EventArgs e)
    {
        pnlCKEditor.Visible = rblcreatetext.Checked;
        pnlHtml.Visible = rbluploadhtml.Checked;
        pnlPdf.Visible = rbluploadpdf.Checked;
    }

    protected void FillSubjctCategory(string id)
    {
        // If this line still errors, open DAL.cs and make sure 'FillSubjectCategory' is 'public'
        //DataTable dt = dl.FillSubjectCategory(id);
        //if (dt != null)
        //{
        //    ddlselectsubject.DataSource = dt;
        //    ddlselectsubject.DataTextField = "SubjectCategory";
        //    ddlselectsubject.DataValueField = "Id";
        //    ddlselectsubject.DataBind();
        //}
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (ViewState["OtherPassageId"] == null)
        {
            lblShowmsg.Text = "OtherPassageId is missing. Please reload the page.";
            return;
        }
        string otherPassageId = ViewState["OtherPassageId"].ToString();
        string sound = ""; // Handle audio upload here if needed
        string html = rbluploadhtml.Checked ? UploadFile(fileuploadhtml, "Html") : "";
        string pdf = rbluploadpdf.Checked ? UploadFile(fileuploadpdf, "Pdf") : "";

        if (string.IsNullOrWhiteSpace(hfotherpassageinvoiceno.Value))
        {
            AutogenrateOtherPassageInvoiceNo();
        }

        // FIX FOR THE 'TEXT' ERROR: 
        // We cast the control specifically to avoid the namespace conflict
        //var editor = CKEditor1.Text;
        string editorContent = ((CKEditor.NET.CKEditorControl)CKEditor1).Text;


        //int result = dl.InsertOtherPassage(
        //    ddlselectsubject.SelectedValue,
        //    "", // SubCategory placeholder
        //    "", // SpecificCategory placeholder
        //    txtlessonname.Text,
        //    "", // Instruction placeholder
        //    editorContent,
        //    sound,
        //    html,
        //    pdf,
        //    otherPassageId,
        //    hfotherpassageinvoiceno.Value
        //);
        //if (result > 0)
        //{
        //    ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Saved Successfully');", true);
        //}
    }

    private string UploadFile(System.Web.UI.WebControls.FileUpload file, string folder)
    {
        if (file.HasFile)
        {
            string fileName = Guid.NewGuid().ToString().Substring(0, 8) + Path.GetExtension(file.FileName);
            string path = folder + "/" + fileName;
            file.SaveAs(Server.MapPath(path));
            return path;
        }
        return "";
    }

    private void AutogenrateOtherPassageInvoiceNo()
    {
        //DataTable dt = dl.getOtherPassageInvoiceNo();
        //if (dt != null && dt.Rows.Count > 0)
        //    hfotherpassageinvoiceno.Value = (Convert.ToInt32(dt.Rows[0][0]) + 1).ToString();
        //else
        //    hfotherpassageinvoiceno.Value = "1";
    }

    protected void ddlselectsubject_SelectedIndexChanged(object sender, EventArgs e) { /* Call FillSubCategoryByCategoryId */ }
}