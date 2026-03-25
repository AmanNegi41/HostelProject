<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="ExpansesMaster.aspx.cs" Inherits="ExpansesMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
        function getdate(txtbx) {
            var id = $(txtbx).attr('id');
            $("#" + id).datepicker({
                todayHighlight: true,
                format: "dd/mm/yyyy"
            });
        }
    </script>
    <div class="content">
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Expense</h3>
            </div>
            <br />
            <div class="box-body">
                <div class="row">
                    <asp:UpdatePanel ID="UpdatePanel7" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <div class="col-md-1 text-center">
                                Expenses Type
                            </div>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlexpense" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlexpense_SelectedIndexChanged">
                                    <asp:ListItem>--Expense Type--</asp:ListItem>
                                    <asp:ListItem>Monthly Expenses</asp:ListItem>
                                    <asp:ListItem>One time Expenses/Assets</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlexpense" EventName="SelectedIndexChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
                <br />
                <div class="row">
                    <asp:UpdatePanel ID="UpdatePanel8" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <div id="dvProperty" runat="server">
                                <div class="col-md-1 text-center">
                                    Property 
                                </div>
                                <div class="col-md-3">
                                    <asp:DropDownList ID="ddlHostelID" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlHostelID_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlHostelID" EventName="SelectedIndexChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-1">
                        Month
                    </div>
                    <div class="col-md-2">
                        <asp:DropDownList ID="ddlmonth" runat="server" CssClass="form-control">
                            <asp:ListItem Value="0">January</asp:ListItem>
                            <asp:ListItem Value="1">February</asp:ListItem>
                            <asp:ListItem Value="2">March</asp:ListItem>
                            <asp:ListItem Value="3">April</asp:ListItem>
                            <asp:ListItem Value="4">May</asp:ListItem>
                            <asp:ListItem Value="5">June</asp:ListItem>
                            <asp:ListItem Value="6">July</asp:ListItem>
                            <asp:ListItem Value="7">August</asp:ListItem>
                            <asp:ListItem Value="8">September</asp:ListItem>
                            <asp:ListItem Value="9">October</asp:ListItem>
                            <asp:ListItem Value="10">November</asp:ListItem>
                            <asp:ListItem Value="11">December</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtyear" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <ul class="nav nav-tabs">
                    <li class="active"><a data-toggle="tab" href="#home">Rent</a></li>
                    <li><a data-toggle="tab" href="#menu1">Bills & Recharges</a></li>
                    <li><a data-toggle="tab" href="#menu2">Ration</a></li>
                    <li><a data-toggle="tab" href="#menu3">Salary Paid</a></li>
                    <li><a data-toggle="tab" href="#menu4">Advertisement & Office Expenses</a></li>
                    <li><a data-toggle="tab" href="#menu5">Vehicle Expenses And Transportation</a></li>
                    <li><a data-toggle="tab" href="#menu6">Toiletries</a></li>
                    <li><a data-toggle="tab" href="#menu7">Miscellaneous Expenses</a></li>
                    <li><a data-toggle="tab" href="#menu8">Maintainance & Repairs</a></li>
                    <li><a data-toggle="tab" href="#menu9">Commision Paid For Tenants</a></li>
                </ul>
                <div class="tab-content">
                    <div id="home" class="tab-pane fade in active">

                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped" AutoGenerateColumns="False">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Owners" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hvownerid" Value='<%# Eval("OwnerID") %>' runat="server" />
                                        <asp:Label ID="lblOwners" runat="server" Text='<%# Eval("OwnerName") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Rent Amount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRentAmount" runat="server" Text='<%# Eval("AmountOfProperty") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Period" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPeriod" runat="server" Text='<%# Eval("PeriodTime") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Due Amount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lbldueamount" runat="server" Text='<%# Eval("DueAmount") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Payable Amount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtAmount" runat="server"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Date" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtInsertDate" runat="server" onmouseover="getdate(this);"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <br />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                    </div>
                    <div id="menu1" class="tab-pane fade">
                        <br />
                        <div class="row">
                            <asp:UpdatePanel ID="UpdatePanel1" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                    <div class="col-md-2">
                                        Select Expense
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlbillsexpense" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">--Select Expense--</asp:ListItem>
                                            <asp:ListItem Value="1">Electricity</asp:ListItem>
                                            <asp:ListItem Value="2">Water</asp:ListItem>
                                            <asp:ListItem Value="3">Phone</asp:ListItem>
                                            <asp:ListItem Value="4">Internet</asp:ListItem>
                                            <asp:ListItem Value="5">TV</asp:ListItem>
                                            <asp:ListItem Value="6">IGL Gas</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-2">
                                        Total Expense
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txttotalexpense" placeholder="Total Expense" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        Paid Expense
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtpaidexpense" placeholder="Paid Expense" runat="server" CssClass="form-control" OnTextChanged="txtpaidexpense_TextChanged"></asp:TextBox>
                                    </div>
                                    </div>          
                          <br />
                                    <div class="col-md-2">
                                        Payment Mode
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlpaymentmode" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlpaymentmode_SelectedIndexChanged">
                                            <asp:ListItem Value="0">--Select Mode--</asp:ListItem>
                                            <asp:ListItem Value="1">Cash</asp:ListItem>
                                            <asp:ListItem Value="2">Account</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-2">
                                        Payment By
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlpayment" runat="server" CssClass="form-control" AutoPostBack="true">
                                            <asp:ListItem Value="0">--Select Payment--</asp:ListItem>
                                            <asp:ListItem Value="1">NetBanking</asp:ListItem>
                                            <asp:ListItem Value="2">UPI</asp:ListItem>
                                            <asp:ListItem Value="3">Paytm</asp:ListItem>
                                            <asp:ListItem Value="4">Other</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-2">
                                        Date
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtdate" runat="server" CssClass="form-control" placeholder="Payment Date" onmouseover="getdate();"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2">
                                        Due Amount
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtdueamount" placeholder="Due Amount" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <br />
                                    <asp:Button ID="btnsave1" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnsave1_Click" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="txtpaidexpense" EventName="TextChanged" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlpaymentmode" EventName="SelectedIndexChanged" />
                                    <asp:AsyncPostBackTrigger ControlID="btnsave1" EventName="Click" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </div>
                        <div id="menu2" class="tab-pane fade">
                            <br />
                            <div class="row">
                                <asp:UpdatePanel ID="UpdatePanel3" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <div class="col-md-2">
                                            Select Expense
                                        </div>
                                        <div class="col-md-2">
                                            <asp:DropDownList ID="ddlrationexpense" runat="server" CssClass="form-control">
                                                <asp:ListItem Value="0">--Select Expense--</asp:ListItem>
                                                <asp:ListItem Value="1">Vegetables</asp:ListItem>
                                                <asp:ListItem Value="2">Atta</asp:ListItem>
                                                <asp:ListItem Value="3">Besan</asp:ListItem>
                                                <asp:ListItem Value="4">Maida</asp:ListItem>
                                                <asp:ListItem Value="5">Refined Oil</asp:ListItem>
                                                <asp:ListItem Value="6">Masale</asp:ListItem>
                                                <asp:ListItem Value="7">Dal</asp:ListItem>
                                                <asp:ListItem Value="8">Chole</asp:ListItem>
                                                <asp:ListItem Value="9">Rajma</asp:ListItem>
                                                <asp:ListItem Value="10">Achaar</asp:ListItem>
                                                <asp:ListItem Value="11">Foil Paper</asp:ListItem>
                                                <asp:ListItem Value="12">Bread</asp:ListItem>
                                                <asp:ListItem Value="13">Butter</asp:ListItem>
                                                <asp:ListItem Value="14">Jam</asp:ListItem>
                                                <asp:ListItem Value="15">Sauce</asp:ListItem>
                                                <asp:ListItem Value="16">Poha</asp:ListItem>
                                                <asp:ListItem Value="17">Pav</asp:ListItem>
                                                <asp:ListItem Value="18">Kulche</asp:ListItem>
                                                <asp:ListItem Value="19">Chowmien</asp:ListItem>
                                                <asp:ListItem Value="20">Macroni</asp:ListItem>
                                                <asp:ListItem Value="21">Eggs</asp:ListItem>
                                                <asp:ListItem Value="22">Dahi</asp:ListItem>
                                                <asp:ListItem Value="23">Milk Sugar</asp:ListItem>
                                                <asp:ListItem Value="24">Sweets</asp:ListItem>
                                                <asp:ListItem Value="25">Panner</asp:ListItem>
                                                <asp:ListItem Value="26">Boondi</asp:ListItem>
                                                <asp:ListItem Value="27">Etc and Any Other Item</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-2">
                                            Amount
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txtrationamount" placeholder="Amount" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-md-2">
                                            Quantity
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txtquantity" placeholder="Quantity" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>

                                        <div class="col-md-2">
                                            Payment Mode
                                        </div>
                                        <div class="col-md-2">
                                            <asp:DropDownList ID="ddlrationpayment" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlrationpayment_SelectedIndexChanged">
                                                <asp:ListItem Value="0">--Select Mode--</asp:ListItem>
                                                <asp:ListItem Value="1">Cash</asp:ListItem>
                                                <asp:ListItem Value="2">Account</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-2">
                                            Payment By
                                        </div>
                                        <div class="col-md-2">
                                            <asp:DropDownList ID="ddlrationpaymentby" runat="server" CssClass="form-control" AutoPostBack="true">
                                                <asp:ListItem Value="0">--Select Payment--</asp:ListItem>
                                                <asp:ListItem Value="1">NetBanking</asp:ListItem>
                                                <asp:ListItem Value="2">UPI</asp:ListItem>
                                                <asp:ListItem Value="3">Paytm</asp:ListItem>
                                                <asp:ListItem Value="4">Other</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-2">
                                            Date
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txtrationdate" runat="server" CssClass="form-control" placeholder="Payment Date" onmouseover="getdate();"></asp:TextBox>
                                        </div>


                                        <br />
                                        <div class="col-md-2">
                                            Due Amount
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txtrationdueamount" placeholder="Due Amount" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-md-2">
                                            Remarks
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txtremarks" placeholder="Remarks" TextMode="MultiLine" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <br />
                                        <asp:Button ID="btnrationsave" runat="server" Text="Save" OnClick="btnrationsave_Click" CssClass="btn btn-primary" />
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btnrationsave" EventName="Click" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div id="menu3" class="tab-pane fade">
                            <br />
                            <div class="row">
                                <asp:UpdatePanel ID="UpdatePanel6" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <div class="col-md-2">
                                            Payment Mode
                                        </div>
                                        <div class="col-md-2">
                                            <asp:DropDownList ID="DropDownList5" runat="server" CssClass="form-control" AutoPostBack="true">
                                                <asp:ListItem Value="0">--Select Mode--</asp:ListItem>
                                                <asp:ListItem Value="1">Cash</asp:ListItem>
                                                <asp:ListItem Value="2">Account</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-2">
                                            Payment By
                                        </div>
                                        <div class="col-md-2">
                                            <asp:DropDownList ID="DropDownList6" runat="server" CssClass="form-control" AutoPostBack="true">
                                                <asp:ListItem Value="0">--Select Payment--</asp:ListItem>
                                                <asp:ListItem Value="1">NetBanking</asp:ListItem>
                                                <asp:ListItem Value="2">UPI</asp:ListItem>
                                                <asp:ListItem Value="3">Paytm</asp:ListItem>
                                                <asp:ListItem Value="4">Other</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-2">
                                            Date
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="TextBox5" runat="server" CssClass="form-control" placeholder="Payment Date" onmouseover="getdate();"></asp:TextBox>
                                        </div>

                                        <br />
                                        <div class="col-md-2">
                                            Due Amount
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="TextBox6" placeholder="Due Amount" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div id="menu4" class="tab-pane fade">
                            <br />
                            <div class="row">
                                <asp:UpdatePanel ID="UpdatePanel10" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <div class="col-md-2">
                                            Date
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control" placeholder="Payment Date" onmouseover="getdate();"></asp:TextBox>
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div id="menu5" class="tab-pane fade">
                            <br />
                            <div class="row">
                                <asp:UpdatePanel ID="UpdatePanel11" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <div class="col-md-2">
                                            Select Expense
                                        </div>
                                        <div class="col-md-2">
                                            <asp:DropDownList ID="ddlvehicleexpense" runat="server" CssClass="form-control">
                                                <asp:ListItem Value="0">--Select Expense--</asp:ListItem>
                                                <asp:ListItem Value="1">Petrol</asp:ListItem>
                                                <asp:ListItem Value="2">Service Of Vehicle</asp:ListItem>
                                                <asp:ListItem Value="3">Cartage Paid</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-2">
                                            Total Expense
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txtvehicletotalexpense" placeholder="Total Expense" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-md-2">
                                            Paid Expense
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txtvehiclepaidexpense" placeholder="Paid Expense" runat="server" CssClass="form-control" OnTextChanged="txtvehiclepaidexpense_TextChanged"></asp:TextBox>
                                        </div>

                                        <div class="col-md-2">
                                            Payment Mode
                                        </div>
                                        <div class="col-md-2">
                                            <asp:DropDownList ID="ddlvehiclepayment" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlvehiclepayment_SelectedIndexChanged">
                                                <asp:ListItem Value="0">--Select Mode--</asp:ListItem>
                                                <asp:ListItem Value="1">Cash</asp:ListItem>
                                                <asp:ListItem Value="2">Account</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-2">
                                            Payment By
                                        </div>
                                        <div class="col-md-2">
                                            <asp:DropDownList ID="ddlvehiclepaymentby" runat="server" CssClass="form-control" AutoPostBack="true">
                                                <asp:ListItem Value="0">--Select Payment--</asp:ListItem>
                                                <asp:ListItem Value="1">NetBanking</asp:ListItem>
                                                <asp:ListItem Value="2">UPI</asp:ListItem>
                                                <asp:ListItem Value="3">Paytm</asp:ListItem>
                                                <asp:ListItem Value="4">Other</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-2">
                                            Date
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txtvehicledate" runat="server" CssClass="form-control" placeholder="Payment Date" onmouseover="getdate();"></asp:TextBox>
                                        </div>

                                        <div class="col-md-2">
                                            Due Amount
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txtvehicledueamount" runat="server" CssClass="form-control" placeholder="Due Amount"></asp:TextBox>
                                        </div>
                                        <div class="col-md-2">
                                            Remarks
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txtvehicleremarks" runat="server" CssClass="form-control" TextMode="MultiLine" placeholder="Remarks"></asp:TextBox>
                                        </div>
                                        <asp:Button ID="btnvehiclesave" runat="server" Text="Save" OnClick="btnvehiclesave_Click" CssClass="btn btn-primary" />
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="txtvehiclepaidexpense" EventName="TextChanged" />
                                        <asp:AsyncPostBackTrigger ControlID="btnvehiclesave" EventName="Click" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div id="menu6" class="tab-pane fade">
                            <br />
                            <div class="row">
                                <asp:UpdatePanel ID="UpdatePanel14" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <div class="col-md-2">
                                            Expense
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txttoiletriesexpense" placeholder="Expense" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-md-2">
                                            Total Expense
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txttoiletriestotalexpense" placeholder="Total Expense" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-md-2">
                                            Paid Expense
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txttoiletriespaidexpense" placeholder="Paid Expense" runat="server" CssClass="form-control" OnTextChanged="txttoiletriespaidexpense_TextChanged"></asp:TextBox>
                                        </div>
                                        </div>
              
                                <div class="col-md-2">
                                    Payment Mode
                                </div>
                                        <div class="col-md-2">
                                            <asp:DropDownList ID="ddltoiletriespayment" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddltoiletriespayment_SelectedIndexChanged">
                                                <asp:ListItem Value="0">--Select Mode--</asp:ListItem>
                                                <asp:ListItem Value="1">Cash</asp:ListItem>
                                                <asp:ListItem Value="2">Account</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-2">
                                            Payment By
                                        </div>
                                        <div class="col-md-2">
                                            <asp:DropDownList ID="ddltoiletriespaymentby" runat="server" CssClass="form-control" AutoPostBack="true">
                                                <asp:ListItem Value="0">--Select Payment--</asp:ListItem>
                                                <asp:ListItem Value="1">NetBanking</asp:ListItem>
                                                <asp:ListItem Value="2">UPI</asp:ListItem>
                                                <asp:ListItem Value="3">Paytm</asp:ListItem>
                                                <asp:ListItem Value="4">Other</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-2">
                                            Due Amount
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txttoiletriesdueamount" placeholder="Due Amount" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-md-2">
                                            Date
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txttoiletriesdate" placeholder="Payment Date" runat="server" onmouseover="getdate();" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <div class="col-md-2">
                                            Description
                                        </div>
                                        <div class="col-md-2">
                                            <asp:TextBox ID="txttoiletriesdescription" placeholder="Description" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                                        </div>
                                        <asp:Button ID="btntoiletriessave" runat="server" Text="Save" OnClick="btntoiletriessave_Click" CssClass="btn btn-primary" />
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddltoiletriespayment" EventName="SelectedIndexChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                            <div id="menu7" class="tab-pane fade">
                                <br />
                                <div class="row">
                                    <asp:UpdatePanel ID="UpdatePanel15" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                                        <ContentTemplate>
                                            <div class="col-md-2">
                                                Expense
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtmiscellaneousexpense" placeholder="Expense" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                Total Expense
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtmiscellaneousetotalexpense" placeholder="Total Expense" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                Paid Expense
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtmiscellaneousepaidexpense" placeholder="Paid Expense" runat="server" CssClass="form-control" OnTextChanged="txtmiscellaneousepaidexpense_TextChanged"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                Payment Mode
                                            </div>
                                            <div class="col-md-2">
                                                <asp:DropDownList ID="ddlmiscellaneousPayment" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlmiscellaneousPayment_SelectedIndexChanged">
                                                    <asp:ListItem Value="0">--Select Mode--</asp:ListItem>
                                                    <asp:ListItem Value="1">Cash</asp:ListItem>
                                                    <asp:ListItem Value="2">Account</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-md-2">
                                                Payment By
                                            </div>
                                            <div class="col-md-2">
                                                <asp:DropDownList ID="ddlmiscellaneouspaymentby" runat="server" CssClass="form-control" AutoPostBack="true">
                                                    <asp:ListItem Value="0">--Select Payment--</asp:ListItem>
                                                    <asp:ListItem Value="1">NetBanking</asp:ListItem>
                                                    <asp:ListItem Value="2">UPI</asp:ListItem>
                                                    <asp:ListItem Value="3">Paytm</asp:ListItem>
                                                    <asp:ListItem Value="4">Other</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-md-2">
                                                Due Amount
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtmiscellanousedueamount" placeholder="Due Amount" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                Date
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtmiscellanouseDate" placeholder="Payment Date" runat="server" onmouseover="getdate();" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                Description
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtmiscellanousedescription" placeholder="Description" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <asp:Button ID="btnmiscellanousesave" runat="server" Text="Save" OnClick="btnmiscellanousesave_Click" CssClass="btn btn-primary" />
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="txttoiletriespaidexpense" EventName="TextChanged" />
                                            <asp:AsyncPostBackTrigger ControlID="txtmiscellaneousepaidexpense" EventName="TextChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div id="menu8" class="tab-pane fade">
                                <br />
                                <div class="row">
                                    <asp:UpdatePanel ID="UpdatePanel16" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                                        <ContentTemplate>
                                            <div class="col-md-2">
                                                Select Expense
                                            </div>
                                            <div class="col-md-2">
                                                <asp:DropDownList ID="ddlmaintainanceexpense" runat="server" CssClass="form-control">
                                                    <asp:ListItem Value="0">--Select Expense--</asp:ListItem>
                                                    <asp:ListItem Value="1">Carpainter</asp:ListItem>
                                                    <asp:ListItem Value="2">Plumber</asp:ListItem>
                                                    <asp:ListItem Value="3">Electrician</asp:ListItem>
                                                    <asp:ListItem Value="4">AC</asp:ListItem>
                                                    <asp:ListItem Value="5">RO</asp:ListItem>
                                                    <asp:ListItem Value="6">Civil Work</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-md-2">
                                                Material Charges
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtmaterialcharges" runat="server" CssClass="form-control" placeholder="Material Charges"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                Labour Charges
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtlabourcharges" runat="server" CssClass="form-control" placeholder="Labour Charges"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                Total Expense
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtmaintainancetotalexpense" placeholder="Total Expense" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                Paid Expense
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtmaintainancepaidexpense" placeholder="Total Expense" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                Due Amount
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtmaintainancedueamount" placeholder="Due Amount" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                Payment Mode
                                            </div>
                                            <div class="col-md-2">
                                                <asp:DropDownList ID="ddlmaintainancepaymentmode" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlmaintainancepaymentmode_SelectedIndexChanged">
                                                    <asp:ListItem Value="0">--Select Mode--</asp:ListItem>
                                                    <asp:ListItem Value="1">Cash</asp:ListItem>
                                                    <asp:ListItem Value="2">Account</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-md-2">
                                                Payment By
                                            </div>
                                            <div class="col-md-2">
                                                <asp:DropDownList ID="ddlmaintainancepaymentby" runat="server" CssClass="form-control" AutoPostBack="true">
                                                    <asp:ListItem Value="0">--Select Payment--</asp:ListItem>
                                                    <asp:ListItem Value="1">NetBanking</asp:ListItem>
                                                    <asp:ListItem Value="2">UPI</asp:ListItem>
                                                    <asp:ListItem Value="3">Paytm</asp:ListItem>
                                                    <asp:ListItem Value="4">Other</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-md-2">
                                                Date
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtmaintainancedate" placeholder="Payment Date" runat="server" onmouseover="getdate();" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                Description
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtmaintainanceDescription" placeholder="Description" TextMode="MultiLine" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                            <asp:Button ID="btnmaintainancesave" runat="server" Text="Save" OnClick="btnmaintainancesave_Click" CssClass="btn btn-primary" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div id="menu9" class="tab-pane fade">
                                <br />
                                <div class="row">
                                    <asp:UpdatePanel ID="UpdatePanel2" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                                        <ContentTemplate>
                                            <div class="col-md-2">
                                                Select Expense
                                            </div>
                                            <div class="col-md-2">
                                                <asp:DropDownList ID="ddlcommisionexpense" runat="server" CssClass="form-control">
                                                    <asp:ListItem Value="0">--Select Expense--</asp:ListItem>
                                                    <asp:ListItem Value="1">Refer a Friend Scheme</asp:ListItem>
                                                    <asp:ListItem Value="2">Cash Paid for Commision to any Person/Institute</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-md-1">
                                                Name
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtname" runat="server" CssClass="form-control" placeholder="Name"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                Phone Number
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtphonenumber" runat="server" CssClass="form-control" placeholder="Phone Number"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                Permanant Address
                                            </div>
                                            <div class="col-md-2">
                                                <asp:TextBox ID="txtpermanantaddress" runat="server" CssClass="form-control" TextMode="MultiLine" placeholder="Address"></asp:TextBox>
                                            </div>
                                            <div class="col-md-2">
                                                <asp:Button ID="btncommisionsave" runat="server" Text="Save" CssClass="btn btn-primary" />
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <style>
        .gridscroll {
            overflow-x: auto;
        }
    </style>
    <script>
        function showmodal() {
            $('#myModal').modal('show');
        }
        function getdate() {
            $("#<%=txtdate.ClientID%>").datepicker({
                todayHighlight: true,
                format: "dd/mm/yyyy"
            });
            $("#<%=txtrationdate.ClientID%>").datepicker({
                todayHighlight: true,
                format: "dd/mm/yyyy"
            });
            $("#<%=txtvehicledate.ClientID%>").datepicker({
                todayHighlight: true,
                format: "dd/mm/yyyy"
            });
            $("#<%=txttoiletriesdate.ClientID%>").datepicker({
                todayHighlight: true,
                format: "dd/mm/yyyy"
            });
            $("#<%=txtmiscellanouseDate.ClientID%>").datepicker({
                todayHighlight: true,
                format: "dd/mm/yyyy"
            });
            $("#<%=txtmaintainancedate.ClientID%>").datepicker({
                todayHighlight: true,
                format: "dd/mm/yyyy"
            });
        }
    </script>
</asp:Content>
