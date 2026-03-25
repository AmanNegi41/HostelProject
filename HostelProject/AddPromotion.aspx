<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="AddPromotion.aspx.cs" Inherits="AddPromotion" %>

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
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content modalwidth">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title"> Promotion Master</h4>
                    </div>
                    <div class="modal-body">                      
                                <div class="row">
                            <div class="col-md-4 text-right">
                              Name
                            </div>
                            <div class="col-md-4">   
                               <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>                 
                        <br />
                              <div class="row">
                            <div class="col-md-4 text-right">
                               Valid From
                            </div>
                            <div class="col-md-4">   
                               <asp:TextBox ID="txtValidFrom" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                          <br />
                        <div class="row">
                            <div class="col-md-4 text-right">
                                Status
                            </div>
                            <div class="col-md-4">
                                 <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                                     <asp:ListItem Value="1">up</asp:ListItem>
                                       <asp:ListItem Value="2">delhi</asp:ListItem>
                                       <asp:ListItem Value="3">bihar</asp:ListItem>
                                       <asp:ListItem Value="4">mp</asp:ListItem>
                                 </asp:DropDownList>
                            </div>
                        </div>
                          <br />

                        <div class="row">
                            <div class="col-md-4 text-right">
                               Disocunt
                            </div>
                            <div class="col-md-4">
                                 <asp:DropDownList ID="ddlDiscount" runat="server" CssClass="form-control">
                                     <asp:ListItem Value="1">5%</asp:ListItem>
                                       <asp:ListItem Value="2">10%</asp:ListItem>
                                       <asp:ListItem Value="3">15%</asp:ListItem>
                                       <asp:ListItem Value="4">20%</asp:ListItem>
                                 </asp:DropDownList>
                            </div>
                        </div>
                          <br />

                        <div class="row">
                            <div class="col-md-4 text-right">
                                Valid To
                            </div>
                            <div class="col-md-4">
                                <asp:TextBox ID="txtValidTo" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                      </div>
                    
                       <div class="modal-footer" style="background-color: antiquewhite">
                                <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="btn btn-primary" CausesValidation="false"
                                    OnClick="btnSubmit_Click" />
                              <%--  
                                <asp:Button ID="btnCAncel" runat="server" Text="Cancel" CssClass="btn btn-danger"
                                    OnClick="btnCAncel_Click" />--%>
                            <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                            </div>
                         </div>
                      </div>
                    </div>

               <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Add Promotion</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Add promotion</button>
                    </div>
                </div>
            </div>
                     <div class="box-footer box-danger">
                <div class="row">

                    <div class="col-md-12 table-responsive">
                        <br />
                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped" AutoGenerateColumns="false" Height="160px">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Name" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Validdate" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Valid From" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Status" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Status" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Discount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Discount" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="validdateTo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Valid To" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                             
                                <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT"  OnClick="btnEdit_Click"
                                            CommandArgument='<%# Eval("PromotionID") %>' />
                                        <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger"  OnClick="btnDel_Click"
                                            OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("PromotionID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
        
<script type="text/javascript">
        $(document).ready(function () {
            $("#<%=txtValidFrom.ClientID%>").datepicker({
                format: "dd/mm/yyyy"
            });
            $("#<%=txtValidTo.ClientID%>").datepicker({
                format: "dd/mm/yyyy"
            });
    });
    </script>

       <script>
           function showmodal() {
               $('#myModal').modal('show');
           }
    </script>
</asp:Content>

