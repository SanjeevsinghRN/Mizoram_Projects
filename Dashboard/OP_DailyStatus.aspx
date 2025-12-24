<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_DailyStatus.aspx.cs" Inherits="Dashboard_OP_DailyStatus" %>

<!DOCTYPE html>
<html>
<head>
    <title></title>
   
    <link href="DashboardJs/dashboard.css" rel="stylesheet" />
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = 140;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
        window.addEventListener('load', function () {
            var yes = new Date(new Date());
            yes.setDate(yes.getDate() - 1);
            yes.toISOString().slice(0, 10);
            var prevDate = yes.toISOString().slice(0, 10).split('-').reverse().join('-').toString();

            var prevDateCol = document.querySelectorAll('.prevDate');
            for (var i = 0, len = prevDateCol.length; i < len; i++) {
                prevDateCol[i].innerHTML = prevDate;
            }

            var amountCol = document.querySelectorAll('.amount');
            for (var i = 0, len = amountCol.length; i < len; i++) {
                var amount = amountCol[i].innerHTML;
                amountCol[i].innerHTML = amount;
            }
        })
    </script>

   <style>
table, th, td {
  border: 1px solid #0ead69;
    border-collapse: collapse;
}
</style>

</head>
<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server">
        <table style="width: 100%; text-align: left" class="contents" cellpadding="0" cellspacing="0">

            <tr>
                <td style="width: 20%" class="headerContent2">
                    <img alt="" src="../images_hcon/tamilnadu5.gif" id="hconlogo1" />
                </td>
                <td class="headerContent2 headertext" style="width: 100% ; text-align: center" >Chief Minister's Comprehensive Health Insurance Scheme
                </td>
            </tr>
            <tr class="dashboard_header">
                <td colspan="2" style="width: 85%" align="center"><strong style="font-size: larger">
                   Policy Period From 11-01-2012</strong></td>
            </tr>
             <tr>
                <td colspan="2">
                    <asp:Label ID="LblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
                </td>
            </tr>

            <tr>

                <td colspan="2">
                    <table style="width: 100%" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">

                        <tr class="dashboard_header backcolorgreen forecolore">
                            <td colspan="8" style="width: 85%" align="center"><strong style="font-size: larger">
                                Cumulative Reports on Status of DC PREAUTH as on  <span class="prevDate"></span></strong></td>
                        </tr>
                        <tr class="dashboard_header2">
                            <td class="contentbold" style="width: 10%">S.No</td>
                            <td class="contentbold">Activity</td>
                            <td class="contentbold"></td>
                             <td class="contentbold" style="text-align:right;">Previous</td>
                            <td class="contentbold" style="text-align:right;"><span class="prevDate"></span></td>
                          <td class="contentbold" style="text-align:right;">Govt Count</td>
                          <td class="contentbold" style="text-align:right;">Pvt Count</td>
                            <td class="contentbold" style="text-align:right;">Cumulative Total</td>
                        </tr>

                        <tr>
                            <td class="contentbold">1</td>
                            <td class="contentbold">Received</td>
                            <td class="contentbold">Nos.</td>
                           
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblReceived_Previous_No" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblReceived_Today_No" runat="server"/></td>

                               <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblReceived_Govt_No" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblReceived_Pvt_No" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblReceived_Cumulative_No" runat="server"/></td>
                        </tr>

                        <tr>
                            <td class="contentbold" rowspan="2">2</td>
                            <td class="contentbold" rowspan="2">Approved</td>
                            <td class="contentbold">Nos.</td>
                            
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Previous_No" runat="server"/></td>
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Today_No" runat="server"/></td>

                              <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Govt_App_No" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Pvt_App_No" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Cumulative_No" runat="server"/></td>
                        </tr>

                         <tr>
                             <td class="contentbold">Amt.</td>
                            
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Previous_Amt" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Today_Amt" runat="server"/></td>

                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Govt_Amt" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Pvt_Amt" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label  CssClass="amount" ID="lblApproved_Cumulative_Amt" runat="server"/></td>
                        </tr>

                        <tr>
                            <td class="contentbold">3</td>
                            <td class="contentbold">Hosp. Rel. Queries</td>
                            <td class="contentbold">Nos.</td>
                           
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblHospRelQry_Previous_No" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblHospRelQry_Today_No" runat="server"/></td>

                                       <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblHospRelQry_Govt_No" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblHospRelQry_Pvt_No" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblHospRelQry_Cumulative_No" runat="server"/></td>
                        </tr>

                        <tr>
                            <td class="contentbold">4</td>
                            <td class="contentbold">In Process</td>
                            <td class="contentbold">Nos.</td>
                           
                            <td class="contentbold" style="text-align:right"><asp:Label ID="lblInProcess_Previous_No" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label ID="lblInProcess_Today_No" runat="server"/></td>

                            
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblInProcess_Govt_No" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblInProcess_Pvt_No" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label ID="lblInProcess_Cumulative_No" runat="server"/></td>
                        </tr>

                        <tr>
                            <td class="contentbold">5</td>
                            <td class="contentbold">Cancelled</td>
                            <td class="contentbold">Nos.</td>
                            
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblCancelled_Previous_No" runat="server"/></td>
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblCancelled_Today_No" runat="server"/></td>

                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblCancelled_Govt_No" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblCancelled_pvt_No" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblCancelled_Cumulative_No" runat="server"/></td>
                        </tr>                       
                        
                        <tr class="dashboard_header backcolorgreen forecolore">
                            <td colspan="8" style="width: 85%" align="center"><strong style="font-size: larger">
                                Cumulative Reports on Status of DC CLAIMS as on <span class="prevDate"></span> </strong></td>
                        </tr>
                         <tr class="dashboard_header2">
                            <td class="contentbold" style="width: 10%">S.No</td>
                            <td class="contentbold">Activity</td>
                            <td class="contentbold"></td>
                             <td class="contentbold" style="text-align:right;">Previous</td>
                            <td class="contentbold" style="text-align:right;"><span class="prevDate"></span></td>

                               <td class="contentbold" style="text-align:right;" >Govt Count</td>
                          <td class="contentbold" style="text-align:right;" >Pvt Count</td>
                           
                            <td class="contentbold" style="text-align:right;">Cumulative Total</td>
                        </tr>

                        <tr>
                            <td class="contentbold" rowspan="2">1</td>
                            <td class="contentbold" rowspan="2">Pre-Auth / Approved</td>
                            <td class="contentbold">Nos.</td>
                           
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Previous_No_P" runat="server"/></td>
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Today_No_P" runat="server"/></td>

                            
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Govt_No_P" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Pvt_No_P" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Cumulative_No_P" runat="server"/></td>
                        </tr>

                         <tr>
                             <td class="contentbold">Amt.</td>
                            
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Previous_Amt_P" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Today_Amt_P" runat="server"/></td>

                               <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Govt_Amt_P" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_pvt_Amt_P" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Cumulative_Amt_P" runat="server"/></td>
                        </tr>

                        <tr>
                            <td class="contentbold" rowspan="2">2</td>
                            <td class="contentbold" rowspan="2">Received</td>
                            <td class="contentbold">Nos.</td>
                            
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblReceived_Previous_No_C" runat="server"/></td>
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblReceived_Today_No_C" runat="server"/></td>

                               <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblReceived_Govt_No_C" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblReceived_Pvt_No_C" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblReceived_Cumulative_No_C" runat="server"/></td>
                        </tr>

                         <tr>
                             <td class="contentbold">Amt.</td>
                            
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblReceived_Previous_Amt_C" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblReceived_Today_Amt_C" runat="server"/></td>

                             
                              <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblReceived_Govt_Amt_C" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblReceived_Pvt_Amt_C" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblReceived_Cumulative_Amt_C" runat="server"/></td>
                        </tr>

                        <tr>
                            <td class="contentbold" rowspan="2">3</td>
                            <td class="contentbold" rowspan="2">Approved</td>
                            <td class="contentbold">Nos.</td>
                            
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Previous_No_C" runat="server"/></td>
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Today_No_C" runat="server"/></td>

                              <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Govt_No_CL" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Pvt_No_CL" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Cumulative_No_C" runat="server"/></td>
                        </tr>

                         <tr>
                             <td class="contentbold">Amt.</td>
                           
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Previous_Amt_C" runat="server"/></td>
                              <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Today_Amt_C" runat="server"/></td>

                               <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Govt_Amt_C" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_pvt_Amt_C" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblApproved_Cumulative_Amt_C" runat="server"/></td>
                        </tr>

                         <tr>
                            <td class="contentbold">4</td>
                            <td class="contentbold">Need More Info</td>
                            <td class="contentbold">Nos.</td>
                              
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblNMI_Previous_No_C" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblNMI_Today_No_C" runat="server"/></td>

                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblNMI_Govt_No_C" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblNMI_pvt_No_C" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblNMI_Cumulative_No_C" runat="server"/></td>                
                        </tr>

                        <tr>
                            <td class="contentbold">5</td>
                            <td class="contentbold">In Process</td>
                            <td class="contentbold">Nos.</td>
                            
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblInProcess_Previous_No_C" runat="server"/></td>
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblInProcess_Today_No_C" runat="server"/></td>

                              <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblInProcess_Govt_No_C" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblInProcess_pvt_No_C" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount"  ID="lblInProcess_CumulativeNo_C" runat="server"/></td>
                        </tr>

                        <tr>
                            <td class="contentbold">6</td>
                            <td class="contentbold">Denied</td>
                            <td class="contentbold">Nos.</td>
                            
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblDenied_Previous_No_C" runat="server"/></td>
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblDenied_Today_No_C" runat="server"/></td>

                            
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblDenied_Govt_No_C" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblDenied_Pvt_No_C" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblDenied_CumulativeNo_C" runat="server"/></td>
                        </tr>

                        <tr>
                            <td class="contentbold" rowspan="2">7</td>
                            <td class="contentbold" rowspan="2">Paid Out(Bank Confirmed)</td>
                            <td class="contentbold">Nos.</td>
                            
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblPaidOut_Previous_No" runat="server"/></td>
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblPaidOut_Today_No" runat="server"/></td>

                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblPaidOut_Govt_No" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblPaidOut_Pvt_No" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblPaidOut_Cumulative_No" runat="server"/></td>
                        </tr>

                         <tr>
                             <td class="contentbold">Amt.</td>
                            
                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblPaidOut_Previous_Amt" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblPaidOut_Today_Amt" runat="server"/></td>

                               <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblPaidOut_Govt_Amt" runat="server"/></td>
                             <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblPaidOut_Pvt_Amt" runat="server"/></td>

                            <td class="contentbold" style="text-align:right"><asp:Label CssClass="amount" ID="lblPaidOut_Cumulative_Amt" runat="server"/></td>
                        </tr>

                    </table>
                </td>
            </tr>


        </table>

        <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
            <div class="container">
                <div class="header">Loading...</div>
                <div class="body">
                    <img src="../imagesNew/activity.gif" alt="" />
                </div>
            </div>
        </asp:Panel>
    </form>
</body>
</html>