<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="CompanyRate.aspx.cs" Inherits="CompanyRate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="content">
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">ADD COMPANY RATES</h4>
                    </div>
                    <div class="modal-body">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="col-md-12">
                                    <div class="col-md-6">
                                        <asp:DropDownList ID="ddlHostels" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCompanyName_SelectedIndexChanged" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-6">
                                        <asp:DropDownList ID="ddlCompanyName" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCompanyName_SelectedIndexChanged" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <br />
                                <br />
                                <br />
                                <asp:GridView ID="gvdata" runat="server" CssClass="table table-hover" HeaderStyle-BackColor="Brown" HeaderStyle-ForeColor="White" OnRowCommand="gvdata_RowCommand"
                                    AutoGenerateColumns="false">
                                    <Columns>
                                        <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Brown" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <%#Container.DataItemIndex+1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="RoomType" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Brown" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="HiddenField1" Value='<%#Eval("RoomTypeID") %>' runat="server" />
                                                <asp:Label ID="Label1" runat="server" Text='<%#Eval("RoomName") %>'></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PriceWithFood" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Brown" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtPriceWithFood" runat="server" Text='<%#Eval("PriceWithFood") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PriceWithOutFood" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Brown" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:TextBox ID="PriceWithOutFood" runat="server" Text='<%#Eval("PriceWithOutFood") %>'></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" Visible="false" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Brown" HeaderStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT" OnClick="btnEdit_Click"
                                                    CommandArgument='<%# Eval("RoomTypeID") %>' />
                                                <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDel_Click"
                                                    OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("RoomTypeID") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlHostels" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlCompanyName" EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>

                    <div class="modal-footer" style="background-color: antiquewhite">
                        <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn btn-primary"
                            OnClick="btnAdd_Click" />
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                    </div>
                </div>

            </div>
        </div>
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Company Rate</h3>
            </div>
            <div class="box-footer box-danger">

                <div class="row">
                    <div class="col-md-3 text-center">
                        Hostels 
                    </div>
                    <div class="col-md-3 text-center">
                        <asp:DropDownList ID="ddlhostel2" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlhostel2_SelectedIndexChanged" CssClass="form-control">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Add Company Rate</button>
                    </div>
                </div>

                <br />
                <br />
                <asp:GridView ID="grd" runat="server" CssClass="table table-striped" OnRowCommand="gvdata_RowCommand"
                    AutoGenerateColumns="false">
                    <Columns>
                        <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Company" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <%--<asp:HiddenField ID="HiddenField1" Value='<%#Eval("RoomTypeID") %>' runat="server" />--%>
                                <asp:Label ID="Label1" runat="server" Text='<%#Eval("CompanyName") %>'></asp:Label>

                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Button ID="btnaction" runat="server" CssClass="btn btn-info" Text="View" OnClick="btnaction_Click"
                                    CommandArgument='<%# Eval("CompanyID") %>' CommandName='<%# Eval("HostelID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>



                <asp:GridView ID="gridview" runat="server" CssClass="table table-hover" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" OnRowCommand="gvdata_RowCommand"
                    AutoGenerateColumns="false">
                    <Columns>
                        <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <%#Container.DataItemIndex+1 %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="RoomType" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:HiddenField ID="HiddenField1" Value='<%#Eval("RoomTypeID") %>' runat="server" />
                                <asp:Label ID="Label1" runat="server" Text='<%#Eval("RoomName") %>'></asp:Label>

                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="PriceWithFood" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:TextBox ID="txtPriceWithFood" runat="server" Text='<%#Eval("PriceWithFood") %>'></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="PriceWithOutFood" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:TextBox ID="PriceWithOutFood" runat="server" Text='<%#Eval("PriceWithOutFood") %>'></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT" OnClick="btnEdit_Click"
                                    CommandArgument='<%# Eval("CompanyRateID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Delete" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDel_Click"
                                    OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("CompanyRateID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

        </div>
    </div>
    <script>
        function showmodal() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>

