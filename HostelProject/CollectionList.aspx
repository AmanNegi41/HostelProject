<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="CollectionList.aspx.cs" Inherits="CollectionList" %>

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
        <h4 class="modal-title">Collection List</h4>
        <br />
        <div class="row no-print">
            <div class="col-md-1">
                Property
            </div>
            <div class="col-md-2">
                <asp:DropDownList ID="ddlHostelID" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlHostelID_SelectedIndexChanged">
                </asp:DropDownList>
            </div>
         
            <div class="col-md-2">
                <asp:CheckBox ID="cbsecurity" OnCheckedChanged="cbsecurity_CheckedChanged" AutoPostBack="true" Text="&nbsp;Security Deposit" runat="server"  />
            </div>

            <div class="col-md-2">
                <asp:CheckBox ID="cbjoindate" runat="server" AutoPostBack="true" Text="&nbsp;Joining Date" OnCheckedChanged="cbjoindate_CheckedChanged"  />
            </div>
            <div class="col-md-2">
                <asp:CheckBox ID="cbemail" runat="server" Text="&nbsp;Email" AutoPostBack="true" OnCheckedChanged="cbemail_CheckedChanged" />
            </div>
            <div class="col-md-2">
                <asp:Button ID="btnemail" CssClass="btn btn-danger" runat="server" Text="Send to Email" OnClick="btnemail_Click" />
            </div>
        </div>
        <br />
        <div class="col-md-12 table-responsive gridscroll">
            <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped" AutoGenerateColumns="False" AllowPaging="true" PageSize="10" OnPageIndexChanging="gvdata_PageIndexChanging" PagerStyle-CssClass="pagination">
                <Columns>
                    <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                        <ItemTemplate>
                            <%#Container.DataItemIndex+1 %>
                            <asp:HiddenField ID="hvbillNumber" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Tenant Name" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                        <ItemTemplate>
                            <asp:Label ID="lblTenantName" runat="server" Text='<%# Eval("TenantName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Phone No." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                        <ItemTemplate>
                            <asp:Label ID="lblPhoneNo" runat="server" Text='<%# Eval("PhoneNo1") %>'></asp:Label>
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
                    <asp:TemplateField HeaderText="Billing Cycle" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                        <ItemTemplate>
                            <asp:Label ID="lblBillingCycle" runat="server" Text='<%# Eval("BillingCycle") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Rent" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                        <ItemTemplate>
                            <asp:Label ID="lblRent" runat="server" Text='<%# Eval("Rent") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Total Rent" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                        <ItemTemplate>
                            <asp:Label ID="lblTotalRent" runat="server" Text='<%# Eval("TotalRent") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Rent Paid" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                        <ItemTemplate>
                            <asp:Label ID="lblRentPaid" runat="server" Text='<%# Eval("RentPaid") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Security Deposit" Visible="false" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                        <ItemTemplate>
                            <asp:Label ID="lblSecurityDeposit" runat="server" Text='<%# Eval("SecurityDeposit") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Email ID" Visible="false" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                        <ItemTemplate>
                            <asp:Label ID="lblEmailID" runat="server" Text='<%# Eval("EmailID") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Joining Date" Visible="false" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                        <ItemTemplate>
                            <asp:Label ID="lblJoinDate" runat="server" Text='<%# Eval("JoinDate") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <PagerSettings Mode="NextPreviousFirstLast" FirstPageText="First" LastPageText="last" NextPageText="Next" PreviousPageText="Previous" />
                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
            </asp:GridView>
        </div>
        <div class="row no-print">
            <div class="col-md-4">
            </div>
            <div class="col-md-3">
                <input class="btn btn-primary btn-sm" onclick="gotoprint();" type="button" value="Print" style="font-size: large" /><br />
            </div>
            <div class="col-md-4">
                <asp:Button ID="btnexport" CssClass="btn btn-danger" runat="server" Text="Export To Excel" OnClick="btnexport_Click" />
            </div>
        </div>
    </div>
    <style>
        .gridscroll {
            overflow-x: auto;
        }
    </style>
    <script type="text/javascript">
        function gotoprint() {
            window.print();
        }
    </script>

</asp:Content>

