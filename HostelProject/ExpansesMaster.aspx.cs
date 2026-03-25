using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ExpansesMaster : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            bindproperty();
            txtyear.Text = DateTime.Now.Year.ToString();
        }
    }
    private void bindproperty()
    {
        DataTable dt = new DataTable();
        dt = dl.getpropertylist();
        if (dt.Rows.Count > 0)
        {
            DataRow dw = dt.NewRow();
            dw[0] = "0";
            dw[1] = "--Select Property--";
            dt.Rows.InsertAt(dw, 0);
            ddlHostelID.DataSource = dt;
            ddlHostelID.DataTextField = "PropertyName";
            ddlHostelID.DataValueField = "PropertyID";
            ddlHostelID.DataBind();
        }
        else
        {
            ddlHostelID.DataSource = null;
            ddlHostelID.DataBind();
        }
    }
    public void bindrecord()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dl.getOwnerRecordBind(ddlHostelID.SelectedValue);
            gvdata.DataSource = dt;
            gvdata.DataBind();
        }
        catch { }
    }
    public void clear()
    {
        ddlexpense.SelectedIndex = 0;
        ddlHostelID.SelectedIndex = 0;
        txtdueamount.Text = "";
        txtpaidexpense.Text = "";
        txttotalexpense.Text = "";
        txtdate.Text = "";
    }
    protected void ddlexpense_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlexpense.SelectedItem.Text == "Monthly Expenses")
            {
                dvProperty.Style.Add("Display", "block");
            }
            else if (ddlexpense.SelectedItem.Text == "One time Expenses/Assets")
            {
                dvProperty.Style.Add("Display", "none");
            }
        }
        catch { }
    }
    protected void ddlHostelID_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            bindrecord();
        }
        catch { }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        decimal Amount = 0, rentamount = 0;
        DateTime dtInsertDate = dl.GetIndianDate();
        int inserted = 0;
        foreach (GridViewRow dr in gvdata.Rows)
        {
            TextBox txtAmount = (TextBox)dr.FindControl("txtAmount");
            TextBox txtInsertDate = (TextBox)dr.FindControl("txtInsertDate");
            Label lblrentamount = (Label)dr.FindControl("lblRentAmount");
            Label lbldueamount = (Label)dr.FindControl("lbldueamount");
            HiddenField ownerid = (HiddenField)dr.FindControl("hvownerid");
            if (!string.IsNullOrEmpty(lbldueamount.Text))
            {
                rentamount = Convert.ToDecimal(lbldueamount.Text);
            }
            else
            {
                rentamount = Convert.ToDecimal(lblrentamount.Text);
            }
            if (!string.IsNullOrEmpty(txtAmount.Text))
            {
                Amount = Convert.ToDecimal(txtAmount.Text);
            }
            try
            {
                dtInsertDate = DateTime.ParseExact(txtInsertDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            catch
            { }
            if (!string.IsNullOrEmpty(ownerid.Value))
            {
                inserted += dl.insertRentExpance(ddlHostelID.SelectedValue, Amount, dtInsertDate, ownerid.Value, (rentamount - Amount));
            }
        }
        if (Convert.ToInt32(inserted) > 0)
        {
            bindrecord();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Added !');", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
        }
    }
    protected void btnsave1_Click(object sender, EventArgs e)
    {
        decimal totalexpense = 0, PaidExpense = 0, DueAmount = 0;
        int HostelID = 0;
        DateTime paymentdate = dl.GetIndianDate();
        try
        {
            if (!string.IsNullOrEmpty(txtdate.Text))
            {
                try
                {
                    paymentdate = DateTime.ParseExact(txtdate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                catch { }
            }
            if (!string.IsNullOrEmpty(txttotalexpense.Text))
            {
                totalexpense = Convert.ToDecimal(txttotalexpense.Text);
            }
            if (!string.IsNullOrEmpty(txtpaidexpense.Text))
            {
                PaidExpense = Convert.ToDecimal(txtpaidexpense.Text);
            }
            if (!string.IsNullOrEmpty(ddlHostelID.SelectedValue))
            {
                HostelID = Convert.ToInt32(ddlHostelID.SelectedValue);
            }
            if (!string.IsNullOrEmpty(txtdueamount.Text))
            {
                DueAmount = Convert.ToDecimal(txtdueamount.Text);
            }
            int inserted = dl.InsertBillRechargeExpense(ddlexpense.SelectedItem.Text, ddlmonth.SelectedItem.Text, txtyear.Text, ddlbillsexpense.SelectedItem.Text, totalexpense, PaidExpense, ddlpaymentmode.SelectedItem.Text, ddlpayment.SelectedItem.Text, paymentdate, HostelID, 1, "ss", DueAmount);
            if (inserted > 0)
            {
                clear();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Added!');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Added !');", true);
            }
        }
        catch { }
    }
    protected void txtpaidexpense_TextChanged(object sender, EventArgs e)
    {
        try
        {
            decimal dueamount = 0;
            dueamount = ((Convert.ToDecimal(txttotalexpense.Text) - Convert.ToDecimal(txtpaidexpense.Text)));
            txtdueamount.Text = dueamount.ToString();
        }
        catch (Exception)
        {
            throw;
        }
    }
    protected void btnrationsave_Click(object sender, EventArgs e)
    {
        decimal Amount = 0, Quantity = 0, DueAmount = 0;
        int HostelID = 0;
        DateTime paymentdate = dl.GetIndianDate();
        try
        {
            if (!string.IsNullOrEmpty(txtrationdate.Text))
            {
                try
                {
                    paymentdate = DateTime.ParseExact(txtrationdate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                catch { }
            }
            if (!string.IsNullOrEmpty(txtrationamount.Text))
            {
                Amount = Convert.ToDecimal(txtrationamount.Text);
            }
            if (!string.IsNullOrEmpty(txtquantity.Text))
            {
                Quantity = Convert.ToDecimal(txtquantity.Text);
            }
            if (!string.IsNullOrEmpty(txtdueamount.Text))
            {
                DueAmount = Convert.ToDecimal(txtdueamount.Text);
            }
            if (!string.IsNullOrEmpty(ddlHostelID.SelectedValue))
            {
                HostelID = Convert.ToInt32(ddlHostelID.SelectedValue);
            }
            int inserted = dl.InsertRationExpense(ddlexpense.SelectedItem.Text, ddlmonth.SelectedItem.Text, txtyear.Text, ddlrationexpense.SelectedItem.Text, Amount, Quantity, ddlrationpayment.SelectedItem.Text, ddlrationpayment.SelectedItem.Text, paymentdate, HostelID, 1, DueAmount, txtremarks.Text);
            if (inserted > 0)
            {
                clear();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Added!');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Added !');", true);
            }
        }
        catch { }
    }
    protected void btnvehiclesave_Click(object sender, EventArgs e)
    {
        decimal TotalExpense = 0, PaidExpense = 0, DueAmount = 0;
        int HostelID = 0;
        DateTime paymentdate = dl.GetIndianDate();
        try
        {
            if (!string.IsNullOrEmpty(txtvehicledate.Text))
            {
                try
                {
                    paymentdate = DateTime.ParseExact(txtvehicledate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                catch { }
            }
            if (!string.IsNullOrEmpty(txtvehicletotalexpense.Text))
            {
                TotalExpense = Convert.ToDecimal(txtvehicletotalexpense.Text);
            }
            if (!string.IsNullOrEmpty(txtvehiclepaidexpense.Text))
            {
                PaidExpense = Convert.ToDecimal(txtvehiclepaidexpense.Text);
            }
            if (!string.IsNullOrEmpty(txtdueamount.Text))
            {
                DueAmount = Convert.ToDecimal(txtdueamount.Text);
            }
            if (!string.IsNullOrEmpty(ddlHostelID.SelectedValue))
            {
                HostelID = Convert.ToInt32(ddlHostelID.SelectedValue);
            }
            int inserted = dl.InsertVehicleExpense(ddlexpense.SelectedItem.Text, ddlmonth.SelectedItem.Text, txtyear.Text, ddlvehicleexpense.SelectedItem.Text, TotalExpense, PaidExpense, ddlvehiclepayment.SelectedItem.Text, ddlvehiclepaymentby.SelectedItem.Text, paymentdate, HostelID, 1, DueAmount, txtremarks.Text);
            if (inserted > 0)
            {
                clear();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Added!');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Added !');", true);
            }
        }
        catch { }

    }
    protected void txtvehiclepaidexpense_TextChanged(object sender, EventArgs e)
    {
        try
        {
            decimal dueamount = 0;
            dueamount = ((Convert.ToDecimal(txtvehicletotalexpense.Text) - Convert.ToDecimal(txtvehiclepaidexpense.Text)));
            txtvehicledueamount.Text = dueamount.ToString();
        }
        catch (Exception)
        {
            throw;
        }
    }
    protected void btntoiletriessave_Click(object sender, EventArgs e)
    {
        decimal TotalExpense = 0, PaidExpense = 0, DueAmount = 0;
        int HostelID = 0;
        DateTime paymentdate = dl.GetIndianDate();
        try
        {
            if (!string.IsNullOrEmpty(txttoiletriesdate.Text))
            {
                try
                {
                    paymentdate = DateTime.ParseExact(txttoiletriesdate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                catch { }
            }
            if (!string.IsNullOrEmpty(txttoiletriestotalexpense.Text))
            {
                TotalExpense = Convert.ToDecimal(txttoiletriestotalexpense.Text);
            }
            if (!string.IsNullOrEmpty(txttoiletriespaidexpense.Text))
            {
                PaidExpense = Convert.ToDecimal(txttoiletriespaidexpense.Text);
            }
            if (!string.IsNullOrEmpty(txttoiletriesdueamount.Text))
            {
                DueAmount = Convert.ToDecimal(txttoiletriesdueamount.Text);
            }
            if (!string.IsNullOrEmpty(ddlHostelID.SelectedValue))
            {
                HostelID = Convert.ToInt32(ddlHostelID.SelectedValue);
            }
            int inserted = dl.InsertToiletries(ddlexpense.SelectedItem.Text, ddlmonth.SelectedItem.Text, txtyear.Text, txttoiletriesexpense.Text, TotalExpense, PaidExpense, ddltoiletriespayment.SelectedItem.Text, ddltoiletriespaymentby.SelectedItem.Text, DueAmount, paymentdate, HostelID, 1, txttoiletriesdescription.Text);
            if (inserted > 0)
            {
                clear();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Added!');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Added !');", true);
            }
        }
        catch { }
    }
    protected void txttoiletriespaidexpense_TextChanged(object sender, EventArgs e)
    {
        try
        {
            decimal dueamount = 0;
            dueamount = ((Convert.ToDecimal(txttoiletriestotalexpense.Text) - Convert.ToDecimal(txttoiletriespaidexpense.Text)));
            txttoiletriesdueamount.Text = dueamount.ToString();
        }
        catch (Exception)
        {
            throw;
        }
    }
    protected void btnmiscellanousesave_Click(object sender, EventArgs e)
    {
        decimal TotalExpense = 0, PaidExpense = 0, DueAmount = 0;
        int HostelID = 0;
        DateTime paymentdate = dl.GetIndianDate();
        try
        {
            if (!string.IsNullOrEmpty(txtmiscellanouseDate.Text))
            {
                try
                {
                    paymentdate = DateTime.ParseExact(txtmiscellanouseDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                catch { }
            }
            if (!string.IsNullOrEmpty(txtmiscellaneousetotalexpense.Text))
            {
                TotalExpense = Convert.ToDecimal(txtmiscellaneousetotalexpense.Text);
            }
            if (!string.IsNullOrEmpty(txtmiscellaneousepaidexpense.Text))
            {
                PaidExpense = Convert.ToDecimal(txtmiscellaneousepaidexpense.Text);
            }
            if (!string.IsNullOrEmpty(txtmiscellanousedueamount.Text))
            {
                DueAmount = Convert.ToDecimal(txtmiscellanousedueamount.Text);
            }
            if (!string.IsNullOrEmpty(ddlHostelID.SelectedValue))
            {
                HostelID = Convert.ToInt32(ddlHostelID.SelectedValue);
            }
            int inserted = dl.InsertiMiscellaneous(ddlexpense.SelectedItem.Text, ddlmonth.SelectedItem.Text, txtyear.Text, txtmiscellaneousexpense.Text, TotalExpense, PaidExpense, ddlmiscellaneousPayment.SelectedItem.Text, ddlmiscellaneouspaymentby.SelectedItem.Text, paymentdate, HostelID, 1, DueAmount, txtmiscellanousedescription.Text);
            if (inserted > 0)
            {
                clear();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Added!');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Added !');", true);
            }
        }
        catch { }
    }
    protected void txtmiscellaneousepaidexpense_TextChanged(object sender, EventArgs e)
    {
        try
        {
            decimal dueamount = 0;
            dueamount = ((Convert.ToDecimal(txtmiscellaneousetotalexpense.Text) - Convert.ToDecimal(txtmiscellaneousepaidexpense.Text)));
            txtmiscellanousedueamount.Text = dueamount.ToString();
        }
        catch (Exception)
        {
            throw;
        }
    }
    protected void ddlpaymentmode_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlpaymentmode.SelectedItem.Text == "Account")
            {
                ddlpayment.Visible = true;
            }
            else if (ddlpaymentmode.SelectedItem.Text == "Cash")
            {
                ddlpayment.Visible = false;
            }
        }
        catch { }
    }
    protected void ddlrationpayment_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlrationpayment.SelectedItem.Text == "Account")
            {
                ddlrationpaymentby.Visible = true;
            }
            else if (ddlrationpayment.SelectedItem.Text == "Cash")
            {
                ddlrationpaymentby.Visible = false;
            }
        }
        catch { }

    }
    protected void ddlvehiclepayment_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlvehiclepayment.SelectedItem.Text == "Account")
            {
                ddlvehiclepaymentby.Visible = true;
            }
            else if (ddlvehiclepayment.SelectedItem.Text == "Cash")
            {
                ddlvehiclepaymentby.Visible = false;
            }
        }
        catch { }
    }
    protected void ddltoiletriespayment_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddltoiletriespayment.SelectedItem.Text == "Account")
            {
                ddltoiletriespaymentby.Visible = true;
            }
            else if (ddltoiletriespayment.SelectedItem.Text == "Cash")
            {
                ddltoiletriespaymentby.Visible = false;
            }
        }
        catch { }
    }
    protected void ddlmiscellaneousPayment_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlmiscellaneousPayment.SelectedItem.Text == "Account")
            {
                ddlmiscellaneouspaymentby.Visible = true;
            }
            else if (ddlmiscellaneousPayment.SelectedItem.Text == "Cash")
            {
                ddlmiscellaneouspaymentby.Visible = false;
            }
        }
        catch { }

    }
    protected void ddlmaintainancepaymentmode_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlmaintainancepaymentmode.SelectedItem.Text == "Account")
            {
                ddlmaintainancepaymentby.Visible = true;
            }
            else if (ddlmaintainancepaymentmode.SelectedItem.Text == "Cash")
            {
                ddlmaintainancepaymentby.Visible = false;
            }
        }
        catch { }
    }
    protected void btnmaintainancesave_Click(object sender, EventArgs e)
    {
        decimal TotalExpense = 0, PaidExpense = 0, DueAmount = 0, MaterialCharges = 0, Labourcharges = 0;
        int HostelID = 0;
        DateTime paymentdate = dl.GetIndianDate();
        try
        {
            if (!string.IsNullOrEmpty(txtmaintainancedate.Text))
            {
                try
                {
                    paymentdate = DateTime.ParseExact(txtmaintainancedate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                }
                catch { }
            }
            if (!string.IsNullOrEmpty(txtmaintainancetotalexpense.Text))
            {
                TotalExpense = Convert.ToDecimal(txtmaintainancetotalexpense.Text);
            }
            if (!string.IsNullOrEmpty(txtmaintainancepaidexpense.Text))
            {
                PaidExpense = Convert.ToDecimal(txtmaintainancepaidexpense.Text);
            }
            if (!string.IsNullOrEmpty(txtmaterialcharges.Text))
            {
                MaterialCharges = Convert.ToDecimal(txtmaterialcharges.Text);
            }
            if (!string.IsNullOrEmpty(txtlabourcharges.Text))
            {
                Labourcharges = Convert.ToDecimal(txtlabourcharges.Text);
            }
            if (!string.IsNullOrEmpty(txtmaintainancedueamount.Text))
            {
                DueAmount = Convert.ToDecimal(txtmaintainancedueamount.Text);
            }
            if (!string.IsNullOrEmpty(ddlHostelID.SelectedValue))
            {
                HostelID = Convert.ToInt32(ddlHostelID.SelectedValue);
            }
            int inserted = dl.InsertMaintainance(ddlexpense.SelectedItem.Text, ddlmonth.SelectedItem.Text, txtyear.Text, ddlmaintainanceexpense.SelectedItem.Text, MaterialCharges, Labourcharges, TotalExpense, PaidExpense, DueAmount, ddlmaintainancepaymentmode.SelectedItem.Text, ddlmaintainancepaymentby.SelectedItem.Text, paymentdate, HostelID, 1, txtmaintainanceDescription.Text);
            if (inserted > 0)
            {
                clear();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Added!');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Added !');", true);
            }
        }
        catch { }
    }
}
