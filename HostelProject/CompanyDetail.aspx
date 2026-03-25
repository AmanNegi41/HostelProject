<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="CompanyDetail.aspx.cs" Inherits="CompanyDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <div class="content">
              <style>
        @media (min-width: 920px) {
            .modalwidth {
                width: 900px;
                left:-90px;
            }
        }
           @media (max-width: 768px) {
            .modalwidth {
                width: 100%;
            }
        }
    </style>
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content modalwidth">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">Company</h4>
                    </div>
                        <div class="modal-body">
                        <div class="row">
                            <div class="col-md-3 text-center">
                                Company Name*
                            </div>
                            <div class="col-md-3">
                                <asp:HiddenField ID="HDNID" runat="server" />
                                <asp:TextBox ID="txtcompanyName" runat="server" CssClass="form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtcompanyName" runat="server" Display="Dynamic" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-2 text-center">
                                Contact Name
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtContactName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                                State
                            </div>
                            <div class="col-md-3">
                                 <asp:DropDownList ID="ddlStateID" runat="server" CssClass="form-control">
                                     <asp:ListItem Value="1">up</asp:ListItem>
                                       <asp:ListItem Value="2">delhi</asp:ListItem>
                                       <asp:ListItem Value="3">bihar</asp:ListItem>
                                       <asp:ListItem Value="4">mp</asp:ListItem>
                                 </asp:DropDownList>
                            </div>
                            <div class="col-md-2 text-center">
                                Address
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                            <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                                Email
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtEmailID" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                       
                            <div class="col-md-2 text-center">
                                Contact No
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtContactNo" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                            <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                                City
                            </div>
                            <div class="col-md-3">
                               <asp:DropDownList ID="ddlCityID" runat="server" CssClass="form-control">
                                     <asp:ListItem Value="1">ballia</asp:ListItem>
                                     <asp:ListItem Value="2">farukhabad</asp:ListItem>
                                     <asp:ListItem Value="3">elhabad</asp:ListItem>
                                     <asp:ListItem Value="4">lucknow</asp:ListItem>
                               </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                   
                             <div class="modal-footer" style="background-color: antiquewhite">
                            <div class="col-md-offset-3">
                                <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="btn btn-primary"
                                    OnClick="btnSubmit_Click" />
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary"
                                    OnClick="btnUpdate_Click1" />
                             <%--   <asp:Button ID="btnCAncel" runat="server" Text="Cancel" CssClass="btn btn-primary"
                                    OnClick="btnCAncel_Click" />--%>
                                <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                            </div>
                          </div>
                       </div>
            </div> </div></div>
               
                      <div class="box box-primary">
                       <div class="box-header">
                       <h3 class="box-title">Company</h3>
                </div>
              <div class="box-body">
                    <div class="row">
                        <div class="col-md-2">
                            <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Company</button>
                        </div>
                  </div>
            </div>
                <div class="box-footer box-danger">
                     <div class="row">
                </div>
                    <div class="col-md-12 table-responsive">
                        <br />
                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-hover"  OnRowCommand="gvdata_RowCommand"
                            AutoGenerateColumns="false" Height="160px">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="CompanyName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Company Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="ContactName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Contact Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="StateID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="State" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Address" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Address" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="EmailID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Email ID" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="ContactNo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Mobile No." HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="CityID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="City" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT" CausesValidation="false"  OnClick="btnEdit_Click1"
                                            CommandArgument='<%# Eval("CompanyID") %>' />
                                        <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDel_Click"
                                            OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("CompanyID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
               </div>
        </div>
    </div>

          <script>
              function showmodal() {
                  $('#myModal').modal('show');
              }
    </script>
                 
</asp:Content>

