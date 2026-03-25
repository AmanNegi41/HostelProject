<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Roomrate.aspx.cs" Inherits="Roomrate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">RoomRate</h4>
                    </div>
                    <div class="modal-body">
                                               
                        <div class="row">
                            <div class="col-md-4 text-right">
                             Select Hostel:
                            </div>
                            <div class="col-md-4">
                                <asp:DropDownList ID="ddlproperty" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <br />
                         <div class="row">
                            <div class="col-md-4 text-right">
                                ROOM TYPE:
                            </div>
                            <div class="col-md-4">
                                <asp:DropDownList ID="ddlroomtype" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-4 text-right">
                                Price With Food:
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtpricewithfood" runat="server" class="form-control" placeholder="Price With Food"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-4 text-right">
                                Price Without Food:
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtpricewithoutfood" runat="server" class="form-control" placeholder="Price Without Food"></asp:TextBox>
                            </div>
                        </div>
                    </div>


                    <%--  <br />--%>
                    <%-- <div class="row">--%>
                    <div class="modal-footer" style="background-color: antiquewhite">
                        <%-- <div class="col-md-offset-2 col-md-1">--%>
                        <asp:Button ID="btnsubmit" runat="server" class="btn btn-info btn-rounded" Text="Submit" OnClick="btnsubmit_Click" />
                        <%--  </div>--%>
                        <%--  <div class="col-md-1">
                        <asp:Button ID="btncancel" runat="server" class="btn btn-danger btn-rounded" Text="Cancel" />
                    </div>--%>
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                    </div>
                </div>
            </div>
        </div>
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Hostel</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">RoomRate</button>
                    </div>
                </div>
            </div>


            <div class="box-footer box-danger">
                <div class="row">

                    <div class="col-md-12 table-responsive">
                        <br />
                        <asp:GridView ID="gvsale" runat="server" CssClass="table table-hover" HeaderStyle-BackColor="black" HeaderStyle-ForeColor="White" AutoGenerateColumns="false">
                            <Columns>
                                <asp:TemplateField HeaderStyle-Width="30px" HeaderText="S.NO">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                    <HeaderStyle Width="30px"></HeaderStyle>
                                </asp:TemplateField>
                                                             
                                <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Property Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpropertyname" runat="server" Text='<%# Eval("HostelName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="70px"></HeaderStyle>
                                </asp:TemplateField>
                                   <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Room Type">
                                    <ItemTemplate>
                                        <asp:Label ID="lblroomname" runat="server" Text='<%# Eval("RoomName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="60px"></HeaderStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Price With Food">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPriceWithFood" runat="server" Text='<%# Eval("PriceWithFood") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="70px"></HeaderStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Price Without Food">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPriceWithoutFood" runat="server" Text='<%# Eval("PriceWithoutFood") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="70px"></HeaderStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Edit">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkedit" CssClass="btn btn-primary" CommandArgument='<%# Eval("RoomRateID") %>' OnClick="lnksale_Click" runat="server">Edit</asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle Width="60px"></HeaderStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Delete">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkdelete" CssClass="btn btn-success" CommandArgument='<%# Eval("RoomRateID") %>' OnClick="lnkdelete_Click" runat="server">Delete</asp:LinkButton>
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
    <%-- </div>--%>

    <script>
        function showmodal() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>

