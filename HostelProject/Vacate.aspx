<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Vacate.aspx.cs" Inherits="Vacate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Vacate</h3>
            </div>
            <div class="box-footer box-danger">
                <div class="row">
                    <div class="col-md-2 ">
                        Date Of Leaving
                    </div>
                    <div class="col-md-3">
                        <asp:TextBox ID="txtDateofleaving" runat="server" onmouse="getdate()" AutoPostBack="true" OnTextChanged="txtDateofleaving_TextChanged" placeholder="Date Of Leaving" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-2 ">
                        Reason Of Leaving
                    </div>
                    <div class="col-md-3">
                        <asp:DropDownList ID="ddlreason" runat="server" CssClass="form-control" placeholder="Reason Of Leaving">
                            <asp:ListItem Value="0">--Select Reason--</asp:ListItem>
                            <asp:ListItem Value="1">Back To HomeTown</asp:ListItem>
                            <asp:ListItem Value="2">Shifting To Other Accomadation</asp:ListItem>
                            <asp:ListItem Value="3">Problems in The Property</asp:ListItem>
                            <asp:ListItem Value="4">Course Completed</asp:ListItem>
                            <asp:ListItem Value="5">Any Other</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-2">
                        Security Deposit Paid
                    </div>
                    <div class="col-md-3">
                        <asp:TextBox ID="txtsecurity" runat="server" placeholder="Security Deposit Paid" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-2">
                        Balance Amount To Be Collected
                    </div>
                    <div class="col-md-3">
                        <asp:TextBox ID="txtamtcollected" runat="server" placeholder="Balance Amount To Be Collected" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-2">
                        Short Term Notice Charges      
                    </div>
                    <div class="col-md-3">
                        <asp:TextBox ID="txtnoticecharges" runat="server" placeholder="Short Term Notice Charges" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <br />
                <b style="text-decoration: underline">Bank Details:</b>
                <div class="row">
                    <div class="col-md-2">
                        Name
                    </div>
                    <div class="col-md-3">
                        <asp:TextBox ID="txtname" runat="server" placeholder="Name" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-2">
                        Bank Name
                    </div>
                    <div class="col-md-3">
                        <asp:TextBox ID="txtbank" runat="server" placeholder="Bank Name" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-2">
                        IFSC Code:
                    </div>
                    <div class="col-md-3">
                        <asp:TextBox ID="txtIFSC" runat="server" placeholder="IFSC Code" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-2">
                        Account No.
                    </div>
                    <div class="col-md-3">
                        <asp:TextBox ID="txtacno" runat="server" placeholder="Account No." CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-2">
                        Amount
                    </div>
                    <div class="col-md-3">
                        <asp:TextBox ID="txtamount" runat="server" placeholder="Amount" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <br />
                <div class="row no-print">
                    <div class="col-md-3 col-md-offset-3">
                        <asp:Button ID="btnSubmit" runat="server" Text="Vacate" OnClick="btnSubmit_Click" CssClass="btn btn-primary" />
                    </div>
                    <div class="col-md-2">
                        <input class="btn btn-primary btn-sm" onclick="gotoprint();" type="button" value="Print" style="font-size: large" /><br />
                    </div>
                </div>
            </div>
            <div class="box-footer box-danger">
                <div class="row">
                    <div class="col-md-12 table-responsive">
                        <br />
                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped"
                            AutoGenerateColumns="false" Height="160px">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="TenantName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Tenant Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="PhoneNo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Phone No" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Bed" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Bed" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="doj" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Joining Date" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="LeaseType" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Lease Type" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="AgreedRent" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Agreed Rent" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="RentPaid" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="RentPaid" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="DepositPaid" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Deposit Paid" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="TotalRent" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Total Rent" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="doe" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="End Date" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>


        <script type="text/javascript">
            $(document).ready(function () {
                $("#<%=txtDateofleaving.ClientID%>").datepicker({
                 format: "dd/mm/yyyy"
             });
         });

         //function showmodal() {
         //    $('#myModal').modal('show');
         //}

        </script>
        <script type="text/javascript">
            function gotoprint() {
                window.print();
            }
        </script>
</asp:Content>

