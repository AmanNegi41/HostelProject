<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="AdmissionForm.aspx.cs" Inherits="AdmissionForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <style>
            .occupiedStyle {
                color: red;
            }

            .unoccupiedStyle {
                color: limegreen;
            }

            .pendingoccupiedStyle {
                color: orange;
            }
        </style>
        <div class="box box-primary">
            <div class="box-header">
                <%--<h3 class="box-title" style="color:green">Admission Form</h3>--%>
            </div>
            <div class="box-footer box-danger">
                <h1 class="box-title col-md-10 text-center" style="color:green">Book My Bed</h1>
                <br />
                <br />
                <br />
                <br />
                <h4 class="modal-title" style="color:green">Personal Details:-</h4>
                <br />
                
                <div class="row">
                    <div class="col-md-3 text-center">
                        Name:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblname" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>
                <br />
                <div class="row">
                    <div class="col-md-3 text-center">
                        Present Address:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblpresentaddress" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>
                <br />
                <div class="row">
                    <div class="col-md-3 text-center">
                        Permanent Address:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblpermanentaddress" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>
                <br />
                <div class="row">
                    <div class="col-md-3 text-center">
                       Phone No:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblphoneno" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>
                <%--<br />
                <div class="row">
                    <div class="col-md-3 text-center">
                        Alternat No:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblalternatno" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>--%>
                <br />
                <div class="row">
                    <div class="col-md-3 text-center">
                        Email Id:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblemailid" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>
              <br />
                <h4 class="modal-title" style="color:green">Property Details:-</h4>
                <br />
                <div class="row">
                    <div class="col-md-3 text-center">
                        Property Name:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblpropertyname" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>
                <br />                
                <div class="row">
                    <div class="col-md-3 text-center">
                        Room Type:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblroomtype" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>
                <br />                
                <div class="row">
                    <div class="col-md-3 text-center">
                        Room No:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblroomno" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>
                <br />                
                <div class="row">
                    <div class="col-md-3 text-center">
                        Bed:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblbed" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>
                <br />                
                <div class="row">
                    <div class="col-md-3 text-center">
                        Security Deposit:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblsecuritydeposite" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>
                <br />                
                <div class="row">
                    <div class="col-md-3 text-center">
                        joining Date:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lbljoiningdate" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>
                <br />
                <h4 class="modal-title" style="color:green">Account Details:-</h4>
                <br />
                <div class="row">
                    <div class="col-md-3 text-center">
                        Account Holder Name:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblaccountholdername" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>
                <br />                
                <div class="row">
                    <div class="col-md-3 text-center">
                        Ac/No:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblacno" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>
                <br />                
                <div class="row">
                    <div class="col-md-3 text-center">
                        Ifsc Code:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblifsccode" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>
                <br />                
                <div class="row">
                    <div class="col-md-3 text-center">
                        Bank Name:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblbankname" runat="server" Text="Label"></asp:Label>
                    </div>                    
                </div>
                <br />                
                <div class="row">
                    <div class="col-md-3 text-center">
                        Amount:
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="lblamount" runat="server" Text="Label"></asp:Label>
                    </div> 
                 
                    <div class="col-md-3">
                            <input class="btn btn-primary btn-sm" onclick="printDiv('printablediv')" type="button" value="Print" style="font-size: large" /><br />
                        </div>                   
                </div>                 
                </div>
            </div>
        </div>
 
</asp:Content>

