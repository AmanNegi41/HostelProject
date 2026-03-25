using ClosedXML.Excel;
using System;
using System.Data;
using System.IO;
using System.Linq;
public partial class UploadPurchaseExcel : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    private void bindgrid()
    {
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        if ((fileuploadimage.HasFile == true))
        {
            string filePath = Server.MapPath("~/Excel/") + Path.GetFileName(fileuploadimage.PostedFile.FileName);
            fileuploadimage.SaveAs(filePath);
            using (XLWorkbook workBook = new XLWorkbook(filePath))
            {
                //Read the first Sheet from Excel file.
                IXLWorksheet workSheet = workBook.Worksheet(1);

                //Create a new DataTable.
                DataTable dt = new DataTable();

                //Loop through the Worksheet rows.
                bool firstRow = true;
                foreach (IXLRow row in workSheet.Rows())
                {
                    //Use the first row to add columns to DataTable.
                    if (firstRow)
                    {
                        foreach (IXLCell cell in row.Cells())
                        {
                            dt.Columns.Add(cell.Value.ToString());
                        }
                        firstRow = false;
                    }
                    else
                    {
                        //Add rows to DataTable.
                        dt.Rows.Add();
                        int i = 0;
                        foreach (IXLCell cell in row.Cells())
                        {
                            dt.Rows[dt.Rows.Count - 1][i] = cell.Value.ToString();
                            i++;
                        }
                    }
                }
                DataTable dtclear = new DataTable();
                dtclear = (from val in dt.AsEnumerable()
                           where !string.IsNullOrEmpty(val.Field<string>("S.No."))
                           select val).CopyToDataTable();
                gvdata.AutoGenerateColumns = true;
                gvdata.DataSource = dtclear;
                gvdata.DataBind();
                //string bannersaved = dl.savebanner(int.Parse(lblID.Text), serverpath, int.Parse(txtlistsequence.Text), int.Parse((DDLcategory.SelectedValue)), int.Parse(DDLsubcategory.SelectedValue), homepageselected);
                //if (!string.IsNullOrEmpty(bannersaved))
                //{
                //    if (bannersaved == "1")
                //    {
                //        ScriptManager.RegisterStartupScript(this, this.GetType(), "Image", "alert('Image Uploaded Successfully');", true);
                //        txtlistsequence.Text = "";
                //        bindgrid();
                //    }
                //}
            }
        }
    }
    protected void btnsave_Click1(object sender, EventArgs e)
    {

    }
}