<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Vender1.aspx.cs" Inherits="Vender1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <div class="content">
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">Vender1</h4>
                    </div>
                    <div class="modal-body">
                           <div class="row">
                            <div class="col-md-3 text-center">
                                VendorName
                            </div>
                            <div class="col-md-9">
                                <asp:TextBox ID="txtVendorName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                          <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                                Category
                            </div>
                            <div class="col-md-9">
                                 <asp:DropDownList ID="ddlCategry" runat="server" CssClass="form-control">
                                   <asp:ListItem Text="General" Value="1"></asp:ListItem>
                                      <asp:ListItem Text="OBC" Value="2"></asp:ListItem>
                                      <asp:ListItem Text="SC/ST" Value="3"></asp:ListItem>
                                 </asp:DropDownList>
                            </div>
                        </div>
                          <br />

                
                        <div class="row">
                            <div class="col-md-3 text-center">
                               ContactName
                            </div>
                            <div class="col-md-9">
                                <asp:TextBox ID="txtContactName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                          <br />

                        <div class="row">
                            <div class="col-md-3 text-center">
                                MobileNumber
                            </div>
                            <div class="col-md-9">
                                <asp:TextBox ID="txtMobileNumber" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        </div>
                        <%--<div class="row">
                            <div class="col-md-12 col-md-offset-3">--%>
                           <div class="modal-footer" style="background-color: antiquewhite">
                                <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="btn btn-primary"
                                    OnClick="btnSubmit_Click" />
                               <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary"
                                    OnClick="btnUpdate_Click" />
                         
                               <%-- <asp:Button ID="btnCAncel" runat="server" Text="Cancel" CssClass="btn btn-primary"
                                    OnClick="btnCAncel_Click" />--%>
                                 <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                                </div>
                            </div>
                        </div>
                    </div>
         
            <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Vendor</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Vendor</button>
                    </div>
                </div>
            </div>

                  <div class="box-footer box-danger">
                <div class="row">

                    <div class="col-md-12 table-responsive">
                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped" AutoGenerateColumns="false">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="VendorName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Vendor Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Categry" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Categry" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="ContactName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Contact Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="MobileNumber" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Mobile Number" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                  
                                <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT"  OnClick="btnEdit_Click"
                                            CommandArgument='<%# Eval("VendorID") %>' />
                                        <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger"  OnClick="btnDel_Click"
                                            OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("VendorID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
         </div>
      </div>
    
        <script>
            function showmodal() {
                $('#myModal').modal('show');
            }
    </script> 

</asp:Content>

