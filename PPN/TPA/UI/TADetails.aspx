<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true"
    CodeFile="TADetails.aspx.cs" Inherits="UI_GenTADetails" Title="MSHCS" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" src="../../../dhtmlwindow/dhtmlwindow.js">
    </script>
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

        function loadSuspicious(refno, Patientname) {
            dhtmlwindow.open("googlebox", "iframe", "../../../CGHS/SuspiciousUpate.aspx?refno=" + refno + "&Patientname=" + Patientname + "", "Update Suspicious", "width=890px,height=350px,resize=1,scrolling=1,center=1", "recal")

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

            else {
                if (parseInt(appamt) < 1) {
                    alert('Approved/Enhanced Amount should be greater than 0');
                    document.getElementById('<%=txtappamount.ClientID %>').focus();
                    return false;
                }
                else if (parseInt(appamt) > 100000) {
                    alert('Approved/Enhanced Amount should be lesss than 100000');
                    document.getElementById('<%=txtappamount.ClientID %>').focus();
                    return false;

                }




                var trtcost = document.getElementById('<%=lbltcost.ClientID%>').innerHTML;
                if (parseInt(appamt) > parseInt(trtcost)) {
                    alert("Approved Amount Cannot Exceed The Requested Amount");
                    document.getElementById('<%=txtappamount.ClientID%>').focus();
                    return false;
                }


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
    <table width="100%" autocomplete="off" oncontextmenu="return false">
        <tr class="gridheader">
            <td id="RefID">Ref ID:
                <asp:Label ID="LBLRefId" runat="server"></asp:Label>
                &nbsp;
                <asp:Label ID="LblLockedBy" runat="server" Width="48%" ForeColor="red"></asp:Label>
            </td>
            <td>
                <asp:Label ID="lblEmergencySubmit_Text" runat="server" Visible="false"></asp:Label>
                <asp:Label ID="lblEmergencySubmit_Time" runat="server" Visible="false"></asp:Label>
            </td>
            <td colspan="2">
                <asp:HyperLink ID="HLinkClaim" runat="server" Text="Claims"></asp:HyperLink>
                <a id="a_ViewClaims" runat="server" target="_blank" visible="false">Previous Claims</a>
                <a id="a_mailBox" runat="server" target="_blank">
                    <img runat="server" alt="Mail Box" id="ImgMailBox" src="~/images/ReadMail.gif" style="vertical-align: middle; border: 0;" />MailBox</a>
                <a id="a_RelClaims" runat="server" target="_blank" visible="false">Related Claims</a>
                <asp:LinkButton ID="btnCaseWithHeld" runat="server" OnClick="btnCaseWithHeld_Click" ForeColor="blue" Text="Case Withheld" Visible="false"></asp:LinkButton>
                &nbsp;
    <asp:LinkButton ID="preDocument" runat="server" Text="Preauth Documents " OnClick="preDocument_Click" Visible="False"></asp:LinkButton>&nbsp;&nbsp;
    <asp:LinkButton ID="claimDocument" runat="server" Text="Claims Documents" OnClick="claimDocument_Click" Visible="False"></asp:LinkButton>
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="content"
                            AutoGenerateColumns="False" OnRowDataBound="HistoryGridView_RowDataBound">
                            <HeaderStyle CssClass="gridheader" />
                            <AlternatingRowStyle BackColor="GhostWhite" />
                            <RowStyle HorizontalAlign="Center" />
                            <Columns>
                                <asp:HyperLinkField DataTextField="historyid" DataNavigateUrlFields="historyid,refno"
                                    DataNavigateUrlFormatString="TPAhistoryView.aspx?refno={1}&amp;historyid={0}"
                                    HeaderText="History Id" />
                                <asp:BoundField DataField="hosprequest" HeaderText="Hospital Request" />
                                <asp:BoundField DataField="status" HeaderText="Payer Response" />
                                <asp:BoundField DataField="preauthstatus" HeaderText="Status" />
                                <asp:BoundField DataField="authorizedtime" HeaderText="Process Time" />
                                <asp:BoundField DataField="appamount" HeaderText="Approved Amount" />
                                <asp:BoundField DataField="approvedby" HeaderText="Processed By" />

                                <asp:TemplateField HeaderText="Letter">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="LBApprovalLetter" runat="server" Text="View" OnClick="LBApprovalLetter_Click"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="gridheader" colspan="4">Patient Information
            </td>
        </tr>

        <tr class="contentBack">
            <td class="contentField" style="width: 25%;">Patient Name</td>
            <td style="width: 25%;">
                <asp:Label ID="lblpname" runat="server"></asp:Label>
                <input type="hidden" runat="server" id="hid_pname" />
            </td>
            <td class="contentField" style="width: 25%;">Age</td>
            <td style="width: 25%;">
                <asp:Label ID="lblage" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="contentField">Sex</td>
            <td>
                <asp:Label ID="lblsex" runat="server"></asp:Label></td>
            <td class="contentField">
                <asp:Label ID="lblcardholder" runat="server">Family Head Name</asp:Label>
            </td>
            <td>
                <asp:Label ID="lblempname" runat="server"></asp:Label></td>
        </tr>
        <tr class="contentBack">
            <td class="contentField" id="TD_EmpidLbl" runat="server">
                <asp:Label ID="lblemployer" runat="server" Visible="false">Employer</asp:Label>
            </td>
            <td id="TD_EmpidVal" runat="server">
                <asp:Label ID="lblcorporate" runat="server"></asp:Label></td>
            <td class="contentField" runat="server" id="TDempId">Employee ID</td>
            <td runat="server" id="TDempIdVal">
                <asp:Label ID="lblcid" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td class="contentField">Payer</td>
            <td>
                <asp:Label ID="lbltpa" runat="server"></asp:Label></td>
            <td class="contentField">Relation with Main Member</td>
            <td>
                <asp:Label ID="lblrelation" runat="server"></asp:Label></td>
        </tr>

        <tr class="contentBack">
            <td class="contentField">Enrolled Type</td>
            <td>
                <asp:HiddenField ID="hidEnrolmentType" runat="server" Value="0"></asp:HiddenField>
                <asp:Label ID="lblEnrolmentTypeDesc" runat="server"></asp:Label>
            </td>
            <%--Karthick Aadhar Card No on 19/01/2015--%>
            <td class="contentField">
                <asp:Label ID="lblAadharText" runat="server" Style="width: 85%;" Visible="false"></asp:Label></td>
            <td>
                <asp:Label ID="LblAadharCardNo" runat="server" Style="width: 85%;" Visible="false"></asp:Label></td>
        </tr>

        <tr>
            <td class="contentField">Aadhaar Seeding</td>
            <td class="content">
                <asp:Label ID="lblAadhaarSeeding" runat="server" />
                <asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
            </td>
            <td class="contentField">Payer Zone</td>
            <td class="content">
                <asp:Label ID="LblPayerZone" runat="server"></asp:Label></td>
        </tr>

        <tr class="contentBack">
            <td class="contentField">
                <asp:Label ID="lblcardno" runat="server"></asp:Label>
            </td>
            <td>
                <asp:Label ID="lblpolno" runat="server"></asp:Label>
                <asp:LinkButton runat="server" Text="Card Data" ID="LBFindCardData" OnClientClick="return ShowPopup();"></asp:LinkButton>
            </td>
            <%--<td class="contentField">
<asp:Label ID="LbltpaidH" runat="server" >URN Number</asp:Label></td>
<td >--%>
            <td class="contentField">
                <asp:Label ID="LbltpaidH" runat="server"></asp:Label></td>
            <td>
                <asp:Label ID="lbltpaid" runat="server"></asp:Label>
                <asp:HyperLink ID="HLFindIdData" runat="server" Text="Member Data" NavigateUrl="" Target="_blank"></asp:HyperLink>
            </td>
        </tr>
        <tr id="TR_PrmNum" runat="server" visible="false">
            <td class="contentField">
                <asp:Label ID="LblTokenVal" runat="server">Card Issue Date</asp:Label>
            </td>
            <td>
                <asp:Label ID="LblTokenValData" runat="server"></asp:Label>
            </td>
            <td class="contentField">
                <asp:Label ID="LblPrmNum" runat="server" Text="Premium paid receipt number"></asp:Label>
            </td>
            <td>
                <asp:Label ID="LblPrmNumData" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="contentField">Reporting Date to Hospital </td>
            <td>
                <asp:Label ID="lblDateOfReportingToNWH" runat="server"></asp:Label>
            </td>
            <td class="contentField">Marital Status </td>
            <td>
                <asp:Label ID="lblMaritalStatus" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="contentField">If Patient Has Child </td>
            <td>
                <asp:Label ID="lblChildYesNo" runat="server"></asp:Label>
            </td>
            <td class="contentField">Date of Birth of the Member</td>
            <td>
                <asp:Label ID="lblDateOfBirth" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="TR_Occupation" runat="server" visible="false">
            <td class="contentField">
                <asp:Label ID="LblPatient" runat="server" Text="Patient Occupation"></asp:Label>
            </td>
            <td>
                <asp:Label ID="LblPatOccupation" runat="server"></asp:Label></td>
            <td class="contentField">
                <asp:Label ID="LblOccupation" runat="server" Text="Main Member Occupation"></asp:Label>
            </td>
            <td>
                <asp:Label ID="LblMainMemberOccupation" runat="server"></asp:Label>
            </td>
        </tr>
        <tr class="contentBack" id="TR_AnnualIncome" runat="server" visible="false">
            <td class="contentField">Telephone No. (with STD)</td>
            <td>
                <asp:Label ID="LblTelephone" runat="server"></asp:Label>
            </td>
            <td class="contentField">
                <asp:Label ID="LblMainMemberIncome" runat="server">Main Member Annual Income</asp:Label>
            </td>
            <td>
                <asp:Label ID="LblMainMemberIncomeData" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="contentField">Mobile No.</td>
            <td>
                <asp:Label ID="lblmobile" runat="server"></asp:Label></td>
            <td class="contentField">E-Mail ID</td>
            <td>
                <asp:Label ID="lblmail" runat="server"></asp:Label></td>
        </tr>

        <tr id="TR_familyType" runat="server" visible="false">
            <td class="contentField">
                <asp:Label ID="LblFamilyType_H" runat="server" Visible="false">Family Type</asp:Label>
            </td>
            <td>
                <asp:Label ID="LblFamilyType" runat="server" Visible="false"></asp:Label>
            </td>
            <td class="contentField">
                <asp:Label ID="LblFamilyCardType_H" runat="server" Visible="false">Family Card Type</asp:Label>
            </td>
            <td>
                <asp:Label ID="LblFamilyCardType" runat="server" Visible="false"></asp:Label>
            </td>
        </tr>
        <tr id="TR_Village" runat="server" visible="false">
            <td class="contentField">Village</td>
            <td>
                <asp:Label ID="LblVillage" runat="server"></asp:Label>
            </td>
            <td class="contentField">Member Caste/Category</td>
            <td>
                <asp:Label ID="LblMembCategory" runat="server"></asp:Label>
            </td>
        </tr>
        <tr class="contentBack">
            <td class="contentField">Address</td>
            <td>
                <asp:Label ID="lbladdr" runat="server"></asp:Label></td>
            <td class="contentField">Patient IP No.</td>
            <td>
                <asp:Label ID="LBLIPNo" runat="server" Text="IP Number"></asp:Label></td>
        </tr>
        <tr>
            <td class="contentField">City/ Taluk</td>
            <td>
                <asp:Label ID="LblCity" runat="server"></asp:Label></td>
            <td class="contentField">Pincode</td>
            <td>
                <asp:Label ID="LblPostalCode" runat="server"></asp:Label></td>
        </tr>
        <tr class="contentBack">
            <td class="contentField">District</td>
            <td>
                <asp:Label ID="LblDistrict" runat="server"></asp:Label></td>
            <td class="contentField">State</td>
            <td>
                <asp:Label ID="LblState" runat="server"></asp:Label></td>
        </tr>

        <tr id="TR_EmpVillage" runat="server" visible="false" class="contentBack">
            <td class="contentField">
                <asp:Label ID="LblEmployerVillage" runat="server">Employer/Cooperative Society Village
                </asp:Label>
            </td>
            <td>
                <asp:Label ID="LblEmployerVillageData" runat="server">
                </asp:Label>
            </td>
            <td class="contentField">
                <asp:Label ID="LblEmployerTaluk" runat="server">Employer/Cooperative Society Taluk
                </asp:Label>
            </td>
            <td>
                <asp:Label ID="LblEmployerTalukData" runat="server"> 
                </asp:Label>
            </td>
        </tr>
        <tr id="TR_EmpDistrict" runat="server" visible="false">
            <td class="contentField">
                <asp:Label ID="LblEmployerDistrict" runat="server">Employer/Cooperative Society District
                </asp:Label>
            </td>
            <td>
                <asp:Label ID="LblEmpDistrictData" runat="server">
                </asp:Label>
            </td>
            <td class="contentField">
                <asp:Label ID="Label3" runat="server">
                </asp:Label>
            </td>
            <td>
                <asp:Label ID="Label4" runat="server"> 
                </asp:Label>
            </td>
        </tr>
        <tr class="contentBack">
            <td class="contentField">Hospital</td>
            <td class="bluecontent">
                <asp:Label ID="lblHospname" runat="server"></asp:Label></td>
            <td class="contentField" runat="server" id="TDInscomp">Insurance Company
            </td>
            <td>
                <asp:Label ID="LblInscompname" runat="server"></asp:Label>
            </td>
        </tr>

        <tr class="contentBack">
            <td class="contentField">Highend Committee Approved Reference id</td>
            <td class="contentField">
                <asp:Label ID="lblhighendRefid" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="contentField">
                <asp:Label ID="lblcardtype" runat="server" Visible="false"></asp:Label>
            </td>
            <td>
                <asp:Label ID="lblpoltype" runat="server" Visible="false"></asp:Label></td>
            <td class="contentField">
                <asp:Label ID="LblPayerDispensary" runat="server"></asp:Label>
            </td>
            <td class="bluecontent">
                <asp:Label ID="Lblcghsdisp1" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="TRCGHS1" runat="server" visible="false">
            <td class="contentField">CGHS Token Card Validity</td>
            <td>
                <asp:Label ID="LblCGHSValid" runat="server"></asp:Label></td>
            <td colspan="2">
                <a id="aCGHSCard" href="http://cghs.nic.in/welcome.jsp" target="_blank">Check CGHS Card Validity</a>
            </td>

        </tr>
        <tr>
            <td class="gridheader" colspan="4">Referrer Details
            </td>
        </tr>
        <tr>
            <td class="contentField">Referal Type</td>
            <td>
                <asp:Label ID="lblReferalType" runat="server"></asp:Label>
            </td>
            <td class="contentField">Date of Referal</td>
            <td>
                <asp:Label ID="lblDateOfReferal" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="contentField">Referal ID</td>
            <td>
                <asp:Label ID="lblReferalID" runat="server"></asp:Label>
            </td>
            <td class="contentField">Remarks</td>
            <td>
                <asp:Label ID="lblReferalRemarks" runat="server"></asp:Label>
            </td>
        </tr>

        <tr>
            <td class="gridheader" colspan="4">Medical Information
            </td>
        </tr>

        <tr class="contentBack">
            <td class="contentField">Chief Complaints/ Admission Ailment</td>
            <td colspan="3">
                <asp:Label ID="lblaail" runat="server"></asp:Label></td>
        </tr>


        <tr class="contentBack">
            <td class="contentField">Patient Injury Category 
            </td>
            <td colspan="3">
                <asp:Label ID="lblinjurycategory" runat="server"></asp:Label></td>
        </tr>

        <tr>
            <td class="contentField">Duration Of Present Ailment</td>
            <td colspan="3">
                <asp:Label ID="lbldurpail" runat="server"></asp:Label></td>

        </tr>
        <tr class="contentBack">
            <td class="contentField">
                <asp:Label ID="LblPastHistoryLabel" runat="server">Past History Of Present Ailment</asp:Label></td>
            <td colspan="3">
                <asp:Label ID="lblehpail" runat="server"></asp:Label></td>

        </tr>
        <tr id="TR_RelevantClinical" runat="server">
            <td class="contentField">Relevent Clinical Findings</td>
            <td colspan="3">
                <asp:Label ID="lblrcf" runat="server"></asp:Label></td>

        </tr>
        <tr class="contentBack" id="TR_PEDComplication" runat="server">
            <td class="contentField">Whether present ailment is a 
complication of any CHRONIC/
PRE-EXISTING disease / Operation</td>
            <td colspan="3">
                <asp:Label ID="lblpay" runat="server"></asp:Label></td>

        </tr>
        <tr id="TR_dueAlcohol" runat="server">
            <td class="contentField">Whether present illness is due to 
            </td>
            <td colspan="3">
                <asp:CheckBoxList ID="CBLIllnessReasons" runat="server" RepeatDirection="Horizontal" Enabled="false" CssClass="content" Font-Size="9px">
                </asp:CheckBoxList>
            </td>
        </tr>
        <tr id="TR_BP0" runat="server">
            <td class="contentField">B. P. </td>
            <td>
                <asp:Label ID="lblbp" runat="server"></asp:Label></td>
            <td class="contentField">P.A. </td>
            <td>
                <asp:Label ID="lblpa" runat="server"></asp:Label></td>
        </tr>
        <tr class="contentBack" id="TR_BP1" runat="server">
            <td class="contentField">C.S.V. </td>
            <td>
                <asp:Label ID="lblcsv" runat="server"></asp:Label></td>
            <td class="contentField">R.S.</td>
            <td>
                <asp:Label ID="lblrs" runat="server"></asp:Label></td>
        </tr>
        <tr id="TR_BP" runat="server">
            <td class="contentField">Pulse</td>
            <td>
                <asp:Label ID="LblPulse" runat="server"></asp:Label></td>
            <td class="contentField">CNS </td>
            <td>
                <asp:Label ID="LblCNS" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td class="contentField">Temperature</td>
            <td>
                <asp:Label ID="lblTemperature" runat="server"></asp:Label></td>
            <td class="contentField"></td>
            <td></td>
        </tr>

        <tr>
            <td class="gridheader" colspan="3">Diagnosis
            </td>
            <td class="gridheader">
                <asp:Label ID="LblIcdCode_H" runat="server">ICD Code</asp:Label>
            </td>
        </tr>

        <tr class="contentBack">
            <td colspan="3">
                <asp:Label ID="lblprodiag" runat="server"></asp:Label></td>
            <td>
                <asp:Label ID="lblicd" runat="server"></asp:Label></td>
        </tr>


        <tr runat="server" id="ProvDiag1">
            <td colspan="3">
                <asp:Label ID="LBLPDIAGNOSIS2" runat="server"></asp:Label>

            </td>
            <td>
                <asp:Label ID="LBLICD2" runat="server"></asp:Label>

            </td>
        </tr>


        <tr runat="server" id="ProvDiag2" class="contentBack">
            <td colspan="3">
                <asp:Label ID="LBLPDIAGNOSIS3" runat="server"></asp:Label>

            </td>
            <td>
                <asp:Label ID="LBLICD3" runat="server"></asp:Label>

            </td>
        </tr>
        <tr runat="server" id="ProvDiag3">
            <td colspan="3">
                <asp:Label ID="LBLPDIAGNOSIS4" runat="server"></asp:Label>

            </td>

            <td>
                <asp:Label ID="LBLICD4" runat="server"></asp:Label>

            </td>
        </tr>
        <tr runat="server" id="ProvDiag4" class="contentBack">
            <td colspan="3">
                <asp:Label ID="LBLPDIAGNOSIS5" runat="server"></asp:Label>

            </td>
            <td>
                <asp:Label ID="LBLICD5" runat="server"></asp:Label>
            </td>
        </tr>

        <tr>
            <td class="gridheader" colspan="3">Plan of Treatment
            </td>
            <td class="gridheader">
                <asp:Label ID="LblICDPcsCode_H" runat="server">ICD 10 PCS Code</asp:Label>
            </td>
        </tr>
        <tr>
            <td class="contentField">Treatment Type</td>
            <td colspan="3">
                <asp:Label ID="lblTreatmentType" runat="server"></asp:Label></td>
        </tr>
        <tr class="contentBack">
            <td class="contentField">Investigations</td>
            <td colspan="2">
                <asp:Label ID="lblpltreat" runat="server"></asp:Label></td>
            <td>
                <asp:Label ID="lblcpt" runat="server"></asp:Label></td>
        </tr>

        <tr runat="server" id="PLTTable1">
            <td class="contentField">Intensive Care</td>
            <td colspan="2">
                <asp:Label ID="LBLINTENSIVECARE" runat="server"></asp:Label>
            </td>

            <td>
                <asp:Label ID="LBLCPTCODE2" runat="server"></asp:Label>
            </td>
        </tr>

        <tr runat="server" id="PLTTable2" class="contentBack">
            <td class="contentField">Medical Management</td>
            <td colspan="2">
                <asp:Label ID="LBLMEDICALMANGEMENT" runat="server"></asp:Label>
            </td>

            <td>
                <asp:Label ID="LBLCPTCODE3" runat="server"></asp:Label>
            </td>
        </tr>

        <tr runat="server" id="PLTTable3">
            <td class="contentField ">Surgical Management</td>
            <td colspan="2">
                <asp:Label ID="LBLSURGICALMANAGEMENT" runat="server"></asp:Label>
            </td>

            <td>
                <asp:Label ID="LBLCPTCODE4" runat="server"></asp:Label>
            </td>
        </tr>

        <tr runat="server" id="PLTTable4" class="contentBack">
            <td class="contentField ">Other Treatments</td>
            <td colspan="2">
                <asp:Label ID="LBLPROPOSEDOTHERS" runat="server"></asp:Label>
            </td>

            <td>
                <asp:Label ID="LBLCPTCODE5" runat="server"></asp:Label>
            </td>
        </tr>

        <tr runat="server" id="TR_TypeofAnesthesia">
            <td class="contentField">If surgery, type of Anesthesia
            </td>
            <td colspan="3">
                <asp:CheckBoxList ID="CBLAnesthesiaType" runat="server" CssClass="content" RepeatDirection="Horizontal" Enabled="false">
                </asp:CheckBoxList>
            </td>
        </tr>

        <tr runat="server" id="TR_Pre0">
            <td class="gridheader" colspan="4">Pre Existing Ailments
            </td>
        </tr>

        <tr class="contentBack" runat="server" id="TR_Pre1">
            <td class="contentField">Hypertension</td>
            <td colspan="3">
                <asp:Label ID="lblhyper" runat="server"></asp:Label></td>
        </tr>
        <tr runat="server" id="TR_Pre2">
            <td class="contentField">Diabetes</td>
            <td colspan="3">
                <asp:Label ID="lbldiabet" runat="server"></asp:Label></td>
        </tr>
        <tr class="contentBack" runat="server" id="TR_Pre3">
            <td class="contentField">Heart Disease</td>
            <td colspan="3">
                <asp:Label ID="lblheart" runat="server"> </asp:Label></td>
        </tr>
        <tr runat="server" id="TR_Pre4">
            <td class="contentField">COPD</td>
            <td colspan="3">
                <asp:Label ID="lblcopd" runat="server"></asp:Label></td>
        </tr>
        <tr class="contentBack" runat="server" id="TR_Pre5">
            <td class="contentField">Bronchail Asthma
            </td>
            <td colspan="3">
                <asp:Label ID="lblastama" runat="server"></asp:Label></td>
        </tr>
        <tr runat="server" id="TR_Pre6">
            <td class="contentField">S.T.D./HIV</td>
            <td colspan="3">
                <asp:Label ID="lblstd" runat="server"></asp:Label></td>
        </tr>
        <tr runat="server" id="TR_Pre7">
            <td class="contentField">Epilepsy</td>

            <td colspan="3">
                <asp:Label ID="lblEpilepsy" runat="server"></asp:Label>

            </td>
        </tr>
        <tr class="contentBack" runat="server" id="TR_Pre8">
            <td class="contentField">Cancer</td>

            <td colspan="3">
                <asp:Label ID="LblCancer" runat="server"></asp:Label>
            </td>
        </tr>
        <tr runat="server" id="TR_Pre9">
            <td class="contentField">Arthritis</td>
            <td colspan="3">
                <asp:Label ID="lblarthiritis" runat="server"></asp:Label>
            </td>
        </tr>
        <tr runat="server" id="TR_Pre10">
            <td class="contentField">Congenital Disease
            </td>
            <td>
                <asp:Label ID="LblCongDisease" runat="server"></asp:Label></td>
            <td class="contentField">Consanguineous Marriage
            </td>
            <td>
                <asp:Label ID="LblConsagMarriage" runat="server"></asp:Label>
            </td>
        </tr>
        <tr class="contentBack" runat="server" id="TR_Pre11">
            <td class="contentField">Other Diseases</td>
            <td colspan="3">
                <asp:Label ID="lblothers" runat="server"></asp:Label></td>
        </tr>
        <tr runat="server" id="TR_Pre12">
            <td class="contentField">Alcohol/Drugs Intoxication
            </td>
            <td colspan="3">
                <asp:Label ID="AlcoholLBL" runat="server"></asp:Label></td>
        </tr>
        <tr runat="server" id="TR_Pre13">
            <td class="contentField">Smoking History</td>
            <td colspan="3">
                <asp:Label ID="lblsmoking" runat="server"></asp:Label>
            </td>
        </tr>

        <tr runat="server" id="TR_Maternity">
            <td colspan="4">
                <table width="100%" id="MaternityTable" runat="server" class="content">
                    <tr class="gridheader">
                        <td colspan="4">Maternity Details</td>
                    </tr>
                    <tr class="contentField">
                        <td style="width: 25%;">G</td>
                        <td style="width: 25%;">P</td>
                        <td style="width: 25%;">L</td>
                        <td style="width: 25%;">A</td>
                    </tr>
                    <tr class="contentBack">
                        <td>
                            <asp:Label ID="LBLG" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="LBLP" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="LBLL" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="LBLA" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="contentField">LMP Date</td>
                        <td>
                            <asp:Label ID="LBLLMP" runat="server"></asp:Label>
                        </td>
                        <td class="contentField">EDD Date</td>
                        <td>
                            <asp:Label ID="LBLEDD" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr class="contentBack">
                        <td class="contentField">Expected Delivery Mode</td>
                        <td>
                            <asp:Label ID="LBLExpected" runat="server"></asp:Label>
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr runat="server" id="TR_RTA0">
            <td class="gridheader" colspan="4">In case of Accident/RTA 
            </td>
        </tr>
        <tr runat="server" id="TR_RTA1">
            <td colspan="4">
                <table class="content" style="width: 100%">

                    <tr class="contentBack">
                        <td class="contentField" style="width: 25%">Cause Of Injury</td>
                        <td style="width: 25%">
                            <textarea id="txtinjuri" rows="4" runat="server" cols="4" readonly="readOnly" style="width: 98%"></textarea></td>
                        <td class="contentField" style="width: 25%">Date of Accident</td>
                        <td style="width: 25%">
                            <input id="txtinjurydate" type="text" runat="server" disabled="disabled" /></td>
                    </tr>
                    <tr>
                        <td class="contentField">MLC/Non-MLC </td>
                        <td>
                            <asp:Label ID="LblMLC" runat="server"></asp:Label>
                        </td>
                        <td>
                            <span class="contentField">F.I.R/MLC/ Non-MLC/ Doc Certificate</span></td>
                        <td>
                            <asp:Label ID="FIRLBL" runat="server"></asp:Label></td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td class="gridheader" colspan="4">Hospital Information
            </td>
        </tr>


        <tr class="contentBack">
            <td class="contentField">Admission Date</td>
            <td>
                <asp:Label ID="lbladate" runat="server"></asp:Label></td>
            <td class="contentField"></td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="contentField">Treating Doctor 1</td>
            <td>
                <asp:Label ID="lbldoctor" runat="server"></asp:Label></td>
            <td class="contentField">Doctors Specialization 1</td>
            <td>
                <asp:Label ID="lblDocDesign" runat="server"></asp:Label>&nbsp;</td>
        </tr>
        <tr class="contentBack">
            <td class="contentField">Doctor
Registration No 1</td>
            <td>
                <asp:Label ID="lblregistrationno" runat="server"></asp:Label></td>
            <td class="contentField">Doctor's Phone No 1</td>
            <td>
                <asp:Label ID="lbldphone" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td class="contentField">Treating Doctor 2</td>
            <td>
                <asp:Label ID="lbldoctor2" runat="server"></asp:Label></td>
            <td class="contentField">Doctors Specialization 2</td>
            <td>
                <asp:Label ID="lblDocDesign2" runat="server"></asp:Label></td>
        </tr>
        <tr class="contentBack">
            <td class="contentField">Doctor Registration No 2</td>
            <td>
                <asp:Label ID="lblregistrationno2" runat="server"></asp:Label></td>
            <td class="contentField">Doctor&#39;s Phone No 2</td>
            <td>
                <asp:Label ID="lbldphone2" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td class="contentField">Treating Doctor 3</td>
            <td>
                <asp:Label ID="lbldoctor3" runat="server"></asp:Label></td>
            <td class="contentField">Doctors Specialization 3</td>
            <td>
                <asp:Label ID="lblDocDesign3" runat="server"></asp:Label></td>
        </tr>
        <tr class="contentBack">
            <td class="contentField">Doctor Registration No 3</td>
            <td>
                <asp:Label ID="lblregistrationno3" runat="server"></asp:Label></td>
            <td class="contentField">Doctor&#39;s Phone No 3</td>
            <td>
                <asp:Label ID="lbldphone3" runat="server"></asp:Label></td>
        </tr>
        <tr class="contentBack">
            <td class="contentField">Expected Date of Surgery</td>
            <td>
                <asp:Label ID="lblExpectedDateOfSurgery" runat="server"></asp:Label></td>
            <td class="contentField"></td>
            <td>
                <asp:Label ID="Label2" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td class="contentField">Discharge Date</td>
            <td>
                <%--<asp:HyperLink ID="lnkUploadFiles" runat="server" Text='<%# Eval("FILENAMES")%>' NavigateUrl="" /> --%>
                <%--<asp:LinkButton ID="lblddate" runat="server" OnClientClick="return loadPreauthDischargdate()"></asp:LinkButton>--%>
                <asp:HyperLink ID="lblddate" runat="server" NavigateUrl=""> </asp:HyperLink>
            </td>
            <td class="contentField"></td>
            <td>&nbsp;</td>
        </tr>
        <tr style="display: none">
            <td class="contentField">Discharge Date Updated By LO</td>
            <td>
                <asp:Label ID="lblddate_lo" runat="server"></asp:Label></td>
            <td class="contentField">FollowUp Date</td>
            <td>
                <asp:Label ID="lblFollowupDate" runat="server"></asp:Label></td>
        </tr>
        <tr class="contentBack">
            <td class="contentField">Duration of stay in ICU (Days) </td>
            <td>
                <asp:Label ID="lblIcuDuration" runat="server"></asp:Label></td>
            <td class="contentField">Duration of Stay in Room (Days) </td>
            <td>
                <asp:Label ID="lblRoomDuration" runat="server"></asp:Label></td>
        </tr>
        <tr class="contentBack">
            <td class="contentField">Total Duration of Stay (Days)</td>
            <td>
                <asp:Label ID="lbldurstay" runat="server"></asp:Label></td>
            <td class="contentField"></td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td class="contentField">Room Type/Room No./Bed No.</td>
            <td>
                <asp:Label ID="lblrtype" runat="server"></asp:Label></td>
            <td class="contentField">Request Type</td>
            <td class="blueContentbold">
                <asp:Label ID="lblreqtypeh" runat="server"></asp:Label></td>
        </tr>
        <tr id="TR_ConsultDrChg" runat="server">
            <td class="contentField">Consultant Doctor Charges</td>
            <td>
                <asp:Label ID="lbldfee" runat="server"></asp:Label></td>
        </tr>
        <tr id="TR_DutyDrChg" runat="server">
            <td class="contentField">Duty Doctor Charges</td>
            <td>
                <asp:Label ID="lbldutydoctor" runat="server"></asp:Label>
            </td>
            <td class="contentField">Nursing Charges</td>
            <td>
                <asp:Label ID="lblnursingcharges" runat="server"></asp:Label>
            </td>
        </tr>

        <tr class="contentBack" id="Tr_RoomChg" runat="server">
            <td class="contentField">Room Charges/Day</td>
            <td>
                <asp:Label ID="lblrrent" runat="server"></asp:Label></td>
            <td class="contentField">ICU Charges/Day</td>
            <td>
                <asp:Label ID="lblicucharges" runat="server"></asp:Label></td>
        </tr>
        <tr class="contentBack" id="TR_medicineChg" runat="server">
            <td class="contentField">Medicine Charges</td>
            <td>
                <asp:Label ID="lblmedicine" runat="server"></asp:Label></td>
            <td class="contentField">Investigation Charges</td>
            <td>
                <asp:Label ID="lblicharge" runat="server"></asp:Label></td>
        </tr>
        <tr class="contentBack" id="TR_SurgeonChg" runat="server">
            <td class="contentField">Surgeon Charges</td>
            <td>
                <asp:Label ID="LblSurgeonCharges" runat="server"></asp:Label>
            </td>
            <td class="contentField">Assistant Surgeon Charges</td>
            <td>
                <asp:Label ID="LblAsstSurgeon" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="TR_AnethesiaChg" runat="server">
            <td class="contentField">Anesthesia Charges</td>
            <td>
                <asp:Label ID="LblAnesthesia" runat="server"></asp:Label>
            </td>
            <td class="contentField">OT Charges</td>
            <td>
                <asp:Label ID="lblexpen" runat="server"></asp:Label></td>
        </tr>

        <tr id="TR_ImplantName" runat="server">
            <td class="contentField">Implant Name</td>
            <td class="bluecontentbold">
                <asp:Label ID="lblImplantName" runat="server"></asp:Label>
            </td>
            <td class="contentField">Implant Charges</td>
            <td class="bluecontentbold">
                <asp:Label ID="LblImplantCharges" runat="server"></asp:Label>
            </td>
        </tr>
        <tr id="TR_ConSumeChg" runat="server">
            <td class="contentField">Consumables Charges</td>
            <td>
                <asp:Label ID="LblConsumables" runat="server"></asp:Label>

            </td>
            <td class="contentField">Diet Charges</td>
            <td>
                <asp:Label ID="lblDiet" runat="server"></asp:Label>
            </td>

        </tr>
        <tr id="TR_BedSideChg" runat="server">
            <td class="contentField">BedSide Procedure Charges</td>
            <td>
                <asp:Label ID="LblBedsidecharges" runat="server"></asp:Label>
            </td>

            <td class="contentField">Other Charges</td>
            <td>
                <asp:Label ID="lblhosinfoothers" runat="server"></asp:Label></td>
        </tr>
        <tr style="display: none">
            <td class="contentField">Category - Package Description : Charges</td>
            <td class="bluecontentbold" colspan="3">
                <asp:Label ID="lblPackageRate" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="bluecontentbold" colspan="4">
                <table style="width: 100%">
                    <tr class="gridheader">
                        <td class="contentField" style="width: 25%">Treatment/Procedure Code & Package</td>
                        <td class="contentField" style="width: 10%">Package Cost</td>
                        <td class="contentField" style="width: 10%">No of days</td>
                        <td class="contentField" style="width: 10%">Package Sub Total</td>
                    </tr>
                    <tr class="contentBack">
                        <td>
                            <asp:Label ID="TxtPackage" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate" /></td>
                        <td>
                            <asp:Label ID="txtPackage_Count" runat="server" Style="width: 00px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr id="TR_Package2" runat="server" visible="false" class="contentBack">
                        <td>
                            <asp:Label ID="TxtPackage1" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate1" /></td>
                        <td>
                            <asp:Label ID="txtPackage1_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage1_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package3" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage2" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate2" /></td>
                        <td>
                            <asp:Label ID="txtPackage2_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage2_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr id="TR_Package4" runat="server" visible="false" class="contentBack">
                        <td>
                            <asp:Label ID="TxtPackage3" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate3" /></td>
                        <td>
                            <asp:Label ID="txtPackage3_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage3_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package5" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage4" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate4" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage4_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage4_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package6" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage5" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate5" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage5_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage5_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package7" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage6" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate6" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage6_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage6_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package8" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage7" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate7" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage7_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage7_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package9" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage8" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate8" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage8_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage8_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package10" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage9" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate9" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage9_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage9_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package11" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage10" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate10" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage10_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage10_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package12" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage11" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate11" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage11_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage11_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package13" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage12" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate12" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage12_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage12_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package14" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage13" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate13" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage13_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage13_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package15" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage14" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate14" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage14_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage14_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package16" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage15" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate15" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage15_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage15_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package17" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage16" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate16" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage16_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage16_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package18" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage17" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate17" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage17_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage17_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package19" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage18" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate18" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage18_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage18_SubTotal" Text=""></asp:Label></td>
                    </tr>
                    <tr class="contentBack" id="TR_Package20" runat="server" visible="false">
                        <td>
                            <asp:Label ID="TxtPackage19" runat="server" Style="width: 97%"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="TxtSelrate19" Text=""></asp:Label></td>
                        <td>
                            <asp:Label ID="txtPackage19_Count" runat="server" Style="width: 100px"></asp:Label></td>
                        <td>
                            <asp:Label runat="server" ID="lblPackage19_SubTotal" Text=""></asp:Label></td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td class="contentField">Package Pre & Post Operative Investigation</td>
            <td colspan="3">
                <asp:GridView CssClass="content" ID="GV_Packages" runat="server" Width="98%" AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
                    <Columns>
                        <asp:BoundField DataField="PROCEDURE_NAME" HeaderText="Package Description" />
                        <asp:BoundField DataField="PREOPINVESTIGATION" HeaderText="Pre Operative Investigation" />
                        <asp:BoundField DataField="POSTOPINVESTIGATION" HeaderText="Post Operative Investigation" />
                    </Columns>
                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                </asp:GridView>
            </td>
        </tr>
        <tr id="TR_CommteAppFile" runat="server" visible="false">
            <td class="contentField">Upload Commite Approved File</td>
            <td colspan="3" class="bluecontentbold">
                <asp:LinkButton ID="lnkCommteAppFile" runat="server" OnClick="lnkCommteAppFile_Click"></asp:LinkButton>
                <asp:HiddenField ID="hidCommteAppFile" runat="server" Value="1" />
            </td>
        </tr>
        <tr class="contentBack">
            <td class="contentField">Treatment Cost</td>
            <td class="blueContentbold">
                <asp:Label ID="lbltcost" runat="server"></asp:Label></td>
            <td class="contentField">In Words (INR)</td>
            <td class="blueContentbold">
                <asp:Label ID="lblcinwords" runat="server"></asp:Label></td>
        </tr>
        <tr id="Tr_cancelfile" runat="server" visible="false">
            <td class="contentField" id="td_CancellationType" runat="server">Cancellation Type</td>
            <td>
                <asp:Label ID="LblCancellationType" runat="server"></asp:Label>
            </td>
            <td class="contentField">Upload Cancellation File</td>
            <td>
                <asp:LinkButton ID="lnkCancelfile" runat="server" OnClick="lnkCancelfile_Click"></asp:LinkButton>
            </td>
        </tr>
        <tr>
            <td class="contentField">High Risk Consent Remarks</td>
            <td colspan="3">
                <asp:TextBox ID="casesheettb" Width="98%" TextMode="MultiLine" Rows="4" ReadOnly="True" runat="server"></asp:TextBox></td>
        </tr>
        <tr>
            <td class="contentField">Counseling Doctor Remarks</td>
            <td colspan="3">
                <asp:TextBox ID="txtCounselingDoctorRemarks" Width="98%" TextMode="MultiLine" Rows="4" ReadOnly="True" runat="server"></asp:TextBox></td>
        </tr>
        <%--<tr id="Tr_cancelfile" runat="server" visible="false">
<td class="contentField">Upload Cancellation File</td>
<td colspan="3">
<asp:LinkButton ID="lnkCancelfile" runat="server"  OnClick="lnkCancelfile_Click"></asp:LinkButton>
</td>
</tr>--%>
        <tr class="contentBack" id="TRCGHS_RoomType" runat="server" visible="false">
            <td class="contentField">If Card Holder is choosing a higher entitlement (Room Type)
            </td>
            <td>
                <asp:Label ID="lblHigherRoomtype" runat="server"></asp:Label>
            </td>
            <td class="contentField">Member Consent and Reason
            </td>
            <td>
                <asp:Label ID="lblMemberConsentReason" runat="server"></asp:Label>

            </td>
        </tr>
        <tr>
            <td colspan="4">

                <%-- <a id="a_intMessages" runat="server" target="_blank" class="headerContent" onclick="InternalMessage_Click"   >
              
                            Internal Messages</a> --%>
                <img runat="server" alt="Internal Messages" id="ImgInternalmsg" src="~/images/ReadMail.gif"
                    style="vertical-align: middle; border: 0;" />
                <%--<asp:LinkButton id="a_intMessages"  runat="server" class="headerContent"    onclick="InternalMessage_Click" EnableViewState="true" > Internal Messages</asp:LinkButton>--%>
                <asp:LinkButton ID="lblinternalMsg" runat="server" OnClick="a_intMessages_Click">Internal Messages</asp:LinkButton>
            </td>
        </tr>
        <tr>
            <td colspan="4"></td>
        </tr>


        <tr>

            <td colspan="4">
                <asp:Button ID="LbDownloadAll" Text="Download Consolidated File" OnClick="LbDownloadAll_OnClick" runat="server" CssClass="formbutton" Visible="false"></asp:Button>
                &nbsp;

                <%--<asp:LinkButton ID="lnk_OTNotes" runat="server" OnClientClick="return loadOTNotePreauth()" CssClass="formbutton"   > &nbsp; OT Notes/Discharge Summary &nbsp; </asp:LinkButton>--%>
                <asp:HyperLink ID="lnk_OTNotes" runat="server" NavigateUrl="" CssClass="formbutton"> &nbsp; OT Notes/Discharge Summary &nbsp;</asp:HyperLink>
                <br />
                <asp:GridView ID="GridViewShowUploadedFiles" runat="server" AutoGenerateColumns="False" CssClass="content"
                    Width="100%" OnSelectedIndexChanged="GridViewShowUploadedFiles_SelectedIndexChanged">
                    <AlternatingRowStyle BackColor="GhostWhite" />
                    <Columns>
                        <asp:BoundField DataField="uploadedfiles" HeaderText="Uploaded Files">
                            <HeaderStyle Width="40%" />
                        </asp:BoundField>
                        <asp:BoundField DataField="remarks" HeaderText="Remarks">
                            <HeaderStyle Width="45%" />
                        </asp:BoundField>
                        <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
                    </Columns>
                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                </asp:GridView>
                <br />
                <asp:GridView ID="GridUploadVedio" runat="server" AutoGenerateColumns="False" CssClass="content" Width="100%" OnSelectedIndexChanged="GridUploadVedio_SelectedIndexChanged">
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
                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                </asp:GridView>
            </td>
        </tr>
        <tr class="contentbold" align="center">
            <td colspan="4">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Label ID="MessageLBL" runat="server" ForeColor="Red"></asp:Label>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="BtnSaveYes" />
                        <asp:AsyncPostBackTrigger ControlID="btnCaseWithHeld" />
                    </Triggers>
                </asp:UpdatePanel>

            </td>
        </tr>
        <tr class="gridheader" runat="server" id="TR_fieldDoc2">
            <td>Assigned Doctor
            </td>
            <td>Remarks
            </td>
            <td>Assigned By
            </td>
            <td>Assign Time
            </td>

        </tr>
        <tr runat="server" id="TR_fieldDoc3">
            <td>
                <asp:Label ID="LblAssignedDoc" runat="server"></asp:Label>
            </td>
            <td>
                <asp:Label ID="LblAssignDocRem" runat="server"></asp:Label>
            </td>
            <td>
                <asp:Label ID="LblAssignedBy" runat="server"></asp:Label>
            </td>
            <td>
                <asp:Label ID="LblAssignedOn" runat="server"></asp:Label>
            </td>
        </tr>
        <tr class="gridheader" runat="server" id="TR_fieldDoc">
            <td>Field Doctor Report
            </td>
            <td>Field Doctor Remarks
            </td>
            <td>Reported By
            </td>
            <td>Report Time
            </td>

        </tr>
        <tr runat="server" id="TR_fieldDoc1">
            <td>
                <asp:LinkButton ID="LBFieldReport" runat="server" OnClick="LBFieldReport_Click"></asp:LinkButton>
            </td>
            <td>
                <asp:Label ID="LblFieldRem" runat="server"></asp:Label>
            </td>
            <td>
                <asp:Label ID="LblFieldDoctor" runat="server"></asp:Label>
            </td>
            <td>
                <asp:Label ID="LblReoprtTime" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="gridheader" colspan="4">Processing Time Details</td>
        </tr>

        <tr class="contentBack">
            <td class="contentField">Submission Time</td>
            <td>
                <asp:Label ID="lbluptime" runat="server"></asp:Label></td>
            <td class="contentField">Process Time</td>
            <td>
                <asp:Label ID="lblauthtime" runat="server"></asp:Label></td>
        </tr>
        <tr class="contentBack">
            <td class="contentField">First Submission Time</td>
            <td>
                <asp:Label ID="lblFirstSubmitTime" runat="server"></asp:Label>&nbsp;&nbsp;<asp:CheckBox ID="chkFirstSubmitTime" runat="server" Text="Verified" /></td>
            <td class="contentField">
                <asp:Label ID="lblDraftSubmitTimeHead" runat="server" Text="Draft Submission Time" Visible="false"></asp:Label></td>
            <td>
                <asp:Label ID="lblDraftSubmitTime" runat="server"></asp:Label></td>
        </tr>
        <tr runat="server" id="TR_TPA_CAP">
            <td colspan="4">
                <table style="width: 100%">

                    <tr runat="server" id="TR_CAP0" style="display: none">
                        <td colspan="4" class="gridheader">Payer/TPA CAP Details</td>
                    </tr>
                    <tr valign="top" class="contentBack" runat="server" id="TR_CAP1" style="display: none">
                        <td class="contentField" runat="server" id="TR_CAP2">Room Charges/Day CAP</td>
                        <td>
                            <input id="txtrrent" runat="server" type="text" maxlength="10" style="width: 98%" /></td>
                        <td class="contentField">ICU Charges/Day CAP</td>
                        <td>
                            <input id="TxtICUCap" type="text" runat="server" style="width: 98%" maxlength="10" />
                        </td>
                    </tr>
                    <tr style="display: none">
                        <td class="contentField" style="width: 25%">Medicine Charges CAP</td>
                        <td style="width: 25%">
                            <input id="txtmedicine" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
                        <td class="contentField" style="width: 25%">Investigation Charges CAP</td>
                        <td style="width: 25%">
                            <input id="txticharge" type="text" runat="server" style="width: 98%" maxlength="10" />
                        </td>
                    </tr>
                    <tr class="contentBack" style="display: none">
                        <td class="contentField">Surgeon Charges CAP</td>
                        <td>
                            <input id="TxtSurgeonChargesCAP" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
                        <td class="contentField">Assistant Surgeon Charges CAP</td>
                        <td>
                            <input id="TxtAsstSurgeonCAP" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
                    </tr>
                    <tr style="display: none">
                        <td class="contentField">Anesthesia Charges CAP</td>
                        <td>
                            <input id="TxtAnesthesiaCAP" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
                        <td class="contentField">OT Charges CAP</td>
                        <td>
                            <input id="txtexpenCAP" type="text" runat="server" style="width: 98%" maxlength="10" /></td>

                    </tr>
                    <tr class="contentBack" runat="server" id="TR_CAP3" style="display: none">
                        <td class="contentField">Consultant Charges CAP</td>
                        <td>
                            <input id="txtdfee" runat="server" type="text" maxlength="10" style="width: 98%" /></td>
                        <td class="contentField">Other CAP</td>
                        <td>
                            <input id="txtothers" runat="server" style="width: 98%;" type="text" maxlength="10" /></td>
                    </tr>
                    <tr style="display: none">
                        <td class="contentField">Duration of Stay(Days) CAP</td>
                        <td>
                            <input id="TxtDurationCAP" type="text" runat="server" style="width: 98%" maxlength="3" /></td>
                        <td class="contentField">OT Package CAP</td>
                        <td>
                            <input id="TxtOTPackageCAP" type="text" runat="server" style="width: 98%" maxlength="10" /></td>

                    </tr>

                </table>
            </td>
        </tr>

        <tr>
            <td colspan="4" class="gridheader">Payer/TPA Approved Details</td>
        </tr>

        <tr class="contentBack" runat="server" id="TR_Auth">
            <td class="contentField">Authorization No.</td>
            <td>
                <asp:TextBox ID="LBLauthNo" runat="server" Width="98%" MaxLength="30"></asp:TextBox></td>
            <td class="contentField">Package Rate</td>
            <td>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:LinkButton ID="lnkMoUs" runat="server" OnClick="lnkMoUs_Click">Package MoU File</asp:LinkButton>
                        <asp:LinkButton ID="View_PackageRate" runat="server" OnClick="View_PackageRate_Click">View Package Rate</asp:LinkButton>
                        <asp:Label ID="LblHospcode" runat="server" Visible="False"></asp:Label>
                        <a href="http://www.aiims.edu/aiims/hosp-serv/hosp-rates/revised-rates-main.htm" id="a_aiims" runat="server" target="_blank" visible="false">AIIMS Rates </a>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="contentField">Claim No.</td>
            <td>
                <asp:TextBox ID="TxtClaimno" runat="server" Width="98%" MaxLength="50" /></td>
            <td class="contentField">File No.</td>
            <td>
                <asp:TextBox ID="TxtFileNo" runat="server" Width="98%" MaxLength="50" /></td>
        </tr>
        <tr class="gridheader">
            <td>Insurance Company</td>
            <td>Plan of Treatment</td>
            <td>Room Type</td>
            <td>
                <asp:Label ID="Lblicd10Code" runat="server">ICD 10 /Procedure Code</asp:Label>
            </td>

        </tr>
        <tr>
            <td>
                <asp:DropDownList ID="DdlInsComp" runat="server" Width="98%" CssClass="content">
                </asp:DropDownList></td>
            <td>
                <asp:RadioButtonList ID="RbTreatmentPlan" runat="server" CssClass="content" RepeatDirection="Horizontal">
                    <asp:ListItem Value="00">Medical Management</asp:ListItem>
                    <asp:ListItem Value="01">Surgical Management</asp:ListItem>
                </asp:RadioButtonList></td>
            <td>
                <asp:DropDownList ID="DdlRoomType" runat="server" Width="97%" CssClass="content">
                </asp:DropDownList></td>
            <td>
                <asp:TextBox ID="TxtICD10" runat="server" MaxLength="20" Width="97%"></asp:TextBox>
                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="TxtICD10" OnClientItemSelected="ICDSelected"></ajaxToolkit:AutoCompleteExtender>
                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtICD10" WatermarkText="Enter ICD code" WatermarkCssClass="watermarked" />

            </td>

        </tr>
        <tr class="gridheader" id="TR_copayment1" runat="server">
            <td>Co-Payment</td>
            <td>Co-Payment Type</td>
            <td>Co-Payment % / Absolute</td>
            <td>Co-Payment Remarks</td>
        </tr>
        <tr id="TR_copayment2" runat="server">
            <td>
                <asp:RadioButtonList ID="rbCopayment" runat="server" CssClass="content" RepeatDirection="Horizontal">
                    <asp:ListItem Text="Yes" Value="Yes" onclick="showHideCoPayment('Yes');" />
                    <asp:ListItem Value="No" Text="No" Selected="true" onclick="showHideCoPayment('No');" />
                </asp:RadioButtonList>
                <input type="hidden" id="TxtHidCopayment" runat="server" />
            </td>
            <td>
                <asp:RadioButtonList ID="rbCopayType" CssClass="content" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Value="01" Text="Approved Amount" onclick="SetCopayType('01');CalculateCopayAbsValue();" />
                    <asp:ListItem Value="02" Text="Bill Amount" onclick="SetCopayType('02');CalculateCopayAbsValue();" />
                </asp:RadioButtonList>
                <input type="hidden" id="TxtHidCoPayType" runat="server" />
            </td>
            <td>
                <input id="TxtCopayPercent" type="text" runat="server" style="width: 80px" maxlength="5" />
                /
                <asp:Label ID="LblAbsValue" runat="server"></asp:Label>
                <input type="hidden" id="txtHidAbsValue" runat="server" />
            </td>
            <td>
                <asp:TextBox ID="TxtCoPayRemarks" runat="server" Width="98%" MaxLength="500" />
            </td>
        </tr>
        <tr class="gridheader" runat="server" id="TR_BalanceSumAssured" visible="false">
            <td>Valid Member & Policy</td>
            <td>Remaining Sum Assured</td>
            <td>Open PreAuth</td>
            <td>Open Claims</td>
        </tr>
        <tr runat="server" id="TR_BalanceSumAssured1" visible="false" class="blueContentbold">
            <td>
                <asp:Label ID="LblMember_PolicyValid" runat="server"></asp:Label></td>
            <td>
                <asp:Label ID="lblRemAmt" runat="server"></asp:Label>
                <input type="hidden" id="TxtHidRemAmt" runat="server" />
            </td>
            <td>
                <asp:Label ID="LblPreAuth" runat="server"></asp:Label></td>
            <td>
                <asp:Label ID="LblClaim" runat="server"></asp:Label></td>
        </tr>
        <tr class="gridheader" runat="server" id="TR_PackageBuffer">
            <td>Package Buffer<asp:Label ID="lblCmoBuffer" runat="server"></asp:Label><asp:Label ID="lblCHBuffer" runat="server"></asp:Label></td>
            <td>Policy Sum Assured / Max Buffer</td>
            <td>Total Approved Amount / Requested Amount</td>
            <td>Remaining Sum Assured</td>
        </tr>
        <tr runat="server" id="TR2" class="blueContentbold">
            <td>
                <asp:Label ID="lblIsPkgBuffer" runat="server"></asp:Label>
                <asp:Label ID="lblIsCmoBuffer" runat="server"></asp:Label>
                <asp:Label ID="lblIsCHBuffer" runat="server"></asp:Label>
            </td>
            <td>
                <asp:Label ID="lblPolicySum" runat="server"></asp:Label>
                <input type="hidden" id="Hidden3" runat="server" />
            </td>
            <td>
                <asp:Label ID="lblTotalClaimed" runat="server"></asp:Label><asp:HiddenField ID="hidTotalClaimed" runat="server" />
                <asp:HiddenField ID="hidPackageRateBuffer" runat="server" />
            </td>
            <td>
                <asp:Label ID="lblPkgBuffer" runat="server"></asp:Label></td>
        </tr>

        <tr runat="server" id="TR1" class="blueContentbold">
            <td class="contentField">
                <asp:Label ID="lblApprvedCommiteeAmnt" runat="server" Text="Committee Approved Amount"></asp:Label></td>
            <td>
                <asp:UpdatePanel ID="UpdatePanel6" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:TextBox ID="txtApprvedCommiteeAmnt" runat="server" Text="0" MaxLength="12"></asp:TextBox>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="ddlstatus" />
                        <asp:AsyncPostBackTrigger ControlID="BtnSaveYes" />
                    </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr>

        <tr valign="top" runat="server" id="TR_AppAmt0">
            <td class="contentField">Approved Amount </td>
            <td>
                <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:TextBox ID="txtappamount" onkeyup="return validate(this)" runat="server" Width="98%" MaxLength="10" AutoCompleteType="disabled">
                        </asp:TextBox>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="ddlstatus" />
                        <asp:AsyncPostBackTrigger ControlID="BtnSaveYes" />
                    </Triggers>
                </asp:UpdatePanel>
            </td>
            <td class="contentField">Approved Amount in words</td>
            <td>
                <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <input id="txtappinwords" runat="server" type="text" style="width: 98%;" maxlength="200" />
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="ddlstatus" />
                    </Triggers>
                </asp:UpdatePanel>

            </td>
        </tr>
        <tr id="TRCGHS2" runat="server" visible="false">
            <td class="contentField">
                <asp:Label ID="LblDispClincs" runat="server" /><sup>*</sup></td>
            <td>
                <asp:DropDownList ID="DdlDispensary" runat="server" CssClass="content">
                </asp:DropDownList>
                <asp:Label ID="LblDispensry" runat="server" Visible="False" CssClass="blueContentbold"></asp:Label>
            </td>
            <td class="contentField">Advised By<sup>*</sup></td>
            <td>
                <asp:TextBox ID="TxtAdvisedBy" runat="server" Width="98%"></asp:TextBox></td>
        </tr>

        <tr>
            <td class="contentField">Status<sup>*</sup></td>
            <td>
                <asp:DropDownList ID="ddlstatus" runat="server" Width="160px" OnSelectedIndexChanged="ddlstatus_SelectedIndexChanged" AutoPostBack="true">
                </asp:DropDownList>
                <asp:Label ID="LblStatus" runat="server" Visible="False" CssClass="bluecontentbold"></asp:Label>
            </td>
        </tr>

        <tr>
            <td class="contentField">Remarks
            </td>
            <td colspan="3">
                <asp:UpdatePanel ID="updPR" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <textarea id="txtaremarks" runat="server" rows="4" cols="3" style="width: 98%;"></textarea>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="ddlstatus" />
                        <asp:AsyncPostBackTrigger ControlID="BtnSaveYes" />

                    </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr>

        <tr id="TR_APPROVER_INFO" runat="server" visible="false">
            <td class="contentField">Approver Remarks</td>
            <td colspan="3">
                <asp:Label ID="lblApproverRemarks" runat="server" CssClass="bluecontentbold"></asp:Label><br />
                <asp:Label ID="lblApproverStatus" runat="server" CssClass="bluecontentbold"></asp:Label><br />
                <asp:Label ID="lblApproverTime" runat="server" CssClass="bluecontentbold"></asp:Label>
            </td>
        </tr>

        <tr id="TR_Validator" runat="server" visible="false">
            <td class="contentField">Validation Severity
            </td>
            <td>
                <asp:RadioButtonList ID="RadSeverity" runat="server" CssClass="content" RepeatDirection="Horizontal">
                    <asp:ListItem>HIGH</asp:ListItem>
                    <asp:ListItem Selected="True">MEDIUM</asp:ListItem>
                    <asp:ListItem>LOW</asp:ListItem>
                </asp:RadioButtonList>
            </td>

            <td class="contentField">Cancellation Type<sup>*</sup></td>
            <td>
                <asp:DropDownList ID="DdlCancellationType" runat="server" Width="180px" Enabled="false">
                </asp:DropDownList>
            </td>

        </tr>
        <tr id="TR_CGHS_ECHS" runat="server" visible="false">
            <td class="contentField">Validation Remarks <a id="aIntimation" href="#" runat="server" target="_blank" visible="false">Intimation Letter</a>
            </td>
            <td colspan="3">
                <asp:TextBox ID="TxtValidation" runat="server" TextMode="MultiLine" Width="98%" Rows="5" MaxLength="1000" ReadOnly="true"></asp:TextBox>


                <asp:Label ID="LblValidatorTime" runat="server" CssClass="bluecontentbold"></asp:Label>
                <br />
                <asp:Label ID="LblAdmitTime" runat="server" CssClass="bluecontentbold"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:HyperLink ID="lnkSuspicious" runat="server" NavigateUrl="" Text="Suspicious"> </asp:HyperLink>
                <asp:Label ID="lblSuspicious" runat="server" CssClass="bluecontentbold"></asp:Label>
            </td>
        </tr>
        <tr class="contentBack">
            <td colspan="4" align="center">
                <asp:HiddenField ID="hidPrevPre" runat="server" />
                <asp:Button ID="BtnClaimRem" runat="server" Text="Validate" Width="110px" CssClass="formbutton" Visible="false" OnClick="BtnClaimRem_Click" OnClientClick="return validateRemarks();" />
                <asp:ImageButton ID="ImageButton1_0" runat="server" ImageUrl="../../../images/submit.jpg" OnClick="ImageButton1_Click" Visible="false" />

                <asp:Button ID="ImageButton1" runat="server" Text="Process PreAuth" CssClass="formbutton" OnClick="ImageButton1_Click" Width="130px" />
                &nbsp; 

                <asp:Button ID="BtnFieldVisit" runat="server" Text="Field Doctor Visit" CssClass="formbutton" OnClientClick="return ShowFieldVisit();" Visible="false" />
                &nbsp; 
                <asp:Button ID="BtnCancelPreauth" runat="server" Text="Cancel PreAuth" Visible="false" OnClientClick="return ShowCnacelAuthPanel(event);" CssClass="formbutton" Width="130px" />
                <asp:Button runat="server" ID="BtnUnlock" Text="Unlock" CssClass="formbutton" Visible="false" OnClick="BtnUnlock_Click" />
                &nbsp;
                <a href="#" id="a_scorecard" runat="server" onclick="return loadValidationRule();" visible="false">Auto Adjudication Assessment ScoreCard   </a>
            </td>
        </tr>

    </table>
    <asp:Panel ID="PanelCardData" runat="server" Style="display: none; width: 300px" CssClass="modalPopup">
        <div class="headerContent1">
            Policy Card Data 
        </div>
        <br />
        <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
        <asp:GridView ID="GridCardData" runat="server" Width="95%" CssClass="content" OnRowDataBound="GridCardData_RowDataBound"
            AutoGenerateColumns="False">
            <HeaderStyle CssClass="gridheader" />
            <AlternatingRowStyle BackColor="GhostWhite" />
            <RowStyle HorizontalAlign="Center" />
            <Columns>
                <asp:HyperLinkField DataTextField="MEMBERID" HeaderText="Memeber ID" DataNavigateUrlFields="MEMBERID,POLICYNO" DataNavigateUrlFormatString="~/Payer/PayerMemberInfo.aspx?MEMBERID={0}&sid=000&POLICYNO={1}" Target="_blank" />
            </Columns>
        </asp:GridView>
        <br />
        <input type="hidden" id="HidTarget" runat="server" />
        <div style="text-align: center;">
            <asp:Button Text="Close" runat="server" ID="BtnClose" CssClass="formbutton" />
        </div>
    </asp:Panel>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground"
        TargetControlID="HidTarget" BehaviorID="MPE1"
        PopupControlID="PanelCardData" CancelControlID="BtnClose" X="300" Y="300" PopupDragHandleControlID="PanelCardData" />

    <asp:Panel ID="PanelFieldVisit" runat="server" Style="display: none; width: 650px;" CssClass="modalPopup">
        <div class="headerContent1">
            Field Doctor Visit
        </div>
        <table class="content" style="width: 100%">
            <tr>
                <td class="contentField" style="width: 21%">Assigned Field Doctor<sup>*</sup></td>
                <td>
                    <asp:DropDownList ID="DdlFieldDoc" runat="server" CssClass="content"></asp:DropDownList></td>
            </tr>
            <tr>
                <td class="contentField">Remarks</td>
                <td>
                    <asp:TextBox ID="TxtFieldRemarks" runat="server" MaxLength="1000" Width="100%"></asp:TextBox>
                </td>
            </tr>
        </table>
        <br />
        <input type="hidden" id="Hidden1" runat="server" />
        <div style="text-align: center;">

            <asp:Button Text="Submit" runat="server" ID="BtnSubmitVisit" CssClass="formbutton" OnClientClick="return ValidateFieldDoc();" OnClick="BtnSubmitVisit_Click" />
            &nbsp; 
            <asp:Button Text="Cancel" runat="server" ID="BtnCancel" CssClass="formbutton" />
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
        <span class="contentField">Remarks</span><sup>*</sup>
        <asp:TextBox ID="TxtCancelRemarks" runat="server" MaxLength="4000" Width="90%"></asp:TextBox>
        <br />
        <input type="hidden" id="Hidden2" runat="server" />
        <div style="text-align: center;">
            <asp:Button Text="Cancel Preauth" runat="server" ID="BtnCancelPreauth1" CssClass="formbutton" OnClientClick="return ValidateCloseRem();" OnClick="BtnCancelPreauth_Click" />
            &nbsp; 
            <asp:Button Text="Cancel" runat="server" ID="BtnCancel1" CssClass="formbutton" />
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
        <span class="contentField">Enrolment Type is not available. Do you want to save?</span>
        <div style="text-align: center;">
            <asp:Button Text="Yes" runat="server" ID="btnSaveYes" CssClass="formbutton" OnClick="BtnSaveYes_Click" />
            &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo" CssClass="formbutton" OnClick="BtnSaveNo_Click" />
            <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel" CssClass="formbutton" Style="display: none" />
            <input type="hidden" id="hidenrolled" runat="server" />
        </div>
    </asp:Panel>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave" runat="server" BackgroundCssClass="modalBackground"
        TargetControlID="hidenrolled" BehaviorID="MPE5" RepositionMode="None"
        PopupControlID="pnlEnrolmentSave" CancelControlID="btnSaveCancel" PopupDragHandleControlID="pnlEnrolmentSave" />


</asp:Content>

