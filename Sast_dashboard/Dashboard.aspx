<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="Dashboard" %>
<meta name="viewport" content="width=device-width, initial-scale=1.0"><script src="JavaScript/jquery.min.js"></script>
<script src="JavaScript/bootstrap.min.js"></script>
<link href="~/favicon.ico" rel="shortcut icon" type="image/x-icon" />
  
<link href="css/custom.min.css?V1.1" rel="stylesheet" />
<%--<link href="https://fonts.googleapis.com/css?family=Nunito:200,300,400,600,700,900" rel="stylesheet">--%>
<link href="https://maxcdn.bootstrapcdn.com/font-awesome/4.7.0/css/font-awesome.min.css" rel="stylesheet" />
<link href="css/jquery.min.js?V1.1" rel="javascript" />

    <%--<script src="https://code.jquery.com/jquery-3.6.4.min.js"></script>--%>
<%--<script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.5.0/jquery.min.js" integrity="sha256-xNzN2a4ltkB44Mc/Jz3pT4iU1cmeR0FkXs4pru/JxaQ=" crossorigin="anonymous"></script>--%>

<!DOCTYPE html>
<script>
    document.addEventListener("DOMContentLoaded", function () {
        var checkbox = document.getElementById('<%= chkOnOff.ClientID %>');
        var body = document.body;
        var flexContainer = document.querySelector('.flex-container-new');

        checkbox.addEventListener('change', function () {
            if (checkbox.checked) {
                body.classList.remove('dark-theme');
                flexContainer.classList.remove('dark-theme');
            } else {
                body.classList.add('dark-theme');
                flexContainer.classList.add('dark-theme');
            }
        });
    });

</script>



<head runat="server">

    <title>Animated Tiles</title>
</head>

<body>
    <form id="form1" runat="server">

   


        <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12 noPadding" >
 
     <div class="flex-container-new">
    <nav>
        <ul>
            <li><a id="a_ppnhome"  runat="server"><span> Home </span></a></li>
            <li>Overview</li>
            <li>Consolidated</li>
            <li>Hospital</li>
            <li>Specialitywise</li>
        </ul>
    </nav>

    <div class="switch-container">
        <label class="switch">
            <asp:CheckBox ID="chkOnOff" runat="server" Checked="true" />
            <span class="slider round"></span>
            <span class="label-text"></span>
        </label>
    </div>
</div>

 </div>
        
   
        

       
      <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12 noPadding" style="margin-top:10px">
  
       
            


                 <div class="row">
        <div class="col-lg-3 col-sm-6">
            <div class="card-box bg-blue blue-tile-new">
                <div class="inner">
                    <h3 ><span runat="server" id="spnpatientreg">0</span></h3>
                   
                     <div class="count_top">Patients Registered Today's</div>

                      </div>
                <div class="icon">
                    <i class="fa fa-user-plus" aria-hidden="true"></i>
                </div>
               
            </div>
        </div>

        <div class="col-lg-3 col-sm-6">
            <div class="card-box bg-green pink-tile-new">
                <div class="inner">
                    <h3 ><span runat="server" id="spnwaiting">0</span></h3>
                    <div class="count_top">Total Waiting for Treatment </div>
                </div>
                <div class="icon">
                    <i class="fa fa-clock-o" aria-hidden="true"></i>
                </div>
               
            </div>
        </div>
        <div class="col-lg-3 col-sm-6">
            <div class="card-box bg-orange warning-tile-new">
                <div class="inner">
                     <h3 ><span runat="server" id="spnclaim">0</span></h3>
                     <div class="count_top">Total Claims to be settled  </div>
                </div>
                <div class="icon">
                    <i class="fa fa-rupee" aria-hidden="true"></i>
                </div>
               
            </div>
        </div>
        <div class="col-lg-3 col-sm-6">
            <div class="card-box bg-red red-tile-new">
                <div class="inner">
                   <h3 ><span runat="server" id="spnpatientbed">0</span></h3>
                     <div class="count_top">Total Patients On Bed </div>
                </div>
                <div class="icon">
                    <i class="fa fa-bed"></i>
                </div>
               
            </div>
        </div>
    </div>
 


                <div class="col-md-3 col-sm-3 col-xs-6 tile_stats_count" style="display:none">

                    <div class="tiles_dashboard blue-tile-new">
                        <div class="icons">
                            <i class="fa fa-user"></i>
                        </div>
                        <div class="count">
                            0 
                        </div>
                        <div class="count_top">Patients Registered</div>

                        <div class="count_bottom">Today</div>
                        <br>
                    </div>

                </div>
                <div class="col-md-3 col-sm-3 col-xs-6 tile_stats_count" style="display:none">
                    <div class="tiles_dashboard pink-tile-new">
                        <div class="icons">
                            <i class="fa fa-clock-o"></i>
                        </div>

                        <div class="count">
                            0
                        </div>
                        <div class="count_top">Waiting for Treatment </div>
                        <div class="count_bottom">Total</div>
                        <br>
                    </div>
                </div>
                <div class="col-md-3 col-sm-3 col-xs-6 tile_stats_count" style="display:none">
                    <div class="tiles_dashboard warning-tile-new">
                        <div class="icons">
                            <i class="fa fa-money currency"></i>
                        </div>

                        <div class="count">0</div>
                        <div class="count_top"> TotalClaims to be settled</div>
                        <div class="count_bottom"></div>
                        <br>
                    </div>
                </div>
                <div class="col-md-3 col-sm-3 col-xs-6 tile_stats_count" style="display:none">
                    <div class="tiles_dashboard red-tile-new">
                        <div class="icons">
                            <i class="fa fa-bed"></i>
                        </div>

                        <div class="count">0</div>
                        <div class="count_top">On Bed Patients </div>
                        <div class="count_bottom">Total</div>
                        <br>
                    </div>
                </div>
           
        </div>




        <br>



        <div style="display: block;">

            <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12 noPadding">
                <div class="heading_dashboard_new">
                    <span>Preauthorizations</span>
                    <span>
                        <a data-toggle="collapse" href="#collapse4" style="align: left;"><i class="fa fa-angle-down" style="font-size: 22px; color: white; float: right; margin-top: -5px;"></i></a>
                    </span>
                    <span class="fa fa-refresh" style="cursor: pointer; font-size: 15px; color: white; float: right;" title="Click to Relaod Statistics" ></span>

                </div>
            </div>
            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 noPadding panel-collapse in" id="collapse4">


                <table class="table table-striped table-hover kpiTable">
                    <thead id="thead_dashboard">

                        <tr>
                            <th class="tableHeader bothSideBorder2Px" rowspan="2" style="vertical-align: middle;"><font color="#FFF"><b>Status</b></font></th>
                            <th class="tableHeader bothSideBorder2Px" colspan="2" style="text-align: center"><font color="#FFF"><b>Today</b>
                            </font>
                            </th>
                            <th class="tableHeader bothSideBorder2Px" colspan="2" style="text-align: center"><font color="#FFF"><b>Cumulative Fy(Apr-2023 to Till Date)</b>
                            </font>
                            </th>
                        </tr>

                        <tr>
                            <th class="tableHeader"><font color="#FFF"><b>No.</b></font></th>
                            <th class="tableHeader bothSideBorder2Px"><font color="#FFF"><b>Amount (in Rs.)</b></font></th>
                            <th class="tableHeader"><font color="#FFF"><b>Count</b></font></th>
                            <th class="tableHeader bothSideBorder2Px"><font color="#FFF"><b>Amount (in Rs.)</b></font></th>

                        </tr>

                    </thead>
                    <tbody style="font-size: 12px;">

                        <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Submitted</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_0" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_1" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_2" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_3" class="kpiLoad"></span></td>


                        </tr>

                        <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Need More Info</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_3" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_4" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_7" class="kpiLoad"></span></td>

                        </tr>

                        <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Approved</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_5" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_6" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_7" class="kpiLoad"></span></td>

                        </tr>

                        <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Denied</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_7" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_8" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_7" class="kpiLoad"></span></td>

                        </tr>

                        <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Enhance</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_9" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_10" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_7" class="kpiLoad"></span></td>

                        </tr>

                         <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Enhance</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_11" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_12" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_7" class="kpiLoad"></span></td>

                        </tr>

                         <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Enhanced</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_13" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_14" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_7" class="kpiLoad"></span></td>

                        </tr>

                         <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Enhance-Denied</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_15" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_16" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_7" class="kpiLoad"></span></td>

                        </tr>

                         <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Info Submitted</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_17" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_18" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_7" class="kpiLoad"></span></td>

                        </tr>

                         <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Cancelled</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_19" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_20" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_7" class="kpiLoad"></span></td>

                        </tr

                        <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Total</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_21" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_22" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_7" class="kpiLoad"></span></td>

                        </tr>

                    </tbody>
                </table>


            </div>

        </div>
        <div style="display: block;">

            <div class="col-md-12 col-lg-12 col-sm-12 col-xs-12 noPadding">
                <div class="heading_dashboard_new">
                    <span>Claims</span>
                    <span>
                        <a data-toggle="collapse" href="#collapse3" style="align: left;"><i class="fa fa-angle-down" style="font-size: 22px; color: white; float: right; margin-top: -5px;"></i></a>
                    </span>
                    <span class="fa fa-refresh" style="cursor: pointer; font-size: 15px; color: white; float: right;" title="Click to Relaod Statistics" onclick="javascript:getPreauthClaimStats('claim','CLAIM_SLA_');"></span>

                </div>
            </div>
            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12 noPadding panel-collapse in" id="collapse3">


                <table class="table table-striped table-hover kpiTable">
                    <thead id="thead_dashboard_c">

                        <tr>
                            <th class="tableHeader bothSideBorder2Px" rowspan="2" style="vertical-align: middle;"><font color="#FFF"><b>Status</b></font></th>
                            <th class="tableHeader bothSideBorder2Px" colspan="2" style="text-align: center"><font color="#FFF"><b>Today</b>
                            </font>
                            </th>
                            <th class="tableHeader bothSideBorder2Px" colspan="2" style="text-align: center"><font color="#FFF"><b>Cumulative Fy(Apr-2023 to Till Date)</b>
                            </font>
                            </th>
                        </tr>

                        <tr>
                            <th class="tableHeader"><font color="#FFF"><b>Count</b></font></th>
                            <th class="tableHeader bothSideBorder2Px"><font color="#FFF"><b>Amount (in Rs.)</b></font></th>
                            <th class="tableHeader"><font color="#FFF"><b>Count</b></font></th>
                            <th class="tableHeader bothSideBorder2Px"><font color="#FFF"><b>Amount (in Rs.)</b></font></th>

                        </tr>

                    </thead>
                    <tbody style="font-size: 12px;">

                        <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Submitted</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_0" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_C_1" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_2" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_C_31" class="kpiLoad"></span></td>


                        </tr>

                        <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Need More Info</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_3" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_C5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_4" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_C_32" class="kpiLoad"></span></td>

                        </tr>

                        <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Approved</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_5" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_C_C5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_6" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_C_33" class="kpiLoad"></span></td>

                        </tr>

                        <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Denied</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_7" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_C1_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_8" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_C_34" class="kpiLoad"></span></td>

                        </tr>

                        <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Enhance</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_9" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_C2_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_10" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_C_35" class="kpiLoad"></span></td>

                        </tr>

                         <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Enhance</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_11" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_C3_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_12" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_C_36" class="kpiLoad"></span></td>

                        </tr>

                         <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Enhanced</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_13" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_C4_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_14" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLAC_37" class="kpiLoad"></span></td>

                        </tr>

                         <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Enhance-Denied</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_15" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_16" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLAC_38" class="kpiLoad"></span></td>

                        </tr>

                         <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Info Submitted</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_17" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_18" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLAC_39" class="kpiLoad"></span></td>

                        </tr>

                         <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Cancelled</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_19" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_5" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_20" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLAC_40" class="kpiLoad"></span></td>

                        </tr

                        <tr class="tableRow">
                            <td title="Key Performance Indicators"><b>Total</b></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_21" class="kpiLoad"></span></td>
                            <td class="green currency leftBorder" style="font-weight: bold;"><i class="fa fa-inr"></i><span id="PREAUTH_SLA_C_" class="kpiLoad"></span></td>
                            <td class="red currency leftBorder" style="font-weight: bold;"><span id="PREAUTH_SLA_C_22" class="kpiLoad"></span></td>
                            <td class="red  currency leftBorder" style="font-weight: bold; border-right: 1px solid #ddd;"><i class="fa fa-inr"></i><span id="PREAUTH_SLAC_41" class="kpiLoad"></span></td>

                        </tr>

                    </tbody>
                </table>


            </div>

        </div>


        <br>
        <br>


        <br>
        <br>


        <input type="hidden" name="actionFlag" value="showDashboard" id="actionFlag">
        <input type="hidden" name="claimOrPreauth" value="" id="claimOrPreauth">
        <input type="hidden" name="kpiCategory" value="" id="kpiCategory">
        <input type="hidden" name="kpiType" value="" id="kpiType">
        <input type="hidden" name="selectedState" value="29" id="selectedState">
        <input type="hidden" name="terminateFlag" id="terminateFlag" />
        <input type="hidden" name="tatDesc" id="tatDesc" />
        <input type="hidden" name="advSearch" id="advSearch" />
        <input type="hidden" name="count" id="count" />
        <input type="hidden" name="caseSearchType" id="caseSearchType" />
        <input type="hidden" name="casesForApproval" id="casesForApproval" />
        <input type="hidden" name="roleBased" id="roleBased" />
        <input type="hidden" name="ppdAutoApprove" id="ppdAutoApprove" />
        <input type="hidden" name="deathCasesView" id="deathCasesView" />
        <input type="hidden" name="excelFlag" id="excelFlag" />
        <input type="hidden" name="module" id="module" />
        <input type="hidden" name="backFlag" id="backFlag" />
        <input type="hidden" name="terminatedCasesSearch" id="terminatedCasesSearch" value="true" />
        <input type="hidden" name="tatMinLimit" id="tatMinLimit" />
        <input type="hidden" name="tatMaxLimit" id="tatMaxLimit" />
        <input type="hidden" name="terminatedCasesForConsd" id="terminatedCasesForConsd" />
        <input type="hidden" name="tatCasesForAction" id="tatCasesForAction" />
        <input type="hidden" name="tatHospType" id="tatHospType" />









    </form>
</body>
</html>
