<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeFile="NewJoining.aspx.cs" Inherits="NewJoining" %>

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

        <asp:HiddenField ID="hfjoiningid" runat="server" />

        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content modalwidth">
                    <div class="modal-header" style="background-color: antiquewhite">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title">Tenant Detail</h4>
                    </div>
                    <div class="modal-body">
                        <b style="text-decoration: underline">Tenant Description:</b>
                        <div class="row">
                            <div class="col-md-2">
                                <h5>Local Police Station:</h5>
                            </div>
                            <div class="col-md-2">
                                <asp:DropDownList ID="ddlpolicestation" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">Hauj Khas</asp:ListItem>
                                    <asp:ListItem Value="1">Defence Colony</asp:ListItem>
                                    <asp:ListItem Value="2">Others</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-1">
                                <h5>Height:</h5>
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtheight" runat="server" CssClass="form-control" placeholder="In Cm"></asp:TextBox>
                            </div>
                            <div class="col-md-1">
                                <h5>Weight:</h5>
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtweight" runat="server" CssClass="form-control" placeholder="In Kgs"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-1">
                                <h5>Eyes:</h5>
                            </div>
                            <div class="col-md-3">
                                <asp:DropDownList ID="Ddleyes" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">Black</asp:ListItem>
                                    <asp:ListItem Value="1">Brown</asp:ListItem>
                                    <asp:ListItem Value="2">Blue</asp:ListItem>
                                    <asp:ListItem Value="3">Others</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-1">
                                <h5>Hair:</h5>
                            </div>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlhair" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">Black</asp:ListItem>
                                    <asp:ListItem Value="1">Brown</asp:ListItem>
                                    <asp:ListItem Value="2">White</asp:ListItem>
                                    <asp:ListItem Value="3">Others</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-1">
                                <h5>Face:</h5>
                            </div>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlface" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">Long</asp:ListItem>
                                    <asp:ListItem Value="1">Short</asp:ListItem>
                                    <asp:ListItem Value="2">Oval</asp:ListItem>
                                    <asp:ListItem Value="3">Round</asp:ListItem>
                                    <asp:ListItem Value="4">Others</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                             <div class="col-md-1">
                                <h5>Complexion:</h5>
                            </div>
                            <div class="col-md-3">
                                <asp:DropDownList ID="ddlcomplexion" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="0">White</asp:ListItem>
                                    <asp:ListItem Value="1">Dark</asp:ListItem>
                                    <asp:ListItem Value="2">Fair</asp:ListItem>
                                    <asp:ListItem Value="3">Others</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-1">
                                Identification Mark
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtidentificationmark" runat="server" CssClass="form-control" placeholder="Identification Mark"></asp:TextBox>
                            </div>
                            <div class="col-md-2">
                                Any Mediator (If Any)
                            </div>
                            <div class="col-md-2">
                                <asp:DropDownList ID="ddlmediator" runat="server" CssClass="form-control" AutoPostBack="true">
                                    <asp:ListItem Value="0">None</asp:ListItem>
                                    <asp:ListItem Value="1">Yes</asp:ListItem>
                                </asp:DropDownList>
                            </div>                          
                        </div>
                       <br />
                        <div class="row">
                              <div class="col-md-1">
                                Name
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtmediatorname" runat="server" CssClass="form-control" placeholder="Mediator Name"></asp:TextBox>
                            </div>
                        </div>
                        <br />
                    </div>
                </div>
            </div>
        </div>

        <div class="box box-primary">
            <div class="box-header">
                <h3 class="box-title">Enrollment Form</h3>
            </div>
            <div class="box-body">
                <div class="row">
                    <div class="modal-body">
                        <asp:UpdatePanel ID="UpdatePanel2" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                            <ContentTemplate>
                                <b style="text-decoration: underline">Personal Detail:</b>
                                <div class="row">
                                    <div class="col-md-1">
                                        <h5>Tenant Name:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtTenantName" runat="server" OnTextChanged="txtTenantName_TextChanged" CssClass="form-control" placeholder="Name"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rvtenantname" runat="server" ErrorMessage="*Required" ValidationGroup="A" ForeColor="Red" Display="Dynamic"
                                            ControlToValidate="txtTenantName" EnableClientScript="False"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>DOB:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtdob" runat="server" OnTextChanged="txtdob_TextChanged" AutoPostBack="true" CssClass="form-control" onmouseover="getdate();" placeholder="Date Of Birth"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rvdob" runat="server" ErrorMessage="*Required" ValidationGroup="A" ForeColor="Red" Display="Dynamic"
                                            ControlToValidate="txtdob" EnableClientScript="False"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Age:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtage" runat="server" CssClass="form-control" placeholder="Age"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Gender:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:RadioButtonList ID="rblgender" runat="server" RepeatColumns="2">
                                            <asp:ListItem Text="Male" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="Female"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rvgender" runat="server" ValidationGroup="A" ErrorMessage="*Required" ForeColor="Red" Display="Dynamic"
                                            ControlToValidate="rblgender" EnableClientScript="False"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-1">
                                        <h5>Mobile Number:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtPhoneNo1" runat="server" />
                                        <%--<asp:TextBox ID="txtPhoneNo1" runat="server" CssClass="form-control" placeholder="Mobile Number"></asp:TextBox>--%>
                                        <asp:RequiredFieldValidator ID="rvphoneno1" runat="server" ValidationGroup="A" ErrorMessage="*Required" ForeColor="Red" Display="Dynamic"
                                            ControlToValidate="txtPhoneNo1" EnableClientScript="False"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Phone Number:</h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtphoneNo2" runat="server" CssClass="form-control" placeholder="Phone Number"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Email ID:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtemail" runat="server" CssClass="form-control" placeholder="Email ID."></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="A" ErrorMessage="*Required" ForeColor="Red" Display="Dynamic"
                                            ControlToValidate="txtemail" EnableClientScript="False"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Image:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:FileUpload ID="fuphoto" runat="server" />
                                        <asp:HiddenField ID="hiddenforimg" runat="server" />
                                        <asp:RequiredFieldValidator ID="rvimage" runat="server" ErrorMessage="*Required" ValidationGroup="A" ForeColor="Red" Display="Dynamic"
                                            ControlToValidate="fuphoto" EnableClientScript="False"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-1">
                                        <h5>Fathers Name:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtfathersname" runat="server" CssClass="form-control" placeholder="Fathers Name"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rvfathersname" runat="server" ErrorMessage="*Required" ValidationGroup="A" ForeColor="Red" Display="Dynamic"
                                            ControlToValidate="txtfathersname" EnableClientScript="False"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Occupation:</h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddloccupation" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">Self-Employee/Business</asp:ListItem>
                                            <asp:ListItem Value="1">Salaries</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Mobile Number:<span style="color: red">*</span> </h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtcontactno1" runat="server" CssClass="form-control" placeholder="Mobile Number"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rvcontact1" runat="server" ValidationGroup="A" ErrorMessage="*Required" ForeColor="Red" Display="Dynamic"
                                            ControlToValidate="txtcontactno1" EnableClientScript="False"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Phone Number:</h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtcontactno2" runat="server" CssClass="form-control" placeholder="Phone Number"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-1">
                                        <h5>Purpose In Delhi:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlpurpose" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="-1">--Select Purpose--</asp:ListItem>
                                            <asp:ListItem Value="0">Job</asp:ListItem>
                                            <asp:ListItem Value="1">Student</asp:ListItem>
                                            <asp:ListItem Value="2">Internship</asp:ListItem>
                                            <asp:ListItem Value="1">Vacation</asp:ListItem>
                                            <asp:ListItem Value="1">Others</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rvpurpose" runat="server" InitialValue="-1" ValidationGroup="A" ErrorMessage="*Required" ForeColor="Red" Display="Dynamic"
                                            ControlToValidate="ddlpurpose" EnableClientScript="False"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Upload Proof:</h5>
                                    </div>
                                    <div class="col-md-3">
                                        <asp:FileUpload ID="fuproof" runat="server" />
                                        <asp:HiddenField ID="HiddenField1" runat="server" />
                                    </div>
                                    <div class="col-md-2">
                                        <h5>Name of College/Company:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-3">
                                        <asp:TextBox ID="txtlocation" runat="server" CssClass="form-control" TextMode="MultiLine" placeholder="Description"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rvlocation" runat="server" ErrorMessage="*Required" ForeColor="Red" Display="Dynamic"
                                            ControlToValidate="txtlocation" EnableClientScript="False"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="txtdob" EventName="TextChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                        <br />
                        <b style="text-decoration: underline">Permanant Address:</b>
                        <asp:UpdatePanel ID="UpdatePanel3" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                            <ContentTemplate>
                                <div class="row">
                                    <div class="col-md-1">
                                        <h5>Nationality:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlCountry" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="101">India</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>State:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlstate" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlstate_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rstate" runat="server" ValidationGroup="A" InitialValue="0" ErrorMessage="*Required" ForeColor="Red" Display="Dynamic"
                                            ControlToValidate="ddlstate" EnableClientScript="False"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Distt:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddldistt" runat="server" CssClass="form-control">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="A" ErrorMessage="*Required" ForeColor="Red" Display="Dynamic"
                                            ControlToValidate="ddlstate" EnableClientScript="False" InitialValue="0"></asp:RequiredFieldValidator>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Tehsil:</h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txttehsil" runat="server" CssClass="form-control" placeholder="Tehsil"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-1">
                                        <h5>P.S:</h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtPS" runat="server" CssClass="form-control" placeholder="P.S"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Village:</h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtvillage" runat="server" CssClass="form-control" placeholder="Village."></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>H No:</h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txthno" runat="server" CssClass="form-control" placeholder="H No."></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Address ID Proof:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddladdressidproof" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">Voter Card</asp:ListItem>
                                            <asp:ListItem Value="2">Adhar Card</asp:ListItem>
                                            <asp:ListItem Value="3">Driving License</asp:ListItem>
                                            <asp:ListItem Value="4">Passport</asp:ListItem>
                                            <asp:ListItem Value="5">Others</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rvaaddressidproof" runat="server" ErrorMessage="*Required" ForeColor="Red" Display="Dynamic"
                                            ControlToValidate="ddladdressidproof" EnableClientScript="False"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-1">
                                        <h5>Description:</h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtdescriptions" TextMode="MultiLine" runat="server" CssClass="form-control" placeholder="Description."></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Proof Image 1:</h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:FileUpload ID="Upload1" runat="server" />
                                        <asp:HiddenField ID="HiddenField2" runat="server" />
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Proof Image 2:</h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:FileUpload ID="Upload2" runat="server" />
                                        <asp:HiddenField ID="HiddenField3" runat="server" />
                                    </div>
                                    <div class="col-md-3 text-center">
                                        <button type="button" class="btn btn-info" data-toggle="modal" data-target="#myModal">Other Fields</button>
                                    </div>
                                </div>
                                <br />
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlbillingcycle" EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                        <br />
                        <asp:UpdatePanel ID="UpdatePanel4" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                            <ContentTemplate>
                                <b style="text-decoration: underline">Property Detail:</b>
                                <div class="row">
                                    <div class="col-md-1">
                                        Property:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlHostelID" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlHostelID_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-1">
                                        Room Type
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlRoomType" runat="server" Enabled="true" CssClass="form-control" AutoPostBack="true">
                                            <asp:ListItem Value="0">--Room Type--</asp:ListItem>
                                            <%--<asp:ListItem Value="1">AC</asp:ListItem>--%>
                                            <asp:ListItem Value="2">Non AC</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-1">
                                        <h5>Room No:</h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="DdlRoom" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DdlRoom_SelectedIndexChanged" CssClass="form-control">
                                        </asp:DropDownList>
                                        <asp:CheckBox ID="chkfood" Text="&nbsp;Without Food:" OnCheckedChanged="chkfood_CheckedChanged" AutoPostBack="true" runat="server" />
                                    </div>
                                    <div class="col-md-1">
                                        Bed Count
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlbedcount" runat="server" CssClass="form-control">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-1">
                                        Rent:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtrent" runat="server" CssClass="form-control" placeholder="Rent."></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        Security Deposit:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtsecurityDeposit" runat="server" CssClass="form-control" placeholder="Security Deposit."></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        Lease Type
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddllease" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddllease_SelectedIndexChanged">
                                            <asp:ListItem Value="0">--Lease Type--</asp:ListItem>
                                            <asp:ListItem Value="1">Monthly</asp:ListItem>
                                            <asp:ListItem Value="2">Short Stay/Per Day</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-1">
                                        Shifting Date/Joining Date:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtJoiningDate" runat="server" onmouseover="getdate();" AutoPostBack="true" OnTextChanged="ddlbillingcycle_SelectedIndexChanged" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="txtstayingDate" EventName="TextChanged" />
                                <asp:AsyncPostBackTrigger ControlID="DdlRoom" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="chkfood" EventName="CheckedChanged" />
                                <asp:AsyncPostBackTrigger ControlID="txtJoiningDate" EventName="TextChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                        <br />
                        <asp:UpdatePanel ID="UpdatePanel1" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                            <ContentTemplate>
                                <b style="text-decoration: underline">Accounts Detail:</b>
                                <div class="row">
                                    <div class="col-md-1">
                                        Billing Cycle:<span style="color: red">*</span></h5>
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlbillingcycle" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlbillingcycle_SelectedIndexChanged">
                                            <asp:ListItem Value="0">--Select --</asp:ListItem>
                                            <asp:ListItem Value="1">One to One</asp:ListItem>
                                            <asp:ListItem Value="2">Shifting Date 30 Days</asp:ListItem>
                                        </asp:DropDownList>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*Required" ForeColor="Red" Display="Dynamic" ValidationGroup="A"
                                            ControlToValidate="ddlbillingcycle" EnableClientScript="False" InitialValue="0"></asp:RequiredFieldValidator>--%>
                                    </div>
                                    <div class="col-md-1">
                                        Duration Of Stay
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlstay" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="1">Exact Date</asp:ListItem>
                                            <asp:ListItem Value="2">Long Stay</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-1">
                                        Staying Till:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtstayingDate" runat="server" onmouseover="getdate();" AutoPostBack="true" OnTextChanged="txtstayingDate_TextChanged" placeholder="Staying Date" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        Total Rent:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txttotalrent" runat="server" ReadOnly="true" placeholder="Total Rent" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-1">
                                        Discount Period
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlperiod" runat="server" CssClass="form-control" AutoPostBack="true">
                                            <asp:ListItem Value="0">--Select Period--</asp:ListItem>
                                            <asp:ListItem Value="1">One Time</asp:ListItem>
                                            <asp:ListItem Value="2">Monthly</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-1">
                                        Discount Type
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlDiscountType" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlDiscountType_SelectedIndexChanged">
                                            <asp:ListItem Value="0">--Select Discount--</asp:ListItem>
                                            <asp:ListItem Value="1">Amount</asp:ListItem>
                                            <asp:ListItem Value="2">Percentage</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <asp:HiddenField ID="hfdiscountval" runat="server" />
                                    <div class="col-md-1">
                                        Select Discount
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlvalue" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlvalue_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-1">
                                        After Discount
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtafterdiscount" runat="server" CssClass="form-control" placeholder="After Discount"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-1">
                                        Rent Paid:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtrentpaid" runat="server" placeholder="Rent Paid" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtrentpaid_TextChanged"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        Total Deposit
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txttotaldeposit" runat="server" CssClass="form-control" placeholder="Total Deposit"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        Deposit Paid
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtpaiddeposit" runat="server" CssClass="form-control" placeholder="Deposit Paid" AutoPostBack="true" OnTextChanged="txtpaiddeposit_TextChanged"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        Maintenance Charge
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtmaintenancecharge" runat="server" CssClass="form-control">0</asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-1">
                                        Pay Maintenance Charge
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtpaymaintenance" runat="server" CssClass="form-control" placeholder="Enter Amount" AutoPostBack="true" OnTextChanged="txtpaymaintenance_TextChanged"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        Payment Mode
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlpaymentmode" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlpaymentmode_SelectedIndexChanged">
                                            <asp:ListItem Value="0">--Select Mode--</asp:ListItem>
                                            <asp:ListItem Value="1">Cash</asp:ListItem>
                                            <asp:ListItem Value="2">Account</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-1">
                                        By
                                    </div>
                                    <div class="col-md-2">
                                        <asp:DropDownList ID="ddlpayment" runat="server" CssClass="form-control">
                                            <asp:ListItem Value="0">--Select Payment--</asp:ListItem>
                                            <asp:ListItem Value="1">NetBanking</asp:ListItem>
                                            <asp:ListItem Value="2">UPI</asp:ListItem>
                                            <asp:ListItem Value="3">Paytm</asp:ListItem>
                                            <asp:ListItem Value="4">Other</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-md-1">
                                        AC Reading
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtacreading" runat="server" CssClass="form-control" placeholder="AC Reading"></asp:TextBox>
                                    </div>
                                </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="txtpaiddeposit" EventName="TextChanged" />
                                <asp:AsyncPostBackTrigger ControlID="txtrentpaid" EventName="TextChanged" />
                                <asp:AsyncPostBackTrigger ControlID="txtpaymaintenance" EventName="TextChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlbillingcycle" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlDiscountType" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlvalue" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ddlpaymentmode" EventName="SelectedIndexChanged" />
                                <asp:AsyncPostBackTrigger ControlID="txtstayingDate" EventName="TextChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                        <br />
                        <asp:UpdatePanel ID="UpdatePanel5" ChildrenAsTriggers="true" UpdateMode="Conditional" runat="server">
                            <ContentTemplate>
                                <b style="text-decoration: underline">Tenant Bank Details:</b>
                                <div class="row">
                                    <div class="col-md-1">
                                        Account Name
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtacntname" runat="server" placeholder="Account Name" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        Bank Name
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtbank" runat="server" placeholder="Bank Name" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        Branch Name
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtbranchname" runat="server" placeholder="Branch Name" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        Account No.
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtacntno" runat="server" CssClass="form-control" placeholder="Account Number"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-1">
                                        IFSC Code:
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtifsc" runat="server" placeholder="IFSC Code" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        Remark
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtremark" runat="server" CssClass="form-control" TextMode="MultiLine" placeholder="Remarks"></asp:TextBox>
                                    </div>
                                    <div class="col-md-1">
                                        Invoice Number
                                    </div>
                                    <div class="col-md-2">
                                        <asp:TextBox ID="txtinvoicenumber" runat="server" CssClass="form-control" placeholder="Invoice Number"></asp:TextBox>
                                    </div>
                                </div>
                                <br />
                                <div class="row">
                                    <div class="col-md-2" style="display: none">
                                        <div class="col-md-2"></div>
                                        <h5>
                                            <asp:CheckBox ID="chkbilltocompany" runat="server" AutoPostBack="true" Text="Bill To Company" /></h5>
                                        <asp:DropDownList ID="ddlcompany" runat="server" Visible="false" AutoPostBack="true" CssClass="form-control">
                                        </asp:DropDownList>

                                    </div>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="ddlcompany" EventName="SelectedIndexChanged" />
                            </Triggers>
                        </asp:UpdatePanel>
                        <div class="modal-footer" style="background-color: antiquewhite">
                            <asp:Button ID="btnSubmit" runat="server" ValidationGroup="A" CausesValidation="true" Text="Save" CssClass="btn btn-info"
                                OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-info" />
                            <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                        </div>
                        <div class="row hide">
                            <div class="col-md-3 text-center">
                                <button type="button" class="btn btn-info" data-toggle="modal" data-target="#Model">OTP</button>
                            </div>
                        </div>
                        <div class="modal fade" id="Model" role="dialog">
                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header" style="background-color: antiquewhite">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    </div>
                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-md-4">
                                                Enter OTP
                                            </div>
                                            <div class="col-md-4">
                                                <asp:TextBox ID="txtotp" runat="server" CssClass="form-control"></asp:TextBox>
                                                <asp:Label ID="lblmsg" runat="server"></asp:Label>
                                                <asp:LinkButton Style="float: right;" ID="lblresendotp" runat="server" OnClick="lblresendotp_Click">Resend OTP</asp:LinkButton>
                                                <br />
                                                <asp:HiddenField ID="hdnid" runat="server" />
                                                <asp:Button ID="btnVerifyOTP" CssClass="btn btn-primary" CommandName="verify" CommandArgument='<%# Eval("NewJoiningID") %>' runat="server" OnClick="btnVerifyOTP_Click" Text="Verify OTP"></asp:Button>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="modal-footer" style="background-color: antiquewhite">
                                        <div class="row">
                                            <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="modal fade" id="Model1" role="dialog">
                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header" style="background-color: antiquewhite">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    </div>
                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-md-12" id="dvtermcondition" runat="server">
                                 
                                            </div>
                                          
                                        </div>
                                        <div class="row">
                                          <div class="col-md-2">
                                                <asp:CheckBox ID="chk" runat="server" CssClass="form-control" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" />
                                            </div>
                                            </div>
                                    </div>
                                    <div class="modal-footer" style="background-color: antiquewhite">
                                        <div class="row">
                                            <button type="button" class="btn btn-danger" data-dismiss="modal">Close</button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        function showmodal() {
            $('#myModal').modal('show');
        }
        function showmodal1() {
            $('#Model').modal('show');
        }
        function showmodal2() {
            $('#Model1').modal('show');
        }


    </script>
    <script type="text/javascript">

        function showAnnexurePomodal() {
            $('#AnnexurePomodal').modal('show');
        }

        function hideAnnexurePomodal() {
            $('#AnnexurePomodal').modal('hide');
        }

        function getdate() {

            $("#<%=txtJoiningDate.ClientID%>").datepicker({
                //startDate: '-0d',
                todayHighlight: true,
                format: "dd/mm/yyyy"
            });
            $("#<%=txtstayingDate.ClientID%>").datepicker({
                todayHighlight: true,
                format: "dd/mm/yyyy"
            });
            $("#<%=txtdob.ClientID%>").datepicker({
                todayHighlight: true,
                format: "dd/mm/yyyy"
            });
        }
    </script>
    <style>
        .gridscroll {
            overflow-x: auto;
        }
    </style>
</asp:Content>

