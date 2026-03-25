<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="ACBill.aspx.cs" Inherits="HostelProject.ACBill" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">    
    <div class="content">
        <asp:UpdatePanel ID="UpdatePanel2" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
            <ContentTemplate>
                <div class="row no-print">
                    <div class="col-md-1">
                        Date
                    </div>
                    <div  class="col-md-2">
                        <asp:TextBox ID="txtDateofleaving" runat="server" onmouseover="getdate();" placeholder="Date" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-1">
                        <h5>Property<span style="color: red">*</span></h5>
                    </div>
                    <div class="col-md-2">
                        <asp:DropDownList ID="ddlHostelID" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlHostelID_SelectedIndexChanged">
                        </asp:DropDownList>
                          <asp:RequiredFieldValidator ID="rfvHostelID" runat="server" ErrorMessage="*Required" ForeColor="Red" Display="Dynamic" ValidationGroup="B"
                                            ControlToValidate="ddlHostelID" InitialValue="0"></asp:RequiredFieldValidator>                                                                   
                    </div>
                    <div class="col-md-1">
                        <h5>Room No<span style="color: red">*</span></h5>
                    </div>
                    <div class="col-md-2">
                        <asp:DropDownList ID="ddlroomNo" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlroomNo_SelectedIndexChanged">                       
                        </asp:DropDownList>
                     <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*Required" ForeColor="Red" Display="Dynamic" ValidationGroup="B"
                                            ControlToValidate="ddlroomNo" InitialValue="0"></asp:RequiredFieldValidator>                                                                                      
                         </div>
                    <div class="col-md-1">
                        Current Reading
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtn" Text="ff" runat="server" />
                        <asp:TextBox ID="txtcurrentReading" runat="server" AutoPostBack="true" CssClass="form-control" OnTextChanged="txtcurrentReading_TextChanged" placeholder="Current Reading"></asp:TextBox>
                    </div>
                </div>
                <br />
                <div class="col-md-12 table-responsive gridscroll">
                    <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped" AutoGenerateColumns="False">
                        <Columns>
                            <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex+1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Tenant Name" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hvbillNumber" Value='<%# Eval("NewJoiningID") %>' runat="server" />
                                    <asp:Label ID="lblTenantName" runat="server" Text='<%# Eval("TenantName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Room No." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="lblRoomNo" runat="server" Text='<%# Eval("RoomNo") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Bed" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="lblBed" runat="server" Text='<%# Eval("BedName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="AC Initial Reading" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="lblACInitialReading" runat="server" Text='<%# Eval("ACReading") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="AC Bill" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="lblACReading" runat="server" Text='<%# Eval("NewReading") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <PagerSettings Mode="NextPreviousFirstLast" FirstPageText="First" LastPageText="last" NextPageText="Next" PreviousPageText="Previous" />
                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
                    </asp:GridView>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="ddlroomNo" EventName="SelectedIndexChanged" />
                <asp:AsyncPostBackTrigger ControlID="ddlHostelID" EventName="SelectedIndexChanged" />
                <asp:AsyncPostBackTrigger ControlID="txtcurrentReading" EventName="TextChanged" />
            </Triggers>
        </asp:UpdatePanel>

        <div class="row">
            <div class="col-md-2 text-center">
                <asp:Button ID="btnsave1" Text="save1" runat="server" />
            <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnsave_Click"/>
                <asp:Button ID="Button1" runat="server" Text="Button"/>
         </div>
            </div>
    </div>
    <style>
        .gridscroll {
            overflow-x: auto;
        }
    </style>
    <script type="text/javascript">
        function getdate() {
            $("#<%=txtDateofleaving.ClientID%>").datepicker({
                format: "dd/mm/yyyy"
            });
        }
    </script>
  

</asp:Content>

