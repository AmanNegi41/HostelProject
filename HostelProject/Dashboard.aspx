<%@ Page Title="" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="_Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="content-header">
        <h1>Dashboard</h1>
        <ol class="breadcrumb">
            <li><a href="#"><i class="fa fa-dashboard"></i>Home</a></li>
            <li class="active">Dashboard</li>
        </ol>
    </section>

    <!-- Main content -->
    <section class="content">
        <div class="row">
            <div class="col-md-4">
                <div class="box">
                    <div class="box-header">
                        <h3 class="box-title">Occupancy Details</h3>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <table class="table table-bordered">
                            <tbody>
                                <tr>
                                    <th>Task</th>
                                    <th style="width: 40px">&nbsp;</th>
                                </tr>
                                <tr>
                                    <td>Total Beds</td>
                                    <td><span class="badge bg-red">
                                        <asp:Label ID="lblTotalBed" runat="server" Text="Label"></asp:Label></span>
                                      <a href='ShowBedStatus.aspx?Temp=Totalbed' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                       </a>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Beds Occupied:   
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblBedsOccupied" runat="server" Text="Label"></asp:Label></span>
                                     <a href='ShowBedStatus.aspx?Temp=occupied' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>
                                        </td>
                                </tr>
                                <tr>
                                    <td>Empty Beds:   
                                    </td>
                                    <td><span class="badge bg-light-blue">
                                        <asp:Label ID="lblEmptyBeds" runat="server" Text="Label"></asp:Label></span>
                                     <a href='ShowBedStatus.aspx?Temp=Empty' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>
                                        </td>
                                </tr>
                                <tr>
                                    <td>Occupancy Rate:   
                                    </td>
                                    <td><span class="badge bg-green">
                                        <asp:Label ID="lblOccupancyRate" runat="server" Text="Label"></asp:Label></span></td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                    <div class="box-footer clearfix">
                    </div>
                </div>
            </div>
            <div class="col-md-4">
                <div class="box">
                    <div class="box-header">
                        <h3 class="box-title">Collection Details</h3>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <table class="table table-bordered">
                            <tbody>
                                <tr>
                                    <th>Total Rent:   
                                    </th>
                                    <th style="width: 40px">
                                        <asp:Label ID="lblTotalRent" runat="server" Text="0.0"></asp:Label>
                                      <a href='CollectionList.aspx?temp=TodayDeliveryBind' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>                                   
                                        </th>
                                </tr>
                                <tr>
                                    <td>Rent Collected:   
                                    </td>
                                    <td><span class="badge bg-red">
                                        <asp:Label ID="lblRentCollected" runat="server" Text="0.0"></asp:Label></span>
                                        <a href='CollectionList.aspx?temp=TodayDeliveryBind' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>                                                                         
                                    </td>
                                </tr>
                                <tr>
                                    <td>Balance Still to Collected:   
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblBalanceStillCollected" runat="server" Text="Label"></asp:Label></span></td>
                                </tr>
                                <tr>
                                    <td>Collection Rate:                          
                                    </td>
                                    <td><span class="badge bg-light-blue">
                                        <asp:Label ID="lblCollectionRate" runat="server" Text="Label"></asp:Label></span></td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                    <div class="box-footer clearfix">
                    </div>
                </div>
            </div>
            <div class="col-md-4">
                <div class="box">
                    <div class="box-header">
                        <h3 class="box-title">Security Deposits Details</h3>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <table class="table table-bordered">
                            <tbody>
                                <tr>
                                    <th>Old Security Deposits:                          
                                    </th>
                                    <th style="width: 40px">
                                        <asp:Label ID="lblTotalSecurityDeposties" runat="server" Text="0.0"></asp:Label>
                                            <a href='ShowTenantSecurity.aspx?Temp=OldSecurity' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>   
                                      </th>
                                </tr>
                                <tr>
                                    <td>Current Security Deposits:                        
                                    </td>
                                    <td><span class="badge bg-red">
                                        <asp:Label ID="lblNewSecurityDeposites" runat="server" Text="0.0"></asp:Label></span>
                                               <a href='ShowTenantSecurity.aspx?Temp=CurrentSecurity' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>                                     
                                    </td>
                                </tr>
                                <tr>
                                    <td>Total Deposit Received:   
                                    </td>
                                    <td><span class="badge bg-yellow">
                                   <asp:Label ID="lbltotalDepositeReceived" runat="server" Text="0.0"></asp:Label></span>
                                     <a href='ShowTenantSecurity.aspx?Temp=TotalDeposit' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>                                   
                                    </td>
                                </tr>
                                <tr>
                                    <td>Balance Left to Collect:                       
                                    </td>
                                    <td><span class="badge bg-light-blue">
                                        <asp:Label ID="lblBalanceLeftCollect" runat="server" Text="0.0"></asp:Label></span>
                                     <a href='ShowTenantSecurity.aspx?Temp=BalanceLeft' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>                                   
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                    <div class="box-footer clearfix">
                    </div>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-md-4">
                <div class="box">
                    <div class="box-header">
                        <h3 class="box-title">DayBook Details</h3>
                    </div>
                    <div class="box-body">
                        <table class="table table-bordered">
                            <tbody>
                                <tr>
                                    <th>Task</th>
                                    <th style="width: 40px">&nbsp;</th>
                                </tr>
                                <tr>
                                    <td>Todays Collection: 
                                        <br />
                                        In cash
                                        <br />
                                        In Account
                                    </td>
                                    <td><span class="badge bg-red">
                                        <asp:Label ID="lblTodaysCollection" runat="server" Text="0.0"></asp:Label></span>
                                  <a href='collectionlist.aspx?ID=TodayDeliveryBind' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i></a>                                   
                                        <br />
                                        <span class="badge bg-blue">
                                            <asp:Label ID="lbltodaycollectioncash" runat="server" Text="0.0"></asp:Label></span>
                                      <a href='collectionList.aspx?ID=TodayDeliveryBind' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>                                   
                                        <br />
                                        <span class="badge bg-green">
                                            <asp:Label ID="lbltodaycollectionaccount" runat="server" Text="0.0"></asp:Label></span>
                                   <a href='collectionlist.aspx?ID=TodayDeliveryBind' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>                                   
                                    </td>
                                </tr>
                                <tr>
                                    <td>Today Expenses:
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblTodaysExpences" runat="server" Text="0.0"></asp:Label></span></td>
                                </tr>
                                <tr>
                                    <td>Balance: 
                                    </td>
                                    <td><span class="badge bg-light-blue">
                                        <asp:Label ID="lblBalance" runat="server" Text="0.0"></asp:Label></span></td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                    <div class="box-footer clearfix">
                    </div>
                </div>
            </div>

            <div class="col-md-4">
                <div class="box">
                    <div class="box-header">
                        <h3 class="box-title">Billing Status of tenants Details   </h3>
                    </div>
                    <div class="box-body">
                        <table class="table table-bordered">
                            <tbody>
                                <tr>
                                    <th>Task</th>
                                    <th style="width: 40px">&nbsp;</th>
                                </tr>
                                <tr>
                                    <td>Total Tenant Basis Month
                                    </td>
                                    <td><span class="badge bg-red">
                                        <asp:Label ID="lbltotalTenantBsedMonth" runat="server" Text="0"></asp:Label></span>
                                     <a href='ShowTenants.aspx?Temp=Monthly' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>                                                                                                            
                                    </td>
                                </tr>
                                <tr>
                                    <td>Short Stay
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblShortstay" runat="server" Text="0"></asp:Label></span>
                              <a href='ShowTenants.aspx?Temp=Short' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>                                   
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                    <div class="box-footer clearfix">
                    </div>
                </div>
            </div>

            <div class="col-md-4">
                <div class="box">
                    <div class="box-header">
                        <h3 class="box-title">Complaints Details</h3>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <table class="table table-bordered">
                            <tbody>
                                <tr>
                                    <th>Task</th>
                                    <th style="width: 40px">&nbsp;</th>
                                </tr>
                                <tr>
                                    <td>Total Complaints:   
                                    </td>
                                    <td><span class="badge bg-red">
                                        <asp:Label ID="lblTotalComplaints" runat="server" Text="0"></asp:Label></span>
                                    <a href='ShowComplaints.aspx?Temp=Total' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>                                                                                                            
                                    </td>
                                </tr>
                                <tr>
                                    <td>Solved:                      
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblSolved" runat="server" Text="0"></asp:Label></span>  
                                          <a href='ShowComplaints.aspx?Temp=Solved' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>                                                                                                                                                                         
                                    </td>
                                </tr>
                                <tr>
                                    <td>Pending:                                             
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblPending" runat="server" Text="0"></asp:Label></span>
                                          <a href='ShowComplaints.aspx?Temp=Pending' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>                                  
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-4">
                <div class="box">
                    <div class="box-header">
                        <h3 class="box-title">In and Out Details    </h3>
                    </div>
                    <div class="box-body">
                        <table class="table table-bordered">
                            <tbody>
                                <tr>
                                    <th>Task</th>
                                    <th style="width: 40px">&nbsp;</th>
                                </tr>
                                <tr>
                                    <td>New Joining:                       
                                    </td>
                                    <td><span class="badge bg-red">
                                        <asp:Label ID="lblNewJoining" runat="server" Text="Label"></asp:Label></span>
                                          <a href='Tenantjoining.aspx?Temp=TodayDeliveryBind' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Booking:                      
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblBooking" runat="server" Text="Label"></asp:Label></span>
                                              <a href='Tenantjoining.aspx?Temp=TodayDeliveryBind' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Moved Out:   
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblMovedOut" runat="server" Text="Label"></asp:Label></span>
                                     <a href='Tenantjoining.aspx?Temp=TodayDeliveryBind' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
            <div class="col-md-4">
                <div class="box">
                    <div class="box-header">
                        <h3 class="box-title">Documentation Details</h3>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body">
                        <table class="table table-bordered">
                            <tbody>
                                <tr>
                                    <th>Task</th>
                                    <th style="width: 40px">&nbsp;</th>
                                </tr>
                                <tr>
                                    <td>Total KYC
                                    </td>
                                    <td><span class="badge bg-red">
                                        <asp:Label ID="lblTotalKYC" runat="server" Text="Label"></asp:Label></span>
                                      <a href='Tenantjoining.aspx?Temp=TodayDeliveryBind' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Submit KYC 
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblSubmitKYC" runat="server" Text="Label"></asp:Label></span>
                                   <a href='Tenantjoining.aspx?Temp=TodayDeliveryBind' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>                                    
                                    </td>
                                </tr>
                                <tr>
                                    <td>Pending KYC                    
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblPendingKYC" runat="server" Text="Label"></asp:Label></span>
                                        <a href='Tenantjoining.aspx?Temp=TodayDeliveryBind' class="small-box-footer"><i class="fa fa-arrow-circle-right"></i>             
                                     </a>                                 
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
            <div class="col-md-4">
                <div class="box">
                    <div class="box-header">
                        <h3 class="box-title">Police Verification Details   </h3>
                    </div>
                    <div class="box-body">
                        <table class="table table-bordered">
                            <tbody>
                                <tr>
                                    <td>Total Police Verification                    
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblTotalPoliceVerification" runat="server" Text="Label"></asp:Label></span>
                                    </td>
                                </tr>
                                <tr>
                                    <td>Submit Police Verification:                        
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblSubmitPoliceVerification" runat="server" Text="Label"></asp:Label></span></td>
                                </tr>
                                <tr>
                                    <td>Pending Police Verification                  
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblPendingPoliceVerification" runat="server" Text="Label"></asp:Label></span></td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-md-4">
                <div class="box">
                    <div class="box-header">
                        <h3 class="box-title">Servant Verification Details   </h3>
                    </div>
                    <div class="box-body">
                        <table class="table table-bordered">
                            <tbody>
                                <tr>
                                    <td>Total Servant Verfication                    
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblTotalServantVerfication" runat="server" Text="Label"></asp:Label></span></td>
                                </tr>
                                <tr>
                                    <td>Submit Servant Verfication                    
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblSubmitServantVerfication" runat="server" Text="Label"></asp:Label></span></td>
                                </tr>
                                <tr>
                                    <td>Pending Servant Verfication                    
                                    </td>
                                    <td><span class="badge bg-yellow">
                                        <asp:Label ID="lblPendingServantVerfication" runat="server" Text="Label"></asp:Label></span></td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>



    </section>


</asp:Content>

