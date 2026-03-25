using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class showAttendanceAndSalary : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            btnsubmit.Visible = true;
            btnUpdate.Visible = false;
            bindgrid();

        }
    }

    public void bindgrid()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Select", typeof(bool));
        dt.Columns.Add("Day");
        dt.Columns.Add("Month");
        dt.Rows.Add();
        dt.Rows[0]["Select"] = true;
        dt.Rows[0]["Day"] = "friday";
        dt.Rows[0]["Month"] = "April";
        gvdata.DataSource = dt;
        gvdata.DataBind();

        int month = ddlMonth.SelectedIndex + 1;
        int year = DateTime.Now.Year;

        int days = System.DateTime.DaysInMonth(month, year);
        DateTimeFormatInfo info = DateTimeFormatInfo.GetInstance(null);
        for (int i = 1; i < 13; i++)
        {
            // month.Items.Add(new ListItem(info.GetMonthName(i).ToString(), i.ToString()));

        }

    }
    protected void Button1_Click(object sender, EventArgs e)
    {


    }

    //    public void clear()
    //    {




    protected void btnCAncel_Click(object sender, EventArgs e)
    {
        //        clear();
    }
    //    protected void btnUpdate_Click(object sender, EventArgs e)
    //    {
    //        //int inserted = dl.updatecustomer(txtc_name.Text, txtc_add.Text, txtcontact_no.Text, HDNID.Value);
    //        //if (inserted > 0)
    //        //{
    //        //    clear();
    //        //    bindgrid();          
    //        //}
    //        //else
    //        //{
    //        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
    //        //}
    //    }
    protected void gvdata_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //        //if (e.CommandName == "editRecord")
        //        //{
        //        //    if (Request.Cookies["WareHouseID"] != null)
        //        //    {
        //        //        string warehouseid = Request.Cookies["WareHouseID"].Value;
        //        //        string ID = Convert.ToString(e.CommandArgument.ToString());
        //        //        HDNID.Value = ID;
        //        //        DataTable dt = new DataTable();
        //        //        dt = dl.getcustomerbyid(ID, warehouseid);
        //        //        if (dt.Rows.Count > 0)
        //        //        {
        //        //            txtc_name.Text = dt.Rows[0]["Name"].ToString();
        //        //            txtc_add.Text = dt.Rows[0]["Address"].ToString();
        //        //            txtcontact_no.Text = dt.Rows[0]["MobileNo"].ToString();
        //        //            btnUpdate.Visible = true;
        //        //            btnSubmit.Visible = false;
        //        //        }
        //        //    }
        //        //}

        //        //    if (e.CommandName == "removeRecord")
        //        //    {
        //        //        string ID = Convert.ToString(e.CommandArgument.ToString());
        //        //        int inserted = dl.removecustomer(ID);
        //        //        if (inserted > 0)
        //        //        {
        //        //            bindgrid();
        //        //        }
        //        //        else
        //        //        {
        //        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Delete", "alert('Record Not Deleted !');", true);
        //        //        }
        //        //    }
    }
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        //        //Button lnkbtn = sender as Button;
        //        //if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        //        //{
        //        //    int id = Convert.ToInt32(lnkbtn.CommandArgument);
        //        //    DataTable dt = new DataTable();
        //        //    dt = dl.EditAddPromotionbyid(id);
        //        //    if (dt.Rows.Count > 0)
        //        //    {
        //        //        txtName.Text = dt.Rows[0]["Name"].ToString();
        //        //        txtValidFrom.Text = dt.Rows[0]["ValidFrom"].ToString();
        //        //        ddlStatus.SelectedValue = dt.Rows[0]["Status"].ToString();
        //        //        ddlDiscount.SelectedValue = dt.Rows[0]["Discount"].ToString();
        //        //        txtValidTo.Text = dt.Rows[0]["ValidTo"].ToString();
        //        //        btnSubmit.Visible = false;
        //        //        btnUpdate.Visible = true;
        //        //        ViewState["PromotionID"] = dt.Rows[0]["PromotionID"].ToString();


        //        //    }
        //        //    else
        //        //    {
        //        //        ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Edited !');", true);
        //        //    }
        //        //}
    }
    protected void btnDel_Click(object sender, EventArgs e)
    {
        //        Button lnkbtn = sender as Button;
        //        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        //        {
        //            int id = Convert.ToInt32(lnkbtn.CommandArgument);
        //            int inserted = dl.deletecompanyratebyid(id);
        //            if (inserted > 0)
        //            {
        //                bindgrid();
        //            }
        //            else
        //            {
        //                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Deleted !');", true);
        //            }
        //        }
        //    }
        //    protected void btnUpdate_Click1(object sender, EventArgs e)
        //    {
        //        //int inserted = dl.updateAddPromotionbyid(txtName.Text, txtValidFrom.Text, ddlStatus.SelectedValue, ddlDiscount.SelectedValue, txtValidTo.Text, ViewState["PromotionID"].ToString());
        //        //if (inserted > 0)
        //        //{
        //        //    btnSubmit.Visible = true;
        //        //    btnUpdate.Visible = false;
        //        //    clear();
        //        //    bindgrid();
        //        //}
        //        //else
        //        //{
        //        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
        //        //}
    }


    protected void btnAdd_Click(object sender, EventArgs e)
    {
        //        DataTable dtuser = new DataTable();
        //        if (Request.Cookies["WareHouseID"] != null)
        //        {
        //            string warehouseid = Request.Cookies["WareHouseID"].Value;
        //            foreach (GridViewRow dr in gvdata.Rows)
        //            {
        //                TextBox txtPriceWithFood = (TextBox)dr.FindControl("txtPriceWithFood");
        //                TextBox txtPriceWithoutFood = (TextBox)dr.FindControl("PriceWithOutFood");
        //                HiddenField hdf = (HiddenField)dr.FindControl("HiddenField1");
        //                Label RoomName = (Label)dr.FindControl("Label1");
        //                decimal PriceWithFood = 0, PriceWithoutFood = 0;
        //                try
        //                {
        //                    if (!string.IsNullOrEmpty(txtPriceWithFood.Text))
        //                    {
        //                        PriceWithFood = Convert.ToDecimal(txtPriceWithFood.Text);
        //                    }
        //                    if (!string.IsNullOrEmpty(txtPriceWithoutFood.Text))
        //                    {
        //                        PriceWithoutFood = Convert.ToDecimal(txtPriceWithoutFood.Text);
        //                    }
        //                }
        //                catch
        //                {

        //                }
        //                int inserted = dl.insertCompanyRate(hdf.Value, PriceWithFood, PriceWithoutFood, ddlHostels.SelectedValue, ddlCompanyName.SelectedValue);
        //                if (inserted > 0)
        //                {
        //                    clear();
        //                    bindgrid();
        //                }
        //                else
        //                {
        //                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
        //                }
        //            }
        //        }
    }
    protected void btnaction_Click(object sender, EventArgs e)
    {
        //         Button lnkbtn = sender as Button;
        //         if (!String.IsNullOrEmpty(lnkbtn.CommandArgument) && !String.IsNullOrEmpty(lnkbtn.CommandName))
        //         {
        //             ddlHostels.SelectedValue = lnkbtn.CommandName;
        //             ddlCompanyName.SelectedValue = lnkbtn.CommandArgument;
        //             ddlCompanyName_SelectedIndexChanged(sender, e);
        //             ClientScript.RegisterStartupScript(GetType(), "", "showmodal();", true);
        //         }
    }
    //    protected void ddlCompanyName_SelectedIndexChanged(object sender, EventArgs e)
    //    {
    //            bindgrid();
    //    }
    //}
    protected void btnsubmit_Click(object sender, EventArgs e)
    {

        //if (!String.IsNullOrEmpty(cbSelect.Checked==true))
        //{
        //  if(cbSelect.Checked==true)
        //  {
        //    DataTable dtuser = new DataTable();
        //    if (Request.Cookies["WareHouseID"] != null)
        //    {
        //        string warehouseid = Request.Cookies["WareHouseID"].Value;
        //        //DateTime dtpaidon = DateTime.Now,
        //        //dtBillReDate = DateTime.Now;
        //        //try
        //        //{
        //        //    dtpaidon = DateTime.ParseExact(txtpaidon.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        //        //    dtBillReDate = DateTime.ParseExact(txtBillReDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        //        //}
        //        //catch
        //        //{

        //        //}

        //        foreach (Gridviewrow gvr in Gridview1.Rows)
        //        {
        //            if (((CheckBox)gvr.findcontrol("CheckBox1")).Checked == true)
        //            {

        //                int uPrimaryid = gvr.cells["uPrimaryID"];
        //            }
        //        }


        //        int inserted = dl.insertShowAttendance(cbSelect.Checked, ddlMonth.SelectedValue);
        //        if (inserted > 0)
        //        {
        //            // clear();
        //            bindgrid();
        //        }
        //        else
        //        {
        //            ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
        //        }
        //    }
        //}

    }
    //public void clear()
    //{
    //    btnsubmit.Visible = true;
    //    btnUpdate.Visible = false;

    //    txtName.Text = "";
    //    txtPhoneNo.Text = "";
    //    txtPG.Text = "";
    //    txtPoliceVerificationStatue.Text = "";
    //    txtDateofJoining.Text = "";
    //    txtSalaryAmount.Text = "";
    //}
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
        //DateTime dtpaidon = DateTime.Now,
        //      dtBillReDate = DateTime.Now;
        //try
        //{
        //    dtpaidon = DateTime.ParseExact(txtpaidon.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        //    dtBillReDate = DateTime.ParseExact(txtBillReDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        //}
        //catch
        //{

        //}
        //int inserted = dl.updateExpanse(ddlexpense.SelectedValue, ddlpaymentype.SelectedValue, ddlproperty.SelectedValue, ddlvendor.SelectedValue, txtpaidby.Text, dtpaidon, txtamount.Text, txtdescrition.Text, txtRent.Text, ddlOwnerName.SelectedValue, txtRentAmount.Text, txtPeriod.Text, ddlBillAndRecharge.SelectedValue, dtBillReDate, txtMOP.Text, txtPG.Text, txtAccountID.Text, txtCAno.Text, txtRemarks.Text, ddlRation.SelectedValue, txtQuantity.Text, ddlSalaryPaid.SelectedValue, txtNumberOfStaff.Text, txtSalaries.Text, txtAttendanceRecord.Text, ddlMaintainanceAndRepairs.SelectedValue, txtMaterialCharges.Text, txtLabourCharges.Text, txtMiscCharges.Text, ddlAdvertisementAndOfficeExpenses.SelectedValue, ddlCommisionPaidForTenants.SelectedValue, ddlVehicleExpanceAndTransportaion.Text, txtToiletries.Text, txtMiscellaneousExpences.Text, ViewState["ExpansesID"].ToString());
        //if (inserted > 0)
        //{
        //    btnsubmit.Visible = true;
        //    btnUpdate.Visible = false;
        //    clear();
        //    bindgrid();
        //}
        //else
        //{
        //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
        //}
    }
    protected void cbSelect_CheckedChanged(object sender, EventArgs e)
    {
        if (cbSelect.Checked == true)
        {

            bindgrid();
        }


        //int year = DateTime.Now.Year;

        //int days = System.DateTime.DaysInMonth(year, month);
        //{
        //    for (int i = 1; i < 13; i++)
        //    {
        //        month.Items.Add(new ListItem(info.GetMonthName(i).ToString()));


    }


    protected void ddlMonth_TextChanged(object sender, EventArgs e)
    {
        //if (ddlMonth.SelectedIndex=='January')
        //{ 

        //}

        //ddlMonth.SelectedValue = ddlMonth.SelectedValue;   

        //foreach (ListItem item in ddlMonth.SelectedValue.Items)
        //{
        //    item.Selected = ddlMonth.SelectedValue;
        //}
    }
}