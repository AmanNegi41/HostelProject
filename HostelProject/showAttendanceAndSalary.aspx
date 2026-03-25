<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="showAttendanceAndSalary.aspx.cs" Inherits="showAttendanceAndSalary" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">Show Attendance And Salary</h4>
                    </div>
                    <div class="modal-body">
                        <div class="row">
                            <div class="col-md-2 text-center">
                                Select
                            </div>
                            <div class="col-md-4">
                                <asp:CheckBox ID="cbSelect" runat="server" OnCheckedChanged="cbSelect_CheckedChanged" AutoPostBack="true" />
                            </div>
                            <div class="col-md-2 text-center">
                                Month
                            </div>
                            <div class="col-md-4">
                                <asp:DropDownList ID="ddlMonth" runat="server" CssClass="form-control" OnTextChanged="ddlMonth_TextChanged">
                                    <asp:ListItem Value="0">Select Month</asp:ListItem>
                                    <asp:ListItem Value="1">January</asp:ListItem>
                                    <asp:ListItem Value="2">Febuary</asp:ListItem>
                                    <asp:ListItem Value="3">March</asp:ListItem>
                                    <asp:ListItem Value="4">April</asp:ListItem>
                                    <asp:ListItem Value="3">May</asp:ListItem>
                                    <asp:ListItem Value="4">June</asp:ListItem>
                                    <asp:ListItem Value="1">July</asp:ListItem>
                                    <asp:ListItem Value="2">August</asp:ListItem>
                                    <asp:ListItem Value="3">September</asp:ListItem>
                                    <asp:ListItem Value="4">October</asp:ListItem>
                                    <asp:ListItem Value="3">November</asp:ListItem>
                                    <asp:ListItem Value="4">December</asp:ListItem>

                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>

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
                <h3 class="box-title">Show Attendance And Salary</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Show Attendance And Salary</button>
                    </div>
                </div>
            </div>
            <div class="box-footer box-danger">
                <div class="row" style="overflow-x: auto">

                    <div class="col-md-12 table-responsive">


                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-hover" OnRowCommand="gvdata_RowCommand"
                            AutoGenerateColumns="false" Height="160px">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkSelect" runat="Server" Checked='<%# Eval("Select") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="Month" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Month" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Day" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Day" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />


                                <%--<asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT" CausesValidation="false"  OnClick="btnEdit_Click1"
                                            CommandArgument='<%# Eval("AttendanceID") %>' />
                                        <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDel_Click1"
                                            OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("AttendanceID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>--%>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <%--  <script type="text/javascript">
        $(document).ready(function () {
            $("#<%=txtpaidon.ClientID%>").datepicker({
                format: "dd/mm/yyyy"
            });

           
        });
    </script>--%>
    <script>
        function showmodal() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>

