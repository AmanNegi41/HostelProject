using System;
using System.Web.UI;

public partial class CKeditor : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

        }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string CkEditorText = CkeditorTextBox.Text;
        string str = ((CKEditor.NET.CKEditorControl)CKEditor1).Text;
        string str1 = Server.HtmlEncode(str);
        string str2 = Server.HtmlDecode(str);
        lbltext.Text = str2;
    }
}