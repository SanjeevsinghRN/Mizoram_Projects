<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PPNMIS.aspx.cs" Inherits="CGHS_PPNMIS" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Health Insurance Payer Provider Network Management Platform MIS Reports</title>
    <link type="text/css" href="../Content/bootstrap.css?v1.2" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css?v1.6" rel="stylesheet" />
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="../hConnect/ajaxtabs/ajaxtabs.js"></script>
    <script type="text/javascript">

        var iframeids = ["_ddajaxtabsiframe-countrydivcontainer"]

        var iframehide = "no"

        function resizeCaller() {
            var dyniframe = new Array()
            for (i = 0; i < iframeids.length; i++) {
                if (document.getElementById)
                    resizeIframe(iframeids[i])
                //reveal iframe for lower end browsers? (see var above):
                if ((document.all || document.getElementById) && iframehide == "no") {
                    var tempobj = document.all ? document.all[iframeids[i]] : document.getElementById(iframeids[i])
                    if (tempobj != null)
                        tempobj.style.display = "block"
                }
            }
        }

        function resizeIframe(frameid) {

            var currentfr = document.getElementById(frameid)
            var FFextraHeight = "1";
            if (currentfr && !window.opera) {
                currentfr.style.display = "block"

                if (currentfr.contentDocument && currentfr.contentDocument.body.offsetHeight) //ns6 syntax
                {
                    currentfr.height = currentfr.contentDocument.body.offsetHeight + FFextraHeight;
                }
                else if (currentfr.Document && currentfr.Document.body.scrollHeight) {
                    currentfr.height = currentfr.Document.body.scrollHeight;
                }

            }
            else {
                var ffheight = document.getElementsByTagName("iframe").item(0).contentDocument.body.offsetHeight;
                ffheight = ffheight + 300;
                ffheight = ffheight + 'px';
                document.getElementsByTagName("iframe").item(0).style.height = ffheight;
            }
        }

        function readjustIframe(loadevt) {
            var crossevt = (window.event) ? event : loadevt
            var iframeroot = (crossevt.currentTarget) ? crossevt.currentTarget : crossevt.srcElement
            if (iframeroot)
                resizeIframe(iframeroot.id);
        }

        function loadintoIframe(iframeid, url) {
            if (document.getElementById)
                document.getElementById(iframeid).src = url

        }

        if (window.addEventListener) {
            window.addEventListener("load", resizeCaller, false)
        }
        else if (window.attachEvent) {
            window.attachEvent("onload", resizeCaller)

        }
        else {
            window.onload = resizeCaller
        }
    </script>

</head>
<body ondragstart="return false" draggable="false">
    <form id="form1" runat="server">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
        <header style="height: 80px;">
            <div class="header">
                <div class="container-fluid">
                    <div class="row text-align-center" style="height: 80px;">
                        <div class="col-1"></div>
                        <div class="col-1 align-content-center">
                            <div class="logo" style="height: 100%;">
                                <img src="../NewUI_V4/img/Logo.png" style="height: 80px; width: 80px;" alt="Mizoram Logo" id="hconlogo" runat="server" />
                            </div>
                        </div>
                        <div class="col-8">
                            <div class="header-text align-content-center" style="height: 100%;">
                                Mizoram State Health Care Society, Government of Mizoram
                            </div>
                        </div>
                        <div class="col-2" style="height: 100%;">
                        </div>
                    </div>
                </div>
            </div>
        </header>
        <table style="width: 100%; text-align: left;" class="contents" cellpadding="0" cellspacing="0">                        
            <tr>
                <td>
                    <div id="countrydivcontainer" style="width: 100%; border-bottom: 1px solid #7e9fff; height: auto; margin-top: 5px;">
                    </div>
                </td>
            </tr>
            <tr>
                <td class="glowingtabs" style="font-size: 10px;">
                    <ul id="ddtabs2" style="visibility: hidden;">
                        <li><a href="PPNMISGraph.aspx" rel="#iframe" id="a_ppngraph" runat="server" visible="false"><span>Graphical View MIS</span></a></li>
                        <li><a href="PPNMISData.aspx" rel="#iframe" class="selected" runat="server"><span>Data View MIS</span></a></li>
                        <li><a id="A1" href="PPNDischargeMIS.aspx" rel="#iframe" runat="server" visible="false"><span>Discharge MIS</span></a></li>
                        <li><a id="a2" href="PPN_Hosp_IP_Update_MIS.aspx" rel="#iframe" runat="server" visible="false"><span>IP Update MIS</span></a></li>
                        <li><a id="a_mm_Mis" href="PPN_MM_MIS.aspx" rel="#iframe" runat="server" visible="false"><span>M&M MIS</span></a></li>
                        <li><a id="a3" href="PPN_NotifiableDisease_MIS.aspx" rel="#iframe" runat="server" visible="false"><span>Notifiable Disease Patient MIS</span></a></li>
                        <li><a id="a7" href="PPN_NotifiableDiseaseHosp_MIS.aspx" rel="#iframe" runat="server" visible="false"><span>Notifiable Disease MIS</span></a></li>
                        <li><a id="a4" href="PPN_TreatmentType_MIS.aspx" rel="#iframe" runat="server" visible="false"><span>Treatment Type MIS</span></a></li>
                        <li><a id="a5" href="PPN_MultiSpecialtiy_MIS.aspx" rel="#iframe" runat="server" visible="false"><span>MultiSpeciality MIS</span></a></li>
                        <li><a id="a6" href="PPN_FollowupDate_MIS.aspx" rel="#iframe" runat="server" visible="false"><span>Followup Date MIS</span></a></li>
                        <li><a href="PPNHistoryMIS.aspx" rel="#iframe" runat="server" id="a_histMIS" visible="false"><span>History MIS</span></a></li>
                        <li><a href="HospDetailsMIS.aspx" rel="#iframe" runat="server" id="a_Statistics" visible="false"><span>Hospital Statistics</span></a></li>
                        <li><a href="SpecialMIS.aspx" rel="#iframe" runat="server" id="a1_SpecialMIS" visible="false"><span>Special MIS</span></a></li>
                        <li><a id="A_PED" href="PEDStatisticMIS.aspx" rel="#iframe" runat="server" visible="false"><span>PED Statistics MIS</span></a></li>
                        <li><%--<a id="a_penalty" href="../Payer/PenaltyManagement.aspx" rel="#iframe" runat="server"  visible="false"><span>Penalty Management</span></a>--%></li>
                        <li><a id="a_fm_mis" href="../Payer/FM_MIS.aspx" rel="#iframe" runat="server" visible="false"><span>Payment MIS</span></a></li>
                        <li><a id="a_dc_fm_mis" href="../OP_Payer/OP_FM_MIS.aspx" rel="#iframe" runat="server" visible="false"><span>DC Payment MIS</span></a></li>
                        <li><%--<a id="a_queue" href="../LabSync/QueueRead.aspx" rel="#iframe" runat="server"  visible="false"><span>Queue Data</span></a>--%></li>
                        <li><a id="a_UserAttendance" href="../UserAttendance/UserAttendanceMIS.aspx" runat="server" target="user_attend" visible="false"><span>User Attendance</span></a></li>
                        <li><a href="HealthCampMISData.aspx" rel="#iframe" id="HealthCampMIS" visible="false" runat="server"><span>HealthCamp MIS</span></a></li>
                        <li><a href="NCDCampMISData.aspx" rel="#iframe" id="NCDCampMIS" visible="false" runat="server"><span>NCD MIS</span></a></li>
                        <li><a href="ForumMIS.aspx" rel="#iframe" runat="server" id="a_forumMIS" visible="false"><span>FAQ MIS</span></a></li>
                        <li><a href="ClaimRatio.aspx" rel="#iframe" runat="server" id="a_ClaimRatio" visible="false"><span>Claims Ratio</span></a></li>
                        <li><a id="a8" href="PPN_UnsentDraft_MIS.aspx" rel="#iframe" runat="server" visible="false"><span>Unsent Draft MIS</span></a></li>
                        <li><a id="InOutDetails" href="../CGHS/PatientDetailsMIS.aspx" rel="#iframe" runat="server" visible="false"><span>In Out Patient MIS</span></a></li>
                        <li><a id="a_ppnhome" href="" runat="server"><span>Home </span></a></li>
                    </ul>
                </td>
            </tr>
            <script type="text/javascript">
                var countries = new ddajaxtabs("ddtabs2", "countrydivcontainer")
                countries.setpersist(false)
                countries.setselectedClassTarget("link")
                countries.init()

            </script>
        </table>
        <div class="container-fluid">
            &nbsp;<br />
            <br />
            <br />
        </div>
    </form>
</body>
</html>
