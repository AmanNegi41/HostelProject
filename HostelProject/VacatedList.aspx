<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="VacatedList.aspx.cs" Inherits="VacatedList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Vacated List</h3>
            </div>
            <div class="box-footer box-danger">
                        <div class="row">
                            <div class="col-md-3 text-center">
                                HostelID
                            </div>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlHostelID" runat="server" CssClass="form-control"></asp:DropDownList>
                            </div>
                        </div>
                          <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                                StartDate
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                          <br />

                 <div class="row">
                            <div class="col-md-3 text-center">
                                End Date
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                        <div class="row">
                            <div class="col-md-12 col-md-offset-3">
                                <asp:Button ID="btnSubmit" runat="server" Text="Show" CssClass="btn btn-primary"
                                    OnClick="btnSubmit_Click" />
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
                               <asp:BoundField DataField="joindate" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Joining Date" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="LeaseType" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Lease Type" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="TotalRent" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Agreed Rent" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="RentPaid" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="RentPaid" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="DepositPaid" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Deposit Paid" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="EndDate" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="End Date" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
     </div>
    
     <script type="text/javascript">
         $(document).ready(function () {
             $("#<%=txtStartDate.ClientID%>").datepicker({
                format: "dd/mm/yyyy"
            });
            $("#<%=txtEndDate.ClientID%>").datepicker({
                format: "dd/mm/yyyy"
            });
         });

         //function showmodal() {
         //    $('#myModal').modal('show');
         //}

    </script>

</asp:Content>

