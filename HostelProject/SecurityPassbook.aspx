<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="SecurityPassbook.aspx.cs" Inherits="SecurityPassbook" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Passbook</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-1">
                        Name
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtusername" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-1">
                        Mobile No.
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtusermobile" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
            </div>
            <div class="box-footer">
                <div class="row">
                    <div class="col-md-12 table-responsive">
                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped"
                            AutoGenerateColumns="false">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="pmtdate" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Date" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Description1" HeaderStyle-CssClass="text-center" Visible="false" ItemStyle-CssClass="text-center" HeaderText="Description" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="DebitAmount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Amount (Dr.)" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="CreditAmount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Amount (Cr.)" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                 <asp:BoundField DataField="Balance" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Balance" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                    </Columns>
                        </asp:GridView>
                    </div>
                    <div class="row no-print">
                        <div class="col-md-4">
                        </div>
                        <div class="col-md-3">
                            <input class="btn btn-danger" onclick="gotoprint();" type="button" value="Print" style="font-size: large" /><br />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <script type="text/javascript">
            function gotoprint() {
                window.print();
            }
        </script>
</asp:Content>

