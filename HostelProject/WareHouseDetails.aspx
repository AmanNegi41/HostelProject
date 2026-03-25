<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="WareHouseDetails.aspx.cs" Inherits="WareHouseDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">WareHouse Master</h3>
            </div>
            <div class="box-footer box-danger">
                <div class="row">
                    <div class="col-md-6">
                        <div class="row">
                            <div class="col-md-3 text-center">
                                WareHouse Name
                            </div>
                            <div class="col-md-9">
                                <asp:HiddenField ID="HDNID" runat="server" />
                                <asp:TextBox ID="txtc_name" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                                WareHouse Address
                            </div>
                            <div class="col-md-9">
                                <asp:TextBox ID="txtc_add" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                                Contact No
                            </div>
                            <div class="col-md-9">
                                <asp:TextBox ID="txtcontact_no" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-12 col-md-offset-3">
                                <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="btn btn-primary"
                                    OnClick="btnSubmit_Click" />
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary"
                                    OnClick="btnUpdate_Click" />
                                <asp:Button ID="btnCAncel" runat="server" Text="Cancel" CssClass="btn btn-primary"
                                    OnClick="btnCAncel_Click" />
                            </div>
                        </div>
                    </div>
                    <div class="col-md-6 table-responsive">
                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped" OnRowCommand="gvdata_RowCommand"
                            AutoGenerateColumns="false" Height="160px">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="WareHouseName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="WareHouse Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="WareHouseAddress" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="WareHouse Address" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="MobileNo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Mobile No." HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:TemplateField HeaderText="Action" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT" CommandName="editRecord"
                                            CommandArgument='<%# Eval("WareHouseID") %>' />
                                        <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger" CommandName="removeRecord"
                                            OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("WareHouseID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

