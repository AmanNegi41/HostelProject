<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="NoticeMaster.aspx.cs" Inherits="NoticeMaster" %>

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
                        <h4 class="modal-title"> Payment Charges</h4>
                    </div>
                    <div class="modal-body">                                       
                              <div class="row">
                            <div class="col-md-4 text-right">
                              Days
                            </div>
                            <div class="col-md-4">   
                               <asp:TextBox ID="txtreason" runat="server" placeholder="Days" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                          <br />
                              <div class="row">
                            <div class="col-md-4 text-right">
                              Charges
                            </div>
                            <div class="col-md-4">   
                               <asp:TextBox ID="txtcharges" runat="server" placeholder="Charges" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                          <br />
                      </div>
                    
                       <div class="modal-footer" style="background-color: antiquewhite">
                                <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="btn btn-primary" CausesValidation="false"
                                    OnClick="btnSubmit_Click1" />
                            <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                            </div>
                         </div>
                      </div>
                    </div>

               <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title"></h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Late Charges</button>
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
                                <asp:BoundField DataField="Reason" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Days" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Charges" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Charges" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                             
                                <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT"  OnClick="btnEdit_Click"
                                            CommandArgument='<%# Eval("ID") %>' />
                                        <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger"  OnClick="btnDel_Click"
                                            OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("ID") %>' />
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
            
    });
    </script>

       <script>
           function showmodal() {
               $('#myModal').modal('show');
           }
    </script>
</asp:Content>

