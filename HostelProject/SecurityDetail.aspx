<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="SecurityDetail.aspx.cs" Inherits="SecurityDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Security Details</h3>
            </div>
            <asp:HiddenField ID="hfbillingcycle" runat="server" />
            <asp:HiddenField ID="hfjoindate" runat="server" />
            <div class="container">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="row">
                            <div class="col-md-1">
                                Name
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtusername" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-1">
                                Mobile No.
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtusermobile" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-2">
                                Last Payment Date
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtuserlastpaymentdate" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-1">
                                Agreed Deposit
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtuseragreeddeposit" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-1">
                                Deposit Paid
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtuserdepositpaid" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-2">
                                Balance
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtbalance" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-1">
                                Payment Mode
                            </div>
                            <div class="col-md-2">
                                <asp:DropDownList ID="ddlpaymentmode" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlpaymentmode_SelectedIndexChanged">
                                    <asp:ListItem Value="0">--Select Mode--</asp:ListItem>
                                    <asp:ListItem Value="1">CASH</asp:ListItem>
                                    <asp:ListItem Value="2">Account</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlpaymentmode" InitialValue="0" ErrorMessage="*Required" ForeColor="Red" ValidationGroup="g" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-1">
                                Select Type 
                            </div>
                            <div class="col-md-2">
                                <asp:DropDownList ID="ddlpayment" Enabled="false" runat="server" CssClass="form-control" AutoPostBack="true">
                                    <asp:ListItem Value="0">--Select Payment--</asp:ListItem>
                                    <asp:ListItem Value="1">Payment Gateway</asp:ListItem>
                                    <asp:ListItem Value="2">NetBanking</asp:ListItem>
                                    <asp:ListItem Value="3">UPI</asp:ListItem>
                                    <asp:ListItem Value="4">Paytm</asp:ListItem>
                                    <asp:ListItem Value="5">Other</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-2">
                                Description
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtdescription" runat="server" CssClass="form-control" TextMode="MultiLine" placeholder="Description"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-1">
                                Total Deposit Amount
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txttotalamount" runat="server" CssClass="form-control" Enabled="false" OnTextChanged="txtuserrentpayamount_TextChanged" AutoPostBack="true"></asp:TextBox>
                            </div>
                            <div class="col-md-1">
                                Pay Deposit Amount
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtuserrentpayamount" runat="server" CssClass="form-control" OnTextChanged="txtuserrentpayamount_TextChanged" AutoPostBack="true"></asp:TextBox>
                            </div>
                            <div class="col-md-2">
                                Paid On
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtuserpaidondate" runat="server" CssClass="form-control" onmouseover="getdate();"></asp:TextBox>
                            </div>
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="ddlpaymentmode" EventName="SelectedIndexChanged" />
                        <asp:AsyncPostBackTrigger ControlID="txtuserrentpayamount" EventName="TextChanged" />
                        <asp:AsyncPostBackTrigger ControlID="ddlpaymentmode" EventName="SelectedIndexChanged" />
                    </Triggers>
                </asp:UpdatePanel>
                <br />
                <div class="row">
                    <div class="col-md-1">
                        Invoice No.
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtinvoiceno" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                    </div>
                    </>
                    <div class="col-md-1">
                        <asp:Button ID="btnpaymentsubmit" CssClass="btn btn-info" runat="server" ValidationGroup="g" OnClick="btnpaymentsubmit_Click" Text="Submit" />
                    </div>
                </div>
                <br />
            </div>
        </div>
    </div>
    <script type="text/javascript">

        function getdate() {
            $("#<%=txtuserpaidondate.ClientID%>").datepicker({
                todayHighlight: true,
                format: "dd/mm/yyyy"
            });
        }
        function showmodal() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>

