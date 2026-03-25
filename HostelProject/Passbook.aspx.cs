using ClosedXML.Excel;
using System;
using System.Data;
using System.IO;
using System.Net.Mail;
using System.Web.UI;

public partial class Passbook : System.Web.UI.Page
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
            dt = dl.GetTenantpaymentbyID(Request.QueryString["ID"].ToString());
            ViewState["DT"] = dt;
            dt.Columns.Add("Receipt");
            foreach (DataRow dr in dt.Rows)
            {
                if (dr["Description1"].ToString().Contains("To Rent"))
                {
                    dr["Receipt"] = "Rent";
                }
                else if (dr["Description1"].ToString().Contains("To Security"))
                {
                    dr["Receipt"] = "Security";
                }
                else if (dr["Description1"].ToString().Contains("To Maintenance"))
                {
                    dr["Receipt"] = "Maintenance";
                }
            }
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
            if (!String.IsNullOrEmpty(dt.Rows[0]["EmailID"].ToString()))
            {
                hfemail.Value = dt.Rows[0]["EmailID"].ToString();
            }
        }
    }
    protected void btnprint_Click(object sender, EventArgs e)
    {
        gvdata.Columns[7].Visible = false;
        ClientScript.RegisterStartupScript(this.GetType(), "", "gotoprint();", true);
    }
    private void saveExcel(DataTable table)
    {
        string savedpath = "~/uploade/Passbook.xlsx";
        try
        {
            if (File.Exists(savedpath))
            {
                File.Delete(savedpath);
            }
        }
        catch { }
        using (XLWorkbook wb = new XLWorkbook())
        {
            wb.Style.Font.FontSize = 9;
            wb.Style.Font.FontName = "Arial Unicode MS";
            wb.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            wb.Worksheets.Add(table, "Passbook");
            wb.SaveAs(Server.MapPath(savedpath));
        }
    }
    public void SendAttachment()
    {
        try
        {
            if (!String.IsNullOrEmpty(hfemail.Value))
            {
                DataTable table = new DataTable();
                table = (DataTable)ViewState["DT"];
                saveExcel(table);
                System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage();
                SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");
                mail.From = new MailAddress("prajapatikanchan028@gmail.com");
                //----Owner Email which is Received Email      
                mail.To.Add(hfemail.Value);
                mail.Subject = "Book My Bed Hostel Passbook";
                mail.Body = "";

                System.Net.Mail.Attachment attachment;
                attachment = new System.Net.Mail.Attachment(Server.MapPath("~/uploade/Passbook.xlsx"));
                mail.Attachments.Add(attachment);

                SmtpServer.Port = 587;
                SmtpServer.Credentials = new System.Net.NetworkCredential("prajapatikanchan028@gmail.com", "kanchanajay123");
                SmtpServer.EnableSsl = true;

                SmtpServer.Send(mail);
                //  MessageBox.Show("mail Send");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
    }
    protected void btnemail_Click(object sender, EventArgs e)
    {
        try
        {
            SendAttachment();
        }
        catch { }
    }
}
