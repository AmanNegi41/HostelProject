<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="ShowComplaints.aspx.cs" Inherits="ShowComplaints" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="content">
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                    </div>
                </div>
            </div>
        </div>

        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Complaints</h3>
            </div>
            <div class="box-footer box-danger">
                <div class="row" style="overflow-x: auto">

                    <div class="col-md-12 table-responsive">

                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-hover"
                            AutoGenerateColumns="false" Height="160px">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="PropertyName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Property" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="RoomNo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Room No" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="TenantName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Complaints" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Complaints" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Subject" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Subject" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Priority" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Priority" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Date" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Complaints Date" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
   
    </script>
    <script>
        function showmodal() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>

