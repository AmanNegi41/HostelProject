using ClosedXML.Excel;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CollectionList : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            bindgrid();
            bindHostel();
        }
    }
    public void bindgrid()
    {
        DataTable dt = new DataTable();
        dt = dl.GetCollectionList();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
    public void bindgridbyID()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dl.GetCollectionListByHostelID(ddlHostelID.SelectedValue);
            gvdata.DataSource = dt;
            gvdata.DataBind();
        }
        catch (Exception)
        {
            throw;
        }
    }
    public void bindHostel()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dl.getHostelbindNewJoin();
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr[0] = "0";
                dr[1] = "--Select Property--";
                dt.Rows.InsertAt(dr, 0);
                ddlHostelID.DataSource = dt;
                ddlHostelID.DataValueField = "PropertyID";
                ddlHostelID.DataTextField = "PropertyName";
                ddlHostelID.DataBind();
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    protected void ddlHostelID_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindgridbyID();
    }
    private void ExporttoExcel()
    {
        try
        {
            DataTable table = new DataTable();
            table = getdtfromgrid();
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearContent();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.ContentType = "application/ms-excel";
            HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
            HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment;filename=Reports.xls");

            HttpContext.Current.Response.Charset = "utf-8";
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");
            //sets font
            HttpContext.Current.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            HttpContext.Current.Response.Write("<BR><BR><BR>");
            //sets the table border, cell spacing, border color, font of the text, background, foreground, font height
            HttpContext.Current.Response.Write("<Table border='1' bgColor='#ffffff' " +
              "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
              "style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
            //am getting my grid's column headers
            int columnscount = table.Columns.Count;

            for (int j = 0; j < columnscount; j++)
            {      //write in new column
                HttpContext.Current.Response.Write("<Td>");
                //Get column headers  and make it as bold in excel columns
                HttpContext.Current.Response.Write("<B>");
                HttpContext.Current.Response.Write(table.Columns[j].ColumnName);
                HttpContext.Current.Response.Write("</B>");
                HttpContext.Current.Response.Write("</Td>");
            }
            HttpContext.Current.Response.Write("</TR>");
            foreach (DataRow row in table.Rows)
            {//write in new row
                HttpContext.Current.Response.Write("<TR>");
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    HttpContext.Current.Response.Write("<Td>");
                    HttpContext.Current.Response.Write(row[i].ToString());
                    HttpContext.Current.Response.Write("</Td>");
                }

                HttpContext.Current.Response.Write("</TR>");
            }
            HttpContext.Current.Response.Write("</Table>");
            HttpContext.Current.Response.Write("</font>");
            HttpContext.Current.Response.Flush();
            HttpContext.Current.Response.End();
        }
        catch (Exception ex) { }
    }
    private DataTable getdtfromgrid()
    {
        DataTable table = new DataTable();

        for (int i = 0; i < gvdata.Columns.Count; i++)
        {
            table.Columns.Add(gvdata.Columns[i].ToString());
        }
        if (table.Columns.Count > 0)
        {
            table.Columns.RemoveAt(0);
        }
        foreach (GridViewRow row in gvdata.Rows)
        {
            table.Rows.Add();
            Label lblname = (Label)row.FindControl("lblTenantName");
            Label lblphone = (Label)row.FindControl("lblPhoneNo");
            Label lblhostelname = (Label)row.FindControl("lblhostelname");
            Label lblroomno = (Label)row.FindControl("lblroomno");
            Label lblbillingcycle = (Label)row.FindControl("lblBillingCycle");
            Label lblRent = (Label)row.FindControl("lblRent");
            Label lblTotalRent = (Label)row.FindControl("lblTotalRent");
            Label lblRentPaid = (Label)row.FindControl("lblRentPaid");
            Label lblSecurityDeposit = (Label)row.FindControl("lblSecurityDeposit");
            Label lblEmailID = (Label)row.FindControl("lblEmailID");
            Label lblJoinDate = (Label)row.FindControl("lblJoinDate");
            table.Rows[table.Rows.Count - 1][0] = lblname.Text;
            table.Rows[table.Rows.Count - 1][1] = lblphone.Text;
            table.Rows[table.Rows.Count - 1][2] = lblhostelname.Text;
            table.Rows[table.Rows.Count - 1][3] = lblroomno.Text;
            table.Rows[table.Rows.Count - 1][4] = lblbillingcycle.Text;
            table.Rows[table.Rows.Count - 1][5] = lblRent.Text;
            table.Rows[table.Rows.Count - 1][6] = lblTotalRent.Text;
            table.Rows[table.Rows.Count - 1][7] = lblRentPaid.Text;
            table.Rows[table.Rows.Count - 1][8] = lblSecurityDeposit.Text;
            table.Rows[table.Rows.Count - 1][9] = lblEmailID.Text;
            table.Rows[table.Rows.Count - 1][10] = lblJoinDate.Text;
        }
        if (table.Columns.Count > 0)
        {
            if (cbsecurity.Checked == false)
            {
                table.Columns.Remove("Security Deposit");
            }
            if (cbjoindate.Checked == false)
            {
                table.Columns.Remove("Joining Date");
            }
            if (cbemail.Checked == false)
            {
                table.Columns.Remove("Email ID");
            }
        }
        return table;
    }
    protected void btnexport_Click(object sender, EventArgs e)
    {
        ExporttoExcel();
    }
    protected void cbsecurity_CheckedChanged(object sender, EventArgs e)
    {
        if (cbsecurity.Checked == true)
        {
            gvdata.Columns[9].Visible = true;
        }
        else
        {
            gvdata.Columns[9].Visible = false;
        }
    }
    protected void cbemail_CheckedChanged(object sender, EventArgs e)
    {
        if (cbemail.Checked == true)
        {
            gvdata.Columns[10].Visible = true;
        }
        else
        {
            gvdata.Columns[10].Visible = false;
        }

    }
    protected void cbjoindate_CheckedChanged(object sender, EventArgs e)
    {
        if (cbjoindate.Checked == true)
        {
            gvdata.Columns[11].Visible = true;
        }
        else
        {
            gvdata.Columns[11].Visible = false;
        }
    }
    public void SendMail()
    {
        try
        {
            System.Net.Mail.MailMessage messageObject = new System.Net.Mail.MailMessage();
            //  messageObject.Body = GetFormattedMessageHTML();            
            messageObject.To.Add(new MailAddress("prajapatikanchan028@gmail.com", "kanchanajay123"));
            messageObject.From = new MailAddress("krishnasnegi007@gmail.com");
            messageObject.Subject = "Collection Report";
            //messageObject.IsBodyHtml = true;
            var smtp = new System.Net.Mail.SmtpClient();
            {
                smtp.Host = "smtp.gmail.com";
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential("prajapatikanchan028@gmail.com", "kanchanajay123");
                //hr@parallexprogrammers.com
                smtp.Timeout = 200000;
                smtp.Send(messageObject);
            }
        }
        catch (Exception)
        {
            throw;
        }
    }
    protected void btnemail_Click(object sender, EventArgs e)
    {
        //SendAttachment();
        SendMail();
    }
    protected string downloadpath = "";
    private void saveExcel(DataTable table)
    {
        string savedpath = "~/uploade/CollectionReport.xlsx";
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
            wb.Worksheets.Add(table, "CollectionReport");
            wb.SaveAs(Server.MapPath(savedpath));

        }
    }
    public void SendAttachment()
    {
        try
        {
            DataTable table = new DataTable();
            table = getdtfromgrid();
            saveExcel(table);
            System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage();
            SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");
            mail.From = new MailAddress("prajapatikanchan028@gmail.com");
            //----Owner Email which is Received Email      
            mail.To.Add("krishnasnegi007@gmail.com");
            mail.Subject = "Test Mail - 1";
            mail.Body = "mail with attachment";

            System.Net.Mail.Attachment attachment;
            attachment = new System.Net.Mail.Attachment(Server.MapPath("~/uploade/CollectionReport.xlsx"));
            mail.Attachments.Add(attachment);

            SmtpServer.Port = 587;
            SmtpServer.Credentials = new System.Net.NetworkCredential("prajapatikanchan028@gmail.com", "kanchanajay123");
            SmtpServer.EnableSsl = true;

            SmtpServer.Send(mail);
            //  MessageBox.Show("mail Send");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
    }
    protected void gvdata_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvdata.PageIndex = e.NewPageIndex;
            DataTable dt = new DataTable();
            dt = dl.GetCollectionList();
            gvdata.DataSource = dt;
            gvdata.DataBind();
        }
        catch { }

    }
}



