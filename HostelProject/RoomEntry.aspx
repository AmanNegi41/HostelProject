<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="RoomEntry.aspx.cs" Inherits="CategoryMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <style>
            @media (min-width: 920px) {
                .modalwidth {
                    width: 900px;
                    left: -90px;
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
                        <h4 class="modal-title">Room Entry</h4>
                    </div>
                    <div class="modal-body">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="row">
                                    <div class="col-md-3 text-center">
                                        Select Hostel:
                                    </div>
                                    <div class="col-md-3">
                                        <asp:DropDownList ID="ddlhostel" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlroomtype_SelectedIndexChanged" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-2 text-center">
                                        Room Type:
                                    </div>
                                    <div class="col-md-3">
                                        <asp:DropDownList ID="ddlroomtype" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlroomtype_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <br />
                                <div class="row">
                                    <div class="col-md-3 text-center">
                                        Room No:
                                    </div>
                                    <div class="col-md-3">
                                        <asp:TextBox ID="txtroomno" runat="server" class="form-control" placeholder="Enter room Number"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2 text-center">
                                        Amenities:
                                    </div>
                                    <div class="col-md-3">
                                        <asp:TextBox ID="txtamenities" runat="server" class="form-control" placeholder="Enter room Amenities"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-3 text-center">
                                        Price With Food:
                                    </div>
                                    <div class="col-md-3">
                                        <asp:TextBox ID="txtfoodprice" runat="server" class="form-control" placeholder="Price With Food"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2 text-center">
                                        Price Without Food:
                                    </div>
                                    <div class="col-md-3">
                                        <asp:TextBox ID="txtpricewtfood" runat="server" class="form-control" placeholder="Price Without Food"></asp:TextBox>
                                    </div>
                                </div>
                                </div>
                      
                      
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlroomtype" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlhostel" EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>


                        <%-- <br />
                <div class="row">
                    <div class="col-md-offset-2 col-md-2">--%>
                        <div class="modal-footer" style="background-color: antiquewhite">
                            <asp:Button ID="btnsubmit" runat="server" OnClick="btnsubmit_Click" class="btn btn-info btn-rounded" Text="Submit" />

                            <%--  <div class="col-md-offset-2 col-md-2">
                        <asp:Button ID="btncancel" runat="server" class="btn btn-info btn-rounded" Text="Cancel" />
                    </div>--%>
                            <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                        </div>
                    </div>
                </div>
            </div>
            <div class="box box-primary">
                <div class="box-header">
                    <h3 class="box-title">Room Entry</h3>
                </div>
                <div class="box-body">
                    <div class="row">
                        <div class="col-md-2">
                            <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Room Entry</button>
                        </div>
                    </div>
                </div>
            </div>
            <div class="box-footer box-danger">
                <div class="row">
                    <div class="col-xs-12 table-responsive">
                        <div class="table-responsive">
                            <asp:GridView ID="gvsale" runat="server" CssClass="table table-hover" HeaderStyle-BackColor="black" HeaderStyle-ForeColor="White" AutoGenerateColumns="false" PagerStyle-CssClass="pagination" AllowPaging="True">
                                <Columns>
                                    <asp:TemplateField HeaderStyle-Width="30px" HeaderText="S.NO">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex+1 %>
                                        </ItemTemplate>
                                        <HeaderStyle Width="30px"></HeaderStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Hostal Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblhostelid" runat="server" Text='<%# Eval("HostelName") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="60px"></HeaderStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Room Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblroomtype" runat="server" Text='<%# Eval("RoomName") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="70px"></HeaderStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Room No.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblroomno" runat="server" Text='<%# Eval("RoomNo") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="70px"></HeaderStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Amenities">
                                        <ItemTemplate>
                                            <asp:Label ID="lblamenities" runat="server" Text='<%# Eval("Amenities") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="70px"></HeaderStyle>
                                    </asp:TemplateField>


                                    <%--                                       <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Price With Food">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPriceWithFood" runat="server" Text='<%# Eval("Price With Food") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="70px"></HeaderStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Price Without Food">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPriceWithoutFood:" runat="server" Text='<%# Eval("Price Without Food") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="70px"></HeaderStyle>
                                    </asp:TemplateField>--%>


                                    <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Edit">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnksale" CssClass="btn btn-primary" CommandArgument='<%# Eval("RoomID") %>' OnClick="lnksale_Click" runat="server">Edit</asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle Width="60px"></HeaderStyle>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Delete">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkdelete" CssClass="btn btn-success" CommandArgument='<%# Eval("RoomID") %>' OnClick="lnkdelete_Click" runat="server">Delete</asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle Width="60px"></HeaderStyle>
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle BackColor="Black" ForeColor="White"></HeaderStyle>
                                <PagerSettings Mode="NextPreviousFirstLast" NextPageText="Next&amp;nbsp;&amp;nbsp;" PreviousPageText="&amp;nbsp;&amp;nbsp;Previous" FirstPageText="First" LastPageText="Last" />
                                <PagerStyle BackColor="#CCCCCC" />
                                <RowStyle CssClass="grid"></RowStyle>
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

