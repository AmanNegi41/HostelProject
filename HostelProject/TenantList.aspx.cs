using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
//using MLM.App_Code;
using HostelProject.Demo;
public partial class TenantList : System.Web.UI.Page
{
    //static class Test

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
        try
        {
            DataTable dt = new DataTable();
            dt = dl.getNewJoiningList();
            dt.Columns.Add("BalanceAmount");
            dt.Columns.Add("LastPaymentDate");
            foreach (DataRow dr in dt.Rows)
            {
                string balanceamount = "0", lastpaymentdate = "";
                try
                {
                    balanceamount = dl.getbalanceamount(dr["NewJoiningID"].ToString());
                }
                catch { }
                dr["BalanceAmount"] = balanceamount;
                try
                {
                    lastpaymentdate = dl.getlastpaymentdate(dr["NewJoiningID"].ToString());
                }
                catch { }
                dr["LastPaymentDate"] = lastpaymentdate;
            }
            gvdata.DataSource = dt;
            gvdata.DataBind();
        }
        catch { }
    }
    protected void btnDel_Click(object sender, EventArgs e)
    {
        try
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
        catch (Exception)
        {

            throw;
        }
    }
    protected void gvdata_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            gvdata.PageIndex = e.NewPageIndex;
            bindgrid();
        }
        catch { }
    }
    protected void cbroomtype_CheckedChanged(object sender, EventArgs e)
    {
        if (cbroomtype.Checked == true)
        {
            gvdata.Columns[9].Visible = true;
        }
        else
        {
            gvdata.Columns[9].Visible = false;
        }
    }
    protected void cbleavingdate_CheckedChanged(object sender, EventArgs e)
    {
        if (cbleavingdate.Checked == true)
        {
            gvdata.Columns[10].Visible = true;
        }
        else
        {
            gvdata.Columns[10].Visible = false;
        }
    }
    protected void cbbalanceamount_CheckedChanged(object sender, EventArgs e)
    {
        if (cbbalanceamount.Checked == true)
        {
            gvdata.Columns[13].Visible = true;
        }
        else
        {
            gvdata.Columns[13].Visible = false;
        }
    }
    protected void cblastpayment_CheckedChanged(object sender, EventArgs e)
    {
        if (cblastpayment.Checked == true)
        {
            gvdata.Columns[14].Visible = true;
        }
        else
        {
            gvdata.Columns[14].Visible = false;
        }
    }
    protected void lnkbalancebtn_Click(object sender, EventArgs e)
    {
        try
        {
            LinkButton lnkbtn = sender as LinkButton;

            if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
            {
                int id = Convert.ToInt32(lnkbtn.CommandArgument);
                string mob = lnkbtn.CommandName.ToString();
                string val = lnkbtn.Text;
                string msg = "Your Previous Balance From Book My Bed Is: " + val;
                SendSms sd = new SendSms();
                sd.SendSMSToClient(mob, msg);
                lnkbtn.ForeColor = System.Drawing.Color.Red;
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
}
