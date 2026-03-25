<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Notice.aspx.cs" Inherits="Notice" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <div class="content">
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">Notice</h4>
                    </div>
                         <asp:UpdatePanel ID="UpdatePanel1" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                        <ContentTemplate>

                    <div class="modal-body">
                           <div class="row">
                                  <div class="col-md-3 text-center">
                                        Property 
                                    </div>
                                    <div class="col-md-9">
                                        <asp:DropDownList ID="ddlHostelID" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlHostelID_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                               </div>
                        <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                             Room No
                            </div>
                            <div class="col-md-9">
                                 <asp:DropDownList ID="ddlRoomNo" runat="server" CssClass="form-control" AutoPostBack="true" >
                                        </asp:DropDownList>
                                  </div>
                        </div>
                          <br />
<%--                         <div class="row">
                                    <div class="col-md-3 text-center">
                                        Bed
                                    </div>
                                    <div class="col-md-9">
                                        <asp:DropDownList ID="ddlBed" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlBed_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <br />            --%>
                         <div class="row">
                            <div class="col-md-3 text-center">
                                Name
                            </div>
                            <div class="col-md-9">
                                <asp:TextBox ID="txtName" runat="server" Placeholder="Name" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                          <br />
                       
                        <div class="row">
                            <div class="col-md-3 text-center">
                               Notice
                            </div>
                            <div class="col-md-9">
                                <asp:TextBox ID="txtnotice" runat="server" Placeholder="Notice" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                          <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                               Reason For Leaving
                            </div>
                            <div class="col-md-9">
                                 <asp:DropDownList ID="ddlreason" runat="server" Placeholder="Reason For Leaving" CssClass="form-control">
                                   <asp:ListItem Value="0">--Select Reason--</asp:ListItem>
                                         <asp:ListItem Value="1">Back To HomeTown</asp:ListItem>
                                        <asp:ListItem Value="2">Shifting To Other Accomadation</asp:ListItem>
                                        <asp:ListItem Value="3">Problems in The Property</asp:ListItem>
                                         <asp:ListItem Value="4">Course Completed</asp:ListItem>
                                         <asp:ListItem Value="5">Any Other</asp:ListItem>
                                      </asp:DropDownList>                                
                            </div>
                       </div>
                          <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                              Date Of Leaving
                            </div>
                            <div class="col-md-9">
                                <asp:TextBox ID="txtdateOfLeaving" runat="server" Placeholder="Date Of Leaving"  onmouseover="getdate();" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                         </div>
                              </ContentTemplate>
                        <Triggers>
                            <%-- <asp:AsyncPostBackTrigger ControlID="ddlservicetype" EventName="SelectedIndexChanged" />--%>
                        </Triggers>
                    </asp:UpdatePanel>
                           <div class="modal-footer" style="background-color: antiquewhite">
                                <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="btn btn-primary"
                                    OnClick="btnSubmit_Click" />
                               <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary" /> 
                                 <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                                </div>
                            </div>
                        </div>
                    </div>
         
            <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Notice</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="col-md-2">
                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Notice</button>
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
                                <asp:BoundField DataField="Name" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="RoomNo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Room No" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Notice" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Notice" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                              <asp:BoundField DataField="ReasonforLeaving" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Reason For Leaving" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="DOL" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Date Of Leaving" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />                              
                                  <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT"  OnClick="btnEdit_Click"
                                            CommandArgument='<%# Eval("NoticeID") %>' />
                                        <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger"  OnClick="btnDel_Click"
                                            OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("NoticeID") %>' />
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
                var date = new Date();
                date.setDate(date.getDate());
                $("#<%=txtdateOfLeaving.ClientID%>").datepicker({
                    startDate: date,
                    todayHighlight: true,
                    format: "dd/mm/yyyy"
                });
            }

            function showmodal() {
                $('#myModal').modal('show');
            }
    </script> 

</asp:Content>

