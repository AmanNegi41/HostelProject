using System;
using System.Data;


public partial class EnrollmentPrint : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        Binddata();

    }
    public void Binddata()
    {
        try
        {
            string File = "~/uploade/" + img1.ImageUrl;
            DataTable dt = new DataTable();
            dt = dl.GetAddmissionList(Request.QueryString["ID"]);
            if (dt.Rows.Count > 0)
            {
                lblname.Text = dt.Rows[0]["TenantName"].ToString();
                lbldob.Text = dt.Rows[0]["DOB1"].ToString();
                lblgender.Text = dt.Rows[0]["Gender"].ToString();
                lblwhere.Text = dt.Rows[0]["Location"].ToString();
                lblfathersname.Text = dt.Rows[0]["FathersName"].ToString();
                lblhno.Text = dt.Rows[0]["HNo"].ToString();
                lblvillage.Text = dt.Rows[0]["Village"].ToString();
                lbldist.Text = dt.Rows[0]["cityname"].ToString();
                lblstate.Text = dt.Rows[0]["Statename"].ToString();
                lblnationality.Text = dt.Rows[0]["name"].ToString();
                lblidproof.Text = dt.Rows[0]["IDproof"].ToString();
                lblcontact.Text = dt.Rows[0]["PhoneNo1"].ToString();
                lblfathersno.Text = dt.Rows[0]["ContactNo1"].ToString();
                //img1.ImageUrl =Server.MapPath(dt.Rows[0]["Photo"].ToString());
                img1.ImageUrl = dt.Rows[0]["Photo"].ToString();
                lblemail.Text = dt.Rows[0]["EmailID"].ToString();
                lbladdress.Text = dt.Rows[0]["Address"].ToString();
                lblhome.Text = dt.Rows[0]["Village"].ToString();
                lblreceiptno.Text = dt.Rows[0]["RentBillNumber"].ToString();
                lblroomno.Text = dt.Rows[0]["RoomNo"].ToString();
                lblrentstartdate.Text = dt.Rows[0]["Joindate"].ToString();
                lblrentamount.Text = dt.Rows[0]["Rent"].ToString();
                lblreceiptno.Text = dt.Rows[0]["RentBillNumber"].ToString();
                lblsecurityamount.Text = dt.Rows[0]["SecurityDeposit"].ToString();
                lbltotalamount.Text = dt.Rows[0]["TotalRent"].ToString();
                lblpaidamount.Text = dt.Rows[0]["RentPaid"].ToString();
                DateTime dtcurrent = dl.GetIndianDate();
                lbldate.Text = dtcurrent.ToString("dd/MM/yyyy");
                //        DateTime.Now.ToString("dd/MM/yyyy");
                lbldate1.Text = lbldate.Text;
                lblsno1.Text = dt.Rows[0]["RentBillNumber"].ToString();
                lblmediator.Text = dt.Rows[0]["MediatorName"].ToString();
                lblacreading.Text = dt.Rows[0]["ACReading"].ToString();
                lblbalanceamount.Text = dt.Rows[0]["BalanceAmt"].ToString();
                if (dt.Rows[0]["PurposeinDelhi"].ToString() == "Job")
                {
                    cbjob.Checked = Convert.ToBoolean(1);
                }
                else if (dt.Rows[0]["PurposeinDelhi"].ToString() == "Student")
                {
                    cbstudent.Checked = Convert.ToBoolean(1);
                }
                if (dt.Rows[0]["RoomType"].ToString() == "AC")
                {
                    cbacroom.Checked = Convert.ToBoolean(1);
                }
                else if (dt.Rows[0]["RoomType"].ToString() == "Non AC")
                {
                    cbnonac.Checked = Convert.ToBoolean(1);
                }
                if (dt.Rows[0]["LeaseType"].ToString() == "Monthly")
                {
                    cbmonth.Checked = Convert.ToBoolean(1);
                }
                else if (dt.Rows[0]["LeaseType"].ToString() == "Short Stay/Per Day")
                {
                    cbperday.Checked = Convert.ToBoolean(1);
                }
                if (dt.Rows[0]["BedName"].ToString() == "2")
                {
                    cb2.Checked = Convert.ToBoolean(1);
                }
                else if (dt.Rows[0]["BedName"].ToString() == "3")
                {
                    cb3.Checked = Convert.ToBoolean(1);
                }
                else if (dt.Rows[0]["BedName"].ToString() == "4")
                {
                    cb4.Checked = Convert.ToBoolean(1);
                }
            }

        }
        catch (Exception)
        {

            throw;
        }
    }
}