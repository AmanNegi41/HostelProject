<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Passbook.aspx.cs" Inherits="Passbook" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <asp:HiddenField ID="hfemail" runat="server" />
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
                    <div class="col-md-2">
                        <asp:Button ID="btnemail" CssClass="btn btn-danger" runat="server" Text="Send to Email" OnClick="btnemail_Click" />
                    </div>
                </div>
            </div>

            <div class="box-footer">
                <div class="row">
                    <div class="col-md-12 table-responsive">
                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped"
                            AutoGenerateColumns="false">
                            <Columns>
                                <asp:BoundField DataField="pmtdate" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Date" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Description1" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Particulars/Description" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="InvoiceType" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Invoice Type" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="InvoiceNo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Invoice No." HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="DebitAmount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Debit" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="CreditAmount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Credit" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="PreviousBalance" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Balance" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:TemplateField HeaderText="Receipt" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <a target="_blank" style='<%# String.IsNullOrEmpty(Eval("Receipt").ToString())?"display:none": "display:block" %>' href='PaymentReceipt.aspx?temp=<%= Request.QueryString["ID"] %>&date=<%# Eval("pmtdate") %>&Type=<%# Eval("Receipt") %>' class="btn btn-success">Receipt</a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div class="row no-print">
                        <div class="col-md-4">
                        </div>
                        <div class="col-md-3">
                            <asp:Button CssClass="btn btn-danger" ID="btnprint" runat="server" OnClick="btnprint_Click" Text="Print" />
                        </div>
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

