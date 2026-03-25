<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="BookingAndLegder.aspx.cs" Inherits="BookingAndLegder" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Booking And Legder</h3>
            </div>
            <div class="box-footer box-danger">
                        <div class="row">
                            <div class="col-md-3 text-center">
                                AccountID
                            </div>
                            <div class="col-md-9">
                                <asp:DropDownList ID="ddlAccountID" runat="server" CssClass="form-control">

                                </asp:DropDownList>
                            </div>
                        </div>
                          <br />

                
                        <div class="row">
                            <div class="col-md-3 text-center">
                                VenderName
                            </div>
                            <div class="col-md-9">
                                    <asp:DropDownList ID="ddlVenderName" runat="server" CssClass="form-control">

                                </asp:DropDownList>
                            </div>
                        </div>
                          <br />

                        <div class="row">
                            <div class="col-md-3 text-center">
                                NumberOfStaff
                            </div>
                            <div class="col-md-9">
                                    <asp:DropDownList ID="ddlNumberOfStaff" runat="server" CssClass="form-control">

                                </asp:DropDownList>
                            </div>
                        </div>
                <br />
                      <div class="row">
                            <div class="col-md-3 text-center">
                                Utilities Bills
                            </div>
                            <div class="col-md-9">
                                    <asp:DropDownList ID="ddlUtilitiesBills" runat="server" CssClass="form-control">

                                </asp:DropDownList>
                            </div>
                        </div>
                      </div>

                        <div class="row">
                            <div class="col-md-12 col-md-offset-3">
                                <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="btn btn-primary"
                                    OnClick="btnSubmit_Click"/>
                               
                                 <asp:Button ID="btnCAncel" runat="server" Text="Cancel" CssClass="btn btn-primary"
                                    OnClick="btnCAncel_Click" />
                        </div>
                    </div>
                 </div>
           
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
                                <asp:BoundField DataField="AccountID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="AccountID" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="VendorName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Vendor Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="NumberOfStaff" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="NumberOfStaff" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                 <asp:BoundField DataField="BillAndRecharge" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="BillAndRecharge" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <%--<asp:BoundField DataField="RentPaid" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Rent Paid" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="AgreedRent" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Agreed Rent" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                  --%>
                                <%--<asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT"
                                            CommandArgument='<%# Eval("VacatedListID") %>' />
                                        <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger" 
                                            OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("VacatedListID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
         </div>
      </div>
         <%--<script type="text/javascript">
             $(document).ready(function () {
                 $("#<%=txtStartDate.ClientID%>").datepicker({
                 format: "dd/mm/yyyy"
             });
             $("#<%=txtEndDate.ClientID%>").datepicker({
                 format: "dd/mm/yyyy"
             });
             });

       
    </script>--%>
</asp:Content>

