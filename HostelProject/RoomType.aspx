<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="RoomType.aspx.cs" Inherits="RoomType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">Room Entry</h4>
                    </div>
                    <div class="modal-body">
                        <div class="row">
                            <div class="col-md-3 text-center">
                                Select Property:
                            </div>
                            <div class="col-md-5">
                                <asp:DropDownList ID="ddlhostel" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <br />                     
                        <div class="row">
                            <div class="col-md-3 text-center">
                                Room No:
                            </div>
                            <div class="col-md-5">
                                <asp:TextBox ID="txtroomNo" runat="server" class="form-control" placeholder="Room No"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                                Bed Count:
                            </div>
                            <div class="col-md-5">
                                <asp:TextBox ID="txtbedcount" runat="server" class="form-control" placeholder="Bed Count"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                           <div class="row">
                            <div class="col-md-3 text-center">
                                Room Type:
                            </div>
                            <div class="col-md-5">
                                <asp:DropDownList ID="ddlRoomType" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">--Select RoomType--</asp:ListItem>
                                    <asp:ListItem Value="1">AC</asp:ListItem>
                                    <asp:ListItem Value="2">Non AC</asp:ListItem>
                                    <asp:ListItem Value="2">Both</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                                Price With Food:
                            </div>
                            <div class="col-md-5">
                                <asp:TextBox ID="txtpricewithfood" runat="server" class="form-control" placeholder="Price With Food"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                                Price Without Food:
                            </div>
                            <div class="col-md-5">
                                <asp:TextBox ID="txtpricewithoutfood" runat="server" class="form-control" placeholder="Price Without Food"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                                Description:
                            </div>
                            <div class="col-md-5">
                                <asp:TextBox ID="txtdescription" runat="server" class="form-control" placeholder="Description"></asp:TextBox>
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
                <h3 class="box-title">Property</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Room Entry</button>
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
                                    <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Property Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblhostelname" runat="server" Text='<%# Eval("PropertyName") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="60px"></HeaderStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Room Type">
                                        <ItemTemplate>
                                            <asp:Label ID="lblroomname" runat="server" Text='<%# Eval("RoomTypeName") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="60px"></HeaderStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Room No.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblRoomNo" runat="server" Text='<%# Eval("RoomNo") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="70px"></HeaderStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Bed">
                                        <ItemTemplate>
                                            <asp:Label ID="lblbedcount" runat="server" Text='<%# Eval("Bed") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="70px"></HeaderStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Price With Food">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPricewithfood" runat="server" Text='<%# Eval("Pricewithfood") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="70px"></HeaderStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Price Without Food">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPricewithoutfood" runat="server" Text='<%# Eval("Pricewithoutfood") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="70px"></HeaderStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Description">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="70px"></HeaderStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Edit">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnksale" CssClass="btn btn-primary" CommandArgument='<%# Eval("RoomID") %>' OnClick="lnksale_Click" runat="server">Edit</asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle Width="60px"></HeaderStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Delete">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkdelete" CssClass="btn btn-danger" CommandArgument='<%# Eval("RoomID") %>' OnClick="lnkdelete_Click" runat="server">Delete</asp:LinkButton>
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
        <script>
            function showmodal() {
                $('#myModal').modal('show');
            }
        </script>
</asp:Content>

