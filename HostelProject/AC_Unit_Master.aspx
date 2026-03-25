<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="AC_Unit_Master.aspx.cs" Inherits="AC_Unit_Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <div class="content">
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">AC Amount Master</h4>
                    </div>
                    <div class="modal-body">
                           <div class="row">
                           <div class="col-md-3 text-center">
                                Property
                            </div>
                            <div class="col-md-9">
                                <asp:DropDownList ID="ddlProperty" runat="server"  CssClass="form-control">
                                </asp:DropDownList>
                            </div>
                        </div>
                          <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                             AC Amount Per Unit
                            </div>
                            <div class="col-md-9">
                                <asp:TextBox ID="txtAcAmount" runat="server" Placeholder="" CssClass="form-control"></asp:TextBox>        
                                  </div>
                        </div>
                       </div>
                           <div class="modal-footer" style="background-color: antiquewhite">
                                <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="btn btn-primary"
                                    OnClick="btnSubmit_Click" />
                                 <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                                </div>
                            </div>
                        </div>
                    </div>
         
            <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">AC Amount Master</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Master</button>
                    </div>
                </div>
            </div>

                  <div class="box-footer box-danger">
                <div class="row">

                    <div class="col-md-12 table-responsive">
                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-striped" AutoGenerateColumns="false">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="PropertyName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Property" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="AcAmount" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Ac Amount Per Unit" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                               
                                  <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT"  OnClick="btnEdit_Click"
                                            CommandArgument='<%# Eval("AcUnitMasterID") %>' />
                                        <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger"  OnClick="btnDel_Click"
                                            OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("AcUnitMasterID") %>' />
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

