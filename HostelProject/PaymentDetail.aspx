<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="PaymentDetail.aspx.cs" Inherits="PaymentDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Payment Details</h3>
            </div>
            <asp:HiddenField ID="hfbillingcycle" runat="server" />
            <asp:HiddenField ID="hfjoindate" runat="server" />
            <div class="container">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="row">
                            <div class="col-md-1">
                                Rent Period
                            </div>
                            <div class="col-md-2">
                                <asp:Label ID="lblduedate" runat="server"></asp:Label>

                            </div>
                            <div class="col-md-1">
                                Invoice No.
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtinvoiceno" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                            </div>
                            <div class="col-md-2">
                                <asp:DropDownList ID="ddlmonth" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlmonth_SelectedIndexChanged" CssClass="form-control">
                                    <asp:ListItem Value="1">January</asp:ListItem>
                                    <asp:ListItem Value="2">Feburary</asp:ListItem>
                                    <asp:ListItem Value="3">March</asp:ListItem>
                                    <asp:ListItem Value="4">April</asp:ListItem>
                                    <asp:ListItem Value="5">May</asp:ListItem>
                                    <asp:ListItem Value="6">June</asp:ListItem>
                                    <asp:ListItem Value="7">July</asp:ListItem>
                                    <asp:ListItem Value="8">August</asp:ListItem>
                                    <asp:ListItem Value="9">September</asp:ListItem>
                                    <asp:ListItem Value="10">October</asp:ListItem>
                                    <asp:ListItem Value="11">November</asp:ListItem>
                                    <asp:ListItem Value="12">December</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtyear" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />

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
                                Previous Balance
                            </div>
                            <div class="col-md-2">
                                <a href='PreviousBalance.aspx?m=<%= month %>&y=<%= year %>&inv=<%= txtinvoiceno.Text %>&id=<%= Request.QueryString["ID"] %>' target="_blank" class="btn btn-danger form-control"><%= PreviousBalance %></a>
                            </div>
                            <div class="col-md-1">
                                Agreed Rent
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtuseragreedrent" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-2">
                                Discount
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtdiscount" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-1">
                                AC Bill
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtACbill" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-1">
                                Late Charges
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtlatecharge" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-2">
                                Total Rent Amount
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txttotalamount" runat="server" CssClass="form-control" Enabled="false" OnTextChanged="txtuserrentpayamount_TextChanged" AutoPostBack="true"></asp:TextBox>
                            </div>





                        </div>
                        <br />

                        <div class="row">
                            <div class="col-md-1">
                                Pay Rent Amount
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtuserrentpayamount" runat="server" CssClass="form-control" OnTextChanged="txtuserrentpayamount_TextChanged" AutoPostBack="true"></asp:TextBox>
                            </div>
                            <div class="col-md-1">
                                Paid On
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtuserpaidondate" runat="server" CssClass="form-control" onmouseover="getdate();"></asp:TextBox>
                            </div>
                            <div class="col-md-2">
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


                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-1">
                                Select Type 
                            </div>
                            <div class="col-md-2">
                                <asp:DropDownList ID="ddlpayment" Enabled="false" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">--Select Payment--</asp:ListItem>
                                    <asp:ListItem Value="1">Payment Gateway</asp:ListItem>
                                    <asp:ListItem Value="2">NetBanking</asp:ListItem>
                                    <asp:ListItem Value="3">UPI</asp:ListItem>
                                    <asp:ListItem Value="4">Paytm</asp:ListItem>
                                    <asp:ListItem Value="5">Other</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-md-1">
                                Description
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtdescription" runat="server" CssClass="form-control" TextMode="MultiLine" placeholder="Description"></asp:TextBox>
                            </div>
                            <div class="col-md-2">
                                Rent Paid
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtuserrentpaid" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-1">
                                Balance
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtbalance" ReadOnly="true" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>

                            <div class="col-md-1">
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtduedate" runat="server" Visible="false" CssClass="form-control" onmouseover="getdate();" AutoPostBack="true" OnTextChanged="txtduedate_TextChanged"></asp:TextBox>
                            </div>
                            <div class="col-md-1">
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtrentaftlpsc" runat="server" Visible="false" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>



                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="ddlpaymentmode" EventName="SelectedIndexChanged" />
                        <asp:AsyncPostBackTrigger ControlID="txtuserrentpayamount" EventName="TextChanged" />
                        <asp:AsyncPostBackTrigger ControlID="ddlmonth" EventName="SelectedIndexChanged" />
                        <asp:AsyncPostBackTrigger ControlID="ddlpaymentmode" EventName="SelectedIndexChanged" />
                        <asp:AsyncPostBackTrigger ControlID="txtduedate" EventName="TextChanged" />
                    </Triggers>
                </asp:UpdatePanel>
                <br />
                <div class="row">
                    <div class="col-md-1 col-md-offset-1">
                        <asp:Button ID="btnpaymentsubmit" CssClass="btn btn-info" ValidationGroup="g" runat="server" OnClick="btnpaymentsubmit_Click" Text="Submit" />
                    </div>
                </div>
            </div>

        </div>
    </div>
    <script type="text/javascript">

        function getdate() {
            $("#<%=txtuserpaidondate.ClientID%>").datepicker({
                todayHighlight: true,
                format: "dd/mm/yyyy"
            });

            $("#<%=txtduedate.ClientID%>").datepicker({
                todayHighlight: true,
                format: "dd/mm/yyyy"
            });
        }
        function showmodal() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>

