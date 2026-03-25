<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="PaymentsCollection.aspx.cs" Inherits="PaymentsCollection" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Payments Collection</h3>
            </div>
            <div class="box-footer box-danger">
                        <div class="row">
                            <div class="col-md-3 text-center">
                                HostelID
                            </div>
                            <div class="col-md-9">
                                 <asp:DropDownList ID="ddlHostelID" runat="server" CssClass="form-control">
                                   
                                 </asp:DropDownList>
                            </div>
                        </div>
                          <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                                StartDate
                            </div>
                            <div class="col-md-9">
                                <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                          <br />

                 <div class="row">
                            <div class="col-md-3 text-center">
                                End Date
                            </div>
                            <div class="col-md-9">
                                <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                          <br />

                        <div class="row">
                            <div class="col-md-12 col-md-offset-3">
                                <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="btn btn-primary"
                                    OnClick="btnSubmit_Click" />
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary"
                                    OnClick="btnUpdate_Click1" />
                                <asp:Button ID="btnCAncel" runat="server" Text="Cancel" CssClass="btn btn-primary"
                                    OnClick="btnCAncel_Click" />
                            </div>
                        </div>
                    </div>
                    <div class="col-md-12 table-responsive">
                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped" OnRowCommand="gvdata_RowCommand"
                            AutoGenerateColumns="false" Height="160px">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="PropertyID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="HostelID" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="RentPaid" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Rent Paid" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="DepositPaid" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Deposit Paid" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                  <asp:BoundField DataField="Discounts" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Discounts" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

