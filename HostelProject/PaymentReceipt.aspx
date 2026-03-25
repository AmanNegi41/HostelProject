<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeBehind="PaymentReceipt.aspx.cs" Inherits="PaymentReceipt" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <title>Payment Receipt</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">

    <!-- <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.0/css/bootstrap.min.css" integrity="sha384-9gVQ4dYFwwWSjIDZnLEWnxCjeSWFphJiwGPXr1jddIhOegiu1FwO5qRGvFXOdJZ4" crossorigin="anonymous">
   

		<script src="https://stackpath.bootstrapcdn.com/bootstrap/4.0/js/bootstrap.min.js" integrity="sha384-uefMccjFJAIv6A+rW+L4AHf99KvxDjWSu1z9VI8SKNVmz4sk7buKt/6v9KI65qnm" crossorigin="anonymous"></script> -->
    <link href="css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <link href="Content/bootstrap-datepicker.css" rel="stylesheet" type="text/css" />
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/2.0.2/jquery.min.js"></script>
    <script src="js/bootstrap.min.js" type="text/javascript"></script>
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

        .divline {
            display: inline-block;
            width: 651px;
            border-bottom: dotted 1px black;
        }
    </style>


</head>

<body>
    <form id="form1" runat="server">
        <br />

        <table class="width first">
            <h5 style="font-size: 18px;">Book My Bed (A unit of Reknown Business Solution Pvt. Ltd.)<br>
            </h5>

            <tr>
                <td><b>j-24, South Extension Part-1, New Delhi - 110049</b></td>
            </tr>
            <tr>
                <td><b>Tel. : 011-24636007</b></td>
            </tr>
        </table>
        <br />
        <table class="width" style="line-height: 2.0">
            <tbody>

                <tr>
                    <td>Receipt No.
                  &nbsp;&nbsp;&nbsp; 
                    <asp:Label ID="lblreceiptno" runat="server"></asp:Label>
                    </td>
                    <td>&nbsp;
                    </td>
                    <td>Date:</td>
                    <td>
                        <asp:Label ID="lbldate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>Received From :
                                       &nbsp;&nbsp;&nbsp; 
                    <div class="divline">
                        <asp:Label ID="lblreceivedfrom" runat="server"></asp:Label>
                    </div>
                    </td>
                </tr>
                <tr>
                    <td>the amount of Rs.
                      &nbsp;&nbsp;&nbsp; 
                      <div style="display: inline-block; width: 642px; border-bottom: dotted 1px black;">
                          <asp:Label ID="lblamount" runat="server"></asp:Label>
                      </div>
                    </td>
                </tr>
                <tr>
                    <td>towards the Payment of
                      &nbsp;&nbsp;&nbsp; 
                        <div style="display: inline-block; width: 606px; border-bottom: dotted 1px black;">
                            <asp:Label ID="lblpaymentof" runat="server"></asp:Label>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>For the Property
                      &nbsp;&nbsp;&nbsp; 
                        <div class="divline">
                            <asp:Label ID="lblproperty" runat="server"></asp:Label>
                        </div>
                    </td>
                </tr>
                <tr id="trrent" runat="server">
                    <td>Rent Period From
                      &nbsp;&nbsp;&nbsp; 
                        <div style="display: inline-block; width: 642px; border-bottom: dotted 1px black;">
                            <asp:Label ID="lblrentperiod" runat="server"></asp:Label>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>Cheque No.:
                      &nbsp;&nbsp;&nbsp; 
                        <div style="display: inline-block; width: 675px; border-bottom: dotted 1px black;">
                            <asp:Label ID="lblchequeno" runat="server"></asp:Label>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>Received by :
                      &nbsp;&nbsp;&nbsp; 
                        <div style="display: inline-block; width: 668px; border-bottom: dotted 1px black;">
                            <asp:Label ID="lblreceivedby" runat="server"></asp:Label>
                        </div>
                    </td>
                </tr>
            </tbody>
        </table>

        <br />
        <table class="width">

            <tr>
                <td style="width: 50%"><b>Note:
                              Without one month notice security amount will be forfeited & will not be given back under any circumstances. </b></td>
                <td style="float: right"><b style="font-size: 12px">For:</b><b style="font-size: 14px">Book My Bed (A unit of Reknown Business Solution Pvt. Ltd.)</b></td>
            </tr>

        </table>
        <br />
        <center>
     <input id="btnprint" onclick="gotoprint();" type="button" value="Print" style="font-size: large" /><br />
              </center>
    </form>
</body>
</html>
<script type="text/javascript" src="Scripts/bootstrap-datepicker.js"></script>

<script type="text/javascript">

    function gotoprint() {
        var button = document.getElementById("btnprint");
        button.style.visibility = 'hidden';
        window.print();
        button.style.visibility = 'visible';
    }
</script>
