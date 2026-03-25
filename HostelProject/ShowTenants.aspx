<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="ShowTenants.aspx.cs" Inherits="ShowTenants" %>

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

            .hidecolumn {
                display: none;
            }

            .showcolumn {
                display: block;
            }
        </style>
        <h4 class="modal-title">Joining List</h4>
         <br />
        <div class="col-md-12 table-responsive gridscroll">
            <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped" AutoGenerateColumns="False" AllowPaging="true" PageSize="8" PagerStyle-CssClass="pagination">
                <Columns>
                    <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                        <ItemTemplate>
                            <%#Container.DataItemIndex+1 %>
                            <asp:HiddenField ID="hvbillNumber" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="TenantName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="TenantName" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                    <asp:BoundField DataField="PhoneNo1" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Phone No" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                    <asp:BoundField DataField="Gender" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Gender" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                    <asp:BoundField DataField="EmailID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="EmailID" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                    <asp:BoundField DataField="PropertyName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Property" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                    <asp:BoundField DataField="RoomType" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Room Type" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                    <asp:BoundField DataField="Rent" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Rent" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                    <asp:BoundField DataField="SecurityDeposit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Security Deposit" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                    <asp:BoundField DataField="TotalRent" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Total Rent" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                    <asp:BoundField DataField="RentBillNumber" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Invoice Number" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                    <asp:BoundField DataField="JoinDate" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Joining Date" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                    <asp:BoundField DataField="LeaseType"  HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Lease Type" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                </Columns>
                <PagerSettings Mode="NextPreviousFirstLast" FirstPageText="First" LastPageText="last" NextPageText="Next" PreviousPageText="Previous" />
                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
            </asp:GridView>
        </div>
    </div>
     <script type="text/javascript">
         function gotoprint() {
             window.print();
         }
    </script>
</asp:Content>

