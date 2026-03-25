<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="ShowTenantSecurity.aspx.cs" Inherits="ShowTenantSecurity" %>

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
        <h4 class="modal-title">Security Details List</h4>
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
                    <asp:BoundField DataField="PropertyName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Property" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                    <asp:BoundField DataField="TotalDeposit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Monthly Deposit" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                  <asp:BoundField DataField="Depositpaid" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Deposit Paid" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />                   
                  <asp:BoundField DataField="Balance" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Balance" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />                                  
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
           </div>
    </div>
     <script type="text/javascript">
         function gotoprint() {
             window.print();
         }
    </script>
</asp:Content>

