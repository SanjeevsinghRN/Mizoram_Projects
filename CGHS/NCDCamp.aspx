<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NCDCamp.aspx.cs" Inherits="CGHS_NCDCamp"
    EnableViewState="true" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>HealthCamp New Schedule</title>
    <link rel="stylesheet" href="../stylesync.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>
    <script type="text/javascript" language="javascript" id="jscal1x">
        var cal1x = new CalendarPopup("testdiv1"); 
    </script>
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = 200;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }

        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        } 
    </script>
    <script type="text/javascript" language="javascript">
        function date1() {

            if (document.getElementById('<%=txtToDate.ClientID%>').value.length > 9) {
                var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
                var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;

                if (compareDate(date1, date2) == false) {
                    document.getElementById('<%=txtToDate.ClientID%>').value = "";
                    document.getElementById('<%=txtToDate.ClientID%>').focus();
                    document.getElementById('<%=lblDuration.ClientID%>').value = "";
                    return false;
                }
                else {

                    DateDiff(date1, date2);
                    return maxdate(36600);
                }
            }
        }

        function maxdate(maxval) {
            if (document.getElementById('<%=txtToDate.ClientID%>').value.length > 9) {
                var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
                var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;
                var array1 = date1.split("/");
                var array2 = date2.split("/");
                var month1 = array1[1];
                var day1 = array1[0];
                var year1 = array1[2];
                var month2 = array2[1];
                var day2 = array2[0];
                var year2 = array2[2];
                var from = new Date(parseInt(year1, 10), parseInt(month1, 10), parseInt(day1, 10));
                var to = new Date(parseInt(year2, 10), parseInt(month2, 10), parseInt(day2, 10));
                var difference = to.getTime() - from.getTime();
                var daysDifference = Math.floor(difference / 1000 / 60 / 60 / 24);
                difference -= daysDifference * 1000 * 60 * 60 * 24;
                if (daysDifference >= parseInt(maxval, 10)) {
                    alert("Difference between From Date and To Date should be less than " + maxval + " Days ");
                    document.getElementById('<%=txtToDate.ClientID%>').value = "";
                    return false;
                }
            }
        } 
    </script>
    <script type="text/javascript" language="javascript">

        function SetContextKey2(flag) {
            var a = document.getElementById('<%=hdnFieldDoc.ClientID %>').value;
            if ($find('AutoCompleteBehavior3')) {
                $find('AutoCompleteBehavior3').set_contextKey(a);

            }
        }
        var isvalid = false;
        function ValidatePackageAval2() {

        }
        function PackageSelected2(source, eventArgs) {

        }

        function ValidatePackagename2() {

        }
    </script>
    <script type="text/javascript" language="javascript">

        function SetContextKey(flag) {
            var a = document.getElementById('<%=hdnSPec.ClientID %>').value;

            if ($find('AutoCompleteBehavior1')) {
                $find('AutoCompleteBehavior1').set_contextKey(a);
            }

        }
        var isvalid = false;

    </script>
    <script type="text/javascript" language="javascript">

        function SetContextKey1(flag) {
            var a = document.getElementById('<%=hospcodetxt.ClientID %>').value;

            if ($find('AutoCompleteBehavior2')) {
                $find('AutoCompleteBehavior2').set_contextKey(a);
            }
            if (flag == 'onchange') {
                document.getElementById('<%=TxtHospital.ClientID %>').value = "";
            }
        }
        var isvalid = false;
        function ValidatePackageAval1() {
            if (document.getElementById('<%=TxtHospital.ClientID %>').value.length < 1) {
                isvalid = false;
            }
        }
        function PackageSelected1(source, eventArgs) {
            var rates = eventArgs.get_value();

            if (rates.length >= 1) {
                document.getElementById('<%=HidHospcode.ClientID %>').value = rates;
                if (rates.length > 3) {
                    isvalid = true;
                }
                else {
                    document.getElementById('<%=TxtHospital.ClientID %>').value = "";
                }
            }
        }

        function ValidatePackagename1() {
            if (document.getElementById('<%=TxtHospital.ClientID %>').value.length > 0) {
                if (!isvalid) {
                    alert('Please Enter valid Hospital Name');
                    document.getElementById('<%=TxtHospital.ClientID %>').value = "";
                    document.getElementById('<%=HidHospcode.ClientID %>').value = "";
                    return false;
                }
                if (document.getElementById('<%=TxtHospital.ClientID%>').value.length < 3) {
                    alert('Invalid Hospital Name');
                    document.getElementById('<%=TxtHospital.ClientID %>').value = "";
                    return false;
                }
            }
        }
    </script>
    <script type="text/javascript" language="javascript">
        function SetMasterContextKey() {
            a = document.getElementById('<%=hospcodetxt.ClientID %>').value;
            if ($find('ACBVillage')) {
                $find('ACBVillage').set_contextKey(a);
            }
            if ($find('ACBTaluk')) {
                $find('ACBTaluk').set_contextKey(a);
            }
            if ($find('ACBDistrict')) {
                $find('ACBDistrict').set_contextKey(a);
            }
        }
        function VillageAutoSelected(source, eventArgs) {
            var txtid = source.get_element().id;
            var villagename = eventArgs.get_value();
            if (villagename.length > 3) {
                document.getElementById(txtid).value = villagename;
            }
            else {
                document.getElementById(txtid).value = villagename;
            }
        }

        function TalukAutoSelected(source, eventArgs) {
            var txtid = source.get_element().id;
            var talukname = eventArgs.get_value();
            if (talukname.length > 3) {
                document.getElementById(txtid).value = talukname;
            }
            else {
                document.getElementById(txtid).value = talukname;
            }
        }

        function DistrictAutoSelected(source, eventArgs) {
            var txtid = source.get_element().id;
            var districtname = eventArgs.get_value();
            if (districtname.length > 3) {
                document.getElementById(txtid).value = districtname;
            }
            else {
                document.getElementById(txtid).value = districtname;
            }
        }
    </script>
    <script type="text/javascript" language="javascript">

        function NumValidate(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            var returnValue = false;
            if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8))
                returnValue = true;
            if (navigator.appName.indexOf('Microsoft') != -1)
                window.event.returnValue = returnValue;
            return returnValue;
        }

        function FormFieldValidate() {
            if (document.getElementById('<%=hidPolicy.ClientID%>').value == "0") {
                alert('Please Select NCD Camp Scheme');
                return false;
            }
            if (document.getElementById('<%=ddlHospitalZone.ClientID%>').value == "0") {
                alert('Please Select Zone');
                return false;
            }
            if (document.getElementById('<%=TxtHospital.ClientID %>').value.length < 1 || document.getElementById('<%=TxtHospital.ClientID %>').value == "Enter Hospital Name") {
                alert('Please Select Hospital');
                return false;
            }
            if (document.getElementById('<%=TxtHospital.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtHospital.ClientID%>").value, "Hospital")) {
                    return false;
                }
            }

            if (document.getElementById('<%=TxtDistrict.ClientID %>').value == "Enter HealthCamp District") {
                alert('Please Select NCD Camp District');
                return false;
            }

            if (document.getElementById('<%=TxtDistrict.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtDistrict.ClientID%>").value, "HealthCamp District")) {
                    return false;
                }
            }

            if (document.getElementById('<%=TxtCityTB.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtCityTB.ClientID%>").value, "HealthCamp Taluk")) {
                    return false;
                }
            }
            if (document.getElementById('<%=TxtVillage.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtVillage.ClientID%>").value, "HealthCamp Village")) {
                    return false;
                }
            }

            if (document.getElementById('<%=txtHCAddress.ClientID %>').value.length < 3) {
                alert('Please Enter NCD Camp Address');
                return false;
            }
            if (document.getElementById('<%=txtHCAddress.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtHCAddress.ClientID%>").value, "HealthCamp Address")) {
                    return false;
                }
            }

            var dtxt = document.getElementById('<%=txtFromDate.ClientID %>').value;
            if (dtxt.length < 10) {
                alert('Please Enter NCD Camp From Date');
                document.getElementById('<%=txtFromDate.ClientID %>').value = "";
                document.getElementById('<%=txtFromDate.ClientID %>').focus();
                return false;
            }

            var dtxt = document.getElementById('<%=txtToDate .ClientID %>').value;
            if (dtxt.length < 10) {
                alert('Please Enter NCD Camp To Date');
                document.getElementById('<%=txtToDate.ClientID %>').value = "";
                document.getElementById('<%=txtToDate.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=txtRemarks.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtRemarks.ClientID%>").value, "Payer Remarks")) {
                   return false;
               }
            }

            if (document.getElementById('<%=txtCA_CX_SCREENED.ClientID%>').value.length > 0) {
                if (!isNumeric(document.getElementById("<%=txtCA_CX_SCREENED.ClientID%>").value, "Disease Cx (SCREENED)")) {
                    return false;
                }
            }
            if (document.getElementById('<%=txtCA_BR_SCREENED.ClientID%>').value.length > 0) {
                if (!isNumeric(document.getElementById("<%=txtCA_BR_SCREENED.ClientID%>").value, "Disease Br (SCREENED)")) {
                    return false;
                }
            }

            if (document.getElementById('<%=txtCA_CX_POSITIVE.ClientID%>').value.length > 0) {
                if (!isNumeric(document.getElementById("<%=txtCA_CX_POSITIVE.ClientID%>").value, "Disease Cx (POSITIVE)")) {
                    return false;
                }
            }
            if (document.getElementById('<%=txtCA_BR_POSITIVE.ClientID%>').value.length > 0) {
                if (!isNumeric(document.getElementById("<%=txtCA_BR_POSITIVE.ClientID%>").value, "Disease Br (POSITIVE)")) {
                    return false;
                }
            }

            if (parseInt(document.getElementById('txtCA_CX_POSITIVE').value) > parseInt(document.getElementById('txtCA_CX_SCREENED').value)) {
                alert('CA-CX Positive count shoule be less than or equal to Screened count');
                return false;
            }

            if (parseInt(document.getElementById('txtCA_BR_POSITIVE').value) > parseInt(document.getElementById('txtCA_BR_SCREENED').value)) {
                alert('CA-BR Positive count shoule be less than or equal to Screened count');
                return false;
            }


//            if (document.getElementById('<%=hdnMandatory.ClientID %>').value == "0") {
//                var control = new Array("<%=filScheduleUploadPlan.ClientID%>");
//                if (document.getElementById(control[0]).value.length < 3) {
//                    if (document.getElementById('<%=txtRemarks.ClientID %>').value.length < 1) {
//                        alert('Please Enter Atleast Packages/Upload Files/Payer Remarks');
//                        return false;
//                    }
//                }
//            }

            if (document.getElementById('<%=txtScheduleUploadPlanRemarks.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtScheduleUploadPlanRemarks.ClientID%>").value, "Upload Remarks")) {
                    return false;
                }
            }

            var regexpr = /(.xls|.XLS|.xlsx|.XLSX)$/;
            var flag = true;

            if (document.getElementById('<%=filScheduleUploadPlan.ClientID%>')) {
                if (document.getElementById('<%=filScheduleUploadPlan.ClientID%>').value.length > 3) {
                    if (document.getElementById('<%=filScheduleUploadPlan.ClientID%>').value.search(regexpr) == -1) {
                        flag = false;
                    }
                }
            }

            if (!flag) {
                alert("Only XLS File Format is Allowed");
                return false;
            }

            document.getElementById("<%=btnSubmit.ClientID%>").style.visibility = 'hidden';
            setTimeout("document.getElementById('<%=btnSubmit.ClientID%>').style.visibility='visible'", 10000)
        }
    </script>
    <script type="text/javascript" language="javascript">
        function DisableDates() {
            var now = new Date();
            var toDate = now.format("dd/MM/yyyy");
            var fromDate = document.getElementById('<%=txtFromDate.ClientID %>').value;

            var array1 = fromDate.split("/");
            var array2 = toDate.split("/");

            var month1 = array1[1];
            var day1 = array1[0];
            var year1 = array1[2];
            var month2 = array2[1];
            var day2 = array2[0];
            var year2 = array2[2];
            var flag = false;

            if (parseInt(year1, 10) < parseInt(year2, 10)) {
                return false;
            }
            else if (parseInt(year1, 10) == parseInt(year2, 10)) {
                if (parseInt(month1, 10) < parseInt(month2, 10)) {
                    return true;
                }
                else if (parseInt(month1, 10) == parseInt(month2, 10)) {
                    if (parseInt(day1, 10) <= parseInt(day2, 10)) {
                        return true;
                    }
                    else {
                        flag = true;
                    }
                }
                else {
                    flag = true;
                }
            }

            if (!flag) {
                alert("Camp Date Should be greater than Today");
                document.getElementById('<%=txtFromDate.ClientID %>').value = "";
                return false;
            }
        }
    </script>
    <script type="text/javascript" language="javascript">
        function DateDiff(date1, date2) {

            var DMY = date1.split('/'); //splits the date string by '/' and stores in a array.
            var DMY1 = date2.split('/');

            var day = DMY[0];
            var month = DMY[1];
            var year = DMY[2];

            var day1 = DMY1[0];
            var month1 = DMY1[1];
            var year1 = DMY1[2];

            var dateTemp1 = new Date(parseInt(year), (parseInt(month)), day);
            var dateTemp2 = new Date(parseInt(year1), (parseInt(month1)), day1);
            var Days = Math.ceil(((dateTemp2.getTime() - dateTemp1.getTime()) / (1000 * 60 * 60 * 24)));
            if (month == "04" || month == "06" || month == "09" || month == "11") {
                if (day == "30") {
                    var totaldays = (Days + 1) - 1;
                }
                else {
                    var totaldays = (Days + 1);
                }
            }
            else if (month == "02" && day == "29") {
                var totaldays = (Days + 1) - 2;
            }
            else if (month == "02" && day == "28") {
                var totaldays = (Days + 1) - 2;
            }
            else {
                var totaldays = Days + 1;
            }
            var lbl = document.getElementById('<%=lblDuration.ClientID %>');
            var txt = document.getElementById('<%=txtFromDate.ClientID %>').value;
            var txt1 = document.getElementById('<%=txtToDate.ClientID %>').value;
            var hdnDuration = document.getElementById('<%=hdnDays.ClientID %>');
            if (txt1.length > 0) {
                hdnDuration.value = totaldays;
                lbl.innerHTML = hdnDuration.value;
            }
        } 

 
    </script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server" autocomplete="off">
    <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </ajaxToolkit:ToolkitScriptManager>
    <input type="hidden" id="hospcodetxt" runat="server" />
    <div style="width: 100%; text-align: center" class="gridheader">
        Health Camp New Schedule
    </div>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <table style="width: 100%">
                <tr class="headerContent">
                    <td colspan="4">
                        NCD Camp Information
                    </td>
                </tr>
                <tr class="headerContent2">
                    <td style="width: 25%">
                        NCD Camp Scheme<sup>*</sup>
                    </td>
                    <td style="width: 25%">
                        NCD Camp Type/Purpose<sup>*</sup>
                    </td>
                    <td style="width: 25%">
                        Hospital Zone<sup>*</sup>
                    </td>
                    <td style="width: 25%">
                        Hospital<sup>*</sup>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtPolicy" runat="server" Width="98%" Enabled="false"></asp:TextBox>
                        <input type="hidden" runat="server" id="hidPolicy" value="0" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtHCType" runat="server" Width="98%" Enabled="false" Text="NCD"></asp:TextBox>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlHospitalZone" runat="server" CssClass="content" Width="98%">
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:TextBox ID="TxtHospital" runat="server" OnTextChanged="TxtHospital_TextChanged"
                            AutoPostBack="true" Width="98%"></asp:TextBox>
                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server"
                            TargetControlID="TxtHospital" WatermarkText="Enter Hospital Name" WatermarkCssClass="watermarked" />
                        <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior2"
                            runat="server" MinimumPrefixLength="3" UseContextKey="true" ServiceMethod="GetAffiliatedHospital"
                            OnClientItemSelected="PackageSelected1" ServicePath="../hConnect/HospAff.asmx"
                            TargetControlID="TxtHospital">
                        </ajaxToolkit:AutoCompleteExtender>
                        <input type="hidden" runat="server" id="HidHospcode" />
                        <input type="hidden" runat="server" id="hdnSPec" />
                        <input type="hidden" runat="server" id="hidTpacode" />
                    </td>
                </tr>
                <tr class="headerContent2">
                    <td>
                        Health Camp District<sup>*</sup>
                    </td>
                    <td>
                        Health Camp Taluk
                    </td>
                    <td>
                        Health Camp Village
                    </td>
                    <td>
                        Health Camp Address<sup>*</sup>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="TxtDistrict" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
                        <ajaxToolkit:AutoCompleteExtender ID="ACEDistrict" BehaviorID="ACBDistrict" runat="server"
                            UseContextKey="true" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx"
                            TargetControlID="TxtDistrict" OnClientItemSelected="DistrictAutoSelected">
                        </ajaxToolkit:AutoCompleteExtender>
                        <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict" runat="server" TargetControlID="TxtDistrict"
                            WatermarkText="Enter HealthCamp District" WatermarkCssClass="watermarked" />
                    </td>
                    <td>
                        <asp:TextBox ID="TxtCityTB" runat="server" Width="98%" MaxLength="20"></asp:TextBox>
                        <ajaxToolkit:AutoCompleteExtender ID="ACBTaluk" BehaviorID="ACBTaluk" UseContextKey="true"
                            runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx"
                            TargetControlID="TxtCityTB" OnClientItemSelected="TalukAutoSelected">
                        </ajaxToolkit:AutoCompleteExtender>
                        <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk" runat="server" TargetControlID="TxtCityTB"
                            WatermarkText="Enter HealthCamp Taluk" WatermarkCssClass="watermarked" />
                    </td>
                    <td>
                        <asp:TextBox ID="TxtVillage" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
                        <ajaxToolkit:AutoCompleteExtender ID="ACEVillage" BehaviorID="ACBVillage" runat="server"
                            MinimumPrefixLength="3" ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx"
                            TargetControlID="TxtVillage" OnClientItemSelected="VillageAutoSelected">
                        </ajaxToolkit:AutoCompleteExtender>
                        <ajaxToolkit:TextBoxWatermarkExtender ID="TBEVillage" runat="server" TargetControlID="TxtVillage"
                            WatermarkText="Enter HealthCamp Village" WatermarkCssClass="watermarked" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtHCAddress" runat="server" MaxLength="100" Width="98%" TextMode="MultiLine"></asp:TextBox>
                    </td>
                </tr>
                <tr class="headerContent2">
                    <td>
                        Health Camp From Date <sup>*</sup>
                    </td>
                    <td>
                        To Date<sup>*</sup>
                    </td>
                    <td colspan="2">
                        Payer Remarks
                    </td>
                </tr>
                <tr>
                    <td>
                        <input id="txtFromDate" runat="server" style="width: 140px" type="text" enableviewstate="true"
                            maxlength="10" />
                        <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                            <img alt="" src="../images/calendar.jpg" /></a>
                        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff"
                            onmouseout='date1()' />
                    </td>
                    <td>
                        <input id="txtToDate" runat="server" style="width: 140px" type="text" enableviewstate="false"
                            maxlength="10" />
                        <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                            <img alt="" src="../images/calendar.jpg" /></a> (<asp:Label ID="lblDuration" runat="server"></asp:Label>
                        Days)
                        <input type="hidden" id="hdnDays" runat="server" />
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" MaxLength="2000"
                            Width="98%"></asp:TextBox>
                    </td>
                </tr>
                <tr class="headerContent" id="tr1">
                    <td colspan="2">
                        NCD Camp Screening Report
                    </td>
                    <td colspan="2">
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <table>
                            <tr class="headerContent2">
                                <td>
                                </td>
                                <td colspan="2" align="center">
                                    Screened Numbers
                                </td>
                                <td colspan="2" align="center">
                                    Positive Numbers
                                </td>
                            </tr>
                            <tr class="headerContent2">
                                <td>
                                    Disease
                                </td>
                                <td>
                                    Cx
                                </td>
                                <td>
                                    Br
                                </td>
                                <td>
                                    Cx
                                </td>
                                <td>
                                    Br
                                </td>
                            </tr>
                            <tr>
                                <td class="headerContent">
                                    &nbsp;</td>
                                <td>
                                    <asp:TextBox ID="txtCA_CX_SCREENED" runat="server" Width="98%" value="0" onpaste="javascript:return false;"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtCA_BR_SCREENED" runat="server" Width="98%" value="0" onpaste="javascript:return false;"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtCA_CX_POSITIVE" runat="server" Width="98%" value="0" onpaste="javascript:return false;"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtCA_BR_POSITIVE" runat="server" Width="98%" value="0" onpaste="javascript:return false;"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td colspan="2">
                    </td>
                </tr>
                <tr class="headerContent">
                    <td>
                        NCD Camp File Upload (xls or xlsx) <sup>*</sup>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td colspan="2">
                        Remarks
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:FileUpload ID="filScheduleUploadPlan" runat="server" />
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtScheduleUploadPlanRemarks" runat="server" MaxLength="1000" Width="98%"></asp:TextBox>
                        &nbsp;
                    </td>
                </tr>
            </table>
            <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="formbutton" OnClick="btnSubmit_Click"
                OnClientClick="return FormFieldValidate();" />&nbsp;&nbsp;
            <asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
            <asp:HiddenField ID="hdnSpeciality" runat="server" />
            <asp:HiddenField ID="hdnMandatory" runat="server" />
            <asp:HiddenField ID="hdnFieldDoc" runat="server" />
            <br />
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSubmit" />
        </Triggers>
    </asp:UpdatePanel>
    <br />
    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server"
        TargetControlID="UpdatePanel1">
        <Animations>
 <OnUpdating>
 <Parallel duration="0">
 
 <ScriptAction Script="onUpdating();" /> 
 </Parallel>
 </OnUpdating>
 <OnUpdated>
 <Parallel duration="0">
 
 <ScriptAction Script="onUpdated();" /> 
 </Parallel> 
 </OnUpdated>
        </Animations>
    </ajaxToolkit:UpdatePanelAnimationExtender>
    <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
        <div class="container">
            <div class="header">
                Checking...</div>
            <div class="body">
                <img src="../imagesNew/activity.gif" alt="" />
            </div>
        </div>
    </asp:Panel>
    </form>
</body>
</html>
