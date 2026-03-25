<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="AddonService.aspx.cs" Inherits="AddonService" %>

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
                        <h4 class="modal-title">ADD ON SERVICE</h4>
                    </div>
                    <%-- <div class="box-footer box-danger">--%>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                        <ContentTemplate>
                            <%--<div class="row">
                    <div class="col-md-2 text-center">--%>
                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-md-3 text-center">
                                        Service Name:
                                    </div>
                                    <div class="col-md-3">
                                        <asp:TextBox ID="txtservicename" runat="server" class="form-control" placeholder="Enter Service Name"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2 text-center">
                                        Type:
                                    </div>
                                    <div class="col-md-3">
                                        <asp:DropDownList ID="ddlservicetype" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlservicetype_SelectedIndexChanged" CssClass="form-control">
                                            <asp:ListItem Value="1">Electricity</asp:ListItem>
                                            <asp:ListItem Value="2">Other</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-3 text-center">
                                        <asp:Label ID="lblprice" runat="server" Text="Price:"></asp:Label>
                                    </div>
                                    <div class="col-md-3">
                                        <asp:TextBox ID="txtprice" runat="server" class="form-control" placeholder="Enter Price"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2 text-center">
                                        Hostel Name:
                                    </div>
                                    <div class="col-md-3">
                                        <asp:DropDownList ID="ddlhostalName" runat="server" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlservicetype" EventName="SelectedIndexChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                    <%-- <br />         
                <div class="row">
                    <div class="col-md-offset-2 col-md-2">--%>
                    <div class="modal-footer" style="background-color: antiquewhite">
                        <asp:Button ID="btnsubmit" runat="server" OnClick="btnsubmit_Click" class="btn btn-info btn-rounded" Text="Submit" />

                        <%-- <div class="col-md-offset-2 col-md-2">
                        <asp:Button ID="btncancel" runat="server"  class="btn btn-info btn-rounded" Text="Cancel" />
                    </div>--%>
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                    </div>
                </div>
            </div>
        </div>

        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Add on service</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Add on service</button>
                    </div>
                </div>
            </div>
        </div>


        <div class="box-footer box-danger">
            <div class="row">
                <div class="col-md-12 table-responsive">
                    <br />
                    <div class="table-responsive">
                        <asp:GridView ID="gvsale" runat="server" CssClass="table table-hover" HeaderStyle-BackColor="black" HeaderStyle-ForeColor="White" AutoGenerateColumns="false">
                            <Columns>
                                <asp:TemplateField HeaderStyle-Width="30px" HeaderText="S.NO">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                    <HeaderStyle Width="30px"></HeaderStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderStyle-Width="60px" HeaderText="HostalID">
                                    <ItemTemplate>
                                        <asp:Label ID="lblhostelid" runat="server" Text='<%# Eval("HostelID") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="60px"></HeaderStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Service Type">
                                    <ItemTemplate>
                                        <asp:Label ID="lblservicetype" runat="server" Text='<%# Eval("ServiceType") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="70px"></HeaderStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Service Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblservicename" runat="server" Text='<%# Eval("ServiceName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="70px"></HeaderStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderStyle-Width="70px" HeaderText="Price">
                                    <ItemTemplate>
                                        <asp:Label ID="lblprice" runat="server" Text='<%# Eval("Price") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="70px"></HeaderStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Edit">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnksale" CssClass="btn btn-primary" CommandArgument='<%# Eval("AddonServiceID") %>' OnClick="lnksale_Click" runat="server">Edit</asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle Width="60px"></HeaderStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderStyle-Width="60px" HeaderText="Delete">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkdelete" CssClass="btn btn-success" CommandArgument='<%# Eval("AddonServiceID") %>' OnClick="lnkdelete_Click" runat="server">Delete</asp:LinkButton>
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

