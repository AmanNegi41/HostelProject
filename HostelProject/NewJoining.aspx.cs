using HostelProject.Demo;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Web.UI;
public partial class NewJoining : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            bindHostel();
            btnSubmit.Visible = true;
            btnUpdate.Visible = false;
            LotNo();
            bindstate();
            ddlRoomType.SelectedItem.Text = "AC";
        }
    }
    private void bindstate()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = Dl.getstatebycontryid();
            if (dt.Rows.Count > 0)
            {
                ddlstate.DataSource = dt;
                ddlstate.DataTextField = "name";
                ddlstate.DataValueField = "id";
                ddlstate.DataBind();
            }
        }
        catch { }
    }
    private void BindDiscount()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = Dl.GetDiscount();
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr[0] = "0";
                dr[1] = "--Select DiscountType--";
                dt.Rows.InsertAt(dr, 0);
                ddlDiscountType.DataSource = dt;
                ddlDiscountType.DataTextField = "DiscountType";
                ddlDiscountType.DataValueField = "DiscountID";
                ddlDiscountType.DataBind();
            }
        }
        catch { }
    }
    public void bindHostel()
    {
        try
        {
            if (ddlHostelID == null)
                return;

            DataTable dt = Dl.getHostelbindNewJoin();

            // Reset dropdown even when DB returns null/empty
            ddlHostelID.DataSource = null;
            ddlHostelID.DataBind();

            if (dt != null && dt.Rows.Count > 0)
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
            else
            {
                ddlHostelID.Items.Add(new System.Web.UI.WebControls.ListItem("--Select Property--", "0"));
            }
        }
        catch
        {
            // Prevent page crash when DB call fails; show empty dropdown.
            if (ddlHostelID != null)
            {
                ddlHostelID.Items.Clear();
                ddlHostelID.Items.Add(new System.Web.UI.WebControls.ListItem("--Select Property--", "0"));
            }
        }
    }
    public void bindRoomNo()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = Dl.GetRoomNoByHostel(ddlHostelID.SelectedValue);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr[0] = "0";
                //dr[1] = "--Select Room No--";
                dt.Rows.InsertAt(dr, 0);
                DdlRoom.DataSource = dt;
                DdlRoom.DataValueField = "RoomID";
                DdlRoom.DataTextField = "RoomNo";
                DdlRoom.DataBind();
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    public void GetAge()
    {
        try
        {
            DateTime dob = Dl.GetIndianDate();
            dob = DateTime.ParseExact(txtdob.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            //txtage.Text = dob.ToString();
            TimeSpan tm = (DateTime.Now - dob);
            int age = (tm.Days / 365);
            txtage.Text = age.ToString();
            // age = txtage.Text;
        }
        catch (Exception)
        {
            throw;
        }
    }
    public void BindRoom()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = Dl.GetRoomBySharingType(ddlHostelID.SelectedValue);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr[1] = "0";
                dr[0] = "--Select Room No.--";
                dt.Rows.InsertAt(dr, 0);
                DdlRoom.DataSource = dt;
                DdlRoom.DataValueField = "RoomID";
                DdlRoom.DataTextField = "RoomNo";
                DdlRoom.DataBind();
            }
            else
            {
                if (DdlRoom.Items.Count > 0)
                {
                    DdlRoom.Items.Clear();
                }
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    public void LotNo()
    {
        try
        {
            string lotNo = "1";
            DataTable dt = new DataTable();
            dt = Dl.GetBillNo();
            if (dt.Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(dt.Rows[0][0].ToString()))
                {
                    string str = dt.Rows[0][0].ToString();
                    lotNo = (Convert.ToInt32(str) + 1).ToString();
                }
            }
            txtinvoicenumber.Text = lotNo.ToString();
        }
        catch
        { }
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        decimal rentpaid = 0, paiddeposit = 0, totaldeposit = 0, totalrent = 0, defaultrent = 0, defaultdeposit = 0, Height = 0, weight = 0, ACreading = 0, AfterDiscount = 0, maintenancecharge = 0, paymaintenance = 0;
        string paymentby = "";
        int hostelid = 0, age = 0, value = 0;
        if (Page.IsValid)
        {

            if (!String.IsNullOrEmpty(txtTenantName.Text))
            {
                DataTable dtuser = new DataTable();
                DateTime dtJoiningDate = Dl.GetIndianDate();
                DateTime dtstayingDate = Dl.GetIndianDate();
                DateTime dtdob = Dl.GetIndianDate();
                try
                {
                    if (!string.IsNullOrEmpty(txtJoiningDate.Text))
                    {
                        try
                        {
                            dtJoiningDate = DateTime.ParseExact(txtJoiningDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        }
                        catch { }
                    }
                    if (!string.IsNullOrEmpty(txtdob.Text))
                    {
                        try
                        {
                            dtdob = DateTime.ParseExact(txtdob.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        }
                        catch { }
                    }
                    if (!string.IsNullOrEmpty(txtstayingDate.Text))
                    {
                        try
                        {
                            dtstayingDate = DateTime.ParseExact(txtstayingDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        }
                        catch { }
                    }


                    if (!string.IsNullOrEmpty(txtafterdiscount.Text))
                    {
                        totalrent = Convert.ToDecimal(txtafterdiscount.Text);
                    }
                    if (!string.IsNullOrEmpty(txtrentpaid.Text))
                    {
                        rentpaid = Convert.ToDecimal(txtrentpaid.Text);
                    }
                    if (!string.IsNullOrEmpty(txttotaldeposit.Text))
                    {
                        totaldeposit = Convert.ToDecimal(txttotaldeposit.Text);
                    }
                    if (!string.IsNullOrEmpty(txtpaiddeposit.Text))
                    {
                        paiddeposit = Convert.ToDecimal(txtpaiddeposit.Text);
                    }
                    if (!string.IsNullOrEmpty(txtrent.Text))
                    {
                        defaultrent = Convert.ToDecimal(txtrent.Text);
                    }
                    if (!string.IsNullOrEmpty(txtsecurityDeposit.Text))
                    {
                        defaultdeposit = Convert.ToDecimal(txtsecurityDeposit.Text);
                    }
                    if (!string.IsNullOrEmpty(txtheight.Text))
                    {
                        Height = Convert.ToDecimal(txtheight.Text);
                    }
                    if (!string.IsNullOrEmpty(txtweight.Text))
                    {
                        weight = Convert.ToDecimal(txtweight.Text);
                    }
                    if (!string.IsNullOrEmpty(txtage.Text))
                    {
                        age = Convert.ToInt32(txtage.Text);
                    }
                    if (!string.IsNullOrEmpty(ddlHostelID.Text))
                    {
                        hostelid = Convert.ToInt32(ddlHostelID.SelectedValue);
                    }
                    if (!string.IsNullOrEmpty(txtacreading.Text))
                    {
                        ACreading = Convert.ToDecimal(txtacreading.Text);
                    }
                    if (!string.IsNullOrEmpty(ddlvalue.SelectedValue))
                    {
                        value = Convert.ToInt32(ddlvalue.SelectedValue);
                    }
                    if (!string.IsNullOrEmpty(txtafterdiscount.Text))
                    {
                        AfterDiscount = Convert.ToDecimal(txtafterdiscount.Text);
                    }
                    if (!string.IsNullOrEmpty(txtmaintenancecharge.Text))
                    {
                        maintenancecharge = Convert.ToDecimal(txtmaintenancecharge.Text);
                    }
                    if (!string.IsNullOrEmpty(txtpaymaintenance.Text))
                    {
                        paymaintenance = Convert.ToDecimal(txtpaymaintenance.Text);
                    }
                    if (Request.Cookies["AdminID"] != null)
                    {
                        paymentby = Request.Cookies["AdminID"].Value;
                    }
                }
                catch
                { }
                string FN = "", filepath = "", filepath1 = "", filepath2 = "", filepath3 = "";

                Guid guid = Guid.NewGuid();
                if (fuphoto.HasFile == true)
                {
                    FN = guid.ToString().Replace("-", "") + Path.GetExtension(fuphoto.PostedFile.FileName);
                    fuphoto.SaveAs(Server.MapPath("uploade/" + FN));
                    filepath = "uploade/" + FN;
                }
                Guid guid1 = Guid.NewGuid();
                if (fuproof.HasFile == true)
                {
                    FN = guid1.ToString().Replace("-", "") + Path.GetExtension(fuproof.PostedFile.FileName);
                    fuproof.SaveAs(Server.MapPath("uploade/" + FN));
                    filepath1 = "uploade/" + FN;
                }
                Guid guid2 = Guid.NewGuid();
                if (Upload1.HasFile == true)
                {
                    FN = "";
                    FN = guid2.ToString().Replace("-", "") + Path.GetExtension(Upload1.PostedFile.FileName);
                    Upload1.SaveAs(Server.MapPath("uploade/" + FN));
                    filepath2 = "uploade/" + FN;
                }
                Guid guid3 = Guid.NewGuid();
                if (Upload2.HasFile == true)
                {
                    FN = "";
                    FN = guid3.ToString().Replace("-", "") + Path.GetExtension(Upload2.PostedFile.FileName);
                    Upload2.SaveAs(Server.MapPath("uploade/" + FN));
                    filepath3 = "uploade/" + FN;
                }

                string fileval = "";
                string fileval1 = "";
                string fileval2 = "";
                string fileval3 = "";
                if (!string.IsNullOrEmpty(filepath))
                {
                    fileval = filepath;
                }
                else
                {
                    fileval = hiddenforimg.Value;
                }
                if (!string.IsNullOrEmpty(filepath1))
                {
                    fileval1 = filepath1;
                }
                else
                {
                    fileval1 = HiddenField1.Value;
                }
                if (!string.IsNullOrEmpty(filepath2))
                {
                    fileval2 = filepath2;
                }
                else
                {
                    fileval2 = HiddenField2.Value;
                }
                if (!string.IsNullOrEmpty(filepath3))
                {
                    fileval3 = filepath3;
                }
                else
                {
                    fileval3 = HiddenField3.Value;
                }
                decimal discountval = 0;
                if (!string.IsNullOrEmpty(hfdiscountval.Value))
                {
                    discountval = Convert.ToDecimal(hfdiscountval.Value);
                }
                string rentdescription = "To Rent" + " (" + dtJoiningDate.ToString("dd/MM/yyyy") + " to " + dtstayingDate.ToString("dd/MM/yyyy") + ")";
                int inserted = Dl.insertNewJoining(txtTenantName.Text, Dl.GetIndianDate(), txtage.Text, rblgender.SelectedItem.Text, txtPhoneNo1.Text, txtphoneNo2.Text, txtemail.Text, fileval, txtfathersname.Text, ddloccupation.SelectedItem.Text, txtcontactno1.Text, txtcontactno2.Text, ddlpurpose.SelectedItem.Text, fileval1, txtlocation.Text, txthno.Text, txtPS.Text, txtvillage.Text, txttehsil.Text, ddldistt.SelectedValue, ddlstate.SelectedValue, ddlCountry.SelectedValue, ddladdressidproof.SelectedItem.Text, txtdescriptions.Text, fileval2, fileval3, ddlpolicestation.SelectedItem.Text, Height, weight, Ddleyes.SelectedItem.Text, ddlhair.SelectedItem.Text, ddlface.SelectedItem.Text, ddlcomplexion.SelectedItem.Text, txtidentificationmark.Text, ddlmediator.SelectedItem.Text, txtmediatorname.Text, hostelid, ddlRoomType.SelectedItem.Text, DdlRoom.SelectedValue, ddlbedcount.SelectedValue, defaultrent, defaultdeposit, ddllease.SelectedItem.Text, dtJoiningDate, ddlbillingcycle.SelectedItem.Text, ddlstay.SelectedValue, dtstayingDate, totalrent, rentpaid, ddlpaymentmode.SelectedItem.Text, ddlpayment.SelectedItem.Text, totaldeposit, paiddeposit, txtacntname.Text, txtacntno.Text, txtbank.Text, txtbranchname.Text, txtifsc.Text, txtremark.Text, txtinvoicenumber.Text, ddlDiscountType.SelectedItem.Text, value, ACreading, ddlperiod.SelectedItem.Text, discountval, rentdescription, maintenancecharge, paymaintenance, paymentby);
                try
                {
                    if (inserted > 0)
                    {
                        ViewState["ID"] = inserted;
                        //               clear();s
                        int otp = 0;
                        otp = new Random().Next(1000, 9999);
                        string mob = txtPhoneNo1.Text;
                        string msg = "Your OTP For Book My Bed Is " + otp.ToString();
                        SendSms sd = new SendSms();
                        sd.SendSMSToClient(mob, msg);
                        lblmsg.Text = "OTP has been Sent to your Registered mobile no ending with '" + mob.Substring(mob.Length - 2) + "'";
                        Session["OTP"] = otp;
                        ClientScript.RegisterStartupScript(GetType(), "", "showmodal2();", true);
                        sendemail1();
                        DataTable dt = new DataTable();
                        dt = Dl.GetTermsandcondition();
                        if (dt.Rows.Count > 0)
                        {
                            dvtermcondition.InnerHtml = dt.Rows[0]["Termsandcondition"].ToString();
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
                    }
                }
                catch
                {
                    throw;
                }
            }
        }
    }
    private String GetFormattedMessageHTML()
    {
        return "<!DOCTYPE html> " +
            "<html xmlns=\"http://www.w3.org/1999/xhtml\">" +
            "<head>" +
                "<title>Email</title>" +
            "</head>" +
            "<body style=\"font-family:'Century Gothic'\">" +
                "<h1 style=\"text-align:center;\"> " + txtTenantName.Text + "</h1>" +
                "<h2 style=\"font-size:14px;\">" +
                    "Phone Number : " + txtPhoneNo1.Text + " <br />" +
                    "Email: " + txtemail.Text + "<br />" +
                "</h2>" +
            "</body>" +
            "</html>";
    }

    public void clear()
    {
        btnSubmit.Visible = true;
        btnUpdate.Visible = false;
        txtTenantName.Text = "";
        txtacntno.Text = "";
        txtbank.Text = "";
        txtemail.Text = "";
        txtemail.Text = "";
        txtifsc.Text = "";
        txtinvoicenumber.Text = "";
        txtJoiningDate.Text = "";
        txtpaiddeposit.Text = "";
        txtremark.Text = "";
        txtrent.Text = "";
        txtrentpaid.Text = "";
        txtsecurityDeposit.Text = "";
        txtstayingDate.Text = "";
        txtheight.Text = "";
        txtweight.Text = "";
        txtdob.Text = "";
        txtidentificationmark.Text = "";
        txthno.Text = "";
        txtvillage.Text = "";
        txtPS.Text = "";
        txttehsil.Text = "";

    }
    protected void btnCAncel_Click(object sender, EventArgs e)
    {
        clear();
    }
    private void bindroomprice()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = Dl.getroomprice(DdlRoom.SelectedItem.Text, ddlHostelID.SelectedValue);
            if (dt.Rows.Count > 0)
            {
                if (chkfood.Checked == true)
                {
                    txtrent.Text = dt.Rows[0]["PriceWithoutFood"].ToString();
                    txtsecurityDeposit.Text = dt.Rows[0]["PriceWithoutFood"].ToString();
                    txttotaldeposit.Text = txtsecurityDeposit.Text;
                    UpdatePanel1.Update();
                    ViewState["AgreedRent"] = dt.Rows[0]["PriceWithoutFood"].ToString();
                }
                else
                {
                    txtrent.Text = dt.Rows[0]["PriceWithFood"].ToString();
                    txtsecurityDeposit.Text = dt.Rows[0]["PriceWithFood"].ToString();
                    txttotaldeposit.Text = txtsecurityDeposit.Text;
                    UpdatePanel1.Update();
                    ViewState["AgreedRent"] = dt.Rows[0]["PriceWithFood"].ToString();
                }
            }
            else
            {
                txtrent.Text = "0";
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    private void bindbed()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = Dl.getbedbyid(DdlRoom.SelectedValue, ddlHostelID.SelectedValue);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.NewRow();
                dr[0] = "0";
                dr[1] = "--Select Bed--";
                dt.Rows.InsertAt(dr, 0);
                ddlbedcount.DataSource = dt;
                ddlbedcount.DataValueField = "BedID";
                ddlbedcount.DataTextField = "BedName";
                ddlbedcount.DataBind();
            }
            else
            {
                ddlbedcount.DataSource = null;
                ddlbedcount.DataBind();
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    protected void chkfood_CheckedChanged(object sender, EventArgs e)
    {
        bindroomprice();
    }

    protected void ddllease_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddllease.SelectedItem.Text == "Monthly")
        {
            ddlbillingcycle.Enabled = true; ;
        }
        else if (ddllease.SelectedItem.Text == "Short Stay/Per Day")
        {
            ddlbillingcycle.Enabled = false;
        }
        UpdatePanel1.Update();
    }
    protected void ddlpaymentmode_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlpaymentmode.SelectedItem.Text == "Account")
        {
            ddlpayment.Enabled = true;
        }
        else if (ddlpaymentmode.SelectedItem.Text == "Cash")
        {
            ddlpayment.Enabled = false;
        }
    }
    protected void ddlbillingcycle_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DateTime dtjoining = new DateTime();
            dtjoining = Convert.ToDateTime(DateTime.ParseExact(txtJoiningDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture));
            if (ddlbillingcycle.SelectedItem.Text == "One to One")
            {
                DateTime dtcurrent = dtjoining;
                int lastdays = 0, currentdate = 0;
                string monthval = "0";
                currentdate = dtjoining.Day;
                if (dtjoining.Month.ToString().Length == 1)
                {
                    monthval = "0" + dtjoining.Month.ToString();
                }
                else monthval = dtjoining.Month.ToString();
                lastdays = DateTime.DaysInMonth(dtcurrent.Year, dtcurrent.Month) + 1;
                txttotalrent.Text = (Decimal.Round(((lastdays - currentdate) * (Convert.ToDecimal(txtrent.Text) / (lastdays - 1))), 0, MidpointRounding.AwayFromZero)).ToString();
                txtstayingDate.Text = ((lastdays - 1) + "/" + monthval + "/" + dtjoining.Year);
                txtafterdiscount.Text = txttotalrent.Text;
            }
            else
            {
                txttotalrent.Text = txtrent.Text;
                txtafterdiscount.Text = txttotalrent.Text;
                txtstayingDate.Text = dtjoining.AddDays(30).ToString("dd/MM/yyyy");
            }
            UpdatePanel1.Update();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    protected void txtstayingDate_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddllease.SelectedItem.Text == "Monthly")
            {
            }
            else if (ddllease.SelectedItem.Text == "Short Stay/Per Day")
            {
                if (ddlstay.SelectedItem.Text == "Exact Date")
                {
                    DateTime dtjoining = new DateTime(); DateTime dtstaying = new DateTime();
                    dtjoining = Convert.ToDateTime(txtJoiningDate.Text);
                    dtstaying = Convert.ToDateTime(txtstayingDate.Text);
                    TimeSpan difference = dtstaying - dtjoining;
                    int days = Convert.ToInt32(difference.TotalDays);
                    txttotalrent.Text = (Decimal.Round((days) * (Convert.ToDecimal(txtrent.Text) / 30), 0, MidpointRounding.AwayFromZero)).ToString();
                }
            }
        }
        catch { }
    }
    protected void DdlRoom_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindroomprice();
        bindbed();
    }
    protected void ddlHostelID_SelectedIndexChanged(object sender, EventArgs e)
    {
        //bindRoomNo();
        BindRoom();
    }
    protected void txtdob_TextChanged(object sender, EventArgs e)
    {
        GetAge();

    }
    protected void ddlstate_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            dt = Dl.bindcity(ddlstate.SelectedValue);
            if (dt.Rows.Count > 0)
            {
                ddldistt.DataSource = dt;
                ddldistt.DataTextField = "name";
                ddldistt.DataValueField = "id";
                ddldistt.DataBind();
            }
        }
        catch { }
    }
    protected void ddlDiscountType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlDiscountType.SelectedItem.Text == "Amount")
            {
                DataTable dt = new DataTable();
                dt = Dl.GetDiscountAMount();
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.NewRow();
                    dr[2] = "--Discount--";
                    dr[1] = "0";
                    dt.Rows.InsertAt(dr, 0);
                    ddlvalue.DataSource = dt;
                    ddlvalue.DataTextField = "Discount";
                    ddlvalue.DataValueField = "DiscountID";
                    ddlvalue.DataBind();
                }
            }
            else if (ddlDiscountType.SelectedItem.Text == "Percentage")
            {
                DataTable dt1 = new DataTable();
                dt1 = Dl.GetDiscountPercentage();
                if (dt1.Rows.Count > 0)
                {
                    DataRow dr = dt1.NewRow();
                    dr[2] = "--Discount--";
                    dr[1] = "0";
                    dt1.Rows.InsertAt(dr, 0);
                    ddlvalue.DataSource = dt1;
                    ddlvalue.DataTextField = "Discount";
                    ddlvalue.DataValueField = "DiscountID";
                    ddlvalue.DataBind();
                }
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    protected void lblresendotp_Click(object sender, EventArgs e)
    {
        try
        {
            int otp = new Random().Next(1000, 9999);
            Session["OTP"] = otp;
            string mob = txtPhoneNo1.Text;
            string msg = "Your OTP For Book My Bed Is " + otp.ToString();
            SendSms sd = new SendSms();
            sd.SendSMSToClient(mob, msg);
            lblmsg.Text = "OTP has been Sent to your Registered mobile no ending with '" + mob.Substring(mob.Length - 2) + "'";
            ClientScript.RegisterStartupScript(GetType(), "", "showmodal1();", true);
        }
        catch (Exception)
        {

            throw;
        }
    }
    protected void btnVerifyOTP_Click(object sender, EventArgs e)
    {
        try
        {
            string otp = Session["OTP"].ToString();
            if (otp == txtotp.Text)
            {
                //update code here
                int updated = Dl.updateStatusforbooking(ViewState["ID"].ToString());

                string mob = txtPhoneNo1.Text;
                string msg = "Welcome Book My Bed";
                SendSms sd = new SendSms();
                sd.SendSMSToClient(mob, msg);

                Session["USERDATA"] = Session["USERDATA"];
                Response.Redirect("TenantJoining.aspx", true);
                Session["OTP"] = null;
                clear();
            }
            else
            {
                lblmsg.Text = "Invalid OTP";
                ClientScript.RegisterStartupScript(GetType(), "", "showmodal1();", true);
                //ClientScript.RegisterStartupScript(GetType(), "", "showmodal2();", true);                
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    protected void chk_CheckedChanged(object sender, EventArgs e)
    {
        ClientScript.RegisterStartupScript(GetType(), "", "showmodal1();", true);
    }
    protected void ddlvalue_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlDiscountType.SelectedItem.Text == "Amount")
            {
                decimal discount = 0;
                try
                {
                    discount = Convert.ToDecimal(ddlvalue.SelectedItem.Text);
                    hfdiscountval.Value = ddlvalue.SelectedItem.Text;
                }
                catch { }
                txtafterdiscount.Text = (Convert.ToDecimal(txttotalrent.Text) - discount).ToString();
            }
            else if (ddlDiscountType.SelectedItem.Text == "Percentage")
            {
                decimal discount = 0;
                try
                {
                    discount = ((Convert.ToDecimal(txttotalrent.Text.Replace("%", "")) * Convert.ToDecimal(ddlvalue.SelectedItem.Text)) / 100);
                    hfdiscountval.Value = discount.ToString();
                }
                catch { }
                txtafterdiscount.Text = (Convert.ToDecimal(txttotalrent.Text) - discount).ToString();
            }
        }
        catch { }
    }
    protected void txtTenantName_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string name = txtTenantName.Text;
            txtacntname.Text = name.ToString();
        }
        catch (Exception)
        {

            throw;
        }
    }
    string msg = "";

    public HostelProject.Demo.DAL Dl = new HostelProject.Demo.DAL();

    public void sendemail1()
    {
        try
        {

            DataTable dt = new DataTable();
            dt = Dl.GetMessage();
            if (dt.Rows.Count > 0)
            {
                msg = dt.Rows[0]["Message"].ToString();
            }
            MailMessage mail = new MailMessage();
            //set the addresses 
            mail.From = new MailAddress("krishnasnegi007@gmail.com");
            mail.To.Add(txtemail.Text.Trim());
            //set the content 
            mail.Subject = "Welcome Book My Bed";
            mail.Body = msg;
            //         "Congratulation Your Registration Succesfull In Book My Bed & Your Room Number Is:" + DdlRoom.SelectedValue;
            //send the message 
            SmtpClient smtp = new SmtpClient("smtp.gmail.com");
            smtp.UseDefaultCredentials = false;
            NetworkCredential Credentials = new NetworkCredential("krishnasnegi007@gmail.com", "byfacebook");
            smtp.Credentials = Credentials;
            smtp.EnableSsl = true;
            smtp.Send(mail);
            lblmsg.Text = "Mail Sent";

        }
        catch (Exception)
        {

        }
    }
    protected void txtpaymaintenance_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (Convert.ToDecimal(txtpaymaintenance.Text) > Convert.ToDecimal(txtmaintenancecharge.Text))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Warning", "alert('Amount cannot be greater than Maintenance Charge !');", true);
            }
        }
        catch
        {
            throw;
        }
    }
    protected void txtrentpaid_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (Convert.ToDecimal(txtrentpaid.Text) > Convert.ToDecimal(txtafterdiscount.Text))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Warning", "alert('Amount cannot be greater than Total Rent !');", true);
            }
        }
        catch { }
    }

    protected void txtpaiddeposit_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (Convert.ToDecimal(txtpaiddeposit.Text) > Convert.ToDecimal(txttotaldeposit.Text))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Warning", "alert('Amount cannot be greater than Total Rent !');", true);
            }
        }
        catch { }
    }
}
