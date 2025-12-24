<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true"
    CodeFile="OP_PreAuthRequest.aspx.cs" Inherits="OP_CGHS_OP_PreAuthRequest" EnableEventValidation="false"
    ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>MSHCS : PreAuth Request</title>
    <script type="text/javascript" src="../jquery-1.2.6.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../ClaimTPA.js"></script>
    <%--Date start--%>
    <link rel="stylesheet" href="../Js/jquery-ui.css" />
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-1.12.4.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
    <script type="text/javascript" language="JavaScript">
        $(function () {
            $(".datepicker").datepicker({
                onSelect: function (selectedDate) {
                    //alert(selectedDate);
                    Getdateofbirth();
                },
                changeMonth: true,
                changeYear: true,
                yearRange: "-100:+0",
                dateFormat: 'dd/mm/yy'
            });
        });



        function allownumbers(e) {
            var a = e.charCode;
            if (a == 0) { return; }
            return ((a >= 48 && a <= 57));
        }

    </script>
    <%--Date end--%>
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = document.body.scrollHeight - 100;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }

        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }

        function ShowPopup() {
            $find('MPE1').show();
            return false;
        }
    </script>

    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>

    <script type="text/javascript" language="javascript" id="Script1">
        var cal1x = new CalendarPopup("testdiv1");
        var cal2x = new CalendarPopup("testdiv2");
        cal2x.showNavigationDropdowns();
    </script>

    <script language="javascript" type="text/javascript">
        function popupcal(i) {
            var ca = new CalendarPopup("testdiv1");
            ca.select(txt, a, 'dd/MM/yyyy');
        }

        function EmailValidCheck(emailtxt) {
            var email1 = document.getElementById(emailtxt).value;
            var emailfilter = /^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i;
            if (email1.length > 0) {
                var returnval = emailfilter.test(email1);
                if (returnval == false) {
                    alert("Please Enter Valid Email ID")
                    document.getElementById(emailtxt).focus();
                    return false;
                }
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

        function showEnrolmentPopup() {
            $find('MPsave_AadhaarSeeding').hide();

            var etype = document.getElementById('<%=hidEnrolmentType.ClientID %>').value;
            if (etype == "0" || etype == "6") {
                $find('MPsave').show();
                return false;
            }
            return true;
        }

        function Confirmation(btn_name) {
            var retvalue = true;

            var etype = document.getElementById('<%=hidEnrolmentType.ClientID %>').value;
            var aaSeeding = document.getElementById('<%=hidAadhaarSeeding.ClientID %>').value;

            if (btn_name == "confirm") {
                retvalue = PreauthFinalValidation();
                if (retvalue == false) {
                    return false;
                }
            }
            //if (btn_name == "confirm" && (aaSeeding == "N")) {
            //    $find('MPsave_AadhaarSeeding').show();
            //    return false;
            //}
            if (btn_name == "confirm" && (etype == "0" || etype == "6")) {
                $find('MPsave').show();
                return false;
            }

            if (btn_name == "confirmDraft") {
                retvalue = FinalValidation(btn_name);
                if (retvalue == false) {
                    return false;
                }
            }
            if (btn_name == "confirmDraft" && (aaSeeding == "N")) {
                $find('MPsave_AadhaarSeeding').show();
                return false;
            }
            if (btn_name == "confirmDraft" && (etype == "0" || etype == "6")) {
                $find('MPsave').show();
                return false;
            }
            //return true;
        }
        //function FinalValidate(btntype)
        //{
        //    $find('MPsave').hide(); 
        //}
        function FinalValidation(btntype) {
            $find('MPsave').hide();
            var now = new Date();
            now.setDate(now.getDate());
            var date2 = now.format("dd/MM/yyyy");
            var dt = document.getElementById('<%=txtDateOfBirth.ClientID %>');
            var txtage = parseInt(document.getElementById('<%=txtage.ClientID %>').value);
            var ddlage = document.getElementById('<%=DDlage.ClientID %>').value;
            var IsValid = true;
            if (IsValid && document.getElementById('<%=TxtTPAID.ClientID %>').value.length != 22) {
                alert("Please Enter URN (22 digit)");
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=TxtTPAID.ClientID %>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=TxtTPAID.ClientID%>").value, "URN");
            }
            if (IsValid && document.getElementById('<%=txtFamilyCardNo.ClientID %>').value.length < 3) {
                alert("Please Enter Family Card No(min 3 chr.)");
                document.getElementById('<%=txtFamilyCardNo.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtFamilyCardNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtFamilyCardNo.ClientID%>").value, "Ration Card No./Family Card No");
            }
            if (IsValid && document.getElementById('<%=DdlProvider.ClientID %>').value == "0") {
                alert("Please Select Tpa/Payer");
                document.getElementById('<%=DdlProvider.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtAadharCardNo.ClientID%>").value, "Aadhar CardNo");
                if (IsValid && document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length != 12) {
                    alert("Please Enter 12 digit Aadhar CardNo");
                    document.getElementById("<%=txtAadharCardNo.ClientID%>").focus();
                    IsValid = false;
                }
            }
            if (IsValid && document.getElementById('<%=ddlFamilyCardType.ClientID %>').value == "0") {
                alert("Please Select Card Type");
                document.getElementById('<%=ddlFamilyCardType.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtEnrolmentTypeDesc.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtEnrolmentTypeDesc.ClientID%>").value, "Enrolled Type ");
            }
            if (IsValid && document.getElementById('<%=DDLtpaZone.ClientID %>').value == "0") {
                alert("Please Select Zone");
                document.getElementById('<%=DDLtpaZone.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtFamilyHeadName.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtFamilyHeadName.ClientID%>").value, "Family Head Name");
            }
            if (IsValid && document.getElementById('<%=txtPatientName.ClientID %>').value.length < 3) {
                alert("Please Enter Patient Name");
                document.getElementById('<%=txtPatientName.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtPatientName.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPatientName.ClientID%>").value, "Patient Name");
            }
            if (IsValid && document.getElementById('<%=ddlmastercast.ClientID %>').value == "0") {
                alert("Please Select Member Caste/Category");
                document.getElementById('<%=ddlmastercast.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length < 10 && document.getElementById('<%=txtage.ClientID %>').value.length < 1) {
                alert("Please Enter Date Of Birth(DD/MM/YYYY) Or Age(in number)");
                document.getElementById('<%=txtDateOfBirth.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length > 0 && isDate1(dt.value) == false) {
                dt.focus();
                IsValid = false;
            }
            if (IsValid && isNaN(parseInt(document.getElementById('<%=txtage.ClientID%>').value)) && document.getElementById('<%=txtage.ClientID %>').value.length > 0) {
                alert("Please Enter Age in Numbers");
                document.getElementById("<%=txtage.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtage.ClientID %>').value.length > 0) {
                if (document.getElementById('<%=DDlage.ClientID %>').value == "0") {
                    alert("Please Select Age (years/months/days)");
                    document.getElementById("<%=DDlage.ClientID%>").focus();
                    IsValid = false;
                }
            }
            if (IsValid && document.getElementById('<%=ddlGender.ClientID %>').value == "0") {
                alert("Please Select Gender");
                document.getElementById('<%=ddlGender.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=TxtVillage.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtVillage.ClientID%>").value, "Village");
            }
            if (IsValid && document.getElementById('<%=TxtCityTB.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCityTB.ClientID%>").value, "City");
            }
            if (IsValid && document.getElementById('<%=TxtDistrict.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtDistrict.ClientID%>").value, "District");
            }
            if (IsValid && document.getElementById('<%=TxtPostalCodeTB.ClientID%>').value.length != 6) {
                alert("Please Enter 6 digit Postal Code");
                document.getElementById("<%=TxtPostalCodeTB.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=TxtPostalCodeTB.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=TxtPostalCodeTB.ClientID%>").value, "Postal Code");
            }
            if (IsValid && document.getElementById('<%=TxtState.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtState.ClientID%>").value, "State");
            }
            if (IsValid && document.getElementById('<%=TxtCountryTB.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCountryTB.ClientID%>").value, "Country");
            }
            if (IsValid && document.getElementById('<%=txtAddress.ClientID %>').value.length < 3) {
                alert("Please Enter the Address");
                document.getElementById('<%=txtAddress.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtAddress.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtAddress.ClientID%>").value, "Address");
            }
            if (IsValid && document.getElementById('<%=txtMobileNo.ClientID%>').value.length != 10) {
                alert("Please Enter 10 digit Mobile No");
                document.getElementById("<%=txtMobileNo.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtMobileNo.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtMobileNo.ClientID%>").value, "Mobile No");
            }
            if (IsValid && document.getElementById('<%=txtMail.ClientID%>').value.length > 0) {
                IsValid = echeck(document.getElementById('<%=txtMail.ClientID%>').value);
            }

            if ((document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length > 0) && (isDate1(document.getElementById('<%=txtCardIssueDate.ClientID%>').value) == false)) {
                document.getElementById("<%=txtCardIssueDate.ClientID%>").focus();
                return false;
            }
            if ((document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length > 0) && (isDate1(document.getElementById('<%=txtDateReportingNWH.ClientID%>').value) == false)) {
                document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
                return false;
            }
            if (IsValid && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtDateReportingNWH.ClientID%>').value, date2)) {
                alert("Reporting Date to Hospital Be Less than or equal to Today Date");
                document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && (document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0) && (isDate1(document.getElementById('<%=txtreferaldate.ClientID%>').value) == false)) {
                document.getElementById("<%=txtreferaldate.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtreferaldate.ClientID%>').value, date2)) {
                alert("Referal Date Should Be Less than or equal to Today Date");
                document.getElementById("<%=txtreferaldate.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length > 0 && document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtCardIssueDate.ClientID%>').value, document.getElementById('<%=txtreferaldate.ClientID%>').value)) {
                alert("Referal Date should be greater than or equal to Card Issue Date");
                document.getElementById("<%=txtreferaldate.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length > 0 && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtCardIssueDate.ClientID%>').value, document.getElementById('<%=txtDateReportingNWH.ClientID%>').value)) {
                alert("Reporting Date to Hospital should be greater than or equal to Card Issue Date");
                document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtInsurComp.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtInsurComp.ClientID%>").value, "Insurance Company");
            }
            if (IsValid && document.getElementById('<%=txtDateOfBirth.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtDateOfBirth.ClientID%>').value, date2)) {
                alert("Date Of Birth Should Be Less than or equal to Today Date");
                document.getElementById("<%=txtDateOfBirth.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0 && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtreferaldate.ClientID%>').value, document.getElementById('<%=txtDateReportingNWH.ClientID%>').value)) {
                alert("Reporting Date to Hospital should be greater than or equal to Referal Date");
                document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtPatientIPNo.ClientID %>').value.length < 3) {
                alert("Please Enter Patient DC No");
                document.getElementById('<%=txtPatientIPNo.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtPatientIPNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPatientIPNo.ClientID%>").value, "Patient DC No");
            }
            if (IsValid && document.getElementById('<%=ddlReferrer.ClientID %>').value == "Select Referrer Type") {
                alert("Please Select Referrer Type");
                document.getElementById('<%=ddlReferrer.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtreferaldate.ClientID%>").value, "Date of Referal");
            }
            if (IsValid && document.getElementById('<%=txtempdiagnocenter.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtempdiagnocenter.ClientID%>").value, "Referred Hospital");
            }
            if (IsValid && document.getElementById('<%=txtlocation.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtlocation.ClientID%>").value, "Location");
            }
            if (IsValid && document.getElementById('<%=txtdoagnocenteradd.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtdoagnocenteradd.ClientID%>").value, "Hospital Address");
            }
            if (IsValid && document.getElementById('<%=txtcontactno.ClientID%>').value.length != 10) {
                alert("Please Enter 10 digit Referrer Contact / Mobile  No");
                document.getElementById("<%=txtcontactno.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtcontactno.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtcontactno.ClientID%>").value, "Caller Contact / Mobile  No");
                if (IsValid && document.getElementById('<%=txtcontactno.ClientID%>').value.length != 10) {
                    alert("Please Enter 10 digit Referrer Contact / Mobile  No");
                    document.getElementById("<%=txtcontactno.ClientID%>").focus();
                    IsValid = false;
                }
            }
            <%--if (IsValid && document.getElementById('<%=txtcontactno.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtcontactno.ClientID%>").value, "Contact No");
    }--%>
            //if (document.getElementById('<%=txtempdiagnocenter.ClientID %>').value == "Enter Referred Hospital" || document.getElementById('<%=TxtHospCode1.ClientID %>').value.length < 3)
            // {
            // alert("Please Enter Referred Hospital !!");
            // document.getElementById('<%=txtempdiagnocenter.ClientID %>').focus();
            // return false;
            // }
            if (IsValid && document.getElementById('<%=txtrefdoctor.ClientID %>').value.length < 3) {
                alert("Please Enter Referred Doctor");
                document.getElementById('<%=txtrefdoctor.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtrefdoctor.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtrefdoctor.ClientID%>").value, "Referred Doctor");
            }
            if (IsValid && document.getElementById('<%=txtrefdoctorname.ClientID %>').value.length < 3) {
                alert("Please Enter Referred Doctor's Registration Number");
                document.getElementById('<%=txtrefdoctorname.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtrefdoctorname.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtrefdoctorname.ClientID%>").value, "Referred Doctor's Registration Number");
            }
            if (IsValid && document.getElementById('<%=TxtReferalId.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtReferalId.ClientID%>").value, "Referal ID");
            }
            if (IsValid && document.getElementById('<%=txtReferrerRemarks.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtReferrerRemarks.ClientID%>").value, "Referal Remarks");
            }
            if (IsValid && document.getElementById('<%=txtUploadFilesRemarks1.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtUploadFilesRemarks1.ClientID%>").value, "Upload Remarks 1");
            }
            if (IsValid && document.getElementById('<%=txtUploadFilesRemarks2.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtUploadFilesRemarks2.ClientID%>").value, "Upload Remarks 2");
            }
            // added by karthi 25/06/2015
            var uplcnt = 0;
            if (document.getElementById('<%=LBFile1.ClientID%>')) {
                uplcnt = parseInt(uplcnt) + 1;
            }
            if (document.getElementById('<%=LBFile2.ClientID%>')) {
                uplcnt = parseInt(uplcnt) + 1;
            }
            if (IsValid && parseInt(uplcnt) == 0 && document.getElementById('<%=fupUploadFiles1.ClientID%>').value.length < 3 && document.getElementById('<%=fupUploadFiles2.ClientID%>').value.length < 3) {
                alert('Please Upload File(s)');
                return false;
            }
            var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
            var control = new Array("<%=fupUploadFiles1.ClientID%>", "<%=fupUploadFiles2.ClientID%>");
            var flag = true;
            // added by karthi 28/04/2014
            var upload_size = '<%=ViewState["upload_size"]%>';
            var upload_size_mb = Math.floor(upload_size / 1024);
            upload_size_mb = Math.floor(upload_size_mb / 1024);
            for (i = 0; i < 2; i++) {
                if (IsValid && document.getElementById(control[i])) {
                    if (IsValid && document.getElementById(control[i]).value.length > 3) {
                        if (IsValid && document.getElementById(control[i]).value.search(regexpr) == -1) {
                            flag = false;
                            break;
                        }
                        // added by karthi 28/04/2014 
                        if (IsValid && parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                            alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                            return false;
                            break;
                        }

                        var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                        if (IsValid && parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
                            alert('The fileName ' + document.getElementById(control[i]).files[0].name + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload...');
                            return false;
                        }
                    }

                }
            }
            if (!flag) {
                alert("Only PDF,JPEG and JPG File Format is Allowed");
                return false;
            }
            if (!Remove()) {
                return false;
            }
            if (!IsValid) {
                return false;
            }
            //if (Confirmation('confirmDraft') == false) {
            //   return false;
            //}
            if (btntype == "Submit") {
                document.getElementById("<%=btnSubmit.ClientID%>").style.visibility = 'hidden';
                setTimeout("document.getElementById('<%=btnSubmit.ClientID%>').style.visibility='visible'", 10000)
            }


        }
        function Remove() {
            var control = new Array("<%=fupUploadFiles1.ClientID%>", "<%=fupUploadFiles2.ClientID%>");
            if (document.getElementById(control[0]).value.length > 3 && document.getElementById(control[1]).value.length > 3) {
                if (document.getElementById(control[0]).value.toLowerCase() == document.getElementById(control[1]).value.toLowerCase()) {
                    alert("Uploaded Files Should be With Different Name");
                    return false;
                }
                else {
                    return true;
                }
            }
            else {
                return true;
            }
        }
    </script>

    <script type="text/javascript" language="javascript">
        function PreauthFinalValidation() {
<%--var now=new Date(); 
 now.setDate(now.getDate() + 1);
 var date2=now.format("dd/MM/yyyy");
 var dt=document.getElementById('<%=txtDateOfBirth.ClientID %>');
 var txtage=parseInt(document.getElementById('<%=txtage.ClientID %>').value);
 var ddlage=document.getElementById('<%=DDlage.ClientID %>').value;
 
    var IsValid = true;
    if (IsValid && document.getElementById('<%=TxtTPAID.ClientID %>').value.length != 22) {
     alert("Please Enter URN (22 digit)");
     IsValid = false;
 }

    if (IsValid && document.getElementById('<%=TxtTPAID.ClientID %>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=TxtTPAID.ClientID%>").value, "URN");
    }
    if (IsValid && document.getElementById('<%=txtFamilyCardNo.ClientID %>').value.length < 3) {
        alert("Please Enter Family Card No(min 3 chr.)");
        document.getElementById('<%=txtFamilyCardNo.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtFamilyCardNo.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtFamilyCardNo.ClientID%>").value, "Ration Card No./Family Card No");
    }
    if (IsValid && document.getElementById('<%=DdlProvider.ClientID %>').value == "0") {
        alert("Please Select Tpa/Payer");
        document.getElementById('<%=DdlProvider.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=txtAadharCardNo.ClientID%>").value, "Aadhar CardNo");
        if (IsValid && document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length != 12) {
            alert("Please Enter 12 digit Aadhar CardNo");
            document.getElementById("<%=txtAadharCardNo.ClientID%>").focus();
            IsValid = false;
        }
    }
    if (IsValid && document.getElementById('<%=ddlFamilyCardType.ClientID %>').value == "0") {
        alert("Please Select Card Type");
        document.getElementById('<%=ddlFamilyCardType.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtEnrolmentTypeDesc.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtEnrolmentTypeDesc.ClientID%>").value, "Enrolled Type ");
    }
    if (IsValid && document.getElementById('<%=DDLtpaZone.ClientID %>').value == "0") {
        alert("Please Select Zone");
        document.getElementById('<%=DDLtpaZone.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtFamilyHeadName.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtFamilyHeadName.ClientID%>").value, "Family Head Name");
    }
    if (IsValid && document.getElementById('<%=txtPatientName.ClientID %>').value.length < 3) {
        alert("Please Enter Patient Name");
        document.getElementById('<%=txtPatientName.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtPatientName.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPatientName.ClientID%>").value, "Patient Name");
    }
    if (IsValid && document.getElementById('<%=ddlmastercast.ClientID %>').value == "0") {
        alert("Please Select Member Caste/Category");
        document.getElementById('<%=ddlmastercast.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length < 10 && document.getElementById('<%=txtage.ClientID %>').value.length < 1) {
        alert("Please Enter Date Of Birth(DD/MM/YYYY) Or Age(in number)");
        document.getElementById('<%=txtDateOfBirth.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length > 0 && isDate1(dt.value) == false) {
        dt.focus();
        IsValid = false;
    }
    if (IsValid && isNaN(parseInt(document.getElementById('<%=txtage.ClientID%>').value)) && document.getElementById('<%=txtage.ClientID %>').value.length > 0) {
        alert("Please Enter Age in Numbers");
        document.getElementById("<%=txtage.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtage.ClientID %>').value.length > 0) {
        if (document.getElementById('<%=DDlage.ClientID %>').value == "0") {
            alert("Please Select Age (years/months/days)");
            document.getElementById("<%=DDlage.ClientID%>").focus();
            IsValid = false;
        }
    }
    if (IsValid && document.getElementById('<%=ddlGender.ClientID %>').value == "0") {
        alert("Please Select Gender");
        document.getElementById('<%=ddlGender.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=TxtVillage.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtVillage.ClientID%>").value, "Village");
    }
    if (IsValid && document.getElementById('<%=TxtCityTB.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCityTB.ClientID%>").value, "City");
    }
     if (IsValid && document.getElementById('<%=TxtDistrict.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtDistrict.ClientID%>").value, "District");
    }
    if (IsValid && document.getElementById('<%=TxtPostalCodeTB.ClientID%>').value.length != 6) {
        alert("Please Enter 6 digit Postal Code");
        document.getElementById("<%=TxtPostalCodeTB.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=TxtPostalCodeTB.ClientID%>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=TxtPostalCodeTB.ClientID%>").value, "Postal Code");
    }
    if (IsValid && document.getElementById('<%=TxtState.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtState.ClientID%>").value, "State");
    }
    if (IsValid && document.getElementById('<%=TxtCountryTB.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCountryTB.ClientID%>").value, "Country");
    }
     if (IsValid && document.getElementById('<%=txtAddress.ClientID %>').value.length < 3) {
        alert("Please Enter the Address");
        document.getElementById('<%=txtPatientIPNo.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtAddress.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtAddress.ClientID%>").value, "Address");
    }
    if (IsValid && document.getElementById('<%=txtMobileNo.ClientID%>').value.length != 10) {
        alert("Please Enter 10 digit Mobile No");
        document.getElementById("<%=txtMobileNo.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtMobileNo.ClientID%>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=txtMobileNo.ClientID%>").value, "Mobile No");
    }
    if (IsValid && document.getElementById('<%=txtMail.ClientID%>').value.length > 0) {
        IsValid = echeck(document.getElementById('<%=txtMail.ClientID%>').value);
    }

    if ((document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length > 0) && (isDate1(document.getElementById('<%=txtCardIssueDate.ClientID%>').value) == false)) {
        document.getElementById("<%=txtCardIssueDate.ClientID%>").focus();
        return false;
    }
    if ((document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length > 0) && (isDate1(document.getElementById('<%=txtDateReportingNWH.ClientID%>').value) == false)) {
        document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtDateReportingNWH.ClientID%>').value, date2)) {
        alert("Reporting Date to Hospital Be Less than or equal to Today Date");
        document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && (document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0) && (isDate1(document.getElementById('<%=txtreferaldate.ClientID%>').value) == false)) {
        document.getElementById("<%=txtreferaldate.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtreferaldate.ClientID%>').value, date2)) {
        alert("Referal Date Should Be Less than or equal to Today Date");
        document.getElementById("<%=txtreferaldate.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length > 0 && document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtCardIssueDate.ClientID%>').value, document.getElementById('<%=txtreferaldate.ClientID%>').value)) {
        alert("Referal Date should be greater than or equal to Card Issue Date");
        document.getElementById("<%=txtreferaldate.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length > 0 && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtCardIssueDate.ClientID%>').value, document.getElementById('<%=txtDateReportingNWH.ClientID%>').value)) {
        alert("Reporting Date to Hospital should be greater than or equal to Card Issue Date");
        document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtInsurComp.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtInsurComp.ClientID%>").value, "Insurance Company");
    }
    if (IsValid && document.getElementById('<%=txtDateOfBirth.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtDateOfBirth.ClientID%>').value, date2)) {
        alert("Date Of Birth Should Be Less than or equal to Today Date");
        document.getElementById("<%=txtDateOfBirth.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0 && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtreferaldate.ClientID%>').value, document.getElementById('<%=txtDateReportingNWH.ClientID%>').value)) {
        alert("Reporting Date to Hospital should be greater than or equal to Referal Date");
        document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtPatientIPNo.ClientID %>').value.length < 3) {
        alert("Please Enter Patient IP No");
        document.getElementById('<%=txtPatientIPNo.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtPatientIPNo.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPatientIPNo.ClientID%>").value, "Patient IP No");
    }
    if (IsValid && document.getElementById('<%=ddlReferrer.ClientID %>').value == "Select Referrer Type") {
        alert("Please Select Referrer Type");
        document.getElementById('<%=ddlReferrer.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtreferaldate.ClientID%>").value, "Date of Referal");
    }
    if (IsValid && document.getElementById('<%=txtempdiagnocenter.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtempdiagnocenter.ClientID%>").value, "Referred Hospital");
    }
    if (IsValid && document.getElementById('<%=txtlocation.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtlocation.ClientID%>").value, "Location");
    }
    if (IsValid && document.getElementById('<%=txtdoagnocenteradd.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtdoagnocenteradd.ClientID%>").value, "Hospital Address");
    }
    if (IsValid && document.getElementById('<%=txtcontactno.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtcontactno.ClientID%>").value, "Contact No");
    }
    //if (document.getElementById('<%=txtempdiagnocenter.ClientID %>').value == "Enter Referred Hospital" || document.getElementById('<%=TxtHospCode1.ClientID %>').value.length < 3)
    // {
    // alert("Please Enter Referred Hospital !!");
    // document.getElementById('<%=txtempdiagnocenter.ClientID %>').focus();
    // return false;
    // }
    if (IsValid && document.getElementById('<%=txtrefdoctor.ClientID %>').value.length < 3) {
        alert("Please Enter Referred Doctor");
        document.getElementById('<%=txtrefdoctor.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtrefdoctor.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtrefdoctor.ClientID%>").value, "Referred Doctor");
    }
    if (IsValid && document.getElementById('<%=txtrefdoctorname.ClientID %>').value.length < 3) {
        alert("Please Enter Referred Doctor's Registration Number");
        document.getElementById('<%=txtrefdoctorname.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtrefdoctorname.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtrefdoctorname.ClientID%>").value, "Referred Doctor's Registration Number");
    }
    if (IsValid && document.getElementById('<%=TxtReferalId.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtReferalId.ClientID%>").value, "Referal ID");
    }
    if (IsValid && document.getElementById('<%=txtReferrerRemarks.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtReferrerRemarks.ClientID%>").value, "Referal Remarks");
    }
    if (IsValid && document.getElementById('<%=txtUploadFilesRemarks1.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtUploadFilesRemarks1.ClientID%>").value, "Upload Remarks 1");
    }
    if (IsValid && document.getElementById('<%=txtUploadFilesRemarks2.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtUploadFilesRemarks2.ClientID%>").value, "Upload Remarks 2");
    }} --%>
            var IsValid = true;
            var now = new Date();
            now.setDate(now.getDate() + 1);
            var date2 = now.format("dd/MM/yyyy");
            if (IsValid && document.getElementById('<%=txtCCWD.ClientID %>').value.length < 3) {
                alert("Please Enter Chief Complaints with Duration");
                document.getElementById('<%=txtCCWD.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtCCWD.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtCCWD.ClientID%>").value, "Chief Complaints with Duration");
            }
            if (IsValid && document.getElementById('<%=txtPHOPA.ClientID %>').value.length < 3) {
                alert("Please Enter Past History of Present Ailment");
                document.getElementById('<%=txtPHOPA.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtPHOPA.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPHOPA.ClientID%>").value, "Past History of Present Ailment");
            }
            if (IsValid && document.getElementById('<%=txtRevFiendings.ClientID %>').value.length < 3) {
                alert("Please Enter Relevant Findings");
                document.getElementById('<%=txtRevFiendings.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtRevFiendings.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRevFiendings.ClientID%>").value, "Relevant Findings");
            }
            if (IsValid && document.getElementById('<%=txtdiagnosis.ClientID %>').value.length < 3) {
                alert("Please Enter Diagnosis");
                document.getElementById('<%=txtdiagnosis.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtdiagnosis.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtdiagnosis.ClientID%>").value, "Diagnosis");
            }
            if (IsValid && document.getElementById('<%=TxtICD4.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtICD4.ClientID%>").value, "Diagnosis ICD Code");
            }
            if (IsValid && document.getElementById('<%=txtFromDate.ClientID %>').value.length < 10) {
                alert("Please Enter Admission Date in DD/MM/YYYY format");
                document.getElementById('<%=txtFromDate.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtFromDate.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtFromDate.ClientID %>').value) == false) {
                document.getElementById('<%=txtFromDate.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtFromDate.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtFromDate.ClientID%>').value, date2)) {
                alert("Admission Date Should Be Less than or equal to Today Date");
                document.getElementById("<%=txtFromDate.ClientID%>").focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=TxtDocName.ClientID %>').value.length < 3) {
                alert("Please Enter Doctor Name");
                document.getElementById('<%=TxtDocName.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=TxtDocName.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocName.ClientID%>").value, "Doctor Name");
            }
            if (document.getElementById('<%=txtregno.ClientID %>').value.length < 3) {
                alert("Please Enter the Doctor Registration No");
                document.getElementById('<%=txtregno.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtregno.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtregno.ClientID%>").value, "Treating Doctor Registration No");
            }
            var TxtPackageCtrlRate = new Array("<%=TxtPackage.ClientID %>", "<%=TxtPackage1.ClientID %>", "<%=TxtPackage2.ClientID %>", "<%=TxtPackage3.ClientID %>", "<%=TxtPackage4.ClientID %>", "<%=TxtPackage5.ClientID%>", "<%=TxtPackage6.ClientID%>", "<%=TxtPackage7.ClientID%>", "<%=TxtPackage8.ClientID%>", "<%=TxtPackage9.ClientID%>");
            if (IsValid && document.getElementById('<%=TxtPackage.ClientID %>').value.length < 3 || IsValid && document.getElementById('<%=TxtPackage.ClientID %>').value == 'Enter at least 3 Character of Package Name') {
                alert("Please Enter Package");
                document.getElementById('<%=TxtPackage.ClientID %>').focus();
                IsValid = false;
            }
            var pacakegename = document.getElementById('<%=TxtPackage.ClientID %>').value;
            if (IsValid && (pacakegename.length < 3) || (pacakegename == "Enter at least 3 Character of Package Name")) {
                if (IsValid && document.getElementById('<%=TxtHisMandatory.ClientID %>').value == "Y") {
                    alert("Please Select atleast One Treatment/Procedure Package");
                    document.getElementById('<%=TxtPackage.ClientID %>').focus();
                    IsValid = false;
                }
            }
            else {
                if (IsValid && document.getElementById('<%=DdlPackageRate.ClientID %>').value == "Select") {
                    alert("Please Select Package Rate");
                    document.getElementById('<%=DdlPackageRate.ClientID %>').focus();
                    IsValid = false;
                }

                var TxtPackageCtrl = new Array("<%=TxtPackage.ClientID %>", "<%=TxtPackage1.ClientID %>", "<%=TxtPackage2.ClientID %>", "<%=TxtPackage3.ClientID %>", "<%=TxtPackage4.ClientID %>", "<%=TxtPackage5.ClientID%>", "<%=TxtPackage6.ClientID%>", "<%=TxtPackage7.ClientID%>", "<%=TxtPackage8.ClientID%>", "<%=TxtPackage9.ClientID%>")
                var HidPackageCtrl = new Array("<%=TxtHidRebind.ClientID %>", "<%=TxtHidRebind1.ClientID %>", "<%=TxtHidRebind2.ClientID %>", "<%=TxtHidRebind3.ClientID %>", "<%=TxtHidRebind4.ClientID %>", "<%=TxtHidRebind5.ClientID %>", "<%=TxtHidRebind6.ClientID %>", "<%=TxtHidRebind7.ClientID %>", "<%=TxtHidRebind8.ClientID %>", "<%=TxtHidRebind9.ClientID %>")
                var DdlPackageCtrl = new Array("<%=DdlPackageRate.ClientID %>", "<%=DdlPackageRat1.ClientID %>", "<%=DdlPackageRat2.ClientID %>", "<%=DdlPackageRat3.ClientID %>", "<%=DdlPackageRat4.ClientID %>", "<%=DdlPackageRat5.ClientID %>", "<%=DdlPackageRat6.ClientID %>", "<%=DdlPackageRat7.ClientID %>", "<%=DdlPackageRat8.ClientID %>", "<%=DdlPackageRat9.ClientID %>")


                for (i = 0; i < TxtPackageCtrl.length; i++) {
                    if (IsValid && document.getElementById(TxtPackageCtrl[i])) {
                        var pacakegename1 = document.getElementById(TxtPackageCtrl[i]).value;
                        if (IsValid && (pacakegename1.length > 2) && (pacakegename1 != "Enter at least 3 Character of Package Name")) {
                            if (IsValid && document.getElementById(HidPackageCtrl[i]).value.length < 3) {
                                document.getElementById(TxtPackageCtrl[i]).value = "";
                                document.getElementById(DdlPackageCtrl[i]).value = "Select";
                                CalculateTrCost();
                                IsValid = false;
                            }
                            else {
                                if (IsValid && document.getElementById(DdlPackageCtrl[i]).value == "Select") {
                                    alert("Please Select Package Rate");
                                    document.getElementById(DdlPackageCtrl[i]).focus();
                                    IsValid = false;
                                }
                            }
                        }
                    }
                }
            }



            if (IsValid && document.getElementById('<%=TxtPackage.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage.ClientID%>").value, "Package");
            }
            if (IsValid && document.getElementById('<%=TxtPackage1.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtPackage1.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage1.ClientID%>").value, "Package 2");
                }
            }
            if (IsValid && document.getElementById('<%=TxtPackage2.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtPackage2.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage2.ClientID%>").value, "Package 3");
                }
            }
            if (IsValid && document.getElementById('<%=TxtPackage3.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtPackage3.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage3.ClientID%>").value, "Package 4");
                }
            }
            if (IsValid && document.getElementById('<%=TxtPackage4.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtPackage4.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage4.ClientID%>").value, "Package 5");
                }
            }

            if (IsValid && document.getElementById('<%=TxtPackage5.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtPackage5.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage5.ClientID%>").value, "Package 6");
                }
            }
            if (IsValid && document.getElementById('<%=TxtPackage6.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtPackage6.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage6.ClientID%>").value, "Package 7");
                }
            }
            if (IsValid && document.getElementById('<%=TxtPackage7.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtPackage7.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage7.ClientID%>").value, "Package 8");
                }
            }
            if (IsValid && document.getElementById('<%=TxtPackage8.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtPackage8.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage8.ClientID%>").value, "Package 9");
                }
            }
            if (IsValid && document.getElementById('<%=TxtPackage9.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtPackage9.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage9.ClientID%>").value, "Package 10");
                }
            }
            if (IsValid && document.getElementById('<%=txttcost.ClientID %>').value.length < 2) {
                alert("Please Enter Treatment Cost");
                document.getElementById('<%=txttcost.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && isNaN(document.getElementById('<%=txttcost.ClientID %>').value)) {
                alert("Please Enter Valid Treatment Cost");
                document.getElementById('<%=txttcost.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=Txttcostwords.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txttcostwords.ClientID%>").value, "Cost (In Words)");
            }
            if (IsValid && document.getElementById('<%=txtProviderRemarks.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtProviderRemarks.ClientID%>").value, "Provider Remarks");
            }
            if (IsValid && document.getElementById('<%=txtRelatedRefNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRelatedRefNo.ClientID%>").value, "Earlier Related Preauth Ref. No");
            }


            var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
            var flag = true;
            var chkfile = false;
            var control = new Array("<%=File1.ClientID%>", "<%=File2.ClientID%>", "<%=File3.ClientID%>", "<%=File4.ClientID%>", "<%=File5.ClientID%>", "<%=File6.ClientID%>", "<%=File7.ClientID%>", "<%=File8.ClientID%>");
            // added by karthi 28/04/2014
            var upload_size = '<%=ViewState["upload_size"]%>';
            var upload_size_mb = Math.floor(upload_size / 1024);
            upload_size_mb = Math.floor(upload_size_mb / 1024);

            for (i = 0; i < 8; i++) {
                if (IsValid && document.getElementById(control[i])) {
                    if (IsValid && document.getElementById(control[i]).value.length > 3) {
                        if (IsValid && document.getElementById(control[i]).value.search(regexpr) == -1) {
                            flag = false;
                            break;
                        }
                        // added by karthi 28/04/2014 
                        if (IsValid && parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                            alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                            IsValid = false;
                            break;
                        }
                        chkfile = true;

                        var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                        if (IsValid && parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
                            alert('The fileName ' + document.getElementById(control[i]).files[0].name + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload...');
                            IsValid = false;
                        }
                    }

                }
            }
            //if (IsValid && !chkfile) {
            //    alert("Please upload files");
            //    return false;
            //}
            if (IsValid && !flag) {
                alert("Only pdf, jpg and jpeg File Format is Allowed");
                return false;
            }

            var controlfileremarks = new Array("<%=txtremark1.ClientID%>", "<%=txtremark2.ClientID%>", "<%=txtremark3.ClientID%>", "<%=txtremark4.ClientID%>", "<%=txtremark5.ClientID%>", "<%=txtremark6.ClientID%>", "<%=txtremark7.ClientID%>", "<%=txtremark8.ClientID%>");
            for (i = 0; i < 8; i++) {
                if (IsValid && document.getElementById(controlfileremarks[i])) {
                    if (document.getElementById(controlfileremarks[i]).value.length > 0) {
                        if (document.getElementById(controlfileremarks[i]).disabled == true) { //here
                            //alert("disabled");
                        } else {
                            IsValid = chkSpecialCharsByCntrl(document.getElementById(controlfileremarks[i]).value, "File Remarks " + (i + 1));
                        }

                        if (!IsValid) {
                            return false;
                        }
                    }
                }
            }
            if (IsValid && !ValidateDuplicateFileUpload()) {
                return false;
            }
            if (!IsValid) {
                return false;
            }

            //if (Confirmation('confirm') == false) {
            //   return false;
            //}

            document.getElementById('<%=btnpreauthsubmit.ClientID%>').style.display = 'none';
            setTimeout("document.getElementById('<%=btnpreauthsubmit.ClientID%>').style.display=''", 10000);
        }
        function ValidateDuplicateFileUpload() {
            var control = new Array("<%=File1.ClientID%>", "<%=File2.ClientID%>", "<%=File3.ClientID%>", "<%=File4.ClientID%>", "<%=File5.ClientID%>", "<%=File6.ClientID%>", "<%=File7.ClientID%>", "<%=File8.ClientID%>");
            var x = 0;
            var y = 0;
            for (x = 0; x < 8; x++) {
                if (document.getElementById(control[x])) {
                    for (y = 0; y < 8; y++) {
                        if (document.getElementById(control[y])) {
                            if (document.getElementById(control[x]).value.length > 3 && document.getElementById(control[y]).value.length > 3) {
                                if (x != y) {
                                    if (document.getElementById(control[x]).value.toLowerCase() == document.getElementById(control[y]).value.toLowerCase()) {
                                        //y++;
                                        alert("Uploaded File Name " + document.getElementById(control[y]).value + " is Duplicated, Please check the File");
                                        return false;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return true;
        }
    </script>

    <script type="text/javascript" language="javascript">

        function InsurCompAutoSelected(source, eventArgs) {
            document.getElementById("HidInsCode").value = "";
            var InsurID = eventArgs.get_value();
            if (InsurID.length > 2) {
                var InsurCode = InsurID.split("|");
                if (InsurCode[0] == document.getElementById("txtInsurComp").value)
                    document.getElementById("HidInsCode").value = InsurCode[1];
            }
        }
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
            if ($find('ACBHospName')) {
                $find('ACBHospName').set_contextKey(a);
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
        function RefferedHospAutoSelected(source, eventArgs) {
            document.getElementById('<%=TxtHospCode1.ClientID%>').value = eventArgs.get_value();
        }
    </script>

    <script type="text/javascript" language="javascript">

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
                    alert("DoB Should Be Less than or equal to To day Date");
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
        function ShowFieldVisit() {
            $find('MPE2').show();
            return false;
        }
    </script>

    <script type="text/javascript" language="javascript">
        function showpre(eId, state) {
            //alert(eId);
            if (e = document.getElementById(eId)) {
                if (state == null) {
                    e.style.display = (state ? 'none' : '');
                    state = e.style.display == 'none';
                }
            }
        }

        function hidecell() {
            var pkgArray = new Array("<%=TxtPackage1.ClientID%>", "<%=TxtPackage2.ClientID%>", "<%=TxtPackage3.ClientID%>", "<%=TxtPackage4.ClientID%>", "<%=TxtPackage5.ClientID%>", "<%=TxtPackage6.ClientID%>", "<%=TxtPackage7.ClientID%>", "<%=TxtPackage8.ClientID%>", "<%=TxtPackage9.ClientID%>");
            var msgtext = "Enter at least 3 Character of Package Name";

            if (document.getElementById('TR_Package2')) {
                if ((document.getElementById(pkgArray[0]).value.length < 3) || document.getElementById(pkgArray[0]).value == msgtext) {
                    document.getElementById('TR_Package2').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package3')) {
                if ((document.getElementById(pkgArray[1]).value.length < 3) || document.getElementById(pkgArray[1]).value == msgtext) {
                    document.getElementById('TR_Package3').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package4')) {
                if ((document.getElementById(pkgArray[2]).value.length < 3) || document.getElementById(pkgArray[2]).value == msgtext) {
                    document.getElementById('TR_Package4').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package5')) {
                if ((document.getElementById(pkgArray[3]).value.length < 3) || document.getElementById(pkgArray[3]).value == msgtext) {
                    document.getElementById('TR_Package5').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package6')) {
                if ((document.getElementById(pkgArray[4]).value.length < 3) || document.getElementById(pkgArray[4]).value == msgtext) {
                    document.getElementById('TR_Package6').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package7')) {
                if ((document.getElementById(pkgArray[5]).value.length < 3) || document.getElementById(pkgArray[5]).value == msgtext) {
                    document.getElementById('TR_Package7').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package8')) {
                if ((document.getElementById(pkgArray[6]).value.length < 3) || document.getElementById(pkgArray[6]).value == msgtext) {
                    document.getElementById('TR_Package8').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package9')) {
                if ((document.getElementById(pkgArray[7]).value.length < 3) || document.getElementById(pkgArray[7]).value == msgtext) {
                    document.getElementById('TR_Package9').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package10')) {
                if ((document.getElementById(pkgArray[8]).value.length < 3) || document.getElementById(pkgArray[8]).value == msgtext) {
                    document.getElementById('TR_Package10').style.display = 'none';
                }
            }
        }

    </script>

    <script type="text/javascript" language="javascript">
        var isvalid = false;
        function SetContextKey(flag) {
            a = document.getElementById('<%=DdlProvider.ClientID %>').value;
            a = 'D|' + a;

            var x = document.getElementById('<%=RadioButtonList1.ClientID %>').value;
            var b = document.getElementById('<%=LBLRefId.ClientID %>').innerHTML;

            a = a + '|' + x + '|' + b;

            if ($find('PackageBehavior1')) {
                $find('PackageBehavior1').set_contextKey(a);
            }
            if ($find('PackageBehavior2')) {
                $find('PackageBehavior2').set_contextKey(a);
            }
            if ($find('PackageBehavior3')) {
                $find('PackageBehavior3').set_contextKey(a);
            }
            if ($find('PackageBehavior4')) {
                $find('PackageBehavior4').set_contextKey(a);
            }
            if ($find('PackageBehavior5')) {
                $find('PackageBehavior5').set_contextKey(a);
            }
            if ($find('PackageBehavior6')) {
                $find('PackageBehavior6').set_contextKey(a);
            }
            if ($find('PackageBehavior7')) {
                $find('PackageBehavior7').set_contextKey(a);
            }
            if ($find('PackageBehavior8')) {
                $find('PackageBehavior8').set_contextKey(a);
            }
            if ($find('PackageBehavior9')) {
                $find('PackageBehavior9').set_contextKey(a);
            }
            if ($find('PackageBehavior10')) {
                $find('PackageBehavior10').set_contextKey(a);
            }
            if (flag == 'onchange') {
                document.getElementById('<%=TxtPackage.ClientID %>').value = "";
                document.getElementById('<%=DdlPackageRate.ClientID %>').value = "";
                document.getElementById('<%=DdlPackageRate.ClientID %>').disabled = true;
            }
        }
    </script>

    <script type="text/javascript" language="javascript">
        function ValidatePackageAval(control, hidcontrol, eventRef) {
            if (document.getElementById('<%=DdlProvider.ClientID %>').value == "Select Provider") {
                alert("Please Select Provider");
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


            var TxtControl = new Array("TxtPackage", "TxtPackage1", "TxtPackage2", "TxtPackage3", "TxtPackage4", "TxtPackage5", "TxtPackage6", "TxtPackage7", "TxtPackage8", "TxtPackage9")
            var HidControl = new Array("<%=TxtHidRebind.ClientID %>", "<%=TxtHidRebind1.ClientID %>", "<%=TxtHidRebind2.ClientID %>", "<%=TxtHidRebind3.ClientID %>", "<%=TxtHidRebind4.ClientID %>", "<%=TxtHidRebind5.ClientID %>", "<%=TxtHidRebind6.ClientID %>", "<%=TxtHidRebind7.ClientID %>", "<%=TxtHidRebind8.ClientID %>", "<%=TxtHidRebind9.ClientID %>")
            var DdlControl = new Array("<%=DdlPackageRate.ClientID %>", "<%=DdlPackageRat1.ClientID %>", "<%=DdlPackageRat2.ClientID %>", "<%=DdlPackageRat3.ClientID %>", "<%=DdlPackageRat4.ClientID %>", "<%=DdlPackageRat5.ClientID %>", "<%=DdlPackageRat6.ClientID %>", "<%=DdlPackageRat7.ClientID %>", "<%=DdlPackageRat8.ClientID %>", "<%=DdlPackageRat9.ClientID %>")

            for (i = 0; i < TxtControl.length; i++) {
                if (txtid == TxtControl[i]) {
                    document.getElementById(HidControl[i]).value = rates;
                    if (rates.length > 3) {
                        isvalid = true;
                        document.getElementById(DdlControl[i]).disabled = false;
                        var pkgRate = rates.split("|");
                        var ddl = document.getElementById(DdlControl[i]);
                        var theOption = new Option;
                        theOption.text = "Select";
                        theOption.value = "Select";
                        ddl.options[0] = theOption;
                        for (j = 0; j < pkgRate.length; j++) {
                            if (pkgRate[j].length > 0) {
                                theOption = new Option;
                                theOption.text = pkgRate[j];
                                theOption.value = pkgRate[j];
                                ddl.options[j + 1] = theOption;
                            }
                        }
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
                    alert('Please Enter Valid Packagename');
                    control.value = "";
                    var theOption1 = new Option;
                    theOption1.text = "Select";
                    theOption1.value = "Select";
                    ddlcontrol.options[0] = theOption1;
                    ddlcontrol.options[1] = theOption1;
                    isvalid = true;
                    CalculateTrCost();
                    return false;
                }
            }
            else {
                ddlcontrol.value = "Select";
                ddlcontrol.disabled = true;
                if (!isvalid) {
                    isvalid = true;
                    CalculateTrCost();
                }
            }

        }
        function GetSelRate(ddlcontrol, hidcontrol) {
            hidcontrol.value = ddlcontrol.value;
            CalculateTrCost();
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

        function CalculateTrCost() {
            var DdlControl = new Array("<%=DdlPackageRate.ClientID %>", "<%=DdlPackageRat1.ClientID %>", "<%=DdlPackageRat2.ClientID %>", "<%=DdlPackageRat3.ClientID %>", "<%=DdlPackageRat4.ClientID %>")
            var trcost = 0;
            for (i = 0; i < DdlControl.length; i++) {
                if (document.getElementById(DdlControl[i])) {
                    var pkgrate = document.getElementById(DdlControl[i]).value;
                    if ((pkgrate.length > 1) && (pkgrate != "Select")) {
                        trcost += parseFloat(pkgrate);
                    }
                }
            }
            trcost = Math.round(trcost);
            //document.getElementById("txttcost").value=trcost; 
            //Added by Nithya on 29/09/2015 - procedure capping 
            var tAppCost = document.getElementById("txtTotalAppAmt").value;
            document.getElementById("txttcost").value = trcost - tAppCost;
            //END
            var costwords = convert1(document.getElementById("txttcost").value) + " Rupees Only";
            document.getElementById('<%=Txttcostwords.ClientID%>').value = costwords;
            document.getElementById('<%=HidCostWords.ClientID%>').value = costwords;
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
        function validate(thisObject) {
            var input = thisObject.value;
            if (input.length > 0) {
                convert(input);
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
                case '4': n = " Forty "; break;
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
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }

        function FinalValidationPreviousClaims() {
            if ((document.getElementById('<%=txtFamilyCardNo.ClientID %>').value.length < 3) || (document.getElementById('<%=TxtTPAID.ClientID %>').value.length < 3)) {
                alert("Please Enter URN(min 3 chr.) and Family Card No");
                document.getElementById('<%=txtFamilyCardNo.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=DdlProvider.ClientID %>').value == "0") {
                alert("Please Select Tpa/Payer");
                document.getElementById('<%=DdlProvider.ClientID %>').focus();
                return false;
            }
        }
    </script>
    <%--<script type="text/javascript">
            if (document.layers) {
                //Capture the MouseDown event.
                document.captureEvents(Event.MOUSEDOWN);

                //Disable the OnMouseDown event handler.
                document.onmousedown = function () {
                    return false;
                };
            }
            else {
                //Disable the OnMouseUp event handler.
                document.onmouseup = function (e) {
                    if (e != null && e.type == "mouseup") {
                        //Check the Mouse Button which is clicked.
                        if (e.which == 2 || e.which == 3) {
                            //If the Button is middle or right then disable.
                            return false;
                        }
                    }
                };
            }

            //Disable the Context Menu event.
            document.oncontextmenu = function () {
                return false;
            };
</script>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">

    <body ondragstart="return false" draggable="false" onload="hidecell();if(top.location!=document.location){parent.resizeCaller();}">

        <table width="100%" class="content">
            <tr style="width: 100%">
                <td colspan="2" class="form-header">Patient/Member Information</td>
                <td class="form-header">
                    <a runat="server" visible="false" id="a_membsearch" class="btn__primary--large1" href="../Payer/PayerMemberPolicyInfoDetails.aspx">Member Search</a>&nbsp;
                    <asp:Button ID="BtnPrev" Width="148.5" runat="server" Text="Previous Claims" OnClick="BtnPrev_Click" CssClass="btn__primary--large1" OnClientClick="return FinalValidationPreviousClaims()" Visible="false" />
                    &nbsp;
                </td>
                <td class="form-header">
                    <a runat="server" visible="false" id="a_SmartCard" class="formbutton" href="http://115.249.172.177:8084/TANHINSAPPLET">Smart Card PreAuth</a>
                    &nbsp;
                </td>
            </tr>
            <tr id="TR_RefNo" runat="server" visible="false">
                <td colspan="4" class="headerContent">Ref ID:
                    <asp:Label ID="LBLRefId" runat="server"></asp:Label>
                    &nbsp;<asp:Label ID="LblLockedBy" runat="server" Width="48%" ForeColor="red"></asp:Label>
                </td>
            </tr>


            <tr>
                <td style="width: 25%;" class="form-label_new">CMCHIS/NON CMCHIS<sup>*</sup></td>
                <td style="width: 25%;" class="form-label_new">URN No<sup>*</sup></td>
                <td style="width: 25%;" class="form-label_new">Ration Card No./Family Card No.<sup>*</sup></td>
                <td style="width: 25%;" class="form-label_new">TPA/Payer<sup>*</sup></td>
            </tr>
            <tr>

                <td style="width: 25%;">
                    <asp:DropDownList ID="ddlCmchisType" CssClass="form-control_newx" runat="server" Width="98%">
                        <asp:ListItem Value="">Select</asp:ListItem>
                        <asp:ListItem Value="CMCHIS">CMCHIS</asp:ListItem>
                        <asp:ListItem Value="NON CMCHIS">NON CMCHIS</asp:ListItem>
                    </asp:DropDownList></td>
                <td style="width: 25%;">
                    <asp:UpdatePanel ID="updatepanel_URN" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:TextBox ID="TxtTPAID" runat="server" CssClass="form-control_newx" type="text" Style="width: 98%;" MaxLength="22" AutoPostBack="true" OnTextChanged="TxtTPAID_TextChanged" />
                            <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/clicky-hover.gif"
                                ImageAlign="Bottom" OnClick="btnSrchCardNo_Click" Visible="false" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="TxtTPAID" EventName="TextChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td style="width: 25%;">
                    <asp:UpdatePanel ID="updatepanel_FamilyCard" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:TextBox ID="txtFamilyCardNo" CssClass="form-control_newx" runat="server" type="text" Style="width: 98%;" MaxLength="50" AutoPostBack="true" OnTextChanged="txtFamilyCardNo_TextChanged" />
                            <asp:ImageButton ID="btnSrchCardNo" runat="server" ImageUrl="~/images/clicky-hover.gif"
                                ImageAlign="Bottom" OnClick="btnSrchCardNo_Click1" Visible="false" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="txtFamilyCardNo" EventName="TextChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td style="width: 25%;">
                    <asp:DropDownList ID="DdlProvider" runat="server" Width="98%" AutoPostBack="true"
                        OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>

            <tr>
                <td style="width: 25%;" class="form-label_new">Aadhar Card No ( <font color="red">Optional </font>)</td>
                <td style="width: 25%;" class="form-label_new">Enrolled Type</td>
                <td style="width: 25%;" class="form-label_new">Payer Zone / Patient District<sup>*</sup></td>
                <td style="width: 25%;" class="form-label_new">PMJAY Flag</td>
            </tr>
            <tr>

                <td style="width: 25%;">
                    <asp:TextBox ID="txtAadharCardNo" CssClass="form-control_newx" runat="server" MaxLength="12" Style="width: 98%;" TextMode="Password" ReadOnly onfocus="this.removeAttribute('readonly');"></asp:TextBox></td>
                <td style="width: 25%;">
                    <input id="txtEnrolmentTypeDesc" class="form-control_newx" type="text" runat="server" maxlength="100"
                        readonly="true" disabled="true" />
                    <input id="hidEnrolmentType" type="hidden" runat="server" value="0" />
                </td>
                <td style="width: 25%;">
                    <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="DDLtpaZone" CssClass="form-control_newx" runat="server" Width="98%">
                            </asp:DropDownList>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td style="width: 25%;">
                    <asp:Label ID="lblPmjayFlag" runat="server" />
                    <input id="hidPmjayFlag" type="hidden" runat="server" value="0" /></td>
            </tr>


            <tr>
                <td style="width: 75%;" colspan="3" id="TR_card" runat="server">
                    <asp:UpdatePanel ID="updatepanel_family" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table width="100%">
                                <tr>
                                    <td style="width: 25%" class="contentField">
                                        <asp:Label ID="lblcarctype" class="form-label_new" runat="server">Card Type<sup>*</sup></asp:Label>
                                        <br />
                                        <asp:DropDownList ID="ddlFamilyCardType" CssClass="form-control_newx" runat="server" Width="98%">
                                        </asp:DropDownList>
                                    </td>

                                    <td style="width: 25%" class="contentField" id="TR_family" runat="server">
                                        <asp:Label ID="lblFamilyType" class="form-label_new" runat="server">Family Type</asp:Label>
                                        <br />
                                        <asp:DropDownList ID="ddlFamilyType" CssClass="form-control_newx" runat="server" Width="98%">
                                        </asp:DropDownList>
                                    </td>
                                    <td style="width: 25%" runat="server">
                                        <asp:Label ID="Label2" class="form-label_new" runat="server">Family Head Name</asp:Label>
                                        <br />
                                        <input id="txtFamilyHeadName" class="form-control_newx" style="width: 98%;" type="text" runat="server" maxlength="100" />
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>

                <td style="width: 25%;" class="form-label_new">Relationship with Family Head
                        <br />
                    <asp:DropDownList ID="ddlRelationWithHead" CssClass="form-control_newx" runat="server" Width="98%" />
                </td>
            </tr>

            <tr style="display: none">
                <td class="contentField">Aadhaar Seeding</td>
                <td class="content">
                    <asp:Label ID="lblAadhaarSeeding" runat="server" />
                    <asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
                </td>
                <td class="contentField"></td>
                <td class="content"></td>
            </tr>


            <tr>
                <td style="width: 25%;" class="form-label_new">Patient Name<sup>*</sup><br />
                    <input id="txtPatientName" class="form-control_newx" style="width: 95%;" type="text" runat="server" maxlength="100" />
                    <asp:DropDownList ID="ddlDependents" Style="width: 95%;" runat="server" Font-Names="LT-ET-Ramya"
                        Visible="false" CssClass="form-control_newx" AutoPostBack="true" OnSelectedIndexChanged="ddlDependents_SelectedIndexChanged">
                    </asp:DropDownList>
                    <asp:Label ID="lblTamilName" runat="server" Font-Names="LT-ET-Ramya" Visible="false"></asp:Label>
                </td>
                <td style="width: 25%;" class="form-label_new">Member Caste/Category<sup>*</sup><br />
                    <asp:DropDownList ID="ddlmastercast" CssClass="form-control_newx" runat="server" Width="320px">
                    </asp:DropDownList>
                </td>
                <td style="width: 25%;" class="form-label_new">Date of Birth<sup>*</sup> or<br />
                    <input id="txtDateOfBirth" runat="server" class="form-control_newx" maxlength="10" readonly="readonly" style="width: 310px" type="text" />
                </td>
                <td style="width: 25%;" class="form-label_new">
                    <table>
                        <tr>
                            <td style="width: 50%;" class="form-label_new">Age<sup>*</sup><br />
                                <input id="txtage" class="form-control_newx" type="text" runat="server" maxlength="2" style="width: 31px" />
                                <asp:DropDownList ID="DDlage" CssClass="form-control_newx" runat="server" Width="65px">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                    <asp:ListItem Value="01">Years</asp:ListItem>
                                    <asp:ListItem Value="02">Months</asp:ListItem>
                                    <asp:ListItem Value="03">Days</asp:ListItem>
                                </asp:DropDownList></td>
                            <td style="width: 50%;" class="form-label_new">Gender<br />
                                <asp:DropDownList ID="ddlGender" CssClass="form-control_newx" runat="server" Width="100px">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                    <asp:ListItem Value="M">Male</asp:ListItem>
                                    <asp:ListItem Value="F">Female</asp:ListItem>
                                    <asp:ListItem Value="T">Transgender</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </table>


                </td>
            </tr>

            <tr>
                <td style="width: 25%;" class="form-label_new">Marital Status<br />
                    <asp:DropDownList ID="ddlMaritalStatus" CssClass="form-control_newx" runat="server">
                    </asp:DropDownList></td>
                <td style="width: 25%;" class="form-label_new">If Patient Has Child<br />
                    <asp:DropDownList ID="ddlIsChild" CssClass="form-control_newx" runat="server" Width="59px">
                        <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                    </asp:DropDownList></td>
                <td style="width: 25%;" class="form-label_new">Patient District<br />
                    <asp:TextBox ID="TxtDistrict" CssClass="form-control_newx" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
                    <ajaxToolkit:AutoCompleteExtender ID="ACEDistrict" BehaviorID="ACBDistrict" runat="server"
                        UseContextKey="true" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx"
                        TargetControlID="TxtDistrict" OnClientItemSelected="DistrictAutoSelected">
                    </ajaxToolkit:AutoCompleteExtender>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict" runat="server" TargetControlID="TxtDistrict"
                        WatermarkText="Enter Patient District" WatermarkCssClass="form-control_newx" />
                    <asp:Label ID="lblDistrictLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                </td>
                <td style="width: 25%;" class="form-label_new">Postal Code<sup>*</sup><br />
                    <asp:TextBox ID="TxtPostalCodeTB" CssClass="form-control_newx" runat="server" Width="98%" onkeypress="return isNumberKey(event)"
                        MaxLength="6"></asp:TextBox></td>
            </tr>

            <tr>
                <td style="width: 50%;" colspan="2" class="form-label_new">
                    <asp:UpdatePanel ID="UpdatePanel15" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <table style="width: 100%">
                                <tr id="TR_Village_lable" runat="server" visible="false" style="width: 100%">
                                    <td class="contentField" style="width: 25%;">Patient Village<br />

                                        <asp:TextBox ID="TxtVillage" CssClass="form-control_newx" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
                                        <ajaxToolkit:AutoCompleteExtender ID="ACEVillage" BehaviorID="ACBVillage" runat="server"
                                            MinimumPrefixLength="3" ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx"
                                            TargetControlID="TxtVillage" OnClientItemSelected="VillageAutoSelected">
                                        </ajaxToolkit:AutoCompleteExtender>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TBEVillage" runat="server" TargetControlID="TxtVillage"
                                            WatermarkText="Enter Village Name" WatermarkCssClass="form-control_newx" />
                                        <asp:Label ID="lblVillageLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                                    </td>
                                    <td class="contentField" style="width: 25%;">Patient City/Taluk<br />

                                        <asp:TextBox ID="TxtCityTB" CssClass="form-control_newx" runat="server" Width="98%" MaxLength="20"></asp:TextBox>
                                        <ajaxToolkit:AutoCompleteExtender ID="ACBTaluk" BehaviorID="ACBTaluk" UseContextKey="true"
                                            runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx"
                                            TargetControlID="TxtCityTB" OnClientItemSelected="TalukAutoSelected">
                                        </ajaxToolkit:AutoCompleteExtender>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk" runat="server" TargetControlID="TxtCityTB"
                                            WatermarkText="Enter Taluk Name" WatermarkCssClass="form-control_newx" />
                                        <asp:Label ID="lblTalukLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td style="width: 25%;" class="form-label_new">State<br />
                    <asp:TextBox ID="TxtState" CssClass="form-control_newx" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
                </td>
                <td style="width: 25%;" class="form-label_new">Country<br />
                    <asp:TextBox ID="TxtCountryTB" CssClass="form-control_newx" runat="server" Width="98%" MaxLength="20"></asp:TextBox>
                </td>
            </tr>


            <tr>
                <td style="width: 25%;" class="form-label_new">
                    <asp:Label ID="lblAddress" runat="server">Address<sup>*</sup></asp:Label><br />
                    <textarea id="txtAddress" class="form-control_newx" runat="server" rows="2" style="width: 98%;" cols="3"></textarea></td>
                <td style="width: 25%;" class="form-label_new">Mobile No.<sup>*</sup><br />
                    <input id="txtMobileNo" class="form-control_newx" type="text" runat="server" style="width: 98%;" onkeypress="return isNumberKey(event)"
                        maxlength="10" />
                </td>
                <td style="width: 25%;" class="form-label_new">E-Mail
                        <br />
                    <input id="txtMail" class="form-control_newx" runat="server" type="text" style="width: 98%;" maxlength="100" />
                </td>
                <td style="width: 25%;" class="form-label_new">
                    <asp:Label ID="lblAddressLocal" runat="server" CssClass="contentField" Visible="false">Address(Local)</asp:Label><br />
                    <textarea id="txtAddressLocal" class="form-control_newx" runat="server" rows="2" cols="2" style="font-family: LT-ET-Ramya; width: 98%;"
                        visible="false"></textarea>
                </td>
            </tr>

            <tr>
                <td style="width: 25%;" class="form-label_new">Card Issue Date<br />
                    <input id="txtCardIssueDate" class="form-control_newx" runat="server" style="width: 300px" type="text" readonly="readonly" enableviewstate="true"
                        maxlength="10" />
                    <a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=txtCardIssueDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                        <img alt="" src="../images/calendar.jpg" /></a>
                    <div id="testdiv2" style="visibility: hidden; position: absolute; background-color: #f8f8ff"
                        ondeactivate='date1()' />

                </td>
                <td style="width: 25%;" class="form-label_new">Insurance Company<br />
                    <asp:TextBox ID="txtInsurComp" CssClass="form-control_newx" runat="server" Style="width: 98%;"></asp:TextBox>
                    <ajaxToolkit:AutoCompleteExtender ID="ACEInsurComp" BehaviorID="ACBInsurComp" runat="server"
                        MinimumPrefixLength="3" ServiceMethod="GetInsurance" ServicePath="../hComm/InsuranceAffAuto.asmx"
                        TargetControlID="txtInsurComp" OnClientItemSelected="InsurCompAutoSelected">
                    </ajaxToolkit:AutoCompleteExtender>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACEInsurComp" runat="server" TargetControlID="txtInsurComp"
                        WatermarkText="Enter Insurance Company" WatermarkCssClass="form-control_newx" />
                    <input type="hidden" runat="server" id="HidInsCode" />
                </td>
                <td style="width: 25%;" class="form-label_new">Reporting Date to Hospital<br />
                    <input id="txtDateReportingNWH" class="form-control_newx" runat="server" style="width: 300px" type="text" readonly="readonly" enableviewstate="true"
                        maxlength="10" />
                    <a id="a1" onclick="cal2x.select(document.getElementById('<%=txtDateReportingNWH.ClientID%>'),'a1','dd/MM/yyyy'); return false;">
                        <img alt="" src="../images/calendar.jpg" /></a>
                    <div id="Div1" style="visibility: hidden; position: absolute; background-color: #f8f8ff"
                        ondeactivate='date1()' />
                </td>
                <td style="width: 25%;" class="form-label_new">Patient DC No.<sup>*</sup>
                    <input id="txtPatientIPNo" class="form-control_newx" style="width: 98%;" type="text" runat="server" maxlength="30" /></td>
            </tr>

            <tr class="form-header">
                <td colspan="4">Referrer Details</td>
            </tr>

            <tr>
                <td style="width: 25%;" class="form-label_new">Referrer Type<sup>*</sup><br />
                    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlReferrer" CssClass="form-control_newx" runat="server" Width="98%">
                            </asp:DropDownList>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td style="width: 25%;" class="form-label_new">Date of Referal<br />
                    <input id="txtreferaldate" runat="server" class="form-control_newx" style="width: 300px" type="text" readonly="readonly" enableviewstate="true"
                        maxlength="10" />
                    <a id="a3" onclick="cal2x.select(document.getElementById('<%=txtreferaldate.ClientID%>'),'a3','dd/MM/yyyy'); return false;">
                        <img alt="" src="../images/calendar.jpg" /></a>
                    <div id="Div3" style="visibility: hidden; position: absolute; background-color: #f8f8ff" />
                </td>
                <td style="width: 25%;" class="form-label_new">Referred Hospital<sup>*</sup><br />

                    <asp:TextBox ID="txtempdiagnocenter" CssClass="form-control_newx" runat="server" Width="98%" MaxLength="200" AutoPostBack="true"
                        OnTextChanged="txtempdiagnocenter_TextChanged"></asp:TextBox>
                    <ajaxToolkit:AutoCompleteExtender ID="ACEHospName" BehaviorID="ACBHospName" runat="server"
                        UseContextKey="true" MinimumPrefixLength="3" ServiceMethod="GetReferredHospital"
                        ServicePath="OPReferredHospitalAuto.asmx" TargetControlID="txtempdiagnocenter"
                        OnClientItemSelected="RefferedHospAutoSelected">
                    </ajaxToolkit:AutoCompleteExtender>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TWEHospName" runat="server" TargetControlID="txtempdiagnocenter"
                        WatermarkText="Enter Referred Hospital" WatermarkCssClass="form-control_newx" />
                    <input type="hidden" runat="server" id="TxtHospCode1" />
                    <asp:Label ID="Label1" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>

                </td>
                <td style="width: 25%;" class="form-label_new">Location<br />
                    <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <input id="txtlocation" class="form-control_newx" runat="server" style="width: 94%;" type="text" maxlength="200" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="txtempdiagnocenter" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td style="width: 25%;" class="form-label_new">Hospital Address<br />
                    <asp:UpdatePanel ID="UpdatePanel6" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <input id="txtdoagnocenteradd" class="form-control_newx" runat="server" style="width: 98%;" type="text" maxlength="200" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="txtempdiagnocenter" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td style="width: 25%;" class="form-label_new">Contact No.<sup>*</sup><br />
                    <asp:UpdatePanel ID="UpdatePanel7" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <input id="txtcontactno" class="form-control_newx" runat="server" style="width: 94%;" type="text" maxlength="10" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="txtempdiagnocenter" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td style="width: 25%;" class="form-label_new">Referred Doctor<sup>*</sup><br />
                    <input id="txtrefdoctor" class="form-control_newx" runat="server" style="width: 98%;" type="text" maxlength="200" />
                </td>
                <td style="width: 25%;" class="form-label_new">Doctor's Registration Number<sup>*</sup>
                    <br />
                    <input id="txtrefdoctorname" class="form-control_newx" runat="server" style="width: 98%;" type="text" maxlength="200" />
                </td>
            </tr>


            <tr>
                <td style="width: 25%;" class="form-label_new">Referal ID<br />
                    <asp:TextBox ID="TxtReferalId" CssClass="form-control_newx" runat="server" Width="98%" MaxLength="30"></asp:TextBox>
                </td>
                <td style="width: 25%;" class="form-label_new">Referal Remarks<br />
                    <asp:TextBox ID="txtReferrerRemarks" CssClass="form-control_newx" runat="server" Width="98%" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                </td>
                <td style="width: 25%;" class="form-label_new"></td>
                <td style="width: 25%;" class="form-label_new"></td>
            </tr>



            <tr class="form-header" id="TR_PayercordFileHd" runat="server">
                <td colspan="2">Upload Files/Reports/ID Details (
                    <asp:Label ID="lblupl_2" runat="server"></asp:Label>
                    )</td>
                <td colspan="2">Remarks</td>
            </tr>



            <tr id="TR_PayercordFile1" runat="server" class="contentBack">
                <td colspan="2">
                    <asp:FileUpload ID="fupUploadFiles1" runat="server" /><asp:LinkButton ID="LBFile1"
                        runat="server" Visible="false" OnClick="LBFile1_Click"></asp:LinkButton></td>
                <td colspan="2">
                    <asp:TextBox ID="txtUploadFilesRemarks1" CssClass="form-control_newx" runat="server" Width="98%" MaxLength="500"
                        TextMode="MultiLine"></asp:TextBox><asp:Label ID="lblUploadFilesRemarks1" runat="server"
                            Visible="false"></asp:Label></td>
            </tr>
            <tr id="TR_PayercordFile2" runat="server">
                <td colspan="2">
                    <asp:FileUpload ID="fupUploadFiles2" runat="server" />
                    <asp:LinkButton ID="LBFile2" runat="server" Visible="false" OnClick="LBFile2_Click"></asp:LinkButton></td>
                <td colspan="2">
                    <asp:TextBox ID="txtUploadFilesRemarks2" CssClass="form-control_newx" runat="server" Width="98%" MaxLength="500"
                        TextMode="MultiLine"></asp:TextBox><asp:Label ID="lblUploadFilesRemarks2" runat="server"
                            Visible="false"></asp:Label></td>
            </tr>

            <tr>
                <td colspan="4">
                    <table style="width: 100%" id="tbl_preauth" runat="server" visible="false">
                        <tr>
                            <td class="headerContent" colspan="4">Patient Medical Details</td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField" style="width: 25%">Chief Complaints with Duration <sup>*</sup></td>
                            <td colspan="3" style="width: 75%">
                                <input id="txtCCWD" runat="server" style="width: 98%;" type="text" maxlength="200" /></td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField">Past History of Present Ailment<sup>*</sup></td>
                            <td colspan="3">
                                <input id="txtPHOPA" runat="server" style="width: 98%;" type="text" maxlength="200" /></td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField">Relevant Findings<sup>*</sup></td>
                            <td colspan="3">
                                <input id="txtRevFiendings" runat="server" style="width: 98%;" type="text" maxlength="200" /></td>
                        </tr>
                        <tr class="headerContent">
                            <td colspan="3">Diagnosis<sup>*</sup>
                            </td>
                            <td>
                                <asp:Label runat="server" ID="LblIcd_H">ICD Code</asp:Label></td>
                        </tr>
                        <tr class="contentBack">
                            <td colspan="3">
                                <asp:TextBox ID="txtdiagnosis" runat="server" Rows="3" TextMode="MultiLine" Width="98%"
                                    MaxLength="200"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="TxtICD4" runat="server" Width="95%"></asp:TextBox>
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender6" BehaviorID="AutoCompleteBehavior4"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx"
                                    TargetControlID="TxtICD4" OnClientItemSelected="ICDSelected">
                                </ajaxToolkit:AutoCompleteExtender>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server"
                                    TargetControlID="TxtICD4" WatermarkText="Enter ICD code" WatermarkCssClass="watermarked" />
                            </td>
                        </tr>
                        <tr>
                            <td class="headerContent" colspan="4">Diagnostic Service Details</td>
                        </tr>
                        <tr class="contentBack" id="TR_Requesttype" runat="server" visible="true">
                            <td class="contentField">Admission Date<sup>*</sup>
                            </td>
                            <td>
                                <input id="txtFromDate" runat="server" style="width: 121px" type="text" readonly="readonly" enableviewstate="true"
                                    maxlength="10" />
                                <a id="a4" onclick="cal2x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'a4','dd/MM/yyyy'); return false;">
                                    <img alt="Calendar" src="../images/calendar.jpg" />
                                </a>
                                <div id="Div4" style="visibility: hidden; position: absolute; background-color: #f8f8ff">
                                </div>
                            </td>
                            <td class="contentField">Request Type <sup>*</sup>
                            </td>
                            <td>
                                <asp:HiddenField ID="hidHospRequest" runat="server" />
                                <asp:DropDownList ID="RadioButtonList1" runat="server" Width="98%" CssClass="content">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="contentField">First Submission Time</td>
                            <td>
                                <asp:Label ID="lblFirstSubmitTime" runat="server"></asp:Label></td>
                            <td></td>
                            <td></td>
                        </tr>

                        <tr class="contentBack">
                            <td class="contentField">Treating Doctor (Dr.)<sup>*</sup></td>
                            <td>
                                <asp:TextBox ID="TxtDocName" runat="server" Width="98%" MaxLength="30"></asp:TextBox>
                            </td>
                            <td class="contentField">Treating Doctor Registration No.<sup>*</sup></td>
                            <td>
                                <input id="txtregno" type="text" runat="server" style="width: 98%" maxlength="20" />
                            </td>
                        </tr>
                        <tr>
                            <td class="contentField">
                                <asp:Label runat="server" ID="LblPackageH1">Diagnostic Procedure Code & Package 1<sup>*</sup></asp:Label></td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtPackage" runat="server" Style="width: 75%"></asp:TextBox>
                                <asp:DropDownList ID="DdlPackageRate" runat="server" Width="18%" EnableViewState="true" />
                                <asp:LinkButton ID="Lb1" runat="server" OnClientClick="showpre('TR_Package2'); return false;"
                                    Text="Add"></asp:LinkButton>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                    TargetControlID="TxtPackage" WatermarkText="Enter at least 3 Character of Package Name"
                                    WatermarkCssClass="watermarked" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="OPPackagerateAuto.asmx"
                                    OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true"
                                    EnableCaching="false">
                                </ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="TxtSelrate" />
                                <input type="hidden" runat="server" id="TxtHidRebind" />
                                <input type="hidden" runat="server" id="TxtHisMandatory" />
                            </td>
                        </tr>
                        <tr class="contentBack" id="TR_Package2">
                            <td class="contentField">Diagnostic Procedure Code & Package 2<sup>*</sup></td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtPackage1" runat="server" Style="width: 75%"></asp:TextBox>
                                <asp:DropDownList ID="DdlPackageRat1" runat="server" Width="18%" EnableViewState="true" />
                                <asp:LinkButton ID="LinkButton2" runat="server" OnClientClick="showpre('TR_Package3'); return false;"
                                    Text="Add"></asp:LinkButton>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server"
                                    TargetControlID="TxtPackage1" WatermarkText="Enter at least 3 Character of Package Name"
                                    WatermarkCssClass="watermarked" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender4" BehaviorID="PackageBehavior2"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="OPPackagerateAuto.asmx"
                                    OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage1" UseContextKey="true"
                                    EnableCaching="false">
                                </ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="TxtSelrate1" />
                                <input type="hidden" runat="server" id="TxtHidRebind1" />
                            </td>
                        </tr>
                        <tr class="contentBack" id="TR_Package3">
                            <td class="contentField">Diagnostic Procedure Code & Package 3<sup>*</sup></td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtPackage2" runat="server" Style="width: 75%"></asp:TextBox>
                                <asp:DropDownList ID="DdlPackageRat2" runat="server" Width="18%" EnableViewState="true" />
                                <asp:LinkButton ID="LinkButton3" runat="server" OnClientClick="showpre('TR_Package4'); return false;"
                                    Text="Add"></asp:LinkButton>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender20" runat="server"
                                    TargetControlID="TxtPackage2" WatermarkText="Enter at least 3 Character of Package Name"
                                    WatermarkCssClass="watermarked" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender10" BehaviorID="PackageBehavior3"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="OPPackagerateAuto.asmx"
                                    OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage2" UseContextKey="true"
                                    EnableCaching="false">
                                </ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="TxtSelrate2" />
                                <input type="hidden" runat="server" id="TxtHidRebind2" />
                            </td>
                        </tr>
                        <tr class="contentBack" id="TR_Package4">
                            <td class="contentField">Diagnostic Procedure Code & Package 4<sup>*</sup></td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtPackage3" runat="server" Style="width: 75%"></asp:TextBox>
                                <asp:DropDownList ID="DdlPackageRat3" runat="server" Width="18%" EnableViewState="true" />
                                <asp:LinkButton ID="LinkButton4" runat="server" OnClientClick="showpre('TR_Package5'); return false;"
                                    Text="Add"></asp:LinkButton>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender21" runat="server"
                                    TargetControlID="TxtPackage3" WatermarkText="Enter at least 3 Character of Package Name"
                                    WatermarkCssClass="watermarked" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender11" BehaviorID="PackageBehavior4"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="OPPackagerateAuto.asmx"
                                    OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage3" UseContextKey="true"
                                    EnableCaching="false">
                                </ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="TxtSelrate3" />
                                <input type="hidden" runat="server" id="TxtHidRebind3" />
                            </td>
                        </tr>
                        <tr class="contentBack" id="TR_Package5">
                            <td class="contentField">Diagnostic Procedure Code & Package 5<sup>*</sup></td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtPackage4" runat="server" Style="width: 75%"></asp:TextBox>
                                <asp:DropDownList ID="DdlPackageRat4" runat="server" Width="18%" EnableViewState="true" />
                                <asp:LinkButton ID="LinkButton5" runat="server" OnClientClick="showpre('TR_Package6'); return false;"
                                    Text="Add"></asp:LinkButton>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender22" runat="server"
                                    TargetControlID="TxtPackage4" WatermarkText="Enter at least 3 Character of Package Name"
                                    WatermarkCssClass="watermarked" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender12" BehaviorID="PackageBehavior5"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="OPPackagerateAuto.asmx"
                                    OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage4" UseContextKey="true"
                                    EnableCaching="false">
                                </ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="TxtSelrate4" />
                                <input type="hidden" runat="server" id="TxtHidRebind4" />
                            </td>
                        </tr>

                        <tr class="contentBack" id="TR_Package6">
                            <td class="contentField">Diagnostic Procedure Code & Package 6<sup>*</sup></td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtPackage5" runat="server" Style="width: 75%"></asp:TextBox>
                                <asp:DropDownList ID="DdlPackageRat5" runat="server" Width="18%" EnableViewState="true" />
                                <asp:LinkButton ID="LinkButton6" runat="server" OnClientClick="showpre('TR_Package7'); return false;"
                                    Text="Add"></asp:LinkButton>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server"
                                    TargetControlID="TxtPackage5" WatermarkText="Enter at least 3 Character of Package Name"
                                    WatermarkCssClass="watermarked" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="PackageBehavior6"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="OPPackagerateAuto.asmx"
                                    OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage5" UseContextKey="true"
                                    EnableCaching="false">
                                </ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="TxtSelrate5" />
                                <input type="hidden" runat="server" id="TxtHidRebind5" />
                            </td>
                        </tr>

                        <tr class="contentBack" id="TR_Package7">
                            <td class="contentField">Diagnostic Procedure Code & Package 7<sup>*</sup></td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtPackage6" runat="server" Style="width: 75%"></asp:TextBox>
                                <asp:DropDownList ID="DdlPackageRat6" runat="server" Width="18%" EnableViewState="true" />
                                <asp:LinkButton ID="LinkButton7" runat="server" OnClientClick="showpre('TR_Package8'); return false;"
                                    Text="Add"></asp:LinkButton>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server"
                                    TargetControlID="TxtPackage6" WatermarkText="Enter at least 3 Character of Package Name"
                                    WatermarkCssClass="watermarked" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender3" BehaviorID="PackageBehavior7"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="OPPackagerateAuto.asmx"
                                    OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage6" UseContextKey="true"
                                    EnableCaching="false">
                                </ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="TxtSelrate6" />
                                <input type="hidden" runat="server" id="TxtHidRebind6" />
                            </td>
                        </tr>

                        <tr class="contentBack" id="TR_Package8">
                            <td class="contentField">Diagnostic Procedure Code & Package 8<sup>*</sup></td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtPackage7" runat="server" Style="width: 75%"></asp:TextBox>
                                <asp:DropDownList ID="DdlPackageRat7" runat="server" Width="18%" EnableViewState="true" />
                                <asp:LinkButton ID="LinkButton8" runat="server" OnClientClick="showpre('TR_Package9'); return false;"
                                    Text="Add"></asp:LinkButton>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server"
                                    TargetControlID="TxtPackage7" WatermarkText="Enter at least 3 Character of Package Name"
                                    WatermarkCssClass="watermarked" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender5" BehaviorID="PackageBehavior8"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="OPPackagerateAuto.asmx"
                                    OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage7" UseContextKey="true"
                                    EnableCaching="false">
                                </ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="TxtSelrate7" />
                                <input type="hidden" runat="server" id="TxtHidRebind7" />
                            </td>
                        </tr>

                        <tr class="contentBack" id="TR_Package9">
                            <td class="contentField">Diagnostic Procedure Code & Package 9<sup>*</sup></td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtPackage8" runat="server" Style="width: 75%"></asp:TextBox>
                                <asp:DropDownList ID="DdlPackageRat8" runat="server" Width="18%" EnableViewState="true" />
                                <asp:LinkButton ID="LinkButton9" runat="server" OnClientClick="showpre('TR_Package10'); return false;"
                                    Text="Add"></asp:LinkButton>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server"
                                    TargetControlID="TxtPackage8" WatermarkText="Enter at least 3 Character of Package Name"
                                    WatermarkCssClass="watermarked" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender7" BehaviorID="PackageBehavior9"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="OPPackagerateAuto.asmx"
                                    OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage8" UseContextKey="true"
                                    EnableCaching="false">
                                </ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="TxtSelrate8" />
                                <input type="hidden" runat="server" id="TxtHidRebind8" />
                            </td>
                        </tr>

                        <tr class="contentBack" id="TR_Package10">
                            <td class="contentField">Diagnostic Procedure Code & Package 10<sup>*</sup></td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtPackage9" runat="server" Style="width: 75%"></asp:TextBox>
                                <asp:DropDownList ID="DdlPackageRat9" runat="server" Width="18%" EnableViewState="true" />
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server"
                                    TargetControlID="TxtPackage9" WatermarkText="Enter at least 3 Character of Package Name"
                                    WatermarkCssClass="watermarked" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender8" BehaviorID="PackageBehavior10"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="OPPackagerateAuto.asmx"
                                    OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage9" UseContextKey="true"
                                    EnableCaching="false">
                                </ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="TxtSelrate9" />
                                <input type="hidden" runat="server" id="TxtHidRebind9" />
                            </td>
                        </tr>

                        <tr class="contentBack" valign="top">
                            <td class="contentField">Treatment Cost<span style="color: red">*<asp:RegularExpressionValidator ID="revrrent"
                                runat="server" ControlToValidate="txttcost" ErrorMessage="Enter Rent In Numbers"
                                Font-Size="XX-Small" ValidationExpression="^[0-9]*$">Enter Numbers
                            </asp:RegularExpressionValidator></span></td>
                            <td>
                                <input id="txttcost" onkeyup="return validate(this)" onblur="return validate(this)"
                                    type="text" runat="server" style="width: 98%" maxlength="15" readonly="true" />
                                <input id="txtTotalAppAmt" type="hidden" runat="server" style="width: 98%" /></td>
                            <td class="contentField">Cost (In Words)</td>
                            <td>
                                <asp:TextBox ID="Txttcostwords" runat="server" Width="98%" EnableViewState="true"
                                    MaxLength="200" ReadOnly="true"></asp:TextBox>
                                <input type="hidden" runat="server" id="HidCostWords" />
                            </td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField">Provider Remarks</td>
                            <td colspan="3">
                                <input id="txtProviderRemarks" runat="server" style="width: 98%;" type="text" maxlength="200" /></td>
                        </tr>
                        <tr>
                            <td class="contentField">Earlier Related Preauth Ref. No.</td>
                            <td colspan="2">
                                <asp:TextBox ID="txtRelatedRefNo" runat="server" MaxLength="30" Width="98%"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Button ID="btnRelRefAdd" runat="server" Text="Add" CssClass="formbutton" Width="100px"
                                    OnClientClick="return validateRelatedRenNo();" OnClick="btnRelRefAdd_Click" />
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td colspan="2">
                                <asp:UpdatePanel ID="UpdatePanel13" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView RowStyle-CssClass="content" ID="GV_RelRefNo" runat="server" Width="100%"
                                            HeaderStyle-CssClass="gridheader" AutoGenerateColumns="False" AllowSorting="True"
                                            HorizontalAlign="Left" CaptionAlign="Left" Visible="false" OnRowCommand="GV_RelRefNo_RowCommand"
                                            OnRowDataBound="GV_RelRefNo_RowDataBound" OnRowDeleting="GV_RelRefNo_RowDeleting">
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
                        <tr class="headerContent">
                            <td colspan="2">Upload Files / Reports / ID / Scanned
                                <asp:Label ID="lblupl_1" runat="server"></asp:Label></td>
                            <td colspan="2">Remarks</td>
                        </tr>
                        <tr id="Tr_File1" runat="server" visible="true">
                            <td colspan="2">1.&nbsp;
                                <asp:FileUpload ID="File1" runat="server" /><asp:LinkButton ID="LnkBtn1" OnClick="LnkBtn1_Click"
                                    runat="server" Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark1" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                        <tr id="Tr_File2" runat="server" visible="true">
                            <td colspan="2">2.&nbsp;
                                <asp:FileUpload ID="File2" runat="server" /><asp:LinkButton ID="LnkBtn2" OnClick="LnkBtn2_Click"
                                    runat="server" Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark2" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                        <tr id="Tr_File3" runat="server" visible="true">
                            <td colspan="2">3.&nbsp;
                                <asp:FileUpload ID="File3" runat="server" /><asp:LinkButton ID="LnkBtn3" runat="server"
                                    Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark3" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                        <tr id="Tr_File4" runat="server" visible="true">
                            <td colspan="2">4.&nbsp;
                                <asp:FileUpload ID="File4" runat="server" /><asp:LinkButton ID="LnkBtn4" runat="server"
                                    Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark4" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                        <tr id="Tr_File5" runat="server" visible="false">
                            <td colspan="2">5.&nbsp;
                                <asp:FileUpload ID="File5" runat="server" /><asp:LinkButton ID="LnkBtn5" runat="server"
                                    Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark5" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                        <tr id="Tr_File6" runat="server" visible="false">
                            <td colspan="2">6.&nbsp;
                                <asp:FileUpload ID="File6" runat="server" /><asp:LinkButton ID="LnkBtn6" runat="server"
                                    Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark6" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                        <tr id="Tr_File7" runat="server" visible="false">
                            <td colspan="2">7.&nbsp;
                                <asp:FileUpload ID="File7" runat="server" /><asp:LinkButton ID="LnkBtn7" runat="server"
                                    Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark7" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                        <tr id="Tr_File8" runat="server" visible="false">
                            <td colspan="2">8.&nbsp;
                                <asp:FileUpload ID="File8" runat="server" /><asp:LinkButton ID="LnkBtn8" runat="server"
                                    Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark8" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <asp:HiddenField ID="hdnCardNo" runat="server" />
                    <asp:HiddenField ID="HidTpaid" runat="server" />
                    <asp:Button ID="btnSubmit" runat="server" Text="Draft Submit" OnClientClick="return Confirmation('confirmDraft');"
                        CssClass="formbutton" Width="120px" Visible="false" OnClick="BtnSaveYes_Click" />
                    &nbsp;
                    <asp:Button ID="btnpreauthsubmit" runat="server" Text="Pre Auth Submit" CssClass="formbutton"
                        Width="120px" Visible="false" OnClick="BtnSaveYes_Click" OnClientClick="return Confirmation('confirm');" />
                    &nbsp;
                    <asp:Button runat="server" ID="BtnUnlock" Text="Unlock" CssClass="formbutton" Visible="false"
                        OnClick="BtnUnlock_Click" />
                    &nbsp;
                    <input id="Reset1" type="reset" value="Reset" style="width: 120px" class="formbutton"
                        visible="false" runat="server" onclick="Reset1_Click" />
                </td>
            </tr>
        </table>
        <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
                <br />
                <br />
                <asp:HiddenField ID="hidRefno" runat="server" />
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                <asp:PostBackTrigger ControlID="btnSubmit" />
                <asp:AsyncPostBackTrigger ControlID="btnRelRefAdd" />
                <asp:AsyncPostBackTrigger ControlID="txtempdiagnocenter" />
                <asp:AsyncPostBackTrigger ControlID="GV_RelRefNo" />
            </Triggers>
        </asp:UpdatePanel>


        <asp:Panel ID="pnlEnrolment" runat="server" Style="display: none; width: 300px;" CssClass="modalPopup">
            <div class="headerContent1">
                Enrolment Type 
            </div>
            <br />
            <span class="contentField">Enrolment Type is not available. Do you want to proceed?</span>
            <div style="text-align: center;">
                <asp:Button Text="Yes" runat="server" ID="btnEnrolmentYes" CssClass="formbutton" OnClick="BtnEnrolmentYes_Click" />
                &nbsp;
            <asp:Button Text="No" runat="server" ID="btnEnrolmentNo" CssClass="formbutton" OnClick="BtnEnrolmentNo_Click" />
                <asp:Button Text="Cancel" runat="server" ID="btnEnrolmentCancel" CssClass="formbutton" Style="display: none" />
                <input type="hidden" id="Hidden1" runat="server" />
            </div>
        </asp:Panel>
        <ajaxToolkit:ModalPopupExtender ID="ModalPopupEnrolmentType" runat="server" BackgroundCssClass="modalBackground"
            TargetControlID="Hidden1" BehaviorID="MPE4" RepositionMode="None"
            PopupControlID="pnlEnrolment" CancelControlID="btnEnrolmentCancel" PopupDragHandleControlID="pnlEnrolment" />

        <asp:Panel ID="pnlEnrolmentSave" runat="server" Style="display: none; width: 300px;" CssClass="modalPopup">
            <div class="headerContent1">
                Enrolment Type
            </div>
            <br />
            <span class="contentField">Enrolment Type is not available. Do you want to save?</span>
            <div style="text-align: center;">
                <asp:Button Text="Yes" runat="server" ID="btnSaveYes" CssClass="formbutton" OnClick="BtnSaveYes_Click" />
                &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo" CssClass="formbutton" OnClick="BtnSaveNo_Click" />
                <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel" CssClass="formbutton" Style="display: none" />
                <input type="hidden" id="Hidden2" runat="server" />
            </div>
        </asp:Panel>
        <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave" runat="server" BackgroundCssClass="modalBackground"
            TargetControlID="Hidden2" BehaviorID="MPsave" RepositionMode="None"
            PopupControlID="pnlEnrolmentSave" CancelControlID="btnSaveCancel" PopupDragHandleControlID="pnlEnrolmentSave" />

        <asp:Panel ID="pnlAadhaarSeeding" runat="server" Style="display: none; width: 300px;" CssClass="modalPopup">
            <div class="headerContent1">
                Aadhaar Seeding
            </div>
            <br />
            <span class="contentField">Aadhaar Seeding is not available. Do you want to proceed?</span>
            <div style="text-align: center;">
                <asp:Button Text="Yes" runat="server" ID="btnAadhaarSeedingYes" CssClass="formbutton" OnClick="btnAadhaarSeedingYes_Click" />
                &nbsp;
            <asp:Button Text="No" runat="server" ID="btnAadhaarSeedingNo" CssClass="formbutton" OnClick="btnAadhaarSeedingNo_Click" />
                <asp:Button Text="Cancel" runat="server" ID="btnAadhaarSeedingCancel" CssClass="formbutton" Style="display: none" />
                <input type="hidden" id="Hidden4" runat="server" />
            </div>
        </asp:Panel>
        <ajaxToolkit:ModalPopupExtender ID="ModalPopupAadhaarSeeding" runat="server" BackgroundCssClass="modalBackground"
            TargetControlID="Hidden4" BehaviorID="MPE5" RepositionMode="None"
            PopupControlID="pnlAadhaarSeeding" CancelControlID="btnAadhaarSeedingCancel" PopupDragHandleControlID="pnlAadhaarSeeding" />

        <asp:Panel ID="pnlAadhaarSeedingSave" runat="server" Style="display: none; width: 300px;" CssClass="modalPopup">
            <div class="headerContent1">
                Aadhaar Seeding
            </div>
            <br />
            <span class="contentField">Aadhaar Seeding is not available. Do you want to save?</span>
            <div style="text-align: center;">
                <asp:Button Text="Yes" runat="server" ID="btnSaveYes_AadhaarSeeding" CssClass="formbutton" OnClientClick="return showEnrolmentPopup()" OnClick="btnSaveYes_AadhaarSeeding_Click" />
                &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo_AadhaarSeeding" CssClass="formbutton" OnClick="btnSaveNo_AadhaarSeeding_Click" />
                <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel_AadhaarSeeding" CssClass="formbutton" Style="display: none" />
                <input type="hidden" id="Hidden5" runat="server" />
            </div>
        </asp:Panel>
        <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave_AadhaarSeeding" runat="server" BackgroundCssClass="modalBackground"
            TargetControlID="Hidden5" BehaviorID="MPsave_AadhaarSeeding" RepositionMode="None"
            PopupControlID="pnlAadhaarSeedingSave" CancelControlID="btnSaveCancel_AadhaarSeeding" PopupDragHandleControlID="pnlAadhaarSeedingSave" />

        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server"
            TargetControlID="UpdatePanel5">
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
                    Saving...
                </div>
                <div class="body">
                    <img src="../imagesNew/activity.gif" alt="" />
                </div>
            </div>
        </asp:Panel>
    </body>
</asp:Content>
