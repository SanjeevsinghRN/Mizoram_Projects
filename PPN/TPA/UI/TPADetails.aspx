<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" EnableEventValidation="false"
    CodeFile="TPADetails.aspx.cs" Inherits="UI_GenTPADetails" Title="MUHCS" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="../../../bootstrap-icons-1.10.5/font/bootstrap-icons.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="../../../dhtmlwindow/dhtmlwindow.css">
    <script type="text/javascript" src="../../../dhtmlwindow/dhtmlwindow.js"></script>
    <style type="text/css">
        #dhtmlOverlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0, 0, 0, 0.5); /* gray with opacity */
            /*z-index: 1050;*/ /* should be just below the DHTML window */
        }
    </style>
    <style type="text/css">
        body {
            font-size: 14px !important;
        }

        .form-check label {
            padding-left: 7px !important;
            /* font-weight: 500 !important; */
        }

        .suspicious-btn {
            display: inline-block;
            padding: 6px 14px;
            font-weight: 600;
            color: #fff !important;
            background: linear-gradient(90deg, #e74c3c, #c0392b);
            border-radius: 6px;
            text-decoration: none;
            font-size: 14px;
            transition: all 0.3s ease-in-out;
            box-shadow: 0 3px 6px rgba(0, 0, 0, 0.15);
        }

            .suspicious-btn:hover {
                background: linear-gradient(90deg, #c0392b, #a93226);
                transform: translateY(-2px);
                box-shadow: 0 5px 10px rgba(0, 0, 0, 0.2);
            }

        .suspicious-label {
            margin-left: 8px;
            color: #ffebe6;
            font-size: 12px;
            font-weight: 500;
        }
    </style>
    <script language="javascript" type="text/javascript">
        function ShowPopup() {
            $find('MPE1').show();
            return false;
        }
        function ShowFieldVisit() {
            $find('MPE2').show();
            var pnlPopup = $get('<%= this.PanelFieldVisit.ClientID %>');
            var x = 200;
            var y = document.body.scrollTop + 300;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
            document.getElementById('<%=DdlFieldDoc.ClientID %>').focus();
            return false;
        }

        function ShowCnacelAuthPanel(e) {
            $find('MPE3').show();
            var pnlPopup = $get('<%= this.PanelCancelAuth.ClientID %>');
            var x = 200;
            var y = document.body.scrollTop + 300;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
            document.getElementById('<%=TxtCancelRemarks.ClientID %>').focus();
            return false;
        }

        var refno;
        name = 'refno';
        name = name.replace(/[\[]/, "\\\[").replace(/[\]]/, "\\\]");
        var regexS = "[\\?&]" + name + "=([^&#]*)";
        var regex = new RegExp(regexS);
        var results = regex.exec(window.location.href);
        if (results == null)
            refno = "";
        else
            refno = results[1];

        function loadValidationRule() {
            var encrefno = '<%=ViewState["refno"]%>';
            dhtmlwindow.open("googlebox", "iframe", "../../../LabSync/ClaimsValidationScoreCard.aspx?type=P&refno=" + encrefno + "", "Preauth/Claims Assessment ScoreCard", "width=1000px,height=350px,resize=1,scrolling=1,center=1", "recal")
            return false;
        }

        function loadOTNotePreauth(refno, Patientname) {
            dhtmlwindow.open("googlebox", "iframe", "../../../CGHS/OTNotes_Preauth.aspx?refno=" + refno + "&Patientname=" + Patientname + "", "Upload OT Notes ", "width=1000px,height=350px,resize=1,scrolling=1,center=1", "recal")

        }
        function loadPreauthDischargdate(refno, Patientname) {
            dhtmlwindow.open("googlebox", "iframe", "../../../CGHS/DischargeDateUpdate.aspx?refno=" + refno + "&Patientname=" + Patientname + "", "Update Discharge Date", "width=890px,height=350px,resize=1,scrolling=1,center=1", "recal")

        }

        //function loadSuspicious(refno, Patientname) {
        //    dhtmlwindow.open("googlebox", "iframe", "../../../CGHS/SuspiciousUpate.aspx?refno=" + refno + "&Patientname=" + Patientname + "", "Update Suspicious", "width=890px,height=350px,resize=1,scrolling=1,center=1", "recal")

        //}
        function loadSuspicious(refno, Patientname) {
            var iframeUrl = "../../../CGHS/SuspiciousUpate.aspx?refno=" + refno + "&Patientname=" + Patientname;
            document.getElementById("suspiciousIframe").src = iframeUrl;
            $('#suspiciousModal').modal('show'); // Using jQuery and Bootstrap JS
        }

        function ValidateFieldDoc() {
            if (document.getElementById('<%=DdlFieldDoc.ClientID %>').value == "Select Field Doctor") {
                alert("Please Select Assigned Doctor");
                document.getElementById('<%=DdlFieldDoc.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=DdlFieldDoc.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=DdlFieldDoc.ClientID%>").value, "Assigned Doctor")) {
                    return false;
                }
            }
            if (document.getElementById('<%=TxtFieldRemarks.ClientID %>').value.length < 3) {
                alert("Please Enter Remarks");
                document.getElementById('<%=TxtFieldRemarks.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=TxtFieldRemarks.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtFieldRemarks.ClientID%>").value, "Remarks")) {
                    return false;
                }
            }
            document.getElementById('<%=BtnSubmitVisit.ClientID%>').style.visibility = 'hidden';
            setTimeout("document.getElementById('<%=BtnSubmitVisit.ClientID%>').style.visibility='visible';", 20000);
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

        function FloatValidate(eventRef) {
            if (NumValidate(eventRef) == false) {
                var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
                if (keyCode == 46) { return true; }
                else { return false; }
            }
            else { return true; }
        }

        function showOrHide(eId, thisImg, state) {
            if (e = document.getElementById(eId)) {
                if (state == null) {
                    state = e.style.display == 'none';
                    e.style.display = (state ? '' : 'none');
                }
                if (state == true) {
                    document.getElementById(thisImg).src = "media/minus.gif";
                }
                if (state == false) {
                    document.getElementById(thisImg).src = "media/plus.gif";
                }
            }
        }
        function hideAll() {
            document.getElementById('box1').style.display = 'none';
            document.getElementById('box2').style.display = 'none';
        }

        function hidepre(eId, thisImg, state) {
            if (e = document.getElementById(eId)) {
                if (state == null) {

                    e.style.display = (state ? '' : 'none');
                }
            }
        }

        function showpre(eId, thisImg, state) {
            if (e = document.getElementById(eId)) {
                if (state == null) {

                    e.style.display = (state ? 'none' : '');
                    state = 'none';
                }

            }
        }


        function validate(thisObject) {
            //CalculateCopayAbsValue();
            var input = thisObject.value;
            if (input.length > 0) {
                convert(input);
            }
            else {
                document.getElementById('<%=txtappinwords.ClientID%>').value = "";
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

            //alert(inputlength + ',' + input);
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

            store = new Array(9); // store output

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
            document.getElementById('<%=txtappinwords.ClientID%>').value = numName + " Only";
            return true;
        }


        function ValidateAuthAmnt() {

            if (document.getElementById('<%=DdlDispensary.ClientID %>')) {
                if (document.getElementById('<%=DdlDispensary.ClientID %>').value == "0") {
                    alert("Please Select CGHS Dispensary");
                    document.getElementById('<%=DdlDispensary.ClientID %>').focus();
                    return false;
                }
            }
            if (document.getElementById('<%=TxtAdvisedBy.ClientID %>')) {
                if (document.getElementById('<%=TxtAdvisedBy.ClientID %>').value.length < 1) {
                    alert("Please Enter Advised By");
                    document.getElementById('<%=TxtAdvisedBy.ClientID %>').focus();
                    return false;
                }
            }
            var status = document.getElementById('<%=ddlstatus.ClientID %>').value;
            if (status == "select status") {
                alert("Please Select Status");
                document.getElementById('<%=ddlstatus.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=txtaremarks.ClientID %>')) {
                if ((status == "1") || (status == "3") || (status == "14")) {
                    var remarks = document.getElementById('<%=txtaremarks.ClientID %>').value;
                    if (remarks.length < 1) {
                        alert('Please enter remarks');
                        document.getElementById('<%=txtaremarks.ClientID %>').focus();
                        return false;
                    }
                }
            }
            if (document.getElementById('<%=TR_copayment1.ClientID %>')) {
                var copaymentyesorno = document.getElementById('<%=TxtHidCopayment.ClientID %>').value;

                if (copaymentyesorno == "Yes") {
                    if (document.getElementById('<%=TxtHidCoPayType.ClientID %>').value.length < 1) {
                        alert("Please Select Co-Payment Type");
                        return false;
                    }
                    if (document.getElementById('<%=TxtCopayPercent.ClientID %>').value.length < 1) {
                        alert("Please Enter Co-Payment %");
                        document.getElementById('<%=TxtCopayPercent.ClientID %>').focus();
                        return false;
                    }
                }
            }


            if (document.getElementById('<%=txtappamount.ClientID %>')) {
                if ((status == "2") || (status == "4") || (status == "15")) {
                    var appamt = document.getElementById('<%=txtappamount.ClientID %>').value;
                    if (appamt.length < 1) {
                        alert('Please enter approved/enhanced amount');
                        document.getElementById('<%=txtappamount.ClientID %>').focus();
                        return false;
                    }
                    //else
                    //{
                    //if(parseInt(appamt)<1)
                    //{
                    //alert('Approved/Enhanced Amount should be greater than 0'); 
//document.getElementById('<%=txtappamount.ClientID %>').focus(); 
                    //return false;
                    //} 
                    //}
                    var trtcost = document.getElementById('<%=lbltcost.ClientID%>').innerHTML;
                    if (parseInt(appamt) > parseInt(trtcost)) {
                        alert("Approved Amount Cannot Exceed The Requested Amount");
                        document.getElementById('<%=txtappamount.ClientID%>').focus();
                        return false;
                    }

                    if (document.getElementById('<%=TR_BalanceSumAssured.ClientID %>')) {
                        var rem_amount = document.getElementById('<%=TxtHidRemAmt.ClientID %>').value;
                        if (parseInt(appamt, 10) > parseInt(rem_amount, 10)) {
                            alert("Approved Amount Cannot Exceed The Remaining Amount");
                            document.getElementById('<%=txtappamount.ClientID%>').focus();
                            return false;
                        }

                        var Member_PolicyValid = document.getElementById('<%=LblMember_PolicyValid.ClientID%>').innerHTML;
                        if (Member_PolicyValid.search("No") >= 0 || Member_PolicyValid.search("Expired") >= 0) {
                            alert("You Cannot Approve This Case as Member is Invalid or Policy Expired");
                            document.getElementById('<%=ddlstatus.ClientID%>').focus();
                            return false;
                        }
                    }
                }
            }
            if (document.getElementById('<%=hidPrevPre.ClientID %>').value == '0') {
                document.getElementById('<%=hidPrevPre.ClientID %>').value = 1;
//var msg = document.getElementById('<%=lblRemAmt.ClientID %>').innerHTML;
                //msg = msg.concat("\n Please Check for the \"Previous Claims\" link for previous related Claims !!");
                alert("Please Check for the \"Previous Claims\" link for previous related Claims");
                return false;
            }

            if (document.getElementById('<%=lnkCommteAppFile.ClientID %>')) {
                if (document.getElementById('<%=lnkCommteAppFile.ClientID %>').innerHTML.length > 3) {
                    if (document.getElementById('<%=hidCommteAppFile.ClientID %>').value == '0') {
                        document.getElementById('<%=hidCommteAppFile.ClientID %>').value = 1;
                        alert("Please download Commite Approved File");
                        return false;
                    }
                }
            }

            var IsValid = true;
    //if (IsValid && document.getElementById('<%=txtinjuri.ClientID%>').value.length > 0) {
    //    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtinjuri.ClientID%>").value, "Cause Of Injury");
            // }    
    //if (IsValid && document.getElementById('<%=txtinjurydate.ClientID%>').value.length > 0) {
    //    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtinjurydate.ClientID%>").value, "Date of Accident");
            //}   
    //if (IsValid && document.getElementById('<%=casesheettb.ClientID%>').value.length > 0) {
    //    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=casesheettb.ClientID%>").value, "High Risk Consent Remarks");
            // }
    // if (IsValid && document.getElementById('<%=txtCounselingDoctorRemarks.ClientID%>').value.length > 0) {
     //    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtCounselingDoctorRemarks.ClientID%>").value, "Counseling Doctor Remarks");
            //}
            if (document.getElementById('<%=txtrrent.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtrrent.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txtrrent.ClientID%>"), "Room Charges/Day CAP");
                }
            }
            if (document.getElementById('<%=TxtICUCap.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtICUCap.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtICUCap.ClientID%>"), "ICU Charges/Day CAP");
                }
            }
            if (document.getElementById('<%=txtmedicine.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtmedicine.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txtmedicine.ClientID%>"), "Medicine Charges CAP");
                }
            }
            if (document.getElementById('<%=txticharge.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txticharge.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txticharge.ClientID%>"), "Investigation Charges CAP");
                }
            }
            if (document.getElementById('<%=TxtSurgeonChargesCAP.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtSurgeonChargesCAP.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtSurgeonChargesCAP.ClientID%>"), "Surgeon Charges CAP");
                }
            }
            if (document.getElementById('<%=TxtAsstSurgeonCAP.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtAsstSurgeonCAP.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtAsstSurgeonCAP.ClientID%>"), "Assistant Surgeon Charges CAP");
                }
            }
            if (document.getElementById('<%=TxtAnesthesiaCAP.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtAnesthesiaCAP.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtAnesthesiaCAP.ClientID%>"), "Anesthesia Charges CAP");
                }
            }
            if (document.getElementById('<%=txtexpenCAP.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtexpenCAP.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txtexpenCAP.ClientID%>"), "OT Charges CAP");
                }
            }
            if (document.getElementById('<%=txtdfee.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtdfee.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txtdfee.ClientID%>"), "Consultant Charges CAP");
                }
            }
            if (document.getElementById('<%=txtothers.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtothers.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txtothers.ClientID%>"), "Other CAP");
                }
            }
            if (document.getElementById('<%=TxtDurationCAP.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtDurationCAP.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtDurationCAP.ClientID%>"), "Duration of Stay(Days) CAP");
                }
            }
            if (document.getElementById('<%=TxtOTPackageCAP.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtOTPackageCAP.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtOTPackageCAP.ClientID%>"), "OT Package CAP");
                }
            }
            if (IsValid && document.getElementById('<%=TxtClaimno.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtClaimno.ClientID%>").value, "Claim No");
            }
            if (IsValid && document.getElementById('<%=TxtFileNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtFileNo.ClientID%>").value, "File No");
            }
            if (IsValid && document.getElementById('<%=TxtICD10.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtICD10.ClientID%>").value, "ICD 10 /Procedure Code");
            }
            if (IsValid && document.getElementById('<%=TxtCopayPercent.ClientID%>').value.length > 0) {
                IsValid = isDouble(document.getElementById("<%=TxtCopayPercent.ClientID%>").value, "Co-Payment % / Absolute");
            }
            if (IsValid && document.getElementById('<%=TxtCoPayRemarks.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCoPayRemarks.ClientID%>").value, "Co-Payment Remarks");
            }
            if (IsValid && document.getElementById('<%=txtappamount.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtappamount.ClientID%>").value, "Approved Amount");
            }
            if (IsValid && document.getElementById('<%=txtappinwords.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtappinwords.ClientID%>").value, "Approved Amount in words");
            }
            if (document.getElementById('<%=TxtAdvisedBy.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtAdvisedBy.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtAdvisedBy.ClientID%>").value, "Advised By");
                }
            }
            if (IsValid && document.getElementById('<%=txtaremarks.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtaremarks.ClientID%>").value, "Remarks ");
            }
            if (!IsValid) {
                return false;
            }
            document.getElementById('<%=ImageButton1.ClientID%>').style.display = 'none';
            CounterStart = 30;
            enablebutton();
        }

        function enablebutton() {
            CounterStart--;
            if (CounterStart <= 0) {
                document.getElementById('<%=ImageButton1.ClientID%>').style.display = '';
            }
            else { setTimeout('enablebutton()', 1000); }
        }

        function validateRemarks() {
            var IsValid = true;

//if (IsValid && document.getElementById('<%=txtinjuri.ClientID%>').value.length > 0) {
 //   IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtinjuri.ClientID%>").value, "Cause Of Injury");
            //}
     //if (IsValid && document.getElementById('<%=txtinjurydate.ClientID%>').value.length > 0) {
     //    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtinjurydate.ClientID%>").value, "Date of Accident");
            //}
    //if (IsValid && document.getElementById('<%=casesheettb.ClientID%>').value.length > 0) {
    //    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=casesheettb.ClientID%>").value, "High Risk Consent Remarks");
            //}
     //if (IsValid && document.getElementById('<%=txtCounselingDoctorRemarks.ClientID%>').value.length > 0) {
     //    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtCounselingDoctorRemarks.ClientID%>").value, "Counseling Doctor Remarks");
            //}
            if (document.getElementById('<%=txtrrent.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtrrent.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txtrrent.ClientID%>"), "Room Charges/Day CAP");
                }
            }
            if (document.getElementById('<%=TxtICUCap.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtICUCap.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtICUCap.ClientID%>"), "ICU Charges/Day CAP");
                }
            }
            if (document.getElementById('<%=txtmedicine.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtmedicine.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txtmedicine.ClientID%>"), "Medicine Charges CAP");
                }
            }
            if (document.getElementById('<%=txticharge.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txticharge.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txticharge.ClientID%>"), "Investigation Charges CAP");
                }
            }
            if (document.getElementById('<%=TxtSurgeonChargesCAP.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtSurgeonChargesCAP.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtSurgeonChargesCAP.ClientID%>"), "Surgeon Charges CAP");
                }
            }
            if (document.getElementById('<%=TxtAsstSurgeonCAP.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtAsstSurgeonCAP.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtAsstSurgeonCAP.ClientID%>"), "Assistant Surgeon Charges CAP");
                }
            }
            if (document.getElementById('<%=TxtAnesthesiaCAP.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtAnesthesiaCAP.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtAnesthesiaCAP.ClientID%>"), "Anesthesia Charges CAP");
                }
            }
            if (document.getElementById('<%=txtexpenCAP.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtexpenCAP.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txtexpenCAP.ClientID%>"), "OT Charges CAP");
                }
            }
            if (document.getElementById('<%=txtdfee.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtdfee.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txtdfee.ClientID%>"), "Consultant Charges CAP");
                }
            }
            if (document.getElementById('<%=txtothers.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtothers.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txtothers.ClientID%>"), "Other CAP");
                }
            }
            if (document.getElementById('<%=TxtDurationCAP.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtDurationCAP.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtDurationCAP.ClientID%>"), "Duration of Stay(Days) CAP");
                }
            }
            if (document.getElementById('<%=TxtOTPackageCAP.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtOTPackageCAP.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtOTPackageCAP.ClientID%>"), "OT Package CAP");
                }
            }
            if (IsValid && document.getElementById('<%=TxtClaimno.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtClaimno.ClientID%>").value, "Claim No");
            }
            if (IsValid && document.getElementById('<%=TxtFileNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtFileNo.ClientID%>").value, "File No");
            }
            if (IsValid && document.getElementById('<%=TxtICD10.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtICD10.ClientID%>").value, "ICD 10 /Procedure Code");
            }
            if (IsValid && document.getElementById('<%=TxtCopayPercent.ClientID%>').value.length > 0) {
                IsValid = isDouble(document.getElementById("<%=TxtCopayPercent.ClientID%>"), "Co-Payment % / Absolute");
            }
            if (IsValid && document.getElementById('<%=TxtCoPayRemarks.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCoPayRemarks.ClientID%>").value, "Co-Payment Remarks");
            }
            if (IsValid && document.getElementById('<%=txtappamount.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtappamount.ClientID%>").value, "Approved Amount");
            }
            if (IsValid && document.getElementById('<%=txtappinwords.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtappinwords.ClientID%>").value, "Approved Amount in words");
            }
            if (document.getElementById('<%=TxtAdvisedBy.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtAdvisedBy.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtAdvisedBy.ClientID%>").value, "Advised By");
                }
            }

            if (document.getElementById('<%=TxtValidation.ClientID %>').value.length < 5) {
                alert("Please Enter Validation Remarks");
                document.getElementById('<%=TxtValidation.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=TxtValidation.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtValidation.ClientID%>").value, "Validation Remarks");
            }
            if (document.getElementById('<%=DdlCancellationType.ClientID %>').value == 0 && document.getElementById('<%=lblreqtypeh.ClientID %>').innerHTML == "CANCEL") {
                alert("Please Select  Cancellation Type");
                document.getElementById('<%=DdlCancellationType.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=hidPrevPre.ClientID %>').value == '0') {
                document.getElementById('<%=hidPrevPre.ClientID %>').value = 1;
                alert("Please Check for the \"Previous Claims\" link for previous related Claims");
                return false;
            }
            if (!IsValid) {
                return false;
            }
        }

        function CalculateCopayAbsValue() {
            var copaytype = document.getElementById('<%=TxtHidCoPayType.ClientID %>').value;
            var baseval = 0;
            if (copaytype.length > 0) {
                if (copaytype == "01") {
                    var appamount = parseFloat(document.getElementById('<%=txtappamount.ClientID %>').value);
                    if (appamount > 0) {
                        baseval = appamount;
                    }
                    else {
                        alert("Please Enter Approved Amount");
                        document.getElementById('<%=txtappamount.ClientID %>').focus();
                        document.getElementById('<%=LblAbsValue.ClientID%>').innerHTML = "";
                        document.getElementById('<%=TxtCopayPercent.ClientID %>').value = "";
                        return false;
                    }
                }
                else {
                    baseval = parseFloat(document.getElementById('<%=lbltcost.ClientID%>').innerHTML);
                }
                var copaymentperc = 0;
                if (document.getElementById('<%=TxtCopayPercent.ClientID %>').value.length > 0) {
                    copaymentperc = parseFloat(document.getElementById('<%=TxtCopayPercent.ClientID %>').value);
                }
                var absvalue = baseval * copaymentperc / 100;
                document.getElementById('<%=LblAbsValue.ClientID%>').innerHTML = Math.round(absvalue);
                document.getElementById('<%=txtHidAbsValue.ClientID%>').value = Math.round(absvalue);
            }
            else {
                alert("Please select Co-Payment Type");
                document.getElementById('<%=TxtCopayPercent.ClientID %>').value = "";
                return false;
            }
        }

        function SetCopayType(type) {
            document.getElementById('<%=TxtHidCoPayType.ClientID %>').value = type;
        }

        function showHideCoPayment(type) {

            if (document.getElementById('<%=TxtCopayPercent.ClientID %>')) {
                if (type == "Yes") {
                    document.getElementById('<%=TxtCopayPercent.ClientID %>').disabled = false;
                    document.getElementById('ctl00_ContentPlaceHolder1_rbCopayType_0').disabled = false;
                    document.getElementById('ctl00_ContentPlaceHolder1_rbCopayType_1').disabled = false;
                }
                else {
                    document.getElementById('<%=TxtCopayPercent.ClientID %>').disabled = true;
                    document.getElementById('ctl00_ContentPlaceHolder1_rbCopayType_0').disabled = true;
                    document.getElementById('ctl00_ContentPlaceHolder1_rbCopayType_1').disabled = true;
                    document.getElementById('ctl00_ContentPlaceHolder1_rbCopayType_0').checked = false;
                    document.getElementById('ctl00_ContentPlaceHolder1_rbCopayType_1').checked = false;
                    document.getElementById('<%=TxtHidCoPayType.ClientID %>').value = "";
                    document.getElementById('<%=TxtCopayPercent.ClientID %>').value = "";
                    document.getElementById('<%=txtHidAbsValue.ClientID %>').value = "";
                    document.getElementById('<%=LblAbsValue.ClientID %>').innerHTML = "";
                }
                document.getElementById('<%=TxtHidCopayment.ClientID %>').value = type;
            }
        }

        function ICDSelected(source, eventArgs) {
            var txtid = source.get_element().id;
            var icdcode = eventArgs.get_value();
            if (icdcode.length > 3) {
                document.getElementById('<%=TxtICD10.ClientID %>').value = icdcode;
            }
            else {
                document.getElementById('<%=TxtICD10.ClientID %>').value = icdcode;
            }
        }

        function ValidateCloseRem() {
            if (document.getElementById('<%=TxtCancelRemarks.ClientID %>').value.length < 3) {
                alert("Please Enter Remarks");
                document.getElementById('<%=TxtCancelRemarks.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=TxtCancelRemarks.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtCancelRemarks.ClientID%>").value, "Remarks")) {
                    return false;
                }
            }
            document.getElementById('<%=BtnCancelPreauth1.ClientID%>').style.visibility = 'hidden';
            setTimeout("document.getElementById('<%=BtnCancelPreauth1.ClientID%>').style.visibility='visible';", 20000);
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
    <%--<header class="navbar navbar-default navbar-fixed-top input-group-row" style="margin-top: 50px; padding-bottom: 0px !important;">
        <div class="form-header-navbar" style="text-align: center; align-self: end; width: 10%; border-bottom-right-radius: 50px;">
            <asp:ImageButton ID="Btn_HeaderHome" runat="server" ToolTip="Click here for move to Home page" Style="cursor: pointer;" ImageUrl="~/images/ICONS/Icon-Home-40.png" Height="20" />&nbsp;
         <asp:ImageButton ID="Btn_HeaderRefresh" runat="server" ToolTip="Click here for refresh the page" Style="cursor: pointer;" ImageUrl="~/images/ICONS/Icon-Refresh-40.png" Height="20" />
        </div>
        <div style="background: #f6f6f6; width: 90%;">
            <div class="formheader-mizoram">Preauth Details</div>
        </div>
    </header>--%>
    <%--    <div class="container-fluid" style="background: #fff; margin-top: 45px;">--%>
    <div class="row" style="background: #fff; margin-top: 45px;">
        <header class="navbar navbar-default navbar-fixed-top" style="top: 60px; padding-bottom: 0px; margin-bottom: 20px;">
            <div class="container-fluid justify-content-center" style="width: 100%;">
                <div class="formheader-mizoram">
                    <h3 style="font-weight: 700; color: #8b58c1 !important;">Preauth Details</h3>
                </div>
            </div>
        </header>
    </div>
    <div id="accordion">
        <div id="RefID" style="font-weight: 500; display: none;">
        </div>
        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
            <div class="card-body">
                <div class="container-fluid table-responsive mb-3">
                    <div class="row">
                        <div class="col-md-6">
                            <asp:Label ID="lblEmergencySubmit_Text" runat="server" Visible="false"></asp:Label>
                            <asp:Label ID="lblEmergencySubmit_Time" runat="server" Visible="false"></asp:Label>
                        </div>
                        <div class="col-12">
                            <div class="d-flex flex-column flex-md-row justify-content-between align-items-start align-items-md-center">

                                <!-- Left side: Ref ID and LockedBy -->
                                <div class="mb-2 mb-md-0">
                                    <%-- <a  class="btn btn-link p-0 text-decoration-none">
                Ref ID: <asp:Label ID="LBLRefId" runat="server"></asp:Label>
            </a>--%>
                                    <span class="btn btn-link p-0 text-decoration-none">Ref ID:
                <asp:Label ID="LBLRefId" runat="server"></asp:Label>
                                    </span>

                                    <asp:Label ID="LblLockedBy" runat="server" ForeColor="red" CssClass="ms-2"></asp:Label>
                                </div>

                                <!-- Right side: Links -->
                                <div class="d-flex flex-wrap gap-2">
                                    <asp:HyperLink ID="HLinkClaim" runat="server" Text="Claims" CssClass="btn btn-link p-0 text-decoration-none"></asp:HyperLink>

                                    <a id="a_ViewClaims" runat="server" target="_blank" visible="false" class="btn btn-link p-0 text-decoration-none">Previous Claims
                                    </a>

                                    <a id="a_mailBox" runat="server" target="_blank" class="btn btn-link p-0 text-decoration-none">
                                        <img runat="server" alt="Mail Box" id="ImgMailBox" src="~/images/ReadMail.gif" style="vertical-align: middle; border: 0;" />
                                        MailBox
                                    </a>

                                    <a id="a_RelClaims" runat="server" target="_blank" visible="false" class="btn btn-link p-0 text-decoration-none">Related Claims
                                    </a>

                                    <asp:LinkButton ID="btnCaseWithHeld" runat="server" OnClick="btnCaseWithHeld_Click" ForeColor="blue" Text="Case Withheld" Visible="false" CssClass="btn btn-link p-0 text-decoration-none"></asp:LinkButton>

                                    <asp:LinkButton ID="preDocument" runat="server" Text="Preauth Documents" OnClick="preDocument_Click" Visible="False" CssClass="btn btn-link p-0 text-decoration-none"></asp:LinkButton>

                                    <asp:LinkButton ID="claimDocument" runat="server" Text="Claims Documents" OnClick="claimDocument_Click" Visible="False" CssClass="btn btn-link p-0 text-decoration-none"></asp:LinkButton>
                                </div>
                            </div>
                        </div>

                    </div>
                    <div class="row">

                        <br />
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:GridView ID="HistoryGridView" runat="server" CssClass="custom-grid display"
                                    AutoGenerateColumns="False" OnRowDataBound="HistoryGridView_RowDataBound">
                                    <Columns>
                                        <asp:HyperLinkField DataTextField="historyid" DataNavigateUrlFields="historyid,refno"
                                            DataNavigateUrlFormatString="TPAhistoryView.aspx?refno={1}&amp;historyid={0}"
                                            HeaderText="History Id" />
                                        <asp:BoundField DataField="hosprequest" HeaderText="Hospital Request" />
                                        <asp:BoundField DataField="status" HeaderText="Payer Response" />
                                         <asp:BoundField DataField="datetime_new" HeaderText="Submittion Time" />
                                        <asp:BoundField DataField="preauthstatus" HeaderText="Status" />
                                        <asp:BoundField DataField="authorizedtime" HeaderText="Process Time" />
                                        <asp:BoundField DataField="appamount" HeaderText="Approved Amount" />
                                        <asp:BoundField DataField="approvedby" HeaderText="Processed By" />

                                        <asp:TemplateField HeaderText="Letter" Visible="false">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LBApprovalLetter" runat="server" OnClick="LBApprovalLetter_Click"
                                                    CssClass="btn btn-outline-primary btn-sm d-inline-flex align-items-center gap-1">
            <i class="bi bi-eye"></i> View
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <HeaderStyle CssClass="form-label small text-uppercase" />
                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                </asp:GridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div id="accordion2">
                        <div class="card" runat="server" id="divPatientInfo">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse2">Patient Information</a>
                            </div>
                            <div id="collapse2" class="collapse show" data-bs-parent="#accordion2">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Patient Name</asp:Label>
                                        <asp:Label ID="lblpname" runat="server" CssClass="form-label-value small"></asp:Label>
                                        <input type="hidden" runat="server" id="hid_pname" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Age</asp:Label>
                                        <asp:Label ID="lblage" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Sex</asp:Label>
                                        <asp:Label ID="lblsex" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblcardholder" runat="server" CssClass="form-label small">Family Head</asp:Label>
                                        <asp:Label ID="lblempname" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">

                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Payer</asp:Label>
                                        <asp:Label ID="lbltpa" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Relation with Primary Insured</asp:Label>
                                        <asp:Label ID="lblrelation" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Enrolled Type</asp:Label>
                                        <asp:Label ID="lblEnrolmentTypeDesc" runat="server" CssClass="form-label-value small"></asp:Label>
                                        <asp:HiddenField ID="hidEnrolmentType" runat="server" Value="0" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Aadhaar Seeding</asp:Label>
                                        <asp:Label ID="lblAadhaarSeeding" runat="server" CssClass="form-label-value small" />
                                        <asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
                                    </div>

                                </div>
                                <div class="row">
                                    <div class="col-sm-3" id="TD_EmpidLbl" runat="server" style="display: none;">
                                        <asp:Label ID="lblemployer" runat="server" CssClass="form-label small">Employer</asp:Label>
                                        <div id="TD_EmpidVal" runat="server">
                                            <asp:Label ID="lblcorporate" CssClass="form-label-value small" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-sm-3" id="TDempIdVal" runat="server">
                                        <asp:Label ID="TDempId" runat="server" CssClass="form-label small">Employee ID</asp:Label>
                                        <asp:Label ID="lblcid" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" style="display: none;">
                                        <asp:Label runat="server" CssClass="form-label small">Payer Zone</asp:Label>
                                        <asp:Label ID="LblPayerZone" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" style="display: none;">
                                        <asp:Label ID="lblAadharText" runat="server" CssClass="form-label small"></asp:Label>
                                        <asp:Label ID="LblAadharCardNo" runat="server" CssClass="form-label-value small" Style="width: 85%;"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small" ID="lblcardno">Family Card No./Membership ID</asp:Label>
                                        <asp:Label ID="lblpolno" CssClass="form-label-value small" runat="server"></asp:Label>
                                        <asp:LinkButton runat="server" Text="Card Data" ID="LBFindCardData" CssClass="d-block small" OnClientClick="return ShowPopup();" Style="display: none !important;"></asp:LinkButton>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LbltpaidH" runat="server" CssClass="form-label small">MUHCS ID</asp:Label>
                                        <asp:Label ID="lbltpaid" CssClass="form-label-value small" runat="server"></asp:Label>
                                        <asp:HyperLink ID="HLFindIdData" runat="server" Text="Member Data" CssClass="d-block small" NavigateUrl="" Target="_blank" Style="display: none !important;"></asp:HyperLink>

                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Reporting Date to Hospital</asp:Label>
                                        <asp:Label ID="lblDateOfReportingToNWH" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="Label6" runat="server" CssClass="form-label small">Marital Status</asp:Label>
                                        <asp:Label ID="lblMaritalStatus" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_PrmNum" runat="server" visible="false">
                                    <div class="col-sm-3">
                                        <asp:Label ID="LblTokenVal" runat="server" CssClass="form-label small">Card Issue Date</asp:Label>
                                        <asp:Label ID="LblTokenValData" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LblPrmNum" runat="server" CssClass="form-label small" Text="Premium paid receipt number"></asp:Label>
                                        <asp:Label ID="LblPrmNumData" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">If Patient Has Child</asp:Label>
                                        <asp:Label ID="lblChildYesNo" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Date of Birth of the Member</asp:Label>
                                        <asp:Label ID="lblDateOfBirth" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Mobile No.</asp:Label>
                                        <asp:Label ID="lblmobile" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Hospital</asp:Label>
                                        <asp:Label ID="lblHospname" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Address</asp:Label>
                                        <asp:Label ID="lbladdr" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Patient IP No.</asp:Label>
                                        <asp:Label ID="LBLIPNo" runat="server" Text="IP Number" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="Label9" runat="server" CssClass="form-label small">Pincode</asp:Label>
                                        <asp:Label ID="LblPostalCode" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">District</asp:Label>
                                        <asp:Label ID="LblDistrict" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>

                                </div>
                                <div class="row" style="display:none;">
                                <asp:Panel ID="TR_familyType" runat="server" Visible="false">
                                    <div class="row" id="TR_Village" runat="server">
                                        <div class="col-sm-3">
                                            <asp:Label ID="LblFamilyType_H" runat="server" CssClass="form-label small" Text="Family Type"></asp:Label>
                                            <asp:Label ID="LblFamilyType" runat="server" CssClass="form-label-value small" Visible="false" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="LblFamilyCardType_H" runat="server" CssClass="form-label small" Text="Family Card Type"></asp:Label>
                                            <asp:Label ID="LblFamilyCardType" runat="server" CssClass="form-label-value small" Visible="false" />
                                        </div>

                                        <div class="col-sm-3">
                                            <asp:Label runat="server" CssClass="form-label small">State</asp:Label>
                                            <asp:Label ID="LblState" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="Label1" runat="server" CssClass="form-label small">Telephone No. (with STD)</asp:Label>
                                            <asp:Label CssClass="form-label-value small" ID="LblTelephone" runat="server" />
                                        </div>
                                    </div>
                                </asp:Panel>
                                    </div>
                                <div class="row">



                                    <div class="col-sm-3" id="TDInscomp" runat="server" style="display: none;">
                                        <asp:Label ID="Label11" runat="server" CssClass="form-label small">Insurance Company</asp:Label>
                                        <asp:Label ID="LblInscompname" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_Occupation" runat="server" style="display:none;">
                                    <div class="col-sm-3">
                                        <asp:Label ID="LblPatient" runat="server" CssClass="form-label small" Text="Patient Occupation"></asp:Label>
                                        <asp:Label ID="LblPatOccupation" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LblOccupation" runat="server" CssClass="form-label small" Text="Main Member Occupation"></asp:Label>
                                        <asp:Label ID="LblMainMemberOccupation" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TR_AnnualIncome" runat="server">
                                        <asp:Label CssClass="form-label small" ID="LblMainMemberIncome" runat="server" Text="Main Member Annual Income" />
                                        <asp:Label CssClass="form-label-value small" ID="LblMainMemberIncomeData" runat="server" />
                                    </div>
                                </div>
                               
                                <asp:Panel ID="TR_EmpVillage" runat="server" Visible="false">
                                    <div class="row" runat="server">
                                        <div class="col-sm-3">
                                            <asp:Label ID="LblEmployerVillage" runat="server" CssClass="form-label small" Text="Employer/Cooperative Society Village" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="LblEmployerTaluk" runat="server" CssClass="form-label small" Text="Employer/Cooperative Society Taluk" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="LblEmployerVillageData" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="LblEmployerTalukData" runat="server" CssClass="form-label-value small" />
                                        </div>
                                    </div>
                                </asp:Panel>
                                <asp:Panel ID="TR_EmpDistrict" runat="server" Visible="false">
                                    <div class="row" runat="server">
                                        <div class="col-sm-3">
                                            <asp:Label ID="LblEmployerDistrict" runat="server" CssClass="form-label small" Text="Employer/Cooperative Society District" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="Label2" runat="server" CssClass="form-label small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="LblEmpDistrictData" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="Label4" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                    </div>
                                </asp:Panel>
                                <div class="row" style="display: none;">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="lblcardtype" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="lblpoltype" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="LblPayerDispensary" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="Lblcghsdisp1" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TRCGHS1" runat="server" style="display: none;">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">CGHS Token Card Validity</asp:Label>
                                        <asp:Label ID="LblCGHSValid" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <a id="aCGHSCard" href="http://cghs.nic.in/welcome.jsp" target="_blank">Check CGHS Card Validity</a>
                                        <asp:Label runat="server" CssClass="form-label small">State</asp:Label>
                                        <asp:Label ID="Label5" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none;">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="Label3" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="Label8" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="Label12" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="Label13" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none;">
                                    <div class="col-sm-3" style="display: none;">
                                        <asp:Label ID="Label7" runat="server" CssClass="form-label small">E-Mail ID</asp:Label>
                                        <asp:Label ID="lblmail" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" style="display: none;">
                                        <asp:Label runat="server" CssClass="form-label small">City/ Taluk</asp:Label>
                                        <asp:Label ID="LblCity" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="Label10" runat="server" CssClass="form-label small">Member Caste/Category</asp:Label>
                                        <asp:Label ID="LblMembCategory" runat="server" CssClass="form-label-value small" />
                                    </div>
                                     <div class="col-sm-3" style="display: none;">
                                            <asp:Label runat="server" CssClass="form-label small">Village</asp:Label>
                                            <asp:Label ID="LblVillage" runat="server" CssClass="form-label-value small" />
                                        </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="accordion3" style="display: none;">
                        <div class="card" runat="server" id="div6">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse3">NK-48</a>
                            </div>
                            <div id="collapse3" class="collapse show" data-bs-parent="#accordion3">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Beneficiary is treated under NK-48</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Ref NO</asp:Label>
                                        <asp:Label ID="NK48RefNo" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="accordion4" style="display:none;">
                        <div class="card" runat="server" id="div7">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse4">Referal Details</a>
                            </div>
                            <div id="collapse4" class="collapse show" data-bs-parent="#accordion4">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblReferalTypeLabel" Text="Referal Type" runat="server" CssClass="form-label small"></asp:Label>
                                        <asp:Label ID="lblReferalType" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" style="display:none;">
                                        <asp:Label ID="lblDateOfReferalLabel" runat="server" Text="Date of Referal" CssClass="form-label small"></asp:Label>
                                        <asp:Label ID="lblDateOfReferal" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblReferalIDLabel" runat="server" Text="Referal ID" CssClass="form-label small"></asp:Label>
                                        <asp:Label ID="lblReferalID" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblReferalRemarksLabel" runat="server" Text="Remarks" CssClass="form-label small"></asp:Label>
                                        <asp:Label ID="lblReferalRemarks" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="accordion5">
                        <div class="card" runat="server" id="div8">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse5">Medical Information</a>
                            </div>
                            <div id="collapse5" class="collapse show" data-bs-parent="#accordion5">
                                <div class="row">
                                    <div class="col-sm-3" id="Div9" runat="server">
                                        <asp:Label ID="lblChiefComplaintLabel" runat="server" Text="Chief Complaints" CssClass="form-label small"></asp:Label>
                                        <asp:Label ID="lblaail" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblDurationLabel" runat="server" Text="Duration Of Present Ailment" CssClass="form-label small"></asp:Label>
                                        <asp:Label ID="lbldurpail" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LblPastHistoryLabel" runat="server" Text="Past History Of Present Ailment" CssClass="form-label small"></asp:Label>
                                        <asp:Label ID="lblehpail" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="Div10" runat="server">
                                        <asp:Label ID="lblClinicalFindingsLabel" runat="server" Text="Relevant Clinical Findings" CssClass="form-label small"></asp:Label>
                                        <asp:Label ID="lblrcf" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_dueAlcohol" runat="server">
                                    <div class="col-sm-12">
                                        <asp:Label ID="lblDueToIllnessLabel" runat="server" Text="Whether present illness is due to" CssClass="form-label small"></asp:Label>
                                        <asp:CheckBoxList ID="CBLIllnessReasons" runat="server" RepeatDirection="Horizontal" Enabled="false"
                                            CssClass="form-check small" Font-Size="9px">
                                        </asp:CheckBoxList>
                                    </div>
                                </div>
                                <div class="row" id="TR_PEDComplication" runat="server" style="display: none;">
                                    <div class="col-sm-3">
                                        <asp:Label ID="Label14" runat="server" Text="Whether present ailment is a complication of any CHRONIC/ PRE-EXISTING disease / Operation"
                                            CssClass="form-label small"></asp:Label>
                                        <asp:Label ID="lblpay" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                </div>


                            </div>
                        </div>
                    </div>
                    <div id="accordion6">
                        <div class="card" runat="server" id="div11">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse6">Clinical Findings</a>
                            </div>
                            <div id="collapse6" class="collapse show" data-bs-parent="#accordion6">
                                <div class="row" id="TR_BP0" runat="server">
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblbpLabel" runat="server" CssClass="form-label small">Blood Pressure</asp:Label>
                                        <asp:Label ID="lblbp" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblpaLabel" runat="server" CssClass="form-label small">Physical Appearance</asp:Label>
                                        <asp:Label ID="lblpa" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TR_BP1" runat="server">
                                        <asp:Label ID="lblcsvLabel" runat="server" Text="Cardiovascular System" CssClass="form-label small"></asp:Label>
                                        <asp:Label ID="lblcsv" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblrsLabel" runat="server" CssClass="form-label small">Respiratory System</asp:Label>
                                        <asp:Label ID="lblrs" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_BP" runat="server">
                                    <div class="col-sm-3">
                                        <asp:Label ID="LblPulseLabel" runat="server" CssClass="form-label small">Pulse</asp:Label>
                                        <asp:Label ID="LblPulse" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>

                                    <div class="col-sm-3">
                                        <asp:Label ID="LblCNSLabel" runat="server" CssClass="form-label small">Central Nervous System</asp:Label>
                                        <asp:Label ID="LblCNS" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>

                                    <div class="col-sm-3">
                                        <asp:Label ID="lblTemperatureLabel" runat="server" CssClass="form-label small">Temperature</asp:Label>
                                        <asp:Label ID="lblTemperature" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                   
                    <div id="accordion7">
                        <div class="card" runat="server" id="div12">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse7">Diagnosis</a>
                            </div>
                            <div id="collapse7" class="collapse show" data-bs-parent="#accordion7">
                                <div class="row">
                                    <div class="col-sm-9">
                                        <asp:Label ID="lblprodiagLabel" runat="server" Text="Provisional Diagnosis" CssClass="form-label small"></asp:Label>
                                        <asp:Label ID="lblprodiag" runat="server" CssClass="form-label-value small" />

                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LblIcdCode_H" runat="server" Text="ICD Code" CssClass="form-label small"></asp:Label>
                                        <asp:Label ID="lblicd" runat="server" CssClass="form-label-value small" />
                                    </div>
                                </div>
                                <div class="row" runat="server" id="ProvDiag1">
                                    <div class="col-sm-9">
                                        <asp:Label ID="LBLPDIAGNOSIS2" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LBLICD2" runat="server" CssClass="form-label-value small" />
                                    </div>
                                </div>
                                <div class="row" runat="server" id="ProvDiag2">
                                    <div class="col-md-9">
                                        <asp:Label ID="LBLPDIAGNOSIS3" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-md-3">
                                        <asp:Label ID="LBLICD3" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" runat="server" id="ProvDiag3">
                                    <div class="col-md-9">
                                        <asp:Label ID="LBLPDIAGNOSIS4" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-md-3">
                                        <asp:Label ID="LBLICD4" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" runat="server" id="ProvDiag4">
                                    <div class="col-md-9">
                                        <asp:Label ID="LBLPDIAGNOSIS5" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-md-3">
                                        <asp:Label ID="LBLICD5" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                </div>



                            </div>
                        </div>
                    </div>
                    <div id="accordion8">
                        <div class="card" runat="server" id="div13">
                            <div class="card-header" id="LblICDPcsCode_H" runat="server">
                                <a data-bs-toggle="collapse" href="#collapse8">Plan of Treatment</a>
                                <a data-bs-toggle="collapse" href="#collapse8" style="margin-right: 15%;">ICD 10 PCS Code</a>
                            </div>
                            <div id="collapse8" class="collapse show" data-bs-parent="#accordion8">
                                <div class="row">
                                    <div class="col-sm-6">
                                        <asp:Label ID="lblTreatmentTypeLabel" runat="server" Text="Treatment Type" CssClass="form-label small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblTreatmentType" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <asp:Label ID="lblInvestigationsLabel" runat="server" Text="Investigations" CssClass="form-label small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblpltreat" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblcpt" runat="server" CssClass="form-label-value small" />
                                    </div>
                                </div>
                                <div class="row" runat="server" id="PLTTable1">
                                    <div class="col-sm-6">
                                        <asp:Label runat="server" Text="Intensive Care" CssClass="form-label small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LBLINTENSIVECARE" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LBLCPTCODE2" runat="server" CssClass="form-label-value small" />
                                    </div>
                                </div>
                                <div class="row" runat="server" id="PLTTable2">
                                    <div class="col-sm-6">
                                        <asp:Label runat="server" Text="Medical Management" CssClass="form-label small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LBLMEDICALMANGEMENT" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LBLCPTCODE3" runat="server" CssClass="form-label-value small" />
                                    </div>
                                </div>
                                <div class="row" runat="server" id="PLTTable3">
                                    <div class="col-sm-6">
                                        <asp:Label runat="server" Text="Surgical Management" CssClass="form-label small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LBLSURGICALMANAGEMENT" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LBLCPTCODE4" runat="server" CssClass="form-label-value small" />
                                    </div>
                                </div>
                                <div class="row" runat="server" id="PLTTable4">
                                    <div class="col-sm-6">
                                        <asp:Label runat="server" Text="Other Treatments" CssClass="form-label small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LBLPROPOSEDOTHERS" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LBLCPTCODE5" runat="server" CssClass="form-label-value small" />
                                    </div>
                                </div>
                                <div class="row" runat="server" id="TR_TypeofAnesthesia">
                                    <div class="col-sm-6">
                                        <asp:Label runat="server" Text="If surgery, type of Anesthesia" CssClass="form-label small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:CheckBoxList ID="CBLAnesthesiaType" runat="server" CssClass="form-check small" RepeatDirection="Horizontal" Enabled="false"></asp:CheckBoxList>
                                    </div>
                                    <div class="col-sm-3">
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="accordion9">
                        <div class="card" runat="server" id="TR_Pre0">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse9">Pre Existing Ailments</a>
                            </div>
                            <div id="collapse9" class="collapse show" data-bs-parent="#accordion9">
                                <div class="row">
                                    <div class="col-sm-3" runat="server" id="TR_Pre1">
                                        <asp:Label runat="server" CssClass="form-label small">Hypertension</asp:Label>
                                        <asp:Label ID="lblhyper" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3" id="TR_Pre3" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Heart Disease</asp:Label>
                                        <asp:Label ID="lblheart" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3" id="TR_Pre4" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">COPD</asp:Label>
                                        <asp:Label ID="lblcopd" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3" runat="server" id="TR_Pre5">
                                        <asp:Label ID="lblAsthmaLabel" runat="server" CssClass="form-label small" Text="Asthma"></asp:Label>
                                        <asp:Label ID="lblastama" runat="server" CssClass="form-label-value small" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3" runat="server" id="TR_Pre7">
                                        <asp:Label ID="lblEpilepsyLabel" runat="server" CssClass="form-label small">Epilepsy</asp:Label>
                                        <asp:Label ID="lblEpilepsy" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3" id="TR_Pre8" runat="server">
                                        <asp:Label ID="lblCancerLabel" runat="server" CssClass="form-label small">Cancer</asp:Label>
                                        <asp:Label ID="LblCancer" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3" id="TR_Pre9" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Arthritis</asp:Label>
                                        <asp:Label ID="lblarthiritis" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3" runat="server" id="TR_Pre10">
                                        <asp:Label ID="Label18" runat="server" CssClass="form-label small">Congenital Disease</asp:Label>
                                        <asp:Label ID="LblCongDisease" runat="server" CssClass="form-label-value small" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3" runat="server" id="TR_Pre12">
                                        <asp:Label runat="server" CssClass="form-label small">Other Diseases</asp:Label>
                                        <asp:Label ID="lblothers" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3" id="TR_Pre2" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Diabetes</asp:Label>
                                        <asp:Label ID="lbldiabet" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Alcohol/Drugs Intoxication</asp:Label>
                                        <asp:Label ID="AlcoholLBL" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3" id="TR_Pre13" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small" ID="lblSmokingLabel">Smoking History</asp:Label>
                                        <asp:Label ID="lblsmoking" runat="server" CssClass="form-label-value small" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3" id="TR_Pre11" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Consanguineous Marriage</asp:Label>
                                        <asp:Label ID="LblConsagMarriage" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3" id="TR_Pre6" runat="server" style="display: none;">
                                        <asp:Label ID="lblSTDLabel" runat="server" Text="S.T.D./HIV" CssClass="form-label small"></asp:Label>
                                        <asp:Label ID="lblstd" runat="server" CssClass="form-label-value small" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="accordion10" style="display:none;">
                        <div class="card" runat="server" id="div2">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse10">Maternity Details</a>
                            </div>
                            <div id="collapse10" class="collapse show" data-bs-parent="#accordion10">
                                <div class="row" id="TR_Maternity" runat="server">
                                    <div class="col-sm-3" id="Div4" runat="server">
                                        <asp:Label ID="lblGLabel" runat="server" CssClass="form-label small" Text="G"></asp:Label>
                                        <asp:Label ID="LBLG" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblPLabel" runat="server" CssClass="form-label small" Text="T"></asp:Label>
                                        <asp:Label ID="LBLP" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblLLabel" runat="server" CssClass="form-label small" Text="L"></asp:Label>
                                        <asp:Label ID="LBLL" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblALabel" runat="server" CssClass="form-label small" Text="A"></asp:Label>
                                        <asp:Label ID="LBLA" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_Maternity1" runat="server">
                                    <div class="col-sm-3" id="Div14" runat="server">
                                        <asp:Label ID="lblLMPLabel" runat="server" CssClass="form-label small" Text="LMP Date"></asp:Label>
                                        <asp:Label ID="LBLLMP" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblEDDLabel" runat="server" CssClass="form-label small" Text="EDD Date"></asp:Label>
                                        <asp:Label ID="LBLEDD" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblExpectedModeLabel" runat="server" CssClass="form-label small" Text="Expected Delivery Mode"></asp:Label>
                                        <asp:Label ID="LBLExpected" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                    </div>
                                </div>
                                <div class="row" id="TR_RTA0" runat="server">
                                    <div class="col-sm-12">
                                        <asp:Label runat="server" CssClass="form-label small"><b>In case of RTA</b></asp:Label>
                                    </div>
                                    <br />
                                    <div class="row" runat="server" id="TR_RTA1">
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblInjuryCauseLabel" runat="server" Text="Cause of Injury" CssClass="form-label small"></asp:Label>
                                            <textarea id="txtinjuri" rows="4" runat="server" class="form-label-value small" readonly></textarea>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblAccidentDateLabel" runat="server" Text="Date of Accident" CssClass="form-label small"></asp:Label>
                                            <input id="txtinjurydate" class="form-label-value small" type="text" runat="server" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblMLCLabel" runat="server" Text="MLC/Non-MLC" CssClass="form-label small"></asp:Label>
                                            <asp:Label CssClass="form-label-value small" ID="LblMLC" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblFIRLabel" runat="server" Text="F.I.R / MLC / Non-MLC / Doc Certificate" CssClass="form-label small"></asp:Label>
                                            <asp:Label CssClass="form-label-value small" ID="FIRLBL" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="accordion11">
                        <div class="card" runat="server" id="div3">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse11">Hospital Information</a>
                            </div>
                            <div id="collapse11" class="collapse show" data-bs-parent="#accordion11">
                                <div class="row">
                                    <div class="col-sm-3" id="Div15" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Admission Date</asp:Label>
                                        <asp:Label ID="lbladate" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Expected Date of Surgery</asp:Label>
                                        <asp:Label ID="lblExpectedDateOfSurgery" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Discharge Date</asp:Label>
                                        <asp:Label ID="lblddate" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Duration of stay in ICU (Days)</asp:Label>
                                        <asp:Label ID="lblIcuDuration" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none;">
                                    <div class="col-sm-3" id="Div16" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Treating Doctor 1</asp:Label>
                                        <asp:Label ID="lbldoctor" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Specialization 1</asp:Label>
                                        <asp:Label ID="lblDocDesign" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Reg. No 1</asp:Label>
                                        <asp:Label ID="lblregistrationno" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Phone No 1</asp:Label>
                                        <asp:Label ID="lbldphone" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none;">
                                    <div class="col-sm-3" id="Div27" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Treating Doctor 2</asp:Label>
                                        <asp:Label ID="lbldoctor2" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Specialization 2</asp:Label>
                                        <asp:Label ID="lblDocDesign2" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Reg. No 2</asp:Label>
                                        <asp:Label ID="lblregistrationno2" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Phone No 2</asp:Label>
                                        <asp:Label ID="lbldphone2" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none;">
                                    <div class="col-sm-3" id="Div17" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Treating Doctor 3</asp:Label>
                                        <asp:Label ID="lbldoctor3" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Specialization 3</asp:Label>
                                        <asp:Label ID="lblDocDesign3" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Reg. No 3</asp:Label>
                                        <asp:Label ID="lblregistrationno3" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Phone No 3</asp:Label>
                                        <asp:Label ID="lbldphone3" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none">
                                    <div class="col-sm-3" id="Div18" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Discharge Date Updated By LO</asp:Label>
                                        <asp:Label ID="lblddate_lo" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">FollowUp Date</asp:Label>
                                        <asp:Label ID="lblFollowupDate" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                    </div>
                                    <div class="col-sm-3">
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3" id="Div19" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Duration of Stay in Room (Days)</asp:Label>
                                        <asp:Label ID="lblRoomDuration" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Total Duration of Stay (Days)</asp:Label>
                                        <asp:Label ID="lbldurstay" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Room Type/Room No./Bed No.</asp:Label>
                                        <asp:Label ID="lblrtype" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Request Type</asp:Label>
                                        <asp:Label ID="lblreqtypeh" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_ConsultDrChg" runat="server" style="display: none">
                                    <div class="col-sm-3" id="Div20" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Consultant Doctor Charges</asp:Label>
                                        <asp:Label ID="lbldfee" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TR_DutyDrChg" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Duty Doctor Charges</asp:Label>
                                        <asp:Label ID="lbldutydoctor" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Nursing Charges</asp:Label>
                                        <asp:Label ID="lblnursingcharges" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="Tr_RoomChg" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Room Charges/Day</asp:Label>
                                        <asp:Label ID="lblrrent" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="Div21" runat="server">
                                    <div class="col-sm-3" id="Div22" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">ICU Charges/Day</asp:Label>
                                        <asp:Label ID="lblicucharges" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TR_medicineChg" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Medicine Charges</asp:Label>
                                        <asp:Label ID="lblmedicine" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Investigation Charges</asp:Label>
                                        <asp:Label ID="lblicharge" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="Div24" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">OT Charges</asp:Label>
                                        <asp:Label ID="lblexpen" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="Div23" runat="server">
                                    <div class="col-sm-3" id="TR_SurgeonChg" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Surgeon Charges</asp:Label>
                                        <asp:Label ID="LblSurgeonCharges" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="Div26" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Assistant Surgeon Charges</asp:Label>
                                        <asp:Label ID="LblAsstSurgeon" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TR_AnethesiaChg" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Anesthesia Charges</asp:Label>
                                        <asp:Label ID="LblAnesthesia" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="Div28" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Other Charges</asp:Label>
                                        <asp:Label ID="lblhosinfoothers" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="Div25" runat="server" style="display: none;">
                                    <div class="col-sm-3" id="TR_ImplantName" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Implant Name</asp:Label>
                                        <asp:Label ID="lblImplantName" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="Div30" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Implant Charges</asp:Label>
                                        <asp:Label ID="LblImplantCharges" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TR_ConSumeChg" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Consumables Charges</asp:Label>
                                        <asp:Label ID="LblConsumables" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="Div32" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Diet Charges</asp:Label>
                                        <asp:Label ID="lblDiet" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="Div31" runat="server" style="display: none;">
                                    <div class="col-sm-3" id="TR_BedSideChg" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">BedSide Procedure Charges</asp:Label>
                                        <asp:Label ID="LblBedsidecharges" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="PH_PackageDesc" runat="server" style="display: none;">
                                    <div class="col-sm-12" id="Div33" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Category - Package Description : Charges</asp:Label>
                                        <asp:Label ID="lblPackageRate" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="Div29" runat="server" style="display: none;">
                                    <div class="col-sm-3" id="Div34" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Treatment/Procedure Code & Package</asp:Label>
                                        <asp:Label ID="TxtPackage" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="Div35" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Package Cost</asp:Label>
                                        <asp:Label ID="TxtSelrate" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="Div36" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">No of Days</asp:Label>
                                        <asp:Label ID="txtPackage_Count" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="Div37" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Package Sub Total</asp:Label>
                                        <asp:Label ID="lblPackage_SubTotal" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="PHAdditionalPackages" runat="server">
                                    <div class="row" runat="server" id="TR_Package2" style="display: none;">
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtPackage1" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtSelrate1" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="txtPackage1_Count" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblPackage1_SubTotal" runat="server" CssClass="form-label-value small" />
                                        </div>
                                    </div>
                                    <div class="row" runat="server" id="Div1" style="display: none;">
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtPackage2" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtSelrate2" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="txtPackage2_Count" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblPackage2_SubTotal" runat="server" CssClass="form-label-value small" />
                                        </div>
                                    </div>
                                    <div class="row" runat="server" id="TR_Package3" style="display: none;">
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtPackage3" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtSelrate3" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="txtPackage3_Count" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblPackage3_SubTotal" runat="server" CssClass="form-label-value small" />
                                        </div>
                                    </div>
                                    <div class="row" runat="server" id="TR_Package4" style="display: none;">
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtPackage4" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtSelrate4" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="txtPackage4_Count" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblPackage4_SubTotal" runat="server" CssClass="form-label-value small" />
                                        </div>
                                    </div>
                                    <div class="row" runat="server" id="TR_Package5" style="display: none;">
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtPackage5" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtSelrate5" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="txtPackage5_Count" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblPackage5_SubTotal" runat="server" CssClass="form-label-value small" />
                                        </div>
                                    </div>
                                    <div class="row" runat="server" id="TR_Package6" style="display: none;">
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtPackage6" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtSelrate6" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="txtPackage6_Count" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblPackage6_SubTotal" runat="server" CssClass="form-label-value small" />
                                        </div>
                                    </div>
                                    <div class="row" runat="server" id="TR_Package7" style="display: none;">
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtPackage7" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtSelrate7" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="txtPackage7_Count" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblPackage7_SubTotal" runat="server" CssClass="form-label-value small" />
                                        </div>
                                    </div>
                                    <div class="row" runat="server" id="TR_Package8" style="display: none;">
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtPackage8" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtSelrate8" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="txtPackage8_Count" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblPackage8_SubTotal" runat="server" CssClass="form-label-value small" />
                                        </div>
                                    </div>
                                    <div class="row" runat="server" id="TR_Package9" style="display: none;">
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtPackage9" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtSelrate9" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="txtPackage9_Count" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblPackage9_SubTotal" runat="server" CssClass="form-label-value small" />
                                        </div>
                                    </div>
                                    <div class="row" runat="server" id="TR_Package10" style="display: none;">
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtPackage10" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="TxtSelrate10" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="txtPackage10_Count" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblPackage10_SubTotal" runat="server" CssClass="form-label-value small" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12" style="display: none;">
                                        <div class="card-header">
                                            <label class="form-label small">Package Pre & Post Operative Investigation</label>
                                        </div>
                                        <asp:GridView CssClass="custom-grid display" ID="GV_Packages" runat="server" AutoGenerateColumns="False" ShowHeaderWhenEmpty="True">
                                            <Columns>
                                                <asp:BoundField DataField="PROCEDURE_NAME" HeaderText="Package Description" />
                                                <asp:BoundField DataField="PREOPINVESTIGATION" HeaderText="Pre Operative Investigation" />
                                                <asp:BoundField DataField="POSTOPINVESTIGATION" HeaderText="Post Operative Investigation" />
                                            </Columns>
                                            <HeaderStyle CssClass="table-light fw-semibold" />
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3" id="Div38" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Treatment Cost</asp:Label>
                                        <asp:Label ID="lbltcost" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">In Words (INR)</asp:Label>
                                        <asp:Label ID="lblcinwords" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>

                                </div>
                                <div class="row">
                                    <div class="col-sm-6" id="Div39" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">High Risk Consent Remarks</asp:Label>
                                        <asp:TextBox ID="casesheettb" class="form-label-value small-multi w-100" TextMode="MultiLine" Rows="2" ReadOnly="True" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:Label runat="server" CssClass="form-label small">Counseling Doctor Remarks</asp:Label>
                                        <asp:TextBox ID="txtCounselingDoctorRemarks" class="form-label-value small-multi w-100" TextMode="MultiLine" Rows="2" ReadOnly="True" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row" id="PH_CommteAppFile" runat="server" style="display: none;">
                                    <div class="col-sm-6" id="TR_CommteAppFile" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Upload Committee Approved File</asp:Label>
                                        <asp:LinkButton ID="lnkCommteAppFile" runat="server" OnClick="lnkCommteAppFile_Click"></asp:LinkButton>
                                        <asp:HiddenField ID="hidCommteAppFile" runat="server" Value="1" />
                                    </div>
                                </div>
                                <div class="row" id="PH_CancelFile" runat="server" style="display: none;">
                                    <div class="col-sm-6" id="td_CancellationType" runat="server">
                                        <asp:Label ID="Tr_cancelfile" runat="server" CssClass="form-label small">Cancellation Type</asp:Label>
                                        <asp:Label ID="LblCancellationType" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-6" id="Div40" runat="server">
                                        <asp:Label ID="Label15" runat="server" CssClass="form-label small">Upload Cancellation File</asp:Label>
                                        <asp:LinkButton ID="lnkCancelfile" runat="server" OnClick="lnkCancelfile_Click"></asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="accordion12">
                        <div class="card" runat="server" id="div41">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse12">Procedure & Doctore Details</a>
                            </div>
                            <div id="collapse12" class="collapse show" data-bs-parent="#accordion12">
                                <div class="row" id="divPackageList" runat="server">
                                    <div class="col-sm-12">
                                        <asp:UpdatePanel ID="UpdatePanelGrid" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                 <asp:GridView ID="GridViewPackageDetails" runat="server"
     AutoGenerateColumns="False"
     DataKeyNames="SpecialityID,PackageCode,ProcedureCode,StratificationCode,NoOfDays,IsDeletable"
     CssClass="custom-grid display"
     ShowFooter="true">
     <Columns>
         <asp:BoundField DataField="Type" HeaderText="Type" />
         <asp:BoundField DataField="Speciality" HeaderText="Speciality" />
         <asp:BoundField DataField="PackageName" HeaderText="Package Name" />
         <asp:BoundField DataField="ProcedureName" HeaderText="Treatment/Procedure" />
         <asp:BoundField DataField="StratificationDesc" HeaderText="Stratification" />
         <asp:BoundField DataField="StratificationAmt" HeaderText="Stratification Amt" />
         <asp:BoundField DataField="SubStratificationDesc" HeaderText="Sub Stratification" />
         <asp:BoundField DataField="SubStratificationAmt" HeaderText="Sub Strat Amt"
             ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" />

         <asp:BoundField DataField="PackageCost" HeaderText="Procedure Cost"
             DataFormatString="{0:N0}" ItemStyle-Width="120px" HeaderStyle-Width="120px"
             ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" />

         <asp:BoundField DataField="ImplantCode" HeaderText="Implant Code"
             DataFormatString="{0:N0}" ItemStyle-Width="120px" HeaderStyle-Width="120px"
             ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" Visible="false" />

         <asp:BoundField DataField="ImplantName" HeaderText="Implant Name"
             DataFormatString="{0:N0}" ItemStyle-Width="120px" HeaderStyle-Width="120px"
             ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" />

         <asp:BoundField DataField="ImplantCost" HeaderText="Implant Cost"
             DataFormatString="{0:N0}" ItemStyle-Width="120px" HeaderStyle-Width="120px"
             ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" />

         <asp:BoundField DataField="SubTotal" HeaderText="Effective Cost"
             DataFormatString="{0:N0}" ItemStyle-Width="120px" HeaderStyle-Width="120px"
             ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" Visible="true" />


     </Columns>
 </asp:GridView>

                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                                <!-- Doctor List Section -->
                                <div class="row" id="divDoctorList" runat="server">
                                    <div class="col-sm-12">
                                        <asp:UpdatePanel ID="UpdatePanelDoctor" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView ID="GridViewDoctorDetails" runat="server"
     AutoGenerateColumns="False"
     CssClass="custom-grid display" DataKeyNames="SpecialityId,IsDeletable">
     <Columns>
         <asp:BoundField DataField="DoctorName" HeaderText="Doctor Name" />
         <asp:BoundField DataField="DoctorRegNo" HeaderText="Doctor Reg No" />
         <asp:BoundField DataField="DoctorSpecialization" HeaderText="Specialization" />
         <asp:BoundField DataField="MobileNo" HeaderText="MobileNo" />
         <asp:BoundField DataField="SPECIALITYNAME" HeaderText="Speciality Name" />
         <asp:BoundField DataField="procedureCode" HeaderText="Procedure Code" />

     </Columns>
 </asp:GridView>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                                <div class="row" id="TRCGHS_RoomType" runat="server" style="display: none;">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small"> If Card Holder is choosing a higher entitlement (Room Type)</asp:Label>
                                        <asp:Label ID="lblHigherRoomtype" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Member Consent and Reason</asp:Label>
                                        <asp:Label ID="lblMemberConsentReason" runat="server" CssClass="form-label-value small" />
                                    </div>
                                </div>
                                <div class="row" id="Div42" runat="server">
                                    <div class="col-sm-12">
                                        <asp:Image ID="ImgInternalmsg" runat="server" ImageUrl="~/images/ReadMail.gif" CssClass="me-2" Style="vertical-align: middle; border: 0;" />
                                        <asp:LinkButton ID="lblinternalMsg" runat="server" OnClick="a_intMessages_Click" CssClass="fw-semibold text-primary small"> Internal Messages </asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="accordion13">
                        <div class="card" runat="server" id="div43">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse13">Attachment Details</a>
                            </div>
                            <div id="collapse13" class="collapse show" data-bs-parent="#accordion13">
                                <div class="row" id="Div44" runat="server" style="display: none;">
                                    <div class="col-sm-3">
                                        <asp:LinkButton ID="LbDownloadAll" runat="server" OnClick="LbDownloadAll_OnClick" CssClass="btn btn-primary btn-sm" Visible="false"><i class="bi bi-download"></i>&nbsp;Download Consolidated File
                                        </asp:LinkButton>
                                        <asp:HyperLink ID="lnk_OTNotes" runat="server" NavigateUrl="" CssClass="btn btn-primary btn-sm"> &nbsp; OT Notes/Discharge Summary &nbsp;  </asp:HyperLink>
                                    </div>
                                </div>
                                <div class="row" id="Div45" runat="server">
                                    <div class="col-sm-12">
                                                           <asp:GridView ID="GridViewShowUploadedFiles" runat="server" AutoGenerateColumns="False" CssClass="custom-grid display" Width="100%"
                        OnSelectedIndexChanged="GridViewShowUploadedFiles_SelectedIndexChanged">
                        <AlternatingRowStyle BackColor="GhostWhite" />
                        <Columns>
                            <asp:BoundField DataField="proc_code" HeaderText="Procedure Code">
                                <HeaderStyle Width="10%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="DocumentLabel" HeaderText="Document Type">
                                <HeaderStyle Width="20%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="filepath" HeaderText="File Path">
                                <HeaderStyle Width="40%" />
                            </asp:BoundField>
                            <asp:BoundField DataField="remarks" HeaderText="Remarks">
                                <HeaderStyle Width="30%" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Download">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDownload"
                                        runat="server"
                                        CommandName="Select"
                                        CssClass="btn btn-primary btn-sm text-white d-inline-flex align-items-center">
<i class="bi bi-download me-1"></i> Download
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <PagerTemplate>
                            <div class="pager d-flex align-items-center gap-2 small">
                                <asp:LinkButton ID="lnkFirst" runat="server" CommandName="Page"
                                    CommandArgument="First" Text="«" CssClass="btn btn-light btn-sm" />
                                <asp:LinkButton ID="lnkPrev" runat="server" CommandName="Page"
                                    CommandArgument="Prev" Text="‹" CssClass="btn btn-light btn-sm" />
                                <asp:Label ID="lblPageInfo" runat="server" CssClass="form-label small"
                                    Text='<%# "Page " + (((GridView)Container.NamingContainer).PageIndex + 1) + " of " + ((GridView)Container.NamingContainer).PageCount %>' />
                                <asp:LinkButton ID="lnkNext" runat="server" CommandName="Page"
                                    CommandArgument="Next" Text="›" CssClass="btn btn-light btn-sm" />
                                <asp:LinkButton ID="lnkLast" runat="server" CommandName="Page"
                                    CommandArgument="Last" Text="»" CssClass="btn btn-light btn-sm" />
                            </div>
                        </PagerTemplate>
                    </asp:GridView>
                                    </div>
                                </div>
                                <div class="row" id="Div46" runat="server">
                                    <div class="col-sm-12">
                                        <asp:GridView ID="GridUploadVedio"
                                            runat="server"
                                            AutoGenerateColumns="False"
                                            CssClass="table table-bordered table-sm table-hover small"
                                            Width="100%"
                                            OnSelectedIndexChanged="GridUploadVedio_SelectedIndexChanged">
                                            <AlternatingRowStyle BackColor="GhostWhite" />
                                            <Columns>
                                                <asp:BoundField DataField="uploadedvediosfiles" HeaderText="Uploaded Video Files">
                                                    <HeaderStyle Width="40%" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="remarks" HeaderText="Remarks">
                                                    <HeaderStyle Width="45%" />
                                                </asp:BoundField>
                                                <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
                                            </Columns>
                                            <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                        </asp:GridView>
                                    </div>
                                </div>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Label ID="MessageLBL" runat="server" CssClass="text-danger fw-bold small d-block" Style="display: none;"></asp:Label>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="BtnSaveYes" />
                                        <asp:AsyncPostBackTrigger ControlID="btnCaseWithHeld" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <asp:Panel ID="trhispatientdetails" runat="server" Visible="false" CssClass="card border-0 shadow-sm rounded-4 p-3 mb-4">
                                    <h6 class="text-uppercase text-secondary fw-semibold mb-3 small">HMIS Application Patient Details</h6>
                                    <asp:GridView CssClass="table table-bordered table-sm custom-grid mb-0"
                                        ID="grid_hispatientdetails" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" ShowHeaderWhenEmpty="true"
                                        OnSelectedIndexChanged="grid_hispatientdetails_SelectedIndexChanged">

                                        <Columns>
                                            <asp:BoundField DataField="serialno" HeaderText="S No." />
                                            <asp:BoundField DataField="lab_result" HeaderText="Lab Result" />
                                            <asp:BoundField DataField="radiology_result" HeaderText="Radiology Result" />
                                            <asp:BoundField DataField="investigation_result" HeaderText="Investigation Result" />
                                            <asp:BoundField DataField="other_uploads" HeaderText="Other Uploads" />
                                            <asp:BoundField DataField="comments" HeaderText="Comments" />
                                            <asp:BoundField DataField="submission_date" HeaderText="Submission Date" />
                                            <asp:BoundField DataField="doctor_name" HeaderText="Doctor Name" />
                                            <asp:BoundField DataField="department" HeaderText="Department" />
                                            <asp:BoundField DataField="institution_name" HeaderText="Institution Name" />
                                            <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
                                        </Columns>

                                        <EmptyDataTemplate>No Record Available</EmptyDataTemplate>
                                        <HeaderStyle CssClass="table-light fw-semibold text-dark small" />
                                        <AlternatingRowStyle BackColor="GhostWhite" />
                                    </asp:GridView>
                                    <asp:LinkButton ID="linkhisfile" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="Hisfile"></asp:LinkButton>
                                </asp:Panel>
                                <!-- HMIS Application Remarks -->
                                <asp:Panel ID="trnmidetails" runat="server" Visible="false" CssClass="card border-0 shadow-sm rounded-4 p-3 mb-4">
                                    <h6 class="text-uppercase text-secondary fw-semibold mb-3 small">HMIS Application Remarks</h6>

                                    <asp:UpdatePanel ID="UpdatePanel7" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:GridView ID="gredhisnmi" runat="server"
                                                Width="100%" AutoGenerateColumns="False" AllowSorting="True"
                                                CssClass="table table-bordered table-sm custom-grid mb-0">

                                                <Columns>
                                                    <asp:BoundField DataField="remarks" HeaderText="Remarks" />
                                                    <asp:BoundField DataField="validation_Remarks" HeaderText="HMIS Remarks" />
                                                    <asp:BoundField DataField="status" HeaderText="Status" />
                                                    <asp:BoundField DataField="history_id" HeaderText="History Id" />
                                                </Columns>

                                                <HeaderStyle CssClass="table-light fw-semibold text-dark small" />
                                                <AlternatingRowStyle BackColor="GhostWhite" />
                                            </asp:GridView>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </asp:Panel>
                                <div class="row" id="TR_fieldDoc2" runat="server">
                                    <div class="col-sm-3" id="TR_fieldDoc3" runat="server">
                                        <asp:Label runat="server" CssClass="form-label small">Assigned Doctor</asp:Label>
                                        <asp:Label ID="LblAssignedDoc" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Remarks</asp:Label>
                                        <asp:Label ID="LblAssignDocRem" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Assigned By</asp:Label>
                                        <asp:Label ID="LblAssignedBy" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Assign Time</asp:Label>
                                        <asp:Label ID="LblAssignedOn" runat="server" CssClass="form-label-value small"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_fieldDoc" runat="server">
                                    <div class="col-sm-3" runat="server" id="TR_fieldDoc1">
                                        <asp:Label runat="server" CssClass="form-label small">Field Doctor Report</asp:Label>
                                        <asp:LinkButton ID="LBFieldReport" runat="server" OnClick="LBFieldReport_Click" CssClass="fw-bold text-primary small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Field Doctor Remarks</asp:Label>
                                        <asp:Label ID="LblFieldRem" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Reported By</asp:Label>
                                        <asp:Label ID="LblFieldDoctor" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Report Time</asp:Label>
                                        <asp:Label ID="LblReoprtTime" runat="server" CssClass="form-label-value small" />
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                    <div id="accordion14">
                        <div class="card" runat="server" id="div47">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse14">Processing Time Details</a>
                            </div>
                            <div id="collapse14" class="collapse show" data-bs-parent="#accordion14">
                                <div class="row" id="Div48" runat="server">
                                    <div class="col-sm-3" runat="server" id="Div49">
                                        <asp:Label runat="server" CssClass="form-label small">Submission Time</asp:Label>
                                        <asp:Label ID="lbluptime" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Process Time</asp:Label>
                                        <asp:Label ID="lblauthtime" runat="server" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">First Submission Time</asp:Label>
                                        <asp:Label ID="lblFirstSubmitTime" runat="server" CssClass="form-label-value small" />
                                        <asp:CheckBox ID="chkFirstSubmitTime" runat="server" Text="Verified" CssClass="form-check-label ms-2 small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblDraftSubmitTimeHead" runat="server" Text="Draft Submission Time" CssClass="form-label small" Visible="false" />
                                        <asp:Label ID="lblDraftSubmitTime" runat="server" CssClass="form-label-value small" />
                                    </div>
                                </div>
                                <div class="row">
                                    <!-- TPA CAP Section -->
                                    <asp:PlaceHolder ID="TR_TPA_CAP" runat="server" Visible="false">
                                        <div class="card border-0 shadow-sm rounded-4 p-3 mb-4">
                                            <div class="card-header text-uppercase fw-semibold label-colour" runat="server" id="TR_CAP0" style="display: none">Payer/TPA CAP Details</div>
                                            <div class="row g-3 mt-2">
                                                <div class="col-md-6 col-lg-3" runat="server" id="TR_CAP1" style="display: block">
                                                    <label class="form-label small" runat="server" id="TR_CAP2">Room Charges/Day CAP</label>
                                                    <input id="txtrrent" runat="server" type="text" maxlength="10" class="form-label-value small small" />
                                                </div>
                                                <div class="col-md-6 col-lg-3">
                                                    <label class="form-label small">ICU Charges/Day CAP</label>
                                                    <input id="TxtICUCap" runat="server" type="text" maxlength="10" class="form-label-value small small" />
                                                </div>
                                                <div class="col-md-6 col-lg-3">
                                                    <label class="form-label small">Medicine Charges CAP</label>
                                                    <input id="txtmedicine" runat="server" type="text" maxlength="10" class="form-label-value small small" />
                                                </div>
                                                <div class="col-md-6 col-lg-3">
                                                    <label class="form-label small">Investigation Charges CAP</label>
                                                    <input id="txticharge" runat="server" type="text" maxlength="10" class="form-label-value small small" />
                                                </div>
                                                <div class="col-md-6 col-lg-3">
                                                    <label class="form-label small">Surgeon Charges CAP</label>
                                                    <input id="TxtSurgeonChargesCAP" runat="server" type="text" maxlength="10" class="form-label-value small small" />
                                                </div>
                                                <div class="col-md-6 col-lg-3">
                                                    <label class="form-label small">Assistant Surgeon Charges CAP</label>
                                                    <input id="TxtAsstSurgeonCAP" runat="server" type="text" maxlength="10" class="form-label-value small small" />
                                                </div>
                                                <div class="col-md-6 col-lg-3">
                                                    <label class="form-label small">Anesthesia Charges CAP</label>
                                                    <input id="TxtAnesthesiaCAP" runat="server" type="text" maxlength="10" class="form-label-value small small" />
                                                </div>
                                                <div class="col-md-6 col-lg-3">
                                                    <label class="form-label small">OT Charges CAP</label>
                                                    <input id="txtexpenCAP" runat="server" type="text" maxlength="10" class="form-label-value small small" />
                                                </div>
                                                <div class="col-md-6 col-lg-3">
                                                    <label class="form-label small" runat="server" id="TR_CAP3" style="display: none">Consultant Charges CAP</label>
                                                    <input id="txtdfee" runat="server" type="text" maxlength="10" class="form-label-value small small" />
                                                </div>
                                                <div class="col-md-6 col-lg-3">
                                                    <label class="form-label small">Other CAP</label>
                                                    <input id="txtothers" runat="server" type="text" maxlength="10" class="form-label-value small small" />
                                                </div>
                                                <div class="col-md-6 col-lg-3">
                                                    <label class="form-label small">Duration of Stay (Days) CAP</label>
                                                    <input id="TxtDurationCAP" runat="server" type="text" maxlength="3" class="form-label-value small small" />
                                                </div>
                                                <div class="col-md-6 col-lg-3">
                                                    <label class="form-label small">OT Package CAP</label>
                                                    <input id="TxtOTPackageCAP" runat="server" type="text" maxlength="10" class="form-label-value small small" />
                                                </div>
                                            </div>
                                        </div>
                                    </asp:PlaceHolder>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="accordion15">
                        <div class="card" runat="server" id="div50">
                            <div class="card-header">
                                <a data-bs-toggle="collapse" href="#collapse15">Payer/TPA Approved Details</a>
                            </div>
                            <div id="collapse15" class="collapse show" data-bs-parent="#accordion15">
                                <div class="row" id="Div51" runat="server">
                                    <div class="col-sm-3" runat="server" id="Div52">
                                        <asp:Label runat="server" CssClass="form-label small">Authorization No.</asp:Label>
                                        <asp:Label ID="LBLauthNo" runat="server" CssClass="form-label-value small" Width="100%" MaxLength="30" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Package Rate</asp:Label>
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:LinkButton ID="lnkMoUs" runat="server" CssClass="btn btn-link p-0 me-2" OnClick="lnkMoUs_Click">Package MoU File</asp:LinkButton>
                                                <asp:LinkButton ID="View_PackageRate" runat="server" CssClass="btn btn-link p-0" OnClick="View_PackageRate_Click">View Package Rate</asp:LinkButton>
                                                <asp:Label ID="LblHospcode" runat="server" Visible="False" />
                                                <a href="http://www.aiims.edu/aiims/hosp-serv/hosp-rates/revised-rates-main.htm"
                                                    id="a_aiims" runat="server" target="_blank" visible="false">AIIMS Rates</a>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Claim No.</asp:Label>
                                        <asp:Label ID="TxtClaimno" runat="server" CssClass="form-label-value small" Width="100%" MaxLength="50" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">File No.</asp:Label>
                                        <asp:Label ID="TxtFileNo" runat="server" CssClass="form-label-value small" Width="100%" MaxLength="50" />
                                    </div>
                                </div>
                                <div class="row" id="Div53" runat="server" style="display: none;">
                                    <div class="col-sm-3" runat="server" id="Div54">
                                        <asp:Label runat="server" CssClass="form-label small">Plan of Treatment</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Room Type</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="Lblicd10Code" runat="server" CssClass="form-label small">ICD 10 /Procedure Code</asp:Label>
                                    </div>
                                    <asp:PlaceHolder ID="PHInsCompany" runat="server" Visible="false">
                                        <div class="col-sm-3">
                                            <asp:Label ID="Label20" runat="server" CssClass="form-label small">Insurance Company</asp:Label>
                                        </div>
                                    </asp:PlaceHolder>
                                </div>

                                <div class="row" id="Div55" runat="server" style="display: none;">
                                    <div class="col-sm-3" runat="server" id="Div56">
                                        <asp:Label runat="server" CssClass="form-label small">Treatment Plan</asp:Label>
                                        <asp:RadioButtonList ID="RbTreatmentPlan" runat="server" CssClass="form-check small" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="00">Medical Management</asp:ListItem>
                                            <asp:ListItem Value="01">Surgical Management</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Room Type</asp:Label>
                                        <asp:DropDownList ID="DdlRoomType" runat="server" CssClass="form-label-value small small" Width="100%"></asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">ICD10 Code</asp:Label>
                                        <asp:TextBox ID="TxtICD10" runat="server" CssClass="form-label-value small small" MaxLength="20"></asp:TextBox>
                                        <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="TxtICD10" OnClientItemSelected="ICDSelected" />
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtICD10" WatermarkText="Enter ICD code" WatermarkCssClass="form-label-value small small" />
                                    </div>
                                    <asp:PlaceHolder ID="PlaceHolder1" runat="server" Visible="false">
                                        <div class="col-sm-3">
                                            <asp:Label runat="server" CssClass="form-label small">Insurance Company</asp:Label>
                                            <asp:DropDownList ID="DdlInsComp" runat="server" CssClass="form-label-value small small" Width="100%"></asp:DropDownList>
                                        </div>
                                    </asp:PlaceHolder>
                                </div>
                                <div class="row">
                                    <!-- Co-Payment Labels -->
                                    <asp:PlaceHolder ID="TR_copayment1" runat="server" Visible="false">
                                        <div class="row fw-semibold text-uppercase small label-colour text-secondary mb-2">
                                            <div class="col-md-3">Co-Payment</div>
                                            <div class="col-md-3">Co-Payment Type</div>
                                            <div class="col-md-3">Co-Payment % / Absolute</div>
                                            <div class="col-md-3">Co-Payment Remarks</div>
                                        </div>
                                    </asp:PlaceHolder>

                                    <!-- Co-Payment Controls -->
                                    <asp:PlaceHolder ID="TR_copayment2" runat="server" Visible="false">
                                        <div class="row">
                                            <div class="col-md-3">
                                                <asp:RadioButtonList ID="rbCopayment" runat="server" CssClass="form-check small" RepeatDirection="Horizontal">
                                                    <asp:ListItem Text="Yes" Value="Yes" onclick="showHideCoPayment('Yes');" />
                                                    <asp:ListItem Text="No" Value="No" Selected="True" onclick="showHideCoPayment('No');" />
                                                </asp:RadioButtonList>
                                                <input type="hidden" id="TxtHidCopayment" runat="server" />
                                            </div>
                                            <div class="col-md-3">
                                                <asp:RadioButtonList ID="rbCopayType" CssClass="form-check small" runat="server" RepeatDirection="Horizontal">
                                                    <asp:ListItem Value="01" Text="Approved Amount" onclick="SetCopayType('01');CalculateCopayAbsValue();" />
                                                    <asp:ListItem Value="02" Text="Bill Amount" onclick="SetCopayType('02');CalculateCopayAbsValue();" />
                                                </asp:RadioButtonList>
                                                <input type="hidden" id="TxtHidCoPayType" runat="server" />
                                            </div>
                                            <div class="col-md-3">
                                                <input id="TxtCopayPercent" type="text" runat="server" class="form-label-value small small" maxlength="5" style="width: 80px;" />
                                                /
                <asp:Label ID="LblAbsValue" runat="server" CssClass="fw-bold text-dark small" />
                                                <input type="hidden" id="txtHidAbsValue" runat="server" />
                                            </div>
                                            <div class="col-md-3">
                                                <asp:TextBox ID="TxtCoPayRemarks" runat="server" CssClass="form-label-value small small" MaxLength="500" Width="100%" />
                                            </div>
                                        </div>
                                    </asp:PlaceHolder>
                                </div>
                                <div runat="server" id="Div_BalanceSumAssured" visible="false">
                                    <div class="row" id="TR_BalanceSumAssured" runat="server" visible="false">
                                        <div class="col-sm-3" runat="server" id="TR_BalanceSumAssured1">
                                            <asp:Label runat="server" CssClass="form-label small">Valid Member & Policy</asp:Label>
                                            <asp:Label ID="LblMember_PolicyValid" runat="server" CssClass="form-label-value small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label runat="server" CssClass="form-label small">Remaining Sum Assured</asp:Label>
                                            <asp:Label ID="lblRemAmt" runat="server" CssClass="form-label-value small" />
                                            <input type="hidden" id="TxtHidRemAmt" runat="server" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label runat="server" CssClass="form-label small">Open PreAuth</asp:Label>
                                            <asp:Label ID="LblPreAuth" runat="server" CssClass="form-label-value small" Width="100%" MaxLength="50" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label runat="server" CssClass="form-label small">Open Claims</asp:Label>
                                            <asp:Label ID="LblClaim" runat="server" CssClass="form-label-value small" Width="100%" MaxLength="50" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row" id="TR_PackageBuffer" runat="server">
                                    <div class="col-sm-3" runat="server" id="TR2">
                                        <asp:Label runat="server" CssClass="form-label small">Package Buffer</asp:Label>
                                        <asp:Label ID="lblCmoBuffer" runat="server" CssClass="form-label small ms-1" />
                                        <asp:Label ID="lblCHBuffer" runat="server" CssClass="form-label small ms-1" />
                                        <div class="d-flex justify-content-center gap-2 flex-wrap">
                                            <asp:Label ID="lblIsPkgBuffer" runat="server" CssClass="fw-bold text-dark small" />
                                            <asp:Label ID="lblIsCmoBuffer" runat="server" CssClass="fw-bold text-dark small" />
                                            <asp:Label ID="lblIsCHBuffer" runat="server" CssClass="fw-bold text-dark small" />
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Policy Sum Assured</asp:Label>
                                        <asp:Label ID="lblPolicySum" runat="server" CssClass="form-label-value small" />
                                        <input type="hidden" id="Hidden3" runat="server" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Total Approved / Requested Amount</asp:Label>
                                        <asp:Label ID="lblTotalClaimed" runat="server" CssClass="form-label-value small" />
                                        <asp:HiddenField ID="hidTotalClaimed" runat="server" />
                                        <asp:HiddenField ID="hidPackageRateBuffer" runat="server" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Remaining Sum Assured</asp:Label>
                                        <asp:Label ID="lblPkgBuffer" runat="server" CssClass="form-label-value small" />
                                    </div>
                                </div>
                                <div class="row" id="Div57" runat="server">
                                    <div class="col-sm-3" runat="server" id="Div58">
                                        <asp:Label ID="lblApprvedCommiteeAmnt" runat="server" CssClass="form-label small" Text="Committee Approved Amount"></asp:Label>
                                        <asp:UpdatePanel ID="UpdatePanel6" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtApprvedCommiteeAmnt" CssClass="form-label-value small form-label-value small-sm" runat="server" Text="0" MaxLength="12"></asp:TextBox>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlstatus" />
                                                <asp:AsyncPostBackTrigger ControlID="BtnSaveYes" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Approved Amount</asp:Label>
                                        <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtappamount" CssClass="form-label-value small form-label-value small-sm" onkeyup="return validate(this)" runat="server" MaxLength="10" AutoCompleteType="disabled" />
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlstatus" />
                                                <asp:AsyncPostBackTrigger ControlID="BtnSaveYes" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Approved Amount in words</asp:Label>
                                        <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <input id="txtappinwords" class="form-label-value small form-label-value small-sm"
                                                    runat="server" type="text" maxlength="200" readonly="readonly" />

                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlstatus" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Status<sup>*</sup></asp:Label>
                                        <asp:DropDownList ID="ddlstatus" runat="server" CssClass="form-label-value small small" OnSelectedIndexChanged="ddlstatus_SelectedIndexChanged" AutoPostBack="true" />
                                        <asp:Label ID="LblStatus" runat="server" Visible="False" CssClass="form-label-value small form-label-value small-sm text-uppercase fw-semibold" />

                                    </div>
                                </div>
                                <!-- Row: CGHS Dispensary Info (conditionally visible) -->
                                <asp:PlaceHolder ID="TRCGHS2" runat="server" Visible="false">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <asp:Label ID="LblDispClincs" runat="server" CssClass="form-label small" /><sup>*</sup>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:DropDownList ID="DdlDispensary" runat="server" CssClass="form-select form-select-sm" />
                                            <asp:Label ID="LblDispensry" runat="server" Visible="False" CssClass="form-label small d-block mt-1" />
                                        </div>
                                        <div class="col-sm-3">
                                            <label class="form-label small">Advised By<sup>*</sup></label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:TextBox ID="TxtAdvisedBy" runat="server" CssClass="form-label-value small" />
                                        </div>
                                    </div>
                                </asp:PlaceHolder>
                                <!-- Row: Remarks -->
                                <div class="row">
                                    <div class="col-12">
                                        <label class="form-label small">Remarks</label>
                                        <asp:UpdatePanel ID="updPR" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <textarea id="txtaremarks" runat="server" class="form-label-value small form-label-value small-sm" rows="4"></textarea>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddlstatus" />
                                                <asp:AsyncPostBackTrigger ControlID="BtnSaveYes" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                                <div id="Div_APPROVER_INFO" runat="server" visible="false">
                                    <div class="row" id="TR_APPROVER_INFO" runat="server" visible="false">
                                        <div class="col-12">
                                            <div class="col-sm-3">
                                                <asp:Label ID="Label16" runat="server" CssClass="form-label small">Approver Remarks</asp:Label>
                                                <asp:Label ID="lblApproverRemarks" runat="server" CssClass="d-block text-dark small fw-bold mb-1"></asp:Label>
                                                <asp:Label ID="lblApproverStatus" runat="server" CssClass="d-block text-dark small fw-bold mb-1"></asp:Label>
                                                <asp:Label ID="lblApproverTime" runat="server" CssClass="d-block text-dark small fw-bold"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div id="Div_Validator" runat="server" visible="false">
                                    <div class="row mb-3" id="TR_Validator" runat="server" visible="false">
                                        <div class="col-sm-3">
                                            <label class="form-label small">Validation Severity</label>
                                            <asp:RadioButtonList ID="RadSeverity" runat="server" CssClass="form-check" RepeatDirection="Horizontal" />
                                        </div>
                                        <div class="col-sm-3">
                                            <label class="form-label small">Cancellation Type<sup>*</sup></label>
                                            <asp:DropDownList ID="DdlCancellationType" CssClass="form-label-value small form-label-value small-sm" runat="server" Width="100%" Enabled="false" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row" id="Div_CGHS_ECHS" runat="server" visible="false">
                                    <div class="col-sm-3" id="TR_CGHS_ECHS" runat="server" visible="false">
                                        <asp:Label runat="server" CssClass="form-label small">Validation Remarks
                <a id="aIntimation" href="#" runat="server" target="_blank" visible="false">Intimation Letter</a></asp:Label>
                                        <asp:TextBox ID="TxtValidation" CssClass="form-label-value small form-label-value small-sm mb-2" runat="server"
                                            TextMode="MultiLine" Width="100%" Rows="5" MaxLength="1000" ReadOnly="true"></asp:TextBox>
                                        <asp:Label ID="LblValidatorTime" runat="server" CssClass="d-block text-dark small fw-bold mb-1"></asp:Label>
                                        <asp:Label ID="LblAdmitTime" runat="server" CssClass="d-block text-dark small fw-bold"></asp:Label>
                                    </div>
                                    <%--<div class="col-sm-3">
    <div class="col-12">
        <asp:HyperLink ID="lnkSuspicious" runat="server" NavigateUrl="" Text="Suspicious" CssClass="me-2 text-decoration-none fw-bold text-danger"></asp:HyperLink>
        <asp:Label ID="lblSuspicious" runat="server" CssClass="text-dark small fw-bold"></asp:Label>
    </div>
</div>--%>
                                </div>


                            </div>

                        </div>
                    </div>

                    <div class="row">
                        <asp:HiddenField ID="hidPrevPre" runat="server" />
                        <div class="container-fluid py-2">
                            <div class="d-flex flex-wrap justify-content-center gap-2 align-items-center">
                                <!-- Suspicious Link + Label -->
                                <div class="d-flex align-items-center gap-1">
                                    <asp:HyperLink ID="lnkSuspicious" runat="server" Visible="false"
                                        NavigateUrl=""
                                        Text="Suspicious"
                                        CssClass="suspicious-btn">
                                    </asp:HyperLink>

                                  <%--  <asp:Label ID="lblSuspicious" runat="server"
                                        CssClass="suspicious-label">
                                    </asp:Label>--%>
                                     <label for="" id="lblSuspicious" runat="server" class="form-label danger "> </label>
                                </div>
                                <asp:Button ID="btnSuspicious" runat="server"
            Text="Suspicious"
            CssClass="btn btn-warning btn-sm px-3" OnClick="btnSuspicious_Click"/>
                                <!-- Primary Actions -->
                                <asp:Button ID="ImageButton1" runat="server"
                                    Text="Process PreAuth"
                                    CssClass="btn btn-primary btn-sm px-3" OnClick="ImageButton1_Click" />

                                <asp:Button ID="BtnClaimRem" runat="server"
                                    Text="Validate"
                                    CssClass="btn btn-success btn-sm px-3"
                                    Visible="false"
                                    OnClick="BtnClaimRem_Click"
                                    OnClientClick="return validateRemarks();" />

                                <!-- Secondary Actions -->
                                <asp:Button ID="btnrevoke" runat="server"
                                    Text="Revoke"
                                    CssClass="btn btn-outline-warning btn-sm px-3"
                                    Visible="false"
                                    OnClick="btnrevoke_Click" />

                                <asp:Button ID="BtnFieldVisit" runat="server"
                                    Text="Field Doctor Visit"
                                    CssClass="btn btn-outline-info btn-sm px-3"
                                    OnClientClick="return ShowFieldVisit();"
                                    Visible="false" />

                                <asp:Button ID="BtnCancelPreauth" runat="server"
                                    Text="Cancel PreAuth"
                                    CssClass="btn btn-outline-danger btn-sm px-3"
                                    Visible="false"
                                    OnClientClick="return ShowCnacelAuthPanel(event);" />

                                <asp:Button ID="BtnUnlock" runat="server"
                                    Text="Unlock"
                                    CssClass="btn btn-outline-secondary btn-sm px-3"
                                    Visible="false"
                                    OnClick="BtnUnlock_Click" />

                                <!-- Link-style Button -->
                                <a href="#" id="a_scorecard" runat="server"
                                    onclick="return loadValidationRule();"
                                    visible="false"
                                    class="btn btn-link small text-decoration-none">Auto Adjudication Assessment ScoreCard
                                </a>

                            </div>
                        </div>
                    </div>

                    <asp:Panel ID="PanelCardData" runat="server" Style="display: none; width: 300px" CssClass="modalPopup" ClientIDMode="Static">
                        <div class="headerContent1">
                            Policy Card Data 
                        </div>
                        <br />
                        <asp:Label ID="LblMsg" runat="server" CssClass="form-label small"></asp:Label>
                        <asp:GridView ID="GridCardData" runat="server" Width="95%" CssClass="custom-grid display" OnRowDataBound="GridCardData_RowDataBound"
                            AutoGenerateColumns="False">
                            <HeaderStyle CssClass="card-header" />
                            <AlternatingRowStyle BackColor="GhostWhite" />
                            <RowStyle HorizontalAlign="Center" />
                            <Columns>
                                <asp:HyperLinkField DataTextField="MEMBERID" HeaderText="Memeber ID" DataNavigateUrlFields="MEMBERID,POLICYNO" DataNavigateUrlFormatString="~/Payer/PayerMemberInfo.aspx?MEMBERID={0}&sid=000&POLICYNO={1}" Target="_blank" />
                            </Columns>
                        </asp:GridView>
                        <br />
                        <input type="hidden" id="HidTarget" runat="server" />
                        <div style="text-align: center;">
                            <asp:Button Text="Close" runat="server" ID="BtnClose" CssClass="btn btn-primary btn-sm" />
                        </div>
                    </asp:Panel>
                    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground"
                        TargetControlID="HidTarget" BehaviorID="MPE1"
                        PopupControlID="PanelCardData" CancelControlID="BtnClose" X="300" Y="300" PopupDragHandleControlID="PanelCardData" />

                    <asp:Panel ID="PanelFieldVisit" runat="server" Style="display: none; width: 650px;" CssClass="modalPopup">
                        <div class="headerContent1">
                            Field Doctor Visit
                        </div>
                        <table style="width: 100%">
                            <tr>
                                <td class="form-label small" style="width: 21%">Assigned Field Doctor<sup>*</sup></td>
                                <td>
                                    <asp:DropDownList ID="DdlFieldDoc" runat="server" CssClass="content"></asp:DropDownList></td>
                            </tr>
                            <tr>
                                <td class="form-label small">Remarks</td>
                                <td>
                                    <asp:TextBox ID="TxtFieldRemarks" runat="server" MaxLength="1000" Width="100%"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                        <br />
                        <input type="hidden" id="Hidden1" runat="server" />
                        <div style="text-align: center;">

                            <asp:Button Text="Submit" runat="server" ID="BtnSubmitVisit" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateFieldDoc();" OnClick="BtnSubmitVisit_Click" />
                            &nbsp; 
            <asp:Button Text="Cancel" runat="server" ID="BtnCancel" CssClass="btn btn-primary btn-sm" />
                        </div>
                    </asp:Panel>
                    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground"
                        TargetControlID="Hidden1" BehaviorID="MPE2" RepositionMode="None"
                        PopupControlID="PanelFieldVisit" CancelControlID="BtnCancel" PopupDragHandleControlID="PanelFieldVisit" />

                    <asp:Panel ID="PanelCancelAuth" runat="server" Style="display: none; width: 700px;" CssClass="modalPopup">
                        <div class="headerContent1">
                            Cancel the Preauth
                        </div>
                        <br />
                        <span class="form-label small">Remarks</span><sup>*</sup>
                        <asp:TextBox ID="TxtCancelRemarks" runat="server" MaxLength="4000" Width="90%"></asp:TextBox>
                        <br />
                        <input type="hidden" id="Hidden2" runat="server" />
                        <div style="text-align: center;">
                            <asp:Button Text="Cancel Preauth" runat="server" ID="BtnCancelPreauth1" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateCloseRem();" OnClick="BtnCancelPreauth_Click" />
                            &nbsp; 
            <asp:Button Text="Cancel" runat="server" ID="BtnCancel1" CssClass="btn btn-primary btn-sm" />
                        </div>
                    </asp:Panel>
                    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="modalBackground"
                        TargetControlID="Hidden1" BehaviorID="MPE3" RepositionMode="None"
                        PopupControlID="PanelCancelAuth" CancelControlID="BtnCancel1" PopupDragHandleControlID="PanelCancelAuth" />

                    <asp:Panel ID="pnlEnrolmentSave" runat="server" Style="display: none; width: 300px;" CssClass="modalPopup">
                        <div class="headerContent1">
                            Enrolment Type
                        </div>
                        <br />
                        <span class="form-label small">Enrolment Type is not available. Do you want to save?</span>
                        <div style="text-align: center;">
                            <asp:Button Text="Yes" runat="server" ID="btnSaveYes" CssClass="btn btn-primary btn-sm" OnClick="BtnSaveYes_Click" />
                            &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo" CssClass="btn btn-primary btn-sm" OnClick="BtnSaveNo_Click" />
                            <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel" CssClass="btn btn-primary btn-sm" Style="display: none" />
                            <input type="hidden" id="hidenrolled" runat="server" />
                        </div>
                    </asp:Panel>
                    <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave" runat="server" BackgroundCssClass="modalBackground"
                        TargetControlID="hidenrolled" BehaviorID="MPE5" RepositionMode="None"
                        PopupControlID="pnlEnrolmentSave" CancelControlID="btnSaveCancel" PopupDragHandleControlID="pnlEnrolmentSave" />
                    <!-- Bootstrap Modal -->
                    <div class="modal fade" id="suspiciousModal" tabindex="-1" role="dialog" aria-labelledby="suspiciousModalLabel" aria-hidden="true">
                        <div class="modal-dialog modal-lg" style="max-width: 900px;">
                            <div class="modal-content">
                                <%--<div class="modal-header">
        <h5 class="modal-title" id="suspiciousModalLabel">Update Suspicious</h5>
        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
          <span aria-hidden="true">&times;</span>
        </button>
      </div>--%>
                                <div class="modal-body p-0">
                                    <iframe id="suspiciousIframe" width="100%" height="400" frameborder="0" style="border: 0;"></iframe>
                                </div>
                            </div>
                        </div>
                    </div>

                </div>
            </div>


             <%--SUSPICIOUS remarks popup    --%>
        <asp:Panel ID="pnlRemarks" runat="server" CssClass="modelpopup w40p" HorizontalAlign="Left" Style="display: none; text-align: left; height: auto; width: 80%; position: absolute; top: -10px; left: 50%; transform: translate(0%, -15%); z-index: 100001; border: none;">
    <asp:Button ID="btnDummyApprove" runat="server"  Style="display: none;" />
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="card-header text-center d-flex justify-content-center align-items-center">
                <span>Remarks</span>
            </div>
            <div class="modal-body">  

                <div class="row mb-3">
                    <div class="col-sm-4">
                        <label class="form-label small">Remarks</label>
                    </div>
                    <div class="col-sm-8">
                        <asp:TextBox ID="txtApprovalRemarks" runat="server" CssClass="form-control small"
                            TextMode="MultiLine" Rows="3" placeholder="Enter your remarks here..."></asp:TextBox>
                    </div>
                </div>

                <div class="row text-center">
                    <div class="col-sm-12">
                        <asp:Button ID="btnSubmitRemarks" runat="server" Text="Submit"  OnClick="btnSubmitRemarks_Click" 
                            CssClass="btn btn-primary"  />&nbsp;
                        <asp:Button ID="btnCancelApprove" runat="server" Text="Cancel"
                            CssClass="btn btn-secondary" />
                    </div>
                </div>

            </div>
        </div>
    </div>
</asp:Panel>

<ajaxToolkit:ModalPopupExtender ID="modalpop_Action" runat="server" BackgroundCssClass="modalBackground"
    TargetControlID="btnDummyApprove" PopupControlID="pnlRemarks"
    CancelControlID="btnCancelApprove" BehaviorID="modalpop_Approve" />
      <%--remarks popup ended   --%>

        </div>
    </div>
    <%--    </div>--%>
</asp:Content>
