<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Expanse.aspx.cs" Inherits="Expanse" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog" style="width: 70%">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">Expense Detail</h4>
                    </div>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-md-1 text-center">
                                        Expenses Type
                                    </div>
                                    <div class="col-md-3">
                                        <asp:DropDownList ID="ddlexpense" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlexpense_SelectedIndexChanged">
                                            <asp:ListItem>--Expense Type--</asp:ListItem>
                                            <asp:ListItem>Rent</asp:ListItem>
                                            <asp:ListItem>Bills & Recharges</asp:ListItem>
                                            <asp:ListItem>Ration</asp:ListItem>
                                            <asp:ListItem>Salary Paid</asp:ListItem>
                                            <asp:ListItem>Maintainance & Repairs</asp:ListItem>
                                            <asp:ListItem>Advertisement & Office Expanses</asp:ListItem>
                                            <asp:ListItem>Commision Paid for Tenants</asp:ListItem>
                                            <asp:ListItem>Vehicle Expenses and Transportation</asp:ListItem>
                                            <asp:ListItem>Toiletries</asp:ListItem>
                                            <asp:ListItem>Miscellaneous Expences</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-1 text-center">
                                        PAYMENT TYPE:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlpaymentype" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="1">CASH</asp:ListItem>
                                            <asp:ListItem Value="2">CHEQUE</asp:ListItem>
                                            <asp:ListItem Value="3">CREDIT CARD</asp:ListItem>
                                            <asp:ListItem Value="4">ONLINE TRANSFER</asp:ListItem>
                                            <asp:ListItem Value="5">PAYTM</asp:ListItem>
                                            <asp:ListItem Value="6">MOBIKWIK</asp:ListItem>
                                            <asp:ListItem Value="7">FREECHARGE</asp:ListItem>
                                            <asp:ListItem Value="8">PHONE PE</asp:ListItem>
                                            <asp:ListItem Value="9">DEBIT-CARD</asp:ListItem>
                                            <asp:ListItem Value="10">DISCOUNTS</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-1 text-center">
                                        Hostel:
                                    </div>
                                    <div class="col-md-3">
                                        <asp:DropDownList ID="ddlHostelID" runat="server" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div id="dvownername" runat="server" style="display: none">
                                        <div class="col-md-1 text-center">
                                            Owner Name 
                                        </div>
                                        <div class="col-md-3">
                                            <asp:DropDownList ID="ddlvendor" runat="server" CssClass="form-control">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div id="dvexpansename" runat="server" style="display: none">
                                        <div class="col-md-1 text-center">
                                            Expanse Name:
                                        </div>
                                        <div class="col-md-3">
                                            <asp:TextBox ID="txtexpensename" runat="server" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-1 text-center">
                                        Paid By:
                                    </div>
                                    <div class="col-md-3">
                                        <asp:TextBox ID="txtpaidby" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1 text-center">
                                        Paid On:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtPaymentDate" runat="server" class="form-control" onmouseover="getdate();"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-1 text-center">
                                        Amount:
                                    </div>
                                    <div class="col-md-3">
                                        <asp:TextBox ID="txtamount" runat="server" class="form-control" placeholder="Enter Amount"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1 text-center">
                                        Description:
                                    </div>
                                    <div class="col-md-4">
                                        <asp:TextBox ID="txtdescrition" runat="server" TextMode="MultiLine" class="form-control" placeholder="Enter Description"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlexpense" EventName="SelectedIndexChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                    <div class="modal-footer" style="background-color: antiquewhite">
                        <asp:Button ID="btnsubmit" runat="server" OnClick="btnsubmit_Click" class="btn btn-info btn-rounded" Text="save" />

                        <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary"
                            OnClick="btnUpdate_Click" />
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                    </div>
                </div>
            </div>
        </div>

        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Expanse</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Expanse</button>
                    </div>
                </div>
            </div>
            <div class="box-footer box-danger">
                <div class="row" style="overflow-x: auto">

                    <div class="col-md-12 table-responsive">


                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-hover" OnRowCommand="gvdata_RowCommand"
                            AutoGenerateColumns="false" Height="160px">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="ExpensesType" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Expenses Type" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="PaymentType" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="PaymentType" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Property" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Property" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="VendorName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="VendorName" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="PaidBy" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="PaidBy" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="PaidOn" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="PaidOn" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Amount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Amount" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Descrition" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Descrition" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Rent" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Rent" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="OwnerNameID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="OwnerNameID" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="RentAmountID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="RentAmountID" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Period" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Period" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="BillAndRecharge" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="BillAndRecharge" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="BillReDate" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="BillReDate" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="MOP" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="MOP" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="PG" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="PG" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="AccountID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="AccountID" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="CANo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="CANo" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Remarks" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Remarks" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Ration" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Ration" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Quantity" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Quantity" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="SalaryPaid" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="SalaryPaid" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="NumberOfStaff" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="NumberOfStaff" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="salaries" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="salaries" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="AttendanceRecord" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="AttendanceRecord" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="MaintainanceAndRepairs" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="MaintainanceAndRepairs" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="MaterialCharges" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="MaterialCharges" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="LabourCharges" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="LabourCharges" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="MicsCharges" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="MicsCharges" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="AdvertisementAndOfficeExpenses" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="AdvertisementAndOfficeExpenses" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="CommisionPaidForTenants" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="CommisionPaidForTenants" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="VehicleExpanceAndTransportaion" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="VehicleExpanceAndTransportaion" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Toiletries" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Toiletries" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="MiscellaneousExpences" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="MiscellaneousExpences" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />


                                <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT" CausesValidation="false" OnClick="btnEdit_Click1"
                                            CommandArgument='<%# Eval("ExpansesID") %>' />
                                        <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDel_Click1"
                                            OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("ExpansesID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        function getdate() {
            $("#<%=txtPaymentDate.ClientID%>").datepicker({
                todayHighlight: true,
                format: "dd/mm/yyyy"
            });
        }
    </script>
    <script>
        function showmodal() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>

