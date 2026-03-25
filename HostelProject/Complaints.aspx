<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Complaints.aspx.cs" Inherits="Complaints" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="content">
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">Complaints</h4>
                    </div>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-md-2 text-center">
                                        Property 
                                    </div>
                                    <div class="col-md-10">
                                        <asp:DropDownList ID="ddlHostelID" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlHostelID_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-2 text-center">
                                        Room
                                    </div>
                                    <div class="col-md-10">
                                        <asp:DropDownList ID="ddlRoomNo" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlRoomNo_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-2 text-center">
                                        Name
                                    </div>
                                    <div class="col-md-10">
                                        <asp:DropDownList ID="ddlName" runat="server" CssClass="form-control" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-2 text-center">
                                        Complaints:
                                    </div>
                                    <div class="col-md-10">
                                        <asp:TextBox ID="txtComplaints" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-2 text-center">
                                        Subject:
                                    </div>
                                    <div class="col-md-10">
                                        <asp:TextBox ID="txtSubject" runat="server" class="form-control"></asp:TextBox>
                                    </div>
                                </div>


                                <br />
                                <div class="row">
                                    <div class="col-md-2 text-center">
                                        Priority:
                                    </div>
                                    <div class="col-md-10">
                                        <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="1">High</asp:ListItem>
                                            <asp:ListItem Value="2">lower</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <br />

                                <br />
                                <div class="row">
                                    <div class="col-md-2 text-center">
                                        Date:
                                    </div>
                                    <div class="col-md-10">
                                        <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" onmouseover="getdate();"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                        </ContentTemplate>
                        <Triggers>
                            <%-- <asp:AsyncPostBackTrigger ControlID="ddlservicetype" EventName="SelectedIndexChanged" />--%>
                        </Triggers>
                    </asp:UpdatePanel>
                    <%--<div class="row">
                    <div class="col-md-offset-3 col-md-1">--%>
                    <div class="modal-footer" style="background-color: antiquewhite">
                        <asp:Button ID="btnsubmit" runat="server" OnClick="btnsubmit_Click" class="btn btn-info btn-rounded" Text="save" />

                        <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary"
                            OnClick="btnUpdate_Click" />
                        <%--  <div class="col-md-1">
                        <asp:Button ID="btncancel" runat="server" class="btn btn-danger btn-rounded" Text="Cancel" OnClick="btncancel_Click" />
                    </div>--%>
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                    </div>
                </div>
            </div>
        </div>

        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Complaints</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Complaints</button>
                    </div>
                </div>
            </div>
            <div class="box-footer box-danger">
                <div class="row" style="overflow-x: auto">

                    <div class="col-md-12 table-responsive">

                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-hover"
                            AutoGenerateColumns="false" Height="160px">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="PropertyName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Property" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="RoomNo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Room No" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="TenantName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Complaints" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Complaints" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Subject" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Subject" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Priority" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Priority" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Date" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Complaints Date" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT" CausesValidation="false" OnClick="btnEdit_Click1"
                                            CommandArgument='<%# Eval("ComplaintsID") %>' />
                                        <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDel_Click1"
                                            OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("ComplaintsID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        function getdate() {
            var date = new Date();
            date.setDate(date.getDate());
            $("#<%=txtDate.ClientID%>").datepicker({
                startDate: date,
                todayHighlight: true,
                format: "dd/mm/yyyy"
            });
        }
    </script>
    <script>
        function showmodal() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>

