using System;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TenantJoining : System.Web.UI.Page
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
        dt = dl.getNewJoiningList();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            int insert = dl.makebookbyid(id);
            if (insert > 0)
            {
                bindgrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('User Not Booked !');", true);
            }
        }
    }
    protected void btnDel_Click(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            int inserted = dl.DeleteListByID(id);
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
            string Tenantname = gvdata.Rows[row.RowIndex].Cells[1].Text;
            string PhoneNo = gvdata.Rows[row.RowIndex].Cells[2].Text;
            string Gender = gvdata.Rows[row.RowIndex].Cells[3].Text;
            string EmailID = gvdata.Rows[row.RowIndex].Cells[4].Text;
            string Property = gvdata.Rows[row.RowIndex].Cells[5].Text;
            string RoomType = gvdata.Rows[row.RowIndex].Cells[6].Text;
            string Rent = gvdata.Rows[row.RowIndex].Cells[7].Text;
            string SecurityDeposit = gvdata.Rows[row.RowIndex].Cells[8].Text;
            string TotalRent = gvdata.Rows[row.RowIndex].Cells[9].Text;
            string InvoiceNumber = gvdata.Rows[row.RowIndex].Cells[10].Text;
            string JoiningDate = gvdata.Rows[row.RowIndex].Cells[11].Text;
            table.Rows.Add();
            table.Rows[table.Rows.Count - 1][0] = Tenantname.ToString();
            table.Rows[table.Rows.Count - 1][1] = PhoneNo.ToString();
            table.Rows[table.Rows.Count - 1][2] = Gender.ToString();
            table.Rows[table.Rows.Count - 1][3] = EmailID.ToString();
            table.Rows[table.Rows.Count - 1][4] = Property.ToString();
            table.Rows[table.Rows.Count - 1][5] = RoomType.ToString();
            table.Rows[table.Rows.Count - 1][6] = Rent.ToString();
            table.Rows[table.Rows.Count - 1][7] = SecurityDeposit.ToString();
            table.Rows[table.Rows.Count - 1][8] = TotalRent.ToString();
            table.Rows[table.Rows.Count - 1][9] = InvoiceNumber.ToString();
            table.Rows[table.Rows.Count - 1][10] = JoiningDate.ToString();
        }
        return table;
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

    protected void btnexport_Click(object sender, EventArgs e)
    {
        ExporttoExcel();
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            int insert = dl.makebookbyid(id);
            if (insert > 0)
            {
                bindgrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('User Not Booked !');", true);
            }
        }
    }
}



