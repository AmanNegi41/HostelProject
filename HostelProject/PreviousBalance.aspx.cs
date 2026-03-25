using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
//using MLM.App_Code;

public partial class PreviousBalance : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["id"] != null && Request.QueryString["m"] != null && Request.QueryString["y"] != null)
            {
                bindgrid();
            }
        }
    }

    private void bindgrid()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Balance");
        dt.Columns.Add("monthvalname");
        dt.Columns.Add("Yearval");
        dt.Columns.Add("Monthval");
        DataTable dtoldbalance = new DataTable();
        dtoldbalance = dl.getoldbalance(Request.QueryString["ID"].ToString(), Request.QueryString["m"].ToString(), Request.QueryString["y"].ToString());
        foreach (DataRow dr in dtoldbalance.Rows)
        {
            DataTable dtbalance = new DataTable();
            dtbalance = dl.getoldbalbymonth(Request.QueryString["ID"].ToString(), dr["Monthval"].ToString(), dr["Yearval"].ToString());
            if (dtbalance.Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(dtbalance.Rows[0]["Balance"].ToString()))
                {
                    if (dtbalance.Rows[0]["Balance"].ToString() != "0.00")
                    {
                        dt.Rows.Add();
                        dt.Rows[dt.Rows.Count - 1]["Balance"] = Convert.ToDecimal(dtbalance.Rows[0]["Balance"].ToString());
                        if (!string.IsNullOrEmpty(dtbalance.Rows[0]["Yearval"].ToString()))
                        {
                            dt.Rows[dt.Rows.Count - 1]["Yearval"] = dtbalance.Rows[0]["Yearval"].ToString();
                        }
                        if (!string.IsNullOrEmpty(dtbalance.Rows[0]["Monthval"].ToString()))
                        {
                            dt.Rows[dt.Rows.Count - 1]["Monthval"] = dtbalance.Rows[0]["Monthval"].ToString();
                            dt.Rows[dt.Rows.Count - 1]["monthvalname"] = DateTimeFormatInfo.CurrentInfo.GetAbbreviatedMonthName(Convert.ToInt32(dtbalance.Rows[0]["Monthval"].ToString()));
                        }
                    }
                }
            }
        }
        //dt = dl.getpreviousbalance(Request.QueryString["id"].ToString(), Request.QueryString["m"].ToString(), Request.QueryString["y"].ToString());
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }


    protected void btnSave_Click(object sender, EventArgs e)
    {
        int inserted = 0;
        DateTime dtDate = DateTime.Now;
        int monthval = 0; string paymentby = "";
        foreach (GridViewRow dr in gvdata.Rows)
        {
            HiddenField hfmonthval = (HiddenField)dr.FindControl("hfmonthval");
            Label lblyear = (Label)dr.FindControl("lblyear");
            TextBox txtpayamount = (TextBox)dr.FindControl("txtpayamount");
            Label lblBalance = (Label)dr.FindControl("lblBalance");
            DropDownList ddlpayment = (DropDownList)dr.FindControl("ddlpayment");
            DropDownList ddlpaymentmode = (DropDownList)dr.FindControl("ddlpaymentmode");
            decimal payrent = 0, balance = 0, discount = 0, totalrent = 0;
            DateTime dtpaidon = dl.GetIndianDate();
            try
            {
                if (!String.IsNullOrEmpty(hfmonthval.Value))
                {
                    monthval = Convert.ToInt32(hfmonthval.Value);
                }
                if (!String.IsNullOrEmpty(txtpayamount.Text))
                {
                    payrent = Convert.ToDecimal(txtpayamount.Text);
                }
                if (!String.IsNullOrEmpty(lblBalance.Text))
                {
                    balance = Convert.ToDecimal(lblBalance.Text);
                }
                if (Request.Cookies["AdminID"] != null)
                {
                    paymentby = Request.Cookies["AdminID"].Value;
                }
            }
            catch { }
            inserted = dl.insertuserpayment(payrent, balance, dtpaidon, Request.QueryString["ID"], ddlpaymentmode.SelectedItem.Text, ddlpayment.SelectedItem.Text, "", 0, "Credit", monthval, Convert.ToInt32(lblyear.Text), Request.QueryString["inv"].ToString(), "Receipt", null, paymentby);
        }
        if (Convert.ToInt32(inserted) > 0)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Payment Successfull !');", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Payment Not Successfull !');", true);
        }
    }
    protected void txtpayamount_TextChanged(object sender, EventArgs e)
    {
        try
        {
            TextBox txt = sender as TextBox;
            GridViewRow grdrow = (GridViewRow)txt.Parent.Parent;
            TextBox txtpayamount = (TextBox)grdrow.Cells[grdrow.RowIndex].FindControl("txtpayamount");
            Label lblBalance = (Label)grdrow.Cells[grdrow.RowIndex].FindControl("lblBalance");
            Label lbloldbalance = (Label)grdrow.Cells[grdrow.RowIndex].FindControl("lbloldbalance");
            if (!String.IsNullOrEmpty(lbloldbalance.Text) && !String.IsNullOrEmpty(txtpayamount.Text))
            {
                if (Convert.ToDecimal(txtpayamount.Text) > Convert.ToDecimal(lbloldbalance.Text))
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Pay amount cannot be greater than Balance Amount !');", true);
                }
                else
                {
                    lblBalance.Text = (Convert.ToDecimal(lbloldbalance.Text) - Convert.ToDecimal(txtpayamount.Text)).ToString();
                }
            }
        }
        catch { }
    }

    protected void ddlpaymentmode_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DropDownList ddl = sender as DropDownList;
            GridViewRow grdrow = (GridViewRow)ddl.Parent.Parent;
            DropDownList ddlpayment = (DropDownList)grdrow.Cells[grdrow.RowIndex].FindControl("ddlpayment");
            DropDownList ddlpaymentmode = (DropDownList)grdrow.Cells[grdrow.RowIndex].FindControl("ddlpaymentmode");
            if (ddlpaymentmode.SelectedItem.Text == "Account")
            {
                ddlpayment.Enabled = true;
            }
            else
            {
                ddlpayment.SelectedIndex = -1;
                ddlpayment.Enabled = false;
            }
        }
        catch { }
    }
}




