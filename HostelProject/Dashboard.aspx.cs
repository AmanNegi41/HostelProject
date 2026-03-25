using System;
using System.Data;
using System.Web.Services;

public partial class _Dashboard : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        bindlabel();
        bindlabel1();
        bindlabel2();
        bindlabel3();
        bindlabel4();
        bindlabel5();
        bindlabel6();
        bindlabel7();
    }
    private void bindlabel()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = dl.getOccpancyCount();
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                {
                    lblTotalBed.Text = ds.Tables[0].Rows[0][0].ToString();
                }
                else lblTotalBed.Text = "0";
            }

            if (ds.Tables[1].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[1].Rows[0][0].ToString()))
                {
                    lblBedsOccupied.Text = ds.Tables[1].Rows[0][0].ToString();
                }
                else lblBedsOccupied.Text = "0";
            }

            if (ds.Tables[2].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[2].Rows[0][0].ToString()))
                {
                    lblEmptyBeds.Text = ds.Tables[2].Rows[0][0].ToString();
                }
                else lblEmptyBeds.Text = "0";
            }

            if ((ds.Tables[0].Rows.Count > 0) && (ds.Tables[1].Rows.Count > 0))
            {
                if ((!String.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString())) && (!String.IsNullOrEmpty(ds.Tables[1].Rows[0][0].ToString())))
                {
                    lblOccupancyRate.Text = (decimal.Round((Convert.ToDecimal(ds.Tables[1].Rows[0][0].ToString()) * 100) / Convert.ToDecimal(ds.Tables[0].Rows[0][0].ToString()), 2, MidpointRounding.AwayFromZero)).ToString() + " %";
                }

                else lblOccupancyRate.Text = "0";
            }
        }
        catch { }
    }
    private void bindlabel1()
    {
        try
        {
            DateTime dtindia = dl.GetIndianDate();
            DataSet ds = new DataSet();
            ds = dl.getCollectionDetails(dtindia);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                {
                    lblTotalRent.Text = ds.Tables[0].Rows[0][0].ToString();
                }
                else lblTotalRent.Text = "0";
            }

            if (ds.Tables[1].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[1].Rows[0][0].ToString()))
                {
                    lblRentCollected.Text = ds.Tables[1].Rows[0][0].ToString();
                }
                else lblRentCollected.Text = "0";
            }

            if ((ds.Tables[0].Rows.Count > 0) && (ds.Tables[1].Rows.Count > 0))
            {

                if ((!String.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString())) && (!String.IsNullOrEmpty(ds.Tables[1].Rows[0][0].ToString())))
                {
                    lblBalanceStillCollected.Text = (decimal.Round((Convert.ToDecimal(ds.Tables[0].Rows[0][0].ToString())) - Convert.ToDecimal(ds.Tables[1].Rows[0][0].ToString()), 2, MidpointRounding.AwayFromZero)).ToString();
                }

                else lblBalanceStillCollected.Text = "0";

            }

            if ((ds.Tables[0].Rows.Count > 0) && (ds.Tables[1].Rows.Count > 0))
            {
                try
                {
                    if ((!String.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString())) && (!String.IsNullOrEmpty(ds.Tables[1].Rows[0][0].ToString())))
                    {
                        lblCollectionRate.Text = (decimal.Round((Convert.ToDecimal(ds.Tables[1].Rows[0][0].ToString()) * 100) / Convert.ToDecimal(ds.Tables[0].Rows[0][0].ToString()), 2, MidpointRounding.AwayFromZero)).ToString() + " %";
                    }
                    else lblCollectionRate.Text = "0";
                }
                catch
                {
                }
            }
        }
        catch { }
    }
    private void bindlabel2()
    {
        try
        {
            DateTime dtcurrent = dl.GetIndianDate();
            DataSet ds = new DataSet();
            ds = dl.securityDepDetails(dtcurrent);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                {
                    lblTotalSecurityDeposties.Text = ds.Tables[0].Rows[0][0].ToString();
                }
                else lblTotalSecurityDeposties.Text = "0";
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[1].Rows[0][0].ToString()))
                {
                    lblNewSecurityDeposites.Text = ds.Tables[1].Rows[0][0].ToString();
                }
                else lblNewSecurityDeposites.Text = "0";
            }
            if (ds.Tables[2].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[2].Rows[0][0].ToString()))
                {
                    lbltotalDepositeReceived.Text = ds.Tables[2].Rows[0][0].ToString();
                }
                else lbltotalDepositeReceived.Text = "0";
            }
            try
            {
                if (!String.IsNullOrEmpty(ds.Tables[3].Rows[0][0].ToString()))
                {
                    lblBalanceLeftCollect.Text = ds.Tables[3].Rows[0][0].ToString();
                }
                else lblBalanceLeftCollect.Text = "0";
            }
            catch { }
        }
        catch { }
    }
    private void bindlabel3()
    {
        try
        {
            DateTime entrydate = dl.GetIndianDate();
            DataSet ds = new DataSet();
            ds = dl.getDaybook(entrydate);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                {
                    lblTodaysCollection.Text = ds.Tables[0].Rows[0][0].ToString();
                }
                else lblTodaysCollection.Text = "0";
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[1].Rows[0][0].ToString()))
                {
                    lbltodaycollectioncash.Text = ds.Tables[1].Rows[0][0].ToString();
                }
                else lbltodaycollectioncash.Text = "0";
            }
            if (ds.Tables[2].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[2].Rows[0][0].ToString()))
                {
                    lbltodaycollectionaccount.Text = ds.Tables[2].Rows[0][0].ToString();
                }
                else lbltodaycollectionaccount.Text = "0";
            }
            if (ds.Tables[3].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[3].Rows[0][0].ToString()))
                {
                    lblTodaysExpences.Text = ds.Tables[3].Rows[0][0].ToString();
                }
                else lblTodaysExpences.Text = "0";
            }
            if (ds.Tables[4].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[4].Rows[0][0].ToString()))
                {
                    lblBalance.Text = ds.Tables[4].Rows[0][0].ToString();
                }
                else lblBalance.Text = "0";
            }
        }
        catch { }
    }
    private void bindlabel4()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = dl.getTotalTenants();
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                {
                    lbltotalTenantBsedMonth.Text = ds.Tables[0].Rows[0][0].ToString();
                }
                else lbltotalTenantBsedMonth.Text = "0";
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[1].Rows[0][0].ToString()))
                {
                    lblShortstay.Text = ds.Tables[1].Rows[0][0].ToString();
                }
                else lblShortstay.Text = "0";
            }
        }
        catch { }
    }
    private void bindlabel5()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = dl.getDashbordComplaints();
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                {
                    lblTotalComplaints.Text = ds.Tables[0].Rows[0][0].ToString();
                }
                else lblTotalComplaints.Text = "0";
            }

            if (ds.Tables[1].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[1].Rows[0][0].ToString()))
                {
                    lblSolved.Text = ds.Tables[1].Rows[0][0].ToString();
                }
                else lblSolved.Text = "0";
            }

            if (ds.Tables[2].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[2].Rows[0][0].ToString()))
                {
                    lblPending.Text = ds.Tables[2].Rows[0][0].ToString();
                }
                else lblPending.Text = "0";
            }
        }
        catch { }
    }
    private void bindlabel6()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = dl.getInAndOut();
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                {
                    lblNewJoining.Text = ds.Tables[0].Rows[0][0].ToString();
                }
                else lblNewJoining.Text = "0";
            }

            if (ds.Tables[1].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[1].Rows[0][0].ToString()))
                {
                    lblBooking.Text = ds.Tables[1].Rows[0][0].ToString();
                }
                else lblBooking.Text = "0";
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[1].Rows[0][0].ToString()))
                {
                    lblMovedOut.Text = ds.Tables[1].Rows[0][0].ToString();
                }
                else lblMovedOut.Text = "0";
            }
        }
        catch { }
    }
    private void bindlabel7()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = dl.getDocumentation();
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0][0].ToString()))
                {
                    lblTotalKYC.Text = ds.Tables[0].Rows[0][0].ToString();
                }
                else lblTotalKYC.Text = "0";
            }

            if (ds.Tables[1].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[1].Rows[0][0].ToString()))
                {
                    lblSubmitKYC.Text = ds.Tables[1].Rows[0][0].ToString();
                }
                else lblSubmitKYC.Text = "0";
            }
            if (ds.Tables[2].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[2].Rows[0][0].ToString()))
                {
                    lblPendingKYC.Text = ds.Tables[2].Rows[0][0].ToString();
                }
                else lblPendingKYC.Text = "0";
            }
            if (ds.Tables[3].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[3].Rows[0][0].ToString()))
                {
                    lblTotalPoliceVerification.Text = ds.Tables[3].Rows[0][0].ToString();
                }
                else lblTotalPoliceVerification.Text = "0";
            }
            if (ds.Tables[4].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[4].Rows[0][0].ToString()))
                {
                    lblSubmitPoliceVerification.Text = ds.Tables[4].Rows[0][0].ToString();
                }
                else lblSubmitPoliceVerification.Text = "0";
            }

            if (ds.Tables[5].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[5].Rows[0][0].ToString()))
                {
                    lblPendingPoliceVerification.Text = ds.Tables[5].Rows[0][0].ToString();
                }
                else lblPendingPoliceVerification.Text = "0";
            }

            if (ds.Tables[6].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[6].Rows[0][0].ToString()))
                {
                    lblTotalServantVerfication.Text = ds.Tables[6].Rows[0][0].ToString();
                }
                else lblTotalServantVerfication.Text = "0";
            }
            if (ds.Tables[7].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[7].Rows[0][0].ToString()))
                {
                    lblSubmitServantVerfication.Text = ds.Tables[7].Rows[0][0].ToString();
                }
                else lblSubmitServantVerfication.Text = "0";
            }
            if (ds.Tables[8].Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[8].Rows[0][0].ToString()))
                {
                    lblPendingServantVerfication.Text = ds.Tables[8].Rows[0][0].ToString();
                }
                else lblPendingServantVerfication.Text = "0";
            }
        }
        catch { }
    }

    [WebMethod]
    public static void RemoveSession()
    {
        //if (HttpContext.Current.Request.Cookies["WareHouseID"] != null)
        //{
        //    HttpContext.Current.Request.Cookies["WareHouseID"].Value ="";
        //}
    }
}