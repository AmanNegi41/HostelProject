<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Owner.aspx.cs" Inherits="Owner" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Owner</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2 text-center">
                        Property Name
                    </div>
                    <div class="col-md-3">
                        <asp:DropDownList ID="ddlhostelID" runat="server" CssClass="form-control" AutoPostBack="true">
                        </asp:DropDownList>
                    </div>
                </div>
                <br />
                <div class="row">
                    <div class="col-md-2 text-center">
                        Number Of Owners 
                    </div>
                    <div class="col-md-3">
                        <asp:TextBox ID="txtNumberofowners" runat="server" AutoPostBack="true" OnTextChanged="txtNumberofowners_TextChanged" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
                <br />
            </div>
            <div class="box-footer box-danger">
                <asp:UpdatePanel ID="UpdatePanel1" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                    <ContentTemplate>
                        <div class="row">
                            <div class="col-xs-12">
                                <div class="table-responsive" style="overflow-x: auto">
                                    <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped" AutoGenerateColumns="False">
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblsno" Visible="false" runat="server" Text='<%# Eval("SN") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Owner Name" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtOwnerName" runat="server" Text='<%# Eval("OwnerName") %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Mobile No" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtMobileNO" runat="server" Text='<%# Eval("MobileNO") %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Address" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <%-- <asp:Label ID="lblRentAmount" runat="server" Text='<%# Eval("RentAmount") %>'></asp:Label>--%>
                                                    <asp:TextBox ID="txtAddress" runat="server" Text='<%# Eval("Address") %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Pan No" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtPanCardNO" runat="server" Text='<%# Eval("PanCardNO") %>'></asp:TextBox>
                                                    <%--<asp:Label ID="lblPeriod" runat="server" Text='<%# Eval("Period") %>'></asp:Label>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Adhar No" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtAdharCardNO" runat="server" Text='<%# Eval("AdharCardNO") %>'></asp:TextBox>
                                                    <%--<asp:Label ID="lblPeriod" runat="server" Text='<%# Eval("Period") %>'></asp:Label>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Bank Name" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtBankName" runat="server" Text='<%# Eval("BankName") %>'></asp:TextBox>
                                                    <%--<asp:Label ID="lblPeriod" runat="server" Text='<%# Eval("Period") %>'></asp:Label>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Account No" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtAccountNo" runat="server" Text='<%# Eval("AccountNo") %>'></asp:TextBox>
                                                    <%--<asp:Label ID="lblPeriod" runat="server" Text='<%# Eval("Period") %>'></asp:Label>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="IFSC Code" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtIFSC_Code" runat="server" Text='<%# Eval("IFSC_Code") %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Amount Of Property" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtAmountOfProperty" runat="server" Text='<%# Eval("AmountOfProperty") %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Period Time" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtPeriodTime" runat="server" Text='<%# Eval("PeriodTime") %>'></asp:TextBox>
                                                    <%--<asp:Label ID="lblPeriod" runat="server" Text='<%# Eval("Period") %>'></asp:Label>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Copy Of Agreement" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtCopyOfAgreement" runat="server" Text='<%# Eval("CopyOfAgreement") %>'></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <div class="row">
                                    <div class="col-md-2 text-center">
                                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-xs-12 table-responsive">

                                        <div class="table-responsive">
                                            <asp:GridView ID="gvsale" runat="server" CssClass="table table-hover" HeaderStyle-BackColor="black" HeaderStyle-ForeColor="White" AutoGenerateColumns="False">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                        <ItemTemplate>
                                                            <%#Container.DataItemIndex+1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="OwnerName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="OwnerName" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                                    <asp:BoundField DataField="Address" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Address" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                                    <asp:BoundField DataField="MobileNO" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Mobile NO" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                                    <asp:BoundField DataField="BankName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Bank Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                                    <asp:BoundField DataField="AccountNo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Account No" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                                    <asp:BoundField DataField="IFSC_Code" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="IFSC Code" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                                    <asp:BoundField DataField="PanCardNO" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Pan NO" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                                    <asp:BoundField DataField="AdharCardNO" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Adhar NO" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                                    <asp:BoundField DataField="AmountOfProperty" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Amount Of Property" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                                    <asp:BoundField DataField="PeriodTime" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Period Time" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                                    <asp:BoundField DataField="CopyOfAgreement" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Copy Of Agreement" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                                    <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                        <ItemTemplate>
                                                            <a href="Edit_Owner.aspx?temp=<%# Eval("OwnerID") %>" class="btn btn-info" target="_blank">Edit</a>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>


                                                    <asp:TemplateField HeaderText="Delete" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                                        <ItemTemplate>
                                                            <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDel_Click"
                                                                OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("OwnerID") %>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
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


            <div class="row">
                <%-- <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnsave_Click" />--%>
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

