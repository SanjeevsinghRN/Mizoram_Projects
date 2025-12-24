<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CT_MRI_Preauth.aspx.cs" Inherits="CGHS_CT_MRI_Preauth" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>HealthSprint: PreAuth Request</title>
    <%--<link rel="stylesheet" href="../Style.css?v=1.0.0" type="text/css" />
     <link rel="stylesheet" href="../Style.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link rel="stylesheet" href="../Style.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../ClaimTPA.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }
    </style>
    <script type="text/javascript">
        function toggleEmergencyFields() {
            var requestType = document.getElementById('<%= RadioButtonList1.ClientID %>');
            var emergencyType1 = document.getElementById('<%= tdEmergencyType1.ClientID %>');
            var emergencyType2 = document.getElementById('<%= tdEmergencyType2.ClientID %>');
            var ddlEmergencyType = document.getElementById('<%= ddlEmergencyType.ClientID %>');
            var emergencyTypeOthers = document.getElementById('<%= tremergencyOthers.ClientID %>');

            if (requestType.value === "EMERGENCY") {
                emergencyType1.style.display = "";
                emergencyType2.style.display = "";
                ddlEmergencyType.disabled = false;
            } else {
                emergencyType1.style.display = "none";
                emergencyType2.style.display = "none";
                ddlEmergencyType.disabled = true;
                emergencyTypeOthers.style.display = "none";
                ddlEmergencyType.selectedIndex = 0;
            }
        }
        function toggleEmergencyOthersFields() {

            var ddlEmergencyType = document.getElementById('<%= ddlEmergencyType.ClientID %>');
            var emergencyTypeOthers = document.getElementById('<%= tremergencyOthers.ClientID %>');

            // Check if the selected value is "3" (which corresponds to "Others")
            if (ddlEmergencyType.value === "3") {
                emergencyTypeOthers.style.display = "";  // Show the "Others" field
            } else {
                emergencyTypeOthers.style.display = "none";  // Hide the "Others" field
            }
        }
    </script>
    <script type="text/javascript" language="javascript">

        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = document.body.scrollHeight - 100;

            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>
            pnlPopup.style.display = 'none';
        }
        function EnablePrg() {
            document.getElementById("<%=BtnSubmit.ClientID %>").style.display = "none";
        }
    </script>
    <script type="text/javascript" language="javascript" id="jscal1x">
        document.write(getCalendarStyles());
        var cal1x = new CalendarPopup("testdiv1");
    </script>
    <script language="javascript" type="text/javascript">

        function date1() {
            if (document.getElementById('<%=txtToDate.ClientID%>').value) {
                var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
                var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;

                if (compareDate(date1, date2) == false) {
                    document.getElementById('<%=txtToDate.ClientID%>').value = "";
                    return false;
                }
                else {
                    return true;
                }

            }
        }

        function ValidateMinute() {
            var Min = document.getElementById("<%=TxtMin.ClientID%>").value;
            if (parseInt(Min) > 59) {
                document.getElementById("<%=TxtMin.ClientID%>").value = "59";
            }
        }
        function ValidateDate() {
            var lmpdt = document.getElementById('<%=txtlmp.ClientID %>');
            if (lmpdt.value.length > 0) {
                if (isDate1(lmpdt.value) == false) {
                    lmpdt.focus();
                    return false;
                }
            }
            var edddt = document.getElementById('<%=txtedd.ClientID %>');
            if (edddt.value.length > 0) {
                if (isDate1(edddt.value) == false) {
                    edddt.focus();
                    return false;
                }
            }
            var injdt = document.getElementById('<%=txtinjurydate.ClientID %>');
            if (injdt.value.length > 0) {
                if (isDate1(injdt.value) == false) {
                    injdt.focus();
                    return false;
                }
            }

            var dt = document.getElementById('<%=txtFromDate.ClientID %>');
            var dt1 = document.getElementById('<%=txtToDate.ClientID %>');
            if (dt.value.length > 0) {
                if (isDate1(dt.value) == false) {
                    dt.focus();
                    return false;
                }
                if (isDate1(dt1.value) == false) {
                    dt1.focus();
                    return false;
                }
                return date1();
            }

            return true
        }

    </script>
    <script type="text/javascript" language="javascript">
        function ValidateRoomType() {

            var roomtype = document.getElementById('<%=ddlRoomType.ClientID %>').value;
            if (roomtype == '0') {
                alert("Please select Room/Ward Type");
                document.getElementById('<%=ddlRoomType.ClientID %>').focus();
                return false;
            }

        }

        function SetMasterContextKey() {
            a = document.getElementById('<%=DdlProvider.ClientID %>').value;
            if ($find('ACBCorporate')) {
                $find('ACBCorporate').set_contextKey(a);
            }
            if ($find('ACBVillage')) {
                $find('ACBVillage').set_contextKey(a);
            }
            if ($find('ACBVillage1')) {
                $find('ACBVillage1').set_contextKey(a);
            }
            if ($find('ACBTaluk')) {
                $find('ACBTaluk').set_contextKey(a);
            }
            if ($find('ACBTaluk1')) {
                $find('ACBTaluk1').set_contextKey(a);
            }
            if ($find('ACBDistrict')) {
                $find('ACBDistrict').set_contextKey(a);
            } if ($find('ACBDistrict1')) {
                $find('ACBDistrict1').set_contextKey(a);
            }
            if ($find('ABCSpecialist')) {
                $find('ABCSpecialist').set_contextKey(a);
            }
        }

        var isvalid = false;
        function SetContextKey(flag) {
            var z = document.getElementById('<%=DdlProvider.ClientID %>').value;
            var Scheme = document.getElementById('<%=hidScheme.ClientID %>').value;
            var roomtype = document.getElementById('<%=ddlRoomType.ClientID %>').value;
            var isCovid = "0";
            var DraftStatus = "";
            if (document.getElementById('<%=hdn_isCovid.ClientID%>') != null)
                isCovid = document.getElementById('<%=hdn_isCovid.ClientID%>').value;

            if (document.getElementById('<%=hdn_DraftStatus.ClientID%>') != null)
                DraftStatus = document.getElementById('<%=hdn_DraftStatus.ClientID%>').value;


            z = 'H|' + z;
            if ($find('PackageBehavior1')) {
                if (document.getElementById('<%=ddlPkgCategory1.ClientID %>').value != "Select Category") {

                    var b = document.getElementById('<%=ddlPkgCategory1.ClientID %>');
                    var c = b.options[b.selectedIndex].text;
                    z = z + '|' + c + '|' + Scheme + '|' + roomtype + '|' + isCovid + '|' + DraftStatus;
                    document.getElementById('<%=TxtPackage.ClientID %>').text = "";
                }
                document.getElementById('<%=hidIsPenalty1.ClientID %>').value = '';
                $find('PackageBehavior1').set_contextKey(z);
            }

            if ($find('PackageBehavior2')) {
                document.getElementById('<%=hidIsPenalty2.ClientID %>').value = "";
                var d = document.getElementById('<%=DdlProvider.ClientID %>').value;
                d = 'H|' + d;
                if (document.getElementById('<%=ddlPkgCategory2.ClientID %>').value != "Select Category") {

                    var e = document.getElementById('<%=ddlPkgCategory2.ClientID %>');
                    var f = e.options[e.selectedIndex].text;
                    d = d + '|' + f + '|' + Scheme + '|' + roomtype + '|' + isCovid + '|' + DraftStatus;
                }
                //alert('category2='+d);
                $find('PackageBehavior2').set_contextKey(d);
            }
            if ($find('PackageBehavior3')) {
                document.getElementById('<%=hidIsPenalty3.ClientID %>').value = "";
                var g = document.getElementById('<%=DdlProvider.ClientID %>').value;
                g = 'H|' + g;
                if (document.getElementById('<%=ddlPkgCategory3.ClientID %>').value != "Select Category") {
                    var h = document.getElementById('<%=ddlPkgCategory3.ClientID %>');
                    var i = h.options[h.selectedIndex].text;
                    g = g + '|' + i + '|' + Scheme + '|' + roomtype + '|' + isCovid + '|' + DraftStatus;
                }
                //alert('category3='+g);
                $find('PackageBehavior3').set_contextKey(g);
            }
            if ($find('PackageBehavior4')) {
                document.getElementById('<%=hidIsPenalty4.ClientID %>').value = "";
                var k = document.getElementById('<%=DdlProvider.ClientID %>').value;
                k = 'H|' + k;
                if (document.getElementById('<%=ddlPkgCategory4.ClientID %>').value != "Select Category") {
                    var l = document.getElementById('<%=ddlPkgCategory4.ClientID %>');
                    var m = l.options[l.selectedIndex].text;
                    k = k + '|' + m + '|' + Scheme + '|' + roomtype + '|' + isCovid + '|' + DraftStatus;
                }
                //alert('category4='+k);
                $find('PackageBehavior4').set_contextKey(k);
            }
            if ($find('PackageBehavior5')) {
                document.getElementById('<%=hidIsPenalty5.ClientID %>').value = "";
                var n = document.getElementById('<%=DdlProvider.ClientID %>').value;
                n = 'H|' + n;
                if (document.getElementById('<%=ddlPkgCategory5.ClientID %>').value != "Select Category") {
                    var o = document.getElementById('<%=ddlPkgCategory5.ClientID %>');
                    var p = o.options[o.selectedIndex].text;
                    n = n + '|' + p + '|' + Scheme + '|' + roomtype + '|' + isCovid + '|' + DraftStatus;
                }
                //alert('category5='+n);
                $find('PackageBehavior5').set_contextKey(n);
            }
            if ($find('PackageBehavior6')) {
                document.getElementById('<%=hidIsPenalty6.ClientID %>').value = "";
                var n = document.getElementById('<%=DdlProvider.ClientID %>').value;
                n = 'H|' + n;
                if (document.getElementById('<%=ddlPkgCategory6.ClientID %>').value != "Select Category") {
                    var o = document.getElementById('<%=ddlPkgCategory6.ClientID %>');
                    var p = o.options[o.selectedIndex].text;
                    n = n + '|' + p + '|' + Scheme + '|' + roomtype + '|' + isCovid + '|' + DraftStatus;
                }
                //alert('category5='+n);
                $find('PackageBehavior6').set_contextKey(n);
            }
            if ($find('PackageBehavior7')) {
                document.getElementById('<%=hidIsPenalty7.ClientID %>').value = "";
                var n = document.getElementById('<%=DdlProvider.ClientID %>').value;
                n = 'H|' + n;
                if (document.getElementById('<%=ddlPkgCategory7.ClientID %>').value != "Select Category") {
                    var o = document.getElementById('<%=ddlPkgCategory7.ClientID %>');
                    var p = o.options[o.selectedIndex].text;
                    n = n + '|' + p + '|' + Scheme + '|' + roomtype + '|' + isCovid + '|' + DraftStatus;
                }
                //alert('category5='+n);
                $find('PackageBehavior7').set_contextKey(n);
            }
            if ($find('PackageBehavior8')) {
                document.getElementById('<%=hidIsPenalty8.ClientID %>').value = "";
                var n = document.getElementById('<%=DdlProvider.ClientID %>').value;
                n = 'H|' + n;
                if (document.getElementById('<%=ddlPkgCategory8.ClientID %>').value != "Select Category") {
                    var o = document.getElementById('<%=ddlPkgCategory8.ClientID %>');
                    var p = o.options[o.selectedIndex].text;
                    n = n + '|' + p + '|' + Scheme + '|' + roomtype + '|' + isCovid + '|' + DraftStatus;
                }
                //alert('category5='+n);
                $find('PackageBehavior8').set_contextKey(n);
            }
            if ($find('PackageBehavior9')) {
                document.getElementById('<%=hidIsPenalty9.ClientID %>').value = "";
                var n = document.getElementById('<%=DdlProvider.ClientID %>').value;
                n = 'H|' + n;
                if (document.getElementById('<%=ddlPkgCategory9.ClientID %>').value != "Select Category") {
                    var o = document.getElementById('<%=ddlPkgCategory9.ClientID %>');
                    var p = o.options[o.selectedIndex].text;
                    n = n + '|' + p + '|' + Scheme + '|' + roomtype + '|' + isCovid + '|' + DraftStatus;
                }
                //alert('category5='+n);
                $find('PackageBehavior9').set_contextKey(n);
            }
            if ($find('PackageBehavior10')) {
                document.getElementById('<%=hidIsPenalty10.ClientID %>').value = "";
                var n = document.getElementById('<%=DdlProvider.ClientID %>').value;
                n = 'H|' + n;
                if (document.getElementById('<%=ddlPkgCategory10.ClientID %>').value != "Select Category") {
                    var o = document.getElementById('<%=ddlPkgCategory10.ClientID %>');
                    var p = o.options[o.selectedIndex].text;
                    n = n + '|' + p + '|' + Scheme + '|' + roomtype + '|' + isCovid + '|' + DraftStatus;
                }
                //alert('category5='+n);
                $find('PackageBehavior10').set_contextKey(n);
            }
            if ($find('ABCSpecialist')) {
                $find('ABCSpecialist').set_contextKey(n);
            }

            if (flag == 'onchange') {

                document.getElementById('<%=TxtPackage.ClientID %>').value = "";
                document.getElementById('<%=DdlPackageRate.ClientID %>').value = "";
                document.getElementById('<%=DdlPackageRate.ClientID %>').disabled = true;
                document.getElementById('<%=TxtDocName.ClientID %>').value = "";
            }
            ShowHideMaternity();

        }




        function ValidatePackageAval(control, hidcontrol, eventRef) {
            if (document.getElementById('<%=DdlProvider.ClientID %>').value == "Select Provider") {
                alert("Please Select Provider !!");
                control.value = "";
                document.getElementById('<%=DdlProvider.ClientID %>').focus();
                return false;
            }
            else {
                var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
                if (keyCode != 13) {
                    hidcontrol.value = "";
                    isvalid = false;
                }
            }
        }

        function PackageSelected(source, eventArgs) {

            var rates = eventArgs.get_value();
            var txtid = source.get_element().id;

            var TxtControl = new Array("TxtPackage", "TxtPackage1", "TxtPackage2", "TxtPackage3", "TxtPackage4", "TxtPackage6", "TxtPackage7", "TxtPackage8", "TxtPackage9", "TxtPackage10")
            var HidControl = new Array("<%=TxtHidRebind.ClientID %>", "<%=TxtHidRebind1.ClientID %>", "<%=TxtHidRebind2.ClientID %>", "<%=TxtHidRebind3.ClientID %>", "<%=TxtHidRebind4.ClientID %>", "<%=TxtHidRebind6.ClientID %>", "<%=TxtHidRebind7.ClientID %>", "<%=TxtHidRebind8.ClientID %>", "<%=TxtHidRebind9.ClientID %>", "<%=TxtHidRebind10.ClientID %>")
            var DdlControl = new Array("<%=DdlPackageRate.ClientID %>","<%=DdlPackageRat1.ClientID %>","<%=DdlPackageRat2.ClientID %>","<%=DdlPackageRat3.ClientID %>","<%=DdlPackageRat4.ClientID %>")
            var IsPenaltyControl = new Array("<%=hidIsPenalty1.ClientID %>", "<%=hidIsPenalty2.ClientID %>", "<%=hidIsPenalty3.ClientID %>", "<%=hidIsPenalty4.ClientID %>", "<%=hidIsPenalty5.ClientID %>", "<%=hidIsPenalty6.ClientID %>", "<%=hidIsPenalty7.ClientID %>", "<%=hidIsPenalty8.ClientID %>", "<%=hidIsPenalty9.ClientID %>", "<%=hidIsPenalty10.ClientID %>");
//var ArrNoOfCyclePkg = new Array("<%=txtNoOfCyclePkg1.ClientID %>","<%=txtNoOfCyclePkg2.ClientID %>","<%=txtNoOfCyclePkg3.ClientID %>","<%=txtNoOfCyclePkg4.ClientID %>","<%=txtNoOfCyclePkg5.ClientID %>");

            var RoomType = document.getElementById('<%=ddlRoomType.ClientID %>');
            var En_RoomType = RoomType.options[RoomType.selectedIndex].text;
            var RoomTypeindex = RoomType.options[RoomType.selectedIndex].value;
            //var NoOfCyclePkg=0;

            for (i = 0; i < TxtControl.length; i++) {
                if (txtid == TxtControl[i]) {

                    document.getElementById(HidControl[i]).value = rates;

                    if (rates.length > 3) {

                        isvalid = true;
                        //document.getElementById(DdlControl[i]).disabled=false; 
                        var pkgRate = rates.split("|");
                        //var ddl = document.getElementById(DdlControl[i]);
                        //var theOption = new Option;
                        //theOption.text = "Select";
                        //theOption.value = "Select";
                        //ddl.options[0] = theOption;


                        for (j = 1; j < pkgRate.length - 2; j++) {
                            if (pkgRate[j].length > 0) {
                                //theOption = new Option;
                                //theOption.text = pkgRate[j];
                                //theOption.value = pkgRate[j];
                                //ddl.options[j] = theOption;
                                //IsPenaltyControl[j].value='0';


                                if (En_RoomType == 'General Ward') {
                                    document.getElementById('<%=hidEntitledAmount.ClientID%>').value = pkgRate[j];
                                    document.getElementById('<%=DdlPackageRate.ClientID%>').value = pkgRate[j];

                                    document.getElementById('<%=DdlPackageRate.ClientID%>').value = pkgRate[j];
                                }
                                else if (En_RoomType == 'Semi Private Ward') {
                                    document.getElementById('<%=hidEntitledAmount.ClientID%>').value = pkgRate[j];
                                }
                                else if (En_RoomType == 'Private Ward') {
                                    document.getElementById('<%=hidEntitledAmount.ClientID%>').value = pkgRate[j];
                                }

                            }
                        }
                        document.getElementById(IsPenaltyControl[i]).value = pkgRate[3];

                    }
                    else {
                        document.getElementById(txtid).value = "";
                    }

                }
            }


        }

        function ValidatePackagename(control, ddlcontrol) {

            if (control.value.length > 0) {
                if (!isvalid) {
                    alert('Please Enter Valid Packagename !!');
                    control.value = "";
                    CalculateTrCost();
                    return false;
                }
            }
            else {
                if (!isvalid) {
                    isvalid = true;
                    CalculateTrCost();
                }
            }

        }
        function GetSelRate(ddlcontrol, hidcontrol, controlId) {
            hidcontrol.value = ddlcontrol.value;
            document.getElementById('<%=hidControlId.ClientID %>').value = controlId;
            CalculateTrCost();
        }

        function CalculateTrCost() {

            var DdlControl = new Array("<%=DdlPackageRate.ClientID %>", "<%=DdlPackageRat1.ClientID %>", "<%=DdlPackageRat2.ClientID %>", "<%=DdlPackageRat3.ClientID %>", "<%=DdlPackageRat4.ClientID %>", "<%=DdlPackageRat5.ClientID %>", "<%=DdlPackageRat6.ClientID %>", "<%=DdlPackageRat8.ClientID %>", "<%=DdlPackageRat9.ClientID %>", "<%=DdlPackageRat10.ClientID %>")
            var trcost = 0;
            var controlId = document.getElementById('<%=hidControlId.ClientID %>').value;
            for (i = 0; i < DdlControl.length; i++) {
                if (document.getElementById(DdlControl[i])) {
                    var pkgrate = document.getElementById(DdlControl[i]).value;
                    if ((pkgrate.length > 1) && (pkgrate != "Select")) {
                        // alert(pkgrate);
                        trcost = trcost + (parseFloat(pkgrate) * parseFloat(vNoOfCyclePkg2));
                    }
                }
            }

            trcost = Math.round(trcost);
            document.getElementById("txttcost").value = trcost;
            var costwords = convert1(document.getElementById("txttcost").value) + " Rupees Only";
            document.getElementById('<%=Txttcostwords.ClientID%>').value = costwords;

        }

        function ICDSelected(source, eventArgs) {
            var txtid = source.get_element().id;
            var icdcode = eventArgs.get_value();
            if (icdcode.length > 3) {
                document.getElementById(txtid).value = icdcode;
            }
            else {
                document.getElementById(txtid).value = icdcode;
            }
        }

        function ValidateRoomType() {
            var roomtype = document.getElementById('<%=ddlRoomType.ClientID %>').value;
            if (roomtype == '0') {
                alert("Please select Room/Ward Type");
                document.getElementById('<%=ddlRoomType.ClientID %>').focus();
                return false;
            }
        }


        function CorporateAutoSelected(source, eventArgs) {
            var txtid = source.get_element().id;
            var corporatename = eventArgs.get_value();
            if (corporatename.length > 3) {
                document.getElementById(txtid).value = corporatename;
            }
            else {
                document.getElementById(txtid).value = corporatename;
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
        function SetMasterContextKey12() {
            a = document.getElementById('<%=Specialitynametxt.ClientID %>').value;
            if ($find('ABCSpecialist')) {
                $find('ABCSpecialist').set_contextKey(a);
            }
        }

        function SpecialistAutoSelected(source, eventArgs) {
            var txtid = source.get_element().id;
            var specialistname = eventArgs.get_value();
            if (specialistname.length > 3) {
                document.getElementById(txtid).value = specialistname;
            }
            else {
                document.getElementById(txtid).value = specialistname;
            }
        }

    </script>
    <script type="text/javascript" language="javascript">
        // By Madheshwar on 20-Feb-2014 for Same file upload...
        function Remove() {
            var control = new Array("<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>","<%=File4.ClientID%>","<%=File5.ClientID%>","<%=File6.ClientID%>","<%=File7.ClientID%>","<%=File8.ClientID%>","<%=File9.ClientID%>","<%=File10.ClientID%>","<%=File11.ClientID%>","<%=File12.ClientID%>","<%=File13.ClientID%>","<%=File14.ClientID%>","<%=File15.ClientID%>","<%=File16.ClientID%>","<%=File17.ClientID%>","<%=File18.ClientID%>","<%=File19.ClientID%>","<%=File20.ClientID%>");
            if (document.getElementById(control[0]).value.length > 3 || document.getElementById(control[1]).value.length > 3 || document.getElementById(control[2]).value.length > 3 || document.getElementById(control[3]).value.length > 3 || document.getElementById(control[4]).value.length > 3 || document.getElementById(control[5]).value.length > 3 || document.getElementById(control[6]).value.length > 3 || document.getElementById(control[7]).value.length > 3 || document.getElementById(control[8]).value.length > 3 || document.getElementById(control[9]).value.length > 3) {
                for (i = 0; i < 20; i++) {
                    if (document.getElementById(control[i]).value.length > 3) {
                        alert(document.getElementById(control[i]).value);
                        k = i + 1;
                        for (j = k; j < 19; j--) {

                            alert(document.getElementById(control[j]).value);
                            if (document.getElementById(control[i]).value == document.getElementById(control[j]).value) {
                                alert(document.getElementById(control[j]).value);
                                alert(document.getElementById(control[i]).value);
                                alert("Uploaded Files Should be With Different Name !!");
                                return false;
                            }

                        }
                    }
                }
            }
            else {
                return true;
            }
        }
//
    </script>
    <script type="text/javascript" language="javascript">
        <%--function hidecell() {
            var pkgArray = new Array("<%=TxtPackage1.ClientID%>", "<%=TxtPackage2.ClientID%>", "<%=TxtPackage3.ClientID%> "<%=TxtPackage4.ClientID%>>%>);
            var msgtext = "Enter at least 3 Character of Package Name";

            if (document.getElementById('TR_Package2')) {
                if ((document.getElementById(pkgArray[0]).value.length < 3) || document.getElementById(pkgArray[0]).value == msgtext) {
                    document.getElementById('TR_Package2').style.display = 'none';
                    document.getElementById('TR_Package21').style.display = 'none';
                    document.getElementById('TR_Package22').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package3')) {
                if ((document.getElementById(pkgArray[1]).value.length < 3) || document.getElementById(pkgArray[1]).value == msgtext) {
                    document.getElementById('TR_Package3').style.display = 'none';
                    document.getElementById('TR_Package31').style.display = 'none';
                    document.getElementById('TR_Package32').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package4')) {
                if ((document.getElementById(pkgArray[2]).value.length < 3) || document.getElementById(pkgArray[2]).value == msgtext) {
                    document.getElementById('TR_Package4').style.display = 'none';
                    document.getElementById('TR_Package41').style.display = 'none';
                    document.getElementById('TR_Package42').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package5')) {
                if ((document.getElementById(pkgArray[3]).value.length < 3) || document.getElementById(pkgArray[3]).value == msgtext) {
                    document.getElementById('TR_Package5').style.display = 'none';
                    document.getElementById('TR_Package51').style.display = 'none';
                    document.getElementById('TR_Package52').style.display = 'none';
                }
            }
           

            //ShowHideMaternity();
        }--%>
        function hidecell() {

            var pkgArray = new Array("<%=TxtPackage1.ClientID%>", "<%=TxtPackage2.ClientID%>", "<%=TxtPackage3.ClientID%>", "<%=TxtPackage4.ClientID%>", "<%=TxtPackage6.ClientID%>", "<%=TxtPackage7.ClientID%>", "<%=TxtPackage8.ClientID%>", "<%=TxtPackage9.ClientID%>", "<%=TxtPackage10.ClientID%>");
            var msgtext = "Enter at least 3 Character of Package Name";


            if (document.getElementById('TR_Package2')) {


                if ((document.getElementById(pkgArray[0]).value.length <= 3) || document.getElementById(pkgArray[0]).value == msgtext) {

                    document.getElementById('TR_Package2').style.display = 'none';
                    document.getElementById('TR_Package21').style.display = 'none';
                    document.getElementById('TR_Package22').style.display = 'none';

                    document.getElementById('<%=TxtPackage1.ClientID%>').value = "";
                }
            }
            if (document.getElementById('TR_Package3')) {
                if ((document.getElementById(pkgArray[1]).value.length <= 3) || document.getElementById(pkgArray[1]).value == msgtext) {
                    document.getElementById('TR_Package3').style.display = 'none';
                    document.getElementById('TR_Package31').style.display = 'none';
                    document.getElementById('TR_Package32').style.display = 'none';

                    document.getElementById('<%=TxtPackage2.ClientID%>').value = "";
                }
            }
            if (document.getElementById('TR_Package4')) {
                if ((document.getElementById(pkgArray[2]).value.length <= 3) || document.getElementById(pkgArray[2]).value == msgtext) {
                    document.getElementById('TR_Package4').style.display = 'none';
                    document.getElementById('TR_Package41').style.display = 'none';
                    document.getElementById('TR_Package42').style.display = 'none';

                    document.getElementById('<%=TxtPackage3.ClientID%>').value = "";
                }
            }
            if (document.getElementById('TR_Package5')) {
                if ((document.getElementById(pkgArray[3]).value.length <= 3) || document.getElementById(pkgArray[3]).value == msgtext) {
                    document.getElementById('TR_Package5').style.display = 'none';
                    document.getElementById('TR_Package51').style.display = 'none';
                    document.getElementById('TR_Package52').style.display = 'none';

                    document.getElementById('<%=TxtPackage4.ClientID%>').value = "";
                }
            }
            if (document.getElementById('TR_Package6')) {
                if ((document.getElementById(pkgArray[4]).value.length <= 3) || document.getElementById(pkgArray[4]).value == msgtext) {
                    document.getElementById('TR_Package6').style.display = 'none';
                    document.getElementById('TR_Package61').style.display = 'none';
                    document.getElementById('TR_Package62').style.display = 'none';

                    document.getElementById('<%=TxtPackage6.ClientID%>').value = "";
                }
            }
            if (document.getElementById('TR_Package7')) {
                if ((document.getElementById(pkgArray[5]).value.length <= 3) || document.getElementById(pkgArray[5]).value == msgtext) {
                    document.getElementById('TR_Package7').style.display = 'none';
                    document.getElementById('TR_Package71').style.display = 'none';
                    document.getElementById('TR_Package72').style.display = 'none';

                    document.getElementById('<%=TxtPackage7.ClientID%>').value = "";
                }
            }
            if (document.getElementById('TR_Package8')) {
                if ((document.getElementById(pkgArray[6]).value.length <= 3) || document.getElementById(pkgArray[6]).value == msgtext) {
                    document.getElementById('TR_Package8').style.display = 'none';
                    document.getElementById('TR_Package81').style.display = 'none';
                    document.getElementById('TR_Package82').style.display = 'none';

                    document.getElementById('<%=TxtPackage8.ClientID%>').value = "";
                }
            }
            if (document.getElementById('TR_Package9')) {
                if ((document.getElementById(pkgArray[7]).value.length <= 3) || document.getElementById(pkgArray[7]).value == msgtext) {
                    document.getElementById('TR_Package9').style.display = 'none';
                    document.getElementById('TR_Package91').style.display = 'none';
                    document.getElementById('TR_Package92').style.display = 'none';

                    document.getElementById('<%=TxtPackage9.ClientID%>').value = "";
                }
            }
            if (document.getElementById('TR_Package10')) {
                if ((document.getElementById(pkgArray[8]).value.length <= 3) || document.getElementById(pkgArray[8]).value == msgtext) {
                    document.getElementById('TR_Package10').style.display = 'none';
                    document.getElementById('TR_Package101').style.display = 'none';
                    document.getElementById('TR_Package102').style.display = 'none';

                    document.getElementById('<%=TxtPackage10.ClientID%>').value = "";
                }
            }

            //ShowHideMaternity();
        }
        function ShowHideMaternity() {
            var sex = document.getElementById('<%=ddlsex.ClientID %>').value;

            if (sex == "Female") {
                document.getElementById('TRMAT0').style.display = '';
                document.getElementById('TRMAT1').style.display = '';
                document.getElementById('TRMAT2').style.display = '';
                document.getElementById('TRMAT3').style.display = '';
            }
            else {
                if (document.getElementById('TRMAT0') != null) {
                    document.getElementById('TRMAT0').style.display = 'none';
                    document.getElementById('TRMAT1').style.display = 'none';
                    document.getElementById('TRMAT2').style.display = 'none';
                    document.getElementById('TRMAT3').style.display = 'none';
                }
            }

        }

        function NumValidate(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            var returnValue = false;
            if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8))
                returnValue = true;
            if (navigator.appName.indexOf('Microsoft') != -1)
                window.event.returnValue = returnValue;
            return returnValue;
        }
        function FinalValidation() {

            var IsYeshswini = document.getElementById('<%=TxtHisMandatory.ClientID %>').value;
            if (IsYeshswini == "Y") {
                if (document.getElementById('<%=txtcorporate.ClientID %>').value.length < 3 || document.getElementById('<%=txtcorporate.ClientID %>').value == "Enter Cooperative Society Name") {
                    alert("Please Enter Cooperative Society Name !!");
                    document.getElementById('<%=txtcorporate.ClientID %>').focus();
                    return false;
                }

                if (document.getElementById('<%=txtpolno.ClientID %>').value.length < 1) {
                    alert("Please Enter Family Card No./Membership ID# !!");
                    document.getElementById('<%=txtpolno.ClientID %>').focus();
                    return false;
                }
            }

            var isempid = false;
            if (document.getElementById('<%=txtpolno.ClientID %>').value.length < 1) {
                if (document.getElementById('<%=txttpaid.ClientID %>')) {
                    if (document.getElementById('<%=txttpaid.ClientID %>').value.length < 1) {
                        if (document.getElementById('<%=txtEmpID.ClientID %>')) {
                            if (document.getElementById('<%=txtEmpID.ClientID %>').value.length < 1) {
                                alert("Please Enter Family Card/Policy No. or Payer Id Or Employee ID !!");
                                return false;
                            }
                            else {
                                isempid = true;
                            }
                        }
                    }
                }
                else {
                    if (document.getElementById('<%=txtEmpID.ClientID %>')) {
                        if (document.getElementById('<%=txtEmpID.ClientID %>').value.length < 1) {
                            alert("Please Enter Family Card/Policy No. Or Employee ID !!");
                            return false;
                        }
                        else {
                            isempid = true;
                        }
                    }
                }
            }


            if (isempid) {
                if (document.getElementById('<%=txtcorporate.ClientID %>').value.length < 3 || document.getElementById('<%=txtcorporate.ClientID %>').value == "Enter Employer/Corporate") {
                    alert("Please Enter Corporate !!");
                    document.getElementById('<%=txtcorporate.ClientID %>').focus();
                    return false;
                }
                if (document.getElementById('<%=txtEmpName.ClientID %>').value.length < 1) {
                    alert("Please Enter Employee Name !!");
                    document.getElementById('<%=txtEmpName.ClientID %>').focus();
                    return false;
                }
                if (document.getElementById('<%=DdlRelation.ClientID %>').value == "0") {
                    alert("Please Select Relation !!");
                    document.getElementById('<%=DdlRelation.ClientID %>').focus();
                    return false;
                }
            }
            if (document.getElementById('<%=DdlProvider.ClientID %>').value == "0") {
                alert("Please Select Tpa/Payer !!");
                document.getElementById('<%=DdlProvider.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtailment.ClientID %>').value.length < 3) {
                alert("Please Enter Admission Ailment !!");
                document.getElementById('<%=txtailment.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtpdiagnosis1.ClientID %>').value.length < 3) {
                alert("Please Enter Diagnosis!!");
                document.getElementById('<%=txtpdiagnosis1.ClientID %>').focus();
                return false;
            }

            if (IsYeshswini == "Y") {
                if (document.getElementById('<%=txtinvest.ClientID %>')) {
                    if (document.getElementById('<%=txtinvest.ClientID %>').value.length < 3) {
                        alert("Please Enter Investigations !!");
                        document.getElementById('<%=txtinvest.ClientID %>').focus();
                        return false;
                    }
                }

                if (document.getElementById('<%=txtmedical.ClientID %>').value.length < 3) {
                    if (document.getElementById('<%=txtsmanage.ClientID %>').value.length < 3) {
                        alert("Please Enter either Medical Management or Surgical Management !!");
                        document.getElementById('<%=txtmedical.ClientID %>').focus();
                        return false;
                    }
                }
            }
            else {
                if (document.getElementById('<%=txtinvest.ClientID %>')) {
                    if (document.getElementById('<%=txtinvest.ClientID %>').value.length < 3) {
                        if (document.getElementById('<%=txtintensive.ClientID %>').value.length < 3) {
                            if (document.getElementById('<%=txtmedical.ClientID %>').value.length < 3) {
                        if (document.getElementById('<%=txtsmanage.ClientID %>').value.length < 3) {
                            if (document.getElementById('<%=txtprothers.ClientID %>').value.length < 3) {
                            alert("Please Enter Atleast One Proposed Line of Treatment !!");
                            document.getElementById('<%=txtinvest.ClientID %>').focus();
                                        return false;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            if (document.getElementById('<%=txtprothers.ClientID %>').value < 0) {
                alert("Please Enter Investigations Charges, If any Rs. !!");
                document.getElementById('<%=txtprothers.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=txtprothers.ClientID %>').value.length == 0 || document.getElementById('<%=txtprothers.ClientID %>').value == 'undefined') {
                alert("Please Enter Valid Investigations Charges, If any Rs. !!");
                document.getElementById('<%=txtprothers.ClientID %>').focus();
                return false;
            }

            if (isNaN(document.getElementById('<%=txtprothers.ClientID %>').value)) {
                alert("Please Enter Valid Investigations Charges, If any Rs. !!");
                document.getElementById('<%=txtprothers.ClientID %>').focus();
                return false;
            }


            if (document.getElementById('<%=txtFromDate.ClientID %>').value.length < 3) {
                alert("Please Enter Admission Date !!");
                document.getElementById('<%=txtFromDate.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtToDate.ClientID %>').value.length < 3) {
                alert("Please Enter Expected Discharge Date !!");
                document.getElementById('<%=txtToDate.ClientID %>').focus();
                return false;
            }

            var objFromDate1 = document.getElementById("txtFromDate").value;
            var objToDate1 = document.getElementById("txtToDate").value;

            if (document.getElementById('<%=txtFromDate.ClientID %>').value.length < 10) {
                alert("Please Enter Admission Date in DD/MM/YYYY format!!");
                document.getElementById('<%=txtFromDate.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtFromDate.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtFromDate.ClientID %>').value) == false) {
                document.getElementById('<%=txtFromDate.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtToDate.ClientID %>').value.length < 10) {
                alert("Please Enter Expected Discharge Date in DD/MM/YYYY format!!");
                document.getElementById('<%=txtToDate.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtToDate.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtToDate.ClientID %>').value) == false) {
                document.getElementById('<%=txtToDate.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtinjurydate.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtinjurydate.ClientID %>').value) == false) {
                document.getElementById('<%=txtinjurydate.ClientID %>').focus();
                return false;
            }

            if (compareDatewithEqual(objToDate1, objFromDate1)) {
                alert("Expected Discharge Date should be Greater Than Or Equal Admission Date");
                return false;
            }

            if (window.document.forms[0].rbtnTreatementType[0].checked == true) {
                if (document.getElementById("txtmedical").value < 3) {
                    alert("Please Enter Medical Management !!");
                    document.getElementById('<%=txtmedical.ClientID %>').focus();
                    return false;
                }
            }
            else {
                if (document.getElementById("txtsmanage").value < 3) {
                    alert("Please Enter Surgical Management !!");
                    document.getElementById('<%=txtsmanage.ClientID %>').focus();
                    return false;
                }
            }
//if(document.getElementById("txtExpectedDateSurgery").value <10)
//{
//alert("Please Enter Expected Date of Surgery !!");
//document.getElementById('<%=txtExpectedDateSurgery.ClientID %>').focus(); 
            //return false; 
            //}

            if (window.document.forms[0].rbtnTreatementType[1].checked == true) {
                var objFromDate = document.getElementById("txtFromDate").value;
                var objToDate = document.getElementById("txtToDate").value;


                var date3 = document.getElementById("txtExpectedDateSurgery").value;
                if (document.getElementById('<%=txtExpectedDateSurgery.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtExpectedDateSurgery.ClientID %>').value) == false) {
                    document.getElementById('<%=txtExpectedDateSurgery.ClientID %>').focus();
                    return false;
                }
                if (date3.length >= 10) {

                    if (compareDatewithEqual(date3, objFromDate)) {
                        alert("Expected Date of Surgery should be Greater Than or Equal to Admission Date");
                        return false;
                    }
                    else if (compareDatewithEqual(objToDate, date3)) {
                        alert("Expected Date of Surgery should be less than or Equal to Expected Discharge Date");
                        return false;
                    }
                }
                else {
                    alert("Please Enter Expected Date of Surgery !!");
                    document.getElementById('<%=txtExpectedDateSurgery.ClientID %>').focus();
                    return false;
                }
            }

            var objFromDate2 = document.getElementById("txtFromDate").value;
            var dateAccident = document.getElementById("txtinjurydate").value;
            if (dateAccident.length >= 10) {
                if (!compareDate(dateAccident, objFromDate2))
                //if(compareDatewithEqual(objFromDate2,dateAccident))
                {
                    alert("Date of Accident should be Less Than or Equal to Admission Date");
                    document.getElementById("txtinjurydate").focus();
                    return false;
                }
            }

            if (document.getElementById("txtdurstay").value.length > 0) {
                var maxValue;
                if (document.getElementById("txtICUStay").value >= document.getElementById("txtRoomStay").value) {
                    maxValue = document.getElementById("txtICUStay").value;
                }
                else {
                    maxValue = document.getElementById("txtRoomStay").value;
                }
                if (maxValue > document.getElementById("txtdurstay").value) {
                    alert("Total Duration of Stay should be Greater than or Equal to Duration of stay in ICU or Room !!");
                    document.getElementById('<%=txtICUStay.ClientID %>').focus();
                    return false;
                }
            }

            if (document.getElementById("txtDateReportingNWH").value.length >= 10) {
                var objDateNWH = document.getElementById("txtDateReportingNWH").value;
                var objAdmDateNWH = document.getElementById("txtFromDate").value;

                if (!compareDate(objDateNWH, objAdmDateNWH))
                //if(compareDatewithEqual(objDateNWH,objAdmDateNWH))
                {
                    alert("Admission Date should be Grater than or Equal to Reporting Date to Hospital !!");
                    document.getElementById('<%=txtFromDate.ClientID %>').focus();
                    return false;
                }
            }


            if (document.getElementById('<%=ddlRoomType.ClientID %>').value == 'Select Room Type') {
                alert("Please Enter Room Type !!");
                document.getElementById('<%=ddlRoomType.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=DDlTreatingDoctor.ClientID %>').value == 'Select Treating Doctor') {
                alert("Please Enter Doctor Name !!");
                document.getElementById('<%=DDlTreatingDoctor.ClientID %>').focus();
                return false;
            }
            var DdlCategory = new Array("<%=ddlPkgCategory1.ClientID %>", "<%=ddlPkgCategory2.ClientID %>", "<%=ddlPkgCategory3.ClientID %>", "<%=ddlPkgCategory4.ClientID %>", "<%=ddlPkgCategory5.ClientID %>", "<%=ddlPkgCategory6.ClientID %>", "<%=ddlPkgCategory7.ClientID %>", "<%=ddlPkgCategory8.ClientID %>", "<%=ddlPkgCategory9.ClientID %>", "<%=ddlPkgCategory10.ClientID %>");
            var TxtPackageCtrlRate = new Array("<%=TxtPackage.ClientID %>", "<%=TxtPackage1.ClientID %>", "<%=TxtPackage2.ClientID %>", "<%=TxtPackage3.ClientID %>", "<%=TxtPackage4.ClientID %>", "<%=TxtPackage6.ClientID %>", "<%=TxtPackage7.ClientID %>", "<%=TxtPackage8.ClientID %>", "<%=TxtPackage9.ClientID %>", "<%=TxtPackage10.ClientID %>");
            var ArrNoOfCyclePkg = new Array("<%=txtNoOfCyclePkg1.ClientID %>", "<%=txtNoOfCyclePkg2.ClientID %>", "<%=txtNoOfCyclePkg3.ClientID %>", "<%=txtNoOfCyclePkg4.ClientID %>", "<%=txtNoOfCyclePkg5.ClientID %>", "<%=txtNoOfCyclePkg6.ClientID %>", "<%=txtNoOfCyclePkg7.ClientID %>", "<%=txtNoOfCyclePkg8.ClientID %>", "<%=txtNoOfCyclePkg9.ClientID %>", "<%=txtNoOfCyclePkg10.ClientID %>");

            for (i = 0; i < DdlCategory.length; i++) {
                var ddl = document.getElementById(DdlCategory[i]);
                var ddlselectedindex = ddl.options[ddl.selectedIndex].value;


                if (ddlselectedindex > 0) {
                    var pacakegename2 = document.getElementById(TxtPackageCtrlRate[i]).value;
                    if ((pacakegename2.length < 3) || (pacakegename2 == "Enter at least 3 Character of Package Name")) {
                        alert("Please Enter Package !!");
                        document.getElementById(TxtPackageCtrlRate[i]).focus();
                        return false;
                    }
                    if (document.getElementById(ArrNoOfCyclePkg[i]).value.length == 0) {
                        alert("Please Enter No. of cycle !!");
                        document.getElementById(ArrNoOfCyclePkg[i]).focus();
                        return false;
                    }
                }
            }




//if(IsYeshswini!="Y")
//{
// if(document.getElementById('<%=txtrrent.ClientID %>').value.length<3)
// {
// alert("Please Enter Room Rent !!");
// document.getElementById('<%=txtrrent.ClientID %>').focus();
            // return false;
            // }
            // }

            //cmchistn mandatory start
            var pacakegename = document.getElementById('<%=TxtPackage.ClientID %>').value;
            if ((pacakegename.length < 3) || (pacakegename == "Enter at least 3 Character of Package Name")) {
                alert("Please Select atleast One Treatment/Procedure Package !!");
                document.getElementById('<%=TxtPackage.ClientID %>').focus();
                return false;
            }
            else {
                if (document.getElementById('<%=DdlPackageRate.ClientID %>').value == "Select") {
                    alert("Please Select Package Rate !!");
                    document.getElementById('<%=DdlPackageRate.ClientID %>').focus();
                    return false;
                }
            }

            //cmchistn mandatory end
            pacakegename = document.getElementById('<%=TxtPackage.ClientID %>').value;
            if ((pacakegename.length < 3) || (pacakegename == "Enter at least 3 Character of Package Name")) {
                if (document.getElementById('<%=TxtHisMandatory.ClientID %>').value == "Y") {
                    alert("Please Select atleast One Treatment/Procedure Package !!");
                    document.getElementById('<%=TxtPackage.ClientID %>').focus();
                    return false;
                }
            }
            else {
                if (document.getElementById('<%=DdlPackageRate.ClientID %>').value == "Select") {
                    alert("Please Select Package Rate !!");
                    document.getElementById('<%=DdlPackageRate.ClientID %>').focus();
                    return false;
                }

                var TxtPackageCtrl = new Array("<%=TxtPackage.ClientID %>", "<%=TxtPackage1.ClientID %>", "<%=TxtPackage2.ClientID %>", "<%=TxtPackage3.ClientID %>", "<%=TxtPackage4.ClientID %>", "<%=TxtPackage6.ClientID %>", "<%=TxtPackage7.ClientID %>", "<%=TxtPackage8.ClientID %>", "<%=TxtPackage9.ClientID %>", "<%=TxtPackage10.ClientID %>")
                var HidPackageCtrl = new Array("<%=TxtHidRebind.ClientID %>", "<%=TxtHidRebind1.ClientID %>", "<%=TxtHidRebind2.ClientID %>", "<%=TxtHidRebind3.ClientID %>", "<%=TxtHidRebind4.ClientID %>", "<%=TxtHidRebind6.ClientID %>", "<%=TxtHidRebind7.ClientID %>", "<%=TxtHidRebind8.ClientID %>", "<%=TxtHidRebind9.ClientID %>", "<%=TxtHidRebind10.ClientID %>")
                var DdlPackageCtrl = new Array("<%=DdlPackageRate.ClientID %>", "<%=DdlPackageRat1.ClientID %>", "<%=DdlPackageRat2.ClientID %>", "<%=DdlPackageRat3.ClientID %>", "<%=DdlPackageRat4.ClientID %>", "<%=DdlPackageRat5.ClientID %>", "<%=DdlPackageRat6.ClientID %>", "<%=DdlPackageRat8.ClientID %>", "<%=DdlPackageRat9.ClientID %>", "<%=DdlPackageRat10.ClientID %>")
                var DdlTreatDrCtrl = new Array("<%=DDlTreatingDoctor.ClientID %>", "<%=DDlTreatingDoctor2.ClientID %>", "<%=DDlTreatingDoctor3.ClientID %>", "<%=DDlTreatingDoctor4.ClientID %>", "<%=DDlTreatingDoctor5.ClientID %>", "<%=DDlTreatingDoctor6.ClientID %>", "<%=DDlTreatingDoctor7.ClientID %>", "<%=DDlTreatingDoctor8.ClientID %>", "<%=DDlTreatingDoctor9.ClientID %>", "<%=DDlTreatingDoctor10.ClientID %>")
                for (i = 0; i < TxtPackageCtrl.length; i++) {
                    if (document.getElementById(TxtPackageCtrl[i])) {
                        var pacakegename1 = document.getElementById(TxtPackageCtrl[i]).value;
                        if ((pacakegename1.length > 2) && (pacakegename1 != "Enter at least 3 Character of Package Name")) {
                            if (document.getElementById(HidPackageCtrl[i]).value.length < 3) {
                                document.getElementById(TxtPackageCtrl[i]).value = "";
                                document.getElementById(DdlPackageCtrl[i]).value = "Select";
                                CalculateTrCost();
                                return false;
                            }
                            else {
                                if (document.getElementById(DdlPackageCtrl[i]).value == "Select") {
                                    alert("Please Select Package Rate !!");
                                    document.getElementById(DdlPackageCtrl[i]).focus();
                                    return false;
                                }
                                if (document.getElementById(DdlTreatDrCtrl[i]).value == "Select Treating Doctor") {
                                    alert("Please Select Treatment Doctor !!");
                                    document.getElementById(DdlTreatDrCtrl[i]).focus();
                                    return false;
                                }
                            }
                        }
                    }
                }

            }

            if (document.getElementById('<%=txttcost.ClientID %>').value.length < 3) {
                alert("Please Enter Treatment Cost !!");
                document.getElementById('<%=txttcost.ClientID %>').focus();
                return false;
            }
            if (isNaN(document.getElementById('<%=txttcost.ClientID %>').value)) {
                alert("Please Enter Valid Treatment Cost !!");
                document.getElementById('<%=txttcost.ClientID %>').focus();
                return false;
            }


            //karthick added 12/022015 for Upload signed and sealed form
            var regexprss = /(.JPG|.JPEG|.GIF|.PDF|.jpeg|.jpg|.gif|.pdf)$/;
            var strtypes = '<%= Request.QueryString["reqtype"] %>';
//if(strtypes != "rerequest")
//{
//    if(document.getElementById('<%=SignedSealedForm.ClientID%>').value.length>0)
//    {
//        if (document.getElementById('<%=SignedSealedForm.ClientID%>').value.search(regexprss)==-1) 
            //        {
            //            alert("Only pdf, jpg and gif File Format is Allowed !!");
            //            return false;
            //        }
            //    }        
            //    else
            //    {
            //        alert("Please Upload signed and sealed form !!");
            //        return false;
            //    }
            //}

            var regexpr = /(.JPG|.JPEG|.GIF|.PDF|.jpeg|.jpg|.gif|.pdf)$/;
            var flag = true;
            var control = new Array("<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>","<%=File4.ClientID%>","<%=File5.ClientID%>","<%=File6.ClientID%>","<%=File7.ClientID%>","<%=File8.ClientID%>","<%=File9.ClientID%>","<%=File10.ClientID%>","<%=File11.ClientID%>","<%=File12.ClientID%>","<%=File13.ClientID%>","<%=File14.ClientID%>","<%=File15.ClientID%>","<%=File16.ClientID%>","<%=File17.ClientID%>","<%=File18.ClientID%>","<%=File19.ClientID%>","<%=File20.ClientID%>");

            for (i = 0; i < 20; i++) {
                if (document.getElementById(control[i])) {
                    if (document.getElementById(control[i]).value.length > 3) {
                        if (document.getElementById(control[i]).value.search(regexpr) == -1) {
                            flag = false;
                            break;
                        }
                    }
                }
            }
            if (!flag) {
                alert("Only pdf, jpg and gif File Format is Allowed !!");
                return false;
            }
            //if(!Remove())
            //{
            //return false;
            //} 
            if (!ValidateDate()) {
                return false;
            }

            document.getElementById('<%=BtnSubmit.ClientID%>').style.display = 'none';
            setTimeout("document.getElementById('<%=BtnSubmit.ClientID%>').style.display=''", 10000);

            onUpdating();
        }

        function compareDate(fromDate, toDate) {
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
                return true;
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
            else {
                flag = true;
            }
            if (flag) {
                return false;
            }

        }

        function compareDatewithEqual(fromDate, toDate) {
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
                return true;
            }
            else if (parseInt(year1, 10) == parseInt(year2, 10)) {
                if (parseInt(month1, 10) < parseInt(month2, 10)) {
                    return true;
                }
                else if (parseInt(month1, 10) == parseInt(month2, 10)) {
                    if (parseInt(day1, 10) < parseInt(day2, 10)) {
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
            else {
                flag = true;
            }
            if (flag) {
                return false;
            }

        }

        function validate(thisObject) {
            var input = Math.round(thisObject.value);
            if (input.length > 0) {
                var costwords = ConvertNumToWords(input) + " Rupees Only";
                alert(costwords);
                document.getElementById('<%=Txttcostwords.ClientID%>').innerHTML = costwords;
                document.getElementById('<%=HidCostWords.ClientID%>').value = costwords;
            }
            else {
                document.getElementById('<%=Txttcostwords.ClientID%>').value = "";
                document.getElementById('<%=HidCostWords.ClientID%>').value = "";
            }
        }

        function d1(x) {
            switch (x) {
                case '0': n = ""; break;
                case '1': n = " One "; break;
                case '2': n = " Two "; break;
                case '3': n = " Three "; break;
                case '4': n = " Four "; break;
                case '5': n = " Five "; break;
                case '6': n = " Six "; break;
                case '7': n = " Seven "; break;
                case '8': n = " Eight "; break;
                case '9': n = " Nine "; break;
                default: n = "Not a Number";
            }
            return n;
        }

        function d2(x) {
            switch (x) {
                case '0': n = ""; break;
                case '1': n = ""; break;
                case '2': n = " Twenty "; break;
                case '3': n = " Thirty "; break;
                case '4': n = " Fourty "; break;
                case '5': n = " Fifty "; break;
                case '6': n = " Sixty "; break;
                case '7': n = " Seventy "; break;
                case '8': n = " Eighty "; break;
                case '9': n = " Ninety "; break;
                default: n = "Not a Number";
            }
            return n;
        }

        function d3(x) {
            switch (x) {
                case '0': n = " Ten "; break;
                case '1': n = " Eleven "; break;
                case '2': n = " Twelve "; break;
                case '3': n = " Thirteen "; break;
                case '4': n = " Fourteen "; break;
                case '5': n = " Fifteen "; break;
                case '6': n = " Sixteen "; break;
                case '7': n = " Seventeen "; break;
                case '8': n = " Eighteen "; break;
                case '9': n = " Nineteen "; break;
                default: n = "Not a Number";
            }
            return n;
        }

        function convert(input) {
            var inputlength = input.length;

            var x = 0;
            var teen1 = "";
            var teen2 = "";
            var teen3 = "";

            var invalidNum = "";
            var a1 = "";
            var a2 = "";
            var a3 = "";
            var a4 = "";
            var a5 = "";
            digit = new Array(inputlength);

            for (i = 0; i < inputlength; i++) {
                digit[inputlength - i] = input.charAt(i)
            };

            store = new Array(9);

            for (i = 0; i < inputlength; i++) {
                x = inputlength - i;

                switch (x) {
                    case x = 9: d1(digit[x]); store[x] = n; break;
                    case x = 8: if (digit[x] == "1") { teen3 = "yes" }
                    else { teen3 = "" }; d2(digit[x]); store[x] = n; break;
                    case x = 7: if (teen3 == "yes") { teen3 = ""; d3(digit[x]) }
                    else { d1(digit[x]) }; store[x] = n; break;
                    case x = 6: d1(digit[x]); store[x] = n; break;
                    case x = 5: if (digit[x] == "1") { teen2 = "yes" }
                    else { teen2 = "" }; d2(digit[x]); store[x] = n; break;
                    case x = 4: if (teen2 == "yes") { teen2 = ""; d3(digit[x]) }
                    else { d1(digit[x]) }; store[x] = n; break;
                    case x = 3: d1(digit[x]); store[x] = n; break;
                    case x = 2: if (digit[x] == "1") { teen1 = "yes" }
                    else { teen1 = "" }; d2(digit[x]); store[x] = n; break;
                    case x = 1: if (teen1 == "yes") { teen1 = ""; d3(digit[x]) }
                    else { d1(digit[x]) }; store[x] = n; break;
                }
                if (store[x] == "Not a Number") { invalidNum = "yes" };

                switch (inputlength) {
                    case 1: store[2] = "";
                    case 2: store[3] = "";
                    case 3: store[4] = "";
                    case 4: store[5] = "";
                    case 5: store[6] = "";
                    case 6: store[7] = "";
                    case 7: store[8] = "";
                    case 8: store[9] = "";
                }

                if (store[9] != "") { a1 = " Hundred, " } else { a1 = "" };
                if ((store[9] != "") || (store[8] != "") || (store[7] != "")) { a2 = " Million, " } else { a2 = "" };
                if (store[6] != "") { a3 = " Hundred " } else { a3 = "" };
                if ((store[6] != "") || (store[5] != "") || (store[4] != "")) { a4 = " Thousand, " } else { a4 = "" };
                if (store[3] != "") { a5 = " Hundred " } else { a5 = "" };
            }

            if (invalidNum == "yes") { numName = "Invalid Input" }
            else {
                numName = store[9] + a1 + store[8] + store[7]
                    + a2 + store[6] + a3 + store[5] + store[4]
                    + a4 + store[3] + a5 + store[2] + store[1];
            }

            store[1] = ""; store[2] = ""; store[3] = "";
            store[4] = ""; store[5] = ""; store[6] = "";
            store[7] = ""; store[8] = ""; store[9] = "";
            if (numName == "") { numName = "Zero" };

            document.getElementById('<%=Txttcostwords.ClientID%>').value = numName + " Only";
            document.getElementById('<%=HidCostWords.ClientID%>').value = numName + " Only";

            return true;
        }

        function showpre(eId, state) {
            //alert(eId);
            if (e = document.getElementById(eId)) {
                if (state == null) {
                    e.style.display = (state ? 'none' : '');
                    state = e.style.display == 'none';
                }
            }
        }

        function ShowHideExpectedDateSurgery() {
            if (window.document.forms[0].rbtnTreatementType[0].checked == true) {
                window.document.forms[0].txtExpectedDateSurgery.blur();
                window.document.forms[0].txtExpectedDateSurgery.disabled = true;
            }
            else {
                window.document.forms[0].txtExpectedDateSurgery.blur();
                window.document.forms[0].txtExpectedDateSurgery.disabled = false;
            }
        }

        function validateRelatedRenNo() {
            var RelatedRefNo = document.getElementById('<%=txtRelatedRefNo.ClientID%>').value;
            if (RelatedRefNo.length == 0) {
                alert('Please Enter Earlier Related Preauth Ref. No. ');
                document.getElementById('<%=txtRelatedRefNo.ClientID%>').focus();
                return false;
            }
            if (RelatedRefNo.length < 5 || RelatedRefNo.length > 30) {
                alert('Please Enter Valid Earlier Related Preauth Ref. No. ');
                document.getElementById('<%=txtRelatedRefNo.ClientID%>').focus();
                return false;
            }
        }

        function ConfirmSave() {
            var Ok = confirm('Are You Sure To Delete This Item?');
            if (Ok) {
                document.getElementById('<%=txtRelatedRefNo.ClientID%>').value = "";
                document.getElementById('<%=txtRelatedRefNo.ClientID%>').focus();
                return true;
            }
            else {
                return false;
            }
        }
        function CheckBoxListSelect() {
            var chkBoxList = document.getElementById('<%=CBLIllnessReasons.ClientID%>');
            var chkBoxCount = chkBoxList.getElementsByTagName("input");
            if (chkBoxCount[7].checked) {
                for (var i = 0; i < chkBoxCount.length - 1; i++) {
                    chkBoxCount[i].checked = false;
                }
            }
        }

        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }
    </script>
    <script type="text/javascript" language="javascript">

        var isvalid = false;
        function ValidateSpecialistAval() {
            if (document.getElementById('<%=TxtDocName.ClientID %>').value.length < 1) {
                isvalid = false;
            }
        }
        function SecialistSelected(source, eventArgs) {
            var specialistname = eventArgs.get_value();
            var Arrspecialistname = specialistname.split("|");
            document.getElementById('<%=Hidspecialist.ClientID %>').value = specialistname[0];
            document.getElementById('<%=ddlDoctQualifiation.ClientID %>').value = Arrspecialistname[1];
            if (specialistname.length > 3) {
                isvalid = true;
            }
            if (document.getElementById('<%=Hidspecialist.ClientID %>').value.length == 0) {
                document.getElementById('<%=ddlDoctQualifiation.ClientID %>').value = "Select";
            }

        }

        function ValidateSpecialistname() {
            if (document.getElementById('<%=TxtDocName.ClientID %>').value.length > 0) {
                if (!isvalid) {

                    document.getElementById('<%=TxtDocName.ClientID %>').value = "";
                    document.getElementById('<%=Hidspecialist.ClientID %>').value = "";
                    return false;
                }
                if (document.getElementById('<%=Hidspecialist.ClientID%>').value.length < 3) {
                    alert('Invalid Doctor Name');
                    document.getElementById('<%=TxtDocName.ClientID %>').value = "";
                    return false;
                }
            }
        }


    </script>
    <script type="text/javascript" language="javascript">
        function CheckMax() {
            var num1 = document.getElementById('<%=TxtMin.ClientID %>').value;
            if (num1 > 59) {
                alert('Please Enter Value between 0 to 59');
                document.getElementById('<%=TxtMin.ClientID %>').value = '';
                document.getElementById('<%=TxtMin.ClientID %>').focus();
                return false;
            }
            return true;
        }
    </script>
         <script type="text/javascript" language="javascript" id="Script2">
             function ValidateAAdhaar(aadhaartype) {
                 if (document.getElementById('<%=rbScanType.ClientID %>').value == "0") {
                 alert("Please Select Scheme !!");
                 document.getElementById('<%=rbScanType.ClientID %>').focus();
                 return false;
             }

             if (document.getElementById('<%=TxtAadhaarNo.ClientID %>').value.length != 12) {
                 alert("Please Enter the Valid 12 digit Aadhaar No!!");
                 //document.getElementById('<%=TxtAadhaarNo.ClientID %>').focus();
                 return false;
             }
            
             //alert(aadhaartype);
             if (aadhaartype == "Otp") {
                 if (document.getElementById('<%=txtOTP.ClientID %>').value.length < 5 ||document.getElementById('<%=txtOTP.ClientID %>').value =="Enter Aadhaar OTP No.") {
                     alert("Please Enter the Valid OTP!!");
                     //document.getElementById('<%=txtOTP.ClientID %>').focus();
                         return false;
                     }

                 }
             }
         </script>
    <style type="text/css">
        .auto-style1 {
            font-family: tahoma;
            font-size: 11px;
            font-weight: bold;
            line-height: 15px;
            height: 27px;
        }

        .auto-style2 {
            height: 27px;
        }
    </style>
</head>
<body onload="hidecell();">
    <center>
        <center>
            <form id="form1" runat="server">
                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                <input type="hidden" id="Specialitynametxt" runat="server" />
                <table width="99%" style="text-align: left;" class="content">
                    <tr>
                        <td colspan="4">
                            <a id="a_ppnhome" href="../PPN/Hospital/UI/HospitalPreauthInbox.aspx" runat="server" class="formbutton" visible="false">&nbsp; Home &nbsp; </a>
                            <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label>
                            <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
                                <div class="container">
                                    <div class="header">Please Wait...Your Request is Submitting...</div>
                                    <div class="body">
                                        <img src="../imagesNew/activity.gif" alt="" />
                                    </div>
                                </div>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" class="gridheader">Patient/Member Information &nbsp;&nbsp;
                            <asp:Label ID="lblCovid" CssClass="covidlbl" runat="server" Text="COVID Case" Visible="false" />
                        </td>

                    </tr>
                    <tr class="contentBack">
                        <td class="contentField">
                            <asp:Label ID="Label10" runat="server"> District <sup>*</sup></asp:Label></td>
                        <td>
                            <asp:Label ID="lblDistrictLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                            <asp:DropDownList ID="ddlDistrict" runat="server" Width="98%" AutoPostBack="true"
                                OnSelectedIndexChanged="ddlDistrict_SelectedIndexChanged" CssClass="content">
                            </asp:DropDownList>
                        </td>
                        <td class="contentField" style="width: 25%">
                            <asp:Label ID="Label11" runat="server" Text="  Patient City/Taluk"></asp:Label>

                            &nbsp;</td>
                        <td>

                            <asp:UpdatePanel ID="UpdatePanel80" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlTaluk" runat="server" Width="98%" CssClass="content">
                                    </asp:DropDownList>
                                    <asp:Label ID="lblTalukLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlDistrict" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>


                    <tr class="contentBack">
                        <td class="contentField" style="width: 25%">Health Scheme</td>
                        <td style="width: 25%">
                            <input id="txtScheme" style="width: 98%;" type="text" runat="server" maxlength="100" disabled="disabled" />
                        </td>
                        <td class="contentField">
                            <asp:Label ID="Label9" runat="server"> Scan Type <sup>*</sup></asp:Label></td>
                        <td>
                            <asp:RadioButtonList ID="rbScanType" runat="server" Width="98%" CssClass="content" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rbScanType_SelectedIndexChanged">

                                <asp:ListItem Value="MRI" Selected="True">MRI</asp:ListItem>
                                <asp:ListItem Value="CT">CT</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>

                    </tr>
                    <tr>
                        <td class="contentField" style="width: 25%">IP/OP</td>
                        <td style="width: 25%">
                            <asp:RadioButtonList ID="rblIPOP" runat="server" Width="98%" CssClass="content" RepeatDirection="Horizontal">

                                <asp:ListItem Value="OP">OP</asp:ListItem>
                                <asp:ListItem Value="IP" Selected="True">IP</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td class="contentField" style="width: 25%">
                            <asp:Label ID="Label15" runat="server" Text="Kutumba Search"></asp:Label>
                            <asp:DropDownList ID="ddlKutumba" runat="server" Font-Bold="true" Width="50%">
                                <asp:ListItem Value="RC">RationCard No</asp:ListItem>
                                <asp:ListItem Value="A">Aadhaar No</asp:ListItem>
                                <asp:ListItem Value="K">Kutumba ID</asp:ListItem>
                            </asp:DropDownList>
                            &nbsp;</td>
                        <td>
                            <input id="txtKutumbaID" runat="server" type="text" style="width: 75%;" maxlength="50" cssclass="content" />
                            <asp:ImageButton ID="ImgbtnKutumba" runat="server" ImageAlign="Bottom" ImageUrl="~/images/clicky-hover.gif" OnClick="ImgbtnKutumba_Click" Visible="true" />
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td class="contentField" style="width: 25%">
                            <asp:Label ID="lblCardno" runat="server" Text="Ration Card No./Family Card No."></asp:Label>

                            &nbsp;</td>
                        <td>
                            <input id="txtFamilyCardNo" runat="server" type="text" style="width: 75%;" maxlength="50" cssclass="content" />
                            <asp:ImageButton ID="ImageButton2" runat="server" ImageAlign="Bottom" ImageUrl="~/images/clicky-hover.gif" OnClick="ImageButton2_Click" Visible="true" /></td>

                        </tr>
                    <tr>
                        <td class="contentField" style="width: 25%;vertical-align:text-top;">
                            <asp:Label ID="LblAadhaarNo" runat="server" Text="Aadhaar No"></asp:Label><sup id="Sup1" runat="server">*</sup>
                        </td>
                        <td class="contentField">
                            <input id="TxtAadhaarNo" onkeypress="javascript:return allownumbers(event);" runat="server" type="text" style="width: 50%;" maxlength="12" />
                            <asp:Button ID="BtnRequestOtp" runat="server" CssClass="formbutton" OnClientClick="return ValidateAAdhaar('Normal');" OnClick="BtnRequestOtp_Click" style="width:40%" Text="Request OTP" />
                            <asp:ImageButton ID="btnSrchCardNo" runat="server" ImageAlign="Bottom" ImageUrl="~/images/clicky-hover.gif" OnClick="btnSrchCardNo_Click" Visible="false" />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="TxtAadhaarNo"
                                ErrorMessage="Enter valid Aadhaar  values" Font-Size="Small" ValidationExpression="^(?=.*(\d)(?=\d)(?!\1))\d{7,15}$">*Enter valid Aadhaar no
                            </asp:RegularExpressionValidator>
                        </td>
                        <td class="contentField" style="width: 25%;vertical-align:text-top;" id="td_enteropttext" runat="server">
                            <asp:Label ID="LblAadhaarOTP" runat="server" Text="Enter OTP"></asp:Label>
                        </td>
                        <td id="td_enteropttext1" runat="server">
                            <asp:TextBox ID="txtOTP" runat="server" Style="width: 50%;vertical-align:text-top;"></asp:TextBox>
                            <asp:Button ID="BtnValidateotpAadhaar" runat="server" CssClass="formbutton" OnClientClick="return ValidateAAdhaar('Otp');" OnClick="BtnValidateotpAadhaar_Click" style="width:40%;vertical-align:text-top;" Text="Validate OTP" Enabled="False" />
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender31" runat="server" TargetControlID="txtOTP" WatermarkCssClass="watermarked" WatermarkText="Enter Aadhaar OTP No." />
                            <input id="hdnAadharFlag" runat="server" type="hidden" value="0" />
                            <input id="hdnModeofverify" runat="server" type="hidden" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" class="gridheader">Ref ID:
                            <asp:Label ID="LBLRefId" runat="server"></asp:Label>
                            &nbsp;
                            <asp:Label ID="LblLockedBy" runat="server" Width="48%" ForeColor="red"></asp:Label>
                        </td>
                    </tr>
                    <tr class="contentBack">
                        <td class="contentField" style="width: 25%">Patient Name<sup>*</sup></td>
                        <td style="width: 25%">
                            <input id="txtpname" style="width: 98%;" type="text" runat="server" maxlength="100" /></td>
                        <td class="contentField" style="width: 25%">Date of Birth of the Member<sup>*</sup>
                        </td>
                        <td style="width: 25%">
                            <input id="txtDateOfBirth" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
                            <a id="a3" onclick="cal1x.select(document.getElementById('<%=txtDateOfBirth.ClientID%>'),'a3','dd/MM/yyyy'); return false;">
                                <img alt="" src="../images/calendar.jpg" /></a>
                            <div id="Div3" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()' />

                        </td>
                    </tr>
                    <tr><td></td><td class="contentField"><asp:Label ID="lblbabyof" runat="server" Text="BABY OF"></asp:Label> &nbsp;&nbsp; <asp:CheckBox ID="chkbabyof" AutoPostBack="true" runat="server" OnCheckedChanged="chkbabyof_CheckedChanged"/></td></tr>
                    <tr>
                        <td class="auto-style1">
                            <asp:Label ID="LblEmployer" runat="server"> Age
                            </asp:Label>
                        </td>
                        <td class="auto-style2">
                            <input id="txtage" type="text" runat="server" maxlength="3" style="width: 31px" />
                            &nbsp;&nbsp;<asp:DropDownList ID="DDlage" runat="server" Width="59px" CssClass="content">
                                <asp:ListItem Value="01">Years</asp:ListItem>
                                <asp:ListItem Value="02">Months</asp:ListItem>
                                <asp:ListItem Value="03">Days</asp:ListItem>
                            </asp:DropDownList>&nbsp; &nbsp;&nbsp; 
                            <span class="contentField">Sex</span><sup>*</sup>&nbsp;
                            <asp:DropDownList ID="ddlsex" runat="server" Width="69px" CssClass="content">
                                <asp:ListItem Value="Male">Male</asp:ListItem>
                                <asp:ListItem Value="Female">Female</asp:ListItem>
                            </asp:DropDownList>


                        </td>
                        <td class="auto-style1" style="display: none">
                            <asp:Label ID="LblEmployee" runat="server">Family Head Name
                            </asp:Label>
                        </td>
                        <td class="auto-style2" style="display: none">
                            <input id="txtEmpName" style="width: 98%;" type="text" runat="server" maxlength="30" /></td>
                    </tr>
                    <tr class="contentBack">
                        <td class="contentField">
                            <asp:Label ID="LblTPAPayer" runat="server"> TPA/Payer <sup>*</sup></asp:Label></td>
                        <td>
                            <asp:DropDownList ID="DdlProvider" runat="server" Width="98%" OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged" AutoPostBack="true" CssClass="content">
                            </asp:DropDownList>
                        </td>
                        <td class="contentField">
                            <asp:Label ID="LblTPAZone" runat="server"> Hospital Zone<sup>*</sup></asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DDLtpaZone" runat="server" Width="98%" CssClass="content">
                                    </asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <%--<tr>
<td colspan="4">
<table width="100%" class="content" >
<tr style="width: 100%">
    <td style="width: 24%" class="contentField" id="TR_family" runat="server">
        <asp:Label ID="Label1" runat="server">Family Type</asp:Label></td>
    <td style="width: 24%">
        <asp:DropDownList ID="DropDownList1" runat="server" Width="98%" AutoPostBack="true"
            OnSelectedIndexChanged="ddlFamilyType_SelectedIndexChanged">
        </asp:DropDownList>
        </td>
    <td style="width: 24%" class="contentField">
        <asp:Label ID="Label2" runat="server">Card Type</asp:Label></td>
    <td>
        <asp:DropDownList ID="DropDownList2" runat="server" Width="98%">
        </asp:DropDownList></td>
</tr>
</table>
</td>
</tr>--%>
                    <tr>

                        <td class="contentField" style="width: 25%">
                            <asp:Label ID="lblyaswani" runat="server"></asp:Label></td>
                        <td style="width: 25%; display: none">
                            <input id="hidKGId" style="width: 98%;" type="Text" runat="server" maxlength="100" disabled="disabled" />
                            <input id="hidScheme" style="width: 98%;" type="hidden" runat="server" maxlength="100" /></td>
                    </tr>
                    <tr class="contentBack">
                        <td colspan="4">
                            <table id="tblJSS" runat="server" width="100%" visible="false" cellpadding="0" class="content">

                                <tr>
                                    <td class="contentField" style="width: 25%">Department</td>
                                    <td style="width: 25%">
                                        <input id="txtDepartment" style="width: 98%;" type="text" runat="server" maxlength="100" disabled="disabled" /></td>
                                    <td class="contentField" style="width: 25%">Designation</td>
                                    <td style="width: 25%">
                                        <input id="txtDesignation" style="width: 98%;" type="text" runat="server" maxlength="100" disabled="disabled" /></td>
                                </tr>
                                <tr>
                                    <td class="contentField">Basicpay</td>
                                    <td>
                                        <input id="txtBasicpay" style="width: 98%;" type="text" runat="server" maxlength="100" disabled="disabled" /></td>
                                    <td class="contentField">Adhar Card No</td>
                                    <td>
                                        <input id="txtUID" style="width: 98%;" type="text" runat="server" maxlength="100" disabled="disabled" /></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td class="contentField" style="display: none">
                            <asp:Label ID="LblTpaid_H" runat="server">Family Card No</asp:Label></td>
                        <td style="display: none">
                            <input id="txtpolno" runat="server" type="text" style="width: 98%;" maxlength="50" /></td>
                        <td class="contentField">
                            <asp:Label ID="LblTpaid_H1" runat="server" CssClass="content">Aadhar No/URN No<sup>*</sup></asp:Label>
                        </td>
                        <td>
                            <input id="txttpaid" style="width: 98%;" type="text" runat="server" maxlength="16" /></td>
                    </tr>
                    <%-- added on 16-08-2023 --%>
                    <tr style="display: none">
                        <td class="contentField">
                            <asp:Label ID="lblabhano" runat="server">ABHA No</asp:Label></td>
                        <td>
                            <input id="txtAbhanumber" runat="server" disabled="disabled" type="text" style="width: 98%;" maxlength="50" /></td>
                        <td class="contentField">
                            <asp:Label ID="lblabhaaddress" runat="server" CssClass="content">ABHA Address</asp:Label>
                        </td>
                        <td>
                            <input id="txtAbhaaddress" style="width: 98%;" disabled="disabled" type="text" runat="server" maxlength="30" /></td>
                    </tr>
                    <%-- ended --%>
                    <tr class="contentBack">
                        <td class="contentField">
                            <asp:Label ID="LblMembCast" runat="server">Patient Caste</asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DdlMembCategory" runat="server" CssClass="content"></asp:DropDownList>
                        </td>
                        <td class="contentField">
                            <asp:Label ID="LblRelation" runat="server">Relation with Primary Insured/Main Member</asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="DdlRelation" runat="server" Width="98%" CssClass="content"></asp:DropDownList>
                        </td>
                    </tr>
                    <tr runat="server" id="TR_PolicyProduct">
                        <td class="contentField">Card/Policy Product Type 
                        </td>
                        <td>
                            <asp:TextBox ID="txtcardtype" runat="server" Width="98%" MaxLength="60"></asp:TextBox>
                        </td>
                        <td class="contentField">Employee ID
                        </td>
                        <td>
                            <input id="txtEmpID" runat="server" type="text" style="width: 98%;" maxlength="20" /></td>
                    </tr>
                    <tr>
                        <td class="contentField">
                            <asp:Label ID="LblTokenVal" runat="server">Card Issue Date</asp:Label>
                        </td>
                        <td>
                            <input id="txtCardIssueDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
                            <a id="a1" onclick="cal1x.select(document.getElementById('<%=txtCardIssueDate.ClientID%>'),'a1','dd/MM/yyyy'); return false;">
                                <img alt="" src="../images/calendar.jpg" visible="false" /></a>
                            <div id="Div1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()' />
                        </td>
                        <td class="contentField" style="display: none">If Patient Has Child                      
                        </td>
                        <td style="display: none">
                            <asp:DropDownList ID="ddlChildYesNo" runat="server" CssClass="content">
                                <asp:ListItem Text="Yes" Value="Y" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="No" Value="N"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td class="contentField">Reporting Date to Hospital</td>
                        <td>
                            <input id="txtDateReportingNWH" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
                            <a id="anchor121" onclick="cal1x.select(document.getElementById('<%=txtDateReportingNWH.ClientID%>'),'anchor121','dd/MM/yyyy'); return false;">
                                <img alt="" src="../images/calendar.jpg" /></a>
                            <div id="Div2" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()' />
                        </td>
                        <td class="contentField">Marital Status</td>
                        <td>
                            <asp:DropDownList ID="ddlMaritalStatus" runat="server" CssClass="content"></asp:DropDownList></td>
                    </tr>
                    <tr>
                        <td class="contentField">
                            <asp:Label ID="LblPrmNum" runat="server" Text="Premium paid receipt number" Visible="false"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="TxtPrmNum" runat="server" Style="width: 98%;" MaxLength="50" Visible="false"></asp:TextBox>
                        </td>
                        <td class="contentField" id="TD_Corporate_lbl" runat="server">Employer/Corporate   </td>
                        <td id="TD_Corporate_Val" runat="server">
                            <asp:TextBox ID="txtcorporate" runat="server" MaxLength="50" Style="width: 98%;" Visible="false" />
                            <ajaxToolkit:AutoCompleteExtender ID="ACECorporate" BehaviorID="ACBCorporate" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCorporate" ServicePath="~/CGHS/CorporateAuto.asmx" TargetControlID="txtcorporate" OnClientItemSelected="CorporateAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACECorporate" runat="server" TargetControlID="txtcorporate" WatermarkText="Enter Employer/Corporate" WatermarkCssClass="watermarked" />
                        </td>
                    </tr>
                    <tr class="contentBack" id="Tr_Occupation" visible="false" runat="server">
                        <td class="contentField">
                            <asp:Label ID="LblPatient" runat="server" Text="Patient Occupation"></asp:Label>
                        </td>
                        <td>
                            <input id="TxtPatOccupation" type="text" runat="server" maxlength="50" style="width: 98%;" /></td>
                        <td class="contentField">
                            <asp:Label ID="LblOccupation" runat="server" Text="Employee/Primary Insured Occupation"></asp:Label>
                        </td>
                        <td>
                            <input id="TxtEmpOccupation" type="text" runat="server" maxlength="50" style="width: 98%;" /></td>
                    </tr>
                    <tr class="contentBack" visible="false" runat="server" id="TR_AnnualIncome">
                        <td class="contentField">Telephone No. (with STD)</td>
                        <td>
                            <input id="TxtPhone" type="text" runat="server" style="width: 98%;" maxlength="15" /></td>
                        <td class="contentField">
                            <asp:Label ID="LblMainMemberIncome" runat="server" Text="Main Member Annual Income"></asp:Label>
                        </td>
                        <td>
                            <input id="TxtMainMemIncome" type="text" runat="server" maxlength="10" style="width: 98%;" /></td>
                    </tr>
                    <tr>
                        <td class="contentField">Mobile No.</td>
                        <td>
                            <input id="txtmobile" type="text" runat="server" style="width: 98%;" maxlength="15" /></td>
                        <td class="contentField">
                            <asp:Label ID="Label1" runat="server" Text="Patient IP No. / OP No."></asp:Label></td>
                        <td>
                            <input id="TXTIPNum" style="width: 98%;" type="text" runat="server" maxlength="25" /></td>
                    </tr>
                    <tr id="Tr_Familyhead" runat="server" style="display: none">
                        <td class="contentField">Family Head Date of Birth</td>
                        <td>
                            <input id="Txt_FamilyHeadDob" runat="server" maxlength="25" style="width: 98%;" type="text" disabled="disabled" /></td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr class="contentBack">
                        <td colspan="4">
                            <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                    <table style="width: 100%">
                                        <tr id="TR_familyType" runat="server" visible="false">
                                            <td class="contentField" style="width: 25%">
                                                <asp:Label ID="LblFamilyType" runat="server">Family Type</asp:Label>
                                            </td>
                                            <td style="width: 25%">
                                                <asp:DropDownList ID="DdlFamilyType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlFamilyType_SelectedIndexChanged" Width="98%" CssClass="content">
                                                </asp:DropDownList>
                                            </td>
                                            <td class="contentField" style="width: 25%">Family Card Type</td>
                                            <td style="width: 25%">
                                                <asp:DropDownList ID="DdlFamilyCardType" runat="server" Width="98%" CssClass="content">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                                    <asp:AsyncPostBackTrigger ControlID="DdlFamilyType" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr class="contentBack">
                        <td class="contentField">
                            <asp:Label ID="LblAddress" runat="server">Address </asp:Label>
                        </td>
                        <td>
                            <textarea id="txtaddr" runat="server" rows="2" style="width: 98%;" cols="2"></textarea></td>
                        <td class="contentField">Patient Photo<sup>*</sup></td>
                        <td>
                            <img alt="" src="" runat="server" id="ImgPhoto" />
                            <input type="hidden" runat="server" id="Hid_PatientPhoto" />
                            <asp:FileUpload ID="FilePatientPhoto" runat="server" Width="60%" />
                        </td>
                        <%--<td class="contentField" >
E-Mail <asp:RegularExpressionValidator ID="revmailtor1" runat="server" ControlToValidate="txtmail"
ErrorMessage="Enter Correct Mail Format" Font-Size="XX-Small" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
>Enter Correct Mail Format</asp:RegularExpressionValidator></td>
<td >
<input id="txtmail" runat="server" type="text" style="width: 98%;" maxlength="45" /></td>--%>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                    <table style="width: 100%">
                                        <tr id="TR_Village" runat="server" visible="false">
                                            <td class="contentField" style="width: 25%">
                                                <asp:Label ID="LblVillageH" runat="server">Patient Village </asp:Label>
                                            </td>
                                            <td style="width: 25%">
                                                <asp:TextBox ID="TxtVillage" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
                                                <ajaxToolkit:AutoCompleteExtender ID="ACEVillage" BehaviorID="ACBVillage" runat="server" MinimumPrefixLength="3" ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx" TargetControlID="TxtVillage" OnClientItemSelected="VillageAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TBEVillage" runat="server" TargetControlID="TxtVillage" WatermarkText="Enter Village Name" WatermarkCssClass="watermarked" />
                                            </td>
                                            <td class="contentField" style="width: 25%">
                                                <asp:Label ID="LblCity" runat="server">Patient City/Taluk  </asp:Label>
                                            </td>
                                            <td style="width: 25%">
                                                <asp:TextBox ID="CityTB" runat="server" Width="98%" MaxLength="20" Visible="false"></asp:TextBox>
                                                <ajaxToolkit:AutoCompleteExtender ID="ACETaluk" BehaviorID="ACBTaluk" runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx" TargetControlID="CityTB" OnClientItemSelected="TalukAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk" runat="server" TargetControlID="CityTB" WatermarkText="Enter Taluk Name" WatermarkCssClass="watermarked" />
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlDistrict" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr class="contentBack" style="display: none">
                        <td class="contentField">
                            <asp:Label ID="LblPatDistrict" runat="server">Patient District </asp:Label></td>
                        <td>
                            <asp:TextBox ID="TxtDistrict" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="ACEDistrict" BehaviorID="ACBDistrict" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx" TargetControlID="TxtDistrict" OnClientItemSelected="DistrictAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict" runat="server" TargetControlID="TxtDistrict" WatermarkText="Enter Patient District" WatermarkCssClass="watermarked" />

                        </td>
                        <td class="contentField">State</td>
                        <td>
                            <asp:TextBox ID="TxtState" runat="server" Width="98%" MaxLength="50"></asp:TextBox></td>
                    </tr>
                    <tr runat="server" id="TR_Country">
                        <td class="contentField" style="display: none">
                            <asp:Label ID="LblCountryH" runat="server">Society Name</asp:Label>
                        </td>
                        <td style="display: none">
                            <asp:TextBox ID="CountryTB" runat="server" Width="98%" MaxLength="20"></asp:TextBox></td>
                        <td class="contentField">Postal Code</td>
                        <td>
                            <asp:TextBox ID="PostalCodeTB" runat="server" Width="98%" MaxLength="6"></asp:TextBox></td>
                    </tr>
                    <tr class="contentBack" id="TR_EmployerVillage" visible="false" runat="server">
                        <td class="contentField">
                            <asp:Label ID="LblEmployerVillage" runat="server">Employer/Cooperative Society Village
                            </asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="TxtEmployerVillage" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="ACEVillage1" BehaviorID="ACBVillage1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx" TargetControlID="TxtEmployerVillage" OnClientItemSelected="VillageAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender26" runat="server" TargetControlID="TxtEmployerVillage" WatermarkText="Enter Cooperative Society Village" WatermarkCssClass="watermarked" />
                        </td>
                        <td class="contentField">
                            <asp:Label ID="LblEmployerTaluk" runat="server">Employer/Cooperative Society Taluk
                            </asp:Label></td>
                        <td>
                            <asp:TextBox ID="TxtEmployerTaluk" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="ACETaluk1" BehaviorID="ACBTaluk1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx" TargetControlID="TxtEmployerTaluk" OnClientItemSelected="TalukAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk1" runat="server" TargetControlID="TxtEmployerTaluk" WatermarkText="Enter Cooperative Society Taluk" WatermarkCssClass="watermarked" />
                        </td>
                    </tr>
                    <tr class="contentBack" style="display: none">
                        <td class="contentField">RSBY Smart Card No. </td>
                        <td>
                            <input id="txtmail" runat="server" type="text" style="width: 98%;" maxlength="45" /></td>
                        <td class="contentField" id="Td_InsComp" runat="server" visible="false">Insurance Company </td>
                        <td>
                            <asp:DropDownList ID="DdlInsComp" runat="server" Width="98%" CssClass="content" Visible="false">
                            </asp:DropDownList>

                        </td>

                        <td class="contentField" id="Td1" runat="server" visible="false">YESHASVINI UHID NO: </td>
                        <td id="Td2" runat="server" visible="false">
                            <asp:TextBox ID="txtYesUhid" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
                        </td>

                        <%--<td class="contentField" >
<asp:Label ID="LblEmployerDistrict" runat="server"  Visible="false">Employer/Cooperative Society District
</asp:Label></td>
<td>
<asp:TextBox ID="TxtEmployerDistrict" runat="server" Width="98%" MaxLength="50" Visible="false"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACEDistrict1" BehaviorID="ACBDistrict1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx" TargetControlID="TxtEmployerDistrict" OnClientItemSelected ="DistrictAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict1" runat="server"  TargetControlID="TxtEmployerDistrict" WatermarkText="Enter Cooperative Society District" WatermarkCssClass="watermarked" />
</td>--%>
                    </tr>
                    <tr id="TrAccidentvictims" runat="server" visible="false">
                        <td class="contentField">Accident Victims
                        </td>
                        <td>
                            <asp:CheckBox ID="chkbxAccidentVictims" runat="server" Visible="false" />
                            <asp:Label ID="Label7" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>

                    <tr id="TrAcidVictim" runat="server" visible="false">
                        <td class="contentField">Acid Victims
                        </td>
                        <td>
                            <asp:CheckBox ID="chkbxAcidVictims" runat="server" Visible="false" />
                            <asp:Label ID="Label8" runat="server" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="contentField">
                            <asp:Label ID="LblEmployerDistrict" runat="server" Visible="false">Employer/Cooperative Society District
                            </asp:Label></td>
                        <td>
                            <asp:TextBox ID="TxtEmployerDistrict" runat="server" Width="98%" MaxLength="50" Visible="false"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="ACEDistrict1" BehaviorID="ACBDistrict1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx" TargetControlID="TxtEmployerDistrict" OnClientItemSelected="DistrictAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict1" runat="server" TargetControlID="TxtEmployerDistrict" WatermarkText="Enter Cooperative Society District" WatermarkCssClass="watermarked" />
                        </td>
                        <td></td>
                    </tr>

                    <tr class="contentBack">
                        <td colspan="4">
                            <asp:UpdatePanel ID="UpdatePanel76" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                    <table style="width: 100%">
                                        <div class="fl w100p" runat="server" id="divCovid" visible="false">
                                            <tr>
                                                <td class="contentField" width="25%">COVID SRF Id</td>
                                                <td width="25%">
                                                    <asp:TextBox ID="txtCovidRefId" runat="server" Enabled="false" Width="98%"></asp:TextBox>
                                                </td>
                                                <td width="25%" class="contentField">National Identity Type</td>
                                                <td width="25%">
                                                    <asp:TextBox ID="txtNatIdType" runat="server" Enabled="false" Width="98%"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="contentField">National Identity No</td>
                                                <td>
                                                    <asp:TextBox ID="txtNatIdNo" runat="server" Enabled="false" Width="98%"></asp:TextBox>
                                                </td>
                                                <%--<td class="contentField" id="lblfms" runat="server" >Admission Date as per FMS</td>--%>
                                                <td>
                                                    <asp:HiddenField ID="hdnfmsdoa" runat="server" />
                                                    </asp:Label></td>

                                                <td>
                                                    <asp:HiddenField ID="hdn_isCovid" runat="server" />
                                                    <asp:HiddenField ID="hdnaccidentVictims" runat="server" />
                                                    <asp:HiddenField ID="hdnAcidVictim" runat="server" />
                                                    <asp:HiddenField ID="hdn_DraftStatus" runat="server" />
                                                </td>
                                            </tr>
                                        </div>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" class="gridheader">Referrer Details</td>
                    </tr>
                    <tr>
                        <td class="contentField">Referrer Type</td>
                        <td>
                            <asp:DropDownList ID="ddlReferrer" runat="server" Width="98%" Enabled="false" CssClass="content">
                                <asp:ListItem Value="100147" Selected="True">WALK IN</asp:ListItem>
                            </asp:DropDownList></td>
                        <td class="contentField">Date of Referal</td>
                        <td>
                            <input id="txtreferaldate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
                            <a id="a5" onclick="cal1x.select(document.getElementById('<%=txtreferaldate.ClientID%>'),'a5','dd/MM/yyyy'); return false;">
                                <img alt="" src="../images/calendar.jpg" /></a>
                            <div id="Div5" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()' />
                        </td>
                    </tr>

                    <tr>
                        <td class="contentField"></td>
                        <td></td>

                        <td>
                            <asp:Button ID="btnDraft" runat="server" Text="Save Beneficiary" OnClick="btnDraft_Click" />
                            <asp:HiddenField ID="hdnDRaft" runat="server" Value="0" />
                        </td>
                        <td></td>
                    </tr>

                    <tr style="display: none">
                        <td class="contentField">Referal ID</td>
                        <td>
                            <asp:TextBox ID="TxtReferalId" runat="server" Width="98%" MaxLength="30" /></td>
                        <td class="contentField">Referal Remarks</td>
                        <td>
                            <asp:TextBox ID="txtReferrerRemarks" runat="server" Width="98%" MaxLength="500" TextMode="MultiLine"></asp:TextBox></td>
                    </tr>
                    <tr style="display: none">
                        <td class="contentField">Referred From</td>
                        <td>
                            <asp:TextBox ID="txtReferredFm" runat="server" Width="98%" MaxLength="100" /></td>
                        <td></td>
                    </tr>
                    <tr style="display: none">
                        <td colspan="4">

                            <table style="width: 100%" id="tblHealthCampData" runat="server" visible="false">

                                <tr>
                                    <td colspan="4" class="gridheader">Health Camp Details</td>
                                </tr>
                                <tr>
                                    <td style="width: 25%" class="contentField">Hospital name</td>
                                    <td style="width: 25%">
                                        <asp:Label ID="lblHospName" runat="server"></asp:Label></td>
                                    <td style="width: 25%" class="contentField">Camp Location</td>
                                    <td style="width: 25%">
                                        <asp:Label ID="lblCampLocation" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td style="width: 25%" class="contentField">Camp District</td>
                                    <td style="width: 25%">
                                        <asp:Label ID="lblCampDistrict" runat="server"></asp:Label></td>
                                    <td style="width: 25%" class="contentField">Camp Taluk</td>
                                    <td style="width: 25%">
                                        <asp:Label ID="lblCampTaluk" runat="server"></asp:Label></td>
                                </tr>
                            </table>

                        </td>
                    </tr>
                    <tr>
                        <td class="gridheader" colspan="4">Patient Medical Details 
                        </td>
                    </tr>
                    <tr class="contentBack">
                        <td class="contentField">Chief Complaints/Admission Ailment<sup>*</sup>
                        </td>
                        <td colspan="3">
                            <input id="txtailment" runat="server" style="width: 98%;" type="text" maxlength="200" />
                        </td>
                    </tr>

                    <tr class="contentBack">
                        <td class="contentField">Body Parts<sup>*</sup>
                        </td>
                        <td colspan="3">
                            <asp:DropDownList ID="ddlbodyparts" runat="server" Width="50%" CssClass="content" AutoPostBack="true">
                            </asp:DropDownList></td>


                    </tr>
                    <tr>
                        <td class="gridheader" colspan="4">Patient Medical History
                        </td>
                    </tr>
                    <tr class="contentBack">
                        <td class="contentField">Duration of Present Ailment
                        </td>
                        <td colspan="3">
                            <input id="txtdofpail" runat="server" type="text" style="width: 98%" maxlength="200" />
                        </td>
                    </tr>
                    <tr>
                        <td class="contentField">Past History of Present Ailment
                        </td>
                        <td colspan="3">
                            <input id="txtehistory" runat="server" type="text" style="width: 98%" maxlength="200" />
                        </td>
                    </tr>
                    <tr class="contentBack" id="TR_RelevantClinical" runat="server">
                        <td class="contentField">Relevant Clinical Findings
                        </td>
                        <td colspan="3">
                            <input id="txtcfinding" runat="server" type="text" style="width: 98%" maxlength="200" />
                        </td>
                    </tr>
                    <tr id="TR_PEDComplication" runat="server">
                        <td class="contentField">Whether Present Ailment is a Complication of any Chronic/
Pre-Existing Disease/ Operation
                        </td>
                        <td colspan="3">
                            <asp:RadioButtonList ID="rbPredis" runat="server" RepeatDirection="Horizontal">
                                <asp:ListItem>Yes</asp:ListItem>
                                <asp:ListItem>No</asp:ListItem>
                                <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                            </asp:RadioButtonList>
                            <asp:TextBox ID="TxtComplication" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server"
                                TargetControlID="TxtComplication"
                                WatermarkText="If Yes, Since When & Remarks"
                                WatermarkCssClass="watermarked" />
                        </td>
                    </tr>
                    <tr id="TR_Causes" runat="server">
                        <td class="contentField">Whether present illness is due to 
                        </td>
                        <td colspan="3">
                            <asp:CheckBoxList ID="CBLIllnessReasons" runat="server" RepeatDirection="Horizontal">
                            </asp:CheckBoxList>
                        </td>
                    </tr>
                    <tr class="gridheader">
                        <td colspan="3">Diagnosis<sup>*</sup>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="LblIcd_H">ICD Code</asp:Label></td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            <asp:TextBox ID="txtpdiagnosis1" runat="server" Rows="3" TextMode="MultiLine" Width="98%" MaxLength="200"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="TxtICD1" runat="server" Width="95%"></asp:TextBox>
                            <%--<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="TxtICD1" OnClientItemSelected ="ICDSelected" > </ajaxToolkit:AutoCompleteExtender>--%>

                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageIDC" ServicePath="../CGHS/ICDPackageMapping.asmx" TargetControlID="TxtICD1"></ajaxToolkit:AutoCompleteExtender>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server"
                                TargetControlID="TxtICD1" WatermarkText="Enter ICD 11 code" WatermarkCssClass="watermarked" />
                        </td>
                    </tr>
                    <tr class="gridheader" id="TR_Diff1" runat="server">
                        <td colspan="3">Differential Diagnosis
                        </td>
                        <td>ICD Code</td>
                    </tr>
                    <tr id="TR_Diff2" runat="server">
                        <td colspan="3">
                            <asp:TextBox ID="txtpdiagnosis2" runat="server" Rows="3" TextMode="MultiLine" Width="98%" MaxLength="200"></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="TxtICD2" runat="server" Width="95%"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender3" BehaviorID="AutoCompleteBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="TxtICD2" OnClientItemSelected="ICDSelected"></ajaxToolkit:AutoCompleteExtender>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server"
                                TargetControlID="TxtICD2" WatermarkText="Enter ICD code" WatermarkCssClass="watermarked" />
                        </td>
                    </tr>
                    <tr class="gridheader">
                        <td colspan="3">Plan of Treatment<sup>*</sup>
                        </td>
                        <td>
                            <asp:Label runat="server" ID="LblIcd_H1">ICD 10 PCS Code</asp:Label></td>
                    </tr>
                    <tr class="contentBack">
                        <td class="contentField">Investigations
                        </td>
                        <td colspan="2">
                            <input id="txtinvest" runat="server" style="width: 98%;" type="text" maxlength="200" />
                        </td>
                        <td>
                            <asp:TextBox ID="TxtCPT1" runat="server" Width="95%"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender5" BehaviorID="AutoCompleteBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT1" OnClientItemSelected="ICDSelected"></ajaxToolkit:AutoCompleteExtender>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server"
                                TargetControlID="TxtCPT1" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="watermarked" />
                        </td>
                    </tr>
                    <tr style="display: none">
                        <td class="contentField">Intensive Care
                        </td>
                        <td colspan="2">
                            <input id="txtintensive" runat="server" style="width: 98%;" type="text" maxlength="200" />
                        </td>
                        <td>
                            <asp:TextBox ID="TxtCPT2" runat="server" Width="95%"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender6" BehaviorID="AutoCompleteBehavior6" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT2" OnClientItemSelected="ICDSelected"></ajaxToolkit:AutoCompleteExtender>

                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server"
                                TargetControlID="TxtCPT2" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="watermarked" />
                        </td>
                    </tr>
                    <tr class="contentBack" style="display: none">
                        <td class="contentField">Medical Management
                        </td>
                        <td colspan="2">
                            <input id="txtmedical" runat="server" style="width: 98%;" type="text" maxlength="200" />
                        </td>
                        <td>
                            <asp:TextBox ID="TxtCPT3" runat="server" Width="95%"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender7" BehaviorID="AutoCompleteBehavior7" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT3" OnClientItemSelected="ICDSelected"></ajaxToolkit:AutoCompleteExtender>

                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server"
                                TargetControlID="TxtCPT3" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="watermarked" />
                        </td>
                    </tr>
                    <tr style="display: none">
                        <td class="contentField">Surgical Management
                        </td>
                        <td colspan="2">
                            <input id="txtsmanage" runat="server" style="width: 98%;" type="text" maxlength="200" />
                        </td>
                        <td>
                            <asp:TextBox ID="TxtCPT4" runat="server" Width="95%"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender8" BehaviorID="AutoCompleteBehavior8" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT4" OnClientItemSelected="ICDSelected"></ajaxToolkit:AutoCompleteExtender>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server"
                                TargetControlID="TxtCPT4" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="watermarked" />
                        </td>
                    </tr>
                    <tr class="contentBack" style="display: none">
                        <td class="contentField">
                            <%--Other Treatments--%>
Investigations Charges, If any Rs. <sup>*</sup>
                        </td>
                        <td colspan="2">
                            <input id="txtprothers" runat="server" style="width: 98%;" type="text" maxlength="200" />
                        </td>
                        <td>
                            <asp:TextBox ID="TxtCPT5" runat="server" Width="95%"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender9" BehaviorID="AutoCompleteBehavior9" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT5" OnClientItemSelected="ICDSelected"></ajaxToolkit:AutoCompleteExtender>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server"
                                TargetControlID="TxtCPT5" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="watermarked" />
                        </td>
                    </tr>
                    <tr style="display: none">
                        <td class="contentField">Treatment Type</td>
                        <td>
                            <asp:RadioButtonList ID="rbtnTreatementType" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rbtnTreatementType_SelectedIndexChanged">
                                <asp:ListItem Selected="True" Value="M">Medical Management</asp:ListItem>
                                <asp:ListItem Value="S">Surgical Management</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td class="contentField">Expected Date of Surgery /Treatment Date ( dd/mm/yyyy )<sup id="supsurgeryDt" runat="server">*</sup></td>
                        <td>
                            <input id="txtExpectedDateSurgery" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" readonly="readonly" />
                            <a id="a4" onclick="cal1x.select(document.getElementById('<%=txtExpectedDateSurgery.ClientID%>'),'a4','dd/MM/yyyy'); return false;">
                                <img alt="" src="../images/calendar.jpg" /></a>
                            <div id="Div4" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()' />
                        </td>
                    </tr>
                    <tr id="TR_TypeOfAnesthesia" style="display: none" runat="server">
                        <td class="contentField">If surgery, type of Anesthesia
                        </td>
                        <td colspan="3">
                            <asp:CheckBoxList ID="CBLAnesthesiaType" runat="server" RepeatDirection="Horizontal">
                            </asp:CheckBoxList>
                        </td>
                    </tr>
                    <tr id="TR_ClinicalFindings" runat="server" style="display: none">
                        <td colspan="4">
                            <div class="gridheader">Clinical Findings </div>
                            <table style="width: 100%">
                                <tr class="contentField">
                                    <td>B.P. (Systolic & Diastolic mm of Hg) </td>
                                    <td>Pulse / min </td>
                                    <td>C.V.S.</td>
                                    <td>P.A.</td>

                                </tr>
                                <tr>
                                    <td style="width: 16%">
                                        <asp:TextBox ID="txtBP" runat="server" MaxLength="3" Style="width: 45%"></asp:TextBox>
                                        /
                                        <asp:TextBox ID="txtBP2" runat="server" MaxLength="3" Style="width: 46%"></asp:TextBox></td>
                                    <td style="width: 16%" class="contentField">
                                        <asp:TextBox ID="Txtpulse" runat="server" MaxLength="15" Style="width: 95%"></asp:TextBox></td>
                                    <td style="width: 16%">
                                        <asp:TextBox ID="txtCVS" runat="server" MaxLength="15" Style="width: 95%"></asp:TextBox></td>
                                    <td style="width: 16%">
                                        <asp:TextBox ID="txtPA" runat="server" MaxLength="15" Style="width: 95%"></asp:TextBox></td>

                                </tr>
                                <tr class="contentField">
                                    <td>R.S. / min</td>
                                    <td>CNS</td>
                                    <td>Temperature ( C / F )</td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtRS" runat="server" MaxLength="15" Style="width: 95%"></asp:TextBox></td>
                                    <td>
                                        <asp:TextBox ID="TxtCNS" runat="server" MaxLength="100" Style="width: 95%"></asp:TextBox></td>
                                    <td>
                                        <asp:TextBox ID="txtTemperature" runat="server" MaxLength="100" Style="width: 95%"></asp:TextBox></td>
                                    <td></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr id="TR_PEDTable" runat="server" style="display: none">
                        <td colspan="4">
                            <table style="width: 100%; display: none">


                                <tr class="gridheader">
                                    <td colspan="2">Pre-Existing Diseases</td>
                                    <td colspan="2">Since When & Remarks</td>
                                </tr>
                                <tr class="contentBack">
                                    <td class="contentField">Hyper Tension</td>
                                    <td>
                                        <asp:RadioButtonList ID="rbHT" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txtHT" runat="server" MaxLength="300" Width="98%"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server"
                                            TargetControlID="txtHT"
                                            WatermarkText="If Yes, Since When & Remarks"
                                            WatermarkCssClass="watermarked" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="contentField">Diabetes</td>
                                    <td>
                                        <asp:RadioButtonList ID="rbDiabetic" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txtDiabetic" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="txtDiabetic" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                                    </td>
                                </tr>
                                <tr class="contentBack">
                                    <td class="contentField">Heart</td>
                                    <td>
                                        <asp:RadioButtonList ID="rbHeart" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txtHeart" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="txtHeart" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="contentField">COPD</td>
                                    <td>
                                        <asp:RadioButtonList ID="rbCOPD" runat="server" CssClass="content" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txtcopd" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender16" runat="server" TargetControlID="txtcopd" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                                    </td>
                                </tr>
                                <tr class="contentBack">
                                    <td class="contentField">S.T.D./HIV</td>
                                    <td>
                                        <asp:RadioButtonList ID="rbSTD" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txtstd" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server" TargetControlID="txtstd" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="contentField">Asthama</td>
                                    <td>
                                        <asp:RadioButtonList ID="rbAsthama" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txtAsthama" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="txtAsthama" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="contentField">Epilepsy</td>
                                    <td>
                                        <asp:RadioButtonList ID="RadEpilepsy" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="TxtEpilepsy" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender25" runat="server" TargetControlID="TxtEpilepsy" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                                    </td>
                                </tr>
                                <tr class="contentBack">
                                    <td class="contentField">Cancer</td>
                                    <td>
                                        <asp:RadioButtonList ID="RadCancer" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="TxtCancer" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender23" runat="server" TargetControlID="TxtCancer" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="contentField">Arthritis</td>
                                    <td>
                                        <asp:RadioButtonList ID="RadArthritis" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="TxtArthritis" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender24" runat="server" TargetControlID="TxtArthritis" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                                    </td>
                                </tr>
                                <tr class="contentBack">
                                    <td class="contentField">Congenital Disease</td>
                                    <td>
                                        <asp:RadioButtonList ID="RadCongDis" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                        </asp:RadioButtonList></td>
                                    <td class="contentField">Consanguineous Marriage
                                    </td>
                                    <td>
                                        <asp:RadioButtonList ID="RadConsangMarriage" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                        </asp:RadioButtonList></td>
                                </tr>
                                <tr>
                                    <td class="contentField">Other Diseases</td>
                                    <td>
                                        <asp:RadioButtonList ID="rbDiseases" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txtDiseases" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server" TargetControlID="txtDiseases" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                                    </td>
                                </tr>

                                <tr class="gridheader">
                                    <td colspan="2">Alcohol and Smoking Information</td>
                                    <td colspan="2">Since When & Remarks</td>
                                </tr>
                                <tr class="contentBack">
                                    <td class="contentField">Alcohol/Drugs Intoxication
                                    </td>
                                    <td>
                                        <asp:RadioButtonList ID="rbDrugsIntox" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                        </asp:RadioButtonList></td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txtAlcoholDrug" runat="server" MaxLength="195" Width="98%"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtAlcoholDrug" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                                    </td>
                                </tr>
                                <tr>
                                    <td class="contentField">Smoking History
                                    </td>
                                    <td>
                                        <asp:RadioButtonList ID="RdoSmoking" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                        </asp:RadioButtonList></td>
                                    <td colspan="2">
                                        <asp:TextBox ID="TxtSmoking" runat="server" MaxLength="195" Width="98%"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="TxtSmoking" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr id="TRMAT0" runat="server" style="display: none">
                        <td class="gridheader" colspan="4">Maternity Details</td>
                    </tr>
                    <tr class="contentBack" id="TRMAT1" runat="server" style="display: none">
                        <td class="contentField">G&nbsp;
                            <input id="txtg" runat="server" maxlength="10" style="width: 69px" type="text" />
                        </td>
                        <td class="contentField">P
                            <input id="txtp" runat="server" maxlength="10" style="width: 69px" type="text" /></td>
                        <td class="contentField">L
                            <input id="txtl" runat="server" maxlength="10" style="width: 69px" type="text" /></td>
                        <td class="contentField">A
                            <input id="txta" runat="server" maxlength="10" style="width: 69px" type="text" /></td>
                    </tr>
                    <tr id="TRMAT2" runat="server" style="display: none">
                        <td class="contentField">LMP [dd/mm/yyyy]</td>
                        <td>
                            <input id="txtlmp" runat="server" maxlength="10" type="text" />
                            <a id="anchor4x" onclick="cal1x.select(document.getElementById('<%=txtlmp.ClientID%>'),'anchor4x','dd/MM/yyyy'); return false;">
                                <img alt="Calendar" src="../images/calendar.jpg" /></a>
                        </td>
                        <td class="contentField">EDD [dd/mm/yyyy]</td>
                        <td>
                            <input id="txtedd" runat="server" maxlength="10" type="text" />
                            <a id="anchor5x" onclick="cal1x.select(document.getElementById('<%=txtedd.ClientID%>'),'anchor5x','dd/MM/yyyy'); return false;">
                                <img alt="Calendar" src="../images/calendar.jpg" /></a>
                        </td>
                    </tr>
                    <tr class="contentBack" id="TRMAT3" runat="server" style="display: none">
                        <td class="contentField">Expected Delivery Mode</td>
                        <td>
                            <asp:DropDownList ID="ddlexpected" runat="server" EnableViewState="true">
                                <asp:ListItem></asp:ListItem>
                                <asp:ListItem Value="02">Normal</asp:ListItem>
                                <asp:ListItem Value="01">LCS</asp:ListItem>
                            </asp:DropDownList></td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr style="display: none">
                        <td class="gridheader" colspan="4">In case of Accident/ Injury</td>
                    </tr>
                    <tr class="contentBack" style="display: none">
                        <td class="contentField">Date of Accident (dd/mm/yyyy)
                        </td>
                        <td>
                            <asp:TextBox ID="txtinjurydate" MaxLength="10" runat="server"></asp:TextBox>
                            <a id="anchor3x" onclick="cal1x.select(document.getElementById('<%=txtinjurydate.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;">
                                <img alt="Calendar" src="../images/calendar.jpg" /></a>
                        </td>
                        <td class="contentField">Vehicle No.</td>
                        <td>
                            <asp:TextBox ID="txtVehicleNo" runat="server"></asp:TextBox></td>
                    </tr>
                    <tr style="display: none">
                        <td class="contentField">MLC/Non-MLC </td>
                        <td>
                            <asp:RadioButtonList ID="RBMLC" runat="server" RepeatDirection="Horizontal">
                                <asp:ListItem>MLC</asp:ListItem>
                                <asp:ListItem>Non MLC</asp:ListItem>
                            </asp:RadioButtonList>

                        </td>
                        <td class="contentField">F.I.R/M.L.C/Non-MLC/Doc Certificate </td>
                        <td>
                            <asp:RadioButtonList ID="rbDocCer" runat="server" RepeatDirection="Horizontal">
                                <asp:ListItem>Yes</asp:ListItem>
                                <asp:ListItem Selected="True">No</asp:ListItem>
                            </asp:RadioButtonList>

                        </td>

                    </tr>
                    <tr style="display: none">
                        <td class="contentField">Cause of Injury</td>
                        <td>
                            <textarea id="txtinjuri" runat="server" rows="4" cols="2" style="width: 98%"></textarea></td>
                        <td class="contentField">Insurance Details</td>
                        <td>
                            <textarea id="TxtInsuraceDet" runat="server" rows="4" cols="2" style="width: 98%"></textarea></td>
                    </tr>
                    <tr>
                        <td class="gridheader" colspan="4">Hospital Details
                        </td>
                    </tr>
                    <tr class="contentBack">
                        <td class="contentField">Admission Date/Time ( dd/mm/yyyy )<sup>*</sup>
                        </td>
                        <td>
                            <input id="txtFromDate" runat="server" style="width: 70px" readonly="readonly" type="text" enableviewstate="true" maxlength="10" /><a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg" /></a>
                            <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()'></div>
                            <asp:DropDownList ID="ddlhour" runat="server" CssClass="content">
                                <%--<asp:ListItem>0</asp:ListItem>--%>
                                <asp:ListItem>1</asp:ListItem>
                                <asp:ListItem>2</asp:ListItem>
                                <asp:ListItem>3</asp:ListItem>
                                <asp:ListItem>4</asp:ListItem>
                                <asp:ListItem>5</asp:ListItem>
                                <asp:ListItem>6</asp:ListItem>
                                <asp:ListItem>7</asp:ListItem>
                                <asp:ListItem>8</asp:ListItem>
                                <asp:ListItem>9</asp:ListItem>
                                <asp:ListItem>10</asp:ListItem>
                                <asp:ListItem>11</asp:ListItem>
                                <asp:ListItem>12</asp:ListItem>
                            </asp:DropDownList><asp:TextBox ID="TxtMin" MaxLength="2" Text="0" onblur="return CheckMax()" onclientclick="return CheckMax()" runat="server" onkeypress="return isNumberKey(event)" CssClass="content"></asp:TextBox><asp:DropDownList ID="ddlampm" runat="server" CssClass="content">
                                <asp:ListItem>AM</asp:ListItem>
                                <asp:ListItem>PM</asp:ListItem>
                            </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NUD1" runat="server" Step="1" TargetControlID="TxtMin" Minimum="0" Maximum="59" Width="39" Tag="1" />
                        </td>
                        <td class="contentField">Expected Discharge Date ( dd/mm/yyyy )<sup>*</sup>
                        </td>
                        <td>
                            <input id="txtToDate" runat="server" style="width: 121px" readonly="readonly" type="text" onchange='date1()' enableviewstate="true" maxlength="10" />
                            <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                <img alt="Calendar" src="../images/calendar.jpg" /></a>
                        </td>
                    </tr>
                    <%--<tr>
<td>
  <asp:UpdatePanel ID="updatepanel41" runat="server" >

            <ContentTemplate>
  <asp:CheckBoxList ID="CheckBoxList1" runat="server" Visible="false" RepeatDirection="Horizontal"
       >                       
                        <%--<asp:ListItem Value="1">Complex Secondary</asp:ListItem>
                       <asp:ListItem Value="2">Tertiary</asp:ListItem>
                      <asp:ListItem Value="3">Emergency</asp:ListItem>
                    </asp:CheckBoxList>
                    </ContentTemplate>
                    <Triggers>
                    <asp:AsyncPostBackTrigger  ControlID="CheckBoxList1"/>
                    </Triggers>
                    </asp:UpdatePanel>
                     </td>
</tr>--%>
                    <tr style="display: none">
                        <td class="contentField">Room/Ward Type
Room/Ward Type<sup>*</sup>
                        </td>
                        <td>
                            <%--<input id="TxtRoomType" runat="server" style="width: 98%" type="text" maxlength="20" />--%>

                            <asp:DropDownList ID="ddlRoomType" runat="server" CssClass="content" Width="100%" AutoPostBack="true">

                                <asp:ListItem Text="General Ward" Value="1" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Semi Private Ward" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Private Ward" Value="3"></asp:ListItem>
                            </asp:DropDownList>

                        </td>
                        <td class="contentField">Room No./Bed No.
                        </td>
                        <td>
                            <asp:TextBox ID="TxtRoomNo" runat="server" Width="43%" MaxLength="15"></asp:TextBox>/<asp:TextBox ID="TxtBedNo" runat="server" Width="43%" MaxLength="15"></asp:TextBox>
                        </td>
                    </tr>
                    <tr id="Tr_pkg1" runat="server">
                        <td class="contentField">
                            <asp:Label runat="server" ID="LblPackageH1">Category-Treatment/Procedure Code & Package 1<sup>*</sup></asp:Label>
                        </td>
                        <td colspan="3">


                            <table width="100%">
                                <tr>
                                    <td style="width: 30%">
                                        <asp:UpdatePanel ID="UpdatePanel31" runat="server" UpdateMode="conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlPkgCategory1" AutoPostBack="true" OnSelectedIndexChanged="ddlPkgCategory1_OnSelectedIndexChanged"
                                                    runat="server" CssClass="content" Width="100%">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel29" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <table width="100%">
                                                    <tr>
                                                        <td style="width: 75%">
                                                            <input type="hidden" runat="server" id="hidIsPenalty1" />
                                                            <asp:TextBox ID="TxtPackage" runat="server" Style="width: 100%" OnTextChanged="TxtPackage_TextChanged" AutoPostBack="true" onkeypress="javascript:ValidateRoomType();"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtPackage" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/CategoryPackage.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                            <input type="hidden" runat="server" id="TxtSelrate" />
                                                            <input type="hidden" runat="server" id="TxtHidRebind" />
                                                            <input type="hidden" runat="server" id="TxtHisMandatory" />


                                                            <input type="hidden" id="hidEntitledAmount" runat="server" />

                                                        </td>
                                                        <td style="width: 8%">
                                                            <asp:TextBox ID="txtNoOfCyclePkg1" runat="server" Style="width: 95%" Text="1" MaxLength="2" />
                                                            <input type="hidden" runat="server" id="hidControlId" value="1" />
                                                        </td>
                                                        <td style="width: 10%">
                                                            <asp:DropDownList ID="DdlPackageRate" runat="server" Width="98%" OnSelectedIndexChanged="DdlPackageRate_SelectedIndexChanged" AutoPostBack="true" /></td>
                                                        <td>
                                                            <asp:LinkButton ID="Lb1" runat="server" Text="Add" OnClick="Lb1_Click"></asp:LinkButton></td>
                                                    </tr>
                                                </table>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                                <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory1" />
                                                <asp:AsyncPostBackTrigger ControlID="rbtnTreatementType" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:UpdatePanel ID="UpdatePanel10" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView CssClass="content" ID="GV_Investigation1" runat="server" Width="67%" AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="PREOPINVESTIGATION" HeaderText="Pre Operative Investigation" />
                                                        <asp:BoundField DataField="POSTOPINVESTIGATION" HeaderText="Post Operative Investigation" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                                <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory1" />

                                            </Triggers>
                                        </asp:UpdatePanel>

                                    </td>
                                </tr>
                            </table>


                        </td>
                    </tr>

                    <tr class="contentBack" id="tr_pkg1_treatdoc" runat="server">
                        <td class="contentField">Treating Doctor (Dr.)<sup>*</sup></td>
                        <td>
                            <asp:TextBox ID="TxtDocName" runat="server" Width="98%" MaxLength="30" Visible="false"></asp:TextBox>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TBESpecialist" runat="server" TargetControlID="TxtDocName" WatermarkText="Enter at least 3 Character of Doctors name" WatermarkCssClass="watermarked" />
                            <ajaxToolkit:AutoCompleteExtender ID="ACESpecialist" BehaviorID="ABCSpecialist" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDoctorName"
                                ServicePath="../CGHS/TreatingDoctorauto.asmx" OnClientItemSelected="SecialistSelected" TargetControlID="TxtDocName" UseContextKey="true" EnableCaching="false">
                            </ajaxToolkit:AutoCompleteExtender>
                            <input type="hidden" runat="server" id="Hidspecialist" />

                            <asp:UpdatePanel ID="UpdatePanel131" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DDlTreatingDoctor" AutoPostBack="true" OnSelectedIndexChanged="DDlTreatingDoctor_SelectedIndexChanged" runat="server" CssClass="content" Width="98%"></asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory1" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">
                            <asp:Label ID="LblDocRegNo" runat="server">Doctor Registration No.</asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel12" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtregno" type="text" readonly="readonly" runat="server" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory1" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />



                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr class="contentBack" id="tr_pkg1_Qualification" runat="server">
                        <td class="contentField">Doctor Qualification</td>
                        <td>
                            <asp:UpdatePanel ID="UPTreat" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="ddlDoctQualifiation" type="text" readonly="readonly" runat="server" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory1" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />




                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">Doctor's Phone No.</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel11" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtdphone" type="text" runat="server" readonly="readonly" style="width: 98%" maxlength="15" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory1" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />



                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr class="contentBack" id="TR_Package2">
                        <td class="contentField">Category-Treatment/Procedure Package 2</td>
                        <td colspan="3">
                            <table width="100%">
                                <tr>
                                    <td style="width: 30%">

                                        <asp:UpdatePanel ID="UpdatePanel32" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlPkgCategory2" AutoPostBack="true" OnSelectedIndexChanged="ddlPkgCategory2_OnSelectedIndexChanged" runat="server" CssClass="content" Width="100%"></asp:DropDownList>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                            </Triggers>
                                        </asp:UpdatePanel>

                                    </td>
                                    <td>

                                        <asp:UpdatePanel ID="UpdatePanel37" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <table width="100%">
                                                    <tr>
                                                        <td style="width: 75%">
                                                            <asp:TextBox ID="TxtPackage1" runat="server" Style="width: 100%" OnTextChanged="TxtPackage1_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server" TargetControlID="TxtPackage1" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender4" BehaviorID="PackageBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/CategoryPackage.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage1" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                            <input type="hidden" runat="server" id="TxtSelrate1" />
                                                            <input type="hidden" runat="server" id="TxtHidRebind1" />
                                                            <input type="hidden" runat="server" id="hidIsPenalty2" />
                                                        </td>
                                                        <td style="width: 8%">
                                                            <asp:TextBox ID="txtNoOfCyclePkg2" runat="server" Style="width: 98%" Text="1"></asp:TextBox>
                                                        </td>
                                                        <td style="width: 10%">
                                                            <asp:DropDownList ID="DdlPackageRat1" runat="server" Width="98%" EnableViewState="true" AutoPostBack="true" OnSelectedIndexChanged="DdlPackageRat1_SelectedIndexChanged" />
                                                        </td>
                                                        <td>
                                                            <asp:LinkButton ID="LinkButton1" runat="server" Text="Add" OnClick="LinkButton1_Click"></asp:LinkButton></td>
                                                    </tr>
                                                </table>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage1" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory2" />
                                                <asp:AsyncPostBackTrigger ControlID="DdlPackageRat1" />



                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:UpdatePanel ID="UpdatePanel9" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView CssClass="content" ID="GV_Investigation2" runat="server" Width="67%" AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="PREOPINVESTIGATION" HeaderText="Pre Operative Investigation" />
                                                        <asp:BoundField DataField="POSTOPINVESTIGATION" HeaderText="Post Operative Investigation" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage1" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />



                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr class="contentBack" id="TR_Package21">
                        <td class="contentField">Treating Doctor (Dr.)2<sup>*</sup></td>
                        <td>
                            <asp:TextBox ID="TxtDocName1" runat="server" Width="98%" MaxLength="30" Visible="false"></asp:TextBox>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="TxtDocName1" WatermarkText="Enter at least 3 Character of Doctors name" WatermarkCssClass="watermarked" />
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender13" BehaviorID="ABCSpecialist" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDoctorName"
                                ServicePath="../CGHS/TreatingDoctorauto.asmx" OnClientItemSelected="SecialistSelected" TargetControlID="TxtDocName1" UseContextKey="true" EnableCaching="false">
                            </ajaxToolkit:AutoCompleteExtender>
                            <input type="hidden" runat="server" id="Hidden1" />
                            <asp:UpdatePanel ID="UpdatePanel13" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DDlTreatingDoctor2" AutoPostBack="true" OnSelectedIndexChanged="DDlTreatingDoctor2_SelectedIndexChanged" runat="server" CssClass="content" Width="98%"></asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory2" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage1" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">
                            <asp:Label ID="LblDocRegNo2" runat="server">Doctor Registration No2.</asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel14" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtregno2" type="text" readonly="readonly" runat="server" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor2" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory2" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage1" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr class="contentBack" id="TR_Package22">
                        <td class="contentField">Doctor Qualification2</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel15" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="ddlDoctQualifiation2" type="text" readonly="readonly" runat="server" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor2" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory2" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage1" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">Doctor's Phone No2.</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel16" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtdphone2" type="text" runat="server" readonly="readonly" style="width: 98%" maxlength="15" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor2" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory2" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage1" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr id="TR_Package3">
                        <td class="contentField">Category-Treatment/Procedure Package 3</td>
                        <td colspan="3">
                            <table width="100%">
                                <tr>
                                    <td style="width: 30%">
                                        <asp:UpdatePanel ID="UpdatePanel33" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlPkgCategory3" AutoPostBack="true" OnSelectedIndexChanged="ddlPkgCategory3_OnSelectedIndexChanged" runat="server" CssClass="content" Width="100%"></asp:DropDownList>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                            </Triggers>
                                        </asp:UpdatePanel>

                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel38" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <table width="100%">
                                                    <tr>
                                                        <td style="width: 75%">
                                                            <asp:TextBox ID="TxtPackage2" runat="server" Style="width: 100%" OnTextChanged="TxtPackage2_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender20" runat="server" TargetControlID="TxtPackage2" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender10" BehaviorID="PackageBehavior3" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/CategoryPackage.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage2" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                            <input type="hidden" runat="server" id="TxtSelrate2" />
                                                            <input type="hidden" runat="server" id="TxtHidRebind2" />
                                                            <input type="hidden" runat="server" id="hidIsPenalty3" />
                                                        </td>
                                                        <td style="width: 8%">

                                                            <asp:TextBox ID="txtNoOfCyclePkg3" runat="server" Style="width: 98%" Text="1"></asp:TextBox>
                                                        </td>
                                                        <td style="width: 10%">
                                                            <asp:DropDownList ID="DdlPackageRat2" runat="server" Width="98%" EnableViewState="true" OnSelectedIndexChanged="DdlPackageRat2_SelectedIndexChanged" AutoPostBack="true" /></td>
                                                        <td>
                                                            <asp:LinkButton ID="LinkButton2" runat="server" Text="Add" OnClick="LinkButton2_Click"></asp:LinkButton></td>
                                                    </tr>
                                                </table>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage2" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory3" />


                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:UpdatePanel ID="UpdatePanel8" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView CssClass="content" ID="GV_Investigation3" runat="server" Width="67%" AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="PREOPINVESTIGATION" HeaderText="Pre Operative Investigation" />
                                                        <asp:BoundField DataField="POSTOPINVESTIGATION" HeaderText="Post Operative Investigation" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage2" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr class="contentBack" id="TR_Package31">
                        <td class="contentField">Treating Doctor (Dr.)3<sup>*</sup></td>
                        <td>
                            <asp:TextBox ID="TxtDocName2" runat="server" Width="98%" MaxLength="30" Visible="false"></asp:TextBox>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender28" runat="server" TargetControlID="TxtDocName2" WatermarkText="Enter at least 3 Character of Doctors name" WatermarkCssClass="watermarked" />
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender14" BehaviorID="ABCSpecialist" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDoctorName"
                                ServicePath="../CGHS/TreatingDoctorauto.asmx" OnClientItemSelected="SecialistSelected" TargetControlID="TxtDocName2" UseContextKey="true" EnableCaching="false">
                            </ajaxToolkit:AutoCompleteExtender>
                            <input type="hidden" runat="server" id="Hidden2" />
                            <asp:UpdatePanel ID="UpdatePanel17" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DDlTreatingDoctor3" AutoPostBack="true" OnSelectedIndexChanged="DDlTreatingDoctor3_SelectedIndexChanged" CssClass="content" runat="server" Width="98%"></asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory3" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage2" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">
                            <asp:Label ID="LblDocRegNo3" runat="server">Doctor Registration No3.</asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel18" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtregno3" type="text" readonly="readonly" runat="server" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor3" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory3" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage2" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr class="contentBack" id="TR_Package32">
                        <td class="contentField">Doctor Qualification3</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel19" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="ddlDoctQualifiation3" type="text" readonly="readonly" runat="server" cssclass="content" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor3" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory3" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage2" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">Doctor's Phone No3.</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel20" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtdphone3" type="text" runat="server" readonly="readonly" style="width: 98%" maxlength="15" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor3" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory3" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage2" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr class="contentBack" id="TR_Package4">
                        <td class="contentField">Category-Treatment/Procedure Package 4</td>
                        <td colspan="3">
                            <table width="100%">
                                <tr>
                                    <td style="width: 30%">
                                        <asp:UpdatePanel ID="UpdatePanel34" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlPkgCategory4" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPkgCategory4_OnSelectedIndexChanged" CssClass="content" Width="100%"></asp:DropDownList>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                            </Triggers>
                                        </asp:UpdatePanel>

                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel39" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>

                                                <table width="100%">
                                                    <tr>
                                                        <td style="width: 75%">
                                                            <asp:TextBox ID="TxtPackage3" runat="server" Style="width: 100%" OnTextChanged="TxtPackage3_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender21" runat="server" TargetControlID="TxtPackage3" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender11" BehaviorID="PackageBehavior4" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/CategoryPackage.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage3" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                            <input type="hidden" runat="server" id="TxtSelrate3" />
                                                            <input type="hidden" runat="server" id="TxtHidRebind3" />
                                                            <input type="hidden" runat="server" id="hidIsPenalty4" />
                                                        </td>
                                                        <td style="width: 8%">

                                                            <asp:TextBox ID="txtNoOfCyclePkg4" runat="server" Style="width: 98%" Text="1"></asp:TextBox>
                                                        </td>
                                                        <td style="width: 10%">
                                                            <asp:DropDownList ID="DdlPackageRat3" runat="server" Width="98%" EnableViewState="true" AutoPostBack="true" OnSelectedIndexChanged="DdlPackageRat3_SelectedIndexChanged" />
                                                        </td>
                                                        <td>
                                                            <asp:LinkButton ID="LinkButton3" runat="server" Text="Add" OnClick="LinkButton3_Click"></asp:LinkButton></td>
                                                    </tr>
                                                </table>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage3" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory4" />


                                            </Triggers>
                                        </asp:UpdatePanel>

                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:UpdatePanel ID="UpdatePanel7" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView CssClass="content" ID="GV_Investigation4" runat="server" Width="67%" AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="PREOPINVESTIGATION" HeaderText="Pre Operative Investigation" />
                                                        <asp:BoundField DataField="POSTOPINVESTIGATION" HeaderText="Post Operative Investigation" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage3" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <tr class="contentBack" id="TR_Package41" runat="server">
                        <td class="contentField">Treating Doctor (Dr.)4<sup>*</sup></td>
                        <td>
                            <asp:TextBox ID="TxtDocName4" runat="server" Width="98%" MaxLength="30" Visible="false"></asp:TextBox>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender29" runat="server" TargetControlID="TxtDocName4" WatermarkText="Enter at least 3 Character of Doctors name" WatermarkCssClass="watermarked" />
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender15" BehaviorID="ABCSpecialist" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDoctorName"
                                ServicePath="../CGHS/TreatingDoctorauto.asmx" OnClientItemSelected="SecialistSelected" TargetControlID="TxtDocName4" UseContextKey="true" EnableCaching="false">
                            </ajaxToolkit:AutoCompleteExtender>
                            <input type="hidden" runat="server" id="Hidden3" />
                            <asp:UpdatePanel ID="UpdatePanel21" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DDlTreatingDoctor4" AutoPostBack="true" OnSelectedIndexChanged="DDlTreatingDoctor4_SelectedIndexChanged" runat="server" CssClass="content" Width="98%"></asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory4" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage3" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">
                            <asp:Label ID="LblDocRegNo4" runat="server">Doctor Registration No4.</asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel22" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtregno4" type="text" readonly="readonly" runat="server" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor4" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory4" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage3" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr class="contentBack" id="TR_Package42" runat="server">
                        <td class="contentField">Doctor Qualification4</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel23" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="ddlDoctQualifiation4" type="text" readonly="readonly" autopostback="true" onselectedindexchanged="ddlPkgCategory5_OnSelectedIndexChanged" cssclass="content" runat="server" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor4" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory4" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage3" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">Doctor's Phone No4.</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel24" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtdphone4" type="text" runat="server" readonly="readonly" style="width: 98%" maxlength="15" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor4" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory4" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage3" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr id="TR_Package5">
                        <td class="contentField">Category-Treatment/Procedure Package 5</td>
                        <td colspan="3">
                            <table width="100%">
                                <tr>
                                    <td style="width: 30%">

                                        <asp:UpdatePanel ID="UpdatePanel35" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlPkgCategory5" AutoPostBack="true" OnSelectedIndexChanged="ddlPkgCategory5_OnSelectedIndexChanged" runat="server" CssClass="content" Width="100%"></asp:DropDownList>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel40" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <table width="100%">
                                                    <tr>
                                                        <td style="width: 75%">
                                                            <asp:TextBox ID="TxtPackage4" runat="server" Style="width: 100%" OnTextChanged="TxtPackage4_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender22" runat="server" TargetControlID="TxtPackage4" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender12" BehaviorID="PackageBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/CategoryPackage.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage4" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                            <input type="hidden" runat="server" id="TxtSelrate4" />
                                                            <input type="hidden" runat="server" id="TxtHidRebind4" />
                                                            <input type="hidden" runat="server" id="hidIsPenalty5" />
                                                        </td>
                                                        <td style="width: 8%">
                                                            <asp:TextBox ID="txtNoOfCyclePkg5" runat="server" Style="width: 98%" Text="1"></asp:TextBox>
                                                        </td>
                                                        <td style="width: 10%">
                                                            <asp:DropDownList ID="DdlPackageRat4" runat="server" Width="98%" EnableViewState="true" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="DdlPackageRat4_SelectedIndexChanged" /></td>
                                                        <td>
                                                            <asp:LinkButton ID="LinkButton4" runat="server" Text="Add" OnClick="LinkButton4_Click"></asp:LinkButton></td>
                                                    </tr>
                                                </table>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage4" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory5" />
                                            </Triggers>
                                        </asp:UpdatePanel>



                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:UpdatePanel ID="UpdatePanel6" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView CssClass="content" ID="GV_Investigation5" runat="server" Width="67%" AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="PREOPINVESTIGATION" HeaderText="Pre Operative Investigation" />
                                                        <asp:BoundField DataField="POSTOPINVESTIGATION" HeaderText="Post Operative Investigation" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage4" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>

                    <tr class="contentBack" id="TR_Package51">
                        <td class="contentField">Treating Doctor (Dr.)5<sup>*</sup></td>
                        <td>
                            <asp:TextBox ID="TxtDocName5" runat="server" Width="98%" MaxLength="30" Visible="false"></asp:TextBox>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender30" runat="server" TargetControlID="TxtDocName5" WatermarkText="Enter at least 3 Character of Doctors name" WatermarkCssClass="watermarked" />
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender16" BehaviorID="ABCSpecialist" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDoctorName"
                                ServicePath="../CGHS/TreatingDoctorauto.asmx" OnClientItemSelected="SecialistSelected" TargetControlID="TxtDocName5" UseContextKey="true" EnableCaching="false">
                            </ajaxToolkit:AutoCompleteExtender>
                            <input type="hidden" runat="server" id="Hidden4" />
                            <asp:UpdatePanel ID="UpdatePanel25" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DDlTreatingDoctor5" AutoPostBack="true" OnSelectedIndexChanged="DDlTreatingDoctor5_SelectedIndexChanged" runat="server" CssClass="content" Width="98%"></asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory5" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage4" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">
                            <asp:Label ID="LblDocRegNo5" runat="server">Doctor Registration No5.</asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel26" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtregno5" type="text" readonly="readonly" runat="server" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor5" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory5" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage4" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr class="contentBack" id="TR_Package52">
                        <td class="contentField">Doctor Qualification5</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel27" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="ddlDoctQualifiation5" type="text" readonly="readonly" runat="server" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor5" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory5" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage4" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">Doctor's Phone No5.</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel28" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtdphone5" type="text" runat="server" readonly="readonly" style="width: 98%" maxlength="15" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor5" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory5" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage4" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr id="TR_Package6">
                        <td class="contentField">Category-Treatment/Procedure Package 6</td>
                        <td colspan="3">
                            <table width="100%">
                                <tr>
                                    <td style="width: 30%">
                                        <asp:UpdatePanel ID="UpdatePanel41" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlPkgCategory6" AutoPostBack="true" OnSelectedIndexChanged="ddlPkgCategory6_SelectedIndexChanged" runat="server" CssClass="content" Width="100%"></asp:DropDownList>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                            </Triggers>
                                        </asp:UpdatePanel>

                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel42" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <table width="100%">
                                                    <tr>
                                                        <td style="width: 75%">
                                                            <asp:TextBox ID="TxtPackage6" runat="server" Style="width: 100%" OnTextChanged="TxtPackage6_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender61" runat="server" TargetControlID="TxtPackage6" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender62" BehaviorID="PackageBehavior6" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/CategoryPackage.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage6" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                            <input type="hidden" runat="server" id="TxtSelrate6" />
                                                            <input type="hidden" runat="server" id="TxtHidRebind6" />
                                                            <input type="hidden" runat="server" id="hidIsPenalty6" />
                                                        </td>
                                                        <td style="width: 8%">

                                                            <asp:TextBox ID="txtNoOfCyclePkg6" runat="server" Style="width: 98%" Text="1"></asp:TextBox>
                                                        </td>
                                                        <td style="width: 10%">
                                                            <asp:DropDownList ID="DdlPackageRat5" runat="server" Width="98%" EnableViewState="true" OnSelectedIndexChanged="DdlPackageRat5_SelectedIndexChanged" AutoPostBack="true" /></td>
                                                        <td>
                                                            <asp:LinkButton ID="LinkButton5" runat="server" Text="Add" OnClick="LinkButton5_Click"></asp:LinkButton></td>
                                                    </tr>
                                                </table>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage6" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory6" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:UpdatePanel ID="UpdatePanel43" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView CssClass="content" ID="GV_Investigation6" runat="server" Width="67%" AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="PREOPINVESTIGATION" HeaderText="Pre Operative Investigation" />
                                                        <asp:BoundField DataField="POSTOPINVESTIGATION" HeaderText="Post Operative Investigation" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage6" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr class="contentBack" id="TR_Package61">
                        <td class="contentField">Treating Doctor (Dr.)6<sup>*</sup></td>
                        <td>
                            <asp:TextBox ID="TxtDocName6" runat="server" Width="98%" MaxLength="30" Visible="false"></asp:TextBox>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="tTxtDocName6" runat="server" TargetControlID="TxtDocName6" WatermarkText="Enter at least 3 Character of Doctors name" WatermarkCssClass="watermarked" />
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender18" BehaviorID="ABCSpecialist" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDoctorName"
                                ServicePath="../CGHS/TreatingDoctorauto.asmx" OnClientItemSelected="SecialistSelected" TargetControlID="TxtDocName6" UseContextKey="true" EnableCaching="false">
                            </ajaxToolkit:AutoCompleteExtender>
                            <input type="hidden" runat="server" id="Hidden8" />
                            <asp:UpdatePanel ID="UpdatePanel44" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DDlTreatingDoctor6" AutoPostBack="true" OnSelectedIndexChanged="DDlTreatingDoctor6_SelectedIndexChanged" CssClass="content" runat="server" Width="98%"></asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory6" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage6" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">
                            <asp:Label ID="Label2" runat="server">Doctor Registration No. 6</asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel45" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtregno6" type="text" readonly="readonly" runat="server" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor6" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory6" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage6" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr class="contentBack" id="TR_Package62">
                        <td class="contentField">Doctor Qualification6</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel46" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="ddlDoctQualifiation6" type="text" readonly="readonly" runat="server" cssclass="content" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor6" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory5" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage6" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">Doctor's Phone No6.</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel47" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtdphone6" type="text" runat="server" readonly="readonly" style="width: 98%" maxlength="15" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor6" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory6" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage6" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr id="TR_Package7">
                        <td class="contentField">Category-Treatment/Procedure Package 7</td>
                        <td colspan="3">
                            <table width="100%">
                                <tr>
                                    <td style="width: 30%">
                                        <asp:UpdatePanel ID="UpdatePanel48" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlPkgCategory7" AutoPostBack="true" OnSelectedIndexChanged="ddlPkgCategory7_SelectedIndexChanged" runat="server" CssClass="content" Width="100%"></asp:DropDownList>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                            </Triggers>
                                        </asp:UpdatePanel>

                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel49" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <table width="100%">
                                                    <tr>
                                                        <td style="width: 75%">
                                                            <asp:TextBox ID="TxtPackage7" runat="server" Style="width: 100%" OnTextChanged="TxtPackage7_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender71" runat="server" TargetControlID="TxtPackage7" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender17" BehaviorID="PackageBehavior7" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/CategoryPackage.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage7" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                            <input type="hidden" runat="server" id="TxtSelrate7" />
                                                            <input type="hidden" runat="server" id="TxtHidRebind7" />
                                                            <input type="hidden" runat="server" id="hidIsPenalty7" />
                                                        </td>
                                                        <td style="width: 8%">

                                                            <asp:TextBox ID="txtNoOfCyclePkg7" runat="server" Style="width: 98%" Text="1"></asp:TextBox>
                                                        </td>
                                                        <td style="width: 10%">
                                                            <asp:DropDownList ID="DdlPackageRat6" runat="server" Width="98%" EnableViewState="true" OnSelectedIndexChanged="DdlPackageRat6_SelectedIndexChanged" AutoPostBack="true" /></td>
                                                        <td>
                                                            <asp:LinkButton ID="LinkButton6" runat="server" Text="Add" OnClick="LinkButton6_Click"></asp:LinkButton></td>
                                                    </tr>
                                                </table>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage7" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory7" />


                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:UpdatePanel ID="UpdatePanel50" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView CssClass="content" ID="GV_Investigation7" runat="server" Width="67%" AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="PREOPINVESTIGATION" HeaderText="Pre Operative Investigation" />
                                                        <asp:BoundField DataField="POSTOPINVESTIGATION" HeaderText="Post Operative Investigation" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage7" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr class="contentBack" id="TR_Package71">
                        <td class="contentField">Treating Doctor (Dr.)7<sup>*</sup></td>
                        <td>
                            <asp:TextBox ID="TxtDocName7" runat="server" Width="98%" MaxLength="30" Visible="false"></asp:TextBox>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="tTxtDocName7" runat="server" TargetControlID="TxtDocName7" WatermarkText="Enter at least 3 Character of Doctors name" WatermarkCssClass="watermarked" />
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender19" BehaviorID="ABCSpecialist" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDoctorName"
                                ServicePath="../CGHS/TreatingDoctorauto.asmx" OnClientItemSelected="SecialistSelected" TargetControlID="TxtDocName6" UseContextKey="true" EnableCaching="false">
                            </ajaxToolkit:AutoCompleteExtender>
                            <input type="hidden" runat="server" id="Hidden5" />
                            <asp:UpdatePanel ID="UpdatePanel51" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DDlTreatingDoctor7" AutoPostBack="true" OnSelectedIndexChanged="DDlTreatingDoctor7_SelectedIndexChanged" CssClass="content" runat="server" Width="98%"></asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory7" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage7" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">
                            <asp:Label ID="Label3" runat="server">Doctor Registration No. 7</asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel52" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtregno7" type="text" readonly="readonly" runat="server" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor7" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory7" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage7" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr class="contentBack" id="TR_Package72">
                        <td class="contentField">Doctor Qualification7</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel53" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="ddlDoctQualifiation7" type="text" readonly="readonly" runat="server" cssclass="content" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor7" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory7" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage7" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">Doctor's Phone No7.</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel54" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtdphone7" type="text" runat="server" readonly="readonly" style="width: 98%" maxlength="15" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor7" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory7" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage7" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr id="TR_Package8">
                        <td class="contentField">Category-Treatment/Procedure Package 8</td>
                        <td colspan="3">
                            <table width="100%">
                                <tr>
                                    <td style="width: 30%">
                                        <asp:UpdatePanel ID="UpdatePanel55" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlPkgCategory8" AutoPostBack="true" OnSelectedIndexChanged="ddlPkgCategory8_SelectedIndexChanged" runat="server" CssClass="content" Width="100%"></asp:DropDownList>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                            </Triggers>
                                        </asp:UpdatePanel>

                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel56" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <table width="100%">
                                                    <tr>
                                                        <td style="width: 75%">
                                                            <asp:TextBox ID="TxtPackage8" runat="server" Style="width: 100%" OnTextChanged="TxtPackage8_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender81" runat="server" TargetControlID="TxtPackage8" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender20" BehaviorID="PackageBehavior8" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/CategoryPackage.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage8" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                            <input type="hidden" runat="server" id="TxtSelrate8" />
                                                            <input type="hidden" runat="server" id="TxtHidRebind8" />
                                                            <input type="hidden" runat="server" id="hidIsPenalty8" />
                                                        </td>
                                                        <td style="width: 8%">

                                                            <asp:TextBox ID="txtNoOfCyclePkg8" runat="server" Style="width: 98%" Text="1"></asp:TextBox>
                                                        </td>
                                                        <td style="width: 10%">
                                                            <asp:DropDownList ID="DdlPackageRat8" runat="server" Width="98%" EnableViewState="true" OnSelectedIndexChanged="DdlPackageRat8_SelectedIndexChanged" AutoPostBack="true" /></td>
                                                        <td>
                                                            <asp:LinkButton ID="LinkButton7" runat="server" Text="Add" OnClick="LinkButton7_Click"></asp:LinkButton></td>
                                                    </tr>
                                                </table>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage8" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory8" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:UpdatePanel ID="UpdatePanel57" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView CssClass="content" ID="GV_Investigation8" runat="server" Width="67%" AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="PREOPINVESTIGATION" HeaderText="Pre Operative Investigation" />
                                                        <asp:BoundField DataField="POSTOPINVESTIGATION" HeaderText="Post Operative Investigation" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage8" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr class="contentBack" id="TR_Package81">
                        <td class="contentField">Treating Doctor (Dr.)8<sup>*</sup></td>
                        <td>
                            <asp:TextBox ID="TxtDocName8" runat="server" Width="98%" MaxLength="30" Visible="false"></asp:TextBox>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="tTxtDocName8" runat="server" TargetControlID="TxtDocName8" WatermarkText="Enter at least 3 Character of Doctors name" WatermarkCssClass="watermarked" />
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender89" BehaviorID="ABCSpecialist" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDoctorName"
                                ServicePath="../CGHS/TreatingDoctorauto.asmx" OnClientItemSelected="SecialistSelected" TargetControlID="TxtDocName8" UseContextKey="true" EnableCaching="false">
                            </ajaxToolkit:AutoCompleteExtender>
                            <input type="hidden" runat="server" id="Hidden6" />
                            <asp:UpdatePanel ID="UpdatePanel58" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DDlTreatingDoctor8" AutoPostBack="true" OnSelectedIndexChanged="DDlTreatingDoctor8_SelectedIndexChanged" CssClass="content" runat="server" Width="98%"></asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory8" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage8" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">
                            <asp:Label ID="Label4" runat="server">Doctor Registration No. 8</asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel59" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtregno8" type="text" readonly="readonly" runat="server" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor8" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory8" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage8" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />

                                </Triggers>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr class="contentBack" id="TR_Package82">
                        <td class="contentField">Doctor Qualification8</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel60" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="ddlDoctQualifiation8" type="text" readonly="readonly" runat="server" cssclass="content" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor8" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory8" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage8" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />

                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">Doctor's Phone No8.</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel61" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtdphone8" type="text" runat="server" readonly="readonly" style="width: 98%" maxlength="15" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor8" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory8" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage8" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />

                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr id="TR_Package9">
                        <td class="contentField">Category-Treatment/Procedure Package 9</td>
                        <td colspan="3">
                            <table width="100%">
                                <tr>
                                    <td style="width: 30%">
                                        <asp:UpdatePanel ID="UpdatePanel62" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlPkgCategory9" AutoPostBack="true" OnSelectedIndexChanged="ddlPkgCategory9_SelectedIndexChanged" runat="server" CssClass="content" Width="100%"></asp:DropDownList>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />

                                            </Triggers>
                                        </asp:UpdatePanel>

                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel63" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <table width="100%">
                                                    <tr>
                                                        <td style="width: 75%">
                                                            <asp:TextBox ID="TxtPackage9" runat="server" Style="width: 100%" OnTextChanged="TxtPackage9_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender91" runat="server" TargetControlID="TxtPackage9" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender21" BehaviorID="PackageBehavior9" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/CategoryPackage.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage9" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                            <input type="hidden" runat="server" id="TxtSelrate9" />
                                                            <input type="hidden" runat="server" id="TxtHidRebind9" />
                                                            <input type="hidden" runat="server" id="hidIsPenalty9" />
                                                        </td>
                                                        <td style="width: 8%">

                                                            <asp:TextBox ID="txtNoOfCyclePkg9" runat="server" Style="width: 98%" Text="1"></asp:TextBox>
                                                        </td>
                                                        <td style="width: 10%">
                                                            <asp:DropDownList ID="DdlPackageRat9" runat="server" Width="98%" EnableViewState="true" OnSelectedIndexChanged="DdlPackageRat9_SelectedIndexChanged" AutoPostBack="true" /></td>
                                                        <td>
                                                            <asp:LinkButton ID="LinkButton8" runat="server" Text="Add" OnClick="LinkButton8_Click"></asp:LinkButton></td>
                                                    </tr>
                                                </table>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage9" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory9" />

                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:UpdatePanel ID="UpdatePanel64" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView CssClass="content" ID="GV_Investigation9" runat="server" Width="67%" AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="PREOPINVESTIGATION" HeaderText="Pre Operative Investigation" />
                                                        <asp:BoundField DataField="POSTOPINVESTIGATION" HeaderText="Post Operative Investigation" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage9" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />

                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr class="contentBack" id="TR_Package91">
                        <td class="contentField">Treating Doctor (Dr.)9<sup>*</sup></td>
                        <td>
                            <asp:TextBox ID="TxtDocName9" runat="server" Width="98%" MaxLength="30" Visible="false"></asp:TextBox>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="tTxtDocName9" runat="server" TargetControlID="TxtDocName9" WatermarkText="Enter at least 3 Character of Doctors name" WatermarkCssClass="watermarked" />
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender99" BehaviorID="ABCSpecialist" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDoctorName"
                                ServicePath="../CGHS/TreatingDoctorauto.asmx" OnClientItemSelected="SecialistSelected" TargetControlID="TxtDocName9" UseContextKey="true" EnableCaching="false">
                            </ajaxToolkit:AutoCompleteExtender>
                            <input type="hidden" runat="server" id="Hidden9" />
                            <asp:UpdatePanel ID="UpdatePanel65" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DDlTreatingDoctor9" AutoPostBack="true" OnSelectedIndexChanged="DDlTreatingDoctor9_SelectedIndexChanged" CssClass="content" runat="server" Width="98%"></asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory9" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage9" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />

                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">
                            <asp:Label ID="Label5" runat="server">Doctor Registration No. 9</asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel66" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtregno9" type="text" readonly="readonly" runat="server" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor9" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory9" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage9" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr class="contentBack" id="TR_Package92">
                        <td class="contentField">Doctor Qualification9</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel67" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="ddlDoctQualifiation9" type="text" readonly="readonly" runat="server" cssclass="content" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor9" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory9" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage9" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">Doctor's Phone No9.</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel68" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtdphone9" type="text" runat="server" readonly="readonly" style="width: 98%" maxlength="15" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor9" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory9" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage9" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr id="TR_Package10">
                        <td class="contentField">Category-Treatment/Procedure Package 10</td>
                        <td colspan="3">
                            <table width="100%">
                                <tr>
                                    <td style="width: 30%">
                                        <asp:UpdatePanel ID="UpdatePanel69" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlPkgCategory10" AutoPostBack="true" OnSelectedIndexChanged="ddlPkgCategory10_SelectedIndexChanged" runat="server" CssClass="content" Width="100%"></asp:DropDownList>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                            </Triggers>
                                        </asp:UpdatePanel>

                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel70" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <table width="100%">
                                                    <tr>
                                                        <td style="width: 75%">
                                                            <asp:TextBox ID="TxtPackage10" runat="server" Style="width: 100%" OnTextChanged="TxtPackage10_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender101" runat="server" TargetControlID="TxtPackage10" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender110" BehaviorID="PackageBehavior10" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/CategoryPackage.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage10" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                            <input type="hidden" runat="server" id="TxtSelrate10" />
                                                            <input type="hidden" runat="server" id="TxtHidRebind10" />
                                                            <input type="hidden" runat="server" id="hidIsPenalty10" />
                                                        </td>
                                                        <td style="width: 8%">

                                                            <asp:TextBox ID="txtNoOfCyclePkg10" runat="server" Style="width: 98%" Text="1"></asp:TextBox>
                                                        </td>
                                                        <td style="width: 10%">
                                                            <asp:DropDownList ID="DdlPackageRat10" runat="server" Width="98%" EnableViewState="true" OnSelectedIndexChanged="DdlPackageRat10_SelectedIndexChanged" AutoPostBack="true" /></td>
                                                        <td></td>
                                                    </tr>
                                                </table>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage10" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory10" />


                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <asp:UpdatePanel ID="UpdatePanel71" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView CssClass="content" ID="GV_Investigation10" runat="server" Width="67%" AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="PREOPINVESTIGATION" HeaderText="Pre Operative Investigation" />
                                                        <asp:BoundField DataField="POSTOPINVESTIGATION" HeaderText="Post Operative Investigation" />
                                                    </Columns>
                                                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="TxtPackage10" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />

                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr class="contentBack" id="TR_Package101">
                        <td class="contentField">Treating Doctor (Dr.)10<sup>*</sup></td>
                        <td>
                            <asp:TextBox ID="TxtDocName10" runat="server" Width="98%" MaxLength="30" Visible="false"></asp:TextBox>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="tTxtDocName10" runat="server" TargetControlID="TxtDocName10" WatermarkText="Enter at least 3 Character of Doctors name" WatermarkCssClass="watermarked" />
                            <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender22" BehaviorID="ABCSpecialist" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDoctorName"
                                ServicePath="../CGHS/TreatingDoctorauto.asmx" OnClientItemSelected="SecialistSelected" TargetControlID="TxtDocName10" UseContextKey="true" EnableCaching="false">
                            </ajaxToolkit:AutoCompleteExtender>
                            <input type="hidden" runat="server" id="Hidden7" />
                            <asp:UpdatePanel ID="UpdatePanel72" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DDlTreatingDoctor10" AutoPostBack="true" OnSelectedIndexChanged="DDlTreatingDoctor10_SelectedIndexChanged" CssClass="content" runat="server" Width="98%"></asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory10" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage10" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">
                            <asp:Label ID="Label6" runat="server">Doctor Registration No. 10</asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel73" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtregno10" type="text" readonly="readonly" runat="server" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor10" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory10" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage10" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />

                                </Triggers>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr class="contentBack" id="TR_Package102">
                        <td class="contentField">Doctor Qualification10</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel74" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="ddlDoctQualifiation10" type="text" readonly="readonly" runat="server" cssclass="content" style="width: 98%" maxlength="20" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor10" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory10" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage10" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />

                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">Doctor's Phone No10.</td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel75" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txtdphone10" type="text" runat="server" readonly="readonly" style="width: 98%" maxlength="15" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDlTreatingDoctor10" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory10" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage10" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />


                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:UpdatePanel ID="UpdatePanel30" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <table id="RAB_Fileds" runat="server" width="100%" visible="true">
                                        <tr>
                                            <td class="contentField" style="width: 25%">Basic Package Rate</td>
                                            <td style="width: 25%">
                                                <input id="txtBasicPackagerate" type="text" runat="server" style="width: 98%" maxlength="10" disabled="disabled" />
                                                <input id="hidBasicPackagerate" type="hidden" runat="server" />
                                                <input id="hidBasicSumPackagerate" type="hidden" runat="server" />
                                            </td>
                                            <td class="contentField" style="width: 25%">Total Package Rate</td>
                                            <td style="width: 25%">
                                                <input id="txtTotalPackageRate" type="text" runat="server" style="width: 98%" maxlength="10" disabled="disabled" /></td>
                                        </tr>
                                        <tr>
                                            <td class="contentField">NHM Share</td>
                                            <td>
                                                <input id="txtSASTShare" type="text" runat="server" style="width: 98%" maxlength="10" disabled="disabled" />
                                            </td>
                                            <td class="contentField">
                                                <asp:Label ID="lblBen" runat="server" Text="Beneficiary Share"></asp:Label>
                                            </td>
                                            <td>
                                                <input id="txtBeneficiaryShare" type="text" runat="server" style="width: 98%" maxlength="10" disabled="disabled" /></td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage1" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage2" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage3" />
                                    <asp:AsyncPostBackTrigger ControlID="TxtPackage4" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory1" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory2" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory3" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory4" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPkgCategory5" />

                                    <asp:AsyncPostBackTrigger ControlID="DdlPackageRate" />
                                    <asp:AsyncPostBackTrigger ControlID="DdlPackageRat1" />
                                    <asp:AsyncPostBackTrigger ControlID="DdlPackageRat2" />
                                    <asp:AsyncPostBackTrigger ControlID="DdlPackageRat3" />
                                    <asp:AsyncPostBackTrigger ControlID="DdlPackageRat4" />



                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr class="contentBack" valign="top">
                        <td class="contentField">Treatment Cost<%--<span style="color: red">*<asp:RegularExpressionValidator ID="revrrent"
runat="server" ControlToValidate="txttcost" ErrorMessage="Enter Rent In Numbers"
Font-Size="XX-Small" ValidationExpression="^[0-9]*$">Enter Numbers
</asp:RegularExpressionValidator></span>--%>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel36" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <input id="txttcost" type="text" runat="server" style="width: 98%" maxlength="15" disabled="disabled" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlRoomType" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlbodyparts" />
                                    <asp:AsyncPostBackTrigger ControlID="DdlPackageRate" />
                                    <asp:AsyncPostBackTrigger ControlID="DdlPackageRat1" />
                                    <asp:AsyncPostBackTrigger ControlID="DdlPackageRat2" />
                                    <asp:AsyncPostBackTrigger ControlID="DdlPackageRat3" />
                                    <asp:AsyncPostBackTrigger ControlID="DdlPackageRat4" />



                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td class="contentField">Cost (In Words)</td>
                        <td>
                            <asp:TextBox ID="Txttcostwords" runat="server" Width="98%" EnableViewState="true" MaxLength="200" ReadOnly="true"></asp:TextBox>
                            <input type="hidden" runat="server" id="HidCostWords" />
                        </td>
                    </tr>
                    <tr>
                        <td class="contentField">Request Type <sup>*</sup>
                        </td>
                        <td>

                            <asp:DropDownList ID="RadioButtonList1" runat="server" Width="98%" CssClass="content" onchange="toggleEmergencyFields();">
                            </asp:DropDownList>
                        </td>

                        <td class="contentField" id="tdEmergencyType1" style="display: none" runat="server">Emergency  Type <sup>*</sup>
                        </td>
                        <td id="tdEmergencyType2" style="display: none" runat="server">
                            <%--<asp:DropDownList ID="ddlEmergencyType"   runat="server" Width="98%" CssClass="content" onchange ="toggleEmergencyOthersFields();">--%>
                            <asp:DropDownList ID="ddlEmergencyType" runat="server" Width="98%" CssClass="content">
                                <asp:ListItem Value="0">Select </asp:ListItem>
                                <asp:ListItem Value="1">Stroke/CV</asp:ListItem>
                                <asp:ListItem Value="2">Accident</asp:ListItem>
                                <%--<asp:ListItem Value="3">Others</asp:ListItem>--%>
                            </asp:DropDownList>
                        </td>
                        <td class="contentField" style="display: none">Duration of stay in ICU (Days) 
                        </td>
                        <td style="display: none">
                            <input id="txtICUStay" type="text" runat="server" style="width: 98%" maxlength="5" />
                        </td>
                    </tr>


                    <tr class="contentBack" id="tremergencyOthers" style="display: none" runat="server">
                        <td class="contentField">If Others
                        </td>
                        <td colspan="3">
                            <input id="txtEmergencyOthers" runat="server" type="text" style="width: 98%" maxlength="200" />
                        </td>

                    </tr>
                    <tr class="contentBack" style="display: none">
                        <td class="contentField">Duration of Stay in Room (Days) 
                        </td>
                        <td>
                            <input id="txtRoomStay" type="text" runat="server" style="width: 98%" maxlength="5" />
                        </td>
                        <td class="contentField">Total Duration of Stay (Days)
                        </td>
                        <td>
                            <input id="txtdurstay" type="text" runat="server" style="width: 98%" maxlength="20" />
                        </td>
                    </tr>
                    <tr id="TR_DutyDrChg" runat="server">
                        <td class="contentField">Duty Doctor Charges</td>
                        <td>
                            <input id="Txtdutydoctor" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
                        <td class="contentField">Nursing Charges</td>
                        <td>
                            <input id="Txtnursingcharges" type="text" runat="server" style="width: 98%" maxlength="10" />
                        </td>

                    </tr>
                    <tr class="contentBack" id="Tr_RoomChg" runat="server">
                        <td class="contentField">
                            <asp:Label ID="LblRoomCharge_H" runat="server"> Room Charges/Day<sup>*</sup></asp:Label>
                            Consultation Charges
                        </td>
                        <td>
                            <input id="txtrrent" type="text" runat="server" style="width: 98%" maxlength="10" />
                            <input id="txtdfee" type="text" runat="server" style="width: 98%" maxlength="10" />
                        </td>
                        <td class="contentField">ICU Charges/Day</td>
                        <td>
                            <input id="txticucharge" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
                    </tr>
                    <tr id="TR_medicineChg" runat="server">
                        <td class="contentField">Medicine Charges</td>
                        <td>
                            <input id="txtmedicine" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
                        <td class="contentField">Investigation Charges</td>
                        <td>
                            <input id="txticharge" type="text" runat="server" style="width: 98%" maxlength="10" />
                        </td>
                    </tr>
                    <tr class="contentBack" id="TR_SurgeonChg" runat="server">
                        <td class="contentField">Surgeon Charges</td>
                        <td>
                            <input id="TxtSurgeonCharges" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
                        <td class="contentField">Assistant Surgeon Charges</td>
                        <td>
                            <input id="TxtAsstSurgeon" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
                    </tr>
                    <tr id="TR_AnethesiaChg" runat="server">
                        <td class="contentField">Anesthesia Charges</td>
                        <td>
                            <input id="TxtAnesthesia" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
                        <td class="contentField">OT Charges</td>
                        <td>
                            <input id="txtexpen" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
                    </tr>
                    <tr class="contentBack" id="TR_ImplantName" runat='server'>
                        <td class="contentField">Implant/Stent Name</td>
                        <td>
                            <asp:TextBox ID="TxtImplantName" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>

                        <td class="contentField">Implant/Stent Charges</td>
                        <td>
                            <input id="TxtImplantCharge" type="text" runat="server" style="width: 98%" maxlength="10" />
                        </td>
                    </tr>
                    <tr id="TR_ConSumeChg" runat="server">
                        <td class="contentField">Consumables Charges</td>
                        <td>
                            <input id="TxtConsumables" type="text" runat="server" style="width: 98%" maxlength="10" />
                        </td>
                        <td class="contentField">Diet Charges</td>
                        <td>
                            <asp:TextBox ID="TxtDiet" runat="server" MaxLength="10" Width="98%"></asp:TextBox></td>
                    </tr>
                    <tr class="contentBack" id="TR_BedSideChg" runat="server">
                        <td class="contentField">BedSide Procedure Charges</td>
                        <td>
                            <input id="TxtBedsidecharges" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
                        <td class="contentField">Other Charges</td>
                        <td>
                            <input id="txtothers" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
                    </tr>


                    <tr>
                        <td class="contentField">High Risk Consent Remarks</td>
                        <td colspan="3">
                            <textarea id="txtcasheet" style="width: 98%;" runat="server" rows="5" cols="4"></textarea></td>
                    </tr>
                    <tr>
                        <td class="contentField">Counseling Doctor Remarks</td>
                        <td colspan="3">
                            <textarea id="txtCounselingRemarks" style="width: 98%;" runat="server" rows="5" cols="4"></textarea></td>
                    </tr>
                    <tr>
                        <td class="contentField">Earlier Related Preauth Ref. No.</td>
                        <td colspan="2">
                            <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtRelatedRefNo" runat="server" MaxLength="30" Width="98%"></asp:TextBox>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="btnRelRefAdd" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td>
                            <asp:Button ID="btnRelRefAdd" runat="server" Text="Add" CssClass="formbutton" Width="100px" OnClientClick="return validateRelatedRenNo();" OnClick="btnRelRefAdd_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td colspan="2">
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:GridView RowStyle-CssClass="content" ID="GV_RelRefNo" runat="server" Width="100%" HeaderStyle-CssClass="gridheader" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                        CaptionAlign="Left" Visible="false" OnRowDeleting="GV_RelRefNo_RowDeleting" OnRowCommand="GV_RelRefNo_RowCommand" OnRowDataBound="GV_RelRefNo_RowDataBound">
                                        <Columns>
                                            <asp:BoundField DataField="REFNO" HeaderText="Ref. No." Visible="false"></asp:BoundField>
                                            <asp:BoundField DataField="REL_REFNO" HeaderText="Related Ref. No."></asp:BoundField>
                                            <asp:ButtonField CommandName="Delete" Text="Delete" HeaderText="Delete" ButtonType="Link" />
                                        </Columns>
                                        <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                        <AlternatingRowStyle BackColor="GhostWhite" />
                                    </asp:GridView>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="btnRelRefAdd" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td></td>
                    </tr>

                    <%--    //karthick added 12/022015 for Upload signed and sealed form--%>
                    <tr class="gridheader" style="display: none">
                        <td colspan="4">Upload signed and sealed form
                        </td>
                    </tr>
                    <tr style="display: none">
                        <td colspan="4">
                            <asp:FileUpload ID="SignedSealedForm" runat="server" />
                            <span style="vertical-align: super; color: #ff0000">*</span>
                        </td>
                    </tr>

                    <tr class="gridheader">
                        <td colspan="1" style="height: 22px">File Type
                        </td>
                        <td colspan="2" style="height: 22px">Upload Files/Reports/ID Details(Scanned PDF and JPG files)
                        </td>
                        <td colspan="1" style="height: 22px">Remarks
                        </td>
                    </tr>
                    <tr>
                        <td colspan="1" class="contentField">1.BPL/APL,Aadhaar,ABArk Card<sup>*</sup></td>
                        <td colspan="2">
                            <asp:FileUpload ID="File1" runat="server" />
                            <asp:LinkButton ID="lbFile1" runat="server" Visible="false" OnClick="lbFile1_Click"></asp:LinkButton>
                        </td>
                        <td colspan="1">
                            <asp:TextBox ID="txtremark1" runat="server" MaxLength="150" Width="98%"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="1" class="contentField">2. Prescription copy<sup>*</sup> </td>
                        <td colspan="2">
                            <asp:FileUpload ID="File2" runat="server" />
                            <asp:LinkButton ID="lbFile2" runat="server" Visible="false" OnClick="lbFile2_Click"></asp:LinkButton>
                        </td>
                        <td colspan="1">
                            <asp:TextBox ID="txtremark2" runat="server" MaxLength="150" Width="98%"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="1" class="contentField">3. Requisition Form <sup>*</sup>   </td>

                        <td colspan="2">
                            <asp:FileUpload ID="File3" runat="server" />
                            <asp:LinkButton ID="lbFile3" runat="server" Visible="false" OnClick="lbFile3_Click"></asp:LinkButton>
                        </td>
                        <td colspan="1">
                            <asp:TextBox ID="txtremark3" runat="server" MaxLength="150" Width="98%"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="1" class="contentField">4. Basic Investigation Reports  <sup>*</sup>  </td>
                        <td colspan="2">
                            <asp:FileUpload ID="File4" runat="server" />
                            <asp:LinkButton ID="lbFile4" runat="server" Visible="false" OnClick="lbFile4_Click"></asp:LinkButton>
                        </td>
                        <td colspan="2">
                            <asp:TextBox ID="txtremark4" runat="server" MaxLength="150" Width="98%"></asp:TextBox>
                        </td>
                    </tr>

                    <tr>
                        <td colspan="1" class="contentField">5. Clinical Notes <sup>*</sup>   </td>
                        <td colspan="2">
                            <asp:FileUpload ID="File5" runat="server" />
                            <asp:LinkButton ID="lbFile5" runat="server" Visible="false" OnClick="lbFile5_Click"></asp:LinkButton>
                        </td>
                        <td colspan="2">
                            <asp:TextBox ID="txtremark5" runat="server" MaxLength="150" Width="98%"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="width: 100%">
                        <td colspan="4">
                            <table class="content" id="TBRereqFiles" runat="server" visible="false" style="width: 100%">
                                <%--<tr>
<td style="width:50%;">
5. Clinical Notes<asp:FileUpload ID="File5" runat="server" /></td>
<td style="width:50%;">
<asp:TextBox ID="txtremark5" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
</tr>--%>
                                <tr class="gridheader">
                                    <td>Medical Information</td>
                                    <td>Remarks</td>
                                </tr>
                                <tr>
                                    <td>6.<asp:FileUpload ID="File6" runat="server" /></td>
                                    <td>
                                        <asp:TextBox ID="txtremark6" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>7.&nbsp;
                                                        <asp:FileUpload ID="File7" runat="server" /></td>
                                    <td>
                                        <asp:TextBox ID="txtremark7" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>8.&nbsp;
                                                        <asp:FileUpload ID="File8" runat="server" /></td>
                                    <td>
                                        <asp:TextBox ID="txtremark8" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>9.&nbsp;
                                                        <asp:FileUpload ID="File9" runat="server" /></td>
                                    <td>
                                        <asp:TextBox ID="txtremark9" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>10.
                                                        <asp:FileUpload ID="File10" runat="server" /></td>
                                    <td>
                                        <asp:TextBox ID="txtremark10" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
                                </tr>
                                <tr class="gridheader">
                                    <td>Bill Information
                                    </td>
                                    <td>Remarks</td>
                                </tr>
                                <tr>
                                    <td>11.<asp:FileUpload ID="File11" runat="server" /></td>
                                    <td>
                                        <asp:TextBox ID="txtremark11" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>12.<asp:FileUpload ID="File12" runat="server" /></td>
                                    <td>
                                        <asp:TextBox ID="txtremark12" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>13.<asp:FileUpload ID="File13" runat="server" /></td>
                                    <td>
                                        <asp:TextBox ID="txtremark13" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>14.<asp:FileUpload ID="File14" runat="server" /></td>
                                    <td>
                                        <asp:TextBox ID="txtremark14" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>15.<asp:FileUpload ID="File15" runat="server" /></td>
                                    <td>
                                        <asp:TextBox ID="txtremark15" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
                                </tr>
                                <tr class="gridheader">
                                    <td style="width: 384px">Other Information</td>
                                    <td style="width: 384px">Remarks</td>
                                </tr>
                                <tr>
                                    <td>16.<asp:FileUpload ID="File16" runat="server" /></td>
                                    <td>
                                        <asp:TextBox ID="txtremark16" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>17.<asp:FileUpload ID="File17" runat="server" /></td>
                                    <td>
                                        <asp:TextBox ID="txtremark17" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>18.<asp:FileUpload ID="File18" runat="server" /></td>
                                    <td>
                                        <asp:TextBox ID="txtremark18" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>19.<asp:FileUpload ID="File19" runat="server" /></td>
                                    <td>
                                        <asp:TextBox ID="txtremark19" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>20.<asp:FileUpload ID="File20" runat="server" /></td>
                                    <td>
                                        <asp:TextBox ID="txtremark20" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
                                </tr>

                            </table>
                        </td>
                    </tr>


                    <tr>
                        <td colspan="4" align="center">
                            <asp:Button ID="BtnSubmit" runat="server" Text="Submit !!" CssClass="formbutton" Width="120px" OnClick="BtnSubmit_Click" OnClientClick="return EnablePrg();" />
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                                            <input id="Reset1" type="reset" value="Reset" style="width: 120px" class="formbutton" runat="server" />
                        </td>
                    </tr>

                </table>
                <%-- rationcard --%>
                <asp:Panel ID="PanelCancelAuth" runat="server" Style="display: none; width: 80%;" CssClass="modalPopup">
                    <asp:UpdatePanel ID="UpdatePanel123" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="headerContent1 rdb12">
                                <asp:HiddenField ID="hdnfoodmembersearch" runat="server" />
                                <asp:HiddenField ID="Hidserviceenable" runat="server" />
                                MEMBER SEARCH
                            </div>
                            <asp:GridView ID="gvabhimember" runat="server" AutoGenerateColumns="False" ClientIDMode="Static" CssClass="pdctable" DataKeyNames="MBR_NAME_KAN" Width="100%" GridLines="Horizontal">
                                <Columns>
                                    <asp:TemplateField HeaderStyle-Width="5%" ItemStyle-Width="5%" HeaderStyle-HorizontalAlign="Left" HeaderText="Select">
                                        <ItemTemplate>
                                            <%--<asp:RadioButton ID="rdbbener" runat="server" Enabled="true"/>--%>
                                            <%-- <asp:RadioButton ID="rdbbener" CssClass="rdb_policy"  runat="server"  GroupName="GetPolicy"   />--%>
                                            <asp:CheckBox ID="chkSelect" runat="server" OnLoad="CheckBox_Load" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="DISTRICT NAME" HeaderStyle-Width="8%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="8%" DataField="DISTRICT_NAME_ENG" />
                                    <asp:BoundField HeaderText="Patient Name" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="10%" DataField="MBR_NAME_ENG" />
                                    <asp:BoundField HeaderText="RELATIONSHIP" HeaderStyle-Width="8%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="8%" DataField="MBR_RELATIONSHIP_ENG" />
                                    <asp:BoundField HeaderText="ADDRESS" HeaderStyle-Width="32%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="32%" DataField="ADDRESS" />
                                    <asp:BoundField HeaderText="CARD TYPE" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="10%" DataField="CARD_TYPE" />
                                    <asp:BoundField HeaderText="GENDER" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="10%" DataField="GENDER" />
                                    <asp:BoundField HeaderText="DOB" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="10%" DataField="DOB" />
                                    <asp:BoundField HeaderText="RC STATUS" HeaderStyle-Width="8%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="8%" DataField="RC_STATUS" />
                                    <asp:BoundField HeaderText="name" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" HeaderStyle-Width="8%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="8%" DataField="MBR_NAME_KAN" />

                                </Columns>
                            </asp:GridView>



                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <div style="text-align: center;">
                        <asp:Button Text="OK" runat="server" ID="BtnCancelPreauth1" CssClass="formbutton" On
                            ClientClick="return ValidateCloseRem();" OnClick="btnok_Click" />
                        &nbsp; 
 <asp:Button Text="Cancel" runat="server" ID="BtnCancel1" CssClass="formbutton" OnClientClick="javascript:window.close()" />
                        <input type="hidden" id="HidTarget" runat="server" />
                    </div>
                    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="modalBackground"
                        TargetControlID="HidTarget" BehaviorID="MPE3" RepositionMode="RepositionOnWindowResize"
                        PopupControlID="PanelCancelAuth" CancelControlID="BtnCancel1" PopupDragHandleControlID="PanelCancelAuth" />
                </asp:Panel>
                <%-- kutumba --%>
                <asp:Panel ID="pnlKutumba" runat="server" Style="display: none; width: 80%;" CssClass="modalPopup">
                    <asp:UpdatePanel ID="UpdatePanel77" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="headerContent1 rdb12">
                                <asp:HiddenField ID="HiddenField13" runat="server" />
                                <asp:HiddenField ID="HiddenField14" runat="server" />
                                kutumba MEMBER SEARCH
                            </div>
                            <asp:GridView ID="gvKutumba" runat="server" AutoGenerateColumns="False" ClientIDMode="Static" CssClass="pdctable" DataKeyNames="MEMBER_NAME_ENG" Width="100%" GridLines="Horizontal">
                                <Columns>
                                    <asp:TemplateField HeaderStyle-Width="5%" ItemStyle-Width="5%" HeaderStyle-HorizontalAlign="Left" HeaderText="Select">
                                        <ItemTemplate>
                                            <%--<asp:RadioButton ID="rdbbener" runat="server" Enabled="true"/>--%>
                                            <%-- <asp:RadioButton ID="rdbbener" CssClass="rdb_policy"  runat="server"  GroupName="GetPolicy"   />--%>
                                            <asp:CheckBox ID="chkSelectK" runat="server" OnLoad="CheckBox_Load" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField HeaderText="Patient Name" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="10%" DataField="MEMBER_NAME_ENG" />
                                    <asp:BoundField HeaderText="RELATIONSHIP" HeaderStyle-Width="8%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="8%" DataField="RELATION_NAME" />
                                    <asp:BoundField HeaderText="ADDRESS" HeaderStyle-Width="32%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="32%" DataField="MBR_ADDRESS" />
                                    <asp:BoundField HeaderText="CARD TYPE" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="10%" DataField="RC_TYPE" />
                                    <asp:BoundField HeaderText="GENDER" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="10%" DataField="MBR_GENDER" />
                                    <asp:BoundField HeaderText="DOB" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="10%" DataField="MBR_DOB" />
                                    <asp:BoundField HeaderText="RC STATUS" HeaderStyle-Width="8%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="8%" DataField="Kutumba_ID_status" />
                                    <asp:BoundField HeaderText="MARITAL STATUS" HeaderStyle-Width="8%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="8%" DataField="Marital_status" />
                                    <asp:BoundField HeaderText="MOBILE" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="10%" DataField="MBR_MOBILE_NO" />
                                    <asp:BoundField HeaderText="PINCODE" HeaderStyle-Width="10%" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="10%" DataField="MBR_PINCODE" />
                                    <asp:BoundField HeaderText="Photo" DataField="Photo" ItemStyle-CssClass="hideGridColumn" HeaderStyle-CssClass="hideGridColumn" />
                                    <asp:BoundField HeaderText="RCNUMBER" DataField="RC_NUMBER" ItemStyle-CssClass="hideGridColumn" HeaderStyle-CssClass="hideGridColumn" />
                                    <asp:BoundField HeaderText="DISTRICT_CODE" DataField="LGD_DISTRICT_CODE" ItemStyle-CssClass="hideGridColumn" HeaderStyle-CssClass="hideGridColumn" />
                                    <asp:BoundField HeaderText="DISTRICT_NAME" DataField="LGD_DISTRICT_Name" ItemStyle-CssClass="hideGridColumn" HeaderStyle-CssClass="hideGridColumn" />
                                    <asp:BoundField HeaderText="TALUK_CODE" DataField="LGD_TALUK_CODE" ItemStyle-CssClass="hideGridColumn" HeaderStyle-CssClass="hideGridColumn" />
                                    <asp:BoundField HeaderText="TALUK_NAME" DataField="LGD_TALUK_Name" ItemStyle-CssClass="hideGridColumn" HeaderStyle-CssClass="hideGridColumn" />
                                    <%--<asp:BoundField HeaderText="Photo" DataField="Photo"  ItemStyle-CssClass="hideGridColumn" HeaderStyle-CssClass="hideGridColumn" />--%>
                                </Columns>
                            </asp:GridView>

                            <asp:HiddenField ID="hdnlgdDIstCode" runat="server" Value="0" />
                            <asp:HiddenField ID="hdnlgdDIstname" runat="server" Value="0" />
                            <asp:HiddenField ID="hdnlgdTalukCode" runat="server" Value="0" />
                            <asp:HiddenField ID="hdnlgdTalukName" runat="server" Value="0" />

                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <div style="text-align: center;">
                        <asp:Button Text="OK" runat="server" ID="btnOK1" CssClass="formbutton" OnClientClick="return ValidateCloseRem();" OnClick="btnOK1_Click" />
                        &nbsp; 
 <asp:Button Text="Cancel" runat="server" ID="BtnCancelk" CssClass="formbutton" OnClientClick="javascript:window.close()" />
                        <input type="hidden" id="Hidden10" runat="server" />
                    </div>
                    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground"
                        TargetControlID="Hidden10" BehaviorID="MPE39" RepositionMode="RepositionOnWindowResize"
                        PopupControlID="pnlKutumba" CancelControlID="BtnCancelk" PopupDragHandleControlID="pnlKutumba" />
                </asp:Panel>
                <%-- kutumba end --%>
                <script type="text/javascript">
                    function validate_checkbox(rdo) {
                        all = document.getElementsByTagName("input");
                        count = 0;
                        for (i = 0; i < all.length; i++) {
                            if (all[i].type == "checkbox") {
                                if (all[i].checked == true) {
                                    count++;
                                }
                            }
                        }
                        if (count > 1) {
                            for (i = 0; i < all.length; i++) {
                                if (all[i].type == "checkbox") {
                                    all[i].checked = false;
                                }
                            }
                        }
                        if (count != 0) {
                            rdo.checked = true;
                        }
                    }
                </script>
            </form>
        </center>
</body>
</html>
