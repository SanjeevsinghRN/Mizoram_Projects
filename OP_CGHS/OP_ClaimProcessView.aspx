<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true"
    CodeFile="OP_ClaimProcessView.aspx.cs"
    Inherits="OP_CGHS_OP_ClaimProcessView" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Online Insurance Claims </title>
    <script type="text/javascript" src="../jquery-1.2.6.js"></script>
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
        function allownumbers(e) {
            var a = e.charCode;
            if (a == 0) { return; }
            return ((a >= 48 && a <= 57));
        }

        //function FinalValidate(btntype)
        //{
        //    $find('MPsave').hide(); 
        //}

        function FinalValidationDMO() {

            if (document.getElementById("<%=txtTreatmentCost.ClientID%>").value.length < 1) {
                alert("Please Enter Claim Request Amount/Bill Amount");
                document.getElementById("<%=txtTreatmentCost.ClientID%>").focus();
                return false;
            }

            if (document.getElementById('<%=txtTreatmentCost.ClientID %>').value.length > 0) {
                if (!isNumeric(document.getElementById('<%=txtTreatmentCost.ClientID %>').value, "Claim Request Amount/Bill Amount")) {
                    return false;
                }
            }

            var dt = document.getElementById('<%=txtFromDate.ClientID %>');
            if (dt.value.length < 3) {
                alert("Enter Admission Date");
                document.getElementById("<%=txtFromDate.ClientID%>").focus();
                return false;
            }

            if (dt.value.length > 0) {
                if (isDate1(dt.value) == false) {
                    dt.focus();
                    return false;
                }
            }

            var spChar = new Array("<%=txtFileRemark1.ClientID%>", "<%=txtFileRemark2.ClientID%>", "<%=txtFileRemark3.ClientID%>", "<%=txtFileRemark4.ClientID%>", "<%=txtProviderRemarks.ClientID%>");
            var spCharText = new Array("Upload Files Remarks1", "Upload Files Remarks2", "Upload Files Remarks3", "Upload Video Files Remarks", "Provider Remarks");
            for (var i = 0; i < 5; i++) {
                if (document.getElementById(spChar[i]).value.length > 0) {
                    if (!chkSpecialCharsByCntrl(document.getElementById(spChar[i]).value, spCharText[i])) {
                        return false;
                    }
                }
            }

            //show popup
            //if (Confirmation('confirm') == false) {
            //    return false;
            //}

            return true;
        }

        function FinalValidationValidator() {

            if (document.getElementById("<%=TxtValidatorRemarks.ClientID%>").value.length < 3) {
                alert("Please Enter Remarks");
                document.getElementById("<%=TxtValidatorRemarks.ClientID%>").focus();
                return false;
            }

            if (document.getElementById('<%=TxtValidatorRemarks.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtValidatorRemarks.ClientID%>").value, "Validation Remarks")) {
                    return false;
                }
            }

            //show popup
            //if (Confirmation('confirm') == false) {
            //    return false;
            //}

            return true;
        }


        function FinalValidationApprover() {
            var status = document.getElementById('<%=ddlstatus.ClientID %>').value;
            if (status == "Select Status") {
                alert("Please Select Status !!");
                document.getElementById('<%=ddlstatus.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=TxtValidatorRemarks.ClientID %>')) {
                if ((status == "1") || (status == "3") || (status == "14")) {
                    var remarks = document.getElementById('<%=TxtValidatorRemarks.ClientID %>').value;
                    if (remarks.length < 1) {
                        alert('Please enter remarks !!');
                        document.getElementById('<%=TxtValidatorRemarks.ClientID %>').focus();
                        return false;
                    }
                }
            }

            if (document.getElementById('<%=TxtValidatorRemarks.ClientID %>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById('<%=TxtValidatorRemarks.ClientID %>').value, "Remarks")) {
                    return false;
                }
            }

            if (document.getElementById('<%=txtappamount.ClientID %>')) {
                if ((status == "2") || (status == "4") || (status == "15")) {
                    var appamt = document.getElementById('<%=txtappamount.ClientID %>').value;
                    if (appamt.length < 1) {
                        alert('Please enter approved/enhanced amount !!');
                        document.getElementById('<%=txtappamount.ClientID %>').focus();
                        return false;
                    }
                    else {
                        if (parseInt(appamt) < 1) {
                            alert('Approved/Enhanced Amount should be greater than 0 !!');
                            document.getElementById('<%=txtappamount.ClientID %>').focus();
                            return false;
                        }
                        if (isNaN(parseInt(document.getElementById('<%=txtappamount.ClientID%>').value))) {
                            alert("Please Enter Approved/Enhanced Amount in Numbers !!");
                            document.getElementById("<%=txtappamount.ClientID%>").focus();
                            return false;
                        }
                    }
                    var claimedAmt = document.getElementById('<%=txtTreatmentCost.ClientID%>').value;
                    if (parseInt(appamt) > parseInt(claimedAmt)) {
                        alert("Approved Amount Cannot Exceed The Claim Requested Amount !");
                        document.getElementById('<%=txtappamount.ClientID%>').focus();
                        return false;
                    }

                    var trtpackageAmt = document.getElementById('<%=lbltcost.ClientID%>').value;
                    if (parseInt(appamt) > parseInt(trtpackageAmt)) {
                        alert("Approved Amount Cannot Exceed The Teatment cost !");
                        return false;
                    }
                    var rsa = document.getElementById('<%=lblPkgBuffer.ClientID%>').innerHTML;
                    if (parseInt(appamt) > parseInt(rsa)) {
                        alert("Approved Amount Cannot Exceed The Remaining Amount !");
                        document.getElementById('<%=txtappamount.ClientID%>').focus();
                        return false;
                    }

                    if (document.getElementById('<%=lblPreauthAppAmt.ClientID%>')) {
                        var trtcost = document.getElementById('<%=lblPreauthAppAmt.ClientID%>').innerHTML;
                        if (parseInt(appamt) > parseInt(trtcost) && parseInt(trtcost) > 0 && document.getElementById('<%=hidPreauthValidation.ClientID %>').value == "yes") {
                            alert("Approved Amount Cannot Exceed The Preauth Requested Amount !");
                            document.getElementById('<%=txtappamount.ClientID%>').focus();
                            return false;
                        }
                    }

                    var rpkgRate = document.getElementById('<%=hidTotalPackageRate.ClientID%>').value;
                    if (parseInt(appamt) > parseInt(rpkgRate)) {
                        alert("Approved Amount Cannot Exceed The Total Package Rate !");
                        document.getElementById('<%=txtappamount.ClientID%>').focus();
                        return false;
                    }
                }
            }
            //show popup
            //if (Confirmation('confirm') == false) {
            //    return false;
            //}

            return true;
        }

        function ValidatorField(btntype) {
            $find('MPsave').hide();

            if (btntype == "Validate") {
                if (document.getElementById("<%=TxtValidatorRemarks.ClientID%>").value.length < 3) {
                    alert("Please Enter Remarks !!");
                    document.getElementById("<%=TxtValidatorRemarks.ClientID%>").focus();
                    return false;
                }
            }
            else if (btntype == "Process Claim") {
                var status = document.getElementById('<%=ddlstatus.ClientID %>').value;
                if (status == "Select Status") {
                    alert("Please Select Status !!");
                    document.getElementById('<%=ddlstatus.ClientID %>').focus();
                    return false;
                }
                if (document.getElementById('<%=TxtValidatorRemarks.ClientID %>')) {
                    if ((status == "1") || (status == "3") || (status == "14")) {
                        var remarks = document.getElementById('<%=TxtValidatorRemarks.ClientID %>').value;
                        if (remarks.length < 1) {
                            alert('Please enter remarks !!');
                            document.getElementById('<%=TxtValidatorRemarks.ClientID %>').focus();
                            return false;
                        }
                    }
                }
                if (document.getElementById('<%=txtappamount.ClientID %>')) {
                    if ((status == "2") || (status == "4") || (status == "15")) {
                        var appamt = document.getElementById('<%=txtappamount.ClientID %>').value;
                        if (appamt.length < 1) {
                            alert('Please enter approved/enhanced amount !!');
                            document.getElementById('<%=txtappamount.ClientID %>').focus();
                            return false;
                        }
                        else {
                            if (parseInt(appamt) < 1) {
                                alert('Approved/Enhanced Amount should be greater than 0 !!');
                                document.getElementById('<%=txtappamount.ClientID %>').focus();
                                return false;
                            }
                            if (isNaN(parseInt(document.getElementById('<%=txtappamount.ClientID%>').value))) {
                                alert("Please Enter Approved/Enhanced Amount in Numbers !!");
                                document.getElementById("<%=txtappamount.ClientID%>").focus();
                                return false;
                            }
                        }
                        var claimedAmt = document.getElementById('<%=txtTreatmentCost.ClientID%>').value;
                        if (parseInt(appamt) > parseInt(claimedAmt)) {
                            alert("Approved Amount Cannot Exceed The Claim Requested Amount !");
                            document.getElementById('<%=txtappamount.ClientID%>').focus();
                            return false;
                        }
                        //Added by Karthick on 24-07-2015 - DC Procedure Capping
                        var trtpackageAmt = document.getElementById('<%=lbltcost.ClientID%>').value;
                        if (parseInt(appamt) > parseInt(trtpackageAmt)) {
                            alert("Approved Amount Cannot Exceed The Teatment cost !");
                            return false;
                        }
                        var rsa = document.getElementById('<%=lblPkgBuffer.ClientID%>').innerHTML;
                        if (parseInt(appamt) > parseInt(rsa)) {
                            alert("Approved Amount Cannot Exceed The Remaining Amount !");
                            document.getElementById('<%=txtappamount.ClientID%>').focus();
                            return false;
                        }
                        //Modified by Karthick on 14-05-2015 - DC Approved amount Validation
                        if (document.getElementById('<%=lblPreauthAppAmt.ClientID%>')) {
                            var trtcost = document.getElementById('<%=lblPreauthAppAmt.ClientID%>').innerHTML;
                            if (parseInt(appamt) > parseInt(trtcost) && parseInt(trtcost) > 0) {
                                alert("Approved Amount Cannot Exceed The Preauth Requested Amount !");
                                document.getElementById('<%=txtappamount.ClientID%>').focus();
                                return false;
                            }
                        }

                        var rpkgRate = document.getElementById('<%=hidTotalPackageRate.ClientID%>').value;
                        if (parseInt(appamt) > parseInt(rpkgRate)) {
                            alert("Approved Amount Cannot Exceed The Total Package Rate !");
                            document.getElementById('<%=txtappamount.ClientID%>').focus();
                            return false;
                        }

                    }
                }
            }
        }
        function Amtinwords(thisObject) {
            var input = thisObject.value;
            if (input.length > 0) {
                convert1(input);
            }
            else {
                document.getElementById('<%=txtTreatmentcostinwords.ClientID%>').value = "";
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
        function validateAmt(thisObject) {
            var input = thisObject.value;
            if (input.length > 0) {
                convert(input);
                var apvr_amount = parseInt(document.getElementById('<%=lblAppAmtHist.ClientID %>').innerHTML, 10);
                document.getElementById('<%=LblCHDifference.ClientID %>').innerHTML = parseInt(input, 10) - apvr_amount;
                if (parseInt(input, 10) != apvr_amount) {
                    alert("There is a difference between Approver Amount and Claims Head Amount. Kindly Check the Approved Amount !!");
                }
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

        function convert1(input) {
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
            document.getElementById('<%=txtTreatmentcostinwords.ClientID%>').value = numName + " Only";
            return true;
        }


    </script>
    <script type="text/javascript" language="javascript">
        function compareDate1(fromDate, toDate) {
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
        function FormFieldValidate() {

            var now = new Date();
            //now.setDate(now.getDate() + 1);
            //var date2=now.format("dd/MM/yyyy");
            //alert(date2);  
            if (document.getElementById('<%=txtFromDate.ClientID %>').value.length < 10) {
                alert("Please Enter Admission Date in DD/MM/YYYY format!!");
                document.getElementById('<%=txtFromDate.ClientID %>').focus();
                return false;
            }
//if (document.getElementById('<%=txtFromDate.ClientID %>').value.length >0 && isDate1(document.getElementById('<%=txtFromDate.ClientID %>').value)==false)
//{
//document.getElementById('<%=txtFromDate.ClientID %>').focus();
//return false;
//}
//if(document.getElementById('<%=txtFromDate.ClientID%>').value.length>0 && !compareDate1(document.getElementById('<%=txtFromDate.ClientID%>').value,date2)) 
//{
//alert("Admission Date Should Be Less than or equal to Today Date !!"); 
//document.getElementById("<%=txtFromDate.ClientID%>").focus();
            //return false;
            //}
            if (document.getElementById('<%=txtTreatmentCost.ClientID %>').value.length < 2) {
                alert("Please Enter Claim Request Amount/Bill Amount!!");
                document.getElementById('<%=txtTreatmentCost.ClientID %>').focus();
                return false;
            }

            var flag = true;
            var control = new Array("<%=File1.ClientID%>", "<%=File2.ClientID%>", "<%=File3.ClientID%>");
            if (document.getElementById(control[0]).value == "" && document.getElementById(control[1]).value == "" && document.getElementById(control[2]).value == "") {
                alert('Please Upload File(s) !!');
                return false;
            }
            //else    
            //{
            //return true;
            //}
            //////if(document.getElementById(control[0]).value.length>3 && document.getElementById(control[1]).value.length>3)
            //////{
            //////if(document.getElementById(control[0]).value == document.getElementById(control[1]).value)
            //////{
            //////alert("Files with the same name can't be upload !!");
            //////return false;
            //////}
            //////else    
            //////{
            //////return true;
            //////}
            //////}	 
            //ADED BY KARTHI 30/10/2015
            for (x = 0; x < 3; x++) {
                for (y = 0; y < 3; y++) {
                    if (document.getElementById(control[x]).value.length > 3 && document.getElementById(control[y]).value.length > 3) {
                        if (x != y) {
                            if (document.getElementById(control[x]).value.toLowerCase() == document.getElementById(control[y]).value.toLowerCase()) {
                                alert("Uploaded Filename  " + document.getElementById(control[x]).value + " is Duplicated,, Please check the File !!");
                                return false;
                            }
                        }
                    }
                }
            }
            var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
            // added by karthi 28/04/2014
            var upload_size = '<%=ViewState["upload_size"]%>';
            var upload_size_mb = Math.floor(upload_size / 1024);
            upload_size_mb = Math.floor(upload_size_mb / 1024);

            for (i = 0; i < 3; i++) {
                if (document.getElementById(control[i])) {
                    if (document.getElementById(control[i]).value.length > 3) {
                        if (document.getElementById(control[i]).value.search(regexpr) == -1) {
                            flag = false;
                            break;
                        }
                    }
                    var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                    if (parseInt(document.getElementById(control[i]).value.length) > upload_filelength) {
                        alert('The fileName ' + document.getElementById(control[i]).value + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload... !!');
                        return false;
                    }
                }
                // added by karthi 28/04/2014 
                if (parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                    alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                    return false;
                    break;
                }
            }
            if (!flag) {
                alert("Only PDF, JPEG, and JPG.  File Format is Allowed ");
                return false;
            }

            //ADED BY KARTHI 30/10/2015
            var regexpr1 = /(.AVI|.FLV|.3GP|.MP4|.WMV|.MKV|.MPG|.avi|.flv|.3gp|.mp4|.wmv|.mkv|.mpg)$/;
            // var flag=true; 
            var control1 = new Array("<%=File4.ClientID%>");

            // added by karthi 30/10/2015
            var vid_upload_size = '<%=ViewState["vid_upload_size"]%>';
            var vid_upload_size_mb = Math.floor(vid_upload_size / 1024);
            vid_upload_size_mb = Math.floor(vid_upload_size_mb / 1024);

            for (i = 0; i < 1; i++) {
                if (document.getElementById(control1[i])) {
                    if (document.getElementById(control1[i]).value.length > 3) {
                        if (document.getElementById(control1[i]).value.search(regexpr1) == -1) {
                            alert("Only avi, flv, wmv, mp4, mkv, mpg and 3gp File Format is Allowed ");
                            return false;
                            break;
                        }
                        // added by karthi 30/10/2015 
                        if (parseInt(document.getElementById(control1[i]).files[0].size) > vid_upload_size) {
                            alert('Upload File With Size More Than ' + vid_upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control1[i]).value + ' ');
                            return false;
                            break;
                        }
                    }
                    var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                    if (parseInt(document.getElementById(control[i]).value.length) > upload_filelength) {
                        alert('The fileName ' + document.getElementById(control[i]).value + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload... !!');
                        return false;
                    }
                }
            }

        }
    </script>


    <style type="text/css">
        .style1 {
            font-family: tahoma;
            font-size: 11px;
            font-weight: bold;
            line-height: 15px;
            width: 1%;
        }
    </style>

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
    <script type="text/javascript" language="javascript">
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

            var userrole = '<%=Session["userrole"]%>';

            if (userrole.toLocaleLowerCase() == "op preauthorizer") {
                if (btn_name == "confirm") {
                    retvalue = FinalValidationDMO();
                    if (retvalue == false) {
                        return false;
                    }
                }
            }
            else if (userrole.toLocaleLowerCase() == "validator") {
                if (btn_name == "confirm") {
                    retvalue = FinalValidationValidator();
                    if (retvalue == false) {
                        return false;
                    }
                }
            }
            else {
                if (btn_name == "confirm") {
                    retvalue = FinalValidationApprover();
                    if (retvalue == false) {
                        return false;
                    }
                }
            }

            if (userrole.toLocaleLowerCase() == "validator" || userrole.toLocaleLowerCase() == "claims head") {
                if (btn_name == "confirm" && (aaSeeding == "N")) {
                    $find('MPsave_AadhaarSeeding').show();
                    return false;
                }
            }

            if (btn_name == "confirm" && (etype == "0" || etype == "6")) {
                $find('MPsave').show();
                return false;
            }

            return true;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" oncontextmenu="return false">
        <div class="form-header" id="TR_HistoryHd" runat="server" visible="false">
            <h6>Online Claims Information</h6>
        </div>
        <div class="container-fluid">
            <div class="row mt-auto text-end">
                <div class="col-sm-12">
                    <asp:HyperLink ID="HyperLinkOPRefId" Target="_blank" runat="server" Text=" PreAuth Information " CssClass="btn-link small"></asp:HyperLink>
                    &nbsp;&nbsp;
                <a id="a_ViewClaims" runat="server" target="_blank" class="btn-link small" visible="false">Previous Claims</a>&nbsp;&nbsp;
                <asp:LinkButton ID="btnCaseWithHeld" runat="server" CssClass="btn-link small" OnClick="btnCaseWithHeld_Click" ForeColor="blue" class="btn-link small" Text="Case Withheld" Visible="false"></asp:LinkButton>&nbsp;&nbsp;
                <asp:LinkButton ID="preDocument" runat="server" Text="Preauth Documents " OnClick="preDocument_Click" ForeColor="blue" CssClass="btn-link small" Visible="False"></asp:LinkButton>&nbsp;&nbsp;
                <asp:LinkButton ID="claimDocument" runat="server" Text="Claims Documents" CssClass="btn-link small" OnClick="claimDocument_Click" ForeColor="blue" class="btn-link small" Visible="False"></asp:LinkButton>&nbsp;&nbsp;
                <asp:Label ID="LblLockedBy" runat="server" ForeColor="red"></asp:Label>&nbsp;&nbsp;
                <asp:HiddenField ID="hidPreauthValidation" runat="server" Value="yes" />
                    &nbsp;&nbsp;
                </div>
            </div>
        </div>
        <div style="width: 100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <div class="container-fluid">
                <div id="accordion1">
                    <div class="card">
                        <div id="RefID" class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse1">Ref ID: 
                    <asp:HyperLink ID="HyperLinkRefNo" runat="server" Width="210px"></asp:HyperLink>
                                <asp:Label ID="LBLHistoryId" runat="server" Visible="false"></asp:Label></a>
                        </div>
                        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                            <div class="card-body">
                                <div class="row" id="TR_HistoryGrid" runat="server" visible="false">
                                    <div class="col-sm-12">
                                        <asp:GridView ID="HistoryGridView" runat="server" CssClass="gridView" RowStyle-HorizontalAlign="Center"
                                            AutoGenerateColumns="False" OnRowDataBound="HistoryGridView_RowDataBound">
                                            <HeaderStyle CssClass="headerContent" />
                                            <AlternatingRowStyle BackColor="GhostWhite" />
                                            <Columns>
                                                <asp:HyperLinkField DataTextField="historyid" DataNavigateUrlFields="HID,refno" DataNavigateUrlFormatString="OP_ClaimProcessView.aspx?refno={1}&amp;HID={0}" HeaderText="History Id" />
                                                <asp:BoundField DataField="HOSPCLAIMREQ" HeaderText="Hospital Request" />
                                                <asp:BoundField DataField="CLAIMRESPSTATUS" HeaderText="Payer Response" />
                                                <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Claim Status" />
                                                <asp:BoundField DataField="CLAIMSUBTIME" HeaderText="Submission Time" />
                                                <asp:BoundField DataField="CLAIMPROTIME" HeaderText="Process Time" />
                                                <asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="Approved Amount" />
                                                <asp:BoundField DataField="CLAIMAPPROVER" HeaderText="Processed By" />
                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" />
                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                        </asp:GridView>
                                    </div>
                                </div>




                                <div class="row">
                                    <div class="col-sm-12 card-header"><a>Patient Information</a></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Patient Name</label>
                                        <asp:Label ID="lblpname" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Age/Sex</label>
                                        <asp:Label ID="lblage" Width="45%" CssClass="form-label-value small" runat="server"></asp:Label><strong>/</strong>
                                        <asp:Label ID="lblsex" Width="45%" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Member Caste / Category</label>
                                        <asp:Label ID="lblMembcast" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Date of Birth of the Member</label>
                                        <asp:Label ID="lblDateOfBirth" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">TPA/Payer</label>
                                        <asp:Label ID="lbltpa" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TD_EmpidVal" runat="server">
                                        <label for="" class="form-label small" id="TD_EmpidLbl" runat="server">Payer Zone / Patient District</label>
                                        <asp:Label ID="lblPayerZone" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">URN No</label>
                                        <asp:Label ID="lblURN" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TD2" runat="server">
                                        <label for="" class="form-label small" id="TD1" runat="server">Ration Card No./Family Card No.</label>
                                        <asp:Label ID="lblRationCardNo" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Enrolled Type</label>
                                        <asp:HiddenField ID="hidEnrolmentType" runat="server" Value="0"></asp:HiddenField>
                                        <asp:Label ID="lblEnrolmentTypeDesc" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TD5" runat="server">
                                        <asp:Label ID="lblAadharText" runat="server" Style="width: 85%;" Visible="false"></asp:Label>
                                        <asp:Label ID="LblAadharCardNo" CssClass="form-label-value small" runat="server" Style="width: 85%;" Visible="false"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Aadhaar Seeding</label>
                                        <asp:Label ID="lblAadhaarSeeding" CssClass="form-label-value small" runat="server" />
                                        <asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
                                    </div>
                                    <div class="col-sm-3" id="TD6" runat="server">
                                        <asp:Label ID="lblCmchisTypeHeading" runat="server" CssClass="form-label small" Text="CMCHIS/NON CMCHIS" />
                                        <asp:Label ID="lblCmchisType" CssClass="form-label-value small" runat="server" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Enrolled Type</label>
                                        <asp:Label ID="Label1" runat="server" CssClass="form-label-value small" Visible="false"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Aadhaar Seeding</label>
                                        <asp:Label ID="Label2" runat="server" Text="CMCHIS/NON CMCHIS" CssClass="form-label-value small" />
                                    </div>
                                    <div class="col-sm-3" id="TD3" runat="server" style="width: 25%;">
                                        <asp:HiddenField ID="HiddenField1" runat="server" Value="0"></asp:HiddenField>
                                        <asp:Label ID="Label3" CssClass="form-label-value small" runat="server"></asp:Label>
                                        <asp:Label ID="Label4" CssClass="form-label-value small" runat="server" Style="width: 85%;" Visible="false"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TD4" runat="server" style="width: 25%;">
                                        <asp:Label ID="Label5" CssClass="form-label-value small" runat="server" />
                                        <asp:HiddenField ID="HiddenField2" runat="server" />
                                        <asp:Label ID="Label6" CssClass="form-label-value small" runat="server" />
                                    </div>
                                </div>
                                <div class="row">

                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Marital Status</label>
                                        <asp:Label ID="lblMaritalStatus" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TD7" runat="server">
                                        <label for="" class="form-label small">If Patient Has Child</label>
                                        <asp:Label ID="lblChildYesNo" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Address</label>
                                        <asp:Label ID="lbladdr" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TD8" runat="server">
                                        <label for="" class="form-label small">Village</label>
                                        <asp:Label ID="LblVillage" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">City/ Taluk</label>
                                        <asp:Label ID="LblCity" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TD9" runat="server">
                                        <label for="" class="form-label small">District</label>
                                        <asp:Label ID="LblDistrict" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">State</label>
                                        <asp:Label ID="lblState" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TD10" runat="server">
                                        <label for="" class="form-label small">Country</label>
                                        <asp:Label ID="lblCountry" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">

                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Pincode</label>
                                        <asp:Label ID="LblPostalCode" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TD11" runat="server">
                                        <label for="" class="form-label small">E-Mail ID</label>
                                        <asp:Label ID="lblmail" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Mobile No.</label>
                                        <asp:Label ID="lblmobile" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TD12" runat="server">
                                        <label for="" class="form-label small">Patient DC No.</label>
                                        <asp:Label ID="lbl0PNo" CssClass="form-label-value small" runat="server" Text="IP Number"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Insurance Company</label>
                                        <asp:Label ID="LblInscompname" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TD13" runat="server">
                                        <label for="" class="form-label small">Card Issued Date</label>
                                        <asp:Label ID="lblCardIssueDate" CssClass="form-label-value small" runat="server" Text="IP Number"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Reporting Date to Hospital</label>
                                        <asp:Label ID="lblReportgDateHospital" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3"></div>
                                </div>
                                <div class="row" id="Tr_dcname" runat="server">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Provider/Diagnostic Center</label>
                                        <asp:Label ID="Lblprovider" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3"></div>
                                    <div class="col-sm-3"></div>
                                    <div class="col-sm-3"></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12 card-header"><a>Referrer Details</a></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Referal Type</label>
                                        <asp:Label ID="lblReferalType" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" runat="server">
                                        <label for="" class="form-label small">of Referal</label>
                                        <asp:Label ID="lblDateOfReferal" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Referal ID</label>
                                        <asp:Label ID="lblReferalID" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Remarks</label>
                                        <asp:Label ID="lblReferalRemarks" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">

                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Referred Hospital</label>
                                        <asp:Label ID="lblDCName" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" runat="server">
                                        <label for="" class="form-label small">Location</label>
                                        <asp:Label ID="lblDCLocation" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Referred Hospital Address</label>
                                        <asp:Label ID="lblDCAddress" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Contact No.</label>
                                        <asp:Label ID="lblDCContactNo" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">

                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Referred Doctor</label>
                                        <asp:Label ID="lbldoctor" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" runat="server">
                                        <label for="" class="form-label small">Doctor's Registration Number</label>
                                        <asp:Label ID="lbldoctorRegno" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3"></div>
                                    <div class="col-sm-3"></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12 card-header"><a>Patient Medical Details</a></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label ID="Label7" CssClass="form-label small" runat="server">Chief Complaints with Duration</asp:Label>
                                        <asp:Label ID="lblaail" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="Label8" CssClass="form-label small" runat="server">Past History of Present Ailment</asp:Label>
                                        <asp:Label ID="lbldurpail" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TR_RelevantClinical" runat="server">
                                        <asp:Label ID="Label9" CssClass="form-label small" runat="server">Relevant Findings</asp:Label><br />
                                        <asp:Label ID="lblrcf" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3"></div>
                                </div>

                                <div class="row card-header">
                                    <div class="col-sm-3" colspan="3"><a>Diagnosis</a></div>
                                    <div class="col-sm-3" colspan="3"><%--<asp:Label ID="lblprodiag" runat="server"></asp:Label>--%></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Diagnosis</label>
                                        <asp:Label ID="lblprodiag" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">ICD CODE</label>
                                        <asp:Label ID="lblICD4" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12 card-header"><a>Diagnostic Service Details</a></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Admission date</label>
                                        <asp:Label ID="lbladate" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" runat="server">
                                        <label for="" class="form-label small">Request Type</label>
                                        <asp:Label ID="lblreqtypeh" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Treating Doctor (Dr.)</label>
                                        <asp:Label ID="lbltreatingdoc" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Treating Doctor Registration No.</label>
                                        <asp:Label ID="lbltreatdcoregno" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:Label ID="Label10" CssClass="form-label small" runat="server"> Diagnostic Procedure Code & Package 1</asp:Label>
                                        <asp:Label ID="lblPackageRate" CssClass="form-label-value small" runat="server"></asp:Label><asp:HiddenField ID="hidTotalPackageRate" runat="server" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label ID="Label11" CssClass="form-label small" runat="server">Treatment Cost</asp:Label>
                                        <asp:Label ID="lbltcost" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="Label12" CssClass="form-label small" runat="server">Treatment Cost (In Words)</asp:Label>
                                        <asp:Label ID="lblcinwords" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="Tr_PreauthRemarks" runat="server" style="width: 25%;">
                                        <asp:Label ID="Label13" CssClass="form-label small" runat="server">Provider Remarks</asp:Label><br />
                                        <asp:Label ID="lblremarks" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3"></div>
                                </div>
                                <div class="row" id="Tr_PreAppDetails" runat="server">
                                    <div class="col-sm-12 card-header"><a>PreAuth-Approval Details</a></div>
                                </div>
                                <div class="row" id="Tr_AppAmt" runat="server">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Approved Amount</label>
                                        <asp:Label ID="lblPreauthAppAmt" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Approved Amount in Words</label>
                                        <asp:Label ID="lblPreauthAppAmtWords" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="Tr_PreStatus" runat="server">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Status</label>
                                        <asp:Label ID="lblStatus" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Payer Remarks</label>
                                        <asp:Label ID="lblPayerRemarks" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12 card-header"><a>Claim Submission Details</a></div>
                                </div>
                                <div class="row" id="intmsg" runat="server">
                                    <div class="col-sm-12">
                                        <img runat="server" alt="Internal Messages" id="ImgInternalmsg" src="~/images/ReadMail.gif" style="vertical-align: middle; border: 0;" />
                                        <asp:LinkButton ID="lblinternalMsg" runat="server" CssClass="btn-link small" OnClick="a_intMessages_Click">Internal Messages</asp:LinkButton>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:Label ID="lblFileremarks" CssClass="form-label-value small" runat="server" Visible="false"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_Download" runat="server" visible="false">
                                    <div class="col-sm-12">
                                        <asp:Button ID="LbDownloadAll" Text="Download Consolidated File" OnClick="LbDownloadAll_OnClick" runat="server" CssClass="btn btn-primary btn-sm" Visible="false"></asp:Button>
                                    </div>
                                </div>
                                <div class="row" id="trUploadfilesgrid" runat="server">
                                    <div class="col-sm-12">
                                        <asp:GridView ID="GridViewShowUploadedFiles" runat="server" AutoGenerateColumns="False" CssClass="gridView" OnSelectedIndexChanged="GridViewShowUploadedFiles_SelectedIndexChanged">
                                            <AlternatingRowStyle BackColor="GhostWhite" />
                                            <Columns>
                                                <asp:BoundField DataField="uploadedfiles" HeaderText="Uploaded Reports/Files">
                                                    <HeaderStyle Width="40%" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="remarks" HeaderText="Remarks" HeaderStyle-Width="45%" />
                                                <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
                                            </Columns>
                                            <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                                        </asp:GridView>
                                        <br />
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">First Submission Time</label>
                                        <asp:Label ID="lblFirstSubmitTime" runat="server" CssClass="form-label-value small"></asp:Label>
                                        <asp:CheckBox ID="chkFirstSubmitTime_APVR" runat="server" Text="Verified By Approver" CssClass="form-check small" />
                                        <asp:CheckBox ID="chkFirstSubmitTime_CMO" runat="server" Text="Verified By CMO" CssClass="form-check small" />
                                        <asp:CheckBox ID="chkFirstSubmitTime_CH" runat="server" Text="Verified BY Claims Head" CssClass="form-check small" />
                                    </div>
                                    <div class="col-sm-9">
                                    </div>
                                </div>
                                <div class="row" id="TR_TreatmentCost" runat="server">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Admission Date<sup style="color: red;">*</sup></label>
                                        <div class="input-group">
                                            <input id="txtFromDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" readonly="true" />
                                            <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                                                <img alt="" src="../images/calendar.jpg" /></a>
                                            <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-3" runat="server">
                                    <label for="" class="form-label small">Claim Request Amount/Bill Amount<sup style="color: red;">*</sup></label>
                                    <asp:TextBox ID="txtTreatmentCost" CssClass="form-control small" runat="server" onkeyup="return Amtinwords(this);" MaxLength="6"></asp:TextBox>
                                </div>
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">Treatment cost (in words)</label>
                                    <input id="txtTreatmentcostinwords" class="form-control small" runat="server" type="text" visible="false" style="background-color: #f8f8ff" maxlength="200" />
                                </div>

                            </div>
                            <div class="row" id="Tr_finalDiagnosis" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <label for="" class="form-label small">Final Diagnosis<sup style="color: red;">*</sup></label>
                                    <asp:TextBox ID="TextFinalDiag" CssClass="form-control small" runat="server" Rows="3"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row" id="TR_DcDocs" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-3" colspan="2">
                                            <label for="" class="form-label small">Upload Files / Reports / ID Details (<asp:Label ID="lblupl_1" runat="server"></asp:Label>)</label>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">Remarks</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">1.</label>
                                        </div>
                                        <div class="col-sm-3" style="width: 25%">
                                            <asp:FileUpload ID="File1" runat="server" />
                                        </div>
                                        <div class="col-sm-3" style="width: 50%">
                                            <asp:TextBox ID="txtFileRemark1" runat="server" MaxLength="500"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">2.</label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:FileUpload ID="File2" runat="server" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:TextBox ID="txtFileRemark2" runat="server" MaxLength="500"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">3.</label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:FileUpload ID="File3" runat="server" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:TextBox ID="txtFileRemark3" runat="server" MaxLength="500"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3" colspan="2">
                                            <label for="" class="form-label small">
                                                Upload Video Files(
                                <asp:Label ID="lblvidupl_1" runat="server"></asp:Label>
                                                )</label>
                                        </div>
                                        <div class="col-sm-3">&nbsp;</div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">4.</label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:FileUpload ID="File4" runat="server" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:TextBox ID="txtFileRemark4" runat="server" MaxLength="500"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row" id="TR_ProviderRemarks" runat="server">
                                <div class="col-sm-12">
                                    <label for="" class="form-label small">Provider Remarks</label>
                                    <asp:TextBox ID="txtProviderRemarks" CssClass="form-control small" runat="server" MaxLength="2000" TextMode="MultiLine" Rows="2"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row" id="TR_ApproverHead" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <asp:Label ID="lblApproverHead" runat="server" CssClass="form-label small"> Claim-Approval Details</asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_Validator" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <div class="row" id="Tr_ClaimVal" runat="server">
                                        <div class="col-sm-3" style="width: 25%">
                                            <label for="" class="form-label small">Claim Validation Remarks</label>
                                            <asp:Label ID="lblValidatnRemark" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row" id="Tr_ClaimVal2" runat="server">
                                        <div class="col-sm-6">
                                            <asp:Label ID="lblValidateOn" runat="server" CssClass="form-label small"></asp:Label>
                                        </div>
                                        <div class="col-sm-3"></div>
                                    </div>
                                </div>
                            </div>
                            <div class="row" id="TR_Approver" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-3" style="width: 25%">
                                            <label for="" class="form-label small">Approved Amount</label>
                                            <asp:Label ID="lblAppAmtHist" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                        <div class="col-sm-3" style="width: 25%">
                                            <label for="" class="form-label small">Approved Amount (In Words)</label>
                                            <asp:Label ID="lblAppAmtWordHist" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                        <div class="col-sm-3" style="width: 25%">
                                            <label for="" class="form-label small">Status</label>
                                            <asp:Label ID="lblApproverStatus" CssClass="form-label-value small" runat="server"></asp:Label>
                                            <br />
                                            <asp:Label ID="llblappname" CssClass="form-label-value small" runat="server" Visible="false"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3" style="width: 25%">
                                            <label for="" class="form-label small">Remarks</label>
                                        </div>
                                        <div class="col-sm-3" colspan="3">
                                            <asp:Label ID="lblAppRemarkHist" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3"></div>
                                        <div class="col-sm-3" colspan="3">
                                            <asp:Label ID="lblApprovedOn" CssClass="form-label-value small" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <%--<div class="row" id="TR_Validator" runat="server" visible="false">
<div class="col-sm-12">
<table style="width: 100%">
<div class="row" >
<div class="col-sm-3" style="width: 25%">Claim Validation Remarks</div>
<div class="col-sm-3" style="width: 75%"><asp:Label ID="lblValidatnRemark" runat="server"></asp:Label></div>
</div>
<div class="row">
<div class="col-sm-3"></div>
<div class="col-sm-3"><asp:Label ID="lblValidateOn" runat="server" CssClass="form-label-value small" ></asp:Label></div>
</div>
</table>
</div>
</div>--%>
                            <div class="row" id="TR_CMO" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <label for="" class="form-label small">Payer CMO Details</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3" style="width: 25%">
                                            <label for="" class="form-label small">Approved Amount</label>
                                        </div>
                                        <div class="col-sm-3" style="width: 25%">
                                            <asp:Label ID="lblCMOAppAmt" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3" style="width: 25%">
                                            <label for="" class="form-label small">CMO Approved Amount (In Words)</label>
                                        </div>
                                        <div class="col-sm-3" style="width: 25%">
                                            <asp:Label ID="lblCMOAppAmtWords" runat="server"></asp:Label>
                                            <input type="hidden" id="HidTxtAmtWords" runat="server" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3"></div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblCMOOn" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3" style="width: 25%">
                                            <label for="" class="form-label small">CMO Status<sup style="color: red;">*</sup></label>
                                        </div>
                                        <div class="col-sm-3" style="width: 25%">
                                            <asp:Label ID="lblstatuscmo" runat="server" CssClass="form-label-value small"></asp:Label><br />
                                            <asp:Label ID="lblCmoBY" CssClass="form-label-value small" runat="server" Visible="false"></asp:Label>
                                        </div>
                                        <div class="col-sm-3" style="width: 25%" id="Td_CmoDiffAmt" runat="server">
                                            <label for="" class="form-label small">CMO Difference Amount</label>
                                        </div>
                                        <div class="col-sm-3" style="width: 25%">
                                            <asp:Label ID="LBLCMODifference" runat="server" CssClass="greencontent"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">CMO Remarks</label>
                                        </div>
                                        <div class="col-sm-3" colspan="3">
                                            <asp:Label ID="TxtCMORem" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row" id="TR_ClaimsHead" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <label for="" class="form-label small">Payer Claims Head Details</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3" style="width: 25%">
                                            <label for="" class="form-label small">Approved Amount</label>
                                        </div>
                                        <div class="col-sm-3" style="width: 25%">
                                            <asp:Label ID="lblClaimHeadAmt" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3" style="width: 25%">
                                            <label for="" class="form-label small">Approved Amount (In Words)</label>
                                        </div>
                                        <div class="col-sm-3" style="width: 25%">
                                            <asp:Label ID="lblClaimHeadWords" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">Claims Head Status<sup style="color: red;">*</sup></label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="LBLClaimHeadStatus" runat="server" CssClass="form-label-value small"></asp:Label><br />
                                            <asp:Label ID="lblChBy" CssClass="form-label-value small" runat="server" Visible="false"></asp:Label>
                                        </div>
                                        <div class="col-sm-3" id="Td_ChDiffAmt" runat="server">
                                            <label for="" class="form-label small">Claims Head Difference Amount</label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblClaimsheadRemamt" runat="server" CssClass="greencontent"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">Claims Head Remarks</label>
                                        </div>
                                        <div class="col-sm-3" colspan="3">
                                            <asp:Label ID="lblClaimHeadRem" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row" id="TR_PayerProcess" runat="server">
                                <div class="col-sm-12">
                                    <div class="row" id="Tr_LblHead" runat="server">
                                        <div class="col-sm-12 card-header">
                                            <a>
                                                <asp:Label ID="lblPayerProcessTdHD" runat="server"></asp:Label></a>
                                        </div>
                                    </div>

                                    <div class="row" id="Tr_claimno" runat="server">
                                        <div class="col-sm-3">
                                            <asp:Label CssClass="form-label small" runat="server">Claim No.</asp:Label><br />
                                            <asp:TextBox ID="txtClaimNo" runat="server" Enabled="false" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row" runat="server" id="TR_BalanceSumAssured" visible="false">
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">Valid Member & Policy</label>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">Remaining Sum Assured+Pre-Auth Amt.</label>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">Open PreAuth</label>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small">Open Claims</label>
                                        </div>
                                    </div>
                                    <div class="row" runat="server" id="TR_BalanceSumAssured1" visible="false">
                                        <div class="col-sm-3">
                                            <asp:Label ID="LblMember_PolicyValid" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblRemAmt" runat="server"></asp:Label><input type="hidden" id="TxtHidRemAmt" runat="server" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="LblPreAuthCount" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="LblClaim" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row" runat="server" id="TR_PackageBuffer">
                                        <div class="col-sm-3">
                                            <asp:Label runat="server" CssClass="form-label small">Package Buffer</asp:Label>
                                            <asp:Label ID="lblCmoBuffer" runat="server" CssClass="form-label-value small"></asp:Label>
                                            <asp:Label ID="lblCHBuffer" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label runat="server" CssClass="form-label small">Policy Sum Assured / Max Buffer</asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label runat="server" CssClass="form-label small"> Total Claimed Amount / Requested Amount</asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label runat="server" CssClass="form-label small">   Remaining Sum Assured</asp:Label>
                                        </div>
                                    </div>
                                    <div class="row" runat="server" id="TR72">
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblIsPkgBuffer" runat="server" CssClass="form-label-value small"></asp:Label>
                                            <asp:Label ID="lblIsCmoBuffer" runat="server" CssClass="form-label-value small"></asp:Label>
                                            <asp:Label ID="lblIsCHBuffer" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblPolicySum" runat="server" CssClass="form-label-value small"></asp:Label>
                                            <input type="hidden" id="Hidden3" runat="server" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblTotalClaimed" runat="server" CssClass="form-label-value small"></asp:Label>
                                            <asp:HiddenField ID="hidTotalClaimed" runat="server" />
                                            <asp:HiddenField ID="hidPackageRateBuffer" runat="server" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblPkgBuffer" runat="server" CssClass="form-label-value small"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row" id="Tr_tot_ClmAmt" runat="server">
                                        <div class="col-sm-3">
                                            <asp:Label CssClass="form-label small" runat="server">TOTAL CLAIMED AMOUNT</asp:Label>
                                            <asp:TextBox ID="txtTotCalimedAmt" CssClass="form-control small" runat="server" MaxLength="12" Visible="false"></asp:TextBox>
                                            <asp:Label ID="lblTotCalimedAmt" runat="server" CssClass="form-label-value small" Visible="false"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row" id="Tr_AppAmt1" runat="server">
                                        <div class="col-sm-3">
                                            <asp:Label CssClass="form-label small" runat="server">Approved Amount</asp:Label><br />
                                            <asp:TextBox CssClass="form-control small" ID="txtappamount" onkeyup="return validate(this);" onkeypress="return isNumberKey(event)" OnTextChanged="txtappamount_TextChanged" AutoPostBack="true"
                                                runat="server" BackColor="GhostWhite" MaxLength="14"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label CssClass="form-label small" runat="server">Approved Amount (In Words)</asp:Label><br />
                                            <input id="txtappinwords" class="form-control small" runat="server" type="text" maxlength="200" />
                                        </div>
                                        <div class="col-sm-6">
                                    </div>


                                    <div class="row" id="Tr_status" runat="server">
                                        <div class="col-sm-3">
                                            <asp:Label CssClass="form-label small" ID="lblPayerStatus" runat="server"></asp:Label><sup style="color: red;">*</sup>
                                            <br />
                                            <asp:DropDownList ID="ddlstatus" runat="server" CssClass="form-control small"></asp:DropDownList>
                                            &nbsp;&nbsp;<asp:Label ID="lblCurrentStatus" runat="server" CssClass="form-control small" Visible="false"></asp:Label>
                                        </div>
                                        <div class="col-sm-3" id="td_CHDifference1" runat="server"></div>
                                        <div class="col-sm-3" id="td_CHDifference2" runat="server">
                                            <asp:Label ID="LblCHDifference" runat="server" CssClass="form-control small"></asp:Label>
                                        </div>
                                    </div>

                                <div class="row" id="tr_remarks" runat="server">
                                    <div class="col-sm-12">
                                        <asp:Label ID="lblPayerProcessRemarks" runat="server" CssClass="form-label small"></asp:Label><sup style="color: red;">*</sup>
                                        <asp:TextBox ID="TxtValidatorRemarks" CssClass="form-control small" runat="server" MaxLength="2000" TextMode="MultiLine" Rows="2"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:Label ID="lblmsg" runat="server" CssClass="form-label small"></asp:Label>
                            </div>
                        </div>
                                <br />
                        <div class="row">
                            <div class="col-sm-12 text-center">
                                <asp:Button Text="Process" runat="server" ID="btnProcess" CssClass="btn btn-primary btn-sm" OnClientClick="return Confirmation('confirm');" OnClick="BtnSaveYes_Click" />
                                <asp:Button Text="Submit" runat="server" ID="BtnClaimSubmit" CssClass="btn btn-primary btn-sm" OnClientClick="return Confirmation('confirm');" OnClick="BtnSaveYes_Click" />
                                <asp:Button Text="Re-Request" runat="server" ID="BtnReRequest" CssClass="btn btn-primary btn-sm" Visible="false" OnClick="BtnReRequest_CLick" />
                                <asp:Button Text="Unlock" runat="server" ID="btnUnlock" CssClass="btn btn-primary btn-sm" OnClick="btnUnlock_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="container-fluid">
            <asp:Panel ID="pnlEnrolmentSave" runat="server" Style="display: none; width: 300px;" CssClass="modalPopup">
                <div class="headerContent1">
                    <label for="" class="form-label small">Enrolment Type</label>
                </div>
                <br />
                <span>
                    <label for="" class="form-label small">Enrolment Type is not available. Do you want to save?</label></span>
                <div style="text-align: center;">
                    <asp:Button Text="Yes" runat="server" ID="btnSaveYes" CssClass="btn btn-primary btn-sm" OnClick="BtnSaveYes_Click" />
                    &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo" CssClass="btn btn-primary btn-sm" OnClick="BtnSaveNo_Click" />
                    <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel" CssClass="btn btn-primary btn-sm" Style="display: none" />
                    <input type="hidden" id="hidenrolled" runat="server" />
                </div>
            </asp:Panel>
            <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave" runat="server" BackgroundCssClass="modalBackground"
                TargetControlID="hidenrolled" BehaviorID="MPsave" RepositionMode="None"
                PopupControlID="pnlEnrolmentSave" CancelControlID="btnSaveCancel" PopupDragHandleControlID="pnlEnrolmentSave" />

            <asp:Panel ID="pnlAadhaarSeedingSave" runat="server" Style="display: none; width: 300px;" CssClass="modalPopup">
                <div class="headerContent1">
                    <label for="" class="form-label small">Aadhaar Seeding</label>
                </div>
                <br />
                <span>
                    <label for="" class="form-label small">Aadhaar Seeding is not available. Do you want to save?</label></span>
                <div style="text-align: center;">
                    <asp:Button Text="Yes" runat="server" ID="btnSaveYes_AadhaarSeeding" CssClass="btn btn-primary btn-sm" OnClientClick="return showEnrolmentPopup()" OnClick="btnSaveYes_AadhaarSeeding_Click" />
                    &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo_AadhaarSeeding" CssClass="btn btn-primary btn-sm" OnClick="btnSaveNo_AadhaarSeeding_Click" />
                    <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel_AadhaarSeeding" CssClass="btn btn-primary btn-sm" Style="display: none" />
                    <input type="hidden" id="Hidden5" runat="server" />
                </div>
            </asp:Panel>
            <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave_AadhaarSeeding" runat="server" BackgroundCssClass="modalBackground"
                TargetControlID="Hidden5" BehaviorID="MPsave_AadhaarSeeding" RepositionMode="None"
                PopupControlID="pnlAadhaarSeedingSave" CancelControlID="btnSaveCancel_AadhaarSeeding" PopupDragHandleControlID="pnlAadhaarSeedingSave" />
        </div>
        <div class="container-fluid">
            <br />
            <br />
            <br />
            &nbsp;&nbsp;
        </div>

    </body>
</asp:Content>
