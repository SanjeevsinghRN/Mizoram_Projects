<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HighEndReq.aspx.cs" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" Inherits="HighEnd_HighEndReq" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>MSHCS : HighEnd</title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="../jquery-1.2.6.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="JavaScript" src="../js/jquery-1.12.4.js"></script>
    <script type="text/javascript" language="JavaScript" src="../js/jquery-ui.js"></script>
    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>
    <script type="text/javascript" language="javascript" id="jscal1x">
        var cal1x = new CalendarPopup("testdiv1");
        cal1x.showNavigationDropdowns();
        var cal1d = new CalendarPopup("testdiv1_donor");
        cal1d.showNavigationDropdowns();
    </script>
    <script type="text/javascript" language="javascript">
        $(function () {
            $(".date_format").datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: "dd/mm/yy",
                yearRange: "-5:+0"
            });
        });

        $(function () {
            $("#txtMeetingDate").datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: "dd/mm/yy",
                yearRange: "-5:+0"
            });
        });
    </script>
    <script type="text/javascript" language="javascript">
        $(function () {
            $("#txtDateOfBirth").datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: "dd/mm/yy",
                yearRange: "-100:+0"
            });
        });
    </script>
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
            var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
            pnlLoad.style.display = 'none';
        }
        function onLoading() {
            var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
            pnlLoad.style.display = '';
            var x = 400;
            var y = 140;
            Sys.UI.DomElement.setLocation(pnlLoad, x, y);
        }
        function onLoaded() {
            var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
            pnlLoad.style.display = 'none';
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
    </script>
    <script language="javascript" type="text/javascript">
        function allownumbers(e) {
            var a = e.charCode;
            if (a == 0) { return; }
            return ((a >= 48 && a <= 57));
        }
    </script>
    <script language="javascript" type="text/javascript">

        function SetMasterContextKey() {
            a = document.getElementById('<%=DdlProvider.ClientID %>').value;
            if ($find('ACBVillage')) {
                $find('ACBVillage').set_contextKey(a);
            }
            if ($find('ACBTaluk')) {
                $find('ACBTaluk').set_contextKey(a);
            }
            if ($find('ACBDistrict')) {
                $find('ACBDistrict').set_contextKey(a);
            }
            if ($find('ACBInsurComp')) {
                $find('ACBInsurComp').set_contextKey('test');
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
        function HospcodeSelected(source, eventArgs) {
            var hospcode = eventArgs.get_value();
            if (hospcode.length > 3) {
                document.getElementById("HidHospcode").value = hospcode;
            }
        }

        function ClearHospcode() {
            var a = document.getElementById('<%=DdlProvider.ClientID %>').value;
            if ($find('ACBHosp')) {
                $find('ACBHosp').set_contextKey(a);
            }
            document.getElementById("HidHospcode").value = "";
        }

        function Getdateofbirth() {
            var age = "";
            var ageIn = "";
            var dt = document.getElementById('<%=txtDateOfBirth.ClientID %>');
            if (dt.value.length > 9 && isDate1(dt.value) == true) {
                var now = new Date();
                now.setDate(now.getDate() + 1);
                var date2 = now.format("dd/MM/yyyy");
                var date1 = document.getElementById('<%=txtDateOfBirth.ClientID%>').value;
                if (compareDate(date1, date2)) {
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
                    var days = Math.floor(daysDifference / 365.25);
                    if (daysDifference >= 365) {
                        if (daysDifference == 365) {
                            age = 1;
                        }
                        else {
                            age = Math.floor(daysDifference / 365.25);
                        }
                        ageIn = "01";
                    }
                    if (daysDifference < 365 && daysDifference > 90) {
                        age = Math.floor(daysDifference / 30);
                        if (age > 11) {
                            age = 11;
                        }
                        ageIn = "02";
                    }
                    if (daysDifference <= 90) {
                        age = daysDifference;
                        ageIn = "03";
                    }
                    document.getElementById('<%=txtage.ClientID%>').value = age;
                    document.getElementById('<%=DDlage.ClientID %>').value = ageIn;
                }
                else {
                    alert("DoB Should Be Less than or equal to To day Date.");
                    document.getElementById('<%=txtDateOfBirth.ClientID %>').value = "";
                    document.getElementById("<%=txtDateOfBirth.ClientID%>").focus();
                    return false;
                }
            }
            else {
                dt.focus();
                return false;
            }
        }


        function Getdateofbirth_Donor() {
            var age = "";
            var ageIn = "";
            var dt = document.getElementById('<%=txtDonor_DateOfBirth.ClientID %>');
            if (dt.value.length > 9 && isDate1(dt.value) == true) {
                var now = new Date();
                now.setDate(now.getDate() + 1);
                var date2 = now.format("dd/MM/yyyy");
                var date1 = document.getElementById('<%=txtDonor_DateOfBirth.ClientID%>').value;
                if (compareDate(date1, date2)) {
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
                    var days = Math.floor(daysDifference / 365.25);
                    if (daysDifference >= 365) {
                        if (daysDifference == 365) {
                            age = 1;
                        }
                        else {
                            age = Math.floor(daysDifference / 365.25);
                        }
                        ageIn = "01";
                    }
                    if (daysDifference < 365 && daysDifference > 90) {
                        age = Math.floor(daysDifference / 30);
                        if (age > 11) {
                            age = 11;
                        }
                        ageIn = "02";
                    }
                    if (daysDifference <= 90) {
                        age = daysDifference;
                        ageIn = "03";
                    }
                    document.getElementById('<%=txtDonor_Age.ClientID%>').value = age;
                    document.getElementById('<%=ddlDonor_Age.ClientID %>').value = ageIn;
                }
                else {
                    alert("DoB Should Be Less than or equal to To day Date.");
                    document.getElementById('<%=txtDonor_DateOfBirth.ClientID %>').value = "";
                    document.getElementById("<%=txtDonor_DateOfBirth.ClientID%>").focus();
                    return false;
                }
            }
            else {
                dt.focus();
                return false;
            }
        }

    </script>
    <script language="javascript" type="text/javascript">

        function GetChildControl(element, id) {
            var child_elements = element.getElementsByTagName("*");
            for (var i = 0; i < child_elements.length; i++) {
                if (child_elements[i].id.indexOf(id) != -1) {
                    return child_elements[i];
                }
            }
        }

        function Validation() {
            var flag = true;
            var userrole = '<%=Session["userrole"]%>';
            if (userrole.toLocaleLowerCase() == "highend dmo") {
                flag = FinalValidation("SUBMITTED");
            }
            else if (userrole.toLocaleLowerCase() == "highend validator") {
                flag = FinalValidation_Validator();
            }
            else {
                flag = FinalValidation_UserRole();
            }

            return flag;
        }

        function FinalValidation_UserRole() {
            var userrole = '<%=Session["userrole"]%>';
            var TPA_RESPONSE = '<%=ViewState["TPA_RESPONSE"]%>';
            var validatorBy = document.getElementById('<%=lblValidatorBy.ClientID%>').innerHTML;
            var uiicpmBy = "";
            if (document.getElementById('<%=lblUiic_PM_By.ClientID%>') != null) {
                uiicpmBy = document.getElementById('<%=lblUiic_PM_By.ClientID%>').innerHTML;
            }

            var dcmoBy = "";
            if (document.getElementById('<%=lblDCMOBy.ClientID%>') != null) {
                dcmoBy = document.getElementById('<%=lblDCMOBy.ClientID%>').innerHTML;
            }

            var appRemarks = "";
            var status = "Select Status";
            var diagnosis = "";

            if (userrole.toLowerCase() == "highend dcmo" && validatorBy.length > 0) {
                appRemarks = document.getElementById('<%=txtDCMORemarks.ClientID%>').value;
                status = document.getElementById('<%=ddlDCMOStatus.ClientID%>').value;
            }
            else if (userrole.toLowerCase() == "highend consultant" && validatorBy.length > 0 && dcmoBy.length > 0 && document.getElementById('<%=ddlConsultant1Status.ClientID%>').value != "Select Status" && uiicpmBy.length == 0) {
                appRemarks = document.getElementById('<%=txtConsultant1Remarks.ClientID%>').value;
                status = document.getElementById('<%=ddlConsultant1Status.ClientID%>').value;
                diagnosis = document.getElementById('<%=txtConsultant1Diagnosis.ClientID%>').value;
            }
            else if (userrole.toLowerCase() == "highend consultant" && validatorBy.length > 0 && dcmoBy.length > 0 && document.getElementById('<%=ddlConsultant2Status.ClientID%>').value != "Select Status" && uiicpmBy.length == 0) {
                appRemarks = document.getElementById('<%=txtConsultant2Remarks.ClientID%>').value;
                status = document.getElementById('<%=ddlConsultant2Status.ClientID%>').value;
                diagnosis = document.getElementById('<%=txtConsultant2Diagnosis.ClientID%>').value;
            }
            else if (userrole.toLowerCase() == "highend consultant" && validatorBy.length > 0 && dcmoBy.length > 0 && document.getElementById('<%=ddlConsultant3Status.ClientID%>').value != "Select Status" && uiicpmBy.length == 0) {
                appRemarks = document.getElementById('<%=txtConsultant3Remarks.ClientID%>').value;
                status = document.getElementById('<%=ddlConsultant3Status.ClientID%>').value;
                diagnosis = document.getElementById('<%=txtConsultant3Diagnosis.ClientID%>').value;
            }

            else if (userrole.toLowerCase() == "highend consultant" && validatorBy.length > 0 && dcmoBy.length > 0 && document.getElementById('<%=ddlConsultant4Status.ClientID%>').value != "Select Status" && uiicpmBy.length == 0) {
                appRemarks = document.getElementById('<%=txtConsultant4Remarks.ClientID%>').value;
                status = document.getElementById('<%=ddlConsultant4Status.ClientID%>').value;
                diagnosis = document.getElementById('<%=txtConsultant4Diagnosis.ClientID%>').value;
            }
            else if (userrole.toLowerCase() == "highend consultant" && validatorBy.length > 0 && dcmoBy.length > 0 && document.getElementById('<%=ddlConsultant5Status.ClientID%>').value != "Select Status" && uiicpmBy.length == 0) {
                appRemarks = document.getElementById('<%=txtConsultant5Remarks.ClientID%>').value;
                status = document.getElementById('<%=ddlConsultant5Status.ClientID%>').value;
                diagnosis = document.getElementById('<%=txtConsultant5Diagnosis.ClientID%>').value;
            }
            else if (userrole.toLowerCase() == "highend consultant" && validatorBy.length > 0 && dcmoBy.length > 0 && document.getElementById('<%=ddlConsultant6Status.ClientID%>').value != "Select Status" && uiicpmBy.length == 0) {
                appRemarks = document.getElementById('<%=txtConsultant6Remarks.ClientID%>').value;
                status = document.getElementById('<%=ddlConsultant6Status.ClientID%>').value;
                diagnosis = document.getElementById('<%=txtConsultant6Diagnosis.ClientID%>').value;
            }

            else if (userrole.toLowerCase() == "highend uiic project manager") {
                appRemarks = document.getElementById('<%=txtUiic_PM_Remarks.ClientID%>').value;
                status = document.getElementById('<%=ddlUiic_PM_Status.ClientID%>').value;
            }

            else if (userrole.toLowerCase() == "highend mo") {
                appRemarks = document.getElementById('<%=txtMORemarks.ClientID%>').value;
                status = document.getElementById('<%=ddlMOStatus.ClientID%>').value;
            }
            else if (userrole.toLowerCase() == "highend cao") {
                appRemarks = document.getElementById('<%=txtCaoRemarks.ClientID%>').value;
                status = document.getElementById('<%=ddlCaoStatus.ClientID%>').value;
            }
            else if (userrole.toLowerCase() == "highend jd") {
                appRemarks = document.getElementById('<%=txtJDRemarks.ClientID%>').value;
                status = document.getElementById('<%=ddlJDStatus.ClientID%>').value;
            }
            else if (userrole.toLowerCase() == "highend ad") {
                appRemarks = document.getElementById('<%=txtADRemarks.ClientID%>').value;
                status = document.getElementById('<%=ddlADStatus.ClientID%>').value;
            }
            else if (userrole.toLowerCase() == "highend dro") {
                appRemarks = document.getElementById('<%=txtDRORemarks.ClientID%>').value;
                status = document.getElementById('<%=ddlDROStatus.ClientID%>').value;
            }
            else if (userrole.toLowerCase() == "highend fa") {
                appRemarks = document.getElementById('<%=txtFARemarks.ClientID%>').value;
                status = document.getElementById('<%=ddlFAStatus.ClientID%>').value;
            }
            else if (userrole.toLowerCase() == "highend pd") {
                appRemarks = document.getElementById('<%=txtPDRemarks.ClientID%>').value;
                status = document.getElementById('<%=ddlPDStatus.ClientID%>').value;
            }
            else if (userrole.toLowerCase() == "highend finance manager") {
                appRemarks = document.getElementById('<%=txtFMRemarks.ClientID%>').value;
                status = "PAID";
            }

            if (status == "Select Status") {
                alert("Please Select Status");
                return false;
            }

            if (appRemarks.length < 5) {
                alert("Please Enter Remarks");
                return false;
            }

            if (appRemarks.length > 0) {
                if (!chkSpecialCharsByCntrl(appRemarks, "Remarks")) {
                    return false;
                }
            }
            if (diagnosis.length > 0) {
                if (!chkSpecialCharsByCntrl(diagnosis, "Diagnosis")) {
                    return false;
                }
            }

            if (userrole.toLowerCase() != "highend dcmo") {
                if (document.getElementById('<%=txtStage.ClientID%>').value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtStage.ClientID%>").value, "Stage")) {
                        return false;
                    }
                }

                if (document.getElementById('<%=txtCmCellPettionNo.ClientID%>').value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtCmCellPettionNo.ClientID%>").value, "CM CELL PETITION NO(IF APPLIED THROUGH CM CELL)")) {
                        return false;
                    }
                }

                if (document.getElementById('<%=txtPresentingComplaint.ClientID%>').value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtPresentingComplaint.ClientID%>").value, "PRESENTING COMPLAINT")) {
                        return false;
                    }
                }

                if (document.getElementById('<%=txtSignficantPastIllness.ClientID%>').value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtSignficantPastIllness.ClientID%>").value, "SIGNIFICANT PAST ILLNESS")) {
                        return false;
                    }
                }

                if (document.getElementById('<%=txtPositiveClinicalFindings.ClientID%>').value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtPositiveClinicalFindings.ClientID%>").value, "POSITIVE CLINICAL FINDINGS")) {
                        return false;
                    }
                }

                if (document.getElementById('<%=txtProvisionalDiagnosis.ClientID%>').value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtProvisionalDiagnosis.ClientID%>").value, "PROVISIONAL DIAGNOSIS")) {
                        return false;
                    }
                }

                if (document.getElementById('<%=txtInvestigationDiagnosis.ClientID%>').value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtInvestigationDiagnosis.ClientID%>").value, "INVESTIGATION IN SUPPORT OF DIAGNOSIS")) {
                        return false;
                    }
                }

                if (document.getElementById('<%=txtDeclartionBy.ClientID%>').value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtDeclartionBy.ClientID%>").value, "DECLARTION BY TREATING CONSULTANT")) {
                        return false;
                    }
                }

                if (document.getElementById('<%=txtBenificiaryFinancialReport.ClientID%>').value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtBenificiaryFinancialReport.ClientID%>").value, "BENEFICIARY FINANCIAL ASSESSMENT REPORT")) {
                        return false;
                    }
                }
            }

            return true;
        }

        function FinalValidation_Validator() {
            var userrole = '<%=Session["userrole"]%>';

            if (userrole != "HighEnd VALIDATOR") {
                alert("Invalid login. Please logout and try again");
                return false;
            }
            if (document.getElementById('<%=ddlValidatorStatus.ClientID %>').value == 0) {
                alert("Please Select Validator Status");
                document.getElementById('<%=ddlValidatorStatus.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtValRemarks.ClientID %>').value.length < 5) {
                alert("Please Enter Validation Remarks");
                document.getElementById('<%=txtValRemarks.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtValRemarks.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtValRemarks.ClientID%>").value, "Validation Remarks")) {
                    return false;
                }
            }

            return true;
        }

        function FinalValidation(tpaRequest) {
            var userrole = '<%=Session["userrole"]%>';

            if (userrole != "HighEnd DMO") {
                alert("Invalid login. Please logout and try again");
                return false;
            }

            if (document.getElementById('<%=TxtTPAID.ClientID %>').value.length != 22) {
                alert("Please Enter URN (22 digit)");
                return false;
            }
            if (document.getElementById('<%=TxtTPAID.ClientID %>').value.length > 0) {
                if (!isNumeric(document.getElementById("<%=TxtTPAID.ClientID%>").value, "URN")) {
                    return false;
                }
            }
            if (document.getElementById('<%=txtFamilyCardNo.ClientID %>').value.length < 3) {
                alert("Please Enter Family Card No(min 3 chr)");
                document.getElementById('<%=txtFamilyCardNo.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtFamilyCardNo.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtFamilyCardNo.ClientID%>").value, "Ration Card No./Family Card No")) {
                    return false;
                }
            }
            if (document.getElementById('<%=HidHospcode.ClientID %>').value.length < 3) {
                alert("Please Select Hospital");
                return false;
            }
            if (document.getElementById('<%=txtPatientName.ClientID %>').value.length < 3) {
                alert("Please Enter Patient Name");
                document.getElementById('<%=txtPatientName.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtFatherName.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtFatherName.ClientID%>").value, "Father Name")) {
                    return false;
                }
            }
            if (document.getElementById('<%=txtPatientName.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtPatientName.ClientID%>").value, "Patient Name")) {
                    return false;
                }
            }
            if (document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length < 10 && document.getElementById('<%=txtage.ClientID %>').value.length < 1) {
                alert("Please Enter Date Of Birth(DD/MM/YYYY) Or Age(in number)");
                document.getElementById('<%=txtDateOfBirth.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtDateOfBirth.ClientID %>').value) == false) {
                document.getElementById('<%=txtDateOfBirth.ClientID %>').focus();
                return false;
            }
            if (isNaN(parseInt(document.getElementById('<%=txtage.ClientID%>').value)) && document.getElementById('<%=txtage.ClientID %>').value.length > 0) {
                alert("Please Enter Age in Numbers");
                document.getElementById("<%=txtage.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=txtage.ClientID %>').value.length > 0) {
                if (document.getElementById('<%=DDlage.ClientID %>').value == "0") {
                    alert("Please Select Age (years/months/days)");
                    document.getElementById("<%=DDlage.ClientID%>").focus();
                    return false;
                }
            }
            if (document.getElementById('<%=ddlGender.ClientID %>').value == "0") {
                alert("Please Select Gender");
                document.getElementById('<%=ddlGender.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=ddlIsChild.ClientID %>').value == "-1") {
                alert("Please Select If Patient Has Child");
                document.getElementById('<%=ddlIsChild.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtMobileNo.ClientID%>').value.length != 10) {
                alert("Please Enter 10 digit Mobile No");
                document.getElementById("<%=txtMobileNo.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=txtMobileNo.ClientID%>').value.length > 0) {
                if (!isNumeric(document.getElementById("<%=txtMobileNo.ClientID%>").value, "Mobile No")) {
                    return false;
                }
            }
            if (document.getElementById('<%=txtMail.ClientID%>').value.length > 0) {
                if (!echeck(document.getElementById("<%=txtMail.ClientID%>").value)) {
                    return false;
                }
            }
            if (document.getElementById('<%=txtFamilyHeadName.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtFamilyHeadName.ClientID%>").value, "Family Head Name")) {
                    return false;
                }
            }

            if (document.getElementById('<%=txtAddress.ClientID %>').value.length < 3) {
                alert("Please Enter the Address");
                document.getElementById('<%=txtAddress.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtAddress.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtAddress.ClientID%>").value, "Address")) {
                    return false;
                }
            }
            if (document.getElementById('<%=TxtVillage.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtVillage.ClientID%>").value, "Village")) {
                    return false;
                }
            }
            if (document.getElementById('<%=TxtCityTB.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtCityTB.ClientID%>").value, "Taluk")) {
                    return false;
                }
            }
            if (document.getElementById('<%=TxtDistrict.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtDistrict.ClientID%>").value, "District")) {
                    return false;
                }
            }
            if (document.getElementById('<%=TxtPostalCodeTB.ClientID%>').value.length != 6) {
                alert("Please Enter 6 digit Postal Code");
                document.getElementById("<%=TxtPostalCodeTB.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=TxtPostalCodeTB.ClientID%>').value.length > 0) {
                if (!isNumeric(document.getElementById("<%=TxtPostalCodeTB.ClientID%>").value, "Postal Code")) {
                    return false;
                }
            }
            if (document.getElementById('<%=TxtState.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtState.ClientID%>").value, "State")) {
                    return false;
                }
            }
            if (document.getElementById('<%=TxtCountryTB.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtCountryTB.ClientID%>").value, "Country")) {
                    return false;
                }
            }
            if (document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length > 0) {
                if (!isNumeric(document.getElementById("<%=txtAadharCardNo.ClientID%>").value, "Aadhar CardNo")) {
                    return false;
                }
                if (document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length != 12) {
                    alert("Please Enter 12 digit Aadhar CardNo");
                    document.getElementById("<%=txtAadharCardNo.ClientID%>").focus();
                    return false;
                }
            }

            if (document.getElementById('<%=DdlProvider.ClientID %>').value == "0") {
                alert("Please Select Payer");
                document.getElementById('<%=DdlProvider.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=DDLtpaZone.ClientID %>').value == "0") {
                alert("Please Select Zone");
                document.getElementById('<%=DDLtpaZone.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=lblFamilyCardType.ClientID %>').value == "Y") {
                if (document.getElementById('<%=ddlFamilyCardType.ClientID %>').value == "0") {
                    alert("Please Select Card Type");
                    document.getElementById('<%=ddlFamilyCardType.ClientID %>').focus();
                    return false;
                }
            }

            var dt = document.getElementById('<%=txtMeetingDate.ClientID %>');
            if (dt.value.length != 10) {
                alert("Please Enter Committee Meeting Date");
                dt.focus();
                return false;
            }

            if (dt.value.length > 0) {
                if (isDate1(dt.value) == false) {
                    dt.focus();
                    return false;
                }
            }

            if (document.getElementById('<%=ddlMeeting_HeldAt.ClientID %>').value == "Select") {
                alert("Please Select Committee Meeting Held At");
                document.getElementById('<%=ddlMeeting_HeldAt.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=ddlPackage.ClientID %>').value == "Select") {
                alert("Please Select Pacakge");
                document.getElementById('<%=ddlPackage.ClientID %>').focus();
                return false;
            }

            var TransplantType_VALIDATION = document.getElementById('<%=lblTransplantTypeFlag.ClientID %>').value;
            if (document.getElementById('<%=ddlTransplantType.ClientID %>').value == "Select" && TransplantType_VALIDATION == "Y") {
                alert("Please Select Transplant Type");
                document.getElementById('<%=ddlTransplantType.ClientID %>').focus();
                return false;
            }

            if (tpaRequest == "SUBMITTED") {
                var DONOR_VALIDATION = document.getElementById('<%=lblDONOR_VALIDATION.ClientID %>').value;
                if (document.getElementById('<%=ddlTransplantType.ClientID %>').value == "LIVE" && DONOR_VALIDATION == "Y") {
                    if (document.getElementById('<%=txtDonor_Name.ClientID %>').value.Length < 3) {
                        alert("Please Enter Donor Name");
                        return false;
                    }

                    if (document.getElementById('<%=txtDonor_DateOfBirth.ClientID %>').value.length < 10 && document.getElementById('<%=txtDonor_Age.ClientID %>').value.length < 1) {
                        alert("Please Enter Donor Date Of Birth(DD/MM/YYYY) Or Age(in number)");
                        document.getElementById('<%=txtDonor_DateOfBirth.ClientID %>').focus();
                        return false;
                    }
                    if (document.getElementById('<%=txtDonor_DateOfBirth.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtDonor_DateOfBirth.ClientID %>').value) == false) {
                        document.getElementById('<%=txtDonor_DateOfBirth.ClientID %>').focus();
                        return false;
                    }

                    if (document.getElementById('<%=txtDonor_Age.ClientID %>').value.Length > 0 && document.getElementById('<%=ddlDonor_Age.ClientID %>').value == "0") {
                        alert("Please Select Donor Age (years/months/days)");
                        return false;
                    }
                    if (document.getElementById('<%=ddlDonor_Gender.ClientID %>').value == "0") {
                        alert("Please Select Donor Gender");
                        document.getElementById('<%=ddlDonor_Gender.ClientID %>').focus();
                        return false;
                    }

                    var dtd = document.getElementById('<%=txtDonor_DateOfBirth.ClientID %>');
                    if (dtd.value.length > 0) {
                        if (isDate1(dtd.value) == false) {
                            dtd.focus();
                            return false;
                        }
                    }
                }

                var gridView = document.getElementById("<%=GVRecipient.ClientID %>");
                var recipientFlag = true;
                if (gridView != null) {
                    var rows = gridView.getElementsByTagName("tr")
                    for (var i = 1; i < rows.length; i++) {
                        var chkAvail = GetChildControl(rows[i], "checkAvailable");
                        if (chkAvail.checked == false) {
                            recipientFlag = false;
                            break;
                        }
                    }
                    if (recipientFlag == false) {
                        alert("Please Select All Recipient Investigation");
                        return false;
                    }
                }

                var gridView = document.getElementById('<%=GVRecipient.ClientID %>');
                var recipientFlag = true;
                if (gridView != null) {
                    var rows = gridView.getElementsByTagName("tr")
                    for (var i = 1; i < rows.length; i++) {
                        var txtR = GetChildControl(rows[i], "txtResult");
                        if (txtR.value === "") {
                            alert("Please Enter all Result/Lab Values");
                            return false;
                        }
                    }

                }

                if (document.getElementById('<%=ddlTransplantType.ClientID %>').value == "LIVE") {
                    var gridView = document.getElementById("<%=GVDonor.ClientID %>");
                    var donorFlag = true;
                    if (gridView != null) {
                        var rows = gridView.getElementsByTagName("tr")
                        for (var i = 1; i < rows.length; i++) {
                            var chkAvail = GetChildControl(rows[i], "checkAvailable");
                            if (chkAvail.checked == false) {
                                donorFlag = false;
                                break;
                            }
                        }
                        if (donorFlag == false) {
                            alert("Please Select All Donor Investigation");
                            return false;
                        }
                    }
                }
            }

            if (document.getElementById('<%=txtDonor_Name.ClientID%>')) {
                if (document.getElementById('<%=txtDonor_Name.ClientID%>').value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtDonor_Name.ClientID%>").value, " Donor Name")) {
                        return false;
                    }
                }
            }

            if (document.getElementById('<%=txtDonor_FatherName.ClientID%>')) {
                if (document.getElementById('<%=txtDonor_FatherName.ClientID%>').value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtDonor_FatherName.ClientID%>").value, " Donor Father Name")) {
                        return false;
                    }
                }
            }

            var gridView = document.getElementById("<%=GVRecipient.ClientID %>");
            if (gridView != null) {
                var rows = gridView.getElementsByTagName("tr")
                for (var i = 1; i < rows.length; i++) {
                    var txtR = GetChildControl(rows[i], "txtResult");
                    if (txtR.value.length > 0) {
                        if (!chkSpecialCharsByCntrl(txtR.value, "Result" + i + " in Recipient Investigation Details")) {
                            return false;
                        }
                    }
                    var txtRe = GetChildControl(rows[i], "txtRemarks");
                    if (txtRe.value.length > 0) {
                        if (!chkSpecialCharsByCntrl(txtRe.value, "Remarks" + i + " in Recipient Investigation Details")) {
                            return false;
                        }
                    }
                }
            }

            var gridView = document.getElementById("<%=GVDonor.ClientID %>");
            if (gridView != null) {
                var rows = gridView.getElementsByTagName("tr")
                for (var i = 1; i < rows.length; i++) {
                    var txtR = GetChildControl(rows[i], "txtResult");
                    if (txtR.value.length > 0) {
                        if (!chkSpecialCharsByCntrl(txtR.value, "Result" + i + " in Donor Investigation Details")) {
                            return false;
                        }
                    }
                    var txtRe = GetChildControl(rows[i], "txtRemarks");
                    if (txtRe.value.length > 0) {
                        if (!chkSpecialCharsByCntrl(txtRe.value, "Remarks" + i + " in Donor Investigation Details")) {
                            return false;
                        }
                    }
                }
            }

            var spRemarks = new Array("<%=txtUploadFilesRemarks1.ClientID%>", "<%=txtUploadFilesRemarks2.ClientID%>", "<%=txtUploadFilesRemarks3.ClientID%>", "<%=txtUploadFilesRemarks4.ClientID%>", "<%=txtUploadFilesRemarks5.ClientID%>", "<%=txtDmoRemarks.ClientID%>");
            var spRemarksText = new Array("Upload Remarks 1", "Upload Remarks 2", "Upload Remarks 3", "Upload Remarks 4", "Upload Remarks 5", "Remarks");
            for (var i = 0; i < 6; i++) {
                if (document.getElementById(spRemarks[i])) {
                    if (document.getElementById(spRemarks[i]) && document.getElementById(spRemarks[i]).value.length > 0) {
                        if (!chkSpecialCharsByCntrl(document.getElementById(spRemarks[i]).value, spRemarksText[i])) {
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        function OnClientSelectedIndexChangedFun() {
            var skillsSelect = document.getElementById("ddlPackage");
            var selectedText = skillsSelect.options[skillsSelect.selectedIndex].text;
            selectedText = selectedText.replaceAll(" ", "");
            //alert(selectedText);
            if (selectedText == "CMU0408:AUDITORYBRAINSTEMIMPLANT<6YEARS" || selectedText == "CMU0407:COCHLEARIMPLANTSURGERY<6YEARS") {
                document.getElementById("hidethis").style.display = '';
            }
            else {
                document.getElementById("hidethis").style.display = 'none';
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">
            <div class="modal-fullscreen">
                <div class="d-flex justify-content-center align-items-center vh-100">
                    <div class="container-wrapper ">
                        <div class="body">
                            <span style="color: white;">Saving...</span>
                            <br />
                            <img src="../imagesNew/ajax2.gif" height="25" width="25" alt="" />
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlLoad" runat="server" Style="display: none;">
            <div class="modal-fullscreen">
                <div class="d-flex justify-content-center align-items-center vh-100">
                    <div class="container-wrapper ">
                        <div class="body">
                            <span style="color: white;">Loading...</span>
                            <br />
                            <img src="../imagesNew/ajax2.gif" height="25" width="25" alt="" />
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel5">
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
        <div id="modalOverlay" class="modal-overlay"></div>
        <div style="width: 100%; text-align: center; visibility: hidden;">
            <img alt="" src="../imagesNew/activity.gif" id="hconlogo1" />
        </div>
        <div class="form-header" id="myHeader">
            <h6>Patient/Member Information</h6>
        </div>        
        <div class="container-fluid" style="min-height: 400px;">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1"><asp:Label id="pageTitle" runat="server">MSHCS : HighEnd</asp:Label></a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row" id="TR_RefNo" runat="server" visible="false">
                                <div class="col-sm-6 text-left">
                                    <asp:HyperLink ID="HyperLinkHOME" runat="server" CssClass="btn-link small" Text="HOME" NavigateUrl="~/HighEnd/HighEndInbox.aspx"></asp:HyperLink>
                                    <asp:Label CssClass="form-label small" ID="Label11" runat="server">Ref ID:</asp:Label>
                                    <asp:HyperLink ID="HyperLinkRefNo" runat="server" CssClass="btn-link small"></asp:HyperLink>
                                    &nbsp;
                    <asp:Label CssClass="form-label small" ID="LblLockedBy" runat="server" Width="48%" ForeColor="red"></asp:Label>
                                </div>
                                <div class="col-sm-6 text-end">
                                    <asp:HyperLink ID="HyperLinkApproverSlip" Target="_blank" runat="server" CssClass="btn-link small" Text="Approver Slip" Visible="false"></asp:HyperLink>
                                    &nbsp;<asp:HyperLink ID="HyperLinkPatientLetter" Target="_blank" runat="server" CssClass="btn-link small" Text="Patient Letter" Visible="false"></asp:HyperLink>
                                </div>

                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="gridView" OnRowDataBound="HistoryGridView_RowDataBound"
                                        AutoGenerateColumns="False">
                                        <Columns>
                                            <asp:HyperLinkField DataTextField="HISTORYID" DataNavigateUrlFields="HISTORYID,REFNO"
                                                DataNavigateUrlFormatString="HighEndReq.aspx?refno={1}&amp;historyid={0}" HeaderText="History Id" />
                                            <asp:BoundField DataField="TPA_REQUEST" HeaderText="Requset" />
                                            <asp:BoundField DataField="TPA_RESPONSE" HeaderText="Response" />
                                            <asp:BoundField DataField="SUBMITTED_BY" HeaderText="Submitted By" />
                                            <asp:BoundField DataField="SUBMITTED_DATE1" HeaderText="Submitted On" />
                                            <asp:BoundField DataField="VALIDATOR_BY" HeaderText="Validated By" />
                                            <asp:BoundField DataField="VALIDATOR_DATE1" HeaderText="Validated Date" />
                                            <asp:BoundField DataField="PROCESSED_BY" HeaderText="Processed By" />
                                            <asp:BoundField DataField="PROCESSED_DATE1" HeaderText="Processed Date" />
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 form-label small">
                                    <asp:Label CssClass="form-label small" ID="Label2" runat="server">URN No<sup>*</sup></asp:Label>
                                    <asp:UpdatePanel ID="UpdatePanel6" UpdateMode="Conditional" runat="server">
                                        <ContentTemplate>
                                            <div class="input-group-row">
                                                <asp:TextBox CssClass="form-control small" ID="TxtTPAID" runat="server" MaxLength="22" AutoPostBack="true" OnTextChanged="TxtTPAID_TextChanged" />
                                                <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/clicky-hover.gif" ImageAlign="Bottom" OnClick="btnSrchCardNo_Click" />
                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="txtFamilyCardNo" />
                                            <asp:AsyncPostBackTrigger ControlID="btnSrchCardNo" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel6">
                                        <Animations>
        <OnUpdating>
        <Parallel duration="0"> 
        <ScriptAction Script="onLoading();" /> 
        </Parallel>
        </OnUpdating>
        <OnUpdated>
        <Parallel duration="0">
        <ScriptAction Script="onLoaded();" /> 
        </Parallel> 
        </OnUpdated>
                                        </Animations>
                                    </ajaxToolkit:UpdatePanelAnimationExtender>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    <asp:Label CssClass="form-label small" ID="Label3" runat="server">Ration Card No./Family Card No.<sup>*</sup></asp:Label>
                                    <asp:UpdatePanel ID="UpdatePanel7" UpdateMode="Conditional" runat="server">
                                        <ContentTemplate>
                                            <div class="input-group-row">
                                                <asp:TextBox CssClass="form-control small" ID="txtFamilyCardNo" runat="server" Style="width: 85%;" MaxLength="50" AutoPostBack="true" OnTextChanged="txtFamilyCardNo_TextChanged" />
                                                <asp:ImageButton ID="btnSrchCardNo" runat="server" ImageUrl="~/images/clicky-hover.gif" ImageAlign="Bottom" OnClick="btnSrchCardNo_Click1" />
                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="TxtTPAID" />
                                            <asp:AsyncPostBackTrigger ControlID="ImageButton1" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender3" runat="server" TargetControlID="UpdatePanel7">
                                        <Animations>
        <OnUpdating>
        <Parallel duration="0"> 
        <ScriptAction Script="onLoading();" /> 
        </Parallel>
        </OnUpdating>
        <OnUpdated>
        <Parallel duration="0">
        <ScriptAction Script="onLoaded();" /> 
        </Parallel> 
        </OnUpdated>
                                        </Animations>
                                    </ajaxToolkit:UpdatePanelAnimationExtender>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    <asp:Label CssClass="form-label small" ID="lblDependents" runat="server" Visible="false">Patient Name<sup>*</sup></asp:Label>
                                    <asp:UpdatePanel ID="UpdatePanel8" UpdateMode="Conditional" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlDependents" runat="server" Font-Names="LT-ET-Ramya" Font-Size="Large" Visible="false" AutoPostBack="true" OnSelectedIndexChanged="ddlDependents_SelectedIndexChanged"></asp:DropDownList>
                                            <asp:Label CssClass="form-label small" ID="lblTamilName" runat="server" Font-Names="LT-ET-Ramya" Font-Size="Large" Visible="false"></asp:Label></div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="TxtTPAID" />
                                            <asp:AsyncPostBackTrigger ControlID="ImageButton1" />
                                            <asp:AsyncPostBackTrigger ControlID="txtFamilyCardNo" />
                                            <asp:AsyncPostBackTrigger ControlID="btnSrchCardNo" />
                                        </Triggers>
                                    </asp:UpdatePanel>

                                    <%--    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender4" runat="server" TargetControlID="UpdatePanel8">
        <Animations>
        <OnUpdating>
        <Parallel duration="0"> 
        <ScriptAction Script="onLoading();" /> 
        </Parallel>
        </OnUpdating>
        <OnUpdated>
        <Parallel duration="0">
        <ScriptAction Script="onLoaded();" /> 
        </Parallel> 
        </OnUpdated>
        </Animations>
      </ajaxToolkit:UpdatePanelAnimationExtender> --%>
                                    <div class="col-sm-3 form-label small">
                                        Aadhar Card No ( <font color="red">Optional </font>)
                                    <asp:TextBox CssClass="form-control small" ID="txtAadharCardNo" runat="server" MaxLength="12" TextMode="Password" ReadOnly onfocus="this.removeAttribute('readonly');"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:UpdatePanel ID="UpdatePanel4" UpdateMode="Conditional" runat="server">
                                            <ContentTemplate>
                                                <table width="100%" style="text-align: left;" class="content">
                                                    <div class="row">
                                                        <div class="col-sm-3 form-label small">
                                                            Patient Name<sup>*</sup>
                                                            <asp:TextBox CssClass="form-control small" ID="txtPatientName" runat="server" MaxLength="100" />
                                                        </div>
                                                        <div class="col-sm-3 form-label small">
                                                            Patient Father Name
                                                            <asp:TextBox CssClass="form-control small" ID="txtFatherName" runat="server" MaxLength="100" />
                                                        </div>
                                                        <div class="col-sm-3 form-label small">
                                                            Relationship with Family Head
                                                            <asp:DropDownList CssClass="form-select small" ID="ddlRelationWithHead" runat="server" />
                                                        </div>
                                                        <div class="col-sm-3 form-label small">
                                                            Patient Community
                                                            <asp:DropDownList CssClass="form-select small" ID="ddlmastercast" runat="server"></asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-sm-3 form-label small">
                                                            Date of Birth<sup>*</sup>
                                                            <div class="input-group-row">
                                                            <input class="form-control small" id="txtDateOfBirth" runat="server" type="text" enableviewstate="true" maxlength="10" />
                                                                <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtDateOfBirth.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                            <img alt="" src="../images/calendar.jpg" /></a>
                                    </div>
                                    <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff; margin-top: -110px;"></div>
                                                        </div>
                                                        <div class="col-sm-2 form-label small">
                                                            Age<sup>*</sup>
                                                            <div class="input-group-row">
                                                                <input class="form-control small" id="txtage" type="text" runat="server" maxlength="2" />
                                                                <asp:DropDownList CssClass="form-select small" ID="DDlage" runat="server">
                                                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                                                    <asp:ListItem Value="01">Years</asp:ListItem>
                                                                    <asp:ListItem Value="02">Months</asp:ListItem>
                                                                    <asp:ListItem Value="03">Days</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>
                                                        <div class="col-sm-1 form-label small">
                                                            Gender <sup>*</sup>
                                                            <asp:DropDownList CssClass="form-select small" ID="ddlGender" runat="server">
                                                                <asp:ListItem Value="0">Select</asp:ListItem>
                                                                <asp:ListItem Value="M">Male</asp:ListItem>
                                                                <asp:ListItem Value="F">Female</asp:ListItem>
                                                                <asp:ListItem Value="T">Transgender</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                        <div class="col-sm-3 form-label small">
                                                            Marital Status
                                                            <asp:DropDownList CssClass="form-select small" ID="ddlMaritalStatus" runat="server"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-sm-3 form-label small">
                                                            If Patient Has Child<sup>*</sup>
                                                            <asp:DropDownList CssClass="form-select small" ID="ddlIsChild" runat="server">
                                                                <asp:ListItem Text="Select" Value="-1" Selected="True"></asp:ListItem>
                                                                <asp:ListItem Text="No" Value="0"></asp:ListItem>
                                                                <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-sm-3 form-label small">
                                                            Mobile No.<sup>*</sup>
                                                            <input class="form-control small" id="txtMobileNo" type="text" runat="server" maxlength="10" />
                                                        </div>
                                                        <div class="col-sm-3 form-label small">
                                                            E-Mail
                                                            <input class="form-control small" id="txtMail" runat="server" type="text" maxlength="100" />
                                                        </div>
                                                    </div>
                                                </table>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlDependents" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender5" runat="server" TargetControlID="UpdatePanel4">
                                            <Animations>
        <OnUpdating>
        <Parallel duration="0"> 
        <ScriptAction Script="onLoading();" /> 
        </Parallel>
        </OnUpdating>
        <OnUpdated>
        <Parallel duration="0">
        <ScriptAction Script="onLoaded();" /> 
        </Parallel> 
        </OnUpdated>
                                            </Animations>
                                        </ajaxToolkit:UpdatePanelAnimationExtender>
                                    </div>
                                </div>


                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" runat="server">
                                            <ContentTemplate>
                                                <div class="row">
                                                    <div class="col-sm-3 form-label small">
                                                        Enrolled Type
                                                            <input class="form-control small" id="txtEnrolmentTypeDesc" type="text" runat="server" maxlength="100" readonly="true" style="width: 98%" disabled="disabled" />
                                                        <input class="form-control small" id="hidEnrolmentType" type="hidden" runat="server" value="0" />
                                                    </div>
                                                    <div class="col-sm-3 form-label small">
                                                        Family Head Name
                                                            <input class="form-control small" id="txtFamilyHeadName" type="text" runat="server" maxlength="100" />
                                                    </div>
                                                    <div class="col-sm-3 form-label small">
                                                        <asp:Label CssClass="form-label small" ID="lblAddress" runat="server">Address<sup>*</sup></asp:Label>
                                                        <textarea class="form-control small" id="txtAddress" runat="server" rows="2" cols="2"></textarea>
                                                    </div>
                                                    <div class="col-sm-3 form-label small">
                                                        <asp:Label CssClass="form-label small" ID="lblAddressLocal" runat="server" Visible="false">Address(Local)</asp:Label>
                                                        <textarea class="form-control small" id="txtAddressLocal" runat="server" rows="2" cols="2" style="font-family: LT-ET-Ramya; width: 98%;" visible="false"></textarea>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-sm-6">
                                                        <div id="TR_Village_lable" class="row" runat="server" visible="false">
                                                            <div class="col-sm-6 form-label">
                                                                Patient Village
                                                                        <asp:TextBox CssClass="form-control small" ID="TxtVillage" runat="server" MaxLength="50"></asp:TextBox>
                                                                <ajaxToolkit:AutoCompleteExtender ID="ACEVillage" BehaviorID="ACBVillage" runat="server" MinimumPrefixLength="3" ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx" TargetControlID="TxtVillage" OnClientItemSelected="VillageAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TBEVillage" runat="server" TargetControlID="TxtVillage" WatermarkText="Enter Village Name" WatermarkCssClass="form-control small" />
                                                                <asp:Label CssClass="form-label small" ID="lblVillageLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                                                            </div>
                                                            <div class="col-sm-6 form-label small">
                                                                Patient City/Taluk
                                                                        <asp:TextBox CssClass="form-control small" ID="TxtCityTB" runat="server" MaxLength="20"></asp:TextBox>
                                                                <ajaxToolkit:AutoCompleteExtender ID="ACBTaluk" BehaviorID="ACBTaluk" UseContextKey="true" runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx" TargetControlID="TxtCityTB" OnClientItemSelected="TalukAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk" runat="server" TargetControlID="TxtCityTB" WatermarkText="Enter Taluk Name" WatermarkCssClass="form-control small" />
                                                                <asp:Label CssClass="form-label small" ID="lblTalukLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-sm-6">
                                                        <div class="row">
                                                            <div class="col-sm-6 form-label small">
                                                                Patient District
                                                            <asp:TextBox CssClass="form-control small" ID="TxtDistrict" runat="server" MaxLength="50"></asp:TextBox>
                                                                <ajaxToolkit:AutoCompleteExtender ID="ACEDistrict" BehaviorID="ACBDistrict" runat="server" UseContextKey="true" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx" TargetControlID="TxtDistrict" OnClientItemSelected="DistrictAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict" runat="server" TargetControlID="TxtDistrict" WatermarkText="Enter Patient District" WatermarkCssClass="form-control small" />
                                                                <asp:Label CssClass="form-label small" ID="lblDistrictLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                                                            </div>
                                                            <div class="col-sm-6 form-label small">
                                                                Postal Code<sup>*</sup>
                                                                <asp:TextBox CssClass="form-control small" ID="TxtPostalCodeTB" runat="server" MaxLength="6"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-sm-3 form-label small">
                                                        State
                                                            <asp:TextBox CssClass="form-control small" ID="TxtState" runat="server" MaxLength="50"></asp:TextBox>
                                                    </div>
                                                    <div class="col-sm-3 form-label small">
                                                        Country
                                                            <asp:TextBox CssClass="form-control small" ID="TxtCountryTB" runat="server" MaxLength="20"></asp:TextBox>
                                                    </div>
                                                </div>

                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="TxtTPAID" />
                                                <asp:AsyncPostBackTrigger ControlID="ImageButton1" />
                                                <asp:AsyncPostBackTrigger ControlID="txtFamilyCardNo" />
                                                <asp:AsyncPostBackTrigger ControlID="btnSrchCardNo" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                                <br />
                                <div class="row" style="width: 100%">
                                    <div class="col-sm-12 card-header"><a>Provider/Payer Information</a></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3 form-label small">
                                        Payer<sup>*</sup>
                                        <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList CssClass="form-select small" ID="DdlProvider" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="txtMeetingDate" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender7" runat="server" TargetControlID="UpdatePanel1">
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
                                    </div>
                                    <div class="col-sm-3 form-label small">
                                        Hospital<sup>*</sup>
                                        <asp:TextBox CssClass="form-control small" ID="TxtHospital" runat="server"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="TxtHospital" WatermarkText="Enter Hospital Name" WatermarkCssClass="form-control small" />
                                        <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="ACBHosp" runat="server" MinimumPrefixLength="3" UseContextKey="true" ServiceMethod="GetAffiliatedHospital" ServicePath="../hConnect/HospAff.asmx" OnClientItemSelected="HospcodeSelected" TargetControlID="TxtHospital"></ajaxToolkit:AutoCompleteExtender>
                                        <input class="form-control small" type="hidden" runat="server" id="HidHospcode" />
                                    </div>
                                    <div class="col-sm-3 form-label small">
                                        Payer Zone / Patient District<sup>*</sup>
                                        <asp:UpdatePanel ID="UpdatePanel13" UpdateMode="Conditional" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList CssClass="form-select small" ID="DDLtpaZone" runat="server"></asp:DropDownList>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="col-sm-3" id="TR_card" runat="server">
                                        <asp:UpdatePanel ID="UpdatePanel12" UpdateMode="Conditional" runat="server">
                                            <ContentTemplate>
                                                <div class="row">
                                                    <div class="col-sm-7 form-label small">
                                                        <asp:Label CssClass="form-label small" ID="Label1" runat="server">Card Type<sup>*</sup></asp:Label>
                                                        <asp:DropDownList CssClass="form-select small" ID="ddlFamilyCardType" runat="server"></asp:DropDownList>
                                                        <asp:HiddenField ID="lblFamilyCardType" runat="server" />
                                                    </div>
                                                    <div class="col-sm-5" id="TR_family" runat="server">
                                                        <asp:Label CssClass="form-label small" ID="lblFamilyType" runat="server" Visible="false">Family Type</asp:Label>
                                                        <asp:DropDownList CssClass="form-select small" ID="ddlFamilyType" runat="server" Visible="false"></asp:DropDownList>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                                            </Triggers>
                                        </asp:UpdatePanel>

                                    </div>
                                </div>
                                <br />
                                <div class="row" style="width: 100%">
                                    <div class="col-sm-12 card-header"><a>Package Information</a></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3 form-label small">
                                        Committee Meeting Date
                                        <asp:TextBox CssClass="form-control small" ID="txtMeetingDate" runat="server" MaxLength="10" AutoPostBack="true" OnTextChanged="txtMeetingDate_TextChanged" />
                                    </div>
                                    <div class="col-sm-3 form-label small">
                                        Committee Meeting Held At
                                        <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList CssClass="form-select small" ID="ddlMeeting_HeldAt" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlMeeting_HeldAt_SelectedIndexChanged" EnableViewState="true"></asp:DropDownList>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="txtMeetingDate" />
                                                <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender4" runat="server" TargetControlID="UpdatePanel2">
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
                                    </div>
                                    <div class="col-sm-3 form-label small">
                                        Package Name
                                        <asp:UpdatePanel ID="UpdatePanel9" UpdateMode="Conditional" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList CssClass="form-select small" ID="ddlPackage" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPackage_SelectedIndexChanged" OnClientSelectedIndexChanged="OnClientSelectedIndexChangedFun()" EnableViewState="true"></asp:DropDownList>
                                                <asp:HiddenField ID="lblDONOR_VALIDATION" runat="server" />
                                                <asp:HiddenField ID="lblBMT_SETTING" runat="server" />
                                                <asp:HiddenField ID="lblSTAGE_SETTING" runat="server" />
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlMeeting_HeldAt" />
                                                <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                                                <asp:AsyncPostBackTrigger ControlID="txtMeetingDate" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender8" runat="server" TargetControlID="UpdatePanel2">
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
                                    </div>
                                </div>
                                <div class="row" id="hidethis" style="display: none;" runat="server">
                                    <div class="col-sm-9 form-label small">
                                        File
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="fupUploadFiles6" runat="server" Visible="true" CssClass="form-control small" Width="35%" />
                                            <span id="spnfile1" runat="server" visible="true" style="color: red; font-weight: bold; width: 35%;">Must Upload Age Proof File<sup>*</sup> </span>
                                            <asp:LinkButton ID="LBFile6" runat="server" Visible="true" OnClick="LbDocumentDownload_Click" Width="30%"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-3" id="Td1" runat="server">
                                        <asp:Label CssClass="form-label small" ID="lblRem1" class="contentbold" runat="server" Visible="true" Text="Remarks"></asp:Label>
                                        <asp:TextBox CssClass="form-control small" ID="txtUploadFilesRemarks6" runat="server" Visible="true" Width="80%" MaxLength="400"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:UpdatePanel ID="UpdatePanel_Investigation" UpdateMode="Conditional" runat="server">
                                            <ContentTemplate>
                                                <div class="row">
                                                    <div class="col-sm-3 form-label small">
                                                        Package Rate 
                                                            <asp:Label CssClass="form-label-value small" ID="lblPackageRate" runat="server" Text="0"></asp:Label>
                                                    </div>
                                                    <div class="col-sm-3 form-label small">
                                                        Type of Transplant
                                        <asp:HiddenField ID="lblTransplantTypeFlag" runat="server" />
                                                        <asp:Label CssClass="form-label-value small" ID="lblTransplantType" runat="server" Text="*" ForeColor="Red" Visible="false" />
                                                        <asp:DropDownList CssClass="form-select small" ID="ddlTransplantType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTransplantType_SelectedIndexChanged">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="row" id="TR_BMT" runat="server">
                                                    <div class="col-sm-3 form-label small">
                                                        Transplantation Type
                                                        <asp:DropDownList CssClass="form-select small" ID="ddlBMT" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlBMT_SelectedIndexChanged">
                                                            <asp:ListItem Text="Select" Value="-1" Selected="True"></asp:ListItem>
                                                            <asp:ListItem Text="BMT – Autologous" Value="HDAN"></asp:ListItem>
                                                            <asp:ListItem Text="BMT – Allogenic" Value="HDAL"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-sm-3 form-label small">
                                                        Transplantation Sub Type
                                                        <asp:UpdatePanel ID="UpdatePanel18" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:DropDownList CssClass="form-select small" ID="ddlBMT_SubType" runat="server">
                                                                    <asp:ListItem Text="Select" Value="-1" Selected="True"></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </ContentTemplate>
                                                            <Triggers>
                                                                <asp:AsyncPostBackTrigger ControlID="ddlBMT" />
                                                            </Triggers>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-sm-12" id="tdnotes" runat="server" visible="false">
                                                        <span class="form-label small">NOTE:</span>
                                                        <div style="background: white; color: #fff; padding: 1px 5px; color: red; }">
                                                            <p class="form-label small">
                                                                1. Result/Lab Values are made mandatory. Fill in the details for Submitting the case.
                                                            </p>
                                                            <p class="form-label small">
                                                                2. The New Draft/Submission of the Highend case will be closed by 6PM before the day of the committee meeting.
                                                            </p>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row" id="tr_Consultant" runat="server" visible="true">
                                                    <div class="col-sm-12">
                                                        <table width="100%">
                                                            <div class="row" style="width: 100%">
                                                                <div class="col-sm-3 card-header" colspan="4">Consultant Information</div>
                                                            </div>

                                                            <div class="row" style="width: 100%;">
                                                                <div class="col-sm-3" class="contentbold">Consultant Doctor 1<sup>*</sup></div>
                                                                <div class="col-sm-3 form-label small">
                                                                    <asp:DropDownList CssClass="form-select small" ID="ddlConsultant1" runat="server" MaxLength="500" Enabled="false"></asp:DropDownList>
                                                                </div>
                                                                <div class="col-sm-3" class="contentbold">Consultant Doctor 2</div>
                                                                <div class="col-sm-3 form-label small">
                                                                    <asp:DropDownList CssClass="form-select small" ID="ddlConsultant2" runat="server" MaxLength="500" Enabled="false"></asp:DropDownList>
                                                                </div>
                                                            </div>

                                                            <div class="row">
                                                                <div class="col-sm-3" class="contentbold">Consultant Doctor 3<sup>*</sup></div>
                                                                <div class="col-sm-3 form-label small">
                                                                    <asp:DropDownList CssClass="form-select small" ID="ddlConsultant3" runat="server" MaxLength="500" Enabled="false"></asp:DropDownList>
                                                                </div>
                                                                <div class="col-sm-3" class="contentbold">Consultant Doctor 4</div>
                                                                <div class="col-sm-3 form-label small">
                                                                    <asp:DropDownList CssClass="form-select small" ID="ddlConsultant4" runat="server" MaxLength="500" Enabled="false"></asp:DropDownList>
                                                                </div>
                                                            </div>

                                                            <div class="row">
                                                                <div class="col-sm-3" class="contentbold">Consultant Doctor 5</div>
                                                                <div class="col-sm-3 form-label small">
                                                                    <asp:DropDownList CssClass="form-select small" ID="ddlConsultant5" runat="server" MaxLength="500" Enabled="false"></asp:DropDownList>
                                                                </div>
                                                                <div class="col-sm-3" class="contentbold">Consultant Doctor 6</div>
                                                                <div class="col-sm-3 form-label small">
                                                                    <asp:DropDownList CssClass="form-select small" ID="ddlConsultant6" runat="server" MaxLength="500" Enabled="false"></asp:DropDownList>
                                                                </div>
                                                            </div>
                                                        </table>
                                                    </div>
                                                </div>
                                                <div class="row" id="tr_donor" runat="server" visible="false">
                                                    <div class="col-sm-12">
                                                        <table width="100%">
                                                            <div class="row" style="width: 100%">
                                                                <div class="col-sm-3 card-header" colspan="4">Donor Information</div>
                                                            </div>

                                                            <div class="row">
                                                                <div class="col-sm-3 form-label small">Donor Name<asp:Label CssClass="form-label small" ID="lblDonor_Name" runat="server" Text="*" ForeColor="Red" Visible="false" /></div>
                                                                <div class="col-sm-3 form-label small">
                                                                    <asp:TextBox CssClass="form-control small" ID="txtDonor_Name" runat="server" />
                                                                </div>
                                                                <div class="col-sm-3 form-label small">Relationship</div>
                                                                <div class="col-sm-3 form-label small">
                                                                    <asp:DropDownList CssClass="form-select small" ID="ddlDonor_Relationship" runat="server" />
                                                                </div>
                                                            </div>

                                                            <div class="row">
                                                                <div class="col-sm-3 form-label small">Donor Father's Name</div>
                                                                <div class="col-sm-3 form-label small">
                                                                    <asp:TextBox CssClass="form-control small" ID="txtDonor_FatherName" runat="server" />
                                                                </div>
                                                                <div class="col-sm-3 form-label small"></div>
                                                                <div class="col-sm-3 form-label small"></div>
                                                            </div>

                                                            <div class="row">
                                                                <div class="col-sm-3 form-label small">
                                                                    Donor Date of Birth
                                                    <asp:Label CssClass="form-label small" ID="lblDonor_dob" runat="server" Text="*" ForeColor="Red" Visible="false" />or
                                                                </div>
                                                                <div class="col-sm-3 form-label small">
                                                                    <input class="form-control small" id="txtDonor_DateOfBirth" runat="server" type="text" enableviewstate="true" maxlength="10" />
                                                                    <a id="anchor2x" onclick="cal1d.select(document.getElementById('<%=txtDonor_DateOfBirth.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                                                        <img alt="" src="../images/calendar.jpg" /></a>
                                                                    <div id="testdiv1_donor" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()' />
                                                                </div>
                                                                <div class="col-sm-3 form-label small">Donor Age<asp:Label CssClass="form-label small" ID="lblDonor_Age" runat="server" Text="*" ForeColor="Red" Visible="false" /></div>
                                                                <div class="col-sm-3 form-label small">
                                                                    <input class="form-control small" id="txtDonor_Age" type="text" runat="server" maxlength="2" style="width: 31px" />
                                                                    <asp:DropDownList CssClass="form-select small" ID="ddlDonor_Age" runat="server" Width="65px">
                                                                        <asp:ListItem Value="0">Select</asp:ListItem>
                                                                        <asp:ListItem Value="01">Years</asp:ListItem>
                                                                        <asp:ListItem Value="02">Months</asp:ListItem>
                                                                        <asp:ListItem Value="03">Days</asp:ListItem>
                                                                    </asp:DropDownList>
                                                                    &nbsp; Gender
                                                    <asp:Label CssClass="form-label small" ID="lblDonor_Gender" runat="server" Text="*" ForeColor="Red" Visible="false" />
                                                                    <asp:DropDownList CssClass="form-select small" ID="ddlDonor_Gender" runat="server">
                                                                        <asp:ListItem Value="0">Select</asp:ListItem>
                                                                        <asp:ListItem Value="M">Male</asp:ListItem>
                                                                        <asp:ListItem Value="F">Female</asp:ListItem>
                                                                        <asp:ListItem Value="T">Transgender</asp:ListItem>
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </div>
                                                        </table>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-sm-12" id="td_grid_recipient_header" runat="server" visible="false">Recipient Investigation Details</div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-sm-12">
                                                        <asp:GridView CssClass="gridView" ID="GVRecipient" runat="server" Width="100%" AutoGenerateColumns="False" EnableViewState="true" EmptyDataText="no data" OnRowCreated="GVRecipient_RowCreated"
                                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="PROCEDURE_DESCRIPTION,TESTNAME,INVESTIGATION_ID" OnRowDataBound="GV_RowDataBound">
                                                            <Columns>
                                                                <asp:BoundField DataField="TESTNAME" HeaderText="Test Name" ItemStyle-Width="30%" />

                                                                <asp:TemplateField HeaderText="Available" ItemStyle-Width="10%">
                                                                    <ItemTemplate>
                                                                        <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Test Date" ItemStyle-Width="15%">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox CssClass="form-control small" ID="txtdate" runat="server" Text='<%# Eval("TESTDATE1") %>' MaxLength="10"></asp:TextBox>
                                                                        <a id="a_testdate" runat="server">
                                                                            <img alt="" src="../images/calendar.jpg" /></a>
                                                                        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Result/Lab Values to be entered *" ItemStyle-Width="15%">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox CssClass="form-control small" ID="txtResult" runat="server" Text='<%# Eval("RESULT") %>' Rows="5"
                                                                            TextMode="MultiLine"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox CssClass="form-control small" ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>' Rows="5"
                                                                            TextMode="MultiLine"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Document" ItemStyle-Width="15%">
                                                                    <ItemTemplate>
                                                                        <asp:FileUpload ID="fbDocument1" runat="server"></asp:FileUpload>
                                                                        <asp:LinkButton ID="lblDocument1" runat="server" MaxLength="100" Text='<%# Eval("DOCUMENT1") %>' OnClick="LbDocumentDownload_Click" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                            </Columns>
                                                            <HeaderStyle CssClass="form-label small" />
                                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-sm-12" id="td_grid_donor_header" runat="server" visible="false">Donor Investigation Details</div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-sm-12" runat="server">
                                                        <asp:GridView CssClass="content" ID="GVDonor" runat="server" Width="100%" AutoGenerateColumns="False" EnableViewState="true" OnRowCreated="GVRecipient_RowCreated"
                                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="PROCEDURE_DESCRIPTION,TESTNAME,INVESTIGATION_ID" OnRowDataBound="GV_RowDataBound">
                                                            <Columns>
                                                                <asp:BoundField DataField="TESTNAME" HeaderText="Test Name" ItemStyle-Width="30%" />

                                                                <asp:TemplateField HeaderText="Available" ItemStyle-Width="10%">
                                                                    <ItemTemplate>
                                                                        <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Test Date" ItemStyle-Width="15%">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox CssClass="form-control small" ID="txtdate" runat="server" Text='<%# Eval("TESTDATE1") %>' MaxLength="10"></asp:TextBox>
                                                                        <a id="a_testdate" runat="server">
                                                                            <img alt="" src="../images/calendar.jpg" /></a>
                                                                        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Result/Lab Values to be entered *" ItemStyle-Width="15%">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox CssClass="form-control small" ID="txtResult" runat="server" Text='<%# Eval("RESULT") %>' Rows="5"
                                                                            TextMode="MultiLine"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox CssClass="form-control small" ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>' Rows="5"
                                                                            TextMode="MultiLine"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Document" ItemStyle-Width="15%">
                                                                    <ItemTemplate>
                                                                        <asp:FileUpload ID="fbDocument1" runat="server"></asp:FileUpload>
                                                                        <asp:LinkButton ID="lblDocument1" runat="server" MaxLength="100" Text='<%# Eval("DOCUMENT1") %>' OnClick="LbDocumentDownload_Click" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                            </Columns>
                                                            <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                                            <AlternatingRowStyle BackColor="GhostWhite" />
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlPackage" />
                                                <asp:AsyncPostBackTrigger ControlID="ddlMeeting_HeldAt" />
                                                <asp:AsyncPostBackTrigger ControlID="txtMeetingDate" />
                                                <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                                                <%--  <asp:PostBackTrigger ControlID="btnSubmit" />
			<asp:PostBackTrigger ControlID="btnDraftSave" />  --%>
                                                <%-- <asp:AsyncPostBackTrigger ControlID="ddlMeeting_HeldAt"  /> 
             <asp:AsyncPostBackTrigger ControlID="txtMeetingDate"  /> --%>
                                            </Triggers>
                                        </asp:UpdatePanel>
                                        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender6" runat="server" TargetControlID="UpdatePanel_Investigation">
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
                                    </div>
                                </div>
                                <div class="row" style="width: 100%; display: none">
                                    <div class="col-sm-3 card-header" colspan="4">BSI Information</div>
                                </div>
                                <div class="row" style="display: none">
                                    <div class="col-sm-3 form-label small">Policy Sum Assured</div>
                                    <div class="col-sm-3 form-label small">
                                        <asp:Label CssClass="form-label small" ID="lblPolicySum" runat="server"></asp:Label>
                                        <asp:Label CssClass="form-label small" ID="lblPolicyStart" runat="server" Visible="false"></asp:Label>
                                        <asp:Label CssClass="form-label small" ID="lblPolicyEnd" runat="server" Visible="false"></asp:Label>
                                    </div>
                                    <div class="col-sm-3 form-label small">Remaining Sum Assured</div>
                                    <div class="col-sm-3 form-label small">
                                        <asp:Label CssClass="form-label small" ID="lblTotalBalanceAmt" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none">
                                    <div class="col-sm-3 form-label small">Total Claims Approved Amount</div>
                                    <div class="col-sm-3 form-label small">
                                        <asp:Label CssClass="form-label small" ID="lblTotalClaimedAmt" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3 form-label small">Total Preauth Approved Amount</div>
                                    <div class="col-sm-3 form-label small">
                                        <asp:Label CssClass="form-label small" ID="lblTotalPreauthAmt" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6 card-header"><a>Upload Files/Reports/ID/Scanned details &nbsp;<asp:Label CssClass="form-label small" ID="lblupl_1" runat="server"></asp:Label></a></div>
                                    <div class="col-sm-6 card-header"><a>Remarks</a></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <asp:FileUpload ID="fupUploadFiles1" runat="server" CssClass="form-control small" />
                                        <asp:LinkButton ID="LBFile1" runat="server" OnClick="LbDocumentDownload_Click" CssClass="btn-link small"></asp:LinkButton>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox CssClass="form-control small" ID="txtUploadFilesRemarks1" runat="server" MaxLength="500"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="fupUploadFiles2" runat="server" CssClass="form-control small" />
                                            <asp:LinkButton ID="LBFile2" runat="server" OnClick="LbDocumentDownload_Click" CssClass="btn-link small"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox CssClass="form-control small" ID="txtUploadFilesRemarks2" runat="server" MaxLength="500"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="fupUploadFiles3" runat="server" CssClass="form-control small" />
                                            <asp:LinkButton ID="LBFile3" runat="server" OnClick="LbDocumentDownload_Click" CssClass="btn-link small"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox CssClass="form-control small" ID="txtUploadFilesRemarks3" runat="server" MaxLength="500"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="fupUploadFiles4" runat="server" CssClass="form-control small" />
                                            <asp:LinkButton ID="LBFile4" runat="server" OnClick="LbDocumentDownload_Click" CssClass="btn-link small"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox CssClass="form-control small" ID="txtUploadFilesRemarks4" runat="server" MaxLength="500"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="fupUploadFiles5" runat="server" CssClass="form-control small" />
                                            <asp:LinkButton ID="LBFile5" runat="server" OnClick="LbDocumentDownload_Click" CssClass="btn-link small"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox CssClass="form-control small" ID="txtUploadFilesRemarks5" runat="server" MaxLength="500"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12 form-label small">Remarks</div>
                                    <div class="col-sm-12">
                                        <asp:TextBox CssClass="form-control small" ID="txtDmoRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row" id="TR_Validator" runat="server">
                                    <div class="col-sm-12">
                                        <div class="row" style="width: 100%;">
                                            <div class="col-sm-12 card-header"><a>Validator Information</a></div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-3 form-label small">
                                                Validator Status<sup>*</sup>
                                                <asp:DropDownList CssClass="form-select small" ID="ddlValidatorStatus" runat="server"></asp:DropDownList>
                                            </div>
                                            <div class="col-sm-3 form-label small">
                                                Validator Remarks<sup>*</sup>
                                                <textarea class="form-control small" id="txtValRemarks" runat="server" rows="2" cols="2"></textarea>
                                            </div>
                                        </div>
                                        <div class="row" id="TR_Validator_Date" runat="server">
                                            <div class="col-sm-3 form-label small">
                                                Validated By :
                                <asp:Label CssClass="form-label-value small" ID="lblValidatorBy" runat="server" />
                                            </div>
                                            <div class="col-sm-3 form-label small">
                                                Validated Date :
                                <asp:Label CssClass="form-label-value small" ID="lblValidatorDate" runat="server" Text="date" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row" id="TR_DCMO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>DCMO Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            DCMO Status<sup>*</sup>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlDCMOStatus" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            DCMO Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtDCMORemarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_DCMO_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            DCMO By :
                                <asp:Label CssClass="form-label-value small" ID="lblDCMOBy" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            DCMO Date :
                                <asp:Label CssClass="form-label-value small" ID="lblDCMODate" runat="server" Text="date" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <%--<div class="row" id="TR_Approver" runat="server">
   <div class="col-sm-12">
            <table width="100%">
               <div class="row" style="width:100%;">
                    <div class="col-sm-3 card-header" colspan="2">Approver Information</div>
                </div>
                 <div class="row">
                    <div class="col-sm-3" style="width:25%">Approver Status<sup>*</sup></div>
                    <div class="col-sm-3" ><asp:DropDownList CssClass="form-select small" ID="ddlApproverStatus" runat="server"></asp:DropDownList></div>
                </div>
                <div class="row">
                    <div class="col-sm-3" style="width:25%">Approver Remarks<sup>*</sup></div>
                    <div class="col-sm-3" ><textarea class="form-control small" id="txtApproverRemarks" runat="server"  rows="2" cols="2"></textarea></div>
                </div>
                <div class="row" id="TR_Approver_Date" runat="server">
                    <div class="col-sm-3 form-label small"></div>
                    <div class="col-sm-3 form-label small">Approved By : <asp:Label CssClass="form-label small" ID="lblApproverBy" runat="server" />
                        Approved Date : <asp:Label CssClass="form-label small" ID="lblApproverDate" runat="server" />
                    </div>
                </div>
            </table>
     </div>
</div>--%>

                            <div class="row" id="TR_Consultant1" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>Consultant1 Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Consultant1 Status<sup>*</sup>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlConsultant1Status" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant1 Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtConsultant1Remarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                        <div class="col-sm-6 form-label small">
                                            Consultant1 Diagnosis
                                                <textarea class="form-control small" id="txtConsultant1Diagnosis" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_Consultant1_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            Consultant1 By :
                                <asp:Label CssClass="form-label-value small" ID="lblConsultant1By" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant1 Date :
                                <asp:Label CssClass="form-label-value small" ID="lblConsultant1Date" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row" id="TR_Consultant2" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>Consultant2 Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Consultant2 Status<sup>*</sup>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlConsultant2Status" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant2 Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtConsultant2Remarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant2 Diagnosis
                                                <textarea class="form-control small" id="txtConsultant2Diagnosis" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_Consultant2_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            Consultant2 By :
                                <asp:Label CssClass="form-label-value small" ID="lblConsultant2By" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant2 Date :
                                <asp:Label CssClass="form-label-value small" ID="lblConsultant2Date" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row" id="TR_Consultant3" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>Consultant3 Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Consultant3 Status<sup>*</sup>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlConsultant3Status" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant3 Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtConsultant3Remarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant3 Diagnosis
                                                <textarea class="form-control small" id="txtConsultant3Diagnosis" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_Consultant3_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            Consultant3 By :
                                <asp:Label CssClass="form-label-value small" ID="lblConsultant3By" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant3 Date :
                                <asp:Label CssClass="form-label-value small" ID="lblConsultant3Date" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row" id="TR_Consultant4" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>Consultant4 Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Consultant4 Status<sup>*</sup>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlConsultant4Status" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant4 Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtConsultant4Remarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant4 Diagnosis
                                                <textarea class="form-control small" id="txtConsultant4Diagnosis" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_Consultant4_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            Consultant4 By :
                                <asp:Label CssClass="form-label-value small" ID="lblConsultant4By" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant4 Date :
                                <asp:Label CssClass="form-label-value small" ID="lblConsultant4Date" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row" id="TR_Consultant5" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>Consultant5 Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Consultant5 Status<sup>*</sup>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlConsultant5Status" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant5 Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtConsultant5Remarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant5 Diagnosis
                                                <textarea class="form-control small" id="txtConsultant5Diagnosis" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_Consultant5_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            Consultant5 By :
                                <asp:Label CssClass="form-label-value small" ID="lblConsultant5By" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant5 Date :
                                <asp:Label CssClass="form-label-value small" ID="lblConsultant5Date" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row" id="TR_Consultant6" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>Consultant6 Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Consultant6 Status<sup>*</sup>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlConsultant6Status" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant6 Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtConsultant6Remarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Consultant6 Diagnosis
                                                <textarea class="form-control small" id="txtConsultant6Diagnosis" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_Consultant6_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            Consultant6 By :
                                <asp:Label CssClass="form-label-value small" ID="lblConsultant6By" runat="server" />
                                        </div>
                                        Consultant6 Date :                                            
                                                <div class="col-sm-3 form-label small">
                                                    <asp:Label CssClass="form-label-value small" ID="lblConsultant6Date" runat="server" />
                                                </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row" id="TR_UIIC_PM" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>UIIC Project Manager Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            UIIC Project Manager Status<sup>*</sup>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlUiic_PM_Status" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            UIIC Project Manager Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtUiic_PM_Remarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_UIIC_PM_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            UIIC Project Manager By :
                                <asp:Label CssClass="form-label-value small" ID="lblUiic_PM_By" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            UIIC Project Manager Date :
                                <asp:Label CssClass="form-label-value small" ID="lblUiic_PM_Date" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row" id="TR_MO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>MO INCHARGE Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            MO INCHARGE Status<sup>*</sup>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlMOStatus" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            MO INCHARGE Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtMORemarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_MO_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            MO INCHARGE By :
                                <asp:Label CssClass="form-label-value small" ID="lblMoBy" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            MO INCHARGE Date :
                                <asp:Label CssClass="form-label-value small" ID="lblMoDate" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row" id="TR_CAO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>CAO Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            CAO Status<sup>*</sup>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlCaoStatus" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            CAO Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtCaoRemarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_CAO_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            CAO By :
                                <asp:Label CssClass="form-label-value small" ID="lblCaoBy" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            CAO Date :
                                <asp:Label CssClass="form-label-value small" ID="lblCaoDate" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <%--<div class="row" id="TR_DD" runat="server">
                <div class="col-sm-12">
                    <table width="100%">
                        <div class="row" style="width: 100%;">
                            <div class="col-sm-3 card-header" colspan="2">DD Information</div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">DD Status<sup>*</sup></div>
                            <div class="col-sm-3 form-label small">
                                <asp:DropDownList CssClass="form-select small" ID="ddlDDStatus" runat="server"></asp:DropDownList></div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">DD Remarks<sup>*</sup></div>
                            <div class="col-sm-3 form-label small">
                                <textarea class="form-control small" id="txtDDRemarks" runat="server" rows="2" cols="2"></textarea></div>
                        </div>
                        <div class="row" id="TR_DD_Date" runat="server">
                            <div class="col-sm-3 form-label small"></div>
                            <div class="col-sm-3 form-label small">DD By :
                                <asp:Label CssClass="form-label small" ID="lblDdBy" runat="server"  />
                                DD Date :
                                <asp:Label CssClass="form-label small" ID="lblDdDate" runat="server"  />
                            </div>
                        </div>
                    </table>
                </div>
            </div>--%>

                            <div class="row" id="TR_JD" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>JD Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            JD Status<sup>*</sup>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlJDStatus" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            JD Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtJDRemarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_JD_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            JD By :
                                <asp:Label CssClass="form-label-value small" ID="lblJdBy" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            JD Date :
                                <asp:Label CssClass="form-label-value small" ID="lblJdDate" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row" id="TR_AD" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>AD Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            AD Status<sup>*</sup>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlADStatus" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            AD Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtADRemarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_AD_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            AD By :
                                <asp:Label CssClass="form-label-value small" ID="lblAdBy" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            AD Date :
                                <asp:Label CssClass="form-label-value small" ID="lblAdDate" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row" id="TR_DRO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>DRO Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            DRO Status<sup>*</sup>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlDROStatus" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            DRO Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtDRORemarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_DRO_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            DRO By :
                                <asp:Label CssClass="form-label-value small" ID="lblDroBy" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            DRO Date :
                                <asp:Label CssClass="form-label-value small" ID="lblDroDate" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row" id="TR_FA" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>FA Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            FA Status<sup>*</sup>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlFAStatus" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            FA Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtFARemarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_FA_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            FA By :
                                <asp:Label CssClass="form-label-value small" ID="lblFaBy" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            FA Date :
                                <asp:Label CssClass="form-label-value small" ID="lblFaDate" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row" id="TR_PD" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>PD Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            PD Status<sup>*</sup>
                                            <asp:DropDownList CssClass="form-select small" ID="ddlPDStatus" runat="server"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            PD Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtPDRemarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_PD_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            PD By :
                                <asp:Label CssClass="form-label-value small" ID="lblPdBy" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            PD Date :
                                <asp:Label CssClass="form-label-value small" ID="lblPdDate" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row" id="TR_FM" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>Finance Manager Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            FM Amount<sup>*</sup>
                                            <asp:TextBox CssClass="form-control small" ID="txtFmAmount" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            FM Remarks<sup>*</sup>
                                            <textarea class="form-control small" id="txtFMRemarks" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row" id="TR_FM_Date" runat="server">
                                        <div class="col-sm-3 form-label small">
                                            FM By :
                                <asp:Label CssClass="form-label-value small" ID="lblFmBy" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            FM Date :
                                <asp:Label CssClass="form-label-value small" ID="lblFmDate" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row" id="TR_Stage" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>Stage Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            STAGE LEVEL
                                                <asp:DropDownList CssClass="form-select small" ID="ddlStageLevel" runat="server">
                                                    <asp:ListItem Text="Select" Value="-1" Selected="True"></asp:ListItem>
                                                    <asp:ListItem Text="Stage 1" Value="Stage 1"></asp:ListItem>
                                                    <asp:ListItem Text="Stage 2" Value="Stage 2"></asp:ListItem>
                                                </asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            STAGE
                                                <textarea class="form-control small" id="txtStage" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row" id="TR_APPROVER_SLIP" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" style="width: 100%;">
                                        <div class="col-sm-12 card-header"><a>Approver Slip Information</a></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            CM CELL PETITION  NO(IF APPLIED THROUGH CM CELL)
                                                <asp:TextBox CssClass="form-control small" ID="txtCmCellPettionNo" runat="server" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            PRESENTING COMPLAINT
                                                <textarea class="form-control small" id="txtPresentingComplaint" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            SIGNIFICANT PAST ILLNESS
                                                <textarea class="form-control small" id="txtSignficantPastIllness" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            POSITIVE CLINICAL FINDINGS
                                                <textarea class="form-control small" id="txtPositiveClinicalFindings" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            PROVISIONAL DIAGNOSIS
                                                <textarea class="form-control small" id="txtProvisionalDiagnosis" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            INVESTIGATION IN SUPPORT OF DIAGNOSIS
                                                <textarea class="form-control small" id="txtInvestigationDiagnosis" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            DECLARTION BY TREATING CONSULTANT
                                                <textarea class="form-control small" id="txtDeclartionBy" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            BENEFICIARY FINANCIAL ASSESSMENT REPORT
                                                <textarea class="form-control small" id="txtBenificiaryFinancialReport" runat="server" rows="2" cols="2"></textarea>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12" align="center">
                                    <asp:HiddenField ID="hdnCardNo" runat="server" />
                                    <asp:HiddenField ID="HidTpaid" runat="server" />
                                    <asp:Button ID="btnDraftSave" runat="server" Text="Draft Save" CssClass="btn btn-primary btn-sm" OnClick="btnDraftSave_Click" Visible="false" OnClientClick="return FinalValidation('DRAFT');" />
                                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary btn-sm" OnClick="BtnSaveYes_Click" OnClientClick="return Validation();" />
                                    <asp:Button runat="server" ID="BtnUnlock" Text="Unlock" CssClass="btn btn-primary btn-sm" Visible="false" OnClick="BtnUnlock_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Label CssClass="form-label small" ID="lblMessage" runat="server"></asp:Label>
                <br />
                <br />
                <asp:HiddenField ID="hidRefno" runat="server" />
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
    </body>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>
