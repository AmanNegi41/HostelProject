<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="TermCondition.aspx.cs" Inherits="TermCondition" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CK" %>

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
        <div>
            <CK:CKEditorControl ID="CKEditor1" BasePath="//" runat="server">
            </CK:CKEditorControl>
        </div>
        <script src="ckeditor/ckeditor.js" type="text/javascript"></script>
       <%-- <h4 class="modal-title">Welcome Message Master</h4>--%>
        <div class="modal-body">
        </div>
        <div class="modal-footer" style="background-color: antiquewhite">
            <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="btn btn-primary" CausesValidation="false"
                OnClick="btnSubmit_Click" />
            <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
            <%--<asp:Label ID="lbltext" runat="server" Text="label"></asp:Label>--%>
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
                                  <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                         <asp:Label ID="lblTermsandCondition" runat="server" Text='<%# Eval("TermsandCondition") %>'></asp:Label>                                        
                               </ItemTemplate>
                                      </asp:TemplateField>
                                <%--<asp:BoundField DataField="TermsandCondition" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="TermsandCondition" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />--%>                               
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

