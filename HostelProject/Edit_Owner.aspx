<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Edit_Owner.aspx.cs" Inherits="Edit_Owner" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="container">


        <div class="box-header">
            <h3 class="box-title">Owner Edit</h3>
        </div>
        <div class="box-body">

            <div class="col-md-12">

                <div class="row">
                    <div class="col-md-1">
                        Owner Name
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtOwnerName" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-1">
                        Address
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-1">
                        PanCard No
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtPanCardNO" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-1">
                        Adhar No
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtAdharCardNO" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-1">
                        IFSC Code
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtIFSC_Code" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-1">
                        Account No
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtAccountNo" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-1">
                        Bank Name
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtBankName" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-1">
                        Mobile No
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtMobileNO" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-1">
                        Amount Of Property
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtAmountOfProperty" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-1">
                        Period Time
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtPeriodTime" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-1">
                        Copy Of Agreement
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtCopyOfAgreement" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                </div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-4">
                    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary" OnClick="btnUpdate_Click" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

