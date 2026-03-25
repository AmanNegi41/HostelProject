<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Discount.aspx.cs" Inherits="Discount" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">ADD DISCOUNT</h4>
                    </div>
                    <div class="modal-body">
                       <%-- <div class="col-md-12">--%>
                <div class="row">
                    <div class="col-md-4 text-center">
                       Select Discount Type:
                    </div>
                    <div class="col-md-4">
                        <asp:RadioButton ID="rbpercentage" GroupName="a" CssClass="form-control" runat="server" Text="&nbsp;Percentage" />
                    </div>
                      <div class="col-md-2">
                        <asp:RadioButton ID="rbamount" runat="server" GroupName="a" CssClass="form-control" Text="&nbsp;Amount" />
                    </div>
                </div>
                <br />
                 <div class="row">
                    <div class="col-md-4 text-center">
                       Discount:
                    </div>
                    <div class="col-md-4">
                        <asp:TextBox ID="txtdiscount" runat="server" class="form-control"></asp:TextBox>
                    </div>
                </div>
             </div>
         
           
                <%--<div class="row">
                    <div class="col-md-offset-2 col-md-2">--%>
                    <div class="modal-footer" style="background-color: antiquewhite">
                        <asp:Button ID="btnsubmit" runat="server" OnClick="btnsubmit_Click" class="btn btn-info btn-rounded" Text="Submit" />
                    
                   <%-- <div class="col-md-2">
                        <asp:Button ID="btncancel" runat="server" class="btn btn-info btn-rounded" Text="Cancel" />
                    </div>--%>
                         <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                      </div>
                </div>
             </div>
          </div>
               
                   <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Add Discount</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Add Discount</button>
                    </div>
                </div>
            </div>
              <div class="box-footer box-danger">
                <div class="row">
              
                    <div class="col-xs-12 table-responsive">
                        <div class="table-responsive">
                            <asp:GridView ID="gvsale" runat="server" CssClass="table table-hover" HeaderStyle-BackColor="black" HeaderStyle-ForeColor="White" AutoGenerateColumns="false">
                                <Columns>
                                    <asp:TemplateField HeaderStyle-Width="30px" HeaderText="S.NO">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex+1 %>
                                        </ItemTemplate>
                                        <HeaderStyle Width="30px"></HeaderStyle>
                                    </asp:TemplateField>
                                <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Discount Type">
                                        <ItemTemplate>
                                            <asp:Label ID="lbldiscounttype" runat="server" Text='<%# Eval("DiscountType") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="70px"></HeaderStyle>
                                    </asp:TemplateField>
                                       <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Discount">
                                        <ItemTemplate>
                                            <asp:Label ID="lbldiscount" runat="server" Text='<%# Eval("Discount") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="70px"></HeaderStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Edit">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkedit" CssClass="btn btn-primary" CommandArgument='<%# Eval("DiscountID") %>' OnClick="lnksale_Click" runat="server">Edit</asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle Width="60px"></HeaderStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Delete">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkdelete" CssClass="btn btn-success" CommandArgument='<%# Eval("DiscountID") %>' OnClick="lnkdelete_Click" runat="server">Delete</asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle Width="60px"></HeaderStyle>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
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

