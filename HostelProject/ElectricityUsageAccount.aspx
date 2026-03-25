<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="ElectricityUsageAccount.aspx.cs" Inherits="ElectricityUsageAccount" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="content">
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">Electricity Usage Account</h4>
                    </div>
                    <div class="modal-body">
                        <div class="row">
                            <div class="col-md-2 text-center">
                                Unit Consumed 
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtUnitConsumed" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-2 text-center">
                                Period Of Consumption:
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtPeriodOfConsumption" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-2 text-center">
                                Rate Per Unit:
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtRatePerUnit" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-2 text-center">
                                Divided By RoomMates 
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtdividedbyRoomMates" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-2 text-center">
                                Total Amount:
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtTotalAmount" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-2 text-center">
                                Amount Paid:
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtAmountPaid" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-2 text-center">
                                Electricity Expenses:
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtElectricity" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-2 text-center">
                                Hostel:
                            </div>
                            <div class="col-md-4">
                                <asp:DropDownList ID="ddlHostelID" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>

                    <%--<div class="row">
                    <div class="col-md-offset-3 col-md-1">--%>
                    <div class="modal-footer" style="background-color: antiquewhite">
                        <asp:Button ID="btnsubmit" runat="server" OnClick="btnsubmit_Click" class="btn btn-info btn-rounded" Text="save" />

                        <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary"
                            OnClick="btnUpdate_Click" />
                        <%--  <div class="col-md-1">
                        <asp:Button ID="btncancel" runat="server" class="btn btn-danger btn-rounded" Text="Cancel" OnClick="btncancel_Click" />
                    </div>--%>
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                    </div>
                </div>
            </div>
        </div>



        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Electricity Usage Account</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Electricity Usage Account</button>
                    </div>
                </div>
            </div>
            <div class="box-footer box-danger">
                <div class="row" style="overflow-x: auto">

                    <div class="col-md-12 table-responsive">

                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-hover"
                            AutoGenerateColumns="false" Height="160px">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="UnitConsumed" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Unit Consumed" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="PeriodOfConsumption" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Period Of Consumption" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="RatePerUnit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Rate Per Unit" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="DivideByRoomMates" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Divide By RoomMates" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="TotalAmount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Total Amount" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="AmountPaid" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Amount Paid" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="ElectricityExpanse" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Electricity Expanse" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="HostelID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="HostelID" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <%--<script type="text/javascript">
        $(document).ready(function () {
            $("#<%=txtpaidon.ClientID%>").datepicker({
                format: "dd/mm/yyyy"
            });

            $(document).ready(function () {
                $("#<%=txtBillReDate.ClientID%>").datepicker({
                            format: "dd/mm/yyyy"
                        });
          
        });
    </script>--%>
    <script>
        function showmodal() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>

