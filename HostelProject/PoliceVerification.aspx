<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeBehind="PoliceVerification.aspx.cs" Inherits="PoliceVerification" %>
<!DOCTYPE html>
<html lang="en">
<head>
    <title>Police Verification</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">

    <!-- <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.0/css/bootstrap.min.css" integrity="sha384-9gVQ4dYFwwWSjIDZnLEWnxCjeSWFphJiwGPXr1jddIhOegiu1FwO5qRGvFXOdJZ4" crossorigin="anonymous">
   

		<script src="https://stackpath.bootstrapcdn.com/bootstrap/4.0/js/bootstrap.min.js" integrity="sha384-uefMccjFJAIv6A+rW+L4AHf99KvxDjWSu1z9VI8SKNVmz4sk7buKt/6v9KI65qnm" crossorigin="anonymous"></script> -->
    <style type="text/css">
        table {
            border-spacing: 0;
        }

        .width {
            width: 900px;
            margin: 0px auto;
        }

        td {
            vertical-align: top;
        }

        .text-uppercase {
            text-transform: uppercase;
        }

        h5, span {
            text-align: center;
            text-transform: uppercase;
            /*text-decoration: underline;*/
        }

        .first td {
            text-transform: uppercase;
        }

        .sec td {
            text-transform: uppercase;
            padding: 3px;
            border: 1px solid;
            border-bottom: 0;
            border-left: 0;
        }

            .sec td:nth-child(1) {
                width: 35%;
                border: 1px solid;
                border-bottom: 0;
            }

        .sec text-decoration: none;:nth-child(2) {
            width: 75%;
            border: 1px solid;
            border-bottom: 0;
            border-left: 0;
        }

        .bor-b {
            border-bottom: 1px solid !important;
        }


        .third td {
            padding: 3px;
        }

            .third td:nth-child(1) {
                width: 35%;
                border: 1px solid;
                border-bottom: 0;
            }

            .third td:nth-child(2) {
                width: 45%;
                border: 1px solid;
                border-bottom: 0;
                border-left: 0;
                text-transform: uppercase;
            }

            .third td:nth-child(3) {
                width: 20%;
                border: 1px solid;
                border-bottom: 0;
                border-left: 0;
            }

        .bor-b {
            border-bottom: 1px solid !important;
        }

        .new td:nth-child(1) {
            text-transform: initial;
        }

        .new td:nth-child(2) {
            text-transform: uppercase;
            border-top: 1px solid;
        }


        .span1 span {
            text-transform: initial;
            text-decoration: none;
            padding: 10px 40px;
        }

        .num td {
            border: 1px solid transparent !important;
            text-transform: initial !important;
        }

        .fourth td {
            text-transform: uppercase;
            padding: 3px;
            border: 1px solid;
            border-bottom: 0;
            border-left: 0;
        }

            .fourth td:nth-child(1) {
                width: 35%;
                border: 1px solid;
                border-bottom: 0;
            }
    </style>


</head>

<body>
    <table class="width first">
        <h5>delhi police<br>
            <span>(format for verification of tenant)</span>
        </h5>

        <tr>
            <td>p.s.k.m.pur</td>
            <td>beat no.</td>
            <td>south distt.</td>
        </tr>
    </table>

    <table class="width sec" style="border-bottom: solid 1px black">
        <h5>particular of lanloard</h5>
        <tbody>

            <tr>
                <td>name & parent landlord</td>
                <td>
                    <asp:Label ID="lblname" runat="server" Text="Gagan Malik"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>residence address of landlord/owner</td>
                <td>
                  <asp:Label ID="lbladdress" runat="server" Text="J-24 South Extension-1"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>contact number</td>
                <td>
                         <asp:Label ID="lblcontact" runat="server" Text="011-24636007"></asp:Label>
                </td>
              </tr>
        </tbody>
    </table>

    <table class="width third">
        <h5>particular of tenant<br>
            (all particulars in capital letters)</h5>
        <tbody>

            <tr>
                <td>Whom Premises Let out(i.e present residential address)</td>
                <td>J-24 R.No-5,South Extension  New Delhi 110049</td>
                <td rowspan="5"> <asp:Label ID="lblimage" runat="server" CssClass="form-control"></asp:Label>
                          <asp:Image ID="img1" runat="server" Width="175px" Height="210px" />
                </td>
                <td>
                 </td>
            </tr>
            <tr>
                <td>Name of Tenant</td>
                <td>
                    <asp:Label ID="lbltenantname" runat="server" Text="Label" CssClass="form-control"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>father's Name</td>
                <td>
               <asp:Label ID="lblFathersname" runat="server" Text="Label" CssClass="form-control"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>Occupation with details of Office(with Phone No & ID Card Copy)</td>
                <td>
                    <asp:Label ID="lbloccupation" runat="server" Text="label" CssClass="form-control"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>Previous Residence Address(with date of leave)</td>
                <td></td>
            </tr>


        </tbody>
    </table>
    <table class="width sec new" style="margin-bottom: 50px;">

        <tbody>

            <tr>
                <td>Complete Permanent Address</td>
                <td>
                    <table width="100%" class="num">
                        <tbody>
                            <tr>
                                <td>Village :  <asp:Label ID="lblvillage" runat="server" Text="label" CssClass="form-control"></asp:Label></td>
                                <td>H.NO : <asp:Label ID="lblhno" runat="server" Text="label" CssClass="form-control"></asp:Label></td>                               
                                <td>P.S :<asp:Label ID="lblps" runat="server" Text="label" CssClass="form-control"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>Tehsil :<asp:Label ID="lbltehsil" runat="server" Text="label" CssClass="form-control"></asp:Label>:</td>
                                <td>Distt :<asp:Label ID="lbldist" runat="server" Text="label" CssClass="form-control"></asp:Label></td>
                                <td>State :<asp:Label ID="lblstate" runat="server" Text="label" CssClass="form-control"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>Nationality :<asp:Label ID="lblNationality" runat="server" Text="label" CssClass="form-control"></asp:Label></td>
                                <td>Phone :<asp:Label ID="lblphone" runat="server" Text="label" CssClass="form-control"></asp:Label></td>
                            </tr>
                        </tbody>
                    </table>
                </td>
            </tr>
            <tr>
                <td>Family Details(who resides with tenant)</td>
                <td class="span1">
                    <span>Name</span>
                    <span>Relation</span>
                    <span>Name</span>
                    <span>Relation</span>
                </td>

            </tr>
            <tr>
                <td></td>
                <td>
                    <table width="100%" class="num">
                        <tbody>
                            <tr>
                                <td>1)</td>
                                <td>2)</td>
                            </tr>
                            <tr>
                                <td>3)</td>
                                <td>4)</td>
                            </tr>
                            <tr>
                                <td>5)</td>
                                <td>6)</td>
                            </tr>
                        </tbody>
                    </table>
                </td>
            </tr>
            <tr>
                <td>Description of tenant</td>
                <td>
                    <table width="100%" class="num">
                        <tbody>
                            <tr>
                                <td>Height :<asp:Label ID="lblheight" runat="server" Text="label" CssClass="form-control"></asp:Label></td>
                                <td>Weight :<asp:Label ID="lblweight" runat="server" Text="label" CssClass="form-control"></asp:Label></td>
                                <td>Age/D.O.B :<asp:Label ID="lblage" runat="server" Text="label" CssClass="form-control"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>Eyes :<asp:Label ID="lbleyes" runat="server" Text="label" CssClass="form-control"></asp:Label></td>
                                <td>Hair :<asp:Label ID="lblhair" runat="server" Text="label" CssClass="form-control"></asp:Label></td>
                                <td>Face :<asp:Label ID="lblface" runat="server" Text="label" CssClass="form-control"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>Complexion :<asp:Label ID="lblcomplexion" runat="server" Text="label" CssClass="form-control"></asp:Label></td>
                                <td>Sex :<asp:Label ID="lblsex" runat="server" Text="label" CssClass="form-control"></asp:Label></td>
                            </tr>
                        </tbody>
                    </table>
                </td>
            </tr>
            <tr>
                <td>Details of identical Proof (Permanent add.)Attach with the form duly attested</td>
                <td>(Vote Card/Ration Card/D.L./Passport/Arms License/Bonafide/Certificate only)</td>
            </tr>
            <tr>
                <td class="bor-b">Identification mark</td>
                <td class="bor-b"><asp:Label ID="lblmark" runat="server" Text="label" CssClass="form-control"></asp:Label></td>
            </tr>

        </tbody>
    </table>
    <table class="width fourth">

        <tbody>
            <tr>
                <td height="72px"></td>
                <td height="72px" class=""></td>
                <td height="72px"></td>
            </tr>
            <tr>
                <td class="bor-b">Signature of Mediator/Property Dealer (with Name & stamp) land /owner</td>
                <td class="bor-b">Signature of Tenant(with L.T.I/R.T.I)</td>
                <td class="bor-b">Signature of Land Lord</td>
            </tr>    
        </tbody>
    </table>
   <br />
        <center>
     <input id="btnprint" onclick="gotoprint();" type="button" value="Print" style="font-size: large" /><br />
              </center>
      
  </body>
</html>

          <script type="text/javascript">
              function gotoprint() {
                  var button = document.getElementById("btnprint");
                  button.style.visibility = 'hidden';
                  window.print();
                  button.style.visibility = 'visible';
              }
    </script>