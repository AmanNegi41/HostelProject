<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="PreviousBalance.aspx.cs" Inherits="PreviousBalance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Previous Balance</h3>
            </div>
            <div class="box-body">
                <asp:UpdatePanel ID="UpdatePanel1" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                    <ContentTemplate>
                        <div class="row">
                            <div class="col-xs-12">
                                <div class="table-responsive" style="overflow-x: auto">
                                    <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped" AutoGenerateColumns="False">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Month" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:HiddenField ID="hfmonthval" runat="server" Value='<%# Eval("Monthval") %>' />
                                                    <asp:Label ID="lblmonth" runat="server" Text='<%# Eval("monthvalname") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Year" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblyear" runat="server" Text='<%# Eval("Yearval") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Old Balance" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbloldbalance" runat="server" Text='<%# Eval("Balance") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Payment Mode" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlpaymentmode" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlpaymentmode_SelectedIndexChanged">
                                                        <asp:ListItem Value="0">--Select Mode--</asp:ListItem>
                                                        <asp:ListItem Value="1">CASH</asp:ListItem>
                                                        <asp:ListItem Value="2">Account</asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Payment Type" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlpayment" Enabled="false" runat="server" CssClass="form-control">
                                                        <asp:ListItem Value="0">--Select Payment--</asp:ListItem>
                                                        <asp:ListItem Value="1">Payment Gateway</asp:ListItem>
                                                        <asp:ListItem Value="2">NetBanking</asp:ListItem>
                                                        <asp:ListItem Value="3">UPI</asp:ListItem>
                                                        <asp:ListItem Value="4">Paytm</asp:ListItem>
                                                        <asp:ListItem Value="5">Other</asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Pay Amount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtpayamount" runat="server" AutoPostBack="true" OnTextChanged="txtpayamount_TextChanged"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Balance" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBalance" runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-2">
                                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success" OnClick="btnSave_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="gvdata" EventName="RowDataBound" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
        <style>
            .gridscroll {
                overflow-x: auto;
            }
        </style>

        <%--<div class="modal-footer" style="background-color: antiquewhite">
                        <asp:Button ID="btnsubmit" runat="server" OnClick="btnsubmit_Click" class="btn btn-info btn-rounded" Text="save" />

                        <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary"
                            OnClick="btnUpdate_Click" />
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                    </div>
                </div>
            </div> --%>
    </div>


    <script>
        function showmodal() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>

