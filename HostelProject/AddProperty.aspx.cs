using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AddProperty : System.Web.UI.Page
{
    HostelProject.Demo.DAL dl = new HostelProject.Demo.DAL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            bindgrid();
            bindstate();
            bindHostel();
            ddlRoomType.SelectedItem.Text = "AC";
        }
    }
    private void bindstate()
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dl.getstatebycontryid();
            if (dt.Rows.Count > 0)
            {
                ddlState.DataSource = dt;
                ddlState.DataTextField = "name";
                ddlState.DataValueField = "id";
                ddlState.DataBind();
            }
        }
        catch { }
    }
    public void bindgrid()
    {
        DataTable dt = new DataTable();
        dt = dl.getPropertyGrid();
        gvdata.DataSource = dt;
        gvdata.DataBind();
        UpdatePanel1.Update();
    }
    public void bindHostel()
    {
        DataTable dt = new DataTable();
        dt = dl.getpropertylist();
        if (dt.Rows.Count > 0)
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
        UpdatePanel2.Update();
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        decimal pricewithfood = 0, pricewithoutfood = 0;
        try
        {

            if (!string.IsNullOrEmpty(txtpricewithfood.Text))
            {
                pricewithfood = Convert.ToDecimal(txtpricewithfood.Text);
            }
            if (!string.IsNullOrEmpty(txtpricewithoutfood.Text))
            {
                pricewithoutfood = Convert.ToDecimal(txtpricewithoutfood.Text);
            }
            string FN = "", filepath = "", filepath1 = "", filepath2 = "";
            Guid guid = Guid.NewGuid();
            if (fuupload1.HasFile == true)
            {
                FN = guid.ToString().Replace("-", "") + Path.GetExtension(fuupload1.PostedFile.FileName);
                fuupload1.SaveAs(Server.MapPath("uploade/" + FN));
                filepath = "uploade/" + FN;
            }
            Guid guid1 = Guid.NewGuid();
            if (fuupload2.HasFile == true)
            {
                FN = guid.ToString().Replace("-", "") + Path.GetExtension(fuupload2.PostedFile.FileName);
                fuupload2.SaveAs(Server.MapPath("uploade/" + FN));
                filepath1 = "uploade/" + FN;
            }
            if (!String.IsNullOrEmpty(txtHostelName.Text))
            {
                string fileval = "", fileval1 = "", fileval2 = "";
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
                    fileval1 = HiddenField2.Value;
                }
                if (btnSubmit.Text == "Update")
                {
                    int inserted = dl.UpdateProperty(txtHostelName.Text, ddlproperty.SelectedItem.Text, txtAddress.Text, ddlCity.SelectedValue, ddlState.SelectedValue, ddlCountry.SelectedValue, txtContactNumber.Text, fileval, fileval1, ViewState["PropertyID"].ToString());
                    if (inserted > 0)
                    {
                        bindgrid();
                        ViewState["PropertyID"] = null;
                        btnSubmit.Text = "Save";
                        clear();
                        bindHostel();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Update", "alert('Record Not Updated !');", true);
                    }
                }
                else
                {
                    int inserted = dl.insertProperty(txtHostelName.Text, ddlproperty.SelectedItem.Text, txtAddress.Text, ddlCity.SelectedValue, ddlState.SelectedValue, ddlCountry.SelectedValue, txtContactNumber.Text, fileval, fileval1);
                    if (inserted > 0)
                    {

                        bindgrid();
                        clear();
                        bindHostel();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
                    }
                }
            }
        }
        catch (Exception)
        {

            throw;
        }
    }
    public void clear()
    {
        txtHostelName.Text = "";
        ddlState.SelectedIndex = -1;
        ddlCountry.SelectedIndex = -1;
        txtContactNumber.Text = "";
        txtAddress.Text = "";
        ddlCity.SelectedIndex = -1;
        txtdescription.Text = "";

    }
    protected void btnCAncel_Click(object sender, EventArgs e)
    {
        clear();
    }
    protected void btnDel_Click(object sender, EventArgs e)
    {
        try
        {
            Button lnkbtn = sender as Button;
            if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
            {
                int id = Convert.ToInt32(lnkbtn.CommandArgument);
                int inserted = dl.deleteAddproperty(id);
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
    protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = new DataTable();
            dt = dl.bindcity(ddlState.SelectedValue);
            if (dt.Rows.Count > 0)
            {
                ddlCity.DataSource = dt;
                ddlCity.DataTextField = "name";
                ddlCity.DataValueField = "id";
                ddlCity.DataBind();
            }
        }
        catch { }
    }
    protected void btnsave1_Click(object sender, EventArgs e)
    {
        try
        {
            decimal pricewithfood = 0, pricewithoutfood = 0;
            if (!string.IsNullOrEmpty(txtpricewithfood.Text))
            {
                pricewithfood = Convert.ToDecimal(txtpricewithfood.Text);
            }
            if (!string.IsNullOrEmpty(txtpricewithoutfood.Text))
            {
                pricewithoutfood = Convert.ToDecimal(txtpricewithoutfood.Text);
            }
            int HostelID = 0;
            HostelID = Convert.ToInt32(ddlHostelID.SelectedValue);
            string inserted1 = dl.InsertRoom1(HostelID, ddlRoomType.SelectedItem.Text, ddlroomno.SelectedItem.Text, txtbedcount.Text, txtpricewithfood.Text, txtpricewithoutfood.Text, txtdescription.Text);
            if (Convert.ToInt32(inserted1) > 0)
            {
                for (int i = 0; i < Convert.ToInt32(txtbedcount.Text); i++)
                {
                    int updated = dl.insertbed((i + 1).ToString(), inserted1, ddlHostelID.SelectedValue);
                }
                // clear();
                //bindgrid();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Added !');", true);
            }
        }
        catch (Exception)
        {

        }
    }
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        string FN = "", filepath = "", filepath1 = "", filepath2 = "";
        Guid guid = Guid.NewGuid();
        if (fuupload1.HasFile == true)
        {
            FN = guid.ToString().Replace("-", "") + Path.GetExtension(fuupload1.PostedFile.FileName);
            fuupload1.SaveAs(Server.MapPath("uploade/" + FN));
            filepath = "uploade/" + FN;
        }
        Guid guid1 = Guid.NewGuid();
        if (fuupload2.HasFile == true)
        {
            FN = guid.ToString().Replace("-", "") + Path.GetExtension(fuupload2.PostedFile.FileName);
            fuupload2.SaveAs(Server.MapPath("uploade/" + FN));
            filepath1 = "uploade/" + FN;
        }
        if (!String.IsNullOrEmpty(txtHostelName.Text))
        {
            string fileval = "", fileval1 = "", fileval2 = "";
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
                fileval1 = HiddenField2.Value;
            }
        }
        Button lnkbtn = sender as Button;
        try
        {
            if (!String.IsNullOrEmpty(lnkbtn.CommandArgument))
            {
                int id = Convert.ToInt32(lnkbtn.CommandArgument);
                DataTable dt = new DataTable();
                dt = dl.EditAddproprty(id);
                if (dt.Rows.Count > 0)
                {
                    txtHostelName.Text = dt.Rows[0]["PropertyName"].ToString();
                    ddlproperty.SelectedValue = dt.Rows[0]["PropertyType"].ToString();
                    txtAddress.Text = dt.Rows[0]["Address"].ToString();
                    ddlCountry.SelectedValue = dt.Rows[0]["CountryID"].ToString();
                    ddlState.SelectedValue = dt.Rows[0]["StateID"].ToString();
                    ddlCity.SelectedValue = dt.Rows[0]["CityID"].ToString();
                    txtContactNumber.Text = dt.Rows[0]["ContactNumber"].ToString();
                    filepath = dt.Rows[0]["Upload1"].ToString();
                    filepath1 = dt.Rows[0]["Upload2"].ToString();
                    //txtownername.Text = dt.Rows[0]["OwnerName"].ToString();
                    //txtcontact.Text = dt.Rows[0]["ContactNo1"].ToString();
                    //txtpanNo.Text = dt.Rows[0]["PanNO1"].ToString();
                    //txtadharno.Text = dt.Rows[0]["AdharNo1"].ToString();
                    //txtagreedrent.Text = dt.Rows[0]["AgreedRent"].ToString();
                    //txtpaidondate.Text = dt.Rows[0]["PaidOnDate"].ToString();
                    //txtdepositpaid.Text = dt.Rows[0]["DepositPaid"].ToString();
                    btnSubmit.Text = "Update";
                    ViewState["PropertyID"] = dt.Rows[0]["PropertyID"].ToString();
                    ClientScript.RegisterStartupScript(GetType(), "", "showmodal();", true);
                    bindHostel();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "", "alert('Record Not Edited !');", true);
                }
            }
        }
        catch (Exception)
        {

            throw;
        }
    }

    protected void txtNumberOfRoom_TextChanged(object sender, EventArgs e)
    {

        DataTable dt = new DataTable();
        dt.Columns.Add("NumberOfRoom");


        if (!String.IsNullOrEmpty(ddlHostelID.SelectedValue))
        {
            int inserted = dl.insertNumberofRoom(ddlHostelID.SelectedValue, txtNumberOfRoom.Text);
            if (inserted > 0)
            {
                if (!String.IsNullOrEmpty(txtNumberOfRoom.Text))
                {
                    for (int i = 0; i < Convert.ToInt32(txtNumberOfRoom.Text); i++)
                    {
                        dt.Rows.Add();
                        dt.Rows[dt.Rows.Count - 1]["NumberOfRoom"] = (i + 1).ToString();

                    }
                    if (dt.Rows.Count > 0)
                    {
                        ddlroomno.DataSource = dt;
                        ddlroomno.DataTextField = "NumberOfRoom";
                        ddlroomno.DataValueField = "NumberOfRoom";
                        ddlroomno.DataBind();
                    }
                }
            }

            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Save", "alert('Record Not Added !');", true);
            }
        }
    }
}