using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Expanse : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            btnsubmit.Visible = true;
            btnUpdate.Visible = false;
            bindproperty();
            bindexpanse();
            bindvendorName();
            bindOwnerName();
        }
    }
    private void bindexpanse()
    {
        //DataTable dt = new DataTable();
        //dt = dl.getexpenselist();
        //if (dt.Rows.Count > 0)
        //{
        //    DataRow dw = dt.NewRow();
        //    dw[1] = "0";
        //    dw[3] = "--Select Expense--";
        //    dt.Rows.InsertAt(dw, 0);
        //    ddlexpense.DataSource = dt;
        //    ddlexpense.DataTextField = "ServiceName";
        //    ddlexpense.DataValueField = "AddonServiceID";
        //    ddlexpense.DataBind();
        //}
        //else
        //{
        //    ddlexpense.DataSource = null;
        //    ddlexpense.DataBind();
        //}
    }
    private void bindvendorName()
    {
        //DataTable dt = new DataTable();
        //dt = dl.getexpensevendorName();
        //if (dt.Rows.Count > 0)
        //{
        //    DataRow dw = dt.NewRow();
        //    dw[0] = "0";
        //    dw[1] = "--Select Vendor--";
        //    dt.Rows.InsertAt(dw, 0);
        //    ddlvendor.DataSource = dt;
        //    ddlvendor.DataTextField = "VendorName";
        //    ddlvendor.DataValueField = "VendorID";
        //    ddlvendor.DataBind();
        //}
        //else
        //{
        //    ddlvendor.DataSource = null;
        //    ddlvendor.DataBind();
        //}
    }
    private void bindproperty()
    {
        DataTable dt = new DataTable();
        dt = dl.getHostelExpanse();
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
    public void bindgrid()
    {
        if (Request.Cookies["WareHouseID"] != null)
        {
            string warehouseid = Request.Cookies["WareHouseID"].Value;
            DataTable dt = new DataTable();
            dt = dl.getExpanse();
            gvdata.DataSource = dt;
            gvdata.DataBind();
        }
    }
    private void bindOwnerName()
    {
        DataTable dt = new DataTable();
        dt = dl.getexpenseOwnerName();
        if (dt.Rows.Count > 0)
        {
            DataRow dw = dt.NewRow();
            dw[0] = "0";
            dw[1] = "--Select OwnerName--";
            dt.Rows.InsertAt(dw, 0);
            ddlvendor.DataSource = dt;
            ddlvendor.DataTextField = "OwnerName";
            ddlvendor.DataValueField = "PropertyID";
            ddlvendor.DataBind();
        }
        else
        {
            ddlvendor.DataSource = null;
            ddlvendor.DataBind();
        }
    }
    protected void btnCAncel_Click(object sender, EventArgs e)
    {
    }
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
    protected void btnsubmit_Click(object sender, EventArgs e)
    {

        if (!String.IsNullOrEmpty(ddlexpense.SelectedValue))
        {
            DataTable dtuser = new DataTable();
            DateTime dtPaymentDate = DateTime.Now;
            decimal amount = 0;
            if (!string.IsNullOrEmpty(txtamount.Text))
            {
                amount = Convert.ToDecimal(txtamount.Text);
            }
            try
            {
                dtPaymentDate = DateTime.ParseExact(txtPaymentDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                //dtBillReDate = DateTime.ParseExact(txtBillReDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            }
            catch
            {

            }
            if (ddlexpense.SelectedValue == "Rent")
            {
                //query = "select * from tblrentexpense where RentExpenseID ='" + RentExpenseID + "'";
                int inserted = dl.insertRent(amount, dtPaymentDate, ddlHostelID.SelectedValue, ddlvendor.SelectedValue, "", txtpaidby.Text);
                if (inserted > 0)
                {
                    clear();
                    //bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
                }
            }

            else if (ddlexpense.SelectedValue == "Bills & Recharges")
            {
                //query = "select * from tblrechargeexpense where RechargeExpenseID = '" + RechargeExpenseID + "'";
                int inserted = dl.insertBillAndRecharge(txtexpensename.Text, amount, dtPaymentDate, ddlHostelID.SelectedValue, "", txtpaidby.Text);
                if (inserted > 0)
                {
                    clear();
                    //bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
                }
            }
            else if (ddlexpense.SelectedValue == "Ration")
            {
                // query = "select * from tblrationexpense where RationID = '" + RationID + "'";
                int inserted = dl.insertRation(txtexpensename.Text, dtPaymentDate, amount, ddlHostelID.SelectedValue, "", txtpaidby.Text);
                if (inserted > 0)
                {
                    clear();
                    //bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
                }
            }
            else if (ddlexpense.SelectedValue == "Salary Paid")
            {
                //query = "select * from tblmaintainanceexpense where MaintainanceExpenseID = '" + MaintainanceExpenseID + "'";
                //int inserted = dl.insertSalaryPaid(ddlexpense.SelectedValue, ddlpaymentype.SelectedValue, ddlproperty.SelectedValue, txtpaidby.Text, dtpaidon, txtamount.Text, txtdescrition.Text, txtexpensename.Text, txtRemarks.Text);
                //if (inserted > 0)
                //{
                //    clear();
                //    //bindgrid();
                //}
                //else
                //{
                //    ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
                //}
            }
            else if (ddlexpense.SelectedValue == "Maintainance & Repairs")
            {

                if (!string.IsNullOrEmpty(txtamount.Text))
                {
                    amount = Convert.ToDecimal(txtamount.Text);
                }

                //   query = "select * from tblmaintainanceexpense where MaintainanceExpenseID = '" + MaintainanceExpenseID + "'";
                int inserted = dl.insertMaintainanceRepairs(txtexpensename.Text, amount, dtPaymentDate, Convert.ToInt32(ddlHostelID.SelectedValue), 1, txtpaidby.Text);
                if (inserted > 0)
                {
                    clear();
                    //bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
                }
            }
            else if (ddlexpense.SelectedValue == "Advertisement & Office Expanses")
            {
                //query = "select * from tbladvertisementexpense where AdvertisementID = '" + AdvertisementID + "'";
                int inserted = dl.insertAdvertisementExpense(txtexpensename.Text, amount, dtPaymentDate, ddlHostelID.SelectedValue, "", txtpaidby.Text);
                if (inserted > 0)
                {
                    clear();
                    //bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
                }
            }
            else if (ddlexpense.SelectedValue == "Commision Paid for Tenants")
            {
                //query = "select * from tblcommisionexpense where CommisionExpenseID = '" + CommisionExpenseID + "'";
                int inserted = dl.insertCommisionExpense(txtexpensename.Text, amount, dtPaymentDate, ddlHostelID.SelectedValue, "", txtpaidby.Text);
                if (inserted > 0)
                {
                    clear();
                    //bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
                }
            }

            else if (ddlexpense.SelectedValue == "Vehicle Expenses and Transportation")
            {
                // query = "select * from tblvehicleexpense where VehicleExpenseID = '" + VehicleExpenseID + "'";
                int inserted = dl.insertVehicleExpense(txtexpensename.Text, amount, dtPaymentDate, ddlHostelID.SelectedValue, "", txtpaidby.Text);
                if (inserted > 0)
                {
                    clear();
                    //bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
                }
            }

            else if (ddlexpense.SelectedValue == "Toiletries")
            {
                // query = "select * from tbltoiletriesexpense where ToiletriesexpenseID = '" + ToiletriesexpenseID + "'";
                int inserted = dl.insertToiletries(txtexpensename.Text, amount, dtPaymentDate, ddlHostelID.SelectedValue, "", txtpaidby.Text);
                if (inserted > 0)
                {
                    clear();
                    //bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
                }
            }
            else if (ddlexpense.SelectedValue == "Miscellaneous Expences")
            {
                // query = "select * from tblmiscellaneousexpense where MiscellaneousExpenseID = '" + MiscellaneousExpenseID + "'";
                int inserted = dl.insertMiscellaneousExpences(txtexpensename.Text, amount, dtPaymentDate, ddlHostelID.SelectedValue, "2", txtpaidby.Text);
                if (inserted > 0)
                {
                    clear();
                    //bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
                }

            }
        }
    }
    public void clear()
    {
        btnsubmit.Visible = true;
        btnUpdate.Visible = false;
        ddlexpense.SelectedIndex = 0;
        ddlpaymentype.SelectedIndex = 0;
        ddlHostelID.SelectedIndex = 0;
        txtpaidby.Text = "";
        txtPaymentDate.Text = "";
        txtamount.Text = "";
        txtdescrition.Text = "";
        txtexpensename.Text = "";
    }
    protected void btnDel_Click1(object sender, EventArgs e)
    {

        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            int inserted = dl.deleteExpanse(id);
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
    protected void btnEdit_Click1(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            DataTable dt = new DataTable();
            dt = dl.EditExpanse(id);
            if (dt.Rows.Count > 0)
            {
                ddlexpense.SelectedValue = dt.Rows[0]["ExpensesType"].ToString();
                ddlpaymentype.SelectedValue = dt.Rows[0]["PaymentType"].ToString();
                ddlHostelID.SelectedValue = dt.Rows[0]["Property"].ToString();
                //ddlvendor.SelectedValue = dt.Rows[0]["VendorName"].ToString();
                txtpaidby.Text = dt.Rows[0]["PaidBy"].ToString();
                txtPaymentDate.Text = dt.Rows[0]["PaidOn"].ToString();
                txtamount.Text = dt.Rows[0]["Amount"].ToString();
                txtdescrition.Text = dt.Rows[0]["Descrition"].ToString();
                txtexpensename.Text = dt.Rows[0]["BillAndRecharge"].ToString();
                btnsubmit.Visible = false;
                btnUpdate.Visible = true;
                ViewState["ExpansesID"] = dt.Rows[0]["ExpansesID"].ToString();
                ClientScript.RegisterStartupScript(GetType(), "", "showmodal();", true);

            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Edited !');", true);
            }
        }
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        DateTime dtPaymentDate = DateTime.Now,
              dtBillReDate = DateTime.Now;
        try
        {
            dtPaymentDate = DateTime.ParseExact(txtPaymentDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
        catch
        {

        }
        int inserted = dl.updateExpanse(ddlexpense.SelectedValue, ddlpaymentype.SelectedValue, ddlHostelID.SelectedValue, txtpaidby.Text, dtPaymentDate, txtamount.Text, txtdescrition.Text, txtexpensename.Text, ViewState["ExpansesID"].ToString());
        if (inserted > 0)
        {
            btnsubmit.Visible = true;
            btnUpdate.Visible = false;
            clear();
            bindgrid();
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
        }
    }
    protected void ddlexpense_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlexpense.SelectedItem.Text == "Rent")
            {
                dvownername.Style.Add("Display", "block");
                dvexpansename.Style.Add("Display", "none");
            }
            else
            {
                dvownername.Style.Add("Display", "none");
                dvexpansename.Style.Add("Display", "block");
            }
        }
        catch { }
    }
}