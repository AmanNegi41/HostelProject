using System;
using System.Data;
using System.Web.UI;

public partial class ElectricityUsageAccount : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            btnsubmit.Visible = true;
            btnUpdate.Visible = false;
            bindgrid();
            bindHostel();
        }
    }


    public void bindgrid()
    {
        // string warehouseid = Request.Cookies["WareHouseID"].Value;
        DataTable dt = new DataTable();
        dt = dl.getElectricity();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
    public void bindHostel()
    {
        DataTable dt = new DataTable();
        dt = dl.getHostelElectricity();
        if (dt.Rows.Count > 0)
        {
            DataRow dr = dt.NewRow();
            dr[0] = "0";
            dr[1] = "--Select Hostel--";
            dt.Rows.InsertAt(dr, 0);
            ddlHostelID.DataSource = dt;
            ddlHostelID.DataValueField = "PropertyID";
            ddlHostelID.DataTextField = "PropertyName";
            ddlHostelID.DataBind();

        }
    }
    protected void btnsubmit_Click(object sender, EventArgs e)
    {

        if (!String.IsNullOrEmpty(txtUnitConsumed.Text))
        {
            DataTable dtuser = new DataTable();
            //      string warehouseid = Request.Cookies["WareHouseID"].Value;
            int inserted = dl.insertElectricity(txtUnitConsumed.Text, txtPeriodOfConsumption.Text, txtRatePerUnit.Text, txtdividedbyRoomMates.Text, txtTotalAmount.Text, txtAmountPaid.Text, txtElectricity.Text, ddlHostelID.SelectedValue);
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
    }
    public void clear()
    {
        btnsubmit.Visible = true;
        btnUpdate.Visible = false;
        txtUnitConsumed.Text = "";
        txtPeriodOfConsumption.Text = "";
        txtRatePerUnit.Text = "";
        txtdividedbyRoomMates.Text = "";
        txtTotalAmount.Text = "";
        txtAmountPaid.Text = "";
        txtElectricity.Text = "";
        ddlHostelID.SelectedIndex = 0;

    }
    protected void btnDel_Click1(object sender, EventArgs e)
    {

        //Button lnkbtn = sender as Button;
        //if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        //{
        //    int id = Convert.ToInt32(lnkbtn.CommandArgument);
        //    int inserted = dl.deleteExpanse(id);
        //    if (inserted > 0)
        //    {
        //        bindgrid();
        //    }
        //    else
        //    {
        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Deleted !');", true);
        //    }
        //}
    }
    protected void btnEdit_Click1(object sender, EventArgs e)
    {
        //    Button lnkbtn = sender as Button;
        //    if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        //    {
        //    int id = Convert.ToInt32(lnkbtn.CommandArgument);
        //           DataTable dt = new DataTable();
        //           dt = dl.EditExpanse(id);
        //           if (dt.Rows.Count > 0)
        //           {
        //               ddlexpense.SelectedValue = dt.Rows[0]["ExpensesType"].ToString();
        //               ddlpaymentype.SelectedValue = dt.Rows[0]["PaymentType"].ToString();
        //               ddlproperty.SelectedValue = dt.Rows[0]["Property"].ToString();
        //               ddlvendor.SelectedValue = dt.Rows[0]["VendorName"].ToString();
        //               txtpaidby.Text = dt.Rows[0]["PaidBy"].ToString();
        //               txtpaidon.Text = dt.Rows[0]["PaidOn"].ToString();
        //               txtamount.Text = dt.Rows[0]["Amount"].ToString();
        //               txtdescrition.Text = dt.Rows[0]["Descrition"].ToString();
        //               txtRent.Text = dt.Rows[0]["Rent"].ToString();
        //               ddlOwnerName.SelectedValue= dt.Rows[0]["OwnerNameID"].ToString();
        //               txtRentAmount.Text = dt.Rows[0]["RentAmountID"].ToString();
        //               txtPeriod.Text = dt.Rows[0]["Period"].ToString();
        //               ddlBillAndRecharge.SelectedValue = dt.Rows[0]["BillAndRecharge"].ToString();
        //               txtBillReDate.Text = dt.Rows[0]["BillReDate"].ToString();
        //               txtMOP.Text = dt.Rows[0]["MOP"].ToString();
        //               txtPG.Text = dt.Rows[0]["PG"].ToString();
        //               txtAccountID.Text = dt.Rows[0]["AccountID"].ToString();
        //               txtCAno.Text = dt.Rows[0]["CAno"].ToString();
        //               txtRemarks.Text = dt.Rows[0]["Remarks"].ToString();
        //               ddlRation.SelectedValue = dt.Rows[0]["Ration"].ToString();
        //               txtQuantity.Text = dt.Rows[0]["Quantity"].ToString();
        //               ddlSalaryPaid.SelectedValue = dt.Rows[0]["SalaryPaid"].ToString();
        //               txtNumberOfStaff.Text = dt.Rows[0]["NumberOfStaff"].ToString();
        //               txtSalaries.Text = dt.Rows[0]["Salaries"].ToString();
        //               txtAttendanceRecord.Text = dt.Rows[0]["AttendanceRecord"].ToString();
        //               ddlMaintainanceAndRepairs.SelectedValue = dt.Rows[0]["MaintainanceAndRepairs"].ToString();
        //               txtMaterialCharges.Text = dt.Rows[0]["MaterialCharges"].ToString();
        //               txtLabourCharges.Text = dt.Rows[0]["LabourCharges"].ToString();
        //               txtMiscCharges.Text = dt.Rows[0]["MicsCharges"].ToString();
        //               ddlAdvertisementAndOfficeExpenses.SelectedValue = dt.Rows[0]["AdvertisementAndOfficeExpenses"].ToString();
        //               ddlCommisionPaidForTenants.SelectedValue = dt.Rows[0]["CommisionPaidForTenants"].ToString();
        //               ddlVehicleExpanceAndTransportaion.SelectedValue = dt.Rows[0]["VehicleExpanceAndTransportaion"].ToString();
        //               txtToiletries.Text = dt.Rows[0]["Toiletries"].ToString();
        //               txtMiscellaneousExpences.Text = dt.Rows[0]["MiscellaneousExpences"].ToString();


        //               btnsubmit.Visible = false;
        //               btnUpdate.Visible = true;
        //               ViewState["ExpansesID"] = dt.Rows[0]["ExpansesID"].ToString();
        //               ClientScript.RegisterStartupScript(GetType(), "", "showmodal();", true);

        //           }
        //           else
        //           {
        //               ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Edited !');", true);
        //           }
        //}
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        //        DateTime dtpaidon = DateTime.Now,
        //              dtBillReDate = DateTime.Now;
        //        try
        //        {
        //            dtpaidon = DateTime.ParseExact(txtpaidon.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        //            dtBillReDate = DateTime.ParseExact(txtBillReDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        //        }
        //        catch
        //        {

        //        }
        //        int inserted = dl.updateExpanse(ddlexpense.SelectedValue, ddlpaymentype.SelectedValue, ddlproperty.SelectedValue, ddlvendor.SelectedValue, txtpaidby.Text, dtpaidon, txtamount.Text, txtdescrition.Text, txtRent.Text, ddlOwnerName.SelectedValue, txtRentAmount.Text, txtPeriod.Text, ddlBillAndRecharge.SelectedValue, dtBillReDate, txtMOP.Text, txtPG.Text, txtAccountID.Text, txtCAno.Text, txtRemarks.Text, ddlRation.SelectedValue, txtQuantity.Text, ddlSalaryPaid.SelectedValue, txtNumberOfStaff.Text, txtSalaries.Text, txtAttendanceRecord.Text, ddlMaintainanceAndRepairs.SelectedValue, txtMaterialCharges.Text, txtLabourCharges.Text, txtMiscCharges.Text, ddlAdvertisementAndOfficeExpenses.SelectedValue, ddlCommisionPaidForTenants.SelectedValue, ddlVehicleExpanceAndTransportaion.Text, txtToiletries.Text, txtMiscellaneousExpences.Text, ViewState["ExpansesID"].ToString());
        //        if (inserted > 0)
        //        {
        //            btnsubmit.Visible = true;
        //            btnUpdate.Visible = false;
        //            clear();
        //            bindgrid();
        //        }
        //        else
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
        //        }
    }
}