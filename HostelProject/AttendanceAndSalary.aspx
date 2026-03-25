<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="AttendanceAndSalary.aspx.cs" Inherits="AttendanceAndSalary" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="content">
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">Attendance And Salary</h4>
                    </div>
                    <div class="modal-body">
                        <div class="row">
                            <div class="col-md-2 text-center">
                                Name
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtName" runat="server" class="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-2 text-center">
                                PhoneNo
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtPhoneNo" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-2 text-center">
                                PG:
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtPG" runat="server" class="form-control"></asp:TextBox>
                            </div>

                            <div class="col-md-2 text-center">
                                Police Verification Status
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtPoliceVerificationStatue" runat="server" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-2 text-center">
                                KYC
                            </div>
                            <div class="col-md-4">
                                <asp:FileUpload ID="fuKYC" runat="server" />
                                <asp:HiddenField ID="hiddenforimg" runat="server" />
                            </div>
                            <div class="col-md-2 text-center">
                                Date of Joining 
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtDateofJoining" runat="server" ONMOUSEOVER="getdate();" class="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-2 text-center">
                                Salary Amount:
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtSalaryAmount" runat="server" class="form-control" placeholder="Enter Amount"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div class="modal-footer" style="background-color: antiquewhite">
                        <asp:Button ID="btnsubmit" runat="server" OnClick="btnsubmit_Click" class="btn btn-info btn-rounded" Text="save" />

                        <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary"
                            OnClick="btnUpdate_Click" />
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                    </div>
                </div>
            </div>
        </div>

        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Attendance And Salary</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Attendance And Salary</button>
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
                                <asp:BoundField DataField="Name" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="PhoneNo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="PhoneNo" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="PG" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="PG" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="PoliceVerificationStatue" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="PoliceVerificationStatus" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="DateOfJoining" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Date Of Joining" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="SalaryAmount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="SalaryAmount" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:TemplateField HeaderText="KYC" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%--<asp:Image ID="img" runat="server" ImageUrl='<%#Eval("KYC") %>' Height="50px" Width="50px" />--%>
                                        <img src='<%# Eval("KYC") %>' width="60px" height="60px" />

                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="KYC Status" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <div style='<%# Eval("KycStatus").ToString()=="0"?"display:block": "display:none" %>'>
                                            <asp:Button ID="Button1" runat="server" CssClass="btn btn-info" Text="Inactive" OnClick="Button1_Click"
                                                CommandArgument='<%# Eval("AttendanceID") %>' />
                                        </div>
                                        <div style='<%# Eval("KycStatus").ToString()=="1"?"display:block": "display:none" %>'>
                                            <asp:Button ID="btnedit1" runat="server" CssClass="btn btn-success" Text="Active"
                                                CommandArgument='<%# Eval("AttendanceID") %>' />
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Police Verification Status" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <div style='<%# Eval("PoliceStatus").ToString()=="0"?"display:block": "display:none" %>'>
                                            <asp:Button ID="btnpolice" runat="server" CssClass="btn btn-info" Text="Inactive" OnClick="btnpolice_Click"
                                                CommandArgument='<%# Eval("AttendanceID") %>' />
                                        </div>
                                        <div style='<%# Eval("PoliceStatus").ToString()=="1"?"display:block": "display:none" %>'>
                                            <asp:Button ID="btnactive" runat="server" CssClass="btn btn-success" Text="Active"
                                                CommandArgument='<%# Eval("AttendanceID") %>' />
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT" CausesValidation="false" OnClick="btnEdit_Click" CommandArgument='<%# Eval("AttendanceID") %>' />
                                        <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDel_Click1"
                                            OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("AttendanceID") %>' />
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
        $(document).ready(function () {
            $("#<%=txtDateofJoining.ClientID%>").datepicker({
                format: "dd/mm/yyyy"
            });
        });
    </script>
    <script>
        function showmodal() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>

