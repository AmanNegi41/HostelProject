<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="DayBook.aspx.cs" Inherits="DayBook" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="col-md-12 table-responsive">
            <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped"
                AutoGenerateColumns="false" Height="160px">
                <Columns>
                    <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                        <ItemTemplate>
                            <%#Container.DataItemIndex+1 %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="PaymentDate" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Payment Date" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                    <asp:BoundField DataField="AgreedRent" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="AgreedRent" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>

