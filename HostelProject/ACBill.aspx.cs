using System;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HostelProject
{
    public partial class ACBill : System.Web.UI.Page
    {
        HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                bindHostel();
                //txtn.Text = string.Empty;                

                txtDateofleaving.Text = dl.GetIndianDate().ToString("dd/MM/yyyy");
            }
        }
        public void bindgrid()
        {
            DateTime dtentrydate = dl.GetIndianDate();
            try
            {
                dtentrydate = Convert.ToDateTime(DateTime.ParseExact(txtDateofleaving.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture));
            }
            catch { }
            int HostelID = Convert.ToInt32(ddlHostelID.SelectedValue);
            DataTable dt = new DataTable();
            dt = dl.GetReadingDetails(ddlroomNo.SelectedValue, HostelID, (dtentrydate.Month - 1), dtentrydate.Year);
            ViewState["DT"] = dt;
            gvdata.DataSource = dt;
            gvdata.DataBind();
        }
        public void bindHostel()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = dl.getHostelbindNewJoin();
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
            catch (Exception)
            {

                throw;
            }
        }
        public void BindroomByHostel()
        {
            try
            {

                DataTable dt = new DataTable();
                dt = dl.GetRoomNoByHostel(ddlHostelID.SelectedValue);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.NewRow();
                    dr[0] = "0";
                    dr[1] = "--Select Room--";
                    dt.Rows.InsertAt(dr, 0);
                    ddlroomNo.DataSource = dt;
                    ddlroomNo.DataValueField = "RoomID";
                    ddlroomNo.DataTextField = "RoomNo";
                    ddlroomNo.DataBind();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public void clear()
        {
            ddlHostelID.SelectedIndex = 0;
            ddlroomNo.SelectedIndex = 0;
            txtcurrentReading.Text = "";
        }
        protected void ddlHostelID_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindroomByHostel();
        }
        protected void ddlroomNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            bindgrid();
        }
        protected void txtcurrentReading_TextChanged(object sender, EventArgs e)
        {
            try
            {
                decimal temp1 = 0;

                DataTable dt = new DataTable();
                dt = (DataTable)ViewState["DT"];
                if (!dt.Columns.Contains("Amount"))
                {
                    dt.Columns.Add("Amount");
                }
                string minreading = "0";
                try
                {
                    //minreading = dt.AsEnumerable().Min(x => x.Field<decimal>("ACReading")).ToString();
                }
                catch { }
                if (dt.Rows[0]["TBL"].ToString() == "Previous")
                {
                    DataTable dtunit = new DataTable();
                    dtunit = dl.GetACUnitbyHostel(ddlHostelID.SelectedValue);
                    if (dtunit.Rows.Count > 0)
                    {
                        temp1 = Convert.ToDecimal(dtunit.Rows[0]["AcAmount"].ToString());
                    }
                    if (!string.IsNullOrEmpty(txtcurrentReading.Text))
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            if (i == 0)
                            {
                                if (dt.Rows.Count == 1)
                                {
                                    dt.Rows[i]["Amount"] = (Convert.ToDecimal(txtcurrentReading.Text) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1;
                                }
                                else dt.Rows[i]["Amount"] = decimal.Round((Convert.ToDecimal(dt.Rows[i + 1]["ACReading"]) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1, 0, MidpointRounding.AwayFromZero);
                            }
                            else if (i == 1)
                            {
                                if (dt.Rows.Count == 3)
                                {
                                    dt.Rows[i]["Amount"] = ((Convert.ToDecimal(dt.Rows[i + 1]["ACReading"]) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1) / 2;
                                    dt.Rows[i - 1]["Amount"] = Convert.ToDecimal(dt.Rows[i - 1]["Amount"].ToString()) + ((Convert.ToDecimal(dt.Rows[i + 1]["ACReading"]) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1) / 2;
                                }
                                else if (dt.Rows.Count == 2)
                                {
                                    dt.Rows[i]["Amount"] = decimal.Round(((Convert.ToDecimal(txtcurrentReading.Text) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1) / 2, 0, MidpointRounding.AwayFromZero);
                                    dt.Rows[i - 1]["Amount"] = decimal.Round(Convert.ToDecimal(dt.Rows[i - 1]["Amount"].ToString()) + ((Convert.ToDecimal(txtcurrentReading.Text) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1) / 2, 0, MidpointRounding.AwayFromZero);
                                }
                            }
                            else if (i == 2)
                            {
                                if (dt.Rows.Count == 4)
                                {
                                    dt.Rows[i]["Amount"] = ((Convert.ToDecimal(dt.Rows[i + 1]["ACReading"].ToString()) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1) / 3;
                                    dt.Rows[i - 1]["Amount"] = Convert.ToDecimal(dt.Rows[i - 1]["Amount"].ToString()) + ((Convert.ToDecimal(dt.Rows[i + 1]["ACReading"]) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1) / 3;
                                    dt.Rows[i - 2]["Amount"] = Convert.ToDecimal(dt.Rows[i - 2]["Amount"].ToString()) + ((Convert.ToDecimal(dt.Rows[i + 1]["ACReading"]) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1) / 3;
                                }
                                else if (dt.Rows.Count == 3)
                                {
                                    dt.Rows[i]["Amount"] = decimal.Round(((Convert.ToDecimal(txtcurrentReading.Text) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1) / 3, 0, MidpointRounding.AwayFromZero);
                                    dt.Rows[i - 1]["Amount"] = decimal.Round(Convert.ToDecimal(dt.Rows[i - 1]["Amount"].ToString()) + ((Convert.ToDecimal(txtcurrentReading.Text) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1) / 3, 0, MidpointRounding.AwayFromZero);
                                    dt.Rows[i - 2]["Amount"] = decimal.Round(Convert.ToDecimal(dt.Rows[i - 2]["Amount"].ToString()) + ((Convert.ToDecimal(txtcurrentReading.Text) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1) / 3, 0, MidpointRounding.AwayFromZero);
                                }
                            }
                            else if (i == 3)
                            {
                                dt.Rows[i]["Amount"] = decimal.Round(((Convert.ToDecimal(txtcurrentReading.Text) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1) / 4, 0, MidpointRounding.AwayFromZero);
                                dt.Rows[i - 1]["Amount"] = decimal.Round(Convert.ToDecimal(dt.Rows[i - 1]["Amount"].ToString()) + ((Convert.ToDecimal(txtcurrentReading.Text) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1) / 4, 0, MidpointRounding.AwayFromZero);
                                dt.Rows[i - 2]["Amount"] = decimal.Round(Convert.ToDecimal(dt.Rows[i - 2]["Amount"].ToString()) + ((Convert.ToDecimal(txtcurrentReading.Text) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1) / 4, 0, MidpointRounding.AwayFromZero);
                                dt.Rows[i - 3]["Amount"] = decimal.Round(Convert.ToDecimal(dt.Rows[i - 3]["Amount"].ToString()) + ((Convert.ToDecimal(txtcurrentReading.Text) - Convert.ToDecimal(dt.Rows[i]["ACReading"])) * temp1) / 4, 0, MidpointRounding.AwayFromZero);
                            }
                        }
                        foreach (GridViewRow dr in gvdata.Rows)
                        {
                            Label lblReading = (Label)dr.FindControl("lblACInitialReading");
                            Label lblNewReading = (Label)dr.FindControl("lblACReading");
                            try
                            {
                                lblNewReading.Text = dt.Rows[dr.RowIndex]["Amount"].ToString();
                            }
                            catch { }
                        }
                    }
                }
                else if (dt.Rows[0]["TBL"].ToString() == "New")
                {
                    decimal amtt = 0;
                    amtt = decimal.Round((Convert.ToDecimal(txtcurrentReading.Text) - Convert.ToDecimal(minreading)) * temp1, 0, MidpointRounding.AwayFromZero);
                    foreach (GridViewRow dr in gvdata.Rows)
                    {
                        Label lblReading = (Label)dr.FindControl("lblACInitialReading");
                        Label lblNewReading = (Label)dr.FindControl("lblACReading");
                        try
                        {
                            lblNewReading.Text = amtt.ToString();
                        }
                        catch { }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        protected void btnsave_Click(object sender, EventArgs e)
        {
            decimal Reading = 0;
            if (!string.IsNullOrEmpty(txtcurrentReading.Text))
            {
                Reading = Convert.ToDecimal(txtcurrentReading.Text);
                int JoiningID = 0;
                DateTime dtentrydate = new DateTime();
                Decimal Amount = 0, Initialreading = 0, Newreading = 0, CurrentReading = 0; int inserted = 0, RoomNo = 0, HostelID = 0;
                RoomNo = Convert.ToInt32(ddlroomNo.SelectedValue);
                HostelID = Convert.ToInt32(ddlHostelID.SelectedValue);
                CurrentReading = Convert.ToDecimal(txtcurrentReading.Text);
                try
                {
                    dtentrydate = Convert.ToDateTime(DateTime.ParseExact(txtDateofleaving.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                }
                catch { }
                foreach (GridViewRow dr in gvdata.Rows)
                {
                    HiddenField hdf = (HiddenField)dr.FindControl("hvbillNumber");
                    Label lblInitReading = (Label)dr.FindControl("lblACInitialReading");
                    Label lblNewReading = (Label)dr.FindControl("lblACReading");
                    try
                    {
                        JoiningID = Convert.ToInt32(hdf.Value);
                        Initialreading = Convert.ToDecimal(lblInitReading.Text);
                        Newreading = Convert.ToDecimal(lblNewReading.Text);
                        lblNewReading.Text = Newreading.ToString();
                        Amount = Convert.ToDecimal(lblNewReading.Text) * 10;
                    }
                    catch { }
                    {
                    }
                    inserted += dl.insertmonthlyamount1(JoiningID, Amount, dtentrydate, dtentrydate.Month, dtentrydate.Year, "Debit", "To AC Bill" + " (" + lblInitReading.Text + " - " + lblNewReading.Text + ")");
                }
                int SAved = dl.AddACReading(dtentrydate, dtentrydate.Month, dtentrydate.Year, HostelID, RoomNo, CurrentReading);
                if (inserted > 0)
                {
                    clear();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "AC Bill", "alert('Record Save!');", true);
                }
                else
                {
                    clear();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "AC Bill", "alert('Record Not Saved!');", true);
                }
            }
        }

    }
}