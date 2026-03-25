<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="AdjustedPaymentReport.aspx.cs" Inherits="AdjustedPaymentReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Adjusted payment report</h3>
            </div>
            <div class="box-footer box-danger">
                        <div class="row">
                            <div class="col-md-3 text-center">
                                Hostel
                            </div>
                            <div class="col-md-9">
                                 <asp:DropDownList ID="ddlHostelID" runat="server" CssClass="form-control">
                                 </asp:DropDownList>
                            </div>
                        </div>
                          <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                                StartDate
                            </div>
                            <div class="col-md-9">
                                <asp:TextBox ID="txtStartDate" runat="server" onmouseover="getdate();" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                          <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                                End Date
                            </div>
                            <div class="col-md-9">
                                <asp:TextBox ID="txtEndDate" runat="server" onmouseover="getdate();" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                       </div>
                      

                        <div class="row">
                            <div class="col-md-12 col-md-offset-3">
                        
                                <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="btn btn-primary"
                                    OnClick="btnSubmit_Click" />
                               <%-- <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary"
                                    OnClick="btnUpdate_Click1" />--%>
                                <asp:Button ID="btnCAncel" runat="server" Text="Cancel" CssClass="btn btn-primary"
                                    OnClick="btnCAncel_Click" />
                            </div>
                        </div>
                    </div>

                    <div class="col-md-12 table-responsive">
                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped" OnRowCommand="gvdata_RowCommand"
                            AutoGenerateColumns="false" Height="160px">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Bed" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Bed" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="TenantName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Tenant Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="PhoneNo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Phone No" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />                       
          </Columns>
                        </asp:GridView>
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
</script>
</asp:Content>
