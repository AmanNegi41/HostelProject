<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="AddProperty.aspx.cs" Inherits="AddProperty" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="content">
        <style>
            @media (min-width: 920px) {
                .modalwidth {
                    width: 900px;
                    left: -90px;
                }
            }

            @media (max-width: 768px) {
                .modalwidth {
                    width: 100%;
                }
            }
        </style>
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Property Detail</h3>
            </div>
            <div class="box-body">
                <div class="col-md-12">
                    <div class="row">
                        <asp:UpdatePanel ID="UpdatePanel1" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                            <ContentTemplate>
                                <div class="row">
                                    <div class="col-md-2">
                                        <h5>Property Name:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:HiddenField ID="HDNID" runat="server" />
                                        <asp:TextBox ID="txtHostelName" runat="server" placeholder="Property Name" CssClass="form-control"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rvHostelName" runat="server" ErrorMessage="*Required" ForeColor="Red" Display="Dynamic" ValidationGroup="A"
                                            ControlToValidate="txtHostelName"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-md-2 text-center">
                                        Property Type
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlproperty" runat="server" CssClass="form-control" AutoPostBack="true">
                                            <asp:ListItem Value="0">Boys</asp:ListItem>
                                            <asp:ListItem Value="1">Girls</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-2 text-center">
                                        Address 
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtAddress" placeholder="Address" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-2">
                                        Country
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlCountry" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="101">India</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-2 text-center">
                                        State
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlState" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlState_SelectedIndexChanged" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-2 text-center">
                                        City
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">--Select City--</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-2">
                                        Contact Number
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtContactNumber" placeholder="Contact" runat="server" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-2 text-center">
                                        <h5>Property Image 1</h5>
                                    </div>
                                    <div class="col-md-2 text-center">
                                        <asp:FileUpload ID="fuupload1" runat="server" />
                                        <asp:HiddenField ID="hiddenforimg" runat="server" />
                                    </div>
                                    <div class="col-md-2 text-center">
                                        <h5>Property Image 2</h5>
                                    </div>
                                    <div class="col-md-2 text-center">
                                        <asp:FileUpload ID="fuupload2" runat="server" />
                                        <asp:HiddenField ID="HiddenField2" runat="server" />
                                    </div>
                                </div>
                                <br />
                                </div>     
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlState" EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                    <div class="row">
                        <asp:Button ID="btnSubmit" runat="server" Text="Save" ValidationGroup="A" CssClass="btn btn-info" CausesValidation="true"
                            OnClick="btnSubmit_Click" />
                    </div>
                    <div class="row">
                        <asp:UpdatePanel ID="UpdatePanel2" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                            <ContentTemplate>
                                <b style="text-decoration: underline">Room Detail:</b>
                                <div class="row">
                                    <div class="col-md-1">
                                        <h5>Property<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlHostelID" runat="server" CssClass="form-control" AutoPostBack="true">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvHostelID" runat="server" ErrorMessage="*Required" ForeColor="Red" Display="Dynamic" ValidationGroup="B"
                                            ControlToValidate="ddlHostelID" InitialValue="0"></asp:RequiredFieldValidator>
                                    </div>                                 
                                    <div class="col-md-1">
                                        Number Of Room
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtNumberOfRoom" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtNumberOfRoom_TextChanged"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        Room No:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlroomno" runat="server" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                       <div class="col-md-1">
                                        Room Type:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlRoomType" runat="server" Enabled="true" CssClass="form-control">
                                            <asp:ListItem Value="0">--Select RoomType--</asp:ListItem>
                                            <%--<asp:ListItem Value="1">AC</asp:ListItem>--%>
                                            <asp:ListItem Value="2">Non AC</asp:ListItem>
                                            <asp:ListItem Value="2">Both</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-1">
                                        Bed Count:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtbedcount" runat="server" class="form-control" placeholder="Bed Count"></asp:TextBox>
                                    </div>

                                    <div class="col-md-1">
                                        Price With Food:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtpricewithfood" runat="server" class="form-control" placeholder="Price With Food"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        Price Without Food:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtpricewithoutfood" runat="server" class="form-control" placeholder="Price Without Food"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        Description:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtdescription" runat="server" TextMode="MultiLine" class="form-control" placeholder="Description"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                            </ContentTemplate>
                            <Triggers>
                            </Triggers>
                        </asp:UpdatePanel>
                    </div>
                    <div class="row">
                        <asp:Button ID="btnsave1" runat="server" ValidationGroup="B" Text="Save" CssClass="btn btn-info" CausesValidation="true" OnClick="btnsave1_Click" />
                    </div>
                </div>
            </div>
        </div>
        <div class="box-footer box-danger">
            <div class="row" style="overflow-x: auto">
                <div class="col-md-12 table-responsive">
                    <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped" AutoGenerateColumns="false" Height="160px">
                        <Columns>
                            <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PropertyName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Property Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                            <asp:BoundField DataField="PropertyType" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Property Type" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                            <asp:BoundField DataField="Address" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Address" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                            <asp:BoundField DataField="ContactNumber" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Contact Number." HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                            <%--<asp:BoundField DataField="Agreedrent" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Agreed Rent" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="PaidOnDate" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Paid On Date" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="DepositPaid" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Deposit Paid" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />--%>
                            <asp:TemplateField HeaderText="Image" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Image ID="img" runat="server" ImageUrl='<%#Eval("Upload1") %>' Width="60px" Height="60px" />
                                </ItemTemplate>
                            </asp:TemplateField>
                          <asp:TemplateField HeaderText="View/Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                <a href="RoomType.aspx?temp=<%# Eval("propertyID") %>" class="btn btn-info" target="_blank">View/Edit</a>
              </ItemTemplate>
                            </asp:TemplateField>
            
                            <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT" OnClick="btnEdit_Click" CommandArgument='<%# Eval("PropertyID") %>' />
                                    <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDel_Click"
                                        OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("PropertyID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
    </div>
    <script>

        function getdate() {

        }
        function showmodal() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>

