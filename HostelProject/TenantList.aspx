<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="TenantList.aspx.cs" Inherits="TenantList" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="content">
        <style>
            @media (min-width: 920px) {
                .modalwidth {
                    width: 900px;
                    left: -90px;
                }
            }

            @media (max-width: 768px) {
                .modalwidth {
                    width: 100%;
                }
            }
        </style>
        <asp:HiddenField ID="hfjoiningid" runat="server" />
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Tenant List</h3>
                <br />
                <br />
                <div class="col-md-2">
                    <asp:CheckBox ID="cbleavingdate" AutoPostBack="true" OnCheckedChanged="cbleavingdate_CheckedChanged" Text="&nbsp;Leaving Date" runat="server" />
                </div>
                <div class="col-md-2">
                    <asp:CheckBox ID="cbnoticeperiod" runat="server" AutoPostBack="true" Text="&nbsp;Notice Period" />
                </div>
                <div class="col-md-2">
                    <asp:CheckBox ID="cblastpayment" runat="server" Text="&nbsp;Last Payment" AutoPostBack="true" OnCheckedChanged="cblastpayment_CheckedChanged" />
                </div>
                <div class="col-md-2">
                    <asp:CheckBox ID="cbbalanceamount" runat="server" Text="&nbsp;Balance Amount" AutoPostBack="true" OnCheckedChanged="cbbalanceamount_CheckedChanged" />
                </div>
                <div class="col-md-2">
                    <asp:CheckBox ID="cbroomtype" runat="server" Text="&nbsp;Room Type" OnCheckedChanged="cbroomtype_CheckedChanged" AutoPostBack="true" />
                </div>

            </div>
            <div class="col-md-12 table-responsive gridscroll">
                <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped" AutoGenerateColumns="False" AllowPaging="true" PageSize="10" PagerStyle-CssClass="pagination" OnPageIndexChanging="gvdata_PageIndexChanging">
                    <Columns>

                        <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tenant Name" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lblTenantName" runat="server" Text='<%# Eval("TenantName") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Property Name" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lblhostelname" runat="server" Text='<%# Eval("PropertyName") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Room No." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lblroomno" runat="server" Text='<%# Eval("RoomNo") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Phone No." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lblPhoneNo" runat="server" Text='<%# Eval("PhoneNo1") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Joining Date" Visible="false" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lblJoinDate" runat="server" Text='<%# Eval("JoinDate") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Security Deposit" Visible="false" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lblSecurityDeposit" runat="server" Text='<%# Eval("SecurityDeposit") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Total Rent" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lblTotalRent" runat="server" Text='<%# Eval("TotalRent") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Deposit Paid" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lblDepositPaid" runat="server" Text='<%# Eval("DepositPaid") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Room Type" Visible="false" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lblRoomType" runat="server" Text='<%# Eval("RoomType") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="End Date" Visible="false" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lblenddate" runat="server" Text='<%# Eval("EndDate") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Email ID" Visible="false" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lblEmailID" runat="server" Text='<%# Eval("EmailID") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Joining Date" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lbljoindate1" runat="server" Text='<%# Eval("JoinDate") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Balance Amount" Visible="false" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkbalancebtn" runat="server" OnClick="lnkbalancebtn_Click" CommandArgument='<%# Eval("NewJoiningID") %>' CommandName='<%# Eval("PhoneNo1") %>' Text='<%# Eval("BalanceAmount") %>'></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Payment Date" Visible="false" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lnklastpaymentbtn" runat="server" Text='<%# Eval("LastPaymentDate") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Edit" Visible="false" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <div style='<%# Eval("Bed").ToString()=="0"?"display:block": "display:none" %>'>
                                    <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="Inactive" CommandArgument='<%# Eval("NewJoiningID") %>' />
                                </div>
                                <div style='<%# Eval("Bed").ToString()=="1"?"display:block": "display:none" %>'>
                                    <asp:Button ID="Button1" runat="server" CssClass="btn btn-success" Text="Active"
                                        CommandArgument='<%# Eval("NewJoiningID") %>' />
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Vacate User" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <a href="Vacate.aspx?id=<%# Eval("NewJoiningID") %>" class="btn btn-primary" target="_blank">Vacate</a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Payment" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <a href="PaymentDetail.aspx?id=<%# Eval("NewJoiningID") %>" class="btn btn-success" target="_blank">Add/View</a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Accounts" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <a href="Passbook.aspx?id=<%# Eval("NewJoiningID") %>" class="btn btn-danger" target="_blank">View</a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Admission Form" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <a href="EnrollMentprint.aspx?id=<%# Eval("NewJoiningID") %>" class="btn btn-warning" target="_blank">Addmission</a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Police Verification" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <a href="PoliceVerification.aspx?id=<%# Eval("NewJoiningID") %>" class="btn btn-info" target="_blank">Police Verification</a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Security Detail" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <a href="SecurityDetail.aspx?id=<%# Eval("NewJoiningID") %>" class="btn btn-danger" target="_blank">Security Detail</a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <a href="Edit_TenantList.aspx?temp=<%# Eval("NewJoiningID") %>" class="btn btn-info" target="_blank">Edit</a>
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                    <PagerSettings Mode="NextPreviousFirstLast" FirstPageText="First" LastPageText="last" NextPageText="Next" PreviousPageText="Previous" />
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                </asp:GridView>
            </div>
        </div>
    </div>
    <style>
        .gridscroll {
            overflow-x: auto;
        }
    </style>
</asp:Content>

