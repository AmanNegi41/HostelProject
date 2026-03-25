<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EnrollmentPrint.aspx.cs" Inherits="EnrollmentPrint" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <title>Admission Form</title>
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
            /*text-align: center;
            /*text-transform: uppercase;*/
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
    <form id="form1" runat="server">
        <table class="width">
             <tr>&nbsp;</tr>
            <tr>&nbsp;</tr><tr>&nbsp;</tr><tr>&nbsp;</tr>
            <tr>&nbsp;</tr><tr>&nbsp;</tr>
            <tr>&nbsp;</tr><tr>&nbsp;</tr>
            <tr>&nbsp;</tr><tr>&nbsp;</tr>
            <tr>&nbsp;</tr><tr>&nbsp;</tr>
            <tr>&nbsp;</tr><tr>&nbsp;</tr>
            <tr>&nbsp;</tr><tr>&nbsp;</tr>
            <tr>&nbsp;</tr><tr>&nbsp;</tr>
            <tr>&nbsp;</tr><tr>&nbsp;</tr>
            <tr>&nbsp;</tr><tr>&nbsp;</tr>
            <tr>&nbsp;</tr><tr>&nbsp;</tr>
            <center>
        <h1>Enrollment Form</h1>
            </center>
            <tr>&nbsp;</tr><tr>&nbsp;</tr>
             <tr>&nbsp;</tr><tr>&nbsp;</tr> 
            <tr>&nbsp;</tr><tr>&nbsp;</tr> 
            <tr>&nbsp;</tr><tr>&nbsp;</tr>
             <tr>&nbsp;</tr><tr>&nbsp;</tr> 
            <tr>&nbsp;</tr><tr>&nbsp;</tr> 
            <tr>&nbsp;</tr><tr>&nbsp;</tr>
            <tr>&nbsp;</tr><tr>&nbsp;</tr> 
            <tr>&nbsp;</tr><tr>&nbsp;</tr>
            <tr>&nbsp;</tr><tr>&nbsp;</tr> 
            <tr>&nbsp;</tr><tr>&nbsp;</tr>
            <tr>&nbsp;</tr><tr>&nbsp;</tr> 
            <tr>&nbsp;</tr><tr>&nbsp;</tr>            
            <tr>
                <td>S. No. <asp:Label ID="lblsno1" runat="server" Text="label"></asp:Label></td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>                
                <td style="float: right">Dated.......<asp:Label ID="lbldate1" runat="server" Text="label"></asp:Label>.....</td>
            </tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>

            <tr>
                <td colspan="4">
                    <h4 style="padding-left: 372px;">Personal Details</h4>
                    <div style="border: solid 1px black; margin-top: -54px; height: 190px; width: 165px; float: right">
                        <asp:Image ID="img1" runat="server" Width="165px" Height="190px" />
                     </div>
                    <p>
                        Name : .............................<asp:Label ID="lblname" runat="server" Text="label"></asp:Label>................... D.O.B:...........................<asp:Label ID="lbldob" runat="server" Text="label"></asp:Label>.......................       
                      ....................Gender................... <asp:Label ID="lblgender" runat="server" Text="label"></asp:Label>......................................................... Purpose in Delhi :
                    <asp:CheckBox ID="cbjob" runat="server" Text="&nbsp;Job" />&nbsp;&nbsp;&nbsp;
                        <asp:CheckBox ID="cbstudent" runat="server" Text="&nbsp;Student" />
                    </p>
                    <p>
                        Working / Studying (Where)...................... <asp:Label ID="lblwhere" runat="server" Text="label"></asp:Label>......................................
                    </p>
                    <p>
                        Father's Name:........................... <asp:Label ID="lblfathersname" runat="server" Text="label"></asp:Label>.....................................................................................................
                    </p>
                    <p>
                        Permenant Address:........................... HNo:<asp:Label ID="lblhno" runat="server" Text="label"></asp:Label>...................................................Village:<asp:Label ID="lblvillage" runat="server" Text="label"></asp:Label>........................................
                    </p>
                    <p>
                        Distt..............................<asp:Label ID="lbldist" runat="server" Text="label"></asp:Label>...............................State:................................<asp:Label ID="lblstate" runat="server" Text="label"></asp:Label>.................Nationality.....................<asp:Label ID="lblnationality" runat="server" Text="label"></asp:Label>.............................
                    <p>
                    I.D. Proof Provided ..........................<asp:Label ID="lblidproof" runat="server" Text="label"></asp:Label>........................................................................................................
                    </p>
                    <p>
                        Contact : Mob.: ...............<asp:Label ID="lblcontact" runat="server" Text="label"></asp:Label>................................... Father's No....................<asp:Label ID="lblfathersno" runat="server" Text="label"></asp:Label>................................... Home...................<asp:Label ID="lblhome" runat="server"></asp:Label>..............................................................
                    </p>
                    <p>
                        Email I.D. : ....................<asp:Label ID="lblemail" runat="server" Text="label"></asp:Label>........................................................................................................................................................................................
                    </p>
                    <p>
                        Name of Mediator/Property Dealer (If Any)....................<asp:Label ID="lblmediator" runat="server" ></asp:Label>.......................................................................................................................................
                    </p>
                </td>
            </tr>
            <tr>
                <td></td>
            </tr>          
        </table>
        <hr />
        <table class="width">
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <tr>&nbsp;</tr>
            <center>
        <h1>Accomodation
        </h1>
            </center>

            <tr>
                <td colspan="4">
                    <p>
                        Address of Accommodation : .......................<asp:Label ID="lbladdress" runat="server" Text="label"></asp:Label>......................................................................................
                    </p>
                    <p>
                       Room No ...........<asp:Label ID="lblroomno" runat="server" Text="label"></asp:Label>..............................Seater: 2  <asp:CheckBox ID="cb2" runat="server" Text="&nbsp;" />&nbsp;&nbsp;&nbsp;
                        3<asp:CheckBox ID="cb3" runat="server" Text="&nbsp;" />&nbsp;&nbsp;4<asp:CheckBox ID="cb4" runat="server" Text="&nbsp;" />&nbsp;&nbsp;Non Ac Room.......<asp:CheckBox ID="cbnonac" runat="server" Text="&nbsp;" />...... Ac Room.........<asp:CheckBox ID="cbacroom" runat="server" Text="&nbsp;" />.................
                    </p>
                    <p>
                        Rent Start Date ................<asp:Label ID="lblrentstartdate" runat="server" Text="label"></asp:Label>........................Monthly Basis....<asp:CheckBox ID="cbmonth" runat="server" Text="&nbsp;" />........Per Day Basis..........<asp:CheckBox ID="cbperday" runat="server" Text="&nbsp;" />............(AC)Reading.....<asp:Label ID="lblacreading" runat="server"></asp:Label>..........
                    </p>
                    <p>
                        Expected Duration Of Stay..........<asp:Label ID="lbldurationstay" runat="server"></asp:Label>............................. Accommodation Shown By.........................<asp:Label ID="lblaccommodationshown" runat="server"></asp:Label>....................................
                    </p>
                    <p>
                     &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Rent Amount :...................<asp:Label ID="lblrentamount" runat="server" Text="label"></asp:Label>................Receipt No..................<asp:Label ID="lblreceiptno" runat="server" Text="label"></asp:Label>...................
                    </p>
                    <p>
                     &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Security Amount:.....................<asp:Label ID="lblsecurityamount" runat="server" Text="label"></asp:Label>...........................................................
                    </p>
                    <p>
                     &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Total Amount: ..........................<asp:Label ID="lbltotalamount" runat="server" Text="label"></asp:Label>........................................................
                    </p>
                    <p>
                    Signature &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Authorized Signature &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  Paid Amount :...............<asp:Label ID="lblpaidamount" runat="server" Text="label"></asp:Label>.....................Date.................<asp:Label ID="lbldate" runat="server" Text="label"></asp:Label>.........................
                    </p>
                    <p>
                     &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Balance Amount   ...........<asp:Label ID="lblbalanceamount" runat="server"></asp:Label>...................................................................
                    </p>
                </td>
            </tr>
        </table>
        <br />
           <center class="no-print">
     <input id="printbtn"  onclick="gotoprint();" type="button" value="Print" style="font-size: large" /><br />
              </center>
    </form>
</body>
</html>
          <script type="text/javascript">
              function gotoprint() {
                     var button = document.getElementById("printbtn");
                  button.style.visibility = 'hidden';                 
                  window.print();
                  button.style.visibility = 'visible';
              }
    </script>


