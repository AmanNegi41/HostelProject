using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AttendanceAndSalary : System.Web.UI.Page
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
        dt = dl.getAttendance();
        gvdata.DataSource = dt;
        gvdata.DataBind();
    }
    protected void btnsubmit_Click(object sender, EventArgs e)
    {
        string FN = "";
        FN = DateTime.Now.Ticks.ToString() + Path.GetFileName(fuKYC.PostedFile.FileName);
        fuKYC.SaveAs(Server.MapPath("~/uploade/" + FN));
        string FilePath = "~/uploade/" + FN;

        if (!String.IsNullOrEmpty(txtName.Text))
        {
            decimal SalaryAmount = 0;
            DataTable dtuser = new DataTable();
            //     string warehouseid = Request.Cookies["WareHouseID"].Value;

            try
            {
                if (!string.IsNullOrEmpty(txtSalaryAmount.Text))
                {
                    SalaryAmount = Convert.ToDecimal(txtSalaryAmount.Text);
                }
            }
            catch
            { }
            if (btnsubmit.Text == "Update")
            {
                string fileval = "";
                if (!string.IsNullOrEmpty(FilePath))
                {
                    fileval = FilePath;
                }
                else
                {
                    fileval = hiddenforimg.Value;
                }
                int inserted = dl.updateAttendance(txtName.Text, txtPhoneNo.Text, txtPG.Text, txtPoliceVerificationStatue.Text, fileval, txtDateofJoining.Text, txtSalaryAmount.Text, ViewState["AttendanceID"].ToString());

                if (inserted > 0)
                {
                    btnsubmit.Text = "Save";
                    clear();
                    bindgrid();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
                }
            }
            else
            {
                int inserted = dl.insertAttendance(txtName.Text, txtPhoneNo.Text, txtPG.Text, txtPoliceVerificationStatue.Text, FilePath, txtDateofJoining.Text, txtSalaryAmount.Text);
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
    }
    public void clear()
    {
        btnsubmit.Visible = true;
        btnUpdate.Visible = false;
        txtName.Text = "";
        txtPhoneNo.Text = "";
        txtPG.Text = "";
        txtPoliceVerificationStatue.Text = "";
        txtDateofJoining.Text = "";
        txtSalaryAmount.Text = "";
    }
    protected void btnDel_Click1(object sender, EventArgs e)
    {

        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            int inserted = dl.deleteAttendance(id);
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
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        //DateTime dtpaidon = DateTime.Now,
        //dtBillReDate = DateTime.Now;
        //try
        //{
        //    dtpaidon = DateTime.ParseExact(txtpaidon.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        //    dtBillReDate = DateTime.ParseExact(txtBillReDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        //}
        //catch
        //{

        //}
        int inserted = dl.updateAttendance(txtName.Text, txtPhoneNo.Text, txtPG.Text, txtPoliceVerificationStatue.Text, hiddenforimg.Value, txtDateofJoining.Text, txtSalaryAmount.Text, ViewState["AttendanceID"].ToString());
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
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            DataTable dt = new DataTable();
            dt = dl.EditAttendance(id);
            if (dt.Rows.Count > 0)
            {
                txtName.Text = dt.Rows[0]["Name"].ToString();
                txtPhoneNo.Text = dt.Rows[0]["PhoneNo"].ToString();
                txtPG.Text = dt.Rows[0]["PG"].ToString();
                txtPoliceVerificationStatue.Text = dt.Rows[0]["PoliceVerificationStatue"].ToString();
                hiddenforimg.Value = dt.Rows[0]["KYC"].ToString();
                txtDateofJoining.Text = dt.Rows[0]["DateOfJoining"].ToString();
                txtSalaryAmount.Text = dt.Rows[0]["SalaryAmount"].ToString();
                btnsubmit.Visible = false;
                btnUpdate.Visible = true;
                ViewState["AttendanceID"] = dt.Rows[0]["AttendanceID"].ToString();
                ClientScript.RegisterStartupScript(GetType(), "", "showmodal();", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Edited !');", true);
            }
        }

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            int insert = dl.MakeAttandanceByID(id);
            if (insert > 0)
            {
                bindgrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('User Not Booked !');", true);
            }
        }
    }
    protected void btnedit_Click(object sender, EventArgs e)
    {

    }
    protected void btnpolice_Click(object sender, EventArgs e)
    {
        Button lnkbtn = sender as Button;
        if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
        {
            int id = Convert.ToInt32(lnkbtn.CommandArgument);
            int insert = dl.MakeAttandanceByPoliceID(id);
            if (insert > 0)
            {
                bindgrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('User Not Booked !');", true);
            }
        }
    }
}