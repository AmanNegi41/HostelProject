<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="VerifyMembers.aspx.cs" Inherits="VerifyMembers" %>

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
                  Name
                    </div>
                    <div class="col-md-4">
                      <asp:TextBox ID="txtname" runat="server" class="form-control"></asp:TextBox>
                     </div>
                </div>
                <br />
                 <div class="row">
                    <div class="col-md-4 text-center">
                       Number:
                    </div>
                    <div class="col-md-4">
                        <asp:TextBox ID="txtnumber" runat="server" class="form-control"></asp:TextBox>
                    </div>
                </div>
             </div>
                    <div class="modal-footer" style="background-color: antiquewhite">
                        <asp:Button ID="btnsubmit" runat="server" OnClick="btnsubmit_Click" class="btn btn-info btn-rounded" Text="Submit" />
                    
                         <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                      </div>
                </div>
             </div>
          </div>
               
                   <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Add Members</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Add Members</button>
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
                                <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lbldiscounttype" runat="server" Text='<%# Eval("Name") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="70px"></HeaderStyle>
                                    </asp:TemplateField>
                                       <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Number">
                                        <ItemTemplate>
                                            <asp:Label ID="lbldiscount" runat="server" Text='<%# Eval("Number") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="70px"></HeaderStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Edit">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkedit" CssClass="btn btn-primary" CommandArgument='<%# Eval("ID") %>' OnClick="lnksale_Click" runat="server">Edit</asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle Width="60px"></HeaderStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Delete">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkdelete" CssClass="btn btn-success" CommandArgument='<%# Eval("ID") %>' OnClick="lnkdelete_Click" runat="server">Delete</asp:LinkButton>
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

