<%@ Page Title="" Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="PayerNewMember.aspx.cs" Inherits="Payer_PayerNewMember" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" src="../js/google_jsapi.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script src="../jquery-1.8.2.js"></script>
    <script src="../mfs100.js"></script>
    <style>
        .input-prefix-container {
            position: relative;
        }

        /* Prefix styles */
        .input-prefix {
            position: absolute;
            left: 12px; /* Adjust based on your preference */
            top: 50%;
            transform: translateY(-50%);
            font-weight: bold;
            color: #555;
            pointer-events: none;
            z-index: 2;
        }

        /* Textbox padding to accommodate prefix */
        .input-prefix-container input {
            padding-left: 35px; /* Add enough padding to avoid overlap */
            z-index: 1;
        }
    </style>
    <%-- <script language="javascript" type="text/javascript">
        // Disable drag and drop
        document.addEventListener('dragstart', function (e) {
            e.preventDefault();
        }, false);

        document.addEventListener('drop', function (e) {
            e.preventDefault();
        }, false);

        // Disable copy, cut, paste
        document.addEventListener('copy', function (e) {
            e.preventDefault();
        }, false);

        document.addEventListener('cut', function (e) {
            e.preventDefault();
        }, false);

        document.addEventListener('paste', function (e) {
            e.preventDefault();
        }, false);
    </script>--%>
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            var gridView = $get('<%= this.GV_MemberDetails.ClientID %>');
            pnlPopup.style.display = '';
            var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
            var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);
            var x = gridViewBounds.x;
            var y = gridViewBounds.y + 70;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);

        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
        function Decrement() {
            CounterStart--;
            if (CounterStart <= 0) { onUpdated(); }
            else { setTimeout('Decrement()', 100); }
        }
        function openInNewTab(url) {
            window.open(url, '_blank');
        }
        function openPopup(url) {
            window.open(url, 'popupWindow', 'height=600,width=800,left=200,top=100,resizable=yes,scrollbars=yes,toolbar=no,menubar=no,location=no,directories=no,status=yes');
        }
        $(function () {
            $(".date_format").datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: "dd/mm/yy",
                yearRange: "-100:+0"
            });
        });
    </script>
    <script language="javascript" type="text/javascript">
        var quality = 60; //(1 to 100) (recommanded minimum 55)
        var timeout = 10; // seconds (minimum=10(recommanded), maximum=60, unlimited=0 )
        function HandleNumberInput(e, input, maxLength) {
            e = e || window.event;
            let eventType = e.type;
            if (eventType === "keypress") {
                let charCode = e.which || e.keyCode;
                let isDigit = (charCode >= 48 && charCode <= 57);
                if (!isDigit) return false;
                if (input.value.length >= maxLength) return false;
                return true;
            }
            if (eventType === "keyup") {
                //validateRationCardNo();  // your existing validation
                if (input.value.length >= maxLength) return false;
                return true;
            }
            if (eventType === "paste") {
                let clipboardData = (e.clipboardData || window.clipboardData);
                let pastedData = clipboardData.getData('Text');
                if (/^\d+$/.test(pastedData) && (input.value.length + pastedData.length) <= maxLength) {
                    return true;
                } else {
                    e.preventDefault();
                    return false;
                }
            }
            if (eventType === "drop") {
                let droppedData = e.dataTransfer.getData('Text');
                if (/^\d+$/.test(droppedData) && (input.value.length + droppedData.length) <= maxLength) {
                    return true;
                } else {
                    e.preventDefault();
                    return false;
                }
            }

            return true;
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
        function NameTextValidate(eventRef) {
            var keyCode = eventRef.which ? eventRef.which : window.event ? window.event.keyCode : -1;
            var returnValue = false;

            // Allow: A-Z (65–90), a-z (97–122), comma (44), dot (46), space (32), backspace (8)
            if (
                (keyCode >= 65 && keyCode <= 90) ||    // A–Z
                (keyCode >= 97 && keyCode <= 122) ||   // a–z
                keyCode === 44 ||                      // comma
                keyCode === 46 ||                      // dot
                keyCode === 32 ||                      // space
                keyCode === 8                          // backspace
            ) {
                returnValue = true;
            }

            // For IE compatibility
            if (navigator.appName.indexOf('Microsoft') !== -1) {
                window.event.returnValue = returnValue;
            }

            return returnValue;
        }
        function validateAadhaarNo() {
            var aadhaarNo = document.getElementById('<%= Txt_AadhaarNo_BIS5.ClientID %>').value;
            if (aadhaarNo.length === 12) {
                //__doPostBack('<%= Txt_AadhaarNo_BIS5.ClientID %>', '');
            } else {
                //alert('Aadhaar number must be exactly 12 digits');
            }
        }
        function validateRationCardNo() {
            var aadhaarNo = document.getElementById('<%= Txt_RationCardNo_BIS5.ClientID %>').value;
            if (aadhaarNo.length === 12) {
                //__doPostBack('<%= Txt_RationCardNo_BIS5.ClientID %>', '');
            } else {
                //alert('Ration Card number must be exactly 12 digits');
            }
        }
        function MemberPopUp_Validation() {
            if (document.getElementById('<%=Txt_FamilyID.ClientID %>').value.trim() == "") {
                alert('Please Enter Family ID');
                document.getElementById("<%=Txt_FamilyID.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Txt_MemberID.ClientID%>').value.trim() == "") {
                alert('Please Enter Member ID / Reference ID');
                document.getElementById("<%=Txt_MemberID.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Txt_MemberName_Add.ClientID%>').value.trim() == "") {
                alert('Please Enter Name');
                document.getElementById("<%=Txt_MemberName_Add.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Ddl_Gender.ClientID%>').value.trim() == "" || document.getElementById('<%=Ddl_Gender.ClientID%>').value.trim() == "0") {
                alert('Please Select Gender');
                document.getElementById("<%=Ddl_Gender.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Txt_FatherSpouse.ClientID%>').value.trim() == "") {
                alert('Please Enter Father/Spouse Name');
                document.getElementById("<%=Txt_FatherSpouse.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Ddl_Relation.ClientID%>').value.trim() == "" || document.getElementById('<%=Ddl_Relation.ClientID%>').value.trim() == "0") {
                alert('Please Select Relation');
                document.getElementById("<%=Ddl_Relation.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Txt_DOB.ClientID%>').value.trim() == "") {
                alert('Please Enter Date of Birth');
                document.getElementById("<%=Txt_DOB.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Txt_DOB.ClientID%>').value.trim() != "") {
                var dobStr = document.getElementById('<%=Txt_DOB.ClientID%>').value.trim();
                if (dobStr !== "") {
                    var parts = dobStr.split('/');
                    var day = parseInt(parts[0], 10);
                    var month = parseInt(parts[1], 10) - 1;
                    var year = parseInt(parts[2], 10);

                    var dob = new Date(year, month, day);
                    var today = new Date();
                    dob.setHours(0, 0, 0, 0);
                    today.setHours(0, 0, 0, 0);

                    if (isNaN(dob.getTime())) {
                        alert('Invalid Date of Birth format');
                        return false;
                    }
                    if (dob >= today) {
                        alert('Date of Birth must be less than today');
                        return false;
                    }
                }
            }

            <%--if (document.getElementById('<%=Ddl_SourceType.ClientID%>').value == "0") {
                alert('Please Select Source Type');
                document.getElementById("<%=Ddl_SourceType.ClientID%>").focus();
                return false;
            }--%>


            var rationCardDiv = document.getElementById("Div_RationCardType");
            if (rationCardDiv && rationCardDiv.style.display !== "none") {
                if (document.getElementById('<%=Ddl_RationCardType.ClientID%>').value.trim() == "0") {
                    alert('Please Select Ration Card Type');
                    document.getElementById("<%=Ddl_RationCardType.ClientID%>").focus();
                    return false;
                }
            }
            <%--if (document.getElementById('<%=Txt_RationCardNumber.ClientID%>').value.trim() == "") {
                alert('Please Enter Ration Card Number');
                document.getElementById("<%=Txt_RationCardNumber.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Txt_RationCardNumber.ClientID%>').value.trim().length != 12) {
                alert('Please Enter Valid Ration Card Number');
                document.getElementById("<%=Txt_RationCardNumber.ClientID%>").focus();
                return false;
            }--%>
            var rationCardDiv = document.getElementById("Div_RationCardNumber");
            if (rationCardDiv && rationCardDiv.style.display !== "none") {
                if (document.getElementById('<%=Txt_RationCardNumber.ClientID%>').value.trim() != "") {
                    if (document.getElementById('<%=Txt_RationCardNumber.ClientID%>').value.trim().length != 12) {
                        alert('Please Enter 12 digits Valid Ration Card Number');
                        document.getElementById("<%=Txt_RationCardNumber.ClientID%>").focus();
                        return false;
                    }
                }
            }
            if (document.getElementById('<%=Txt_AadhaarNumber_Add.ClientID%>').value.trim() == "") {
                alert('Please Enter Aadhaar Number');
                document.getElementById("<%=Txt_AadhaarNumber_Add.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Txt_AadhaarNumber_Add.ClientID%>').value.trim().length != 12) {
                alert('Please Enter 12 digits Valid Aadhaar Number');
                document.getElementById("<%=Txt_AadhaarNumber_Add.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Txt_MobileNumber.ClientID%>').value.trim() == "") {
                alert('Please Enter Mobile Number');
                document.getElementById("<%=Txt_MobileNumber.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Txt_MobileNumber.ClientID%>').value.trim().length != 10) {
                alert('Please Enter 10 digits Valid Mobile Number');
                document.getElementById("<%=Txt_MobileNumber.ClientID%>").focus();
                return false;
            }
            <%--else {
                const year1 = document.getElementById("<%=Txt_DOB.ClientID%>").value;
                const year2 = new Date();
                document.getElementById('<%=Txt_Age.ClientID%>').value = (year2 - year1);
            }
            if (document.getElementById('<%=Txt_Age.ClientID%>').value == "") {
                alert('Please Enter Age');
                document.getElementById("<%=Txt_Age.ClientID%>").focus();
                return false;
            }--%>            
            if (document.getElementById('<%=DdlDistrict.ClientID%>').value.trim() == "0") {
                alert('Please Select District');
                document.getElementById("<%=DdlDistrict.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=DdlSubDistrict.ClientID%>').value.trim() == "0") {
                alert('Please Select Sub District');
                document.getElementById("<%=DdlSubDistrict.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=DdlBlock.ClientID%>').value.trim() == "0") {
                alert('Please Select Block');
                document.getElementById("<%=DdlBlock.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=ddlVillage.ClientID%>').value.trim() == "0") {
                alert('Please Select Village');
                document.getElementById("<%=ddlVillage.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=TxtAddress.ClientID%>').value.trim() == "") {
                alert('Please Enter Address');
                document.getElementById("<%=TxtAddress.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Txt_PINCode.ClientID%>').value.trim() == "") {
                alert('Please Enter PIN Code');
                document.getElementById("<%=Txt_PINCode.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Txt_PINCode.ClientID%>').value.trim().length != 6) {
                alert('Please Enter 6 digits Valid PIN Code');
                document.getElementById("<%=Txt_PINCode.ClientID%>").focus();
                return false;
            }
            return true;
        }
        function MemberPopUp_File_Validation() {
            if (document.getElementById('<%=Txt_FamilyID.ClientID %>').value == "") {
                alert('Please Enter Family ID');
                document.getElementById("<%=Txt_FamilyID.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Txt_MemberID.ClientID%>').value == "") {
                alert('Please Enter Member ID');
                document.getElementById("<%=Txt_MemberID.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Ddl_DocumentType.ClientID%>').value == "") {
                alert('Please Select Document Type');
                document.getElementById("<%=Ddl_DocumentType.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=Fu_MemberDocument.ClientID%>').value == "") {
                alert('Please choose the file');
                document.getElementById("<%=Fu_MemberDocument.ClientID%>").focus();
                return false;
            }
            return true;
        }
        function Validate_BIS5_Controls(Type) {
            if (Type == 'A') {
                if (document.getElementById('<%=Txt_AadhaarNo_BIS5.ClientID %>').value == "") {
                    alert('Please Enter Aadhaar Number');
                    document.getElementById("<%=Txt_AadhaarNo_BIS5.ClientID%>").focus();
                    return false;
                }
                else if (document.getElementById('<%=Txt_AadhaarNo_BIS5.ClientID %>').value.length != 12) {
                    alert('Please Enter Valid Aadhaar Number');
                    document.getElementById("<%=Txt_AadhaarNo_BIS5.ClientID%>").focus();
                    return false;
                }
                return true;
            }
            else if (Type == 'R') {
                if (document.getElementById('<%=Txt_RationCardNo_BIS5.ClientID%>').value == "") {
                    alert('Please Enter Ration Card Number');
                    document.getElementById("<%=Txt_RationCardNo_BIS5.ClientID%>").focus();
                    return false;
                }
                if (document.getElementById('<%=Txt_RationCardNo_BIS5.ClientID%>').value.length != 12) {
                    alert('Please Enter Valid Ration Card Number');
                    document.getElementById("<%=Txt_RationCardNo_BIS5.ClientID%>").focus();
                    return false;
                }
            }
            return true;
        }
        function Validate_BIS6_Controls(Type) {
            if (Type == 'A') {
                if (document.getElementById('<%=Txt_AadhaarNo_BIS6.ClientID %>').value == "") {
                    alert('Please Enter Aadhaar Number');
                    document.getElementById("<%=Txt_AadhaarNo_BIS6.ClientID%>").focus();
                    return false;
                }
                return true;
            }
            else if (Type == 'R') {
                if (document.getElementById('<%=Txt_RationCardNo_BIS6.ClientID%>').value == "") {
                    alert('Please Enter Ration Card Number');
                    document.getElementById("<%=Txt_RationCardNo_BIS6.ClientID%>").focus();
                    return false;
                }
                if (document.getElementById('<%=Txt_RationCardNo_BIS6.ClientID%>').value.length != 12) {
                    alert('Please Enter Valid Ration Card Number');
                    document.getElementById("<%=Txt_RationCardNo_BIS6.ClientID%>").focus();
                    return false;
                }
            }
            return true;
        }
        <%--function Validate_BIS7_Controls() {
            if (document.getElementById('<%=Txt_AadhaarNo_BIS7.ClientID %>').value == "" && document.getElementById('<%=Txt_RationCardNo_BIS7.ClientID %>').value == "") {
                alert('Please Enter Aadhaar / Ration Card Number');
                document.getElementById("<%=Txt_AadhaarNo_BIS7.ClientID%>").focus();
                return false;
            }
            return true;
        }--%>
        function Validate_BIS7_Controls() {
            if (document.getElementById('<%=Txt_AadhaarNo_BIS7.ClientID %>').value == "") {
                alert('Please Enter Aadhaar Card Number');
                document.getElementById("<%=Txt_AadhaarNo_BIS7.ClientID%>").focus();
                return false;
            }
            return true;
        }
        $(function () {
            // Initialize the datepicker
            $(".datepicker").datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: "-100:+0", // Allow past 100 years
                dateFormat: 'dd/mm/yy', // Date format
                onSelect: function (selectedDate) {
                    Getdateofbirth(); // Trigger age calculation when a date is selected
                }
            });
        });
        // Function to calculate the age based on selected date
        function Getdateofbirth() {
            var dob = document.getElementById('<%=Txt_DOB.ClientID %>').value; // Get selected date
            if (dob.length > 0 && isValidDate(dob)) {
                // Split the selected date (dd/mm/yyyy)
                var dobArray = dob.split('/');
                var day = parseInt(dobArray[0], 10);
                var month = parseInt(dobArray[1], 10) - 1; // Months are zero-indexed in JavaScript
                var year = parseInt(dobArray[2], 10);

                // Create a new date object for the date of birth
                var dobDate = new Date(year, month, day);

                // Get today's date
                var today = new Date();

                // Calculate age difference
                var ageYears = today.getFullYear() - dobDate.getFullYear();
                var ageMonths = today.getMonth() - dobDate.getMonth();
                var ageDays = today.getDate() - dobDate.getDate();

                // Adjust if the birthday has not occurred this year
                if (ageMonths < 0 || (ageMonths === 0 && ageDays < 0)) {
                    ageYears--;
                    ageMonths += 12; // Adjust months if the birthday hasn't occurred yet
                }

                // If ageMonths is greater than 11, adjust it back
                if (ageMonths >= 12) {
                    ageYears += Math.floor(ageMonths / 12);
                    ageMonths = ageMonths % 12;
                }

                // Set the age in the age text box

                document.getElementById('<%=Txt_Age.ClientID %>').value = ageMonths;
            } else {
                alert("Please select a valid date.");
            }
        }
        // Function to validate the date format (dd/mm/yyyy)
        function isValidDate(dateString) {
            var datePattern = /^(\d{1,2})\/(\d{1,2})\/(\d{4})$/;
            return datePattern.test(dateString);
        }
        function DatePassedCheck(date1, date2) {
            var array1 = date1.split("/");
            var array2 = date2.split("/");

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
                // alert("First Premium Paid Date Should be less than or equal to Today"); 
                return false;
            }
        }
        function FileTypeCheck() {
            <%--var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
            var control = new Array("<%=File1.ClientID%>", "<%=File2.ClientID%>", "<%=File3.ClientID%>", "<%=File4.ClientID%>");
            for (i = 0; i < 4; i++) {
                if (document.getElementById(control[i]).value.length > 3) {
                    if (document.getElementById(control[i]).value.search(regexpr) == -1) {
                        alert("Only pdf, jpg and jpeg File Format is Allowed");
                        return false;
                    }
                }
            }--%>
        }
        function date1() {
            //alert(1);
            if (document.getElementById('<%=txtToDate.ClientID%>').value.length > 9) {
                var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
                var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;

                if (compareDate(date1, date2) == false) {
                    document.getElementById('<%=txtToDate.ClientID%>').value = "";
                    document.getElementById('<%=txtToDate.ClientID%>').focus();
                    return false;
                }
                else {
                    return maxdate(36600);
                }
            }
            document.getElementById('testdiv1').style.display = 'none';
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
        var Rbcontrol = new Array("<%=RbHT.ClientID%>", "<%=RbDiabetic.ClientID%>", "<%=RbHeart.ClientID%>", "<%=RbCOPD.ClientID%>", "<%=RbSTD.ClientID%>", "<%=RbAsthama.ClientID%>", "<%=RadEpilepsy.ClientID%>", "<%=RadCancer.ClientID%>", "<%=RadArthritis.ClientID%>", "<%=RbDiseases.ClientID%>", "<%=RbDrugsIntox.ClientID%>", "<%=RdoSmoking.ClientID%>");
        var Txtmonthcontrol = new Array("<%=txtHTMONTH.ClientID %>", "<%=txtDiabeticMONTH.ClientID %>", "<%=txtHEARTMONTH.ClientID %>", "<%=txtCOPDMONTH.ClientID %>", "<%=txtHIVMONTH.ClientID %>", "<%=txtASThMONTH.ClientID %>", "<%=txtEpiMONTH.ClientID %>", "<%=txtCanMONTH.ClientID %>", "<%=txtArtMONTH.ClientID %>", "<%=txtothMONTH.ClientID %>", "<%=txtalcMONTH.ClientID %>", "<%=txtsmoMONTH.ClientID %>");
        var TxtYearcontrol = new Array("<%=txtHTYEAR.ClientID %>", "<%=txtDiabeticYEAR.ClientID %>", "<%=txtHEARTYEAR.ClientID %>", "<%=txtCOPDYEAR.ClientID %>", "<%=txtHIVYEAR.ClientID %>", "<%=txtASThYEAR.ClientID %>", "<%=txtEpiYEAR.ClientID %>", "<%=txtCanYEAR.ClientID %>", "<%=txtArtYEAR.ClientID %>", "<%=txtothYEAR.ClientID %>", "<%=txtalcYEAR.ClientID %>", "<%=txtsmoYEAR.ClientID %>");
        function FormFieldValidate() {
            if (document.getElementById('<%=Txt_DOB.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=Txt_DOB.ClientID %>').value) == false) {
                dt.focus();
                return false;
            }


            if (document.getElementById('<%=DdlDistrict.ClientID%>').value == "0") {
                alert('Please Select District');
                document.getElementById("<%=DdlDistrict.ClientID%>").focus();
                return false;
            }

            if (document.getElementById('<%=ddlVillage.ClientID%>').value == "0") {
                alert('Please Select Village');
                document.getElementById("<%=ddlVillage.ClientID%>").focus();
                return false;
            }
            if (document.getElementById('<%=TxtAddress.ClientID%>').value.length < 3) {
                alert('Please Enter Member Address');
                document.getElementById("<%=TxtAddress.ClientID%>").focus();
                return false;
            }


    //if(document.getElementById('<%=DdlPolicyType.ClientID%>').value=="0")
            //{
            // alert('Please Enter Policy Type');
    // document.getElementById("<%=DdlPolicyType.ClientID%>").focus();
            // return false;
            //}
    //if(document.getElementById('<%=TxtSumAssured.ClientID%>').value.length<1)
            //{
            // alert('Please Enter Policy Sum Assured');
    // document.getElementById("<%=TxtSumAssured.ClientID%>").focus();
            // return false;
            //}

    //var rdomembtype=document.getElementsByName("<%=RblMemType.ClientID%>");
            //if(rdomembtype.length==3)
            //{
            // if(rdomembtype[1].checked)
            // {
    //    if(document.getElementById("<%=DdlCorporate.ClientID%>").value=="0")
            //    {
            //    alert("Please Select Corporate");
    //    document.getElementById("<%=DdlCorporate.ClientID%>").focus();
            //    return false;
            //    }
    //    if(document.getElementById("<%=TxtEmpNo.ClientID%>").value.length<1)
            //    {
            //    alert("Please Enter Employee No.");
    //    document.getElementById("<%=TxtEmpNo.ClientID%>").focus();
            //    return false;
            //    }
            // }
            //} 

    //if(document.getElementById("<%=DdlInscomp.ClientID%>").value=="0")
            //{
    //var tpaorins=document.getElementById("<%=lblInscomp.ClientID%>").value;
            //if(tpaorins=="TPA")
            //{
            //alert("Please Select TPA");
            //}
            //else
            //{
            //alert("Please Select Ins. Company");
            //}
    //document.getElementById("<%=DdlInscomp.ClientID%>").focus();
            //return false;
            //} 

    //var fromdt=document.getElementById('<%=txtFromDate.ClientID %>');
            //if(fromdt.value.length<1)
            //{
            // alert('Please Enter Policy Start Date');
            // fromdt.focus();
            // return false;
            //}
            //if(fromdt.value.length>0)
            //{
            //if (isDate1(fromdt.value)==false)
            //{
            //fromdt.focus();
            //return false;
            //}
            //}

    //var todt=document.getElementById('<%=txtToDate.ClientID %>');
            //if(todt.value.length<1)
            //{
            // alert('Please Enter Policy Closure Date');
            // todt.focus();
            // return false;
            //}
            //if(todt.value.length>0)
            //{
            //if (isDate1(todt.value)==false)
            //{
            //todt.focus();
            //return false;
            //}
            //}

            //if(date1()==false)
            //{
            //return false;
            //}

    //var expired=document.getElementById('<%=txtexpired.ClientID %>').value;
    // var todt=document.getElementById('<%=txtToDate.ClientID %>').value;
            // var array1=expired.split("/");
            // var array2=todt.split("/");
            // var month1=array1[1];
            // var day1=array1[0];
            // var year1=array1[2];
            // var month2=array2[1];
            // var day2=array2[0];
            // var year2=array2[2];
            // var end =new Date(parseInt(year1,10),parseInt(month1,10),parseInt(day1,10));
            // var to =new Date(parseInt(year2,10),parseInt(month2,10),parseInt(day2,10));
            //
            // if(to > end)
            // {
            // var r=confirm("Policy EndDate Exceeding Policy Product End Date Do You Want to Continue?");
            // if (r==true)
            //  {
            //   return true;
            //  }
            //else
            //  {
            //   return false;
            //  }
            // }

    //var paiddt=document.getElementById('<%=TxtPaidDate.ClientID %>');
            //if(paiddt.value.length<1)
            //{
            // alert('Please Enter First Premium Paid Date');
            // paiddt.focus();
            // return false;
            //}
            //if(paiddt.value.length>0)
            //{
            //if (isDate1(paiddt.value)==false)
            //{
            //paiddt.focus();
            //return false;
            //}
            //}

            //var now=new Date();
            //now.setDate(now.getDate()+1);
            //var date2=now.format("dd/MM/yyyy");

            //if(DatePassedCheck(paiddt.value,date2)==false)
            //{
            // alert("First Premium Paid Date Should be less than or equal to Today"); 
            //paiddt.value="";
            //paiddt.focus();
            //return false;
            //}

            //if(FileTypeCheck()==false)
            //{
            //return false;
            //}


            //for(i=0;i<Rbcontrol.length;i++)
            //{  
            //var rdo=document.getElementsByName(Rbcontrol[i]); 
            //for(j=0;j<rdo.length;j++)
            //{ 
            //if(rdo[j].checked)
            //{
            //if(rdo[j].value=="Yes")
            //{
            //if((document.getElementById(Txtmonthcontrol[i]).value.length<1)&&(document.getElementById(TxtYearcontrol[i]).value.length<1))
            //{
            //alert("Please Enter Since When Years/Months");
            //document.getElementById(Txtmonthcontrol[i]).focus();
            //return false;
            //}

            //if(document.getElementById(Txtmonthcontrol[i]).value.length>1)
            //{
            //if(parseInt(document.getElementById(Txtmonthcontrol[i]).value,10)>= 12)
            //{
            //alert("Please Enter a Month less than 12 ");
            //document.getElementById(Txtmonthcontrol[i]).focus();    
            //return false;
            //}
            //}


            //} 
            //}
            //}  
            //} 
            var isValid = true;



            if (isValid && document.getElementById('TxtAddress').value.length > 0) {
                isValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtAddress.ClientID%>").value, "Address");
            }

<%--            if (isValid && document.getElementById('<%=TxtRemark1.ClientID%>').value.length > 0) {
                isValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtRemark1.ClientID%>").value, "Remarks1");
            }

            if (isValid && document.getElementById('<%=TxtRemark2.ClientID%>').value.length > 0) {
                isValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtRemark2.ClientID%>").value, "Remarks2");
            }

            if (isValid && document.getElementById('<%=TxtRemark3.ClientID%>').value.length > 0) {
                isValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtRemark3.ClientID%>").value, "Remarks3");
            }

            if (isValid && document.getElementById('<%=TxtRemark4.ClientID%>').value.length > 0) {
                isValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtRemark4.ClientID%>").value, "Remarks4");
            }--%>

            if (!isValid)
                return false;

            document.getElementById('<%=BtnSave.ClientID%>').style.visibility = 'hidden';
            setTimeout("document.getElementById('<%=BtnSave.ClientID%>').style.visibility='visible';", 20000);

            return true;
        }
        function RdoCliked(val) {
            var rdo = document.getElementsByName(Rbcontrol[val]);
            for (j = 0; j < rdo.length; j++) {
                if (rdo[j].checked) {
                    if (rdo[j].value == "Yes") {
                        document.getElementById(Txtmonthcontrol[val]).disabled = false;
                        document.getElementById(TxtYearcontrol[val]).disabled = false;
                    }
                    else {
                        document.getElementById(Txtmonthcontrol[val]).disabled = true;
                        document.getElementById(TxtYearcontrol[val]).disabled = true;
                        document.getElementById(Txtmonthcontrol[val]).value = "";
                        document.getElementById(TxtYearcontrol[val]).value = "";
                    }
                }
            }
        }
        function DisableRdoOnload() {
            for (i = 0; i < Rbcontrol.length; i++) {
                var rdo = document.getElementsByName(Rbcontrol[i]);
                for (j = 0; j < rdo.length; j++) {
                    if (rdo[j].checked) {
                        if (rdo[j].value == "Yes") {
                            document.getElementById(Txtmonthcontrol[i]).disabled = false;
                            document.getElementById(TxtYearcontrol[i]).disabled = false;
                        }
                        else {
                            document.getElementById(Txtmonthcontrol[i]).disabled = true;
                            document.getElementById(TxtYearcontrol[i]).disabled = true;
                            document.getElementById(Txtmonthcontrol[i]).value = "";
                            document.getElementById(TxtYearcontrol[i]).value = "";
                        }
                    }

                }
            }

            if (top.location != document.location) {
                parent.resizeCaller();
            }
        }
        function GetAgentMobile() {
            var agentid = document.getElementById("<%=Ddlagent.ClientID%>").value;
            var agentidArr = agentid.split("|");
            if (agentidArr.length == 2) {
                document.getElementById("<%=TxtAgentMob.ClientID%>").value = agentidArr[1];
            }
            else {
                document.getElementById("<%=TxtAgentMob.ClientID%>").value = "";
            }
        }
        function showMe(obj, evt) {
            var keyCode = evt.keyCode;

            //if(keyCode != 8)
            //document.getElementById('TxtMemName').value  = document.getElementById('TxtMemName').value +  String.fromCharCode(keyCode);
        }
        function showMeAddress(obj, evt) {
            var char1 = evt.keyCode;
            //if(char1 != 8)
            //document.getElementById('TxtAddress').value  = document.getElementById('TxtAddress').value +  String.fromCharCode(char1);
        }
        function ShowHide_MemberPopup(type) {
            if (type == "S") {
                $('.modal-backdrop').remove();
                //$('#Model_AddMember').modal("show");
                //onUpdated();
            }
            else if (type == "H") {
                //$('#Model_AddMember').modal("hide");
                $('.modal-backdrop').remove();
                //onUpdated();
            }
            onUpdated();
            //document.getElementById("Model_AddMember").modal("show");
        }
        //function ShowHide_eKycPopup(type) {
        //    if (type == "S") {
        //        $('#Model_eKyc').modal("show");
        //    }
        //    else if (type == "H") {
        //        $('#Model_eKyc').modal("hide");
        //        $('.modal-backdrop').remove();
        //    }
        //    onUpdated();
        //    //document.getElementById("Model_AddMember").modal("show");
        //}
        function ShowHide_EnrollResponsePopup(type) {
            if (type == "S") {
                $('#Model_EnrollResponse').modal("show");
            }
            else if (type == "H") {
                $('#Model_EnrollResponse').modal("hide");
                $('.modal-backdrop').remove();
            }
            onUpdated();
            //document.getElementById("Model_AddMember").modal("show");
        }
        function showAlert() {
            var alertElement = document.getElementById('FormAlert');
            alertElement.style.display = 'block'; // Show the alert
        }
        function hideAlert() {
            var alertElement = document.getElementById('FormAlert');
            //alert(alertElement.style.display);
            alertElement.style.display = 'none'; // Hide the alert
        }
        function showMessage(message) {
            document.getElementById('<%= Lblmsg.ClientID %>').innerText = message;
            setTimeout(function () {
                $('.modal-backdrop').remove();
                var modal = new bootstrap.Modal(document.getElementById('alertModal'));
                modal.show();
            }, 200);
            $('.modal-backdrop').remove();
            //$('#alertModal').modal('show');
            onUpdated();
            return false;
        }
        function HideModel_AddMember() {
            // Hide the modal
            $('#Model_AddMember').modal('hide');
        }
        //function HideModel_eKyc() {
        //    $('#Model_eKyc').modal('hide');
        //}
        function HideModel_EnrollResponse() {
            $('#Model_EnrollResponse').modal('hide');
        }
        function HideMessage() {
            $('#alertModal').modal('hide');
        }
    </script>
    <script type="text/javascript">
        function checkAadhaarExists(ctrl) {


            var apiBaseUrl = '<%= ConfigurationManager.AppSettings["Webapi_Https"] %>';
            var aadhaar = ctrl.value.trim();
            if (aadhaar.length !== 12) return;

            $.ajax({
                type: "GET",

                url: apiBaseUrl + "api/CommonController/CheckAadhaarExistence",
                data: { aadhaarNo: aadhaar },
                success: function (response) {
                    if (response.exists === true) {
                        alert("Aadhaar number already exists.");
                        ctrl.value = "";
                        ctrl.focus();
                    }
                },
                error: function () {
                    //alert(apiBaseUrl);

                    alert("Error checking Aadhaar number.");
                }
            });
        }

    </script>
    <style>
        .bodydiv {
            position: relative;
        }

        #section1 {
            /*padding-top: 20px;*/
        }

        #section2 {
            /*padding-top: 80px;*/
        }

        #section3 {
            /* padding-top: 80px;*/
        }

        #section41 {
            /*padding-top: 80px;*/
        }

        #section42 {
            /* padding-top: 80px;*/
        }

        header {
            padding-top: 70px; /* Adjust this based on the height of your navbar */
        }

        .navbar {
            position: fixed;
            top: 0;
            width: 100%;
            z-index: 9999;
        }

        .container {
            padding-top: 20px;
        }

        .form-check input[type="radio"] {
            margin-right: 5px !important; /* Adjust the space between radio buttons */
        }

        .form-check label {
            padding-right: 10px !important; /* Adjust padding between the items */
        }
    </style>
    <script type="text/javascript">
        function PlanChanged() {
            //var selectedValue = radioButtonListvalue;
            alert("You selected: ");
            //document.getElementById("Div_PaymentMode").style.display = "block";
            //document.getElementById("Div_PayPremium").style.display = "block";

            //switch (selectedValue) {
            //    case 'G':
            //        //console.log("General Plan selected.");
            //        break;
            //    case 'S':
            //        //console.log("Standard Plan selected.");
            //        break;
            //    case 'P':
            //        //console.log("Private Plan selected.");
            //        break;
            //    default:
            //        //console.log("No plan selected.");
            //        break;
            //}
        }
    </script>
    <script language="javascript" type="text/javascript">
        function InIEvent() {
            $(".date_format").bind("keydown", function (e) {
                if (e.keyCode == 46) {
                    return true;
                }
                else {
                    return false;
                }
            });

        }
        $(document).ready(InIEvent);
    </script>
    <script type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(InIEvent);
    </script>
    <script type="text/javascript" language="javascript" id="cal1x">
        document.write(getCalendarStyles());
        var cal1x = new CalendarPopup("testdiv1");
        cal1x.showNavigationDropdowns();
        //cal1x.setYearSelectStartOffset(100);
        //cal1x.setYearSelectEndOffset(0);
        //Added by Vigneshvel On 30-08-2024 {Hide calendar controls, if date not selected}
        document.addEventListener('click', function (event) {
            var clickedElement = event.target;
            var id = clickedElement.id;
            if (!id) {
                var parentWithId = clickedElement.closest('[id]');
                if (parentWithId) {
                    id = parentWithId.id;
                }
            }
            if (id == 'testdiv1' || id == 'anchor1x' || id == 'anchor2x' || id == 'anchor3x')
                document.getElementById('testdiv1').style.display = 'block';
            else
                document.getElementById('testdiv1').style.display = 'none';
        });
        window.addEventListener('beforeunload', function (event) {
            document.getElementById('testdiv1').style.display = 'none';
        });
    </script>
    <script>
        //function formatDate(input) {
        //    var dateValue = input.value;
        //    if (dateValue) {
        //        var parts = dateValue.split("-");
        //        var formattedDate = parts[2] + '/' + parts[1] + '/' + parts[0];
        //        input.value = formattedDate;
        //    }
        //}

        $("input").on("change", function () {
            //alert(1);
            this.setAttribute(
                "data-date",
                moment(this.value, "YYYY-MM-DD")
                    .format(this.getAttribute("data-date-format"))
            )
        }).trigger("change")
    </script>
    <script type="text/javascript">
        function positionTestDiv() {
            var txtDOB = document.getElementById('<%= Txt_DOB.ClientID %>');
            var testDiv = document.getElementById('testdiv1');
            var txtDOBPosition = txtDOB.getBoundingClientRect();
            //testDiv.style.top = (txtDOBPosition.bottom + window.scrollY) + 'px';
            testDiv.style.top = '50px';
            //testDiv.style.left = txtDOBPosition.left + 'px';
            testDiv.style.left = '20px';
            testDiv.style.visibility = 'visible';
        }
        <%--function TriggerPhotoUpload(sender) {
            var memberId = sender.getAttribute("data-member-id");
            document.getElementById('<%= Hdn_MemberIDPhoto.ClientID %>').value = memberId;
            var fileInput = document.getElementById('<%= Fu_PhotoUpload.ClientID %>');
            fileInput.click();
            fileInput.onchange = function () {
                document.getElementById('<%= btnUploadPhoto.ClientID %>').click();
            };
            return false;
        }--%>

        function UploadComplete(sender, args) {
            // After async upload completes, trigger partial postback to update GridView
            document.getElementById("btnUploadPhoto").click();
        }
        function TriggerPhotoUpload(sender) {
            var memberId = sender.getAttribute("data-member-id");
            document.getElementById('<%= Hdn_MemberIDPhoto.ClientID %>').value = memberId;

            var asyncFileUploadContainer = document.getElementById('<%= AsyncMemberFileUpload.ClientID %>');
            if (!asyncFileUploadContainer) return false;

            // The AsyncFileUpload control renders a file input inside a span/div inside itself.
            // Query for the nested input[type=file] inside the control container:
            var fileInput = asyncFileUploadContainer.querySelector('input[type="file"]');
            // alert("test");
            if (fileInput) {

                fileInput.click();
             <%-- fileInput.onchange = function () {
          //document.getElementById('<%= btnUploadPhoto.ClientID %>').click();
      };--%>
            } else {
                alert("File input not found inside AsyncFileUpload control.");
            }

            return false;
        }
        function ShowHide_Btn_eKycSubmit(type) {
            if (type == "S") {
                document.getElementById("<%=Btn_eKycSubmit.ClientID %>").style.display = "block";
            }
            else if (type == "H") {
                document.getElementById("<%=Btn_eKycSubmit.ClientID %>").style.display = "none";
            }
            return true;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <header class="navbar navbar-default navbar-fixed-top" style="top: 60px; padding-bottom: 0px;">
        <div class="container-fluid justify-content-center" style="width: 100%;">
            <div class="formheader-mizoram">
                <h3>BIS - Registration / Verification</h3>
            </div>
        </div>
        <div class="container-fluid" style="background: #fff;">
            <nav class="navbar navbar-inverse" style="display: none;">

                <%--    <div class="navbar-header">
       <button type="button" class="navbar-toggle" data-toggle="collapse" data-target="#myNavbar">
         <span class="icon-bar"></span>
         <span class="icon-bar"></span>
         <span class="icon-bar"></span>                        
     </button>
     <a class="navbar-brand" href="#">WebSiteName</a>
   </div>--%>
                <div class="collapse navbar-collapse" id="myNavbar" style="padding: 0px !important;">
                    <ul class="nav navbar-nav" style="padding: 0px !important;">
                        <li style="padding: 0px !important;"><a href="#section1" style="padding: 0px !important;">Section 1</a></li>
                        <li style="padding: 0px !important;"><a href="#section2" style="padding: 0px !important;">Section 2</a></li>
                        <li style="padding: 0px !important;"><a href="#section3" style="padding: 0px !important;">Section 3</a></li>
                        <%--<li class="dropdown"><a class="dropdown-toggle" data-toggle="dropdown" href="#">Section 4 <span class="caret"></span></a>
                           <ul class="dropdown-menu">
                               <li><a href="#section41">Section 4-1</a></li>
                               <li><a href="#section42">Section 4-2</a></li>
                           </ul>
                       </li>--%>
                    </ul>
                </div>

            </nav>
        </div>
    </header>
    <!-- Your page content goes here -->
    <div class="bodydiv" style="margin-top: 25px;" data-spy="scroll" data-target=".navbar" data-offset="100">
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
        <%--  <ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_MemberModel" runat="server" TargetControlID="Upl_MemberModel">
            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
        <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
        </ajaxToolkit:UpdatePanelAnimationExtender>--%>
        <%--<ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_eKyc" runat="server" TargetControlID="Upl_eKyc">
            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
        <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
        </ajaxToolkit:UpdatePanelAnimationExtender>--%>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_EnrollResponse" runat="server" TargetControlID="Upl_EnrollResponse">
            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
        <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
        </ajaxToolkit:UpdatePanelAnimationExtender>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_Member" runat="server" TargetControlID="Upl_Member">
            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
                    <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
        </ajaxToolkit:UpdatePanelAnimationExtender>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_eKyc" runat="server" TargetControlID="Upl_eKycPopup">
            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
            <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
        </ajaxToolkit:UpdatePanelAnimationExtender>

        <%--<ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_PlanPayment" runat="server" TargetControlID="Upl_PlanPayment">
        <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
        <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
    </ajaxToolkit:UpdatePanelAnimationExtender>--%>

        <asp:Button ID="btnHiddenUpload" runat="server" Text="Upload" Style="display: none;" OnClientClick="return triggerFileUpload(this);" />
        <asp:HiddenField ID="Hdn_MemberIDPhoto" runat="server" />
        <asp:FileUpload ID="Fu_PhotoUpload" runat="server" Style="display: none;" />
        <%--  <asp:Button ID="btnUploadPhoto" runat="server" Text="Upload Photo" OnClick="btnUploadPhoto_Click" Style="display: none;" />--%>
        <asp:UpdatePanel ID="Upl_Message" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="modal fade" id="alertModal" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
                    <div class="modal-dialog" role="document">
                        <div class="modal-content">
                            <div class="modal-header">
                                <p class="modal-title textAlignCenter" style="float: left; color: #BA4A00">
                                    <b>Notification</b>
                                </p>
                                <button type="button" class="align-content-end" data-dismiss="modal" onclick="HideMessage();" style="background: none; border: none; color: black; float: right;">❌</button>
                            </div>
                            <div class="modal-body">
                                <div id="Div_AlertSuccess" runat="server" class="alert alert-success">
                                    <%--<strong>Success!</strong> Indicates a successful or positive action.--%>
                                </div>
                                <div id="Div_AlertInfo" runat="server" class="alert alert-info">
                                    <strong>Info!</strong> Indicates a neutral informative change or action.
                                </div>

                                <div id="Div_AlertWarning" runat="server" class="alert alert-warning">
                                    <%--<strong>Warning!</strong> Indicates a warning that might need attention.--%>
                                </div>

                                <div id="Div_AlertDanger" runat="server" class="alert alert-danger">
                                    <%--<strong>Danger!</strong> Indicates a dangerous or potentially negative action.--%>
                                </div>
                                <div id="divmessage" runat="server" style="display: none;">
                                    <i class="fa fa-info-circle" style="padding-top: -1%;"></i>
                                    <asp:Label ID="Lblmsg" CssClass="form-label small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <button id="BtnAlert_Close" type="button" class="btn btn-secondary" data-dismiss="alert" aria-label="OK" onclick="HideMessage();">OK</button>
                                <input type="hidden" id="hidPayer" runat="server" />
                            </div>
                        </div>
                    </div>
                </div>
                <%--<div id="divmessage" runat="server" class="alert alert-warning alert-dismissible fade show" role="alert">
                <asp:Label ID="Lblmsg" CssClass="form-label small" runat="server"></asp:Label>
                <input type="hidden" id="hidPayer" runat="server" />
                <button id="BtnAlert_Close" type="button" class="close" data-dismiss="alert" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>--%>
                <%--                <asp:Label ID="Lblmsg" CssClass="form-label small" runat="server"></asp:Label>
                <input type="hidden" id="hidPayer" runat="server" />--%>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="BtnSave" />
            </Triggers>
        </asp:UpdatePanel>
        <%-- <asp:UpdatePanel ID="Upl_eKyc" runat="server" UpdateMode="Conditional">
            <ContentTemplate>--%>
        <%--    <div class="modal modal-xl fade" id="Model_eKyc" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header input-group-row">
                        <div class="formheader-mizoram modal-title label_head textAlignCenter fontWeightBold w-100" style="float: left; color: #BA4A00">
                            Online e-Kyc Verification
                                    <button type="button" class="align-content-end" data-dismiss="modal" onclick="HideModel_eKyc();" style="background: none; border: none; font-weight: bold; color: red; float: right;">❌</button>
                        </div>
                    </div>
                    <div class="modal-body">
                        <div class="card-body">
                          <div class="row">
                                        <div class="col-sm-3">
                                            <label for="txt_Ekyc_AadhaarNo" class="form-label small">Aadhaar Card Number</label>
                                            <asp:TextBox ID="txt_Ekyc_AadhaarNo" runat="server" MaxLength="12" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="Fu_Aadhaar_Front" class="form-label small">Upload Aadhaar Front Side</label>
                                    <asp:FileUpload ID="Fu_Aadhaar_Front" CssClass="form-control small" runat="server" />
                                </div>
                                <div class="col-sm-3">
                                    <label for="Fu_Aadhaar_Back" class="form-label small">Upload Aadhaar Back Side</label>
                                    <asp:FileUpload ID="Fu_Aadhaar_Back" CssClass="form-control small" runat="server" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12 text-align-center">
                                    <asp:Button ID="Btn_eKycSubmit" runat="server" Text="Proceed" CssClass="btn btn-primary" OnClientClick="return ShowHide_Btn_eKycSubmit('H');" OnClick="Btn_eKycSubmit_Click" />
                                    <asp:Button ID="Btn_eKycSuccess" runat="server" Text="Approve Manually (For Testing Purpose Only)" CssClass="btn btn-primary" OnClick="Btn_eKycSuccess_Click" Visible="false" />
                                    <asp:Button ID="Btn_eKycFailed" runat="server" Text="e-Kyc Failed" CssClass="btn btn-primary" OnClick="Btn_eKycFailed_Click" Visible="false" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <%--<div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                </div>
                </div>

            </div>
        </div>--%>
        <%--</ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="Btn_eKycSubmit" />
                <asp:AsyncPostBackTrigger ControlID="Btn_eKycSuccess" />
                <asp:AsyncPostBackTrigger ControlID="Btn_eKycFailed" />
            </Triggers>
        </asp:UpdatePanel>--%>
        <asp:UpdatePanel ID="Upl_EnrollResponse" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <!-- Modal -->
                <div class="modal modal-xl fade" id="Model_EnrollResponse" role="dialog">
                    <div class="modal-dialog">
                        <!-- Modal content-->
                        <div class="modal-content">
                            <div class="modal-header">
                                <div class="formheader-mizoram modal-title label_head textAlignCenter fontWeightBold" style="float: left; color: #BA4A00">Enrollment Status</div>
                                <%--<button type="button" class="align-content-end" data-dismiss="modal" onclick="HideModel_EnrollResponse();" style="background: none; border: none; font-weight: bold; color: red; float: right;">❌</button>--%>
                            </div>
                            <div class="modal-body">
                                <%--<div class="card-header">
                                <a>New Member Detail</a>
                            </div>--%>
                                <div class="card-body">
                                    <div class="row" style="overflow-x: auto !important;">
                                        <p class="form-label small">Enrollment with MUHCS is completed, Please find the Enrollment Details Below.</p>
                                        <div class="col-sm-12">
                                            <asp:GridView ID="Grd_EnrollRespose" runat="server" CssClass="custom-grid display" AutoGenerateColumns="False" AllowSorting="false" HorizontalAlign="Left"
                                                CaptionAlign="Left" AllowPaging="true">
                                                <Columns>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            No
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:HyperLinkField DataTextField="Member_EnrollmentID" HeaderText="Enrollment Id" />
                                                    <asp:HyperLinkField DataTextField="Member_Registration_no" HeaderText="Member Id" />
                                                    <asp:BoundField DataField="Member_Name" HeaderText="Member Name" />
                                                    <asp:BoundField DataField="ResourceName" HeaderText="Source Type" />
                                                    <asp:BoundField DataField="ResourceId" HeaderText="Source ID" />
                                                    <asp:BoundField DataField="RelationName" HeaderText="Relation" />
                                                </Columns>
                                                <HeaderStyle CssClass="headerContent" HorizontalAlign="Center" />
                                            </asp:GridView>
                                        </div>
                                        <p class="form-label small">Click below button to Proceed for another Enrollment.</p>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12 text-align-center">
                                            <asp:Button ID="Btn_SendVerification" runat="server" Text="Proceed" CssClass="btn btn-primary" OnClick="Btn_SendVerification_Click" Visible="false" />
                                            <asp:Button ID="Btn_ResetEResponse" runat="server" Text="Reset" CssClass="btn btn-secondary" OnClick="BtnReset_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <%--<div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                </div>--%>
                        </div>

                    </div>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="Btn_Search_BIS2" />
                <asp:AsyncPostBackTrigger ControlID="BtnSave" />
            </Triggers>
        </asp:UpdatePanel>
        <asp:UpdatePanel ID="Upl_Member" runat="server" UpdateMode="Conditional">
            <ContentTemplate>

                <div id="section1" data-target=".navbar" data-offset="0">
                    <%--<div class="formheader-mizoram" >Section 1</div>--%>
                    <div class="container-fluid card">
                        <table id="Tbl_Type" runat="server">
                            <tr>
                                <td class="card-header"><a>Enrollment Type</a></td>
                            </tr>
                            <tr>
                                <td class="card-body input-group-row">
                                    <label id="Lbl_Type" runat="server" class="form-label small">Select Type</label>&nbsp;:&nbsp;
                                    <asp:RadioButtonList ID="Rbl_Type" runat="server" CssClass="form-check small" AutoPostBack="true" RepeatDirection="Horizontal" OnSelectedIndexChanged="Rbl_Type_SelectedIndexChanged">
                                        <asp:ListItem Value="C" Text="Enrollment"></asp:ListItem>
                                        <asp:ListItem Value="V" Text="Verification"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                                <td colspan="3" style="text-align: end;"></td>
                            </tr>
                        </table>
                    </div>
                </div>
                <div id="section2" data-target=".navbar" data-offset="0">
                    <%--<div class="formheader-mizoram" >Section 2</div>--%>
                    <div id="Div_MemberSearch" runat="server" class="container-fluid card" visible="false">
                        <div class="card-header">
                            <a>Member Search</a>
                        </div>
                        <div class="card-body">
                            <div class="row">
                                <div id="Div_Category" runat="server" class="col-sm-2">
                                    <label for="Ddl_Category" class="form-label small">Select Category<sup style="color: red;">*</sup></label>
                                    <asp:DropDownList ID="Ddl_Category" runat="server" CssClass="form-select small" OnSelectedIndexChanged="Ddl_Category_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                </div>
                                <div id="Div_BIS1_Enroll" runat="server" visible="false" class="col-sm-8 row">
                                    <div id="Div_FamilyID_BIS1" runat="server" class="col-sm-4">
                                        <label for="Txt_FamilyID_BIS1" class="form-label small">Enter Family ID<sup style="color: red;">*</sup></label>
                                        <asp:TextBox ID="Txt_FamilyID_BIS1" runat="server" onkeypress="return HandleNumberInput(event, this, 12);" onkeyup="return HandleNumberInput(event, this, 12);" onpaste="return HandleNumberInput(event, this, 12);" ondrop="return HandleNumberInput(event, this, 12);" MaxLength="12" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div id="Div_PMJayID_BIS1" runat="server" class="col-sm-4">
                                        <label for="Txt_PMJayID_BIS1" class="form-label small">Enter PMJAY ID<sup style="color: red;">*</sup></label>
                                        <asp:TextBox ID="Txt_PMJayID_BIS1" runat="server" OnKeyUp="validateAadhaarNo();" MaxLength="12" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div id="Div_Search_BIS1" runat="server" class="col-sm-4 mt-sm-auto">
                                        <asp:Button ID="Btn_Search_BIS1" runat="server" CssClass="btn btn-primary" OnClick="Btn_Search_BIS1_Click" Text="Search" />
                                        <asp:Button ID="Btn_Reset1" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="BtnReset_Click" Visible="false" />
                                    </div>
                                </div>
                                <div id="Div_BIS2_Enroll" runat="server" class="col-sm-8 row" visible="false">
                                    <div class="col-sm-6">
                                        <label for="Txt_GovermentID_BIS2" class="form-label small">Enter Government ID<sup style="color: red;">*</sup></label>
                                        <asp:TextBox ID="Txt_GovermentID_BIS2" runat="server" MaxLength="12" OnKeyUp="validateAadhaarNo();" OnTextChanged="Txt_GovermentID_TextChanged" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-6 mt-sm-auto">
                                        <asp:Button ID="Btn_Search_BIS2" runat="server" CssClass="btn btn-primary" OnClick="Btn_Search_BIS2_Click" Text="Search" />
                                        <asp:Button ID="Btn_Reset2" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="BtnReset_Click" Visible="false" />
                                    </div>
                                </div>
                                <div id="Div_BIS3_Enroll" runat="server" class="col-sm-8 row" visible="false">
                                    <div class="col-sm-4">
                                        <label for="Txt_GovermentID_BIS3" class="form-label small">Enter ID<sup style="color: red;">*</sup></label>
                                        <div class="d-flex">
                                            <asp:TextBox ID="Txt_GovermentID_BIS3" runat="server" MaxLength="12" OnKeyUp="validateAadhaarNo();" CssClass="form-control small"></asp:TextBox>
                                            &nbsp;
                                        <asp:Button ID="Btn_Search_BIS3" runat="server" CssClass="btn btn-primary" OnClick="Btn_Search_BIS3_Click" Text="Search" />
                                        </div>
                                    </div>
                                    <div class="col-sm-3" style="display: none;">
                                        <label for="Txt_AadhaarNo_BIS3" class="form-label small">Aadhaar Number<sup style="color: red;">*</sup></label>
                                        <asp:TextBox ID="Txt_AadhaarNo_BIS3" runat="server" OnKeyUp="validateAadhaarNo();" CssClass="form-control small" Enabled="false" on></asp:TextBox>
                                        <asp:HiddenField ID="Hdn_AadhaarNo_BIS3" runat="server"></asp:HiddenField>
                                    </div>
                                    <div id="Div_RationCardNo_BIS3" runat="server" class="col-sm-4" visible="false">
                                        <label for="Txt_RationCardNo_BIS3" class="form-label small">Ration Card Number</label>
                                        <div class="d-flex">
                                            <asp:TextBox ID="Txt_RationCardNo_BIS3" runat="server" onkeypress="return HandleNumberInput(event, this, 12);" onkeyup="return HandleNumberInput(event, this, 12);" onpaste="return HandleNumberInput(event, this, 12);" ondrop="return HandleNumberInput(event, this, 12);" MaxLength="12" CssClass="form-control small"></asp:TextBox>&nbsp;
                                        <asp:Button ID="Btn_Search_NFSA_BIS3" runat="server" CssClass="btn btn-primary" Text="Search" OnClick="Btn_Search_NFSA_BIS3_Click" />&nbsp;&nbsp;&nbsp;
                                        </div>
                                    </div>
                                    <div class="col-sm-2 mt-sm-auto">
                                        <asp:Button ID="Btn_Reset3" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="BtnReset_Click" Visible="false" />
                                    </div>
                                </div>
                                <div id="Div_BIS4_Enroll" runat="server" visible="false" class="col-sm-8 row">
                                    <div class="col-sm-4">
                                        <label for="Txt_PensionerID_BIS4" class="form-label small">Enter ID<sup style="color: red;">*</sup></label>
                                        <div class="d-flex">
                                            <asp:TextBox ID="Txt_PensionerID_BIS4" runat="server" MaxLength="12" OnKeyUp="validateAadhaarNo();" CssClass="form-control small"></asp:TextBox>&nbsp;
                                        <asp:Button ID="Btn_Search_BIS4" runat="server" CssClass="btn btn-primary" OnClick="Btn_Search_BIS4_Click" Text="Search" />
                                        </div>
                                    </div>
                                    <div class="col-sm-4" style="display: none;">
                                        <label for="Txt_AadhaarNo_BIS4" class="form-label small">Aadhaar Number<sup style="color: red;">*</sup></label>
                                        <asp:TextBox ID="Txt_AadhaarNo_BIS4" runat="server" CssClass="form-control small" Enabled="false"></asp:TextBox>
                                        <asp:HiddenField ID="Hdn_AadhaarNo_BIS4" runat="server"></asp:HiddenField>
                                    </div>
                                    <div id="Div_RationCardNo_BIS4" runat="server" class="col-sm-4" visible="false">
                                        <label for="Txt_RationCardNo_BIS4" class="form-label small">Ration Card Number</label>
                                        <div class="d-flex">
                                            <asp:TextBox ID="Txt_RationCardNo_BIS4" runat="server" onkeypress="return HandleNumberInput(event, this, 12);" onkeyup="return HandleNumberInput(event, this, 12);" onpaste="return HandleNumberInput(event, this, 12);" ondrop="return HandleNumberInput(event, this, 12);" MaxLength="12" CssClass="form-control small"></asp:TextBox>&nbsp;
                                        <asp:Button ID="Btn_Search_NFSA_BIS4" runat="server" CssClass="btn btn-primary" Text="Search" OnClick="Btn_Search_NFSA_BIS4_Click" />&nbsp;
                                            <asp:Button ID="Btn_Reset4" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="BtnReset_Click" Visible="false" />
                                        </div>
                                    </div>
                                </div>
                                <div id="Div_BIS5_Enroll" runat="server" class="col-sm-8 row" visible="false">
                                    <div class="col-sm-4" style="display: none;">
                                        <label for="Txt_AadhaarNo_BIS5" class="form-label small">Aadhaar Number<sup style="color: red;">*</sup></label>
                                        <div class="d-flex">
                                            <asp:TextBox ID="Txt_AadhaarNo_BIS5" runat="server" onkeypress="return HandleNumberInput(event, this, 12);" onkeyup="return HandleNumberInput(event, this, 12);" onpaste="return HandleNumberInput(event, this, 12);" ondrop="return HandleNumberInput(event, this, 12);" MaxLength="12" CssClass="form-control small"></asp:TextBox>
                                            &nbsp;
                                                <asp:Button ID="Btn_Aadhaar_Search_BIS5" runat="server" CssClass="btn btn-primary" OnClientClick="return Validate_BIS5_Controls('A');" OnClick="Btn_Aadhaar_Search_BIS5_Click" Text="Validate" />
                                            &nbsp;
                                                <asp:Button ID="Btn_Reset5" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="BtnReset_Click" Visible="false" />
                                        </div>
                                    </div>
                                    <div id="Div_RationCardHolder" runat="server" class="col-sm-3">
                                        <label for="Rbl_RationCardHolder" class="form-label small">Ration Card<sup style="color: red;">*</sup></label>
                                        <asp:RadioButtonList ID="Rbl_RationCardHolder" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Rbl_RationCardHolder_SelectedIndexChanged" RepeatDirection="Horizontal" CssClass="form-check small">
                                            <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                            <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div id="Div_BIS5_Enroll_RationCard" runat="server" class="col-sm-4">
                                        <label for="Txt_RationCardNo_BIS5" class="form-label small">Ration Card Number</label>
                                        <div class="d-flex">
                                            <asp:TextBox ID="Txt_RationCardNo_BIS5" runat="server" onkeypress="return HandleNumberInput(event, this, 12);" onkeyup="return HandleNumberInput(event, this, 12);" onpaste="return HandleNumberInput(event, this, 12);" ondrop="return HandleNumberInput(event, this, 12);" MaxLength="12" CssClass="form-control small"></asp:TextBox>
                                            &nbsp;
                                            <asp:Button ID="Btn_RationCard_Search_BIS5" runat="server" CssClass="btn btn-primary" OnClientClick="return Validate_BIS5_Controls('R');" OnClick="Btn_RationCard_Search_BIS5_Click" Text="Search" />
                                        </div>
                                    </div>
                                </div>
                                <div id="Div_BIS6_Enroll" runat="server" class="col-sm-8 row" visible="false">
                                    <div class="col-sm-6">
                                        <label for="Txt_AadhaarNo_BIS6" class="form-label small">Aadhaar Number<sup style="color: red;">*</sup></label>
                                        <div class="d-flex">
                                            <asp:TextBox ID="Txt_AadhaarNo_BIS6" runat="server" MaxLength="12" onkeypress="return HandleNumberInput(event, this, 12);" onkeyup="return HandleNumberInput(event, this, 12);" onpaste="return HandleNumberInput(event, this, 12);" ondrop="return HandleNumberInput(event, this, 12);" CssClass="form-control small"></asp:TextBox>&nbsp;
                                        <asp:Button ID="Btn_Aadhaar_Search_BIS6" runat="server" CssClass="btn btn-primary" OnClientClick="return Validate_BIS6_Controls('A');" OnClick="Btn_Aadhaar_Search_BIS6_Click" Text="Validate" />
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <label for="Txt_RationCardNo_BIS6" class="form-label small" style="display: none;">Ration Card Number<sup style="color: red;">*</sup></label>
                                        <div class="d-flex">
                                            <asp:TextBox ID="Txt_RationCardNo_BIS6" runat="server" Enabled="false" onkeypress="return HandleNumberInput(event, this, 12);" onkeyup="return HandleNumberInput(event, this, 12);" onpaste="return HandleNumberInput(event, this, 12);" ondrop="return HandleNumberInput(event, this, 12);" MaxLength="12" CssClass="form-control small" Style="display: none;"></asp:TextBox>
                                            <asp:Button ID="Btn_RationCard_Search_BIS6" runat="server" CssClass="btn btn-primary" OnClientClick="return Validate_BIS6_Controls('R');" OnClick="Btn_RationCard_Search_BIS6_Click" Style="display: none;" Text="Search" />&nbsp;&nbsp;&nbsp;
                                        <asp:Button ID="Btn_Reset6" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="BtnReset_Click" Visible="false" />
                                        </div>
                                    </div>
                                </div>
                                <div id="Div_BIS7_Enroll" runat="server" class="col-sm-8 row" visible="false">
                                    <div class="col-sm-6">
                                        <label for="Txt_AadhaarNo_BIS7" class="form-label small">Enter Aadhaar Number<sup style="color: red;">*</sup></label>
                                        <div class="d-flex">
                                            <asp:TextBox ID="Txt_AadhaarNo_BIS7" runat="server" MaxLength="12" onkeypress="return HandleNumberInput(event, this, 12);" onkeyup="return HandleNumberInput(event, this, 12);" onpaste="return HandleNumberInput(event, this, 12);" ondrop="return HandleNumberInput(event, this, 12);" CssClass="form-control small"></asp:TextBox>&nbsp;
                                        <asp:Button ID="Btn_Search_BIS7" runat="server" CssClass="btn btn-primary" OnClientClick="return Validate_BIS7_Controls();" OnClick="Btn_Search_BIS7_Click" Text="Validate" />
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <label for="Txt_RationCardNo_BIS6" class="form-label small" style="display: none;">Enter Ration Card Number</label>
                                        <div class="d-flex">
                                            <asp:TextBox ID="Txt_RationCardNo_BIS7" runat="server" onkeypress="return HandleNumberInput(event, this, 12);" onkeyup="return HandleNumberInput(event, this, 12);" onpaste="return HandleNumberInput(event, this, 12);" ondrop="return HandleNumberInput(event, this, 12);" MaxLength="12" CssClass="form-control small" Style="display: none;"></asp:TextBox>&nbsp;
                                        <asp:Button ID="Btn_Reset7" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="BtnReset_Click" Visible="false" />
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-2 mt-sm-auto">
                                    <ajaxToolkit:ModalPopupExtender ID="MPE_NewMember" runat="server"
                                        BackgroundCssClass="modalBackground" RepositionMode="None" TargetControlID="Lbl_AddMemberPopup"
                                        PopupControlID="pnlMemberPopup" BehaviorID="Btn_AddMemberPopup" PopupDragHandleControlID="Btn_AddMemberPopup" />
                                    <%--<asp:Button ID="Btn_AddMemberPopup1" runat="server" Text="Add Member"  CssClass="btn btn-primary" style="display:none"/>--%>
                                    <asp:Label ID="Lbl_AddMemberPopup" runat="server" />
                                    <asp:Button ID="Btn_AddMemberPopup" runat="server" Text="Add Member" OnClick="Btn_AddMemberPopup_ServerClick" CssClass="btn btn-primary" Visible="false" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="Div_MemberVerify" runat="server" class="container-fluid card" visible="false">
                        <div class="card-header">
                            <a>Enrollment Search</a>
                        </div>
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="Ddl_VCategory" class="form-label small">Search By<sup style="color: red;">*</sup></label>
                                    <asp:DropDownList ID="Ddl_VCategory" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="Txt_VRefID" class="form-label small">&nbsp;</label>
                                    <div class="d-flex">
                                        <asp:TextBox ID="Txt_VRefID" runat="server" MaxLength="12" CssClass="form-control small"></asp:TextBox>
                                        <asp:ImageButton ID="Btn_VSearch" runat="server" Style="border-start-end-radius: 5px; border-end-end-radius: 5px;" ImageUrl="~/images/ICONS/Icon_Search.png" BackColor="#e8e8e8" ToolTip="Click to search details" OnClick="Btn_VSearch_Click" />
                                    </div>
                                </div>
                            </div>
                            <%--<div class="row" style="display: none;">
                                <div class="col-sm-3 ">
                                    <label for="txtEnrollmentID" class="form-label small">Enrollment ID</label>
                                    <asp:TextBox ID="txtEnrollmentID" runat="server" MaxLength="12" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-3 ">
                                    <label for="txtURN" class="form-label small">Member ID</label>
                                    <asp:TextBox ID="txtURN" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="lblrationcard" class="form-label small">Family Number</label>
                                    <asp:TextBox ID="txtRationCard" runat="server" MaxLength="12" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="lblBeneficiaryName" class="form-label small">Member Name</label>
                                    <asp:TextBox ID="txtName" runat="server" MaxLength="40" CssClass="form-control small"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row" style="display: none;">
                                <div class="col-sm-3">
                                    <label for="lblgender" class="form-label small">Gender</label>
                                    <asp:DropDownList ID="Ddl_vGender" runat="server" Width="98%" CssClass="form-select small">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="lblmobile" class="form-label small">Mobile Number</label>
                                    <asp:TextBox ID="txtMobile" runat="server" MaxLength="10" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-3 mt-sm-auto">
                                    <asp:Button ID="btnAdvSearch" runat="server" OnClientClick="return validateAdvSeachControl();" Text="Search" CssClass="btn btn-primary" OnClick="btnAdvSearch_Click" />&nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="BtnReset" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="BtnReset_Click" />
                                </div>
                            </div>
                            <div class="row" style="display: none;">
                                <div class="col-sm-3 ">
                                    <label for="Ddl_vDistrict" class="form-label small">District</label>
                                    <asp:DropDownList ID="Ddl_vDistrict" runat="server" Width="98%" CssClass="form-select small" OnSelectedIndexChanged="Ddl_vDistrict_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3 ">
                                    <label for="Ddl_vSubDistrict" class="form-label small">Sub District</label>
                                    <asp:DropDownList ID="Ddl_vSubDistrict" runat="server" Width="98%" CssClass="form-select small" OnSelectedIndexChanged="Ddl_vSubDistrict_SelectedIndexChanged" AutoPostBack="true">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="Ddl_vBlock" class="form-label small">Block</label>
                                    <asp:DropDownList ID="Ddl_vBlock" runat="server" Width="98%" CssClass="form-select small" OnSelectedIndexChanged="ddlTaluk_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                </div>

                                <div class="col-sm-3">
                                    <label for="Ddl_vVillage" class="form-label small">Village</label>
                                    <asp:DropDownList ID="Ddl_vVillage" runat="server" Width="98%" CssClass="form-select small"></asp:DropDownList>
                                </div>
                            </div>--%>
                        </div>
                    </div>
                </div>
                <div id="section3">
                    <%--<div class="formheader-mizoram" >Section 3</div>--%>
                    <div id="Div_MemberDetails" runat="server" class="container-fluid card" visible="false">
                        <div class="card-header row ">
                            <div class="col-sm-2">
                                <a>Member Details</a>
                            </div>
                            <div id="Div_VEnrollID" runat="server" class="col-sm-10 d-flex" visible="false">
                                <a class="form-label small" style="color: #BA4A00; font-weight: bold;">( Enrollment ID :</a>
                                <asp:Label ID="Lbl_VEnrollID" runat="server" MaxLength="50" CssClass="form-label small" Style="color: #BA4A00; font-weight: bold;"></asp:Label>
                                <a class="form-label small" style="color: #BA4A00; font-weight: bold;">)</a>
                            </div>
                        </div>
                        <div class="card-body" style="overflow-x: auto !important; max-height: 300px; overflow-y: scroll;">
                            <%--                            <div class="row" >--%>
                            <%--                        <div class="col-sm-12">
                            <asp:UpdatePanel ID="Upl_MemberDetails" runat="server" UpdateMode="Conditional">Ba
                                <ContentTemplate>--%>

                            <ajaxToolkit:ModalPopupExtender ID="MPE_ViewMember" runat="server"
                                BackgroundCssClass="modalBackground" RepositionMode="None" TargetControlID="Lbl_ViewMemberPopup"
                                PopupControlID="pnlMemberPopup" BehaviorID="GV_MemberDetails" PopupDragHandleControlID="GV_MemberDetails" />
                            <asp:Label ID="Lbl_ViewMemberPopup" runat="server" />

                            <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Button ID="btnUploadPhoto" runat="server" Text="Upload Photo" OnClick="btnUploadPhoto_Click" Style="display: none;" ClientIDMode="Static" />

                                    <ajaxToolkit:AsyncFileUpload
                                        ID="AsyncMemberFileUpload"
                                        runat="server"
                                        OnUploadedComplete="AsyncMemberFileUpload_UploadedComplete"
                                        OnClientUploadComplete="UploadComplete"
                                        UploadingBackColor="LightBlue"
                                        CompleteBackColor="LightGreen"
                                        ThrobberID="loader"
                                        Width="300px"
                                        Style="display: none;" />
                                    <asp:GridView ID="GV_MemberDetails" runat="server" Width="100%" CssClass="custom-grid display" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                        CaptionAlign="Left" OnRowCommand="GV_MemberDetails_RowCommand" OnRowDataBound="GV_MemberDetails_RowDataBound" AllowPaging="false" PageSize="5"
                                        OnPageIndexChanging="GV_MemberDetails_PageIndexChanging"
                                        DataKeyNames="ENROLLMENT_ID,OFF_ENROLLMENT_ID,MEMBER_ID,MEMBER_NAME,FATHER_NAME,GENDER_CODE,GENDER,Photo_File
                                        ,RELATION_CODE,RELATION,MOTHER_NAME,DOB,Photo,MOBILE_NO,AADHAAR_NO,FAMILY_ID,SOURCE_TYPE,SOURCE_ID,STATE_CODE,DISTRICT_CODE
                                        ,SUBDISTRICT_CODE,BLOCK_CODE,VILLAGE_CODE,ADDRESS,PINCODE,EKYC_STATUS,MUCHS_ID,PMJAY_ID,ABHA_ID,ENROLLMENT_STATUS,ENROLLMENT_BLOCKED,RATIONCARD_TYPE,RATIONCARD_NUMBER">
                                        <Columns>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    S.N.
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="ENROLLMENT_ID" HeaderText="Enrollment ID"></asp:BoundField>
                                            <%--<asp:BoundField DataField="MEMBER_ID" HeaderText="Member ID"></asp:BoundField>--%>
                                            <asp:ButtonField CommandName="View" DataTextField="MEMBER_ID" HeaderText="Member ID" ButtonType="Link" ItemStyle-CssClass="text-nowrap dynamic-width" />
                                            <asp:BoundField DataField="MEMBER_NAME" HeaderText="Member Name"></asp:BoundField>
                                            <asp:BoundField DataField="FATHER_NAME" HeaderText="Father/Spouse Name"></asp:BoundField>
                                            <asp:BoundField DataField="RELATION" HeaderText="Relation"></asp:BoundField>
                                            <asp:BoundField DataField="DOB" HeaderText="DOB (dd/mm/yyyy)"></asp:BoundField>
                                            <asp:BoundField DataField="GENDER" HeaderText="Gender"></asp:BoundField>
                                            <asp:BoundField DataField="MOBILE_NO" HeaderText="Mobile Number"></asp:BoundField>
                                            <asp:BoundField DataField="EKYC_STATUS" HeaderText="e-Kyc Status"></asp:BoundField>
                                            <asp:BoundField DataField="MUCHS_ID" HeaderText="MUHCS ID"></asp:BoundField>
                                            <asp:BoundField DataField="PMJAY_ID" HeaderText="PMJAY ID"></asp:BoundField>
                                            <asp:BoundField DataField="ABHA_ID" HeaderText="ABHA ID"></asp:BoundField>
                                            <%--<asp:BoundField DataField="SOURCE_TYPE" HeaderText="Source Type"></asp:BoundField>
                                            <asp:BoundField DataField="SOURCE_ID" HeaderText="Source ID"></asp:BoundField>
                                            <asp:BoundField DataField="Ration_Card_Type" HeaderText="RationCard Type"></asp:BoundField>
                                            <asp:BoundField DataField="FAMILY_ID" HeaderText="RationCard Number"></asp:BoundField>
                                            <asp:BoundField DataField="MOTHER_NAME" HeaderText="Mother Name"></asp:BoundField>                                            
                                            <asp:BoundField DataField="AGE" HeaderText="Age"></asp:BoundField>
                                            <asp:BoundField DataField="DISTRICT_CODE" HeaderText="District"></asp:BoundField>
                                            <asp:BoundField DataField="VILLAGE_CODE" HeaderText="Village"></asp:BoundField>
                                            <asp:BoundField DataField="ADDRESS" HeaderText="Address"></asp:BoundField>                                             
                                            <asp:BoundField DataField="AADHAAR_NO" HeaderText="Aadhaar Number"></asp:BoundField>
                                            <asp:BoundField DataField="Member_Address1" HeaderText="Address 1"></asp:BoundField>
                                            <asp:BoundField DataField="Member_Address2" HeaderText="Address 2"></asp:BoundField>
                                            <asp:BoundField DataField="BLOCK_CODE" HeaderText="Block"></asp:BoundField>
                                            <asp:BoundField DataField="PINCODE" HeaderText="Pin Code"></asp:BoundField>--%>
                                            <asp:TemplateField HeaderText="Member Photo" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="imgPhoto" runat="server" Width="25" Height="25" ImageUrl="~/images/ICONS/Icon_User1.png" CssClass="rounded-circle"
                                                        CommandName="SelectPhoto" Attributes='data-member-id="<%# Eval("MEMBER_ID") %>"' CommandArgument='<%# Container.DataItemIndex %>' OnClientClick="TriggerPhotoUpload(this); return false;" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:ButtonField CommandName="Change" Text="Update" HeaderText="Edit" ButtonType="Image" ItemStyle-HorizontalAlign="Center" ImageUrl="~/images/ICONS/Icon_Edit.png" ControlStyle-Height="25" />
                                            <asp:ButtonField CommandName="eKyc" Text="eKyc" HeaderText="e-Kyc" ButtonType="Image" ItemStyle-HorizontalAlign="Center" ImageUrl="~/images/ICONS/ekyc_unverified.png" ControlStyle-Height="25" HeaderStyle-CssClass="text-nowrap dynamic-width" />
                                            <asp:ButtonField CommandName="Abha" Text="Abha" HeaderText="ABHA Card" ButtonType="Image" ItemStyle-HorizontalAlign="Center" ImageUrl="~/images/ICONS/Icon_Abha.png" ControlStyle-Height="25" />
                                            <asp:ButtonField CommandName="Download" Text="Download" HeaderText="MUHCS Card" ButtonType="Image" ItemStyle-HorizontalAlign="Center" ImageUrl="~/images/ICONS/Icon_Download.png" ControlStyle-Height="25" />
                                            <asp:ButtonField CommandName="Refresh" Text="Refresh" HeaderText="Refresh" ButtonType="Button" Visible="false" />

                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>
                                </ContentTemplate>

                                <Triggers>
                                    <asp:PostBackTrigger ControlID="AsyncMemberFileUpload" />
                                    <asp:AsyncPostBackTrigger ControlID="btnUploadPhoto" />
                                </Triggers>
                            </asp:UpdatePanel>
                            <%--</ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="Btn_AddMemberPopup" />
                                    <asp:PostBackTrigger ControlID="Btn_AddMember" />
                                    <asp:PostBackTrigger ControlID="Btn_UpdateMember" />
                                    <asp:AsyncPostBackTrigger ControlID="GV_MemberDetails" />
                                </Triggers>
                            </asp:UpdatePanel>--%>
                            <%--</div>--%>
                        </div>
                    </div>
                </div>
                <div id="section41">
                    <%--<div class="formheader-mizoram" >Section 4 Submenu 1</div>--%>
                    <%--  <asp:UpdatePanel ID="Upl_PlanPayment" runat="server" UpdateMode="Conditional">
                <ContentTemplate>--%>
                    <div class="container-fluid row">
                        <div class="col-sm-2">
                            <div id="Div_OfflineEnrollID" runat="server" visible="false">
                                <label for="Txt_OfflineEnrollID" class="form-label small">Offline Enrollment ID</label>
                                <div class="input-prefix-container">
                                    <asp:Label ID="Off_Enroll_Prefix" runat="server" CssClass="input-prefix form-label small" Text="MU-"></asp:Label>
                                    <asp:TextBox ID="Txt_OfflineEnrollID" runat="server" MaxLength="6" CssClass="form-control small" onkeypress="return HandleNumberInput(event, this, 10);" onkeyup="return HandleNumberInput(event, this, 10);" onpaste="return HandleNumberInput(event, this, 10);" ondrop="return HandleNumberInput(event, this, 10);" OnTextChanged="Txt_OfflineEnrollID_TextChanged" AutoPostBack="true"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="col-sm-10">
                        </div>
                    </div>
                    <div id="Div_Plan" runat="server" visible="false" class="container-fluid card">
                        <div class="card-header">
                            <div class="col-sm-12"><a>Plan Details</a></div>
                        </div>
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="Ddl_PlanPolicy" class="form-label small">Policy Name<sup style="color: red;">*</sup></label>
                                    <asp:DropDownList ID="Ddl_PlanPolicy" runat="server" CssClass="form-select small" AutoPostBack="true" OnSelectedIndexChanged="Ddl_PlanPolicy_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="Ddl_PlanCategory" class="form-label small">Premium Plan<sup style="color: red;">*</sup></label>
                                    <asp:DropDownList ID="Ddl_PlanCategory" runat="server" CssClass="form-select small" AutoPostBack="true" OnSelectedIndexChanged="Ddl_PlanCategory_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="Ddl_PlanYear" class="form-label small">Premium Year<sup style="color: red;">*</sup></label>
                                    <asp:DropDownList ID="Ddl_PlanYear" runat="server" CssClass="form-select small" AutoPostBack="true" OnSelectedIndexChanged="Ddl_PlanYear_SelectedIndexChanged"></asp:DropDownList>
                                </div>
                                <%--<div class="col-sm-3 mt-auto">
   <asp:Button ID="Btn_GetPolicyDtls" runat="server" Text="Check Policy" CssClass="btn btn-primary"  />
</div>--%>
                            </div>
                            <div id="Div_PlanAmount" runat="server" visible="false" class="row">
                                <div class="col-sm-3">
                                    <label for="Lbl_PremiumAmount" class="form-label small">Premium Plan Amount</label>
                                    <asp:Label ID="Lbl_PremiumAmount" runat="server" CssClass="form-label-value small" Text="0.0"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="Lbl_DiscountAmount" class="form-label small">Discount Amount</label>
                                    <asp:Label ID="Lbl_DiscountAmount" runat="server" CssClass="form-label-value small" Text="0.0"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="Lbl_FinalPayableAmount" class="form-label small">Final Payable Amount</label>
                                    <asp:Label ID="Lbl_FinalPayableAmount" runat="server" CssClass="form-label-value small" Text="0.0"></asp:Label>
                                </div>
                                <asp:HiddenField ID="Hdn_Policy_Enroll_StartDate" runat="server" Value="" />
                                <asp:HiddenField ID="Hdn_Policy_Enroll_EndDate" runat="server" Value="" />
                            </div>
                            <%--<div class="row">

                                <div class="col-sm-6">
                                    <label for="Ddl_Plan" class="form-label small">Select Plan<sup style="color: red;">*</sup></label>
                                    <asp:RadioButtonList ID="Ddl_Plan" runat="server" CssClass="form-check-radio small" AutoPostBack="true" OnSelectedIndexChanged="Ddl_Plan_SelectedIndexChanged">
                                        <asp:ListItem Value="G" Text="General Premium of INR 2,500 for General ward."></asp:ListItem>
                                        <asp:ListItem Value="S" Text="Standard Premium of INR 5,000 for Semi-private."></asp:ListItem>
                                        <asp:ListItem Value="P" Text="Private Premium of INR 10,000 for Private."></asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-sm-6">
                                    <div class="col-sm-6" id="Div_PaymentMode" runat="server" style="display: none;">
                                        <label id="Lbl_PaymentMode" for="Rbl_PaymentMode" class="form-label small">Payment Mode<sup style="color: red;">*</sup></label>
                                        <asp:RadioButtonList ID="Rbl_PaymentMode" runat="server" CssClass="form-check-radio small">
                                            <asp:ListItem Value="Q" Text="QR Code"></asp:ListItem>
                                            <asp:ListItem Value="U" Text="UPI"></asp:ListItem>
                                            <asp:ListItem Value="C" Text="Cash"></asp:ListItem>
                                            <asp:ListItem Value="W" Text="WAIVE OFF"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>--%>

                            <%--<asp:DropDownList ID="Ddl_Plan" runat="server" CssClass="form-select small">
                        <asp:ListItem Value="G" Text="General"></asp:ListItem>
                        <asp:ListItem Value="S" Text="Standard"></asp:ListItem>
                        <asp:ListItem Value="P" Text="Private"></asp:ListItem>
                    </asp:DropDownList>--%>
                            <div class="row">
                                <div class="col-sm-12 text-align-center" id="Div_PayPremium" runat="server" style="display: none;">
                                    <asp:Button ID="Btn_PayPremium" runat="server" Text="Proceed" CssClass="btn btn-primary" OnClick="Btn_PayPremium_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="Div_PaymentDetails" runat="server" class="card" style="display: none;">
                        <div class="card-header">
                            <div class="row">
                                <div class="col-sm-12"><a>Payment Details</a></div>
                            </div>
                        </div>
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-12">
                                    <table style="width: 100%">

                                        <tr>
                                            <td class="w-25 form-label small">UTR Number</td>
                                            <td class="w-25">:
                                                <asp:Label ID="Lbl_UTRNumber" runat="server" CssClass="form-label small"></asp:Label>
                                            </td>
                                            <td class="w-25 form-label  small">Payment Date</td>
                                            <td class="w-25">:
                                                <asp:Label ID="Lbl_PaymentDate" runat="server" CssClass="form-label small"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td class="w-25 form-label small">Amount</td>
                                            <td class="w-25">:
                                                <asp:Label ID="Lbl_PaymentAmount" runat="server" CssClass="form-label small"></asp:Label></td>
                                            <td class="w-25 form-label small">Debited From</td>
                                            <td class="w-25">:
                                                <asp:Label ID="Lbl_DebitedFrom" runat="server" CssClass="form-label small"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td class="w-25 form-label small">Plan</td>
                                            <td class="w-25">:
                                                <asp:Label ID="Lbl_PlanSelected" runat="server" CssClass="form-label small"></asp:Label>
                                            </td>
                                            <td class="w-25 form-label small">
                                                <span id="span_DownloadPaymentText">Payment Receipt</span>
                                            </td>
                                            <td class="w-25">
                                                <div class="d-flex">
                                                    :&nbsp;
                                                    <%--<asp:ImageButton ID="Btn_DownloadPaymentDtls" runat="server" ImageUrl="~/images/ICONS/Icon_FileDownload.png" CssClass="btn btn-primary" AlternateText="Download" Height="25" ToolTip="Download Payment Receipt" OnClick="Btn_DownloadPaymentDtls_Click" />--%>
                                                    <asp:LinkButton ID="Btn_DownloadPaymentDtls" runat="server" CssClass="btn-link" Text="Download" ToolTip="Download Payment Receipt" OnClick="Btn_DownloadPaymentDtls_Click" />

                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div id="Div_AuditTrial" runat="server" class="card" style="display: none;">
                        <div class="card-header">
                            <div class="row">
                                <div class="col-sm-12"><a>Audit Trial</a></div>
                            </div>
                        </div>
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-12">
                                    <table style="width: 100%">
                                        <tr>
                                            <td class="w-10 form-label small">User ID</td>
                                            <td class="w-10">:
                                                <asp:Label ID="Lbl_AT_UserID" runat="server" CssClass="form-label small"></asp:Label>
                                            </td>
                                            <td class="w-10 form-label small">Time Stamp</td>
                                            <td class="w-10">:
                                                <asp:Label ID="Lbl_AT_TimeStamp" runat="server" CssClass="form-label small"></asp:Label></td>
                                            <td class="w-10 form-label small">IP Address</td>
                                            <td class="w-10">:
                                                <asp:Label ID="Lbl_AT_IPAddress" runat="server" CssClass="form-label small"></asp:Label></td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                    <%--</ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="Btn_PayPremium" />
                </Triggers>
            </asp:UpdatePanel>--%>
                </div>
                <div id="section42">
                    <%--<div class="formheader-mizoram" >Section 4 Submenu 2</div>--%>
                    <div class="row">
                        <div class="col-sm-12 text-align-center">
                            <asp:Button ID="BtnSave" runat="server" Text="Submit" CssClass="btn btn-primary" OnClick="BtnSave_OnClick" Visible="false" />
                            <asp:Button ID="BtnUpdate" runat="server" Text="Update" CssClass="btn btn-primary" OnClick="BtnUpdate_Click" Visible="false" />
                        </div>
                    </div>
                </div>
                <asp:Panel ID="pnlMemberPopup" runat="server" CssClass="modelpopup w40p" HorizontalAlign="Left" Style="display: none; text-align: left; height: auto; width: 80%; position: absolute; top: -10px; left: 50%; transform: translate(0%, -15%); z-index: 100001; border: none;">
                    <asp:UpdatePanel ID="Upl_MemberModel" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>

                            <div id="Div_MemberDtls_PopUp" runat="server" visible="true" class="container-fluid card">
                                <div class="card-header">
                                    <a>Basic Details</a>
                                </div>
                                <div class="card-body">
                                    <asp:HiddenField ID="Hdn_Member_Seq_ID" runat="server" />
                                    <asp:HiddenField ID="Hdn_Member_Reg_No" runat="server" />
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="Txt_FamilyID" class="form-label small">Family ID<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="Txt_FamilyID" runat="server" CssClass="form-control small" onkeyup="showMe(this,event)" MaxLength="30"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Txt_MemberID" class="form-label small">Reference ID<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="Txt_MemberID" runat="server" CssClass="form-control small" MaxLength="15"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Txt_MemberName_Add" class="form-label small">Name<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="Txt_MemberName_Add" runat="server" onkeypress="return NameTextValidate(event);" onkeyup="return NameTextValidate(event);" onpaste="return NameTextValidate(event);" ondrop="return NameTextValidate(event);" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Ddl_Gender" class="form-label small">Gender<sup style="color: red;">*</sup></label>
                                            <asp:DropDownList ID="Ddl_Gender" runat="server" CssClass="form-select small">
                                            </asp:DropDownList>
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="Txt_FatherSpouse" class="form-label small">Father/Spouse Name<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="Txt_FatherSpouse" runat="server" onkeypress="return NameTextValidate(event);" onkeyup="return NameTextValidate(event);" onpaste="return NameTextValidate(event);" ondrop="return NameTextValidate(event);" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Txt_MotherName" class="form-label small">Mother Name</label>
                                            <asp:TextBox ID="Txt_MotherName" runat="server" onkeypress="return NameTextValidate(event);" onkeyup="return NameTextValidate(event);" onpaste="return NameTextValidate(event);" ondrop="return NameTextValidate(event);" MaxLength="50" Width="98%" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Ddl_Relation" class="form-label small">Relation<sup style="color: red;">*</sup></label>
                                            <asp:DropDownList ID="Ddl_Relation" runat="server" CssClass="form-select small">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Txt_DOB" class="form-label small">DOB<sup style="color: red;">*</sup></label>
                                            <div id="Div_DOB" runat="server" class="input-group-row">
                                                <asp:TextBox ID="Txt_DOB" runat="server" MaxLength="10" Width="98%" CssClass="form-control small" onkeydown="return false;" onpaste="return false;" ondrop="return false;" onfocus="this.blur();"></asp:TextBox>
                                                <a id="anchor3x"
                                                    onclick="
    var txtBox = document.getElementById('<%= Txt_DOB.ClientID %>');
    if (txtBox.disabled) {
        return false; // Don't open calendar if disabled
    }
    cal1x.select(txtBox, 'anchor3x', 'dd/MM/yyyy');
    positionTestDiv();
    return false;"
                                                    <%--onclick="cal1x.select(document.getElementById('<%=Txt_DOB.ClientID%>'),'anchor3x','dd/MM/yyyy');positionTestDiv(); return false;"--%>>
                                                    <img alt="" src="../images/calendar.jpg" height="25" width="25" /></a>
                                            </div>
                                            <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff; z-index: 9999;" ondeactivate='date1()'></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="Txt_AadhaarNumber_Add" class="form-label small">Aadhaar Number<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="Txt_AadhaarNumber_Add" runat="server" onkeypress="return HandleNumberInput(event, this, 12);" onkeyup="return HandleNumberInput(event, this, 12);" onpaste="return HandleNumberInput(event, this, 12);" ondrop="return HandleNumberInput(event, this, 12);" MaxLength="12" Width="98%" CssClass="form-control small" OnTextChanged="Txt_AadhaarNumber_Add_TextChanged" AutoPostBack="true"></asp:TextBox>
                                            <asp:Literal ID="ltlAadhaarJS" runat="server" EnableViewState="false"></asp:Literal>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Txt_MobileNumber" class="form-label small">Mobile Number<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="Txt_MobileNumber" runat="server" onkeypress="return HandleNumberInput(event, this, 10);" onkeyup="return HandleNumberInput(event, this, 10);" onpaste="return HandleNumberInput(event, this, 10);" ondrop="return HandleNumberInput(event, this, 10);" MaxLength="10" Width="98%" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div id="Div_RationCardType" runat="server" class="col-sm-3">
                                            <label for="Ddl_RationCardType" class="form-label small">Ration Card Type</label>
                                            <asp:DropDownList ID="Ddl_RationCardType" runat="server" CssClass="form-select small">
                                            </asp:DropDownList>
                                        </div>
                                        <div id="Div_RationCardNumber" runat="server" class="col-sm-3">
                                            <label for="Txt_RationCardNumber" class="form-label small">Ration Card Number</label>
                                            <asp:TextBox ID="Txt_RationCardNumber" runat="server" onkeypress="return HandleNumberInput(event, this, 12);" onkeyup="return HandleNumberInput(event, this, 12);" onpaste="return HandleNumberInput(event, this, 12);" ondrop="return HandleNumberInput(event, this, 12);" MaxLength="12" Width="98%" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3" style="display: none;">
                                            <%--<label for="Ddl_SourceType" class="form-label small">Source Type<sup style="color: red;">*</sup></label>
                                            <asp:DropDownList ID="Ddl_SourceType" runat="server" CssClass="form-select small">
                                            </asp:DropDownList>--%>
                                        </div>
                                        <div class="col-sm-3" style="display: none;">
                                            <label for="lblRelationwithPolicy" class="form-label small">Age<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="Txt_Age" runat="server" MaxLength="3" Width="98%" CssClass="form-control small"></asp:TextBox>
                                        </div>

                                    </div>
                                    <%--                                    <div class="row" style="display: none;">
                                        <div class="col-sm-6">
                                            <label for="TxtAddress_1" class="form-label small">Address 2</label>
                                            <asp:TextBox ID="TxtAddress_1" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-6">
                                            <label for="TxtAddress_2" class="form-label small">Address 3</label>
                                            <asp:TextBox ID="TxtAddress_2" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>--%>
                                    <div class="row">
                                        <div id="Div_District" runat="server" class="col-sm-3">
                                            <label for="DdlDistrict" id="LblDistrict" runat="server" class="form-label small">District<sup style="color: red;">*</sup></label>
                                            <asp:DropDownList ID="DdlDistrict" runat="server" OnSelectedIndexChanged="DdlDistrict_SelectedIndexChanged" AutoPostBack="true" CssClass="form-select small">
                                            </asp:DropDownList>
                                            <asp:Label ID="LblDistrict_V" runat="server"></asp:Label>
                                        </div>
                                        <div id="Div_SubDistrict" runat="server" class="col-sm-3">
                                            <label for="DdlSubDistrict" id="Label1" runat="server" class="form-label small">Sub District<sup style="color: red;">*</sup></label>
                                            <asp:DropDownList ID="DdlSubDistrict" runat="server" OnSelectedIndexChanged="DdlSubDistrict_SelectedIndexChanged" AutoPostBack="true" CssClass="form-select small">
                                            </asp:DropDownList>
                                            <asp:Label ID="Label3" runat="server"></asp:Label>
                                        </div>
                                        <div id="Div_Block" runat="server" class="col-sm-3">
                                            <label for="lblAddressTamil" class="form-label small">Block<sup style="color: red;">*</sup></label>
                                            <asp:UpdatePanel ID="Upl_Block" UpdateMode="Conditional" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="DdlBlock" runat="server" CssClass="form-select small"></asp:DropDownList>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="ddlDistrict" />
                                                    <asp:AsyncPostBackTrigger ControlID="Ddl_PlanPolicy" />
                                                    <asp:AsyncPostBackTrigger ControlID="Ddl_PlanCategory" />
                                                    <asp:AsyncPostBackTrigger ControlID="Txt_AadhaarNumber_Add" EventName="TextChanged" />
                                                </Triggers>

                                            </asp:UpdatePanel>
                                            <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel6">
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
                                        <div id="Div_Village" runat="server" class="col-sm-3">
                                            <label for="lblAddressTamil" class="form-label small">Village<sup style="color: red;">*</sup></label>
                                            <asp:UpdatePanel ID="UpdatePanel6" UpdateMode="Conditional" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlVillage" runat="server" CssClass="form-select small"></asp:DropDownList>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="ddlDistrict" />
                                                </Triggers>
                                            </asp:UpdatePanel>
                                            <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel6">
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
                                    <div class="row">
                                        <div id="Div_Address" runat="server" class="col-sm-9">
                                            <label for="TxtAddress" class="form-label small">Address<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="TxtAddress" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div id="Div_PINCode" runat="server" class="col-sm-3">
                                            <label for="Txt_PINCode" class="form-label small">PIN Code<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="Txt_PINCode" runat="server" onkeypress="return HandleNumberInput(event, this, 6);" onkeyup="return HandleNumberInput(event, this, 6);" onpaste="return HandleNumberInput(event, this, 6);" ondrop="return HandleNumberInput(event, this, 6);" MaxLength="6" Width="98%" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div id="Div_Attachment_PopUp" runat="server" visible="false" class="container-fluid p5px">
                                        <%-- <div class="card-header">
                                            <a>Attachment Detail</a>
                                        </div>--%>
                                        <div class="card-body">
                                            <div class="row card-header">
                                                <div class="col-sm-3"><a>Attachment Detail</a></div>
                                                <div class="col-sm-9">
                                                    <asp:Label ID="lblupl_1" CssClass="form-label small" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-sm-3">
                                                    <label for="lblBoradName" class="form-label small">Document Type<sup style="color: red;">*</sup></label>
                                                    <asp:DropDownList ID="Ddl_DocumentType" runat="server" CssClass="form-select small"></asp:DropDownList>
                                                </div>
                                                <div class="col-sm-3">
                                                    <label for="lblemail" class="form-label small">Upload File</label>
                                                    <asp:FileUpload ID="Fu_MemberDocument" CssClass="form-control small" runat="server" />
                                                    <asp:FileUpload ID="FileUpload1" CssClass="form-control small" runat="server" Visible="false" />
                                                    <asp:LinkButton ID="lblPhoto" CssClass="btn-link small" runat="server" OnClick="lbFile1_Click"></asp:LinkButton>
                                                </div>
                                                <div class="col-sm-4">
                                                    <label for="Txt_AttachmentRemarks" class="form-label small">Remarks</label>
                                                    <asp:TextBox ID="Txt_AttachmentRemarks" runat="server" TextMode="MultiLine" Rows="2" MaxLength="250" CssClass="form-control-multi small"></asp:TextBox>
                                                </div>
                                                <div class="col-sm-2 mt-sm-auto">
                                                    <asp:Button ID="Btn_UploadMember" runat="server" Text="Upload" CssClass="btn btn-primary" OnClientClick="return MemberPopUp_File_Validation();" OnClick="Btn_UploadMember_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div id="Div_Attachment_PopUpGrid" runat="server" class="container-fluid p5px">
                                        <div class="card-body">
                                            <div class="row" style="overflow-x: auto !important;">
                                                <div class="col-sm-12">
                                                    <asp:ObjectDataSource ID="ObjectDataSource3" runat="server" />
                                                    <%--<asp:UpdatePanel ID="Upl_MemberAttachment" runat="server" UpdateMode="Conditional">
                                                                <ContentTemplate>--%>
                                                    <asp:GridView CssClass="custom-grid display" ID="Grd_MemberAttachment" runat="server" Width="100%"
                                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left"
                                                        DataKeyNames="CategoryType,FileName,FileType,Filepath,FileSize,FileComments" ShowHeader="true"
                                                        OnRowDataBound="Grd_MemberAttachment_RowDataBound" OnRowCommand="Grd_MemberAttachment_RowCommand">
                                                        <Columns>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    No
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <%# Container.DataItemIndex + 1 %>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="CategoryType" HeaderText="Document Type"></asp:BoundField>
                                                            <asp:BoundField DataField="FileName" HeaderText="Document Name"></asp:BoundField>
                                                            <asp:BoundField DataField="FileType" HeaderText="File Type"></asp:BoundField>
                                                            <%--<asp:BoundField DataField="FileSize" HeaderText="Document Size"></asp:BoundField>--%>
                                                            <%-- <asp:BoundField DataField="FileComments" HeaderText="Remarks"></asp:BoundField>--%>
                                                            <asp:TemplateField HeaderText="View">
                                                                <ItemTemplate>
                                                                    <asp:ImageButton ID="btnView" runat="server" CommandName="Download"
                                                                        ImageUrl="~/images/ICONS/download_009.png"
                                                                        Width="30px" Height="30px"
                                                                        CommandArgument='<%# Container.DataItemIndex %>' ToolTip="Download Attachment" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <%--<asp:ButtonField CommandName="View" Text="View" HeaderText="View" ButtonType="Image" ImageUrl="~/images/ICONS/Icon_View.png" />--%>
                                                            <%--<asp:ButtonField CommandName="Delete" Text="Delete" HeaderText="Delete" ButtonType="Image" ImageUrl="~/images/ICONS/Icon_Delete.png" />--%>
                                                        </Columns>
                                                        <HeaderStyle CssClass="form-label small" />
                                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                                    </asp:GridView>
                                                    <%--</ContentTemplate>
                                                                <Triggers>
                                                                    <asp:AsyncPostBackTrigger ControlID="Btn_AddMember" />
                                                                    <asp:AsyncPostBackTrigger ControlID="Btn_UpdateMember" />
                                                                    <asp:AsyncPostBackTrigger ControlID="Btn_CloseMemberPopup" />
                                                                </Triggers>
                                                            </asp:UpdatePanel>--%>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12 text-align-center">
                                            <asp:Button ID="Btn_AddMember" runat="server" Text="Save" CssClass="btn btn-primary" OnClientClick="return MemberPopUp_Validation();" OnClick="Btn_AddMember_Click" />
                                            <asp:Button ID="Btn_UpdateMember" runat="server" Text="Update" CssClass="btn btn-primary" OnClientClick="return MemberPopUp_Validation();" OnClick="Btn_UpdateMember_Click" Visible="false" />
                                            <asp:Button ID="Btn_CloseMemberPopup" runat="server" Text="Close" CssClass="btn btn-secondary" OnClick="Btn_CloseMemberPopup_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>


                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="Btn_UploadMember" />
                            <asp:PostBackTrigger ControlID="Btn_AddMember" />
                            <asp:PostBackTrigger ControlID="Btn_UpdateMember" />
                            <asp:PostBackTrigger ControlID="Btn_CloseMemberPopup" />

                        </Triggers>
                    </asp:UpdatePanel>
                    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender3" runat="server" TargetControlID="Upl_MemberModel">
                        <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
            <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
                    </ajaxToolkit:UpdatePanelAnimationExtender>
                </asp:Panel>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="Rbl_Type" />
                <asp:PostBackTrigger ControlID="Btn_AddMemberPopup" />
                <%--<asp:AsyncPostBackTrigger ControlID="modlpopup_upload" />   --%>
                <%--<asp:AsyncPostBackTrigger ControlID="Rbl_RationCardHolder" />--%>
                <%--<asp:AsyncPostBackTrigger ControlID="btnAdvSearch" />--%>
                <asp:AsyncPostBackTrigger ControlID="BtnSave" />
                <asp:AsyncPostBackTrigger ControlID="BtnUpdate" />
                <%-- <asp:AsyncPostBackTrigger ControlID="Ddl_Plan" />--%>
                <asp:AsyncPostBackTrigger ControlID="Btn_PayPremium" />
                <asp:PostBackTrigger ControlID="Btn_AddMember" />
                <asp:PostBackTrigger ControlID="Btn_UpdateMember" />
                <%--<asp:PostBackTrigger ControlID="btnUploadPhoto" />--%>
                <asp:AsyncPostBackTrigger ControlID="btnHiddenUpload" />
                <asp:PostBackTrigger ControlID="Btn_DownloadPaymentDtls" />

            </Triggers>
        </asp:UpdatePanel>
    </div>
    <asp:UpdatePanel ID="Upl_eKycPopup" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Button ID="btn_ekycprocess" runat="server" Style="display: none;" />
            <ajaxToolkit:ModalPopupExtender ID="MPE_eKyc" runat="server"
                BackgroundCssClass="modalBackground" RepositionMode="None" TargetControlID="btn_ekycprocess"
                PopupControlID="pnleKycPopup" CancelControlID="btn_eKyc_Close" />
            <asp:Panel ID="pnleKycPopup" runat="server" CssClass="modelpopup w40p" HorizontalAlign="Left"
                Style="display: none; text-align: left; top: 100px; height: auto; position: absolute; transform: translate(0%, -15%); border: none; overflow: hidden;">
                <div id="Div_eKyc_PopUp" runat="server" visible="true" class="container-fluid card" style="max-height: 90vh; overflow-y: auto;">
                    <div class="card-header">
                        Online e-Kyc Verification                            
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-6">
                                <label for="Fu_Aadhaar_Front" class="form-label small">Upload Aadhaar Front Side<sup style="color: red;">*</sup></label>
                                <asp:FileUpload ID="Fu_Aadhaar_Front" CssClass="form-control small" runat="server" />
                            </div>
                            <div class="col-sm-6">
                                <label for="Fu_Aadhaar_Back" class="form-label small">Upload Aadhaar Back Side<sup style="color: red;">*</sup></label>
                                <asp:FileUpload ID="Fu_Aadhaar_Back" CssClass="form-control small" runat="server" />
                            </div>
                        </div>
                        <div class="row mt-3">
                            <div class="col-sm-12 text-align-center">
                                <asp:Button ID="Btn_eKycSubmit" runat="server" Text="Proceed" CssClass="btn btn-primary" OnClientClick="return ShowHide_Btn_eKycSubmit('H');" OnClick="Btn_eKycSubmit_Click" />
                                <asp:Button ID="Btn_eKycSuccess" runat="server" Text="Approve Manually (For Testing Purpose Only)" CssClass="btn btn-primary" OnClick="Btn_eKycSuccess_Click" Visible="false" />
                                <asp:Button ID="Btn_eKycFailed" runat="server" Text="e-Kyc Failed" CssClass="btn btn-primary" OnClick="Btn_eKycFailed_Click" Visible="false" />
                                <asp:Button ID="btn_eKyc_Close" runat="server" Text="Close" CssClass="btn btn-secondary" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="Btn_eKycSubmit" />
            <asp:PostBackTrigger ControlID="Btn_eKycSuccess" />
            <asp:PostBackTrigger ControlID="Btn_eKycFailed" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <br />
    <br />
    <br />
    <br />

    <div style="display: none;">
        <table style="width: 100%" class="content">
            <tr style="display: none">
                <td class="contentField" style="width: 25%">
                    <asp:Label ID="LblBranchZoneH" runat="server">Branch Zone/Project Office</asp:Label><sup style="color: red;">*</sup></td>
                <td style="width: 25%">
                    <asp:DropDownList ID="DdlBranchZone" runat="server" Width="98%" OnSelectedIndexChanged="DdlBranchZone_OnSelectedIndexChanged" CssClass="content" AutoPostBack="true">
                    </asp:DropDownList>
                </td>
                <td class="contentField" style="width: 25%; display: none">
                    <asp:Label ID="LblBranchNameH" runat="server">Branch Name/Circle</asp:Label><sup style="color: red;">*</sup></td>
                <td style="width: 25%; display: none">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:DropDownList ID="DdlBranch" runat="server" Width="98%" OnSelectedIndexChanged="DdlBranch_OnSelectedIndexChanged" CssClass="content" AutoPostBack="true">
                            </asp:DropDownList>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="DDLBranchZone" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr class="contentBack" style="display: none">
                <td class="contentField">Agent Name<sup style="color: red;">*</sup></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:DropDownList ID="Ddlagent" runat="server" Width="98%" CssClass="content" onchange="GetAgentMobile();">
                            </asp:DropDownList>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="DdlBranch" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td class="contentField">Agent Mobile</td>
                <td>
                    <asp:TextBox ID="TxtAgentMob" runat="server" MaxLength="15" Width="98%" ReadOnly="true"></asp:TextBox></td>
            </tr>



            <tr style="display: none">
                <td class="contentField">Member Secondary Email Id</td>
                <td>
                    <asp:TextBox ID="TxtWeb" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
                <td></td>
                <td></td>
            </tr>


            <tr class="contentBack" style="display: none">
                <td class="contentField">Ins.Company<sup style="color: red;">*</sup></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:DropDownList ID="DdlInscomp" runat="server" Width="98%" CssClass="content" OnSelectedIndexChanged="DdlInscomp_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                        </ContentTemplate>
                        <Triggers>
                            <%--<asp:asyncPostBackTrigger ControlID="DdlBranchZone" /> --%>
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td class="contentField">Policy Sum Assured<sup style="color: red;">*</sup></td>
                <td>
                    <asp:TextBox ID="TxtSumAssured" runat="server" MaxLength="10" Width="98%"></asp:TextBox></td>
            </tr>
            <tr style="display: none">
                <td class="contentField">Member Type<sup style="color: red;">*</sup></td>
                <td>
                    <asp:RadioButtonList ID="RblMemType" runat="server" CellPadding="10" CssClass="form-check" RepeatDirection="Horizontal">
                        <asp:ListItem Selected="True" Value="0">Retail</asp:ListItem>
                        <asp:ListItem Value="2">Government</asp:ListItem>
                    </asp:RadioButtonList></td>
                <td class="contentField" style="display: none">Corporate</td>
                <td>
                    <asp:DropDownList ID="DdlCorporate" runat="server" Width="98%" CssClass="content" Visible="false">
                    </asp:DropDownList></td>
            </tr>

            <tr style="display: none">
                <td class="contentField">
                    <asp:Label ID="lblInscomp" runat="server">Policy Type</asp:Label>
                    <sup style="color: red;">*</sup></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:DropDownList ID="DdlPolicyType" runat="server" Width="98%" CssClass="content">
                            </asp:DropDownList>
                            <input type="hidden" id="txtexpired" runat="server" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="DdlInscomp" />
                        </Triggers>
                    </asp:UpdatePanel>

                </td>
                <td class="contentField" visible="false">
                    <asp:Label ID="Label2" runat="server" Visible="false">Employee No.</asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="TxtEmpNo" runat="server" MaxLength="10" Width="98%" Visible="false"></asp:TextBox>
                </td>
            </tr>
            <tr class="contentBack" style="display: none">
                <td class="contentField">Policy Start Date<sup style="color: red;">*</sup></td>
                <td>
                    <input id="txtFromDate" runat="server" style="width: 121px" maxlength="10" type="text" enableviewstate="true" />

                </td>
                <td class="contentField">Policy Closure Date<sup style="color: red;">*</sup></td>
                <td>
                    <input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
                    <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                        <img alt="" src="../images/calendar.jpg" /></a>
                </td>
            </tr>
            <tr style="display: none">
                <td class="contentField">First Premium Paid Date<sup style="color: red;">*</sup></td>
                <td>
                    <input id="TxtPaidDate" runat="server" style="width: 121px" maxlength="10" type="text" enableviewstate="true" />
                    <a id="anchor5x" onclick="cal1x.select(document.getElementById('<%=TxtPaidDate.ClientID%>'),'anchor5x','dd/MM/yyyy'); return false;">
                        <img alt="" src="../images/calendar.jpg" /></a>

                </td>
                <td class="contentField">Premium Frequency</td>
                <td>
                    <asp:DropDownList ID="DdlFrequency" runat="server" CssClass="content">
                        <asp:ListItem>Monthly</asp:ListItem>
                        <asp:ListItem>Quarterly</asp:ListItem>
                        <asp:ListItem>Half Yearly</asp:ListItem>
                        <asp:ListItem>Yearly</asp:ListItem>
                        <asp:ListItem>One Time</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr class="contentBack" style="display: none">
                <td class="contentField">Policy Remarks</td>
                <td colspan="3">
                    <asp:TextBox ID="TxtPolRemark" runat="server" MaxLength="2000" Width="99%" TextMode="MultiLine" Rows="4"></asp:TextBox></td>
            </tr>
            <tr style="display: none">
                <td colspan="4" class="gridheader">Member Medical Information</td>
            </tr>
            <tr class="contentBack" style="display: none">
                <td class="contentbold">Blood Group</td>
                <td>
                    <asp:DropDownList ID="DDLBloodGroup" runat="server" CssClass="contents">
                    </asp:DropDownList>
                </td>
                <td class="contentField">Identification Marks
                </td>
                <td>
                    <asp:TextBox ID="Iremarks" runat="server" MaxLength="300" Width="98%" TextMode="MultiLine"></asp:TextBox>
                </td>
            </tr>
            <tr class="headerContent2" style="display: none">
                <td colspan="2">Pre-Existing Diseases/Past History</td>
                <td colspan="2">Since When & Remarks</td>
            </tr>
            <tr class="contentBack" style="display: none">
                <td class="contentField">Hyper Tension</td>
                <td>
                    <asp:RadioButtonList ID="RbHT" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem>Yes</asp:ListItem>
                        <asp:ListItem>No</asp:ListItem>
                        <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtHTYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Years
                <asp:TextBox ID="txtHTMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Months
 <asp:TextBox ID="TxtHT" runat="server" MaxLength="300" Width="68%"></asp:TextBox>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server"
                        TargetControlID="TxtHT"
                        WatermarkText="If Yes, Since When & Remarks"
                        WatermarkCssClass="watermarked" />
                </td>
            </tr>
            <tr class="contents" style="display: none">
                <td class="contentField">Diabetic</td>
                <td>
                    <asp:RadioButtonList ID="RbDiabetic" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem>Yes</asp:ListItem>
                        <asp:ListItem>No</asp:ListItem>
                        <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtDiabeticYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Years
                <asp:TextBox ID="txtDiabeticMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Months
 <asp:TextBox ID="TxtDiabetic" runat="server" MaxLength="185" Width="68%"></asp:TextBox>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="TxtDiabetic" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                </td>
            </tr>
            <tr class="contentBack" style="display: none">
                <td class="contentField">Heart</td>
                <td>
                    <asp:RadioButtonList ID="RbHeart" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem>Yes</asp:ListItem>
                        <asp:ListItem>No</asp:ListItem>
                        <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                    </asp:RadioButtonList>

                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtHEARTYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Years
                <asp:TextBox ID="txtHEARTMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Months
                <asp:TextBox ID="TxtHeart" runat="server" MaxLength="185" Width="68%"></asp:TextBox>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="TxtHeart" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                </td>
            </tr>
            <tr class="contents" style="display: none">
                <td class="contentField">COPD</td>
                <td>
                    <asp:RadioButtonList ID="RbCOPD" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem>Yes</asp:ListItem>
                        <asp:ListItem>No</asp:ListItem>
                        <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtCOPDYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Years
                <asp:TextBox ID="txtCOPDMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Months
 <asp:TextBox ID="TxtCOPD" runat="server" MaxLength="185" Width="68%"></asp:TextBox>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender16" runat="server" TargetControlID="TxtCOPD" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                </td>
            </tr>
            <tr class="contentBack" style="display: none">
                <td class="contentField">S.T.D./HIV</td>
                <td>
                    <asp:RadioButtonList ID="RbSTD" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem>Yes</asp:ListItem>
                        <asp:ListItem>No</asp:ListItem>
                        <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                    </asp:RadioButtonList>

                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtHIVYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Years
                <asp:TextBox ID="txtHIVMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Months 
 <asp:TextBox ID="TxtSTD" runat="server" MaxLength="185" Width="68%"></asp:TextBox>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server" TargetControlID="TxtSTD" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                </td>
            </tr>
            <tr class="contents" style="display: none">
                <td class="contentField">Bronchail Asthama</td>
                <td>
                    <asp:RadioButtonList ID="RbAsthama" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem>Yes</asp:ListItem>
                        <asp:ListItem>No</asp:ListItem>
                        <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                    </asp:RadioButtonList>

                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtASThYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Years
                <asp:TextBox ID="txtASThMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Months
 <asp:TextBox ID="TxtAsthama" runat="server" MaxLength="185" Width="68%"></asp:TextBox>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="TxtAsthama" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                </td>
            </tr>
            <tr class="contentBack" style="display: none">
                <td class="contentField">Epilepsy</td>
                <td>
                    <asp:RadioButtonList ID="RadEpilepsy" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem>Yes</asp:ListItem>
                        <asp:ListItem>No</asp:ListItem>
                        <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                    </asp:RadioButtonList>

                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtEpiYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Years
                <asp:TextBox ID="txtEpiMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Months
  <asp:TextBox ID="TxtEpilepsy" runat="server" MaxLength="185" Width="68%"></asp:TextBox>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtEpilepsy" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                </td>
            </tr>
            <tr class="contents" style="display: none">
                <td class="contentField">Cancer</td>
                <td>
                    <asp:RadioButtonList ID="RadCancer" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem>Yes</asp:ListItem>
                        <asp:ListItem>No</asp:ListItem>
                        <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                    </asp:RadioButtonList>

                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtCanYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Years
                <asp:TextBox ID="txtCanMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Months
  
 <asp:TextBox ID="TxtCancer" runat="server" MaxLength="185" Width="68%"></asp:TextBox>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender23" runat="server" TargetControlID="TxtCancer" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                </td>
            </tr>
            <tr class="contentBack" style="display: none">
                <td class="contentField">Arthritis</td>
                <td>
                    <asp:RadioButtonList ID="RadArthritis" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem>Yes</asp:ListItem>
                        <asp:ListItem>No</asp:ListItem>
                        <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                    </asp:RadioButtonList>

                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtArtYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Years
                <asp:TextBox ID="txtArtMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Months
  
 <asp:TextBox ID="TxtArthritis" runat="server" MaxLength="185" Width="68%"></asp:TextBox>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender24" runat="server" TargetControlID="TxtArthritis" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                </td>
            </tr>
            <tr class="contents" style="display: none">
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
            <tr class="contentBack" style="display: none">
                <td class="contentField">Other Diseases</td>
                <td>
                    <asp:RadioButtonList ID="RbDiseases" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem>Yes</asp:ListItem>
                        <asp:ListItem>No</asp:ListItem>
                        <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                    </asp:RadioButtonList>

                </td>
                <td colspan="2">
                    <asp:TextBox ID="txtothYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Years
                <asp:TextBox ID="txtothMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Months
 <asp:TextBox ID="TxtDiseases" runat="server" MaxLength="185" Width="68%"></asp:TextBox>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server" TargetControlID="TxtDiseases" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                </td>
            </tr>
            <tr class="contents" style="display: none">
                <td class="contentField">Alcohol/Drugs History</td>
                <td>
                    <asp:RadioButtonList ID="RbDrugsIntox" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem>Yes</asp:ListItem>
                        <asp:ListItem Selected="True">No</asp:ListItem>
                    </asp:RadioButtonList></td>
                <td colspan="2">
                    <asp:TextBox ID="txtalcYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Years
                <asp:TextBox ID="txtalcMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Months
                <asp:TextBox ID="TxtAlcoholDrug" runat="server" MaxLength="195" Width="68%"></asp:TextBox>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="TxtAlcoholDrug" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                </td>
            </tr>
            <tr class="contentBack" style="display: none">
                <td class="contentField">Smoking History
                </td>
                <td>
                    <asp:RadioButtonList ID="RdoSmoking" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem>Yes</asp:ListItem>
                        <asp:ListItem Selected="True">No</asp:ListItem>
                    </asp:RadioButtonList></td>
                <td colspan="2">
                    <asp:TextBox ID="txtsmoYEAR" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Years
                <asp:TextBox ID="txtsmoMONTH" runat="server" MaxLength="2" Width="5%"></asp:TextBox>
                    Months
  <asp:TextBox ID="TxtSmoking" runat="server" MaxLength="195" Width="68%"></asp:TextBox>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="TxtSmoking" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
                </td>
            </tr>
            <tr style="display: none">
                <td class="contentbold">Allergies (Medication)</td>
                <td colspan="3">
                    <asp:TextBox ID="TxtPersAllergyMed" runat="server" Width="99%" Rows="4" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                </td>

            </tr>
            <tr class="contentBack" style="display: none">
                <td class="contentbold">Allergies (Environment)</td>
                <td colspan="3">
                    <asp:TextBox ID="TxtPersAllergyEnv" runat="server" Width="99%" MaxLength="500" Rows="4" TextMode="MultiLine"></asp:TextBox>
                </td>

            </tr>
            <tr style="display: none">
                <td class="contentbold">Allergies (Food)</td>
                <td colspan="3">
                    <asp:TextBox ID="TxtPersAllergyFood" runat="server" Width="99%" MaxLength="500" Rows="4" TextMode="MultiLine"></asp:TextBox>
                </td>

            </tr>

            <tr style="display: none">
                <td colspan="4" class="gridheader">Member Dependant Information</td>
            </tr>
            <tr style="display: none">
                <td colspan="4">
                    <table style="width: 100%">
                        <tr class="headerContent">
                            <td style="width: 15%">Dependant Name</td>
                            <td style="width: 15%">Relation with Member</td>
                            <td style="width: 10%">Age (in Years)</td>
                            <td style="width: 20%">Dependant ID Card</td>
                            <td style="width: 12%">Dependant Tel.No.</td>
                            <td style="width: 15%">Dependant Address</td>
                            <td style="width: 13%">Dependant Guardian</td>
                        </tr>
                        <tr>
                            <td>
                                <asp:TextBox ID="TxtDepName" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
                            <td>
                                <asp:DropDownList ID="DdlDepRelation" runat="server" CssClass="content" Width="98%"></asp:DropDownList></td>
                            <td>
                                <asp:TextBox ID="TxtDepAge" runat="server" MaxLength="3" Width="98%"></asp:TextBox></td>
                            <td>
                                <asp:DropDownList ID="DdlDepIdCard" runat="server" CssClass="content" Width="45%">
                                </asp:DropDownList>
                                <asp:TextBox ID="TxtDepIdCard" runat="server" MaxLength="30" Width="45%"></asp:TextBox></td>
                            <td>
                                <asp:TextBox ID="TxtDepPhone" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td>
                            <td>
                                <asp:TextBox ID="TxtDepAddress" runat="server" MaxLength="100" Width="98%" TextMode="MultiLine"></asp:TextBox></td>
                            <td>
                                <asp:TextBox ID="TxtDepGuardian" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr style="display: none">
                <td colspan="4" class="gridheader">Member Nomination Information</td>
            </tr>
            <tr>
                <td colspan="4">
                    <table style="width: 100%">
                        <tr class="headerContent" style="display: none">
                            <td style="width: 15%">Nominee Name</td>
                            <td style="width: 15%">Relation with Member</td>
                            <td style="width: 10%">Age (in Years)</td>
                            <td style="width: 20%">Nominee ID Card</td>
                            <td style="width: 12%">Nominee Tel.No.</td>
                            <td style="width: 15%">Nominee Address</td>
                            <td style="width: 13%">Nominee Guardian</td>
                        </tr>
                        <tr style="display: none">
                            <td>
                                <asp:TextBox ID="TxtNomName" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
                            <td>
                                <asp:DropDownList ID="DdlNomRelation" runat="server" CssClass="content" Width="98%"></asp:DropDownList></td>
                            <td>
                                <asp:TextBox ID="TxtNomAge" runat="server" MaxLength="3" Width="98%"></asp:TextBox></td>
                            <td>
                                <asp:DropDownList ID="DdlNomIdcard" runat="server" CssClass="content" Width="45%">
                                </asp:DropDownList>
                                <asp:TextBox ID="TxtNomIdCard" runat="server" MaxLength="30" Width="45%"></asp:TextBox></td>
                            <td>
                                <asp:TextBox ID="TxtNomPhone" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td>
                            <td>
                                <asp:TextBox ID="TxtNomAddress" runat="server" MaxLength="100" Width="98%" TextMode="MultiLine"></asp:TextBox></td>
                            <td>
                                <asp:TextBox ID="TxtNomGuardian" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
