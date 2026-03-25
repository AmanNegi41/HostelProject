<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="ShowBedStatus.aspx.cs" Inherits="ShowBedStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <style>
            .occupiedStyle {
                color: red;
            }
            .unoccupiedStyle {
                color: limegreen;
            }
            .pendingoccupiedStyle {
                color: orange;
            }
        </style>
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Bed Status</h3>
            </div>
            <%--<div class="box-footer box-danger">--%>
            <div class="row">
                <div class="col-md-2 text-center">
                    Property
                </div>
                <div class="col-md-2">
                    <asp:DropDownList ID="ddlHostels" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlHostels_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>
                <div class="col-md-2 text-center">
                    Beds Status
                </div>
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlBedsStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlBedsStatus_SelectedIndexChanged" CssClass="form-control">
                        <asp:ListItem Value="0">--All Beds--</asp:ListItem>
                        <asp:ListItem Value="1">Booked</asp:ListItem>
                        <asp:ListItem Value="2">Occupied</asp:ListItem>
                        <asp:ListItem Value="3">Not-Occupied</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-2 text-center">
                    Room No.
                </div>
                <div class="col-md-2">
                    <asp:TextBox ID="txtroomno" runat="server" placeholder="Room No." CssClass="form-control"></asp:TextBox>
                </div>
            </div>
            <br />
            <div class="row">
                <div class="col-md-6 col-md-offset-2">
                    <asp:Button ID="btnSubmit" runat="server" Text="Search" CssClass="btn btn-primary"
                        OnClick="btnSubmit_Click" />
                </div>
                <div class="col-md-12 table-responsive">
                    <br />
                    <br />
                    <asp:Repeater ID="rptrmain" runat="server" OnItemDataBound="rptrmain_ItemDataBound">
                        <ItemTemplate>
                            <div class="col-md-6">
                                <div class="row" style="background-color: cornsilk">
                                    <div class="col-md-4">
                                        Room No.:
                                    <asp:Label ID="Label1" runat="server" Text='<%# Eval("RoomNo") %>'></asp:Label>
                                        <asp:HiddenField ID="hfroomtypeid" Value='<%# Eval("RoomID") %>' runat="server" />

                                    </div>
                                    <div class="pull-right">
                                        <asp:Label ID="Label2" runat="server" Text='<%# Eval("PropertyName") %>'></asp:Label>
                                        <asp:HiddenField ID="hfhostelid" Value='<%# Eval("HostelID") %>' runat="server" />
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <asp:Repeater ID="rptrsubmain" runat="server">
                                        <ItemTemplate>
                                            <div class="col-md-1">
                                                <i style='<%# Eval("Status").ToString()=="1"?"display:block": "display:none" %>' class="fa fa-bed fa-2x occupiedStyle"></i>
                                                <i style='<%# Eval("Status").ToString()=="2"?"display:block": "display:none" %>' class="fa fa-bed fa-2x unoccupiedStyle" ></i>
                                                <i style='<%# Eval("Status").ToString()=="0"?"display:block": "display:none" %>' class="fa fa-bed fa-2x pendingoccupiedStyle"></i>
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </div>
    <script defer src="https://use.fontawesome.com/releases/v5.0.7/js/all.js"></script>
</asp:Content>

