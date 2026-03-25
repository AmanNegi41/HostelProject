<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Edit_TenantList.aspx.cs" Inherits="Edit_TenantList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container">

                <h2 class="section_header">Personal Detail</h2>
              
                    <div class="row">
                        <div class="col-md-1">
                            Tenant Name
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtTenantName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-1">
                         DOB
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtDOB" runat="server" CssClass="form-control" onmouseover="getdate();"></asp:TextBox>
                        </div>
                        <div class="col-md-1">                         
                          Age
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtAge" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        </div>
        <br />
                        <div class="row">
                        <div class="col-md-1">
                         Gender
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtGender" runat="server" CssClass="form-control"></asp:TextBox>

                        </div>
                             <div class="col-md-1">
                        Mobile Number
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtMobileNumber" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                             <div class="col-md-1">
                       Phone Number
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                   </div>        
                    <br />
                    <div class="row">
                        <div class="col-md-1">
                         Email ID
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtEmailID" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                       <%-- <div class="col-md-1">
                           Image
                        </div>
                        <div class="col-md-3">
                          <asp:Image ID="Image1" runat="server" Height="110px" Width="125px" />
                        </div>--%>
                        <div class="col-md-1">
                         Fathers Name
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtFathersName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                         <div class="col-md-1">
                           Occupation
                        </div>
                        <div class="col-md-3">
                           <asp:DropDownList ID="ddloccupation" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">Self-Employee/Business</asp:ListItem>
                                            <asp:ListItem Value="1">Salaries</asp:ListItem>
                                        </asp:DropDownList>
                        </div>
                    </div>
                    <br />
                    <div class="row">                       
                        <div class="col-md-1">
                          Mobile Number
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtMobileNumber1" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-1">
                         Phone Number
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtPhoneNumber1" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-1">
                          Purpose In Delhi:
                        </div>
                        <div class="col-md-3">
                            <asp:DropDownList ID="ddlpurpose" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">Job</asp:ListItem>
                                            <asp:ListItem Value="1">Student</asp:ListItem>
                                            <asp:ListItem Value="2">Internship</asp:ListItem>
                                            <asp:ListItem Value="1">Vacation</asp:ListItem>
                                            <asp:ListItem Value="1">Others</asp:ListItem>
                                        </asp:DropDownList>
                        </div>
                    </div>
        <br />
         <div class="row">                                            
                        <div class="col-md-2">
                        Name of College/Company
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtNameofCollege" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
        <br />
       <h2>Permanant Address</h2> 
          <div class="row">
                        <div class="col-md-1">
                          Nationality
                        </div>
                        <div class="col-md-3">
                          <asp:DropDownList ID="ddlCountry" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="101">India</asp:ListItem>
                                        </asp:DropDownList>
                        </div>
                        <div class="col-md-1">
                        State:
                        </div>
                        <div class="col-md-3">
                             <asp:DropDownList ID="ddlstate" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlstate_SelectedIndexChanged">
                                        </asp:DropDownList>
                        </div>
                        <div class="col-md-1">
                        Distt
                        </div>
                        <div class="col-md-3">
                           <asp:DropDownList ID="ddldistt" runat="server" CssClass="form-control">
                                        </asp:DropDownList>
                        </div>
                    </div>
        <br />
        <div class="row">
                        <div class="col-md-1">
                          Tehsil
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtTehsil"  runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-1">
                       P.S:
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtPS"  runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-1">
                       Village
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtVillage" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
        <br />
         <div class="row">
               <div class="col-md-1">
                         H No
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtHNo"  runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-1">
                          Address ID Proof
                        </div>
                        <div class="col-md-3">
                            <asp:DropDownList ID="ddladdressidproof" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">Voter Card</asp:ListItem>
                                            <asp:ListItem Value="2">Adhar Card</asp:ListItem>
                                            <asp:ListItem Value="3">Driving License</asp:ListItem>
                                            <asp:ListItem Value="4">Passport</asp:ListItem>
                                            <asp:ListItem Value="5">Others</asp:ListItem>
                                        </asp:DropDownList>
                        </div>
                        <div class="col-md-1">
                      Description
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtDescription"  runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
             </div>
        <br />
             
        <h2>Tenant Bank Details:</h2>
         <div class="row">
                        <div class="col-md-1">
                    Account Name
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtAccountName"  runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-1">
                     Bank Name
                        </div>
                        <div class="col-md-3">
                         <asp:TextBox ID="txtBankName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                       <div class="col-md-1">
                      Branch Name
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtBranchName"  runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
             </div>
        <br />
         <div class="row">
                       <div class="col-md-1">
                     Account No.
                        </div>
                        <div class="col-md-3">
                             <asp:TextBox ID="txtAccountNo"  runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
    
                        <div class="col-md-1">
                    IFSC Code
                        </div>
                        <div class="col-md-3">
                         <asp:TextBox ID="txtIFSCCode" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                       <div class="col-md-1">
                     Remark
                        </div>
                        <div class="col-md-3">
                            <asp:TextBox ID="txtRemark"  runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
               </div>
        <br />
              <div class="row">
                       <div class="col-md-1">
                    Invoice Number
                        </div>
                        <div class="col-md-3">
                             <asp:TextBox ID="txtInvoiceNumber"  runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
            </div>
    <br />
            <div class="col-sm-12 text-center">
                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary" OnClick="btnUpdate_Click" />
            </div>
        <script type="text/javascript">

            function showAnnexurePomodal() {
                $('#AnnexurePomodal').modal('show');
            }

            function hideAnnexurePomodal() {
                $('#AnnexurePomodal').modal('hide');
            }

            function getdate() {

                $("#<%=txtDOB.ClientID%>").datepicker({
                //startDate: '-0d',
                todayHighlight: true,
                format: "dd/mm/yyyy"
                });
        }
    </script>
  
</asp:Content>

