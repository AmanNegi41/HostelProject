<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="LeasesMoreDetails.aspx.cs" Inherits="LeasesMoreDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content">
        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Company</h3>
            </div>
            <div class="box-footer box-danger">
                        <div class="row">
                            <div class="col-md-3 text-center">
                                DOB:
                            </div>
                            <div class="col-md-3">
                                <asp:HiddenField ID="HDNID" runat="server" />
                                <asp:TextBox ID="txtdob" runat="server" CssClass="form-control"></asp:TextBox>
                                
                            </div>
                            <div class="col-md-2 text-center">
                                Gender:
                            </div>
                            <div class="col-md-3">
                                 <asp:DropDownList ID="ddlgender" runat="server" CssClass="form-control">
                                    
                                        <asp:ListItem Value="0"><!--select Your Gender---></asp:ListItem>
                                       <asp:ListItem Value="1">Male</asp:ListItem>
                                       <asp:ListItem Value="2">Female</asp:ListItem>
                                   
                                 </asp:DropDownList>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                               Email:
                            </div>
                            <div class="col-md-3">
                                  <asp:TextBox ID="txtemail" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-2 text-center">
                              Blood Group:
                            </div>
                            <div class="col-md-3">
                                 <asp:DropDownList ID="ddlbloodgroup" runat="server" CssClass="form-control">
                                      <asp:ListItem Value="0"><!--select Your BloodGroup---></asp:ListItem>
                                     <asp:ListItem Value="1">0</asp:ListItem>
                                      
                                       <asp:ListItem Value="3">A (-ve)</asp:ListItem>
                                       <asp:ListItem Value="4">AB (+ve)</asp:ListItem>
                                   <asp:ListItem Value="3">AB (-ve)</asp:ListItem>
                                       <asp:ListItem Value="4">AB+ve)</asp:ListItem>
                                      <asp:ListItem Value="2">B</asp:ListItem>
                                       <asp:ListItem Value="3">A</asp:ListItem>
                                 </asp:DropDownList>
                            </div>
                        </div>
                            <br />
                        <div class="row">
                            <div class="col-md-3 text-center">
                               Address1:
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtaddress" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                       
                            <div class="col-md-2 text-center">
                               Address2:
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtaddress1" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                            <br />
                               
                        <div class="row">
                            <div class="col-md-3 text-center">
                               Select State:
                            </div>
                            <div class="col-md-3">
                               <asp:DropDownList ID="ddlStatestate" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0"><!--select Your State---></asp:ListItem>
                                     <asp:ListItem Value="1">Delhi</asp:ListItem>
                                       <asp:ListItem Value="2">up</asp:ListItem>
                                       <asp:ListItem Value="3">bihar</asp:ListItem>
                                       <asp:ListItem Value="4">mp</asp:ListItem>
                                   <asp:ListItem Value="3">Gujarat</asp:ListItem>
                                       <asp:ListItem Value="4">mp</asp:ListItem>
                                 </asp:DropDownList>
                            </div>
                       
                            <div class="col-md-2 text-center">
                               Select City::
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtcity" runat="server" CssClass="form-control" ></asp:TextBox>
                            </div>
                        </div>
                         <br />
                        <div class="row">
                            <div class="col-md-2 text-center">
                              Meal Type:
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtmealtype" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        <div class="col-md-1  text-center">
                              Proof Details:
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtproofdetails" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-1 text-center">
                            ID Proof:
                            </div>
                            <div class="col-md-2">
                                <asp:TextBox ID="txtIdproof" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                         <br />
                        
                           


                        <br />
                        <div class="row">
                            <div class="col-md-12 col-md-offset-3">
                                <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSubmit_Click"
 />
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary"
                                    />
                                <asp:Button ID="btnCAncel" runat="server" Text="Cancel" CssClass="btn btn-primary"
                                   />
                            </div>
                        </div>
                    </div>
                   <%-- <div class="col-md-12 table-responsive">
                        <br />
                        <asp:GridView ID="gvdata" runat="server" CssClass="table table-hover"  OnRowCommand="gvdata_RowCommand"
                            AutoGenerateColumns="false" Height="160px">
                            <Columns>
                                <asp:TemplateField HeaderText="SNO." HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex+1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="CompanyName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Company Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="ContactName" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Contact Name" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="StateID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="State" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="Address" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Address" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="EmailID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Email ID" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="ContactNo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="Mobile No." HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:BoundField DataField="CityID" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderText="City" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White" />
                                <asp:TemplateField HeaderText="Edit" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" HeaderStyle-BackColor="Black" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server" CssClass="btn btn-info" Text="EDIT"  
                                            CommandArgument='<%# Eval("CompanyID") %>' />
                                        <asp:Button ID="btnDel" runat="server" Text="Delete" CssClass="btn btn-danger" 
                                            OnClientClick="return confirm('Want to delete?');" CommandArgument='<%# Eval("CompanyID") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
               </div>--%>
        </div>
    </div>
</asp:Content>

