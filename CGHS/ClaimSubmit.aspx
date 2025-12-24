<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimSubmit.aspx.cs" Inherits="CGHS_ClaimSubmit" ValidateRequest="false" EnableEventValidation="false"  %>
<%@ Register assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" namespace="System.Web.UI" tagprefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="ClaimSubmit.aspx.cs" Inherits="CGHS_ClaimSubmit" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Online Insurance Claims Submission </title>
     <script type="text/javascript" src="../js/jquery-1.12.4.js"></script>
 <script type="text/javascript" src="../js/jquery-ui.js"></script>

 <link rel="stylesheet" href="../Js/jquery-ui.css" />
    <%--<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="../yui/build/datatable/assets/skins/sam/datatable.css" />--%>
   <%-- <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />--%>

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="../yui/build/yahoo-dom-event/yahoo-dom-event.js"></script>
    <script type="text/javascript" src="../yui/build/element/element-beta-min.js"></script>
    <script type="text/javascript" src="../yui/build/uploader/uploader-experimental.js"></script>
    <script type="text/javascript" src="../yui/build/datasource/datasource-min.js"></script>
    <script type="text/javascript" src="../yui/build/datatable/datatable-min.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../ClaimSubmit.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../js%20files/Common.js"></script>
     <script type="text/javascript" src="../js/jquery-1.12.4.js"></script>
 <script type="text/javascript" src="../js/jquery-ui.js"></script>

 <link rel="stylesheet" href="../Js/jquery-ui.css" />
    <script type="text/javascript" language="javascript" id="jscal1x">

        document.write(getCalendarStyles());
        var cal1x = new CalendarPopup("testdiv1");

    </script>
        <style type="text/css">
        body{
            font-size:14px !important;
        }
        .form-check label {
    padding-left: 7px !important;
    /* font-weight: 500 !important; */
}
        </style>
     <script type="text/javascript">
         $(function () {
             $(".date_format").datepicker({
                 buttonImage: "../images/calendar.jpg",
                 changeMonth: true,
                 changeYear: true,
                 dateFormat: "dd/mm/yy",
                 yearRange: "-100:+0"
             });

             $(".date_format").keydown(function (e) {
                 // Allow Delete key (keyCode 46)
                 return e.keyCode == 46;
             });
         });
     </script>
    <script language="javascript" type="text/javascript">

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

        //function lockKeyPress(e) {
        //    var a = e.charCode;
        //    if (a == 0) { return; }
        //    return ((a == 32));
        //}
        function UploadButtonClick() {
            $(document).ready(function () {
                // alert("Sanjeev");
                $("#btnRefreshUploads").click();
            });
        }
        function Confirmation(btn_name) {
            var etype = document.getElementById('<%=hidEnrolmentType.ClientID %>').value;
            if (btn_name == "confirm" && (etype == "0" || etype == "6")) {
                $find('MPsave').show();
                return false;
            }
            //return true;
        }
        function FinalValidate(btntype) {
            $find('MPsave').hide();
        }

        function ValidateMinute() {
            var Min = document.getElementById("<%=TxtMin.ClientID%>").value;
            if (parseInt(Min, 10) > 59) {
                document.getElementById("<%=TxtMin.ClientID%>").value = "59";
            }
        }
        function ValidateMinute_SurgeryMin() {
            var Min = document.getElementById("<%=TxtSurgeryMin.ClientID%>").value;
            if (parseInt(Min, 10) > 59) {
                document.getElementById("<%=TxtSurgeryMin.ClientID%>").value = "59";
            }
        }

        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }

        function ChangeVisibility() {
            var filetr = new Array('ftr1', 'ftr2', 'ftr3', 'ftr4', 'ftr5', 'ftr6', 'ftr7', 'ftr8', 'ftr9', 'ftr10', 'ftr10', 'ftr11', 'ftr12', 'ftr13', 'ftr14', 'ftr15', 'ftr16', 'ftr17', 'ftr18', 'ftr19', 'ftr20', 'DivClear1', 'DivClear2', 'DivClear3', 'DivClear4');
            for (var i = 0; i < filetr.length; i++) {
                document.getElementById(filetr[i]).style.display = "none";
            }
        }
        function ChangeRowVisibility(slno, fileset) {
            if (fileset == 1) {
                var trArray1 = new Array("ftr1", "ftr2", "ftr3", "ftr4", "ftr5");

                for (q = 0; q < slno; q++) {
                    document.getElementById(trArray1[q]).style.display = '';
                }
            }
            if (fileset == 2) {
                var trArray2 = new Array("ftr6", "ftr7", "ftr8", "ftr9", "ftr10");

                for (q = 0; q < slno; q++) {
                    document.getElementById(trArray2[q]).style.display = '';
                }
            }
            if (fileset == 3) {
                var trArray3 = new Array("ftr11", "ftr12", "ftr13", "ftr14", "ftr15");

                for (q = 0; q < slno; q++) {
                    document.getElementById(trArray3[q]).style.display = '';
                }
            }
            if (fileset == 4) {
                var trArray4 = new Array("ftr16", "ftr17", "ftr18", "ftr19", "ftr20");

                for (q = 0; q < slno; q++) {
                    document.getElementById(trArray4[q]).style.display = '';
                }
            }
        }
        function calculate() {
            var total = 0;
            var value1 = 0;
            var control = new Array(document.getElementById("<%=BillAmnt1.ClientID%>").value, document.getElementById("<%=BillAmnt2.ClientID%>").value, document.getElementById("<%=BillAmnt3.ClientID%>").value, document.getElementById("<%=BillAmnt4.ClientID%>").value, document.getElementById("<%=BillAmnt5.ClientID%>").value, document.getElementById("<%=BillAmnt6.ClientID%>").value, document.getElementById("<%=BillAmnt7.ClientID%>").value, document.getElementById("<%=BillAmnt8.ClientID%>").value, document.getElementById("<%=BillAmnt9.ClientID%>").value, document.getElementById("<%=BillAmnt10.ClientID%>").value, document.getElementById("<%=BillAmnt11.ClientID%>").value, document.getElementById("<%=BillAmnt12.ClientID%>").value, document.getElementById("<%=BillAmnt13.ClientID%>").value, document.getElementById("<%=BillAmnt14.ClientID%>").value, document.getElementById("<%=BillAmnt15.ClientID%>").value, document.getElementById("<%=BillAmnt16.ClientID%>").value, document.getElementById("<%=BillAmnt17.ClientID%>").value, document.getElementById("<%=BillAmnt18.ClientID%>").value, document.getElementById("<%=BillAmnt19.ClientID%>").value, document.getElementById("<%=BillAmnt20.ClientID%>").value, document.getElementById("<%=BillAmnt21.ClientID%>").value, document.getElementById("<%=BillAmnt22.ClientID%>").value, document.getElementById("<%=BillAmnt23.ClientID%>").value, document.getElementById("<%=BillAmnt24.ClientID%>").value, document.getElementById("<%=BillAmnt25.ClientID%>").value, document.getElementById("<%=BillAmnt26.ClientID%>").value, document.getElementById("<%=BillAmnt27.ClientID%>").value, document.getElementById("<%=BillAmnt28.ClientID%>").value, document.getElementById("<%=BillAmnt29.ClientID%>").value, document.getElementById("<%=BillAmnt30.ClientID%>").value, document.getElementById("<%=BillAmnt31.ClientID%>").value, document.getElementById("<%=BillAmnt32.ClientID%>").value, document.getElementById("<%=BillAmnt33.ClientID%>").value, document.getElementById("<%=BillAmnt34.ClientID%>").value, document.getElementById("<%=BillAmnt35.ClientID%>").value, document.getElementById("<%=BillAmnt36.ClientID%>").value, document.getElementById("<%=BillAmnt37.ClientID%>").value, document.getElementById("<%=BillAmnt38.ClientID%>").value, document.getElementById("<%=BillAmnt39.ClientID%>").value, document.getElementById("<%=BillAmnt40.ClientID%>").value, document.getElementById("<%=BillAmnt41.ClientID%>").value, document.getElementById("<%=BillAmnt42.ClientID%>").value, document.getElementById("<%=BillAmnt43.ClientID%>").value, document.getElementById("<%=BillAmnt44.ClientID%>").value, document.getElementById("<%=BillAmnt45.ClientID%>").value, document.getElementById("<%=BillAmnt46.ClientID%>").value, document.getElementById("<%=BillAmnt47.ClientID%>").value, document.getElementById("<%=BillAmnt48.ClientID%>").value, document.getElementById("<%=BillAmnt49.ClientID%>").value, document.getElementById("<%=BillAmnt50.ClientID%>").value, document.getElementById("<%=BillAmnt51.ClientID%>").value, document.getElementById("<%=BillAmnt52.ClientID%>").value, document.getElementById("<%=BillAmnt53.ClientID%>").value, document.getElementById("<%=BillAmnt54.ClientID%>").value, document.getElementById("<%=BillAmnt55.ClientID%>").value, document.getElementById("<%=BillAmnt56.ClientID%>").value, document.getElementById("<%=BillAmnt57.ClientID%>").value, document.getElementById("<%=BillAmnt58.ClientID%>").value, document.getElementById("<%=BillAmnt60.ClientID%>").value, document.getElementById("<%=BillAmnt61.ClientID%>").value, document.getElementById("<%=BillAmnt62.ClientID%>").value, document.getElementById("<%=BillAmnt63.ClientID%>").value, document.getElementById("<%=BillAmnt64.ClientID%>").value, document.getElementById("<%=BillAmnt65.ClientID%>").value, document.getElementById("<%=BillAmnt66.ClientID%>").value, document.getElementById("<%=BillAmnt67.ClientID%>").value, document.getElementById("<%=BillAmnt68.ClientID%>").value, document.getElementById("<%=BillAmnt69.ClientID%>").value, document.getElementById("<%=BillAmnt70.ClientID%>").value, document.getElementById("<%=BillAmnt71.ClientID%>").value, document.getElementById("<%=BillAmnt72.ClientID%>").value);
            document.getElementById("<%=TextBox163.ClientID%>").value = ClaimBillCalculate(control);
        }

        function clearTreatmentType() {
            var RB1 = document.getElementById("<%=optTreatmentType.ClientID%>");
            var radio = RB1.getElementsByTagName("input");

            if (radio[0].checked == true) {
                document.getElementById('<%=txtSurgeryDate.ClientID %>').value = "";

                document.getElementById("<%=ddlSurgeryHour.ClientID%>").selectedIndex = 0;
                document.getElementById('<%=TxtSurgeryMin.ClientID %>').value = "0";
                document.getElementById("<%=ddlSurgeryAmPm.ClientID%>").selectedIndex = 0;
            }

        }

        function validate() {
            if (document.getElementById("<%=TextPname.ClientID%>").value.length < 3) {
                alert("Enter Patient Name");
                document.getElementById("<%=TextPname.ClientID%>").focus();
                return false;
            }

            var dt = document.getElementById('<%=txtToDate.ClientID %>');
            if (dt.value.length < 3) {
                alert("Enter Discharge Date and Time");
                document.getElementById("<%=txtToDate.ClientID%>").focus();
                return false;
            }

            if (dt.value.length > 0) {
                if (isDate1(dt.value) == false) {
                    dt.focus();
                    return false;
                }
            }

            var dt1 = document.getElementById('<%=FODateTB.ClientID %>');

            if (dt1.value.length > 0) {
                if (isDate1(dt1.value) == false) {
                    dt1.focus();
                    return false;
                }
            }

            if ((dt.value.length > 0) && (dt1.value.length > 0)) {
                if (!validatedate1(dt1.value, dt.value)) {
                    alert("First Occurence Date Should be less than Discharge Date");
                    return false;
                }
            }


            if (document.getElementById('<%=txtFollowUpDate.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtFollowUpDate.ClientID %>').value) == false) {
                document.getElementById('<%=txtFollowUpDate.ClientID %>').focus();
                return false;
            }

           <%-- if (document.getElementById('<%=TxtDocName1.ClientID %>').value.length < 3) {
                alert("Please Enter Treating Doctor Name1");
                document.getElementById('<%=TxtDocName1.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=TxtDocName1.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocName1.ClientID%>").value, "Treating Doctor Name1")) {
                    return false;
                }
            }
            if (document.getElementById('<%=ddlDocDesign1.ClientID %>').value == "Select") {
                alert("Please Select Doctor Designation1");
                document.getElementById('<%=ddlDocDesign1.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtdphone1.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtdphone1.ClientID%>").value, "Doctor's Phone No1")) {
                    return false;
                }
            }
            if (document.getElementById('<%=txtregno1.ClientID %>').value.length < 3) {
                alert("Please Enter the Doctor Registration No1");
                document.getElementById('<%=txtregno1.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtregno1.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtregno1.ClientID%>").value, "Doctor Registration No")) {
                    return false;
                }
            }
            if ((document.getElementById('<%=TxtDocName2.ClientID%>').value.length > 0 || document.getElementById('<%=ddlDocDesign2.ClientID %>').value != "Select" || document.getElementById('<%=txtregno2.ClientID%>').value.length > 0)) {

                if (document.getElementById('<%=TxtDocName2.ClientID %>').value.length < 3) {
                    alert("Please Enter Treating Doctor Name 2");
                    document.getElementById('<%=TxtDocName2.ClientID %>').focus();
                    return false;
                }
                if (document.getElementById('<%=TxtDocName2.ClientID%>').value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocName2.ClientID%>").value, "Treating Doctor Name 2")) {
                        return false;
                    }
                }
                if (document.getElementById('<%=ddlDocDesign2.ClientID %>').value == "Select") {
                    alert("Please Select Doctor Designation2");
                    document.getElementById('<%=ddlDocDesign2.ClientID %>').focus();
                    return false;
                }

                if (document.getElementById('<%=txtregno2.ClientID %>').value.length < 3) {
                    alert("Please Enter the Doctor Registration No 2");
                    document.getElementById('<%=txtregno2.ClientID %>').focus();
                    return false;
                }
                if (document.getElementById('<%=txtregno2.ClientID%>').value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtregno2.ClientID%>").value, "Doctor Registration No 2")) {
                        return false;
                    }
                }
            }
            if (document.getElementById('<%=txtdphone2.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtdphone2.ClientID%>").value, "Doctor's Phone No 2")) {
                    return false;
                }
            }

            if ((document.getElementById('<%=TxtDocName3.ClientID%>').value.length > 0 || document.getElementById('<%=ddlDocDesign3.ClientID %>').value != "Select" || document.getElementById('<%=txtregno3.ClientID%>').value.length > 0)) {

                if (document.getElementById('<%=TxtDocName3.ClientID %>').value.length < 3) {
                    alert("Please Enter Treating Doctor Name 3");
                    document.getElementById('<%=TxtDocName3.ClientID %>').focus();
                    return false;
                }
                if (document.getElementById('<%=TxtDocName3.ClientID%>').value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocName3.ClientID%>").value, "Treating Doctor Name 3")) {
                        return false;
                    }
                }
                if (document.getElementById('<%=ddlDocDesign3.ClientID %>').value == "Select") {
                    alert("Please Select Doctor Designation3");
                    document.getElementById('<%=ddlDocDesign3.ClientID %>').focus();
                    return false;
                }

                if (document.getElementById('<%=txtregno3.ClientID %>').value.length < 3) {
                    alert("Please Enter the Doctor Registration No 3");
                    document.getElementById('<%=txtregno3.ClientID %>').focus();
                    return false;
                }
                if (document.getElementById('<%=txtregno3.ClientID%>').value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtregno3.ClientID%>").value, "Doctor Registration No 3")) {
                        return false;
                    }
                }
            }
            if (document.getElementById('<%=txtdphone3.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtdphone3.ClientID%>").value, "Doctor's Phone No 3")) {
                    return false;
                }
            }--%>


            //SurgeryDate Validation - 14/06/2016
            var RB1 = document.getElementById("<%=optTreatmentType.ClientID%>");
            var radio = RB1.getElementsByTagName("input");
            var label = RB1.getElementsByTagName("label");

            if (radio[0].checked == false && radio[1].checked == false) {
                alert("Please select Treatement Type");
                radio[0].focus();
                return false;
            }

            if (radio[1].checked == true) {
                var Sdt = document.getElementById('<%=txtSurgeryDate.ClientID %>');
                if (Sdt.value.length < 3) {
                    alert("Enter Surgery Date and Time");
                    document.getElementById("<%=txtSurgeryDate.ClientID%>").focus();
                    return false;
                }
            }

            //Bill Validation starts here
            if (document.getElementById("TR1").style.display != 'none') {
                if (document.getElementById("<%=Details1.ClientID%>").value.length < 3) {
                    alert("Enter Room Rent Details");
                    document.getElementById("<%=Details1.ClientID%>").focus();
                    return false;
                }

                if (document.getElementById("<%=BillAmnt1.ClientID%>").value.length < 1) {
                    alert("Enter Room Rent");
                    document.getElementById("<%=BillAmnt1.ClientID%>").focus();
                    return false;
                }
            }
            if (document.getElementById("TR2").style.display != 'none') {
                if (document.getElementById("<%=Details2.ClientID%>").value.length < 3) {
                    alert("Enter Nursing Charge Details");
                    document.getElementById("<%=Details2.ClientID%>").focus();
                    return false;
                }
                if (document.getElementById("<%=BillAmnt2.ClientID%>").value.length < 1) {
                    alert("Enter Nursing Charges");
                    document.getElementById("<%=BillAmnt2.ClientID%>").focus();
                    return false;
                }
            }

            if (document.getElementById("TR7").style.display != 'none') {

                if (document.getElementById("<%=Details7.ClientID%>").value.length < 3) {
                    alert("Enter Specialist Details");
                    document.getElementById("<%=Details7.ClientID%>").focus();
                    return false;
                }
                if (document.getElementById("<%=BillAmnt7.ClientID%>").value.length < 1) {
                    alert("Enter Specialist Charges");
                    document.getElementById("<%=BillAmnt7.ClientID%>").focus();
                    return false;
                }
            }

            if (document.getElementById("TR27").style.display != 'none') {
                if (document.getElementById("<%=Details27.ClientID%>").value.length < 3) {
                    alert("Enter Medicines/Drugs Details");
                    document.getElementById("<%=Details27.ClientID%>").focus();
                    return false;
                }
                if (document.getElementById("<%=BillAmnt27.ClientID%>").value.length < 1) {
                    alert("Enter Medicines/Drugs Charges");
                    document.getElementById("<%=BillAmnt27.ClientID%>").focus();
                    return false;
                }
            }

            //implants used validation - added by Nithya on 18/3/2014
            var RB1 = document.getElementById("<%=optImplantsUsed.ClientID%>");
            var radio = RB1.getElementsByTagName("input");
            var label = RB1.getElementsByTagName("label");

            if (radio[0].checked == false && radio[1].checked == false) {
                alert("Please select Implants Used");
                radio[0].focus();
                return false;
            }

            if (radio[0].checked == true) {
                var implantOption = document.getElementById("<%=ddlImplantsOption.ClientID%>");
                if (implantOption.selectedIndex == 0) {
                    alert("Please select Implants option");
                    implantOption.focus();
                    return false;
                }

                if (implantOption[implantOption.selectedIndex].text.toLowerCase() == "stent") {
                    var implantCount = document.getElementById("<%=ddlImplantsCount.ClientID%>");
                    if (implantCount.selectedIndex == 0) {
                        alert("Please select No of Stend Used");
                        implantCount.focus();
                        return false;
                    }

                }


                var ImplantFileCnt = 1;
                if (implantOption[implantOption.selectedIndex].text.toLowerCase() == "stent") {
                    ImplantFileCnt = document.getElementById("<%=ddlImplantsCount.ClientID%>").selectedIndex;
                }
                var imptype = new Array("<%=ddlImplantsType.ClientID%>", "<%=ddlImplantsType2.ClientID%>", "<%=ddlImplantsType3.ClientID%>", "<%=ddlImplantsType4.ClientID%>", "<%=ddlImplantsType5.ClientID%>");
                var impname = new Array("<%=txtImplantsName.ClientID%>", "<%=txtImplantsName2.ClientID%>", "<%=txtImplantsName3.ClientID%>", "<%=txtImplantsName4.ClientID%>", "<%=txtImplantsName5.ClientID%>");
                var impbarcode = new Array("<%=txtImplantsBarCodeNo.ClientID%>", "<%=txtImplantsBarCodeNo2.ClientID%>", "<%=txtImplantsBarCodeNo3.ClientID%>", "<%=txtImplantsBarCodeNo4.ClientID%>", "<%=txtImplantsBarCodeNo5.ClientID%>");
                var impexpdate = new Array("<%=txtImplantsExpiryDate.ClientID%>", "<%=txtImplantsExpiryDate2.ClientID%>", "<%=txtImplantsExpiryDate3.ClientID%>", "<%=txtImplantsExpiryDate4.ClientID%>", "<%=txtImplantsExpiryDate5.ClientID%>");
                var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
                var upld_control = new Array("<%=UploadFileImplants.ClientID%>", "<%=UploadFileImplants2.ClientID%>", "<%=UploadFileImplants3.ClientID%>", "<%=UploadFileImplants4.ClientID%>", "<%=UploadFileImplants5.ClientID%>");
                var upload_size = '<%=ViewState["upload_size"]%>';
                var upload_size_mb = Math.floor(upload_size / 1024);
                upload_size_mb = Math.floor(upload_size_mb / 1024);

                if (implantOption[implantOption.selectedIndex].text.toLowerCase() == "other implant") {
                    for (xq = 0; xq < 5; xq++) {
                        if (document.getElementById(imptype[xq]).selectedIndex != 0 || document.getElementById(impname[xq]).value.length != 0 || document.getElementById(impbarcode[xq]).value.length != 0 || document.getElementById(impexpdate[xq]).value.length != 0 || document.getElementById(upld_control[xq]).value.length > 3) {
                            if (xq > 0) {
                                ImplantFileCnt = ImplantFileCnt + 1;
                            }
                        }
                    }
                }

                for (var i = 0; i < ImplantFileCnt; i++) {
                    if (document.getElementById(imptype[i]).selectedIndex == 0) {
                        alert("Please select implants type  " + (i + 1));
                        document.getElementById(imptype[i]).focus();
                        return false;
                    }
                    if (document.getElementById(impname[i]).value.length == 0) {
                        alert("Please enter Name/Brand Name/Model " + (i + 1));
                        document.getElementById(impname[i]).focus();
                        return false;
                    }
                    if (document.getElementById(impname[i]).value.length > 0 && !chkSpecialCharsByCntrl(document.getElementById(impname[i]).value, "Name/Brand Name/Model " + (i + 1))) {
                        return false;
                    }
                    if (document.getElementById(impbarcode[i]).value.length == 0) {
                        alert("Please enter Bar Code Number" + (i + 1));
                        document.getElementById(impbarcode[i]).focus();
                        return false;
                    }
                    if (document.getElementById(impbarcode[i]).value.length > 0 && !chkSpecialCharsByCntrl(document.getElementById(impbarcode[i]).value, "Bar Code Number " + (i + 1))) {
                        return false;
                    }
                    if (document.getElementById(impexpdate[i]).value.length == 0) {
                        alert("Please enter Expiry Date" + (i + 1));
                        document.getElementById(impexpdate[i]).focus();
                        return false;
                    }

                    if (document.getElementById(impexpdate[i]).value.length > 0 && isDate1(document.getElementById(impexpdate[i]).value) == false) {
                        document.getElementById(impexpdate[i]).focus();
                        return false;
                    }

                    if (document.getElementById(impexpdate[i]).value.length > 0) {
                        var curDate = new Date();
                        var expDate = document.getElementById(impexpdate[i]).value;
                        if (expDate != '' && curDate != '' && expDate <= curDate) {
                            alert("Please ensure that the End Date is greater than or equal to the Start Date");
                            return false;
                        }
                    }

                    if (document.getElementById(upld_control[i]) && document.getElementById(upld_control[i]).value.length > 3) {
                        var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                        if (parseInt(document.getElementById(upld_control[i]).files[0].name.length) > upload_filelength) {
                            alert('The fileName ' + document.getElementById(upld_control[i]).value + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload');
                            return false;
                        }
                        if (document.getElementById(upld_control[i]).value.search(regexpr) == -1) {
                            alert("Only PDF,JPEG and JPG File Format is Allowed");
                            return false;
                        }
                        if (parseInt(document.getElementById(upld_control[i]).files[0].size) > upload_size) {
                            alert('Uploaded Bar Code Image or Sticker With Size Less Than or Equal to ' + upload_size_mb + ' MB');
                            return false;
                        }
                    }
                    else {
                        alert("Please Upload Bar Code Image or Sticker");
                        return false;
                    }
                    for (y = 0; y < ImplantFileCnt; y++) {
                        if (document.getElementById(upld_control[i]).value.length > 3 && document.getElementById(upld_control[y]).value.length > 3) {
                            if (i != y) {
                                if (document.getElementById(upld_control[i]).value.toLowerCase() == document.getElementById(upld_control[y]).value.toLowerCase()) {
                                    alert("Uploaded Bar Code Image or Sticker Name " + document.getElementById(upld_control[y]).files[0].name + " is duplicated");
                                    return false;
                                }
                            }
                        }
                    }


                }


            }
            //END radio
            //Bill Validation ends here

            var isStay = false;
   <%-- var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay.ClientID %>", "<%=hidPackage1_NoofStay.ClientID %>", "<%=hidPackage2_NoofStay.ClientID %>", "<%=hidPackage3_NoofStay.ClientID %>", "<%=hidPackage4_NoofStay.ClientID %>")--%>
            var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay.ClientID %>", "<%=hidPackage1_NoofStay.ClientID %>", "<%=hidPackage2_NoofStay.ClientID %>", "<%=hidPackage3_NoofStay.ClientID %>", "<%=hidPackage4_NoofStay.ClientID %>", "<%=hidPackage5_NoofStay.ClientID %>", "<%=hidPackage6_NoofStay.ClientID %>", "<%=hidPackage7_NoofStay.ClientID %>", "<%=hidPackage8_NoofStay.ClientID %>", "<%=hidPackage9_NoofStay.ClientID %>")
            for (i = 0; i < pkgNoofStayControl.length; i++) {
                if (document.getElementById(pkgNoofStayControl[i]).value.toLowerCase() == "yes") {
                    isStay = true;
                    break;
                }
            }

            if (isStay == true) {
                var RBD = document.getElementById("<%=optHighendDrug.ClientID%>");
                var radioD = RBD.getElementsByTagName("input");
                if (radioD[0].checked == false && radioD[1].checked == false) {
                    alert("Please select Highend Drug");
                    radioD[0].focus();
                    return false;
                }

                var RBI = document.getElementById("<%=OptInvestigation.ClientID%>");
                var radioI = RBI.getElementsByTagName("input");
                if (radioI[0].checked == false && radioI[1].checked == false) {
                    alert("Please select Highend Drug");
                    radioI[0].focus();
                    return false;
                }
            }


            if (document.getElementById("<%=TextBox163.ClientID%>").value.length < 1) {
                alert("Enter Total Bill Amount");
                document.getElementById("<%=TextBox163.ClientID%>").focus();
                return false;
            }

            var spChar = new Array("<%=TextPholder.ClientID%>","<%=TextIpop.ClientID%>","<%=TextCorp.ClientID%>","<%=TextEmployeeId.ClientID%>","<%=TextPstatus.ClientID%>","<%=TextPrincipalDiag.ClientID%>","<%=TextDiffDiag.ClientID%>","<%=TextFinalDiag.ClientID%>","<%=TextProcedurecode.ClientID%>","<%=TextProcedureDesc.ClientID%>","<%=TextBox166.ClientID%>");
            var spCharText = new Array("Employee/ Primary Insured/ Main Member Name", "Patient IP No", "Employer/Corporate", "Employee Id", " Patient Status", "Principal Diagnosis", "Differential Diagnosis", "Final Diagnosis", "Procedure Code", "Procedure description", "Provider Remarks");
            for (var i = 0; i < 11; i++) {
                if (document.getElementById(spChar[i]).value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById(spChar[i]).value, spCharText[i])) {
                        return false;
                    }
                }
            }

            var arDetails = new Array("<%=Details1.ClientID%>", "<%=Details2.ClientID%>", "<%=Details3.ClientID%>", "<%=Details4.ClientID%>", "<%=Details5.ClientID%>", "<%=Details6.ClientID%>", "<%=Details7.ClientID%>", "<%=Details8.ClientID%>", "<%=Details9.ClientID%>", "<%=Details10.ClientID%>", "<%=Details11.ClientID%>", "<%=Details12.ClientID%>", "<%=Details13.ClientID%>", "<%=Details14.ClientID%>", "<%=Details15.ClientID%>", "<%=Details16.ClientID%>", "<%=Details17.ClientID%>", "<%=Details18.ClientID%>", "<%=Details19.ClientID%>", "<%=Details20.ClientID%>", "<%=Details21.ClientID%>", "<%=Details22.ClientID%>", "<%=Details23.ClientID%>", "<%=Details24.ClientID%>", "<%=Details25.ClientID%>", "<%=Details26.ClientID%>", "<%=Details27.ClientID%>", "<%=Details28.ClientID%>", "<%=Details29.ClientID%>", "<%=Details30.ClientID%>", "<%=Details31.ClientID%>", "<%=Details32.ClientID%>", "<%=Details33.ClientID%>", "<%=Details34.ClientID%>", "<%=Details35.ClientID%>", "<%=Details36.ClientID%>", "<%=Details37.ClientID%>", "<%=Details38.ClientID%>", "<%=Details39.ClientID%>", "<%=Details40.ClientID%>", "<%=Details41.ClientID%>", "<%=Details42.ClientID%>", "<%=Details43.ClientID%>", "<%=Details44.ClientID%>", "<%=Details45.ClientID%>", "<%=Details46.ClientID%>", "<%=Details47.ClientID%>", "<%=Details48.ClientID%>", "<%=Details49.ClientID%>", "<%=Details50.ClientID%>", "<%=Details51.ClientID%>", "<%=Details52.ClientID%>", "<%=Details53.ClientID%>", "<%=Details54.ClientID%>", "<%=Details55.ClientID%>", "<%=Details56.ClientID%>", "<%=Details57.ClientID%>", "<%=Details58.ClientID%>", "<%=Details60.ClientID%>", "<%=Details61.ClientID%>", "<%=Details62.ClientID%>", "<%=Details63.ClientID%>", "<%=Details64.ClientID%>", "<%=Details65.ClientID%>", "<%=Details66.ClientID%>", "<%=Details67.ClientID%>", "<%=Details68.ClientID%>", "<%=Details69.ClientID%>", "<%=Details70.ClientID%>", "<%=Details71.ClientID%>", "<%=Details72.ClientID%>");
            for (var i = 0; i < 71; i++) {
                if (document.getElementById(arDetails[i]).value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById(arDetails[i]).value, "Details")) {
                        return false;
                    }
                }
            }

            var arBillAmt = new Array("<%=BillAmnt1.ClientID%>", "<%=BillAmnt2.ClientID%>", "<%=BillAmnt3.ClientID%>", "<%=BillAmnt4.ClientID%>", "<%=BillAmnt5.ClientID%>", "<%=BillAmnt6.ClientID%>", "<%=BillAmnt7.ClientID%>", "<%=BillAmnt8.ClientID%>", "<%=BillAmnt9.ClientID%>", "<%=BillAmnt10.ClientID%>", "<%=BillAmnt11.ClientID%>", "<%=BillAmnt12.ClientID%>", "<%=BillAmnt13.ClientID%>", "<%=BillAmnt14.ClientID%>", "<%=BillAmnt15.ClientID%>", "<%=BillAmnt16.ClientID%>", "<%=BillAmnt17.ClientID%>", "<%=BillAmnt18.ClientID%>", "<%=BillAmnt19.ClientID%>", "<%=BillAmnt20.ClientID%>", "<%=BillAmnt21.ClientID%>", "<%=BillAmnt22.ClientID%>", "<%=BillAmnt23.ClientID%>", "<%=BillAmnt24.ClientID%>", "<%=BillAmnt25.ClientID%>", "<%=BillAmnt26.ClientID%>", "<%=BillAmnt27.ClientID%>", "<%=BillAmnt28.ClientID%>", "<%=BillAmnt29.ClientID%>", "<%=BillAmnt30.ClientID%>", "<%=BillAmnt31.ClientID%>", "<%=BillAmnt32.ClientID%>", "<%=BillAmnt33.ClientID%>", "<%=BillAmnt34.ClientID%>", "<%=BillAmnt35.ClientID%>", "<%=BillAmnt36.ClientID%>", "<%=BillAmnt37.ClientID%>", "<%=BillAmnt38.ClientID%>", "<%=BillAmnt39.ClientID%>", "<%=BillAmnt40.ClientID%>", "<%=BillAmnt41.ClientID%>", "<%=BillAmnt42.ClientID%>", "<%=BillAmnt43.ClientID%>", "<%=BillAmnt44.ClientID%>", "<%=BillAmnt45.ClientID%>", "<%=BillAmnt46.ClientID%>", "<%=BillAmnt47.ClientID%>", "<%=BillAmnt48.ClientID%>", "<%=BillAmnt49.ClientID%>", "<%=BillAmnt50.ClientID%>", "<%=BillAmnt51.ClientID%>", "<%=BillAmnt52.ClientID%>", "<%=BillAmnt53.ClientID%>", "<%=BillAmnt54.ClientID%>", "<%=BillAmnt55.ClientID%>", "<%=BillAmnt56.ClientID%>", "<%=BillAmnt57.ClientID%>", "<%=BillAmnt58.ClientID%>", "<%=BillAmnt60.ClientID%>", "<%=BillAmnt61.ClientID%>", "<%=BillAmnt62.ClientID%>", "<%=BillAmnt63.ClientID%>", "<%=BillAmnt64.ClientID%>", "<%=BillAmnt65.ClientID%>", "<%=BillAmnt66.ClientID%>", "<%=BillAmnt67.ClientID%>", "<%=BillAmnt68.ClientID%>", "<%=BillAmnt69.ClientID%>", "<%=BillAmnt70.ClientID%>", "<%=BillAmnt71.ClientID%>", "<%=BillAmnt72.ClientID%>");
            for (var i = 0; i < 71; i++) {
                if (document.getElementById(arBillAmt[i]).value.length > 0) {
                    if (!isNumeric(document.getElementById(arBillAmt[i]).value, "Bill Amount")) {
                        return false;
                    }
                }
            }

            var arACharges = new Array("<%=TextBox158.ClientID%>", "<%=TextBox159.ClientID%>", "<%=TextBox160.ClientID%>", "<%=TextBox161.ClientID%>", "<%=TextBox162.ClientID%>");
            for (var i = 0; i < 5; i++) {
                if (document.getElementById(arACharges[i]).value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById(arACharges[i]).value, "Additional Charges")) {
                        return false;
                    }
                }
            }


            if (document.getElementById("<%=ddlDischargetype.ClientID%>").value == "0") {
                alert("Please Select Discharge Type");
                document.getElementById("<%=ddlDischargetype.ClientID%>").focus();
                return false;
            }

<%--var fset1 = document.getElementById('<%=hidfile1.ClientID%>').value;
 var fset2 = document.getElementById('<%=hidfile2.ClientID%>').value;
 var fset3 = document.getElementById('<%=hidfile3.ClientID%>').value;
 
 if(fset1=="" && fset2=="" && fset3=="")
 {
 alert('Please Upload File(s)');
 return false;
 }--%>


            var isStatyFlag = false;
            for (i = 0; i < pkgNoofStayControl.length; i++) {
                if (document.getElementById(pkgNoofStayControl[i]).value.toLowerCase() == "yes") {
                    isStatyFlag = true;
                    break;
                }
            }

            if (document.getElementById('<%=TxtPackage.ClientID%>')) {
                if (document.getElementById('<%=TxtPackage.ClientID%>').value != "Enter at least 3 Character of Package Name" && document.getElementById('<%=TxtPackage.ClientID%>').value != "") {
                    if (document.getElementById('<%=DdlPackageRate.ClientID %>').value == "Select") {
                        alert("Please Select Package Rate");
                        document.getElementById('<%=DdlPackageRate.ClientID %>').focus();
                        return false;
                    }
                    if (document.getElementById('<%=hidPackage_NoofStay.ClientID %>').value.toLowerCase() == "yes" && document.getElementById('<%=txtPackage_Count.ClientID %>').value == "") {
                        alert("Please Select No of stay");
                        document.getElementById('<%=txtPackage_Count.ClientID %>').focus();
                        return false;
                    }
                }
            }

            if (document.getElementById('TR_Package2')) {
                if (document.getElementById('<%=TxtPackage1.ClientID%>').value != "Enter at least 3 Character of Package Name" && document.getElementById('<%=TxtPackage1.ClientID%>').value != "") {
                    if (document.getElementById('<%=DdlPackageRat1.ClientID %>').value == "Select") {
                        alert("Please Select Package Rate");
                        document.getElementById('<%=DdlPackageRat1.ClientID %>').focus();
                        return false;
                    }
                    if (document.getElementById('<%=hidPackage1_NoofStay.ClientID %>').value.toLowerCase() == "yes" && document.getElementById('<%=txtPackage1_Count.ClientID %>').value == "") {
                        alert("Please Select No of stay");
                        document.getElementById('<%=txtPackage1_Count.ClientID %>').focus();
                        return false;
                    }
                }
            }

            if (document.getElementById('TR_Package3')) {
                if (document.getElementById('<%=TxtPackage2.ClientID%>').value != "Enter at least 3 Character of Package Name" && document.getElementById('<%=TxtPackage2.ClientID%>').value != "") {
                    if (document.getElementById('<%=DdlPackageRat2.ClientID %>').value == "Select") {
                        alert("Please Select Package Rate");
                        document.getElementById('<%=DdlPackageRat2.ClientID %>').focus();
                        return false;
                    }

                    if (document.getElementById('<%=hidPackage2_NoofStay.ClientID %>').value.toLowerCase() == "yes" && document.getElementById('<%=txtPackage2_Count.ClientID %>').value == "") {
                        alert("Please Select No of day stay");
                        document.getElementById('<%=txtPackage2_Count.ClientID %>').focus();
                        return false;
                    }
                }
            }

            if (document.getElementById('TR_Package4')) {
                if (document.getElementById('<%=TxtPackage3.ClientID%>').value != "Enter at least 3 Character of Package Name" && document.getElementById('<%=TxtPackage3.ClientID%>').value != "") {
                    if (document.getElementById('<%=DdlPackageRat3.ClientID %>').value == "Select") {
                        alert("Please Select Package Rate");
                        document.getElementById('<%=DdlPackageRat3.ClientID %>').focus();
                        return false;
                    }
                    if (document.getElementById('<%=hidPackage3_NoofStay.ClientID %>').value.toLowerCase() == "yes" && document.getElementById('<%=txtPackage3_Count.ClientID %>').value == "") {
                        alert("Please Select No of stay");
                        document.getElementById('<%=txtPackage3_Count.ClientID %>').focus();
                        return false;
                    }
                }
            }

            if (document.getElementById('TR_Package5')) {
                if (document.getElementById('<%=TxtPackage4.ClientID%>').value != "Enter at least 3 Character of Package Name" && document.getElementById('<%=TxtPackage4.ClientID%>').value != "") {
                    if (document.getElementById('<%=DdlPackageRat4.ClientID %>').value == "Select") {
                        alert("Please Select Package Rate");
                        document.getElementById('<%=DdlPackageRat4.ClientID %>').focus();
                        return false;
                    }
                    if (document.getElementById('<%=hidPackage4_NoofStay.ClientID %>').value.toLowerCase() == "yes" && document.getElementById('<%=txtPackage4_Count.ClientID %>').value == "") {
                        alert("Please Select No of stay");
                        document.getElementById('<%=txtPackage4_Count.ClientID %>').focus();
                        return false;
                    }
                }
            }

            if (document.getElementById('TR_Package6')) {
                if (document.getElementById('<%=TxtPackage5.ClientID%>').value != "Enter at least 3 Character of Package Name" && document.getElementById('<%=TxtPackage5.ClientID%>').value != "") {


                    if (document.getElementById('<%=DdlPackageRat5.ClientID %>').value == "Select") {
                        alert("Please Select Package Rate");
                        document.getElementById('<%=DdlPackageRat5.ClientID %>').focus();
                        return false;
                    }
                    if (document.getElementById('<%=hidPackage5_NoofStay.ClientID %>').value.toLowerCase() == "yes" && document.getElementById('<%=txtPackage5_Count.ClientID %>').value == "") {
                        alert("Please Select No of stay");
                        document.getElementById('<%=txtPackage5_Count.ClientID %>').focus();
                        return false;
                    }
                }
            }

            if (document.getElementById('TR_Package7')) {
                if (document.getElementById('<%=TxtPackage6.ClientID%>').value != "Enter at least 3 Character of Package Name" && document.getElementById('<%=TxtPackage6.ClientID%>').value != "") {


                    if (document.getElementById('<%=DdlPackageRat6.ClientID %>').value == "Select") {
                        alert("Please Select Package Rate");
                        document.getElementById('<%=DdlPackageRat6.ClientID %>').focus();
                        return false;
                    }
                    if (document.getElementById('<%=hidPackage6_NoofStay.ClientID %>').value.toLowerCase() == "yes" && document.getElementById('<%=txtPackage6_Count.ClientID %>').value == "") {
                        alert("Please Select No of stay");
                        document.getElementById('<%=txtPackage6_Count.ClientID %>').focus();
                        return false;
                    }
                }
            }

            if (document.getElementById('TR_Package8')) {
                if (document.getElementById('<%=TxtPackage7.ClientID%>').value != "Enter at least 3 Character of Package Name" && document.getElementById('<%=TxtPackage7.ClientID%>').value != "") {


                    if (document.getElementById('<%=DdlPackageRat7.ClientID %>').value == "Select") {
                        alert("Please Select Package Rate");
                        document.getElementById('<%=DdlPackageRat7.ClientID %>').focus();
                        return false;
                    }
                    if (document.getElementById('<%=hidPackage7_NoofStay.ClientID %>').value.toLowerCase() == "yes" && document.getElementById('<%=txtPackage7_Count.ClientID %>').value == "") {
                        alert("Please Select No of stay");
                        document.getElementById('<%=txtPackage7_Count.ClientID %>').focus();
                        return false;
                    }
                }
            }

            if (document.getElementById('TR_Package9')) {
                if (document.getElementById('<%=TxtPackage8.ClientID%>').value != "Enter at least 3 Character of Package Name" && document.getElementById('<%=TxtPackage8.ClientID%>').value != "") {


                    if (document.getElementById('<%=DdlPackageRat8.ClientID %>').value == "Select") {
                        alert("Please Select Package Rate");
                        document.getElementById('<%=DdlPackageRat8.ClientID %>').focus();
                        return false;
                    }
                    if (document.getElementById('<%=hidPackage8_NoofStay.ClientID %>').value.toLowerCase() == "yes" && document.getElementById('<%=txtPackage8_Count.ClientID %>').value == "") {
                        alert("Please Select No of stay");
                        document.getElementById('<%=txtPackage8_Count.ClientID %>').focus();
                        return false;
                    }
                }
            }

            if (document.getElementById('TR_Package10')) {
                if (document.getElementById('<%=TxtPackage9.ClientID%>').value != "Enter at least 3 Character of Package Name" && document.getElementById('<%=TxtPackage9.ClientID%>').value != "") {


                    if (document.getElementById('<%=DdlPackageRat9.ClientID %>').value == "Select") {
                        alert("Please Select Package Rate");
                        document.getElementById('<%=DdlPackageRat9.ClientID %>').focus();
                        return false;
                    }
                    if (document.getElementById('<%=hidPackage9_NoofStay.ClientID %>').value.toLowerCase() == "yes" && document.getElementById('<%=txtPackage9_Count.ClientID %>').value == "") {
                        alert("Please Select No of stay");
                        document.getElementById('<%=txtPackage9_Count.ClientID %>').focus();
                        return false;
                    }
                }
            }

            var VarPreuthAmt = document.getElementById("<%=hidpreauthamt.ClientID%>").value;
            if (parseInt(document.getElementById("<%=TextBox163.ClientID%>").value) > parseInt(VarPreuthAmt)) {
                if (document.getElementById("<%=TextBox166.ClientID%>").value.length < 3) {
                    alert("Final Bill Amount is Greater Than Preauth Approved Amount, Please Enter The Justification Remarks");
                    document.getElementById("<%=TextBox166.ClientID%>").focus();
                    return false;
                }
            }

            var spRemarks = new Array("<%=txtDischargeRemarks.ClientID%>","<%=TxtRem1.ClientID%>", "<%=TxtRem2.ClientID%>", "<%=TxtRem3.ClientID%>", "<%=TxtRem4.ClientID%>", "<%=TxtRem5.ClientID%>", "<%=TxtRem6.ClientID%>", "<%=TxtRem7.ClientID%>", "<%=TxtRem8.ClientID%>", "<%=TxtRem9.ClientID%>", "<%=TxtRem10.ClientID%>", "<%=TxtRem11.ClientID%>", "<%=TxtRem12.ClientID%>", "<%=TxtRem13.ClientID%>", "<%=TxtRem14.ClientID%>", "<%=TxtRem15.ClientID%>", "<%=TxtRem16.ClientID%>", "<%=TxtRem17.ClientID%>", "<%=TxtRem18.ClientID%>", "<%=TxtRem19.ClientID%>", "<%=TxtRem20.ClientID%>");
            var spRemarksText = new Array("Discharge Summary Remarks", "Upload Claim Reports 1", "Upload Claim Reports 2", "Upload Claim Reports 3", "Upload Claim Reports 4", "Upload Claim Reports 5", "Upload Investigation Reports 1", "Upload Investigation Reports 2", "Upload Investigation Reports 3", "Upload Investigation Reports 4", "Upload Investigation Reports 5", "Upload Bills & Prescriptions 1", "Upload Bills & Prescriptions 2", "Upload Bills & Prescriptions 3", "Upload Bills & Prescriptions 4", "Upload Bills & Prescriptions 5", "Upload Video Files 1", "Upload Video Files 2", "Upload Video Files 3", "Upload Video Files 4", "Upload Video Files 5");
            for (var i = 0; i < 20; i++) {
                if (document.getElementById(spRemarks[i]) && document.getElementById(spRemarks[i]).value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById(spRemarks[i]).value, spRemarksText[i])) {
                        return false;
                    }
                }
            }

            if (document.getElementById('<%=ftpUploadFiles1.ClientID%>').value.length < 3) {
                alert('Please Upload Discharge File');
                return false;
            }
            var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
            var control = new Array("<%=ftpUploadFiles1.ClientID%>");
            var flag = true;
            // added by karthi 28/04/2014
            var upload_size = '<%=ViewState["upload_size"]%>';
            var upload_size_mb = Math.floor(upload_size / 1024);
            upload_size_mb = Math.floor(upload_size_mb / 1024);

            for (i = 0; i < 1; i++) {
                if (document.getElementById(control[i])) {
                    if (document.getElementById(control[i]).value.length > 3) {
                        if (document.getElementById(control[i]).value.search(regexpr) == -1) {
                            flag = false;
                            break;
                        }
                        // added by karthi 28/04/2014 
                        if (parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                            //alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed ... ');
                            alert('Upload Discharge File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value);
                            return false;
                        }
                        var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                        if (parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
                            alert('The Discharge fileName ' + document.getElementById(control[i]).value + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload');
                            return false;
                        }
                    }
                }
            }

            if (!flag) {
                alert("Only PDF,JPEG and JPG File Format is Allowed");
                return false;
            }
            if (ValidateFileExtAndUpload() == false) {
                return false;
            }
            if (ValidateDuplicateFileUpload() == false) {
                return false;
            }

            if (ValidateVideoFileExtAndUpload() == false) {
                return false;
            }
            if (ValidateDuplicateVideoFileUpload() == false) {
                return false;
            }

            if (Confirmation('confirm') == false) {
                return false;
            }

            document.getElementById('<%=BtnSubmit.ClientID%>').style.display = 'none';
            setTimeout("document.getElementById('<%=BtnSubmit.ClientID%>').style.display=''", 10000);
        }

        function ValidateDuplicateFileUpload() {
            var control = new Array("<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>","<%=File4.ClientID%>","<%=File5.ClientID%>","<%=File6.ClientID%>","<%=File7.ClientID%>","<%=File8.ClientID%>","<%=File9.ClientID%>","<%=File10.ClientID%>","<%=File11.ClientID%>","<%=File12.ClientID%>","<%=File13.ClientID%>","<%=File14.ClientID%>","<%=File15.ClientID%>");
            var x = 0;
            var y = 0;
            for (x = 0; x < 15; x++) {
                for (y = 0; y < 15; y++) {
                    if (document.getElementById(control[x]).value.length > 3 && document.getElementById(control[y]).value.length > 3) {
                        if (x != y) {
                            if (document.getElementById(control[x]).value.toLowerCase() == document.getElementById(control[y]).value.toLowerCase()) {
                                //y++;
                                alert("Uploaded File Name " + document.getElementById(control[y]).files[0].name + " is Duplicated, Please check the File !!");
                                return false;
                            }
                        }
                    }
                }
            }

        }

        function ValidateDuplicateVideoFileUpload() {
            var control = new Array("<%=FileVideo1.ClientID%>","<%=FileVideo2.ClientID%>","<%=FileVideo3.ClientID%>","<%=FileVideo4.ClientID%>","<%=FileVideo5.ClientID%>");
            var x = 0;
            var y = 0;

            for (x = 0; x < 5; x++) {
                for (y = 0; y < 5; y++) {
                    if (document.getElementById(control[x]).value.length > 3 && document.getElementById(control[y]).value.length > 3) {
                        if (x != y) {
                            if (document.getElementById(control[x]).value.toLowerCase() == document.getElementById(control[y]).value.toLowerCase()) {
                                //y += 6;
                                alert("Uploaded Video File Name " + document.getElementById(control[y]).files[0].name + " is Duplicated,, Please check the File !!");
                                return false;
                            }
                        }
                    }
                }
            }

        }

        function ValidateFileExtAndUpload() {
            var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
            var flag = true;
            var control = new Array("<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>","<%=File4.ClientID%>","<%=File5.ClientID%>","<%=File6.ClientID%>","<%=File7.ClientID%>","<%=File8.ClientID%>","<%=File9.ClientID%>","<%=File10.ClientID%>","<%=File11.ClientID%>","<%=File12.ClientID%>","<%=File13.ClientID%>","<%=File14.ClientID%>","<%=File15.ClientID%>");
            var isupload = false;
            // added by karthi 28/04/2014 
            var upload_size = '<%=ViewState["upload_size"]%>';
            var upload_size_mb = Math.floor(upload_size / 1024);
            upload_size_mb = Math.floor(upload_size_mb / 1024);

            for (i = 0; i < 15; i++) {
                if (document.getElementById(control[i]).value.length > 3) {
                    // added by karthi 28/04/2014 
                    if (parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                        //alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed ... ');
                        alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                        return false;
                    }

                    var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                    if (parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
                        alert('The fileName ' + document.getElementById(control[i]).value + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload... !!');
                        return false;
                    }
                }
            }

            for (i = 0; i < 15; i++) {
                if (document.getElementById(control[i]).value.length > 3) {
                    if (document.getElementById(control[i]).value.search(regexpr) == -1) {
                        flag = false;
                        break;
                    }
                    else {
                        isupload = true;
                    }
                }
            }

            if (!flag) {
                alert("Only pdf, jpg and jpeg File Format is Allowed ");
                return false;
            }
            else if (!isupload) {
                alert("File is not uploaded. please upload Files ");
                return false;
            }
            return true;
        }


        function ValidateVideoFileExtAndUpload() {
            var regexpr = /(.AVI|.FLV|.3GP|.MP4|.WMV|.MKV|.MPG|.avi|.flv|.3gp|.mp4|.wmv|.mkv|.mpg)$/;
            var flag = true;
            var control = new Array("<%=FileVideo1.ClientID%>","<%=FileVideo2.ClientID%>","<%=FileVideo3.ClientID%>","<%=FileVideo4.ClientID%>","<%=FileVideo5.ClientID%>");
            var isupload = false;

            // added by karthi 28/04/2014 
            var upload_size = '<%=ViewState["vid_upload_size"]%>';
            var upload_size_mb = Math.floor(upload_size / 1024);
            upload_size_mb = Math.floor(upload_size_mb / 1024);

            for (i = 0; i < 5; i++) {
                if (document.getElementById(control[i]).value.length > 3) {
                    // added by karthi 28/04/2014 
                    if (parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                        //alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed ... ');
                        alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                        return false;
                    }

                    var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                    if (parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
                        alert('The fileName ' + document.getElementById(control[i]).value + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload... !!');
                        return false;
                    }
                }
            }

            for (i = 0; i < 5; i++) {
                if (document.getElementById(control[i]).value.length > 3) {
                    if (document.getElementById(control[i]).value.search(regexpr) == -1) {
                        flag = false;
                        break;
                    }
                    else {
                        isupload = true;
                    }
                }
            }
            var j = 0;

            for (i = 0; i < 5; i++) {

                if (document.getElementById(control[i]).disabled == true) {
                    j++;
                }
            }
            if (j == 5) {
                return true;
            }
            if (!flag) {
                alert("Only avi, flv, wmv, mp4, mkv, mpg and 3gp  File Format is Allowed ");
                return false;
            }

        }

        function showpre(eId, state) {
            if (e = document.getElementById(eId)) {
                if (state == null) {
                    e.style.display = (state ? 'none' : '');
                    state = e.style.display == 'none';
                }
            }
        }
        function hidecell() {
            if (document.getElementById('TR_Package2')) {
                if (document.getElementById('<%=TxtPackage1.ClientID%>').value == "Enter at least 3 Character of Package Name" || document.getElementById('<%=TxtPackage1.ClientID%>').value == "") {
                    document.getElementById('TR_Package2').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package3')) {
                if (document.getElementById('<%=TxtPackage2.ClientID%>').value == "Enter at least 3 Character of Package Name" || document.getElementById('<%=TxtPackage2.ClientID%>').value == "") {
                    document.getElementById('TR_Package3').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package4')) {
                if (document.getElementById('<%=TxtPackage3.ClientID%>').value == "Enter at least 3 Character of Package Name" || document.getElementById('<%=TxtPackage3.ClientID%>').value == "") {
                    document.getElementById('TR_Package4').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package5')) {
                if (document.getElementById('<%=TxtPackage4.ClientID%>').value == "Enter at least 3 Character of Package Name" || document.getElementById('<%=TxtPackage4.ClientID%>').value == "") {
                    document.getElementById('TR_Package5').style.display = 'none';
                }
            }

            if (document.getElementById('TR_Package6')) {
                if (document.getElementById('<%=TxtPackage5.ClientID%>').value == "Enter at least 3 Character of Package Name" || document.getElementById('<%=TxtPackage5.ClientID%>').value == "") {
                    document.getElementById('TR_Package6').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package7')) {
                if (document.getElementById('<%=TxtPackage6.ClientID%>').value == "Enter at least 3 Character of Package Name" || document.getElementById('<%=TxtPackage6.ClientID%>').value == "") {
                    document.getElementById('TR_Package7').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package8')) {
                if (document.getElementById('<%=TxtPackage7.ClientID%>').value == "Enter at least 3 Character of Package Name" || document.getElementById('<%=TxtPackage7.ClientID%>').value == "") {
                    document.getElementById('TR_Package7').style.display = 'none';
                }
            }

            if (document.getElementById('TR_Package9')) {
                if (document.getElementById('<%=TxtPackage8.ClientID%>').value == "Enter at least 3 Character of Package Name" || document.getElementById('<%=TxtPackage8.ClientID%>').value == "") {
                    document.getElementById('TR_Package9').style.display = 'none';
                }
            }
            if (document.getElementById('TR_Package10')) {
                if (document.getElementById('<%=TxtPackage9.ClientID%>').value == "Enter at least 3 Character of Package Name" || document.getElementById('<%=TxtPackage9.ClientID%>').value == "") {
                    document.getElementById('TR_Package10').style.display = 'none';
                }
            }
        }

        var isvalid = true;
        function ValidatePackageAval(control, eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            if (!(keyCode == 13 || keyCode == 9)) {
                isvalid = false;
            }
        }

        function PackageSelected(source, eventArgs) {
            var rates = eventArgs.get_value();
            var pkg = rates.split("-");
            rates = pkg[0];
            var txtid = source.get_element().id;
            var noofStay = pkg[2];
            var noofstayCount = pkg[3];
        <%--var TxtControl = new Array("TxtPackage", "TxtPackage1", "TxtPackage2", "TxtPackage3", "TxtPackage4")
        var HidControl = new Array("<%=TxtHidRebind.ClientID %>", "<%=TxtHidRebind1.ClientID %>", "<%=TxtHidRebind2.ClientID %>", "<%=TxtHidRebind3.ClientID %>", "<%=TxtHidRebind4.ClientID %>")
        var DdlControl = new Array("<%=DdlPackageRate.ClientID %>", "<%=DdlPackageRat1.ClientID %>", "<%=DdlPackageRat2.ClientID %>", "<%=DdlPackageRat3.ClientID %>", "<%=DdlPackageRat4.ClientID %>")

        var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay.ClientID %>", "<%=hidPackage1_NoofStay.ClientID %>", "<%=hidPackage2_NoofStay.ClientID %>", "<%=hidPackage3_NoofStay.ClientID %>", "<%=hidPackage4_NoofStay.ClientID %>")
        var PkgCntControl = new Array("<%=txtPackage_Count.ClientID %>", "<%=txtPackage1_Count.ClientID %>", "<%=txtPackage2_Count.ClientID %>", "<%=txtPackage3_Count.ClientID %>", "<%=txtPackage4_Count.ClientID %>");
        var PkgSubTotControl = new Array("<%=lblPackage_SubTotal.ClientID %>", "<%=lblPackage1_SubTotal.ClientID %>", "<%=lblPackage2_SubTotal.ClientID %>", "<%=lblPackage3_SubTotal.ClientID %>", "<%=lblPackage4_SubTotal.ClientID %>");
        var pkgNoofStayCountControl = new Array("<%=hidPackage_NoofStay_Count.ClientID %>", "<%=hidPackage1_NoofStay_Count.ClientID %>", "<%=hidPackage2_NoofStay_Count.ClientID %>", "<%=hidPackage3_NoofStay_Count.ClientID %>", "<%=hidPackage4_NoofStay_Count.ClientID %>")
        var txtHidstayhid = new Array("<%=txtHidstay.ClientID %>", "<%=txtHidstay1.ClientID %>", "<%=txtHidstay2.ClientID %>", "<%=txtHidstay3.ClientID %>", "<%=txtHidstay4.ClientID %>")--%>

            var TxtControl = new Array("TxtPackage", "TxtPackage1", "TxtPackage2", "TxtPackage3", "TxtPackage4", "TxtPackage5", "TxtPackage6", "TxtPackage7", "TxtPackage8", "TxtPackage9")
            var HidControl = new Array("<%=TxtHidRebind.ClientID %>", "<%=TxtHidRebind1.ClientID %>", "<%=TxtHidRebind2.ClientID %>", "<%=TxtHidRebind3.ClientID %>", "<%=TxtHidRebind4.ClientID %>", "<%=TxtHidRebind5.ClientID %>", "<%=TxtHidRebind6.ClientID %>", "<%=TxtHidRebind7.ClientID %>", "<%=TxtHidRebind8.ClientID %>", "<%=TxtHidRebind9.ClientID %>")
            var DdlControl = new Array("<%=DdlPackageRate.ClientID %>", "<%=DdlPackageRat1.ClientID %>", "<%=DdlPackageRat2.ClientID %>", "<%=DdlPackageRat3.ClientID %>", "<%=DdlPackageRat4.ClientID %>", "<%=DdlPackageRat5.ClientID %>", "<%=DdlPackageRat6.ClientID %>", "<%=DdlPackageRat7.ClientID %>", "<%=DdlPackageRat8.ClientID %>", "<%=DdlPackageRat9.ClientID %>")

            var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay.ClientID %>", "<%=hidPackage1_NoofStay.ClientID %>", "<%=hidPackage2_NoofStay.ClientID %>", "<%=hidPackage3_NoofStay.ClientID %>", "<%=hidPackage4_NoofStay.ClientID %>", "<%=hidPackage5_NoofStay.ClientID %>", "<%=hidPackage6_NoofStay.ClientID %>", "<%=hidPackage7_NoofStay.ClientID %>", "<%=hidPackage8_NoofStay.ClientID %>", "<%=hidPackage9_NoofStay.ClientID %>")
            var PkgCntControl = new Array("<%=txtPackage_Count.ClientID %>", "<%=txtPackage1_Count.ClientID %>", "<%=txtPackage2_Count.ClientID %>", "<%=txtPackage3_Count.ClientID %>", "<%=txtPackage4_Count.ClientID %>", "<%=txtPackage5_Count.ClientID %>", "<%=txtPackage6_Count.ClientID %>", "<%=txtPackage7_Count.ClientID %>", "<%=txtPackage8_Count.ClientID %>", "<%=txtPackage9_Count.ClientID %>");
            var PkgSubTotControl = new Array("<%=lblPackage_SubTotal.ClientID %>", "<%=lblPackage1_SubTotal.ClientID %>", "<%=lblPackage2_SubTotal.ClientID %>", "<%=lblPackage3_SubTotal.ClientID %>", "<%=lblPackage4_SubTotal.ClientID %>", "<%=lblPackage5_SubTotal.ClientID %>", "<%=lblPackage6_SubTotal.ClientID %>", "<%=lblPackage7_SubTotal.ClientID %>", "<%=lblPackage8_SubTotal.ClientID %>", "<%=lblPackage9_SubTotal.ClientID %>")

            var pkgNoofStayCountControl = new Array("<%=hidPackage_NoofStay_Count.ClientID %>", "<%=hidPackage1_NoofStay_Count.ClientID %>", "<%=hidPackage2_NoofStay_Count.ClientID %>", "<%=hidPackage3_NoofStay_Count.ClientID %>", "<%=hidPackage4_NoofStay_Count.ClientID %>", "<%=hidPackage5_NoofStay_Count.ClientID %>", "<%=hidPackage6_NoofStay_Count.ClientID %>", "<%=hidPackage7_NoofStay_Count.ClientID %>", "<%=hidPackage8_NoofStay_Count.ClientID %>", "<%=hidPackage9_NoofStay_Count.ClientID %>")
            var txtHidstayhid = new Array("<%=txtHidstay.ClientID %>", "<%=txtHidstay1.ClientID %>", "<%=txtHidstay2.ClientID %>", "<%=txtHidstay3.ClientID %>", "<%=txtHidstay4.ClientID %>", "<%=txtHidstay5.ClientID %>", "<%=txtHidstay6.ClientID %>", "<%=txtHidstay7.ClientID %>", "<%=txtHidstay8.ClientID %>", "<%=txtHidstay9.ClientID %>")

            for (i = 0; i < TxtControl.length; i++) {
                if (txtid == TxtControl[i]) {

                    document.getElementById(PkgCntControl[i]).value = "";
                    document.getElementById(PkgSubTotControl[i]).value = "";
                    document.getElementById(pkgNoofStayControl[i]).value = noofStay;
                    document.getElementById(pkgNoofStayCountControl[i]).value = noofstayCount;
                    document.getElementById(txtHidstayhid[i]).value = "";
                    if (noofStay.toLowerCase() == "yes") {
                        document.getElementById(PkgCntControl[i]).disabled = false;
                    }
                    else {
                        document.getElementById(PkgCntControl[i]).disabled = true;

                    }

                    document.getElementById(HidControl[i]).value = rates;
                    if (rates.length > 2) {
                        isvalid = true;
                        document.getElementById(DdlControl[i]).disabled = false;
                        var pkgRate = rates.split("|");
                        var ddl = document.getElementById(DdlControl[i]);
                        var theOption = new Option;
                        theOption.text = "Select";
                        theOption.value = "Select";
                        ddl.options[0] = theOption;
                        // ddl.options[1] = pkgRate;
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

            for (var i = 0; i < TxtControl.length; i++) {
                if (txtid == TxtControl[i]) {
                    var select = document.getElementById(PkgCntControl[i]);
                    var length = select.options.length;
                    for (var k = length - 1; k >= 0; k--) {
                        select.options[k] = null;
                    }
                    var counts = noofstayCount.split("|");
                    var countEl = document.getElementById(PkgCntControl[i]);
                    var theOption = new Option;
                    theOption.text = "Select";
                    theOption.value = "Select";
                    countEl.options[0] = theOption;

                    for (var j = 0; j < counts.length; j++) {
                        theOption = new Option;
                        theOption.text = counts[j];
                        theOption.value = counts[j];
                        countEl.options[j + 1] = theOption;

                    }

                }
            }

            var isStatyFlag = false;
            for (i = 0; i < pkgNoofStayControl.length; i++) {
                if (document.getElementById(pkgNoofStayControl[i]).value.toLowerCase() == "yes") {
                    isStatyFlag = true;
                    break;
                }
            }

            var RB1 = document.getElementById("<%=optHighendDrug.ClientID%>");
            var radio1 = RB1.getElementsByTagName("input");
            var RB2 = document.getElementById("<%=OptInvestigation.ClientID%>");
            var radio2 = RB2.getElementsByTagName("input");

            if (isStatyFlag == true) {
                radio1[0].disabled = false;
                radio1[1].disabled = false;
                radio2[0].disabled = false;
                radio2[1].disabled = false;
            }
            else {
                radio1[0].disabled = true;
                radio1[1].disabled = true;
                radio2[0].disabled = true;
                radio2[1].disabled = true;

                radio1[0].checked = false;
                radio1[1].checked = false;
                radio2[0].checked = false;
                radio2[1].checked = false;
            }
        }

        function ValidatePackagename(control, ddlcontrol, ddlpkgCntCtrl) {
            if (control.value.length > 0) {
                if (!isvalid) {
                    alert('Please Enter Valid Packagename');
                    control.value = "";
                    var theOption = new Option;
                    theOption.text = "Select";
                    theOption.value = "Select";
                    ddlcontrol.options[0] = theOption;
                    ddlcontrol.options[1] = theOption;
                    ddlpkgCntCtrl.value = "0";
                    isvalid = true;
                    CalculateTrCost();
                    return false;
                }
            }
            else {
                var theOption = new Option;
                theOption.text = "Select";
                theOption.value = "Select";
                ddlcontrol.options[0] = theOption;
                ddlcontrol.options[1] = theOption;
                ddlcontrol.disabled = true;

                ddlpkgCntCtrl.value = "0";
                ddlpkgCntCtrl.disabled = true;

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

        function GetStaycount(ddlcontrol, hidcontrol) {
            hidcontrol.value = ddlcontrol.value;
            CalculateTrCost();
        }


        function CalculateTrCost() {
       <%-- var PkgCntControl = new Array("<%=txtPackage_Count.ClientID %>", "<%=txtPackage1_Count.ClientID %>", "<%=txtPackage2_Count.ClientID %>", "<%=txtPackage3_Count.ClientID %>", "<%=txtPackage4_Count.ClientID %>");
        var PkgSubTotControl = new Array("<%=lblPackage_SubTotal.ClientID %>", "<%=lblPackage1_SubTotal.ClientID %>", "<%=lblPackage2_SubTotal.ClientID %>", "<%=lblPackage3_SubTotal.ClientID %>", "<%=lblPackage4_SubTotal.ClientID %>");
        var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay.ClientID %>", "<%=hidPackage1_NoofStay.ClientID %>", "<%=hidPackage2_NoofStay.ClientID %>", "<%=hidPackage3_NoofStay.ClientID %>", "<%=hidPackage4_NoofStay.ClientID %>")

        var DdlControl = new Array("<%=DdlPackageRate.ClientID %>", "<%=DdlPackageRat1.ClientID %>", "<%=DdlPackageRat2.ClientID %>", "<%=DdlPackageRat3.ClientID %>", "<%=DdlPackageRat4.ClientID %>")--%>

            var PkgCntControl = new Array("<%=txtPackage_Count.ClientID %>", "<%=txtPackage1_Count.ClientID %>", "<%=txtPackage2_Count.ClientID %>", "<%=txtPackage3_Count.ClientID %>", "<%=txtPackage4_Count.ClientID %>", "<%=txtPackage5_Count.ClientID %>", "<%=txtPackage6_Count.ClientID %>", "<%=txtPackage7_Count.ClientID %>", "<%=txtPackage8_Count.ClientID %>", "<%=txtPackage9_Count.ClientID %>");
            var PkgSubTotControl = new Array("<%=lblPackage_SubTotal.ClientID %>", "<%=lblPackage1_SubTotal.ClientID %>", "<%=lblPackage2_SubTotal.ClientID %>", "<%=lblPackage3_SubTotal.ClientID %>", "<%=lblPackage4_SubTotal.ClientID %>", "<%=lblPackage5_SubTotal.ClientID %>", "<%=lblPackage6_SubTotal.ClientID %>", "<%=lblPackage7_SubTotal.ClientID %>", "<%=lblPackage8_SubTotal.ClientID %>", "<%=lblPackage9_SubTotal.ClientID %>");
            var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay.ClientID %>", "<%=hidPackage1_NoofStay.ClientID %>", "<%=hidPackage2_NoofStay.ClientID %>", "<%=hidPackage3_NoofStay.ClientID %>", "<%=hidPackage4_NoofStay.ClientID %>", "<%=hidPackage5_NoofStay.ClientID %>", "<%=hidPackage6_NoofStay.ClientID %>", "<%=hidPackage7_NoofStay.ClientID %>", "<%=hidPackage8_NoofStay.ClientID %>", "<%=hidPackage9_NoofStay.ClientID %>")

            var DdlControl = new Array("<%=DdlPackageRate.ClientID %>", "<%=DdlPackageRat1.ClientID %>", "<%=DdlPackageRat2.ClientID %>", "<%=DdlPackageRat3.ClientID %>", "<%=DdlPackageRat4.ClientID %>", "<%=DdlPackageRat5.ClientID %>", "<%=DdlPackageRat6.ClientID %>", "<%=DdlPackageRat7.ClientID %>", "<%=DdlPackageRat8.ClientID %>", "<%=DdlPackageRat9.ClientID %>")

            var trcost = 0;
            for (var i = 0; i < DdlControl.length; i++) {
                if (document.getElementById(DdlControl[i])) {
                    var pkgrate = document.getElementById(DdlControl[i]).value;
                    var pkgcnt = document.getElementById(PkgCntControl[i]).value;
                    var pkgNoofStay = document.getElementById(pkgNoofStayControl[i]).value;


                    document.getElementById(PkgSubTotControl[i]).value = "";
                    if ((pkgrate.length > 1) && (pkgrate != "Select")) {
                        var subTotal = 0;
                        if (pkgNoofStay.toLowerCase() == "yes") {
                            if (pkgcnt.length > 0 && pkgcnt != "0") {
                                subTotal = parseFloat(pkgrate) * parseFloat(pkgcnt);
                            }
                        }
                        else {
                            subTotal = parseFloat(pkgrate);
                        }

                        document.getElementById(PkgSubTotControl[i]).value = subTotal
                        trcost += parseFloat(subTotal);
                    }
                }
            }
            trcost = Math.round(trcost);

            document.getElementById("txttcost").value = trcost;
        }

    </script>

    <script type="text/javascript">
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
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <div class="container-fluid" style="background: #fff; margin-top: 45px;">
   
        <%--<ajaxtoolkit:toolkitscriptmanager ID="ScriptManager1" runat="server"></ajaxtoolkit:toolkitscriptmanager>--%>
                 <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">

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
             <div class="row">
    
<header class="navbar navbar-default navbar-fixed-top" style="top: 60px; padding-bottom: 0px; margin-bottom: 20px;">
    <div class="container-fluid justify-content-center" style="width: 100%;">
        <div class="formheader-mizoram">
            <h3 style="font-weight: 700;color:#8b58c1 !important; ">Online Claims Submission Web Form: Ref ID:
         <asp:HyperLink ID="HyperLinkRefNo" runat="server" Width="210px"></asp:HyperLink></h3>
        </div>
    </div>
</header>

</div>
        <a id="a_ppnhome" href="../PPN/Hospital/UI/HospitalClaimInbox.aspx" class="formbutton" runat="server" visible="false">Home</a>
        <asp:HyperLink ID="HyperLinkRefId" Target="_blank" runat="server" Text=" PreAuth Information " CssClass="headerContent" Visible="false"></asp:HyperLink>
        <asp:Label ID="LblLockedBy" runat="server" ForeColor="red" CssClass="headerContent" Visible="false"></asp:Label>
        <asp:LinkButton ID="btnCaseWithHeld" runat="server" OnClick="btnCaseWithHeld_Click" class="headerContent" ForeColor="blue" Text="Case Withheld" Visible="false" Font-Underline="true"></asp:LinkButton>
        <div class="container-fluid">
            <div id="accordion1">
                <div class="row" runat="server">
    <div class="Table-header">
    <a data-bs-toggle="collapse" href="#collapse" class="text-white">Patient Information</a>
</div>

 </div>
                       <ajaxToolkit:AsyncFileUpload 
  ID="AsyncFileUpload2" 
ClientIDMode="Static"
  runat="server" 
  OnUploadedComplete="AsyncFileUpload1_UploadedComplete"
  UploaderStyle="Traditional"
  CompleteBackColor="Lime"
  UploadingBackColor="Yellow"
 />
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="TextPname" class="text-secondary text-uppercase fw-semibold label-colour">Patient Name</label>
                                    <asp:TextBox ID="TextPname" runat="server" CssClass="form-control" MaxLength="30" Enabled="false"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="LblPayerId_H" runat="server">URN Number</asp:Label>
                                    <asp:TextBox ID="TexTpaid" runat="server" CssClass="form-control" MaxLength="30" AutoPostBack="true" OnTextChanged="TexTpaid_TextChanged" Enabled="false"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="LblEmployee" runat="server">Employee/ Primary Insured/ Main Member Name</asp:Label>
                                    <asp:TextBox ID="TextPholder" runat="server" CssClass="form-control" MaxLength="30"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="LblTpaid_H" runat="server">Policy No./Family Card No.</asp:Label>
                                    <asp:TextBox ID="TextPolicyno" runat="server" CssClass="form-control" MaxLength="30" Enabled="false"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="lblEnrolmentTypeDesc" class="text-secondary text-uppercase fw-semibold label-colour">Enrolled Type</label>
                                    <asp:Label CssClass="form-control" ID="lblEnrolmentTypeDesc" runat="server" />
                                    <asp:HiddenField ID="hidEnrolmentType" runat="server" />
                                </div>
                                <div class="col-sm-3">
                                    <label for="lblAadhaarSeeding" class="text-secondary text-uppercase fw-semibold label-colour">Aadhaar Seeding</label>
                                    <asp:Label CssClass="form-control" ID="lblAadhaarSeeding" runat="server" />
                                    <asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
                                </div>
                                <%--Karthick Aadhar Card No on 19/01/2015--%>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="lblAadharText" runat="server" Style="width: 85%;" Visible="false"></asp:Label>
                                    <asp:Label CssClass="form-control" ID="LblAadharCardNo" runat="server" Style="width: 85%;" Visible="false"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="TextIpop" class="text-secondary text-uppercase fw-semibold label-colour">Patient IP No.</label>
                                    <asp:Button ID="BtnServiceBill" runat="server" Text="Import Bill" CssClass="btn btn-primary btn-sm" Width="100px" Visible="false" />
                                    <asp:TextBox ID="TextIpop" runat="server" CssClass="form-control" MaxLength="30"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="LblHospital" class="text-secondary text-uppercase fw-semibold label-colour">Hospital</label>
                                    <asp:Label CssClass="form-control" ID="LblHospital" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="LblEmployer" runat="server">Employer/Corporate</asp:Label>
                                    <asp:TextBox ID="TextCorp" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="Lblempid" runat="server">Employee Id</asp:Label>
                                    <asp:TextBox ID="TextEmployeeId" runat="server" CssClass="form-control" MaxLength="30"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="lblpreauth" class="text-secondary text-uppercase fw-semibold label-colour">Pre-Auth Status</label>
                                    <asp:Label CssClass="form-control" ID="lblpreauth" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="lblpreauthamt" class="text-secondary text-uppercase fw-semibold label-colour">Pre-Auth Amount</label>
                                    <asp:Label CssClass="form-control" ID="lblpreauthamt" runat="server"></asp:Label>
                                    <asp:HiddenField ID="hidpreauthamt" runat="server" />
                                </div>
                                <div class="col-sm-3">
                                    <label for="lbladmittime" class="text-secondary text-uppercase fw-semibold label-colour">Admission Date and Time</label>
                                    <asp:Label CssClass="form-control" ID="lbladmittime" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="FODateTB" class="text-secondary text-uppercase fw-semibold label-colour">First Occurence Date</label>
                                    <div class="input-group">
                                        <asp:TextBox ID="FODateTB" runat="server" CssClass="form-control" MaxLength="10" onkeypress="return false"></asp:TextBox>
                                        <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=FODateTB.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                            <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3" id="Div_AdmissionDate" runat="server">
    <label class="form-label small"  runat="server">Discharge Date/Time</label><sup style="color: red;">*</sup>

    <div class="d-flex align-items-center flex-wrap gap-2">
        <!-- Date Input -->
        <input id="txtToDate" runat="server" type="text"
            class="date_format form-control form-control-sm"
            style="width: 110px;" readonly="readonly" />
        <%--<img src="../images/calendar.jpg" alt="Calendar Icon" class="datepicker-icon"
            onclick="$('#<%= txtToDate.ClientID %>').datepicker('show');" style="width: 25px; height: 25px;" />--%>
        <asp:DropDownList ID="ddlhour" runat="server" CssClass="form-select form-select-sm"
            Width="45px" Style="height: 30px; font-size: 13px; padding: 2px 6px;">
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
        </asp:DropDownList>
        <!-- Minute Textbox -->
        <asp:TextBox ID="TxtMin" MaxLength="2" Text="0" runat="server" onkeypress="return isNumberKey(event)" CssClass="form-control form-control-sm"
            Style="height: 30px; font-size: 13px; padding: 2px 6px;" Width="30px"></asp:TextBox>
        <%--   <ajaxToolkit:NumericUpDownExtender ID="NumericUpDownExtender1" runat="server" Step="1" TargetControlID="TxtMin" Minimum="0" Maximum="59" Width="30" Tag="1" />--%>

        <!-- AM/PM Dropdown -->
        <asp:DropDownList ID="ddlampm" runat="server"
            CssClass="form-select form-select-sm"
            Style="height: 30px; font-size: 13px; padding: 2px 6px;" Width="50px">
            <asp:ListItem>AM</asp:ListItem>
            <asp:ListItem>PM</asp:ListItem>
        </asp:DropDownList>
    </div>


</div>
                                <%--<div class="col-sm-3">
                                    <label for="txtToDate" class="text-secondary text-uppercase fw-semibold label-colour">Discharge Date and Time<sup style="color: red">*</sup></label>
                                    <div class="input-group">
                                        <input id="txtToDate" runat="server" class="form-control" style="width: 70px;" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
                                        <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                            <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff; margin-top: -360px;"></div>
                                        <asp:DropDownList ID="ddlhour" runat="server" CssClass="form-select small">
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
                                        </asp:DropDownList><asp:TextBox ID="TxtMin" MaxLength="2" Text="0" runat="server" onkeypress="return isNumberKey(event)" CssClass="form-control"></asp:TextBox>
                                        <ajaxToolkit:NumericUpDownExtender ID="NUD1" runat="server" Step="1" TargetControlID="TxtMin" Minimum="0" Maximum="59" Width="39" Tag="1" />
                                        <asp:DropDownList ID="ddlampm" runat="server" CssClass="form-select small">
                                            <asp:ListItem>AM</asp:ListItem>
                                            <asp:ListItem>PM</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>--%>
                                <div class="col-sm-3">
                                    <label for="TextPstatus" class="text-secondary text-uppercase fw-semibold label-colour">Patient Status</label>
                                    <asp:TextBox ID="TextPstatus" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="txtFollowUpDate" class="text-secondary text-uppercase fw-semibold label-colour">FollowUp Date</label>
                                    <div class="input-group">
                                        <input id="txtFollowUpDate" runat="server" class="form-control" onkeypress="return false" type="text" onchange='date1()' enableviewstate="true" maxlength="10" />
                                        <a id="anchorFollowup" onclick="cal1x.select(document.getElementById('<%=txtFollowUpDate.ClientID%>'),'anchorFollowup','dd/MM/yyyy'); return false;">
                                            <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <label for="lblFirstSubmitTime" class="text-secondary text-uppercase fw-semibold label-colour">First Submission Time</label>
                                    <asp:Label CssClass="form-control" ID="lblFirstSubmitTime" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3">
                                    <label for="LblPayerZone" class="text-secondary text-uppercase fw-semibold label-colour">
                                        Payer Zone</label>
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="LblPayerZone" runat="server"></asp:Label>
                                    <asp:HiddenField ID="hidTotalClaimAmount" runat="server" Value="0"></asp:HiddenField>
                                </div>
                                <div class="col-sm-3">
                                    <label for="lblage" class="text-secondary text-uppercase fw-semibold label-colour">
                                        Age</label>
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="lblage" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="lblsex" class="text-secondary text-uppercase fw-semibold label-colour">
                                        Sex</label>
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="lblsex" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="lblDateOfBirth" class="text-secondary text-uppercase fw-semibold label-colour">
                                        Date of Birth of the Member</label>
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="lblDateOfBirth" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3">
                                    <label for="lbladdr" class="text-secondary text-uppercase fw-semibold label-colour">Address</label>
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="lbladdr" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3"></div>
                                <div class="col-sm-3"></div>
                            </div>
                            <div class="row" id="TR_Village" runat="server" style="display: none">
                                <div class="col-sm-3">
                                    <label for="LblVillage" class="text-secondary text-uppercase fw-semibold label-colour">Village</label>
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="LblVillage" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="LblDistrict" class="text-secondary text-uppercase fw-semibold label-colour">District</label>
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="LblDistrict" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3">
                                    <label for="LblCity" class="text-secondary text-uppercase fw-semibold label-colour">City/ Taluk</label>
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="LblCity" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="LblPostalCode" class="text-secondary text-uppercase fw-semibold label-colour">Pincode</label>
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="LblPostalCode" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="lblmobile" class="text-secondary text-uppercase fw-semibold label-colour">Mobile No.</label>
                                    <asp:Label CssClass="text-secondary text-uppercase fw-semibold label-colour" ID="lblmobile" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3"></div>
                            </div>
                            <br />
                            <div class="row" id="Tr_doctordetails" runat="server" style="display:none;">
                                <div class="col-sm-12">
                                    <%--<asp:UpdatePanel id="UpdatePanel_implants" runat="server" UpdateMode="Conditional" >
 <contenttemplate>--%>
                                    <table class="gridView" id="tr_doctordesc" runat="server">
                                        <thead>
                                            <tr>
                                                <th>No.
                                                </th>
                                                <th>Treating Doctor (Dr.)<sup style="color: red">*</sup></th>
                                                <th>Doctors Specialization<sup style="color: red">*</sup></th>
                                                <th>Doctor Registration No.<sup style="color: red">*</sup></th>
                                                <th>Doctor&#39;s Phone No.</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr id="tr_doctor1" runat="server">
                                                <td>1.</td>
                                                <td>
                                                    <asp:TextBox ID="TxtDocName1" runat="server" CssClass="form-control" MaxLength="30"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlDocDesign1" runat="server" CssClass="form-select small"></asp:DropDownList>
                                                </td>
                                                <td>
                                                    <input id="txtregno1" type="text" runat="server" class="form-control" maxlength="20" />
                                                </td>
                                                <td>
                                                    <input id="txtdphone1" type="text" runat="server" class="form-control" maxlength="15" />
                                                </td>
                                            </tr>
                                            <tr id="tr_doctor2" runat="server">
                                                <td>2.
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="TxtDocName2" runat="server" CssClass="form-control" MaxLength="30"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlDocDesign2" runat="server" CssClass="form-select small"></asp:DropDownList>
                                                </td>
                                                <td>
                                                    <input id="txtregno2" type="text" runat="server" class="form-control" maxlength="20" />
                                                </td>
                                                <td>
                                                    <input id="txtdphone2" type="text" runat="server" class="form-control" maxlength="15" />
                                                </td>
                                            </tr>
                                            <tr id="tr_doctor3" runat="server">
                                                <td>3.
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="TxtDocName3" runat="server" CssClass="form-control" MaxLength="200"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlDocDesign3" runat="server" CssClass="form-select small"></asp:DropDownList>
                                                </td>
                                                <td>
                                                    <input id="txtregno3" type="text" runat="server" class="form-control" maxlength="20" />
                                                </td>
                                                <td>
                                                    <input id="txtdphone3" type="text" runat="server" class="form-control" maxlength="15" />
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                    <%-- </contenttemplate>
 <Triggers>
     <asp:asyncPostBackTrigger ControlID="optImplantsUsed" /> 
     <asp:asyncPostBackTrigger ControlID="ddlImplantsOption" /> 
     <asp:asyncPostBackTrigger ControlID="ddlImplantsCount" /> 
     <asp:PostBackTrigger ControlID="BtnSaveYes" /> 
 </Triggers>
 </asp:UpdatePanel>--%>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6">
                                    <label for="optTreatmentType" class="text-secondary text-uppercase fw-semibold label-colour">Treatment Type<sup style="color: red">*</sup></label>
                                    <asp:RadioButtonList ID="optTreatmentType" class="form-check small" runat="server" RepeatDirection="Horizontal" onclick="clearTreatmentType()">
                                        <asp:ListItem Value="M">Medical Management</asp:ListItem>
                                        <asp:ListItem Value="S">Surgical Management</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="txtSurgeryDate" class="text-secondary text-uppercase fw-semibold label-colour">Surgery Date and Time</label>
                                    <div class="input-group">
                                        <input id="txtSurgeryDate" runat="server" class="form-control" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
                                        <a id="anchor2S" onclick="cal1x.select(document.getElementById('<%=txtSurgeryDate.ClientID%>'),'anchor2S','dd/MM/yyyy'); return false;">
                                            <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                        <div id="DivSurgery" style="visibility: hidden; position: absolute; background-color: #f8f8ff;"></div>
                                        <asp:DropDownList ID="ddlSurgeryHour" runat="server" CssClass="form-select small">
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
                                        </asp:DropDownList><asp:TextBox ID="TxtSurgeryMin" MaxLength="2" Text="0" runat="server" onkeypress="return isNumberKey(event)" onchange="ValidateMinute_SurgeryMin()" CssClass="form-control"></asp:TextBox>
                                        <ajaxToolkit:NumericUpDownExtender ID="NUD_Surgery" runat="server" Step="1" TargetControlID="TxtSurgeryMin" Minimum="0" Maximum="59" Width="39" Tag="1" />
                                        <asp:DropDownList ID="ddlSurgeryAmPm" runat="server" CssClass="form-select small">
                                            <asp:ListItem>AM</asp:ListItem>
                                            <asp:ListItem>PM</asp:ListItem>
                                        </asp:DropDownList>

                                    </div>
                                </div>
                            </div>


                                                                          



                            <div class="row" id="TR_CommteAppFile" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <label for="lnkCommteAppFile" class="text-secondary text-uppercase fw-semibold label-colour">Upload Commite Approved File</label>
                                    <asp:LinkButton ID="lnkCommteAppFile" runat="server" OnClick="lnkCommteAppFile_Click"></asp:LinkButton>
                                    <asp:HiddenField ID="hidCommteAppFile" runat="server" Value="1" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <label for="TextPrincipalDiag" class="text-secondary text-uppercase fw-semibold label-colour">Principal Diagnosis</label>
                                    <asp:TextBox ID="TextPrincipalDiag" runat="server" CssClass="form-control" TextMode="MultiLine" MaxLength="2000" Rows="3"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row" id="TR_Diff1" runat="server">
                                <div class="col-sm-12">
                                    <label for="TextDiffDiag" class="text-secondary text-uppercase fw-semibold label-colour">Differential Diagnosis</label>
                                    <asp:TextBox ID="TextDiffDiag" runat="server" CssClass="form-control" TextMode="MultiLine" MaxLength="2000" Rows="3"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <label for="TextFinalDiag" class="text-secondary text-uppercase fw-semibold label-colour">Final Diagnosis</label>
                                    <asp:TextBox ID="TextFinalDiag" runat="server" CssClass="form-control" TextMode="MultiLine" MaxLength="2000" Rows="3"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="TextProcedurecode" class="text-secondary text-uppercase fw-semibold label-colour">Procedure Code</label>
                                    <asp:TextBox ID="TextProcedurecode" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="TextPatientPaid" class="text-secondary text-uppercase fw-semibold label-colour">Patient Paid Amount</label>
                                    <asp:TextBox ID="TextPatientPaid" runat="server" CssClass="form-control" MaxLength="12"></asp:TextBox>
                                </div>
                                <div class="col-sm-6">
                                    <label for="TextProcedureDesc" class="text-secondary text-uppercase fw-semibold label-colour">Procedure description</label>
                                    <asp:TextBox ID="TextProcedureDesc" runat="server" CssClass="form-control" MaxLength="1000"></asp:TextBox>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12">
                                    <div class="card-header">
                                        NK-48
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="text-secondary text-uppercase fw-semibold label-colour">Beneficiary is treated under NK-48</label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="text-secondary text-uppercase fw-semibold label-colour">Ref NO</label>
                                    <asp:Label CssClass="form-control" ID="NK48RefNo" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="optImplantsUsed" class="text-secondary text-uppercase fw-semibold label-colour">Implants used<sup style="color: red">*</sup></label>
                                    <asp:RadioButtonList ID="optImplantsUsed" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="optImplantsUsed_SelectedIndexChanged" CssClass="form-check small">
                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                        <asp:ListItem Value="N">No</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <asp:UpdatePanel ID="UpdatePanel_implantsType" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="row">

                                            <div class="col-sm-3" id="tbl_ImplantsOption" runat="server" visible="false">
                                                <label for="ddlImplantsOption" class="text-secondary text-uppercase fw-semibold label-colour">Implants Option<sup style="color: red">*</sup></label>
                                                <asp:DropDownList ID="ddlImplantsOption" runat="server" CssClass="form-select small" AutoPostBack="true" OnSelectedIndexChanged="ddlImplantsOption_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                            <div class="col-sm-3" id="tbl_ImplantsStent" runat="server" visible="false">
                                                <label for="ddlImplantsCount" class="text-secondary text-uppercase fw-semibold label-colour">No of Stend Used<sup style="color: red">*</sup></label>
                                                <asp:DropDownList ID="ddlImplantsCount" runat="server" CssClass="form-select small" AutoPostBack="true" OnSelectedIndexChanged="ddlImplantsCount_SelectedIndexChanged">
                                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                                    <asp:ListItem Value="1">1</asp:ListItem>
                                                    <asp:ListItem Value="2">2</asp:ListItem>
                                                    <asp:ListItem Value="3">3</asp:ListItem>
                                                    <asp:ListItem Value="4">4</asp:ListItem>
                                                    <asp:ListItem Value="5">5</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="optImplantsUsed" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                            <div class="row" id="Tr59" runat="server">
                                <div class="col-sm-12">
                                    <asp:UpdatePanel ID="UpdatePanel_implants" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <table class="gridView">
                                                <thead>
                                                    <tr id="tr_implants" runat="server" visible="false">
                                                        <th>Implants Type<sup style="color: red">*</sup></th>
                                                        <th align="center">Name/Brand Name/Model<sup style="color: red">*</sup></th>
                                                        <th align="center">Bar Code Number<sup style="color: red">*</sup></th>
                                                        <th>Expiry Date<sup style="color: red">*</sup></th>
                                                        <th align="center">Upload Bar Code Image or Sticker (pdf/jpeg)<sup style="color: red">*</sup></th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <tr id="tr_implants1" runat="server" visible="false">
                                                        <td>
                                                            <asp:DropDownList ID="ddlImplantsType" runat="server" CssClass="form-control"></asp:DropDownList></td>
                                                        <td>
                                                            <asp:TextBox ID="txtImplantsName" runat="server" CssClass="form-control" MaxLength="200"></asp:TextBox></td>
                                                        <td>
                                                            <asp:TextBox ID="txtImplantsBarCodeNo" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox></td>
                                                        <td>
                                                            <div class="input-group">
                                                                <asp:TextBox ID="txtImplantsExpiryDate" runat="server" MaxLength="10" onkeypress="return false" CssClass="form-control" />
                                                                <a id="anchorImplant" onclick="cal1x.select(document.getElementById('<%=txtImplantsExpiryDate.ClientID%>'),'anchorImplant','dd/MM/yyyy'); return false;">
                                                                    <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <asp:FileUpload ID="UploadFileImplants" runat="server" CssClass="form-control" /></td>
                                                    </tr>
                                                    <tr id="tr_implants2" runat="server" visible="false">
                                                        <td>
                                                            <asp:DropDownList ID="ddlImplantsType2" runat="server" CssClass="form-control"></asp:DropDownList></td>
                                                        <td>
                                                            <asp:TextBox ID="txtImplantsName2" runat="server" CssClass="form-control" MaxLength="200"></asp:TextBox></td>
                                                        <td>
                                                            <asp:TextBox ID="txtImplantsBarCodeNo2" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox></td>
                                                        <td>
                                                            <div class="input-group">
                                                                <asp:TextBox ID="txtImplantsExpiryDate2" runat="server" MaxLength="10" onkeypress="return false" CssClass="form-control" />
                                                                <a id="anchorImplant2" onclick="cal1x.select(document.getElementById('<%=txtImplantsExpiryDate2.ClientID%>'),'anchorImplant2','dd/MM/yyyy'); return false;">
                                                                    <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <asp:FileUpload ID="UploadFileImplants2" runat="server" CssClass="form-control" /></td>
                                                    </tr>
                                                    <tr id="tr_implants3" runat="server" visible="false">
                                                        <td>
                                                            <asp:DropDownList ID="ddlImplantsType3" runat="server" CssClass="form-control"></asp:DropDownList></td>
                                                        <td>
                                                            <asp:TextBox ID="txtImplantsName3" runat="server" CssClass="form-control" MaxLength="200"></asp:TextBox></td>
                                                        <td>
                                                            <asp:TextBox ID="txtImplantsBarCodeNo3" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox></td>
                                                        <td>
                                                            <div class="input-group">
                                                                <asp:TextBox ID="txtImplantsExpiryDate3" runat="server" MaxLength="10" onkeypress="return false" CssClass="form-control" />
                                                                <a id="anchorImplant3" onclick="cal1x.select(document.getElementById('<%=txtImplantsExpiryDate3.ClientID%>'),'anchorImplant3','dd/MM/yyyy'); return false;">
                                                                    <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <asp:FileUpload ID="UploadFileImplants3" runat="server" CssClass="form-control" /></td>
                                                    </tr>
                                                    <tr id="tr_implants4" runat="server" visible="false">
                                                        <td>
                                                            <asp:DropDownList ID="ddlImplantsType4" runat="server" CssClass="form-control"></asp:DropDownList></td>
                                                        <td>
                                                            <asp:TextBox ID="txtImplantsName4" runat="server" CssClass="form-control" MaxLength="200"></asp:TextBox></td>
                                                        <td>
                                                            <asp:TextBox ID="txtImplantsBarCodeNo4" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox></td>
                                                        <td>
                                                            <div class="input-group">
                                                                <asp:TextBox ID="txtImplantsExpiryDate4" runat="server" MaxLength="10" onkeypress="return false" CssClass="form-control" />
                                                                <a id="anchorImplant4" onclick="cal1x.select(document.getElementById('<%=txtImplantsExpiryDate4.ClientID%>'),'anchorImplant4','dd/MM/yyyy'); return false;">
                                                                    <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <asp:FileUpload ID="UploadFileImplants4" runat="server" CssClass="form-control" /></td>
                                                    </tr>
                                                    <tr id="tr_implants5" runat="server" visible="false">
                                                        <td>
                                                            <asp:DropDownList ID="ddlImplantsType5" runat="server" CssClass="form-control"></asp:DropDownList></td>
                                                        <td>
                                                            <asp:TextBox ID="txtImplantsName5" runat="server" CssClass="form-control" MaxLength="200"></asp:TextBox></td>
                                                        <td>
                                                            <asp:TextBox ID="txtImplantsBarCodeNo5" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox></td>
                                                        <td>
                                                            <div class="input-group">
                                                                <asp:TextBox ID="txtImplantsExpiryDate5" runat="server" MaxLength="10" onkeypress="return false" CssClass="form-control" />
                                                                <a id="anchorImplant5" onclick="cal1x.select(document.getElementById('<%=txtImplantsExpiryDate5.ClientID%>'),'anchorImplant5','dd/MM/yyyy'); return false;">
                                                                    <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <asp:FileUpload ID="UploadFileImplants5" runat="server" CssClass="form-control" /></td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="optImplantsUsed" />
                                            <asp:AsyncPostBackTrigger ControlID="ddlImplantsOption" />
                                            <asp:AsyncPostBackTrigger ControlID="ddlImplantsCount" />
                                            <asp:PostBackTrigger ControlID="BtnSaveYes" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="row" id="tr_Service" runat="server">
                                <div class="col-sm-12">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <table id="Service" runat="server" class="gridView">
                                                <thead>
                                                    <tr>
                                                        <td colspan="4" class="card-header">Detailed Services & Billing Break Up
                                                        </td>
                                                    </tr>
                                                    <tr class="headerContent">
                                                        <th>Service Description</th>
                                                        <th>Details</th>
                                                        <th>Bill Amount<sup style="color: red">*</sup></th>
                                                        <th>Is Part of Package<sup style="color: red">*</sup></th>
                                                    </tr>
                                                </thead>
                                                <tr id="TR_HD1" runat="server">
                                                    <td colspan="4" class="card-header">Hospital / Nursing Home Charges
                                                    </td>
                                                </tr>
                                                <tr id="TR1" runat="server">
                                                    <td>Room Rent<sup style="color: red">*</sup></td>
                                                    <td>
                                                        <asp:TextBox ID="Details1" runat="server" CssClass="form-control" TextMode="MultiLine" MaxLength="300"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt1" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl1" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR2" runat="server">
                                                    <td>Nursing Charges<sup style="color: red">*</sup></td>
                                                    <td>
                                                        <asp:TextBox ID="Details2" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt2" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl2" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR3" runat="server">
                                                    <td>ICU Charges</td>
                                                    <td>
                                                        <asp:TextBox ID="Details3" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt3" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl3" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR4" runat="server">
                                                    <td>ICU Nursing Charges</td>
                                                    <td>
                                                        <asp:TextBox ID="Details4" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt4" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl4" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR5" runat="server">
                                                    <td>Labour Room Charges</td>
                                                    <td>
                                                        <asp:TextBox ID="Details5" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt5" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl5" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR6" runat="server">
                                                    <td>Post operative Charges</td>
                                                    <td>
                                                        <asp:TextBox ID="Details6" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt6" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl6" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr>
                                                    <td>&nbsp;</td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                </tr>
                                                <tr id="TR_HD2" runat="server">
                                                    <td colspan="4" class="card-header">Consultant Charges
                                                    </td>
                                                </tr>
                                                <tr id="TR7" runat="server">
                                                    <td>Specialist<sup style="color: red">*</sup></td>
                                                    <td>
                                                        <asp:TextBox ID="Details7" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt7" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl7" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR8" runat="server">
                                                    <td>Visit Charges</td>
                                                    <td>
                                                        <asp:TextBox ID="Details8" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt8" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl8" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR9" runat="server">
                                                    <td>DMO Charges</td>
                                                    <td>
                                                        <asp:TextBox ID="Details9" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt9" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl9" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR10" runat="server">
                                                    <td>Medical Attendance</td>
                                                    <td>
                                                        <asp:TextBox ID="Details10" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt10" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl10" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR11" runat="server">
                                                    <td>Duty Doctors</td>
                                                    <td>
                                                        <asp:TextBox ID="Details11" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt11" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl11" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR12" runat="server">
                                                    <td>Surgeon Charges</td>
                                                    <td>
                                                        <asp:TextBox ID="Details12" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt12" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl12" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR13" runat="server">
                                                    <td>Asistant Surgeon</td>
                                                    <td>
                                                        <asp:TextBox ID="Details13" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt13" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl13" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR14" runat="server">
                                                    <td>Anaesthaetist Charges</td>
                                                    <td>
                                                        <asp:TextBox ID="Details14" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt14" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl14" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR15" runat="server">
                                                    <td>Other Consultation Charges</td>
                                                    <td>
                                                        <asp:TextBox ID="Details15" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt15" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl15" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                </tr>
                                                <tr id="TR_LabCharges" runat="server">
                                                    <td colspan="4" class="card-header">Investigation / Lab Charges
                                                    </td>
                                                </tr>

                                                <tr id="TR16" runat="server">
                                                    <td>X-Ray</td>
                                                    <td>
                                                        <asp:TextBox ID="Details16" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt16" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl16" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR17" runat="server">
                                                    <td>ECG</td>
                                                    <td>
                                                        <asp:TextBox ID="Details17" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt17" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl17" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR18" runat="server">
                                                    <td>USG</td>
                                                    <td>
                                                        <asp:TextBox ID="Details18" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt18" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl18" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR19" runat="server">
                                                    <td>MRI/CT/PET</td>
                                                    <td>
                                                        <asp:TextBox ID="Details19" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt19" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl19" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR20" runat="server">
                                                    <td>HPE</td>
                                                    <td>
                                                        <asp:TextBox ID="Details20" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt20" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl20" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR21" runat="server">
                                                    <td>LAB</td>
                                                    <td>
                                                        <asp:TextBox ID="Details21" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt21" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl21" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR22" runat="server">
                                                    <td>Biochemistry</td>
                                                    <td>
                                                        <asp:TextBox ID="Details22" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt22" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl22" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR23" runat="server">
                                                    <td>Haematology</td>
                                                    <td>
                                                        <asp:TextBox ID="Details23" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt23" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl23" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR24" runat="server">
                                                    <td>Microbiology</td>
                                                    <td>
                                                        <asp:TextBox ID="Details24" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt24" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl24" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR25" runat="server">
                                                    <td>Other Diagnostic Materials</td>
                                                    <td>
                                                        <asp:TextBox ID="Details25" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt25" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl25" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                </tr>
                                                <tr id="TR_Pharma" runat="server">
                                                    <td colspan="4" class="card-header">Pharmary / Medicine Charges
                                                    </td>
                                                </tr>
                                                <tr id="TR26" runat="server">
                                                    <td>Blood Charges</td>
                                                    <td>
                                                        <asp:TextBox ID="Details26" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt26" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl26" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR27" runat="server">
                                                    <td>Medicines/Drugs<sup style="color: red">*</sup></td>
                                                    <td>
                                                        <asp:TextBox ID="Details27" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt27" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl27" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR28" runat="server">
                                                    <td>OT Consumables</td>
                                                    <td>
                                                        <asp:TextBox ID="Details28" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt28" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl28" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR29" runat="server">
                                                    <td>Consumables</td>
                                                    <td>
                                                        <asp:TextBox ID="Details29" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt29" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl29" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR30" runat="server">
                                                    <td>Implants</td>
                                                    <td>
                                                        <asp:TextBox ID="Details30" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt30" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl30" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR31" runat="server">
                                                    <td>Miscellaneous Pharmacy Bills</td>
                                                    <td>
                                                        <asp:TextBox ID="Details31" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt31" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl31" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR32" runat="server">
                                                    <td>Artificial Limbs</td>
                                                    <td>
                                                        <asp:TextBox ID="Details32" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt32" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl32" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR33" runat="server">
                                                    <td>External Durable Appliances</td>
                                                    <td>
                                                        <asp:TextBox ID="Details33" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt33" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl33" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr id="TR34" runat="server">
                                                    <td>IV Fluids</td>
                                                    <td>
                                                        <asp:TextBox ID="Details34" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                    <td>
                                                        <asp:TextBox ID="BillAmnt34" runat="server" MaxLength="12"></asp:TextBox></td>
                                                    <td>
                                                        <asp:RadioButtonList ID="Rbl34" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem>Yes</asp:ListItem>
                                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                                        </asp:RadioButtonList></td>
                                                </tr>
                                                <tr>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                </tr>
                                                <tr id="TR_Surgery_MiscCharges" runat="server">
                                                    <td colspan="4">
                                                        <table style="width: 100%" id="MiscService" runat="server">
                                                            <tr id="TR_HD3" runat="server">
                                                                <td colspan="4" class="card-header" style="height: 22px">Surgery Charges
                                                                </td>
                                                            </tr>
                                                            <tr id="TR35" runat="server">
                                                                <td style="width: 25%;">Operation Charges</td>
                                                                <td style="width: 25%;">
                                                                    <asp:TextBox ID="Details35" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                                <td style="width: 25%;">
                                                                    <asp:TextBox ID="BillAmnt35" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td style="width: 25%;">
                                                                    <asp:RadioButtonList ID="Rbl35" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR36" runat="server">
                                                                <td>Instrument Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details36" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt36" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl36" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR37" runat="server">
                                                                <td>Surgery Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details37" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt37" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl37" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR38" runat="server">
                                                                <td>OT Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details38" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt38" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl38" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR39" runat="server">
                                                                <td>Other Surgical Items</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details39" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt39" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl39" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr>
                                                                <td></td>
                                                                <td></td>
                                                                <td></td>
                                                                <td></td>
                                                            </tr>
                                                            <tr id="TR_HD4" runat="server">
                                                                <td colspan="4" class="card-header">Miscellaneous Charges
                                                                </td>
                                                            </tr>
                                                            <tr id="TR40" runat="server">
                                                                <td>Dialysis Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details40" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt40" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl40" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR41" runat="server">
                                                                <td>Chemotherapy</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details41" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt41" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl41" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR42" runat="server">
                                                                <td>Radiotherapy</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details42" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt42" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl42" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR43" runat="server">
                                                                <td>Admission</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details43" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt43" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl43" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR44" runat="server">
                                                                <td>Administration</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details44" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt44" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl44" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR45" runat="server">
                                                                <td>Registration</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details45" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt45" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl45" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR46" runat="server">
                                                                <td>Service Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details46" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt46" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl46" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR47" runat="server">
                                                                <td>Telephone Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details47" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt47" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl47" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR48" runat="server">
                                                                <td>Diet Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details48" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt48" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl48" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR49" runat="server">
                                                                <td>Ambulance Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details49" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt49" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl49" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR50" runat="server">
                                                                <td>Procedure Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details50" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt50" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl50" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR51" runat="server">
                                                                <td>MLC Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details51" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt51" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl51" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR52" runat="server">
                                                                <td>Phototherapy</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details52" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt52" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl52" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR53" runat="server">
                                                                <td>Physiotherapy</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details53" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt53" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl53" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR54" runat="server">
                                                                <td>Dressing</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details54" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt54" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl54" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR55" runat="server">
                                                                <td>Nebulization</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details55" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt55" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl55" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR56" runat="server">
                                                                <td>Oxygen Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details56" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt56" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl56" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR57" runat="server">
                                                                <td>Monitor Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details57" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt57" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl57" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR58" runat="server">
                                                                <td>Ventilator Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details58" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt58" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl58" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR60" runat="server">
                                                                <td>Miscellaneous Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details60" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt60" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl60" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR61" runat="server">
                                                                <td>Establishment Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details61" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt61" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl61" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR62" runat="server">
                                                                <td>Other Miscellaneous Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details62" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt62" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl62" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR63" runat="server">
                                                                <td>Documentation Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details63" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt63" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl63" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR64" runat="server">
                                                                <td>TPA Charges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details64" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt64" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl64" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR65" runat="server">
                                                                <td>Surcharges</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details65" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt65" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl65" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR66" runat="server">
                                                                <td>Luxury Tax</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details66" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt66" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl66" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR67" runat="server">
                                                                <td>Other Taxes Levied By Hospital</td>
                                                                <td>
                                                                    <asp:TextBox ID="Details67" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt67" runat="server" MaxLength="12"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl67" runat="server" RepeatDirection="Horizontal">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="4" class="card-header">Additional Charges, If any, 
                                                                </td>
                                                            </tr>
                                                            <tr id="TR68" runat="server">
                                                                <td style="width: 25%">
                                                                    <asp:TextBox ID="TextBox158" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td style="width: 25%">
                                                                    <asp:TextBox ID="Details68" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox>
                                                                </td>
                                                                <td style="width: 25%">
                                                                    <asp:TextBox ID="BillAmnt68" runat="server" MaxLength="12" CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl68" runat="server" RepeatDirection="Horizontal" CssClass="form-check small">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR69" runat="server">
                                                                <td>
                                                                    <asp:TextBox ID="TextBox159" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="Details69" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt69" runat="server" MaxLength="12" CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl69" runat="server" RepeatDirection="Horizontal" CssClass="form-check small">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR70" runat="server">
                                                                <td>
                                                                    <asp:TextBox ID="TextBox160" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="Details70" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt70" runat="server" MaxLength="12" CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl70" runat="server" RepeatDirection="Horizontal" CssClass="form-check small">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>

                                                            <tr id="TR71" runat="server">
                                                                <td>
                                                                    <asp:TextBox ID="TextBox161" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="Details71" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt71" runat="server" MaxLength="12" CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:RadioButtonList ID="Rbl71" runat="server" RepeatDirection="Horizontal" CssClass="form-check small">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                            <tr id="TR72" runat="server">
                                                                <td>
                                                                    <asp:TextBox ID="TextBox162" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="Details72" runat="server" MaxLength="300" TextMode="MultiLine"
                                                                        CssClass="form-control"></asp:TextBox></td>
                                                                <td>
                                                                    <asp:TextBox ID="BillAmnt72" runat="server" MaxLength="12" CssClass="form-control"></asp:TextBox></td>
                                                                <td style="border: none;">
                                                                    <asp:RadioButtonList ID="Rbl72" runat="server" RepeatDirection="Horizontal" CssClass="form-check small" BorderStyle="None">
                                                                        <asp:ListItem>Yes</asp:ListItem>
                                                                        <asp:ListItem Selected="True">No</asp:ListItem>
                                                                    </asp:RadioButtonList></td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="BtnServiceBill" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="TextBox163" class="text-secondary text-uppercase fw-semibold label-colour">Total Bill Amount <sup style="color: red">*</sup></label>
                                    <asp:TextBox ID="TextBox163" runat="server" MaxLength="15" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="ddlDischargetype" class="text-secondary text-uppercase fw-semibold label-colour">Discharge Type<sup style="color: red">*</sup></label>
                                    <asp:DropDownList ID="ddlDischargetype" runat="server" CssClass="form-select small" />
                                </div>
                            </div>
                            <br />
                                                                                                                  <div class="row" >
    
        <div class="Table-header"><a>Procedure & Doctore Details</a></div>
   
</div>

                             <div class="row" id="divPackageList" runat="server">                                                                           
                                        <div class="col-sm-12">
                                             <asp:UpdatePanel ID="UpdatePanelGrid" runat="server" UpdateMode="Conditional">
                                             <ContentTemplate>
                                            <asp:GridView ID="GridViewPackageDetails" runat="server" CssClass="custom-grid display" AutoGenerateColumns="False" EnableViewState="true"  >
                                            <Columns>
                                                 <asp:BoundField DataField="Type" HeaderText="Type" />
                                                 <asp:BoundField HeaderText="SpecialityID" DataField="SpecialityID"   />
                                                <asp:BoundField DataField="Speciality" HeaderText="Speciality" />
                                                  <asp:BoundField HeaderText="PackageCode" DataField="PackageCode"   />
                                                <asp:BoundField DataField="PackageName" HeaderText="Package Name" />
                                                 <asp:BoundField HeaderText="ProcedureCode" DataField="ProcedureCode"  />
                                                <asp:BoundField DataField="ProcedureName" HeaderText="Treatment/Procedure Code & Package" />
                                                <asp:BoundField HeaderText="StratCode" DataField="StratificationCode"  />
                                                <asp:BoundField HeaderText="StratDesc" DataField="StratificationDesc"  />
                                                <asp:BoundField DataField="StratificationAmt" HeaderText="StratAmt" />
                                                <asp:BoundField DataField="PackageCost" HeaderText="Package Cost" />
                                                <asp:BoundField DataField="NoOfDays" HeaderText="No of Days" />
                                                <asp:BoundField DataField="SubTotal" HeaderText="Sub Total" /> 
                                               
                                            </Columns></asp:GridView>   

                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>                                       
                                    </div>
									                            <!-- Doctor List Section -->
<div class="row" id="divDoctorList" runat="server">                                                                           
    <div class="col-sm-12">
        <asp:UpdatePanel ID="UpdatePanelDoctor" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:GridView ID="GridViewDoctorDetails" runat="server" CssClass="custom-grid display" AutoGenerateColumns="False" >
                    <Columns>
                        
                        <asp:BoundField DataField="DoctorName" HeaderText="Doctor Name" />
                        <asp:BoundField DataField="DoctorRegNo" HeaderText="Doctor Reg No" />
                        <asp:BoundField DataField="DoctorSpecialization" HeaderText="Specialization" />
                        <asp:BoundField DataField="MobileNo" HeaderText="MobileNo" />
                        <asp:BoundField DataField="SpecialityId" HeaderText="Speciality ID" />
                   
                    </Columns>
                </asp:GridView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>                                       
</div>

                            <div class="row" style="display:none;">
                                <table class="gridView" style="width: 100%">
                                    <thead>
                                        <tr>
                                            <th style="width: 50%">
                                                <asp:Label runat="server" ID="Label1"> Treatment/Procedure Code & Package</asp:Label></th>
                                            <th>Package Cost</th>
                                            <th>No of days</th>
                                            <th>Package Sub Total</th>
                                            <th></th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr>
                                            <td>
                                                <%-- Treatment/Procedure Package 1</td> <td colspan="3" >--%>
                                                <asp:TextBox ID="TxtPackage" runat="server" CssClass="form-control"></asp:TextBox></td>
                                            <td>
                                                <asp:DropDownList ID="DdlPackageRate" runat="server" CssClass="form-select small" EnableViewState="true" />
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="txtPackage_Count" runat="server" CssClass="form-select small" EnableViewState="true"></asp:DropDownList></td>
                                            <td>
                                                <asp:TextBox runat="server" ID="lblPackage_SubTotal" Text="" CssClass="form-control"></asp:TextBox></td>
                                            <td>
                                                <asp:LinkButton ID="Lb1" runat="server" OnClientClick="showpre('TR_Package2'); return false;" Text="Add" CssClass="btn-link small"></asp:LinkButton>
                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtPackage" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                <%--<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="PackagerateAuto.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>--%>
                                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                <input type="hidden" runat="server" id="TxtSelrate" />
                                                <input type="hidden" runat="server" id="TxtHidRebind" />
                                                <input type="hidden" runat="server" id="hidPackage_NoofStay" />
                                                <input type="hidden" runat="server" id="hidPackage_NoofStay_Count" />
                                                <input type="hidden" runat="server" id="txtHidstay" />
                                            </td>
                                        </tr>
                                        <tr id="TR_Package2">
                                            <td>
                                                <%-- Treatment/Procedure Package 2</td>
 <td colspan="3" >--%>
                                                <asp:TextBox ID="TxtPackage1" runat="server" CssClass="form-control"></asp:TextBox></td>
                                            <td>
                                                <asp:DropDownList ID="DdlPackageRat1" runat="server" CssClass="form-select small" EnableViewState="true" /></td>
                                            <td>
                                                <asp:DropDownList ID="txtPackage1_Count" runat="server" CssClass="form-select small" EnableViewState="true"></asp:DropDownList></td>
                                            <td>
                                                <asp:TextBox runat="server" ID="lblPackage1_SubTotal" Text=""></asp:TextBox></td>
                                            <td>
                                                <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="showpre('TR_Package3'); return false;" Text="Add" CssClass="btn-link small"></asp:LinkButton>
                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server" TargetControlID="TxtPackage1" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender4" BehaviorID="PackageBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage1" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                <input type="hidden" runat="server" id="TxtSelrate1" />
                                                <input type="hidden" runat="server" id="TxtHidRebind1" />
                                                <input type="hidden" runat="server" id="hidPackage1_NoofStay" />
                                                <input type="hidden" runat="server" id="hidPackage1_NoofStay_Count" />
                                                <input type="hidden" runat="server" id="txtHidstay1" />
                                            </td>
                                        </tr>
                                        <tr id="TR_Package3">
                                            <td>
                                                <%-- Treatment/Procedure Package 3</td>
 <td colspan="2" >--%>
                                                <asp:TextBox ID="TxtPackage2" runat="server" CssClass="form-control"></asp:TextBox></td>
                                            <td>
                                                <asp:DropDownList ID="DdlPackageRat2" runat="server" CssClass="form-select small" EnableViewState="true" /></td>
                                            <td>
                                                <asp:DropDownList ID="txtPackage2_Count" runat="server" CssClass="form-select small" EnableViewState="true"></asp:DropDownList></td>
                                            <td>
                                                <asp:TextBox runat="server" ID="lblPackage2_SubTotal" Text="" CssClass="form-control"></asp:TextBox></td>
                                            <td>
                                                <asp:LinkButton ID="LinkButton2" runat="server" OnClientClick="showpre('TR_Package4'); return false;" Text="Add" CssClass="btn-link small"></asp:LinkButton>
                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="TxtPackage2" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender10" BehaviorID="PackageBehavior3" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage2" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                <input type="hidden" runat="server" id="TxtSelrate2" />
                                                <input type="hidden" runat="server" id="TxtHidRebind2" />
                                                <input type="hidden" runat="server" id="hidPackage2_NoofStay" />
                                                <input type="hidden" runat="server" id="hidPackage2_NoofStay_Count" />
                                                <input type="hidden" runat="server" id="txtHidstay2" />
                                            </td>
                                        </tr>
                                        <tr id="TR_Package4">
                                            <td>
                                                <%-- Treatment/Procedure Package 4</td>
 <td colspan="3" >--%>
                                                <asp:TextBox ID="TxtPackage3" runat="server" CssClass="form-control"></asp:TextBox></td>
                                            <td>
                                                <asp:DropDownList ID="DdlPackageRat3" runat="server" CssClass="form-select small" EnableViewState="true" />
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="txtPackage3_Count" runat="server" CssClass="form-select small" EnableViewState="true"></asp:DropDownList></td>
                                            <td>
                                                <asp:TextBox runat="server" ID="lblPackage3_SubTotal" Text="" CssClass="form-control"></asp:TextBox></td>
                                            <td>
                                                <asp:LinkButton ID="LinkButton3" runat="server" OnClientClick="showpre('TR_Package5'); return false;" Text="Add" CssClass="btn-link small"></asp:LinkButton>
                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="TxtPackage3" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender11" BehaviorID="PackageBehavior4" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage3" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                <input type="hidden" runat="server" id="TxtSelrate3" />
                                                <input type="hidden" runat="server" id="TxtHidRebind3" />
                                                <input type="hidden" runat="server" id="hidPackage3_NoofStay" />
                                                <input type="hidden" runat="server" id="hidPackage3_NoofStay_Count" />
                                                <input type="hidden" runat="server" id="txtHidstay3" />
                                            </td>
                                        </tr>
                                        <tr id="TR_Package5">
                                            <td>
                                                <%-- Treatment/Procedure Package 5</td>
 <td colspan="3" >--%>
                                                <asp:TextBox ID="TxtPackage4" runat="server" CssClass="form-control"></asp:TextBox></td>
                                            <td>
                                                <asp:DropDownList ID="DdlPackageRat4" runat="server" CssClass="form-select small" EnableViewState="true" /></td>
                                            <td>
                                                <asp:DropDownList ID="txtPackage4_Count" runat="server" CssClass="form-select small" EnableViewState="true"></asp:DropDownList></td>
                                            <td>
                                                <asp:TextBox runat="server" ID="lblPackage4_SubTotal" Text="" CssClass="form-control"></asp:TextBox></td>
                                            <td>
                                                <asp:LinkButton ID="LinkButton4" runat="server" OnClientClick="showpre('TR_Package6'); return false;" Text="Add" CssClass="btn-link small"></asp:LinkButton>
                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="TxtPackage4" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender12" BehaviorID="PackageBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage4" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                <input type="hidden" runat="server" id="TxtSelrate4" />
                                                <input type="hidden" runat="server" id="TxtHidRebind4" />
                                                <input type="hidden" runat="server" id="hidPackage4_NoofStay" />
                                                <input type="hidden" runat="server" id="hidPackage4_NoofStay_Count" />
                                                <input type="hidden" runat="server" id="txtHidstay4" />

                                            </td>
                                        </tr>
                                        <tr id="TR_Package6">
                                            <td>
                                                <asp:TextBox ID="TxtPackage5" runat="server" CssClass="form-control" onDrop="blur();return false;"></asp:TextBox></td>
                                            <td>
                                                <asp:DropDownList ID="DdlPackageRat5" runat="server" CssClass="form-select small" EnableViewState="true" />
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="txtPackage5_Count" runat="server" CssClass="form-select small"></asp:DropDownList></td>
                                            <td>
                                                <asp:TextBox runat="server" ID="lblPackage5_SubTotal" Text="" CssClass="form-control"></asp:TextBox></td>
                                            <td>
                                                <asp:LinkButton ID="LinkButton5" runat="server" OnClientClick="showpre('TR_Package7'); return false;" Text="Add" CssClass="btn-link small"></asp:LinkButton>
                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="TxtPackage5" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender13" BehaviorID="PackageBehavior6" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage6" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                <input type="hidden" runat="server" id="TxtSelrate5" />
                                                <input type="hidden" runat="server" id="TxtHidRebind5" />
                                                <input type="hidden" runat="server" id="hidPackage5_NoofStay" />
                                                <input type="hidden" runat="server" id="hidPackage5_NoofStay_Count" />
                                                <input type="hidden" runat="server" id="txtHidstay5" />
                                            </td>
                                        </tr>
                                        <tr id="TR_Package7">
                                            <td>
                                                <asp:TextBox ID="TxtPackage6" runat="server" CssClass="form-control" onDrop="blur();return false;"></asp:TextBox></td>
                                            <td>
                                                <asp:DropDownList ID="DdlPackageRat6" runat="server" CssClass="form-select small" EnableViewState="true" />
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="txtPackage6_Count" runat="server" CssClass="form-select small"></asp:DropDownList></td>
                                            <td>
                                                <asp:TextBox runat="server" ID="lblPackage6_SubTotal" Text="" CssClass="form-control"></asp:TextBox></td>
                                            <td>
                                                <asp:LinkButton ID="LinkButton6" runat="server" OnClientClick="showpre('TR_Package8'); return false;" Text="Add" CssClass="btn-link small"></asp:LinkButton>
                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender28" runat="server" TargetControlID="TxtPackage6" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender14" BehaviorID="PackageBehavior7" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage7" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                <input type="hidden" runat="server" id="TxtSelrate6" />
                                                <input type="hidden" runat="server" id="TxtHidRebind6" />
                                                <input type="hidden" runat="server" id="hidPackage6_NoofStay" />
                                                <input type="hidden" runat="server" id="hidPackage6_NoofStay_Count" />
                                                <input type="hidden" runat="server" id="txtHidstay6" />
                                            </td>
                                        </tr>
                                        <tr id="TR_Package8">
                                            <td>
                                                <asp:TextBox ID="TxtPackage7" runat="server" CssClass="form-control" onDrop="blur();return false;"></asp:TextBox></td>
                                            <td>
                                                <asp:DropDownList ID="DdlPackageRat7" runat="server" CssClass="form-select small" EnableViewState="true" />
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="txtPackage7_Count" runat="server" CssClass="form-select small"></asp:DropDownList></td>
                                            <td>
                                                <asp:TextBox runat="server" ID="lblPackage7_SubTotal" Text="" CssClass="form-control"></asp:TextBox></td>
                                            <td>
                                                <asp:LinkButton ID="LinkButton7" runat="server" OnClientClick="showpre('TR_Package9'); return false;" Text="Add" CssClass="btn-link small"></asp:LinkButton>
                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender29" runat="server" TargetControlID="TxtPackage7" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender15" BehaviorID="PackageBehavior8" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage8" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                <input type="hidden" runat="server" id="TxtSelrate7" />
                                                <input type="hidden" runat="server" id="TxtHidRebind7" />
                                                <input type="hidden" runat="server" id="hidPackage7_NoofStay" />
                                                <input type="hidden" runat="server" id="hidPackage7_NoofStay_Count" />
                                                <input type="hidden" runat="server" id="txtHidstay7" />
                                            </td>
                                        </tr>
                                        <tr id="TR_Package9">
                                            <td>
                                                <asp:TextBox ID="TxtPackage8" runat="server" CssClass="form-control" onDrop="blur();return false;"></asp:TextBox></td>
                                            <td>
                                                <asp:DropDownList ID="DdlPackageRat8" runat="server" CssClass="form-select small" EnableViewState="true" />
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="txtPackage8_Count" runat="server" CssClass="form-select small"></asp:DropDownList></td>
                                            <td>
                                                <asp:TextBox runat="server" ID="lblPackage8_SubTotal" Text="" CssClass="form-control"></asp:TextBox></td>
                                            <td>
                                                <asp:LinkButton ID="LinkButton8" runat="server" OnClientClick="showpre('TR_Package10'); return false;" Text="Add" CssClass="btn-link small"></asp:LinkButton>
                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender30" runat="server" TargetControlID="TxtPackage8" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender16" BehaviorID="PackageBehavior9" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage8" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                <input type="hidden" runat="server" id="TxtSelrate8" />
                                                <input type="hidden" runat="server" id="TxtHidRebind8" />
                                                <input type="hidden" runat="server" id="hidPackage8_NoofStay" />
                                                <input type="hidden" runat="server" id="hidPackage8_NoofStay_Count" />
                                                <input type="hidden" runat="server" id="txtHidstay8" />
                                            </td>
                                        </tr>
                                        <tr id="TR_Package10">
                                            <td>
                                                <asp:TextBox ID="TxtPackage9" runat="server" CssClass="form-control" onDrop="blur();return false;"></asp:TextBox></td>
                                            <td>
                                                <asp:DropDownList ID="DdlPackageRat9" runat="server" CssClass="form-select small" EnableViewState="true" />
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="txtPackage9_Count" runat="server" CssClass="form-select small"></asp:DropDownList></td>
                                            <td>
                                                <asp:TextBox runat="server" ID="lblPackage9_SubTotal" Text="" CssClass="form-control"></asp:TextBox></td>
                                            <td>
                                                <%--<asp:LinkButton ID="LinkButton9" runat="server" OnClientClick="showpre('TR_Package11'); return false;" Text="Add"></asp:LinkButton>--%>
                                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender31" runat="server" TargetControlID="TxtPackage9" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
                                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender17" BehaviorID="PackageBehavior10" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage9" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                                <input type="hidden" runat="server" id="TxtSelrate9" />
                                                <input type="hidden" runat="server" id="TxtHidRebind9" />
                                                <input type="hidden" runat="server" id="hidPackage9_NoofStay" />
                                                <input type="hidden" runat="server" id="hidPackage9_NoofStay_Count" />
                                                <input type="hidden" runat="server" id="txtHidstay9" />
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="txttcost" class="text-secondary text-uppercase fw-semibold label-colour">Total Claim Package Cost<span style="color: red">*</span></label>
                                    <%--<asp:RegularExpressionValidator ID="revrrent" runat="server" ControlToValidate="txttcost" ErrorMessage="Enter In Numbers" Font-Size="XX-Small" ValidationExpression="^[0-9]*$">Enter Numbers </asp:RegularExpressionValidator>--%>
                                    <input id="txttcost" readonly="readonly" onkeyup="return validate(this)" onblur="return validate(this)" type="text" runat="server" class="form-control" maxlength="15" />
                                </div>
                                <div class="col-sm-3"></div>
                                <div class="col-sm-3"></div>
                                <div class="col-sm-3"></div>
                            </div>
                            <div class="row" runat="server" id="TDPckg1" visible="false">
                                <div class="col-sm-3">
                                    <label for="TextBox165" class="text-secondary text-uppercase fw-semibold label-colour">Package Name/Code</label>
                                    <asp:TextBox ID="TextBox165" runat="server" MaxLength="300" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="TextBox164" class="text-secondary text-uppercase fw-semibold label-colour">Total Package Rate</label>
                                    <asp:TextBox ID="TextBox164" runat="server" MaxLength="12" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="TextBox166" class="text-secondary text-uppercase fw-semibold label-colour">Provider Remarks</label>
                                    <asp:TextBox ID="TextBox166" runat="server" MaxLength="2000" TextMode="MultiLine" CssClass="form-control" Rows="3"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="optHighendDrug" class="text-secondary text-uppercase fw-semibold label-colour">Highend Drug<sup style="color: red">*</sup></label>
                                    <asp:RadioButtonList ID="optHighendDrug" runat="server" RepeatDirection="Horizontal" CssClass="form-check small">
                                        <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                        <asp:ListItem Value="No">No</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="OptInvestigation" class="text-secondary text-uppercase fw-semibold label-colour">Investigation<sup style="color: red">*</sup></label>
                                    <asp:RadioButtonList ID="OptInvestigation" runat="server" RepeatDirection="Horizontal" CssClass="form-check small">
                                        <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                        <asp:ListItem Value="No">No</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                            <br />

                                                                                      <div class="row" >
    
        <div class="Table-header"><a>Attachment Details</a></div>
   
</div>
<div class="card border-0 shadow-sm rounded-4 p-3 mb-4">
                                                <asp:UpdatePanel ID="updFileUpload" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
    <ContentTemplate>
        <div class="container-fluid mt-4" >
            <asp:PlaceHolder ID="phUploads" runat="server" />
            
             <asp:Button ID="btnRefreshUploads" runat="server" OnClick="btnRefreshUploads_Click" Style="display: none;"  ClientIDMode="Static"/>
            <div class="text-end mt-4">
                <asp:Button ID="btnAddMore" runat="server" Text="+" CssClass="btn btn-success btn-sm" OnClick="btnAddMore_Click" />
            </div>

            <div class="text-end mt-4" style="display:none;">
                <asp:Button ID="Button1" runat="server" Text="Upload Files" CssClass="btn btn-primary"  />
            </div>
        </div>
    </ContentTemplate>
 <Triggers>
        <asp:AsyncPostBackTrigger ControlID="AsyncFileUpload1" EventName="UploadedComplete" />
    </Triggers>
</asp:UpdatePanel>
                             <ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_eKyc" runat="server" TargetControlID="updFileUpload">
     <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
     <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
 </ajaxToolkit:UpdatePanelAnimationExtender>
  
  </div>
                            <div class="row" style="display:none;" >
                                <div class="col-sm-12">
                                    <table style="width: 100%" class="gridview">
                                        <thead>
                                            <tr>
                                                <th>S.No.</th>
                                                <th colspan="2">Upload Discharge Summary Report ( 
     <asp:Label ID="lblDischarge" runat="server"></asp:Label>
                                                    )</th>
                                                <th>Remarks
                                                </th>
                                            </tr>
                                        </thead>
                                        <tr>
                                            <td class="text-secondary text-uppercase fw-semibold label-colour">1.</td>
                                            <td class="text-secondary text-uppercase fw-semibold label-colour">Discharge Summary<sup style="color: red">*</sup>&nbsp; ( <a href="DISCHARGE SUMMARY.pdf" target="_blank">Sample Discharge Summary Template </a>)</td>
                                            <td>
                                                <asp:FileUpload CssClass="form-control" ID="ftpUploadFiles1" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="txtDischargeRemarks" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox></td>
                                        </tr>
                                        <tr class="gridheader">
                                            <td style="width: 5%">S.No.</td>
                                            <td colspan="2">Upload Claim Reports (
                                                <asp:Label ID="lblupl_1" runat="server"></asp:Label>
                                                )</td>
                                            <td style="width: 35%">Remarks</td>
                                        </tr>
                                        <tr id="ftr1">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">1.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="File1" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem1" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr2">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">2.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="File2" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem2" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr3">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">3.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="File3" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem3" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr4">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">4.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="File4" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem4" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr5">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">5.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="File5" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem5" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr class="gridheader">
                                            <td width="18">S.No.</td>
                                            <td width="300" colspan="2" style="width: 500px">Upload Investigation Reports (
                            <asp:Label ID="lblupl_2" runat="server"></asp:Label>
                                                )</td>
                                            <td width="290">Remarks
                                            </td>
                                        </tr>
                                        <tr id="ftr6">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">6.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="File6" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem6" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr7">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">7.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="File7" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem7" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr8">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">8.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="File8" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem8" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr9">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">9.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="File9" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem9" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr10">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">10.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="File10" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem10" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>

                                        <tr class="gridheader">
                                            <td width="18">S.No.</td>
                                            <td width="300" colspan="2" style="width: 500px">Upload Bills &amp; Prescriptions (
                            <asp:Label ID="lblupl_3" runat="server"></asp:Label>
                                                )</td>
                                            <td width="290">Remarks
                                            </td>
                                        </tr>
                                        <tr id="ftr11">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">11.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="File11" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem11" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr12">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">12.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="File12" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem12" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr13">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">13.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="File13" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem13" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr14">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">14.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="File14" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem14" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr15">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">15.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="File15" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem15" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr class="gridheader">
                                            <td width="18">S.No.</td>
                                            <td width="300" colspan="2" style="width: 500px">Upload Video Files (
                            <asp:Label ID="lblvidupl_1" runat="server"></asp:Label>
                                                )</td>
                                            <td width="290">Remarks
                                            </td>
                                        </tr>
                                        <tr id="ftr16">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">16.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="FileVideo1" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem16" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr17">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">17.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="FileVideo2" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem17" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr18">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">18.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="FileVideo3" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem18" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr19">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">19.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="FileVideo4" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem19" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr id="ftr20">
                                            <td>
                                                <label for="" class="text-secondary text-uppercase fw-semibold label-colour">20.</label></td>
                                            <td colspan="2">
                                                <asp:FileUpload CssClass="form-control" ID="FileVideo5" runat="server" /></td>
                                            <td>
                                                <asp:TextBox ID="TxtRem20" runat="server" MaxLength="150" CssClass="form-control"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                            <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional" > <contenttemplate>
                                <div class="row" runat="server" id="div10">
    <div class="col-sm-12" align="center">
        <asp:Button ID="BtnSubmit" runat="server" Text="Submit Claim" CssClass="btn btn-primary btn-sm" OnClick="BtnSaveYes_Click" />
    </div>
</div>
                            
                            </contenttemplate></asp:UpdatePanel>


                            <asp:Panel ID="pnlEnrolmentSave" runat="server" Style="display: none; width: 300px;" CssClass="modalPopup">
                                <div class="headerContent1">
                                    Enrolment Type
                                </div>
                                <br />
                                <span>Enrolment Type is not available. Do you want to save?</span>
                                <div style="text-align: center;">
                                    <asp:Button Text="Yes" runat="server" ID="btnSaveYes" CssClass="btn btn-primary btn-sm" OnClientClick="return FinalValidate('Submit');" OnClick="BtnSaveYes_Click" />
                                    &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo" CssClass="btn btn-primary btn-sm" OnClick="BtnSaveNo_Click" />
                                    <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel" CssClass="btn btn-primary btn-sm" Style="display: none" />
                                    <input type="hidden" id="hidenrolled" runat="server" />
                                </div>
                            </asp:Panel>
                            <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave" runat="server" BackgroundCssClass="modalBackground"
                                TargetControlID="hidenrolled" BehaviorID="MPsave" RepositionMode="None"
                                PopupControlID="pnlEnrolmentSave" CancelControlID="btnSaveCancel" PopupDragHandleControlID="pnlEnrolmentSave" />
                            </div>
                        </div>
                   
                </div>
            </div>
   
        </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>
