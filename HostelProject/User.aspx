<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="User.aspx.cs" Inherits="User" %>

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
                <h3 class="box-title">User Master</h3>
            </div>
           </div>
                       <div class="modal-body">
                        <div class="row">
                            <div class="col-md-2 text-right">
                                Select Hostels
                            </div>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlHostels" runat="server" CssClass="form-control">
                                </asp:DropDownList>
                            </div>                                                
                                 <div class="col-md-2 text-right">
                                Name
                            </div>
                            <div class="col-md-3">
                                <asp:HiddenField ID="HDNID" runat="server" />
                                <asp:TextBox ID="txtName" runat="server" placeholder="Name" CssClass="form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="g" ControlToValidate="txtName" runat="server" ErrorMessage="*" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                               <div class="col-md-2 text-right">
                                Contact Number
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtPhoneNumber" runat="server"  placeholder="Contact Number" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-2 text-right">
                                Email ID
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtemailID" runat="server" placeholder="Email ID" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-2 text-right">
                                Password 
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtPassword" runat="server" placeholder="Password" TextMode="Password" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-2 text-right">
                                Confirm Password
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtPasswordConfimation" runat="server"  placeholder="Confirm Password" TextMode="Password" CssClass="form-control"></asp:TextBox>
                                <asp:CompareValidator ID="CompareValidator1" ControlToCompare="txtPassword" ControlToValidate="txtPasswordConfimation" runat="server" ErrorMessage="Password Not Matched!" ForeColor="Red" Display="Dynamic" ValidationGroup="g"></asp:CompareValidator>
                            </div>              
                        </div>
                        <br />
                    </div>
                    <div class="modal-footer" style="background-color: antiquewhite">
                        <asp:Button ID="btnSubmit" runat="server" Text="Save" ValidationGroup="g" CssClass="btn btn-primary"
                            OnClick="btnSubmit_Click" />
                        <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                    </div>              
            <div class="box-footer box-danger">
                <div class="row">
                    <div class="col-md-12 table-responsive">
                        <br />
                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped"
                            AutoGenerateColumns="false">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Name" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="PhoneNumber" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Phone Number" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="EmailID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Mail ID" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="pwd" HeaderStyle-CssClass="text-center" Visible="false" ItemStyle-CssClass="text-center" HeaderText="Pwd" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Username" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Admin Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="propertyName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Property Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT" OnClick="btnEdit_Click"
                                            CommandArgument='<%# Eval("UserID") %>' />
                                        <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDel_Click"
                                            OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("UserID") %>' />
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
        function showmodal() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>

