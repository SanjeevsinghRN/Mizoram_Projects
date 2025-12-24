<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Stage1.aspx.cs" Inherits="HospEmpanel_Stage1" MaintainScrollPositionOnPostback="true" EnableEventValidation="false" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>MUHCS</title>
    <link type="text/css" rel="stylesheet" href="../NewUI_V4/css/sidebar.css?V1.4" />
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.min.css" />
    <link type="text/css" rel="stylesheet" href="../NewUI_V4/Dasboard/css/all.min.css" />
    <link type="text/css" rel="stylesheet" href="../Content/Custom.css" />
    <script type="text/javascript" src='<%= ResolveUrl("~/NewUI_V4/js/jquery-3.5.1.slim.min.js") %>'></script>
    <script type="text/javascript" src='<%= ResolveUrl("~/NewUI_V4/js/popper.min.js") %>'></script>
    <script type="text/javascript" src='<%= ResolveUrl("~/NewUI_V4/js/sidebar.js") %>'></script>
    <script type="text/javascript" src="<%= ResolveUrl("~/Scripts/bootstrap.bundle.min.js") %> "></script>
    <script type="text/javascript" src="<%= ResolveUrl("~/Scripts/bootstrap.bundle.js") %> "></script>
    <script type="text/javascript" src="<%= ResolveUrl("~/Scripts/bootstrap.min.js") %> "></script>
    <style type="text/css">
        .form-label, .gridView tr td, .form-control, .btn {
            font-size: 0.9rem !important;
        }

        .form-control {
            border: 1px solid #e8e8e8;
        }

        .large {
            zoom: 150%;
            font-family: "system-ui";
        }

        .form-label {
            font-size: 0.9rem !important;
            /*height: 25px !important;*/
        }

        .gridView tr td,
        .form-control,
        .form-select,
        .btn {
            font-size: 0.9rem !important;
            height: 35px !important;
        }

        .custom-checkbox-list td {
            display: flex;
            flex-wrap: wrap;
            justify-content: space-between;
            width: 100%;
            gap: 5px;
            padding: 10px;
        }

        .custom-checkbox-list label {
            width: calc(100% / 8.);
            align-items: center;
            white-space: nowrap;
            padding: 5px;
            justify-content: space-between;
            /*font-size: 1rem;*/
        }

        .custom-checkbox-list input[type="checkbox"] {
            margin-right: 10px;
        }

        a {
            color: #8B58C1;
            text-decoration: none;
        }

        .gridView tbody tr th {
            color: #8B58C1;
        }
        /*#searchtab .nav-link {
            display: flex !important;
            align-items: center;
            justify-content: center;
            width: 100%;
            height: 100%;
            padding: 12px 10px;
            border-radius: 6px;
            background-color: #f8f9fa;
            color: #333;
            border: 1px solid #ddd;
            transition: all 0.3s ease;
            cursor: pointer;
            border-color: #007bff;
            font-size: 0.9rem !important;
            font-weight: bold;
        }

            #searchtab .nav-link:hover {
                background-color: #e6f0ff;
                color: #007bff;
                border-color: #007bff;
            }

            #searchtab .nav-link.active {
                background-color: #007bff;
                color: white !important;
                font-weight: bold;
                border-color: #007bff;
            }

        #searchtab {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
            padding: 10px;
            border-radius: 10px;
            background-color: #fff;
        }*/




        #searchtab .nav-link {
            display: flex !important;
            align-items: center;
            justify-content: center;
            padding: 10px 20px;
            background-color: #f0f0f0;
            color: #999;
            font-size: 0.9rem;
            font-weight: bold;
            white-space: nowrap;
            transition: all 0.3s ease;
            margin-right: 2px;
            border: 1px solid #ccc;
            border-bottom: none;
            Hides bottom border border-radius: 8px 8px 0 0;
        }

            #searchtab .nav-link.active {
                background-color: #007bff;
                color: #fff !important;
                border-color: #007bff;
                border-bottom: none;
                Keeps the pop-out look opacity: 1;
                filter: none;
                pointer-events: auto;
                z-index: 2;
            }

        #searchtab {
            position: fixed;
            top: 61px;
            right: 0;
            left: 0;
            z-index: 999;
            background-color: white;
            border-bottom: 1px solid #ccc;
            white-space: nowrap;
        }

        body {
            padding-top: 60px;
        }

        /*   .user-dropdown {
            position: relative;
            display: inline-block;
        }

       .user-menu {
            display: none;
            position: absolute;
            top: 100%;
            left: -115px;
            width: 174px;
            list-style: none;
            padding: 0;
            margin: 0;
            background-color: #165FC7;
            border-bottom-left-radius: 25px;
            border-bottom-right-radius: 25px;
            z-index: 999;
        }

            .user-menu li {
                color: white;
                padding: 10px;
                text-align: center;
            }


                .user-menu li:hover {
                    background-color: #134ea5;
                }

        .user-dropdown:hover .user-menu {
            display: block;
        }

        .user-menu a {
            color: white;
        }*/

        .form-header {
            background: transparent linear-gradient(98deg, #6d4fb3 0%, #165FC7 100%) 0% 0% no-repeat padding-box;
            padding: 15px;
            color: white;
            border-radius: 8px;
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 30px;
        }

            .form-header h6 {
                margin: 0;
                font-weight: 700;
                font-size: 1rem;
            }
    </style>

    <%--   <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(datepicker);
            datepicker();
        });
        function datepicker() {
            $("input[type=text][id*=TxtEffectiveDate]").datepicker({ dateFormat: 'dd/mm/yy' });
        }
    </script>
    <script type="text/javascript" language="javascript">
        document.write(getCalendarStyles());
    </script>
    <script type="text/javascript" language="javascript" id="Script1">
        var cal1x = new CalendarPopup("testdiv1");
    </script>--%>

    <script type="text/javascript" language="javascript">
        function onUpdating() {
            debugger
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 450;
            var y = 500;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
            var isValid = ValidateBasicInfo();

            if (!isValid) {
                pnlPopup.style.display = 'none';
                return false;
            }

            var gv = document.getElementById('<%= GV_Employee.ClientID %>');
            if (gv) {
                var rowCount = 0;
                for (var i = 1; i < gv.rows.length - 1; i++) {
                    if (gv.rows[i].style.display !== "none") rowCount++;
                }

                if (rowCount > 0) {
                    var isGridValid = validateRowInputs();
                    if (!isGridValid) {
                        pnlPopup.style.display = 'none';
                        return false;
                    }
                }
            }
            return true;
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }

    </script>
    <script type="text/javascript" language="javascript">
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
        function HandleTelePhoneInput(e, input, maxDigits) {
            e = e || window.event;
            let eventType = e.type;

            const getDigitsOnly = (str) => str.replace(/[^0-9]/g, "");
            const isValidPhoneChar = (char) => /^[0-9-]$/.test(char);

            // Enforces max 1 hyphen at 4th position
            const isValidPhoneFormat = (str) => {
                const digitsOnly = getDigitsOnly(str);
                if (digitsOnly.length > maxDigits) return false;

                const hyphenCount = (str.match(/-/g) || []).length;
                if (hyphenCount > 1) return false;
                if (hyphenCount === 1 && str.indexOf('-') !== 3) return false;

                return /^[0-9]{0,3}-?[0-9]{0,8}$/.test(str);
            };

            if (eventType === "keypress") {
                let charCode = e.which || e.keyCode;
                let char = String.fromCharCode(charCode);

                if (!isValidPhoneChar(char)) return false;

                let newValue = input.value + char;
                return isValidPhoneFormat(newValue);
            }

            if (eventType === "keyup") {
                if (!isValidPhoneFormat(input.value)) {
                    // Auto-correct if invalid
                    const digitsOnly = getDigitsOnly(input.value).slice(0, maxDigits);
                    input.value = digitsOnly.length > 3
                        ? digitsOnly.slice(0, 3) + '-' + digitsOnly.slice(3)
                        : digitsOnly;
                }
                return true;
            }

            if (eventType === "paste" || eventType === "drop") {
                let data = eventType === "paste"
                    ? (e.clipboardData || window.clipboardData).getData('Text')
                    : e.dataTransfer.getData('Text');

                let currentValue = input.value;
                let newValue = currentValue + data;

                if (!isValidPhoneFormat(newValue)) {
                    e.preventDefault();
                    return false;
                }
                return true;
            }

            return true;
        }

        //function HandleTelePhoneInput(e, input, maxDigits) {
        //    e = e || window.event;
        //    let eventType = e.type;

        //    const isValidPhoneChar = (char) => /^[0-9-]$/.test(char);

        //    const getDigitsOnly = (str) => str.replace(/[^0-9]/g, "");

        //    if (eventType === "keypress") {
        //        let charCode = e.which || e.keyCode;
        //        let char = String.fromCharCode(charCode);

        //        if (!isValidPhoneChar(char)) return false;

        //        let currentValue = input.value;
        //        let digitsOnly = getDigitsOnly(currentValue);
        //        if (char === '-') {
        //            if (currentValue.includes('-')) return false;
        //            if (digitsOnly.length === 3) return true;
        //            return false;
        //        }
        //        if (/^\d$/.test(char)) {
        //            if (digitsOnly.length >= maxDigits) return false;
        //            return true;
        //        }
        //        return false;
        //    }
        //    if (eventType === "keyup") {
        //        let digitsOnly = getDigitsOnly(input.value);
        //        if (digitsOnly.length > maxDigits) {
        //            input.value = digitsOnly.slice(0, maxDigits);
        //        }
        //        return true;
        //    }
        //    if (eventType === "paste") {
        //        let clipboardData = (e.clipboardData || window.clipboardData);
        //        let pastedData = clipboardData.getData('Text');

        //        if (!/^[0-9-]+$/.test(pastedData)) {
        //            e.preventDefault();
        //            return false;
        //        }

        //        let digitsOnly = getDigitsOnly(input.value + pastedData);
        //        if (digitsOnly.length <= maxDigits) {
        //            return true;
        //        } else {
        //            e.preventDefault();
        //            return false;
        //        }
        //    }
        //    if (eventType === "drop") {
        //        let droppedData = e.dataTransfer.getData('Text');

        //        if (!/^[0-9-]+$/.test(droppedData)) {
        //            e.preventDefault();
        //            return false;
        //        }

        //        let digitsOnly = getDigitsOnly(input.value + droppedData);
        //        if (digitsOnly.length <= maxDigits) {
        //            return true;
        //        } else {
        //            e.preventDefault();
        //            return false;
        //        }
        //    }
        //    return true;
        //}

        function TelValidate(eventRef, inputRef) {
            debugger
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            if (keyCode === 8 || keyCode === 46 || keyCode === 37 || keyCode === 39) {
                return true;
            }
            let currentValue = inputRef.value;
            let char = String.fromCharCode(keyCode);

            if (/^[0-9]$/.test(char)) {
                let digitsOnly = currentValue.replace(/-/g, "") + char;
                return digitsOnly.length <= 11;
            }

            if (char === '-') {
                let digitsOnly = currentValue.replace(/-/g, "");
                if (digitsOnly.length === 3 && currentValue.indexOf('-') === -1) {
                    return true;
                }
            }

            return false;
        }
        function TpaSelected(sender, e) {

        }
        function TalukAutoSelected(sender, e) {

        }
    </script>
    <script type="text/javascript" language="javascript">
        function validateMobileNumber(input) {
            const mobile = input.value.trim();
            const mobileRegex = /^[6-9]\d{9}$/;

            if (!mobileRegex.test(mobile)) {
                showCustomAlert_COM("warning", "WARNING", "Please enter a valid 10-digit Indian mobile number starting with 6, 7, 8, or 9.", "", "Check Again");
                input.value = "";
                input.focus();
            }
        }

        function ValidateBasicInfo() {
            debugger
            var entityname = document.getElementById("TxtEntityname");
            var ownershiptype = document.getElementById("DdlProvOwnership");
            var hospitaltype = document.getElementById("DdlHospitaltype");
            var specialitytype = document.getElementById("DdlHospitalSpeciality");
            var hospsubtype = document.getElementById("ddlHospSubType");
            var address = document.getElementById("TxtAddress");
            var country = document.getElementById("Txtcountry");
            var state = document.getElementById("ddlState");
            var district = document.getElementById("ddlDistrict");
            var pincode = document.getElementById("Txtpincode");
            var city = document.getElementById("TxtCity");
            var entityemail = document.getElementById("TxtEntityemail");
            var phone = document.getElementById("TxtEntityphone");
            var entitymobile = document.getElementById("TxtEntitymobile");

            var altcontact = document.getElementById("TxtAltContactno");
            var altemail = document.getElementById("TxtAltEmail");
            var altaddress = document.getElementById("TxtAltAddress");
            var webaddress = document.getElementById("TxtWeb");


            if (entityname && entityname.value.trim() === "") {
                showCustomAlert_COM("warning", "WARNING", "Please Enter Health Care Provider Entity Name.", "", "Check Again", () => entityname.focus());
                //entityname.focus();
                return false;
            }
            if (ownershiptype && ownershiptype.value === "0") {
                showCustomAlert_COM("warning", "WARNING", "Please select Health Care Provider Ownership Type.", "", "Check Again", () => ownershiptype.focus());
                return false;
            }
            if (hospitaltype && hospitaltype.value === "0") {
                showCustomAlert_COM("warning", "WARNING", "Please select Health Care Provider Treating Center.", "", "Check Again", () => hospitaltype.focus());
                return false;
            }
            if (specialitytype && specialitytype.value === "0") {
                showCustomAlert_COM("warning", "WARNING", "Please select Health Care Provider Speciality Type.", "", "Check Again", () => specialitytype.focus());
                return false;
            }
            if (hospsubtype && hospsubtype.value === "0") {
                showCustomAlert_COM("warning", "WARNING", "Please select Health Care Provider Sub-Type.", "", "Check Again", () => hospsubtype.focus());
                return false;
            }
            if (address && address.value === "") {
                showCustomAlert_COM("warning", "WARNING", "Please Enter Address.", "", "Check Again", () => address.focus());
                return false;
            }
            if (country && country.value.trim() === "") {
                showCustomAlert_COM("warning", "WARNING", "Please Enter Country.", "", "Check Again", () => country.focus());
                return false;
            }
            if (state && state.value.trim() === "0") {
                showCustomAlert_COM("warning", "WARNING", "Please Enter State.", "", "Check Again", () => state.focus());
                return false;
            }
            if (district && district.value.trim() === "0") {
                showCustomAlert_COM("warning", "WARNING", "Please select District.", "", "Check Again", () => district.focus());
                return false;
            }
            if (pincode && pincode.value.trim() === "") {
                showCustomAlert_COM("warning", "WARNING", "Please Enter Pincode.", "", "Check Again", () => pincode.focus());
                return false;
            }
            if (city && city.value.trim() === "") {
                showCustomAlert_COM("warning", "WARNING", "Please Enter City/Location.", "", "Check Again", () => city.focus());
                return false;
            }
            if (entityemail && (entityemail.value.trim() === "" || !EmailIdValidCheck(entityemail.value.trim()))) {
                showCustomAlert_COM("warning", "WARNING", "Please Enter Valid Email Id.", "", "Check Again", () => entityemail.focus());
                return false;
            }
            if (phone && phone.value.trim() === "") {
                showCustomAlert_COM("warning", "WARNING", "Please Enter Telephone.", "", "Check Again", () => phone.focus());
                return false;
            }
            if (entitymobile && entitymobile.value.trim() === "") {
                showCustomAlert_COM("warning", "WARNING", "Please Enter Mobile Number.", "", "Check Again", () => entitymobile.focus());
                return false;
            }

            if (altemail && altemail.value.trim() !== "") {
                if (!EmailIdValidCheck(altemail.value.trim())) {
                    showCustomAlert_COM("warning", "WARNING", "Please enter a valid Alternate Email ID.", "", "Check Again", () => altemail.focus());
                    return false;
                }
            }
            if (altaddress && altaddress.value.trim() !== "") {
                if (altaddress.value.trim().length < 5) {
                    showCustomAlert_COM("warning", "WARNING", "Alternate Address must be at least 5 characters.", "", "Check Again", () => altaddress.focus());
                    return false;
                }
            }
            if (webaddress && webaddress.value.trim() !== "") {
                var webPattern = /^(http[s]?:\/\/)?([\w\-]+\.)+[\w\-]+(\/[\w\-]*)*\/?$/;
                if (!webPattern.test(webaddress.value.trim())) {
                    showCustomAlert_COM("warning", "WARNING", "Please enter a valid Web Address (e.g., https://example.com).", "", "Check Again", () => webaddress.focus());
                    return false;
                }
            }

            return true;
        }

        function validateRowInputs() {
            debugger;
            var grid = document.getElementById('<%= GV_Employee.ClientID %>');
            if (!grid) return true;

            var lastRowIndex = grid.rows.length - 2; // last data row (excluding footer)
            var row = grid.rows[lastRowIndex];
            if (!row) return true;

            // Get cell inputs
            var designation = row.querySelector('[id$="ddlEmpDesignation"]');
            var dept = row.querySelector('[id$="txtEmpDept"]');
            var name = row.querySelector('[id$="txtEmpName"]');
            var mobile = row.querySelector('[id$="txtEmpMobile"]');
            var email = row.querySelector('[id$="txtEmpEmail"]');

            // Check if row is empty (skip validation if all fields are empty)
            var isRowEmpty =
                (!designation || designation.value === "-1") &&
                (!dept || dept.value.trim() === "") &&
                (!name || name.value.trim() === "") &&
                (!mobile || mobile.value.trim() === "") &&
                (!email || email.value.trim() === "");

            if (isRowEmpty) {
                return true; // Nothing to validate
            }

            // Start validations
            if (designation && designation.value === "-1") {
                showCustomAlert_COM("warning", "WARNING", "Please select a Designation.", "", "Check Again", () => designation.focus());
                return false;
            }
            if (dept && dept.value.trim() === "") {
                showCustomAlert_COM("warning", "WARNING", "Please enter Department.", "", "Check Again", () => dept.focus());
                return false;
            }
            if (name && name.value.trim() === "") {
                showCustomAlert_COM("warning", "WARNING", "Please enter Name.", "", "Check Again", () => name.focus());
                return false;
            }
            if (mobile && mobile.value.trim() == "") {
                showCustomAlert_COM("warning", "WARNING", "Please enter Mobile Number.", "", "Check Again", () => mobile.focus());
                return false;
            }
            if (email && (email.value.trim() === "" || !EmailIdValidCheck(email.value.trim()))) {
                showCustomAlert_COM("warning", "WARNING", "Please enter a valid Email ID.", "", "Check Again", () => email.focus());
                return false;
            }

            return true;
        }

        function EmailIdValidCheck(emailid) {
            debugger
            var emailfilter = /^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i;
            if (emailid.length > 0) {
                if (!emailfilter.test(emailid)) { return false; }
                else { return true; }
            }
            else {
                return true;
            }
        }

        function validateAlphanumeric(input) {
            const regex = /^[a-zA-Z0-9 ]+$/; // allows space
            if (!regex.test(input.value.trim())) {
                showCustomAlert_COM("warning", "WARNING", "Only alphanumeric characters and spaces are allowed.", "", "Check Again", () => { input.value = ""; input.focus() });
            }
        }

        function AllowOnlyAlphabets(event) {
            var charCode = event.which || event.keyCode;
            if (
                (charCode >= 65 && charCode <= 90) ||
                (charCode >= 97 && charCode <= 122) ||
                charCode === 8 ||
                charCode === 9 ||
                charCode === 32
            ) {
                return true;
            }
            event.preventDefault();
            return false;
        }
    </script>
    <script type="text/javascript">
        // Auto logout after 20 minutes (1200000 ms)
        setTimeout(function () {
            showCustomAlert_COM("warning", "WARNING", "Your session has expired due to inactivity.", "", "Check Again");
            var pathSegments = window.location.pathname.split('/');
            var appRoot = '/' + pathSegments[1];
            var loginUrl = appRoot + '/hConnect/Login.aspx';
            window.location.href = loginUrl;
        }, 20 * 60 * 1000);
    </script>
</head>

<body ondragstart="return false" style="overflow: unset;" draggable="false">
    <form id="form1" runat="server" autocomplete="off">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
            <CompositeScript>
                <Scripts>
                    <asp:ScriptReference Path="~/js files/jquery-2.1.1.min.js" />
                    <asp:ScriptReference Path="~/js files/NewUI/jquery-migrate-1.0.0.js" />
                    <asp:ScriptReference Path="~/js files/jquery.numeric.js" />
                    <asp:ScriptReference Path="~/js files/jquery.timeentry.min.js" />
                    <asp:ScriptReference Path="~/js files/NewUI/main.js" />
                    <asp:ScriptReference Path="~/js files/Common.js" />
                    <asp:ScriptReference Path="~/js files/claimsv3.js" />

                    <asp:ScriptReference Path="~/hConnect/ajaxtabs/tabcontent.js" />

                </Scripts>
            </CompositeScript>
        </ajaxToolkit:ToolkitScriptManager>
        <%-- <header style="height: 50px;">
            <div class="header">
                <div class="container-fluid">
                    <div class="row text-align-center" style="height: 50px;">
                        <div class="col-1"></div>
                        <div class="col-1 align-content-center">
                            <div class="logo" style="height: 100%;">
                                <img src="../NewUI_V4/img/Logo.png" class="rounded-circle" style="height: 50px; width: 50px;" alt="Mizoram Logo" id="hconlogo" runat="server" />
                            </div>
                        </div>
                        <div class="col-7" style="text-align: center; display: flex; flex-direction: column; justify-content: center; align-items: center;">
                            <div class="header-mizoram" style="color: white;">
                                Mizoram Universal Healthcare Scheme (MUHCS)
   
                            </div>
                            <div class="header-mizoram" style="color: white;">
                                <span id="Span_Module" runat="server"></span>
                            </div>
                        </div>

                        <div class="col-1 align-content-center">
                            <div class="logo" style="height: 100%;">
                                <img src="../NewUI_V4/img/MHSSP.png" class="rounded-circle" style="height: 50px; width: 50px;" alt="Mizoram Logo" id="Img1" runat="server" />
                            </div>
                        </div>
                        <div class="col-2" style="height: 100%;">
                            <div id="userdetails" clientidmode="Static" runat="server" class="user-details w-auto" style="height: 100%;">
                                <span class="form-label small" style="color: white; margin-left: 50px">Hi</span>
                                <asp:Label ID="lblusername" Text="Username" CssClass="form-label small" runat="server" ForeColor="White"></asp:Label>
                                <br />
                                <div class="text-align-right" style="width: 100%;">
                                    <div class="align-horizontal-center">
                                        <asp:ImageButton ID="ButtonHome" runat="server" Visible="true" Height="25" ImageUrl="../NewUI_V4/img/building.png" OnClick="ButtonHome_Click" ToolTip="Redirect to Home" />
                                        <div class="user-dropdown">
                                            <asp:ImageButton ID="userdetails1" runat="server" ImageUrl="../NewUI_V4/img/user.png" Height="30" CssClass="user-icon" />
                                            <ul id="user" class="user-menu">
                                                <li>
                                                    <a href="#" style="text-decoration: none;">
                                                        <span runat="server" id="btnChngPwd" class="singout btnChngPwd">Change Password</span>
                                                    </a>
                                                </li>
                                                <li>
                                                    <asp:LinkButton ID="lnkSwitchRole" runat="server" Text="Switch Role"></asp:LinkButton>
                                                </li>
                                                <li>
                                                    <asp:LinkButton ID="lnkLogout" runat="server" OnClick="lnkLogout_Click" Text="Sign Out"></asp:LinkButton>
                                                </li>
                                            </ul>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                    </div>
                </div>
            </div>
        </header>--%>

        <div class="container-fluid1">
            <header style="height: 40px;">
                <div class="header" id="mainHeader" runat="server" clientidmode="Static">

                    <div class="container-fluid">
                        <div class="row" style="height: 70px;">
                            <div class="col-1 text-align-right logo" style="height: 100%; padding-left: 30px;">
                                <asp:ImageButton ImageUrl="../NewUI_V4/img/Logo.png" class="rounded-circle" Style="height: 50px; width: 50px;" alt="Mizoram Logo" ID="hconlogo" runat="server" OnClick="hconlogo_Click" />

                            </div>
                            <div class="col-7 align-content-left" style="align-content: center;">
                                <div class="header-mizoram d-flex" style="color: white;">
                                    <asp:LinkButton ID="lblheader" runat="server" Style="color: white; font-size: medium; text-decoration: none !important;" OnClick="lblheader_Click">MUHCS-Health Care Provider Empanellment</asp:LinkButton>
                                    <%--<asp:Label ID="lblheader" runat="server" Text="Mizoram Universal Healthcare Scheme (MUHCS)"></asp:Label>--%>
                                </div>
                                <%-- <div class="header-mizoram" style="color: white;">Mizoram Universal Healthcare Scheme (MUHCS)</div>--%>
                                <div class="header-mizoram" style="color: white;"><span id="Span_Module" runat="server"></span></div>
                                <%--<div class="header-text align-content-center" style="height: 100%;">
                                    Mizoram State Health Care Society Government of Mizoram
                                </div>--%>
                            </div>
                            <div class="col-1 align-content-center">
                                <div class="logo" style="height: 100%; align-content: center;">
                                    <asp:ImageButton ID="ButtonHome" runat="server" Visible="false" Height="25"
                                        ImageUrl="../NewUI_V4/img/building.png" OnClick="ButtonHome_Click"
                                        ToolTip="Redirect to Home" />
                                    <asp:ImageButton ImageUrl="../NewUI_V4/img/MHSSP.png" class="rounded-circle" Style="height: 50px; width: 50px;" alt="Mizoram Logo" ID="Img1" runat="server" OnClick="Img1_Click" Visible="false" />
                                </div>
                            </div>
                            <div class="col-3 d-flex align-items-center" style="height: 88%;">
                                <div id="userdetails" clientidmode="Static" runat="server" class="user-details w-auto h-100">
                                    <div class="text-align-right w-100 h-100 d-flex gap-1 align-items-center justify-content-end">
                                        <asp:ImageButton ID="Btn_HeaderRefresh" runat="server" ToolTip="Click here for refresh the page"
                                            Style="cursor: pointer; padding-left: 20px;" ImageUrl="~/images/ICONS/Icon-Refresh-40.png" Height="25"
                                            OnClick="BtnReset_Click" />

                                        <div class="d-flex align-items-center me-4">
                                            <span class="form-label small text-white" style="font-size: 1.0rem !important;">Hi</span>
                                            <asp:Label ID="lblusername" Text="Username" CssClass="form-label small text-white" runat="server" Style="font-family: 'Poppins', sans-serif; font-size: 1.0rem !important;"></asp:Label>
                                            <asp:ImageButton ID="userdetails1" runat="server" ImageUrl="../NewUI_V4/img/user.png" Height="40" CssClass="img-fluid" OnClientClick="return false;" />
                                        </div>
                                    </div>
                                </div>
                                <ul id="user" class="user-dropdown">
                                    <!-- Change Password (Hidden) -->
                                    <%-- <li style="display: none;">.user-dropdown
        <a href="#" class="dropdown-link" onclick="ShowChangePassword();">
            <img src="../NewUI_V4/img/change-password.png" alt="Change Password" />
            <span runat="server" id="btnChngPwd" class="singout btnChngPwd">Change Password</span>
        </a>
                                    </li>--%>

                                    <!-- Switch Role -->
                                    <%--<li>
                                        <asp:LinkButton ID="lnkSwitchRole" runat="server" OnClick="lnkSwitchRole_Click" CssClass="dropdown-link">
            <img src="../NewUI_V4/img/SwitchRole.png" alt="Switch Role" />
            Switch Role
                                        </asp:LinkButton>
                                    </li>--%>

                                    <!-- Sign Out -->
                                    <li>
                                        <asp:LinkButton ID="lnkLogout" runat="server" OnClick="lnkLogout_Click" CssClass="dropdown-link">
            <img src="../NewUI_V4/img/logout.png" alt="Sign Out" />
            Sign Out
                                        </asp:LinkButton>
                                    </li>
                                </ul>

                            </div>
                            <!-- Profile Section -->


                        </div>
                    </div>
                </div>
            </header>
            <article>
                <div class="clearfix"></div>
                <div>

                    <div style="display: none;">
                        <asp:HiddenField ID="hdnRedirectUrl" runat="server" />
                        <asp:HiddenField ID="hdnActiveMenunid" runat="server" />
                        <asp:HiddenField ID="hdnMenuDisplayName" runat="server" />
                        <asp:Button ID="btnRedirectPage" runat="server" OnClick="btnRedirectPage_Click" Style="display: none;" />
                        <asp:HiddenField ID="hdnPollingDuration" ClientIDMode="Static" runat="server" />
                        <asp:HiddenField ID="userID" runat="server" />
                    </div>
                    <asp:Label ID="lblDashboard" runat="server" Style="display: none" />

                    <div id="sidebar" style="position: fixed; top: 0; left: 0; z-index: 10001; display: none;" runat="server">

                        <nav class="sidebar hidden" style="width: 0;">
                            <div class="sidebarInnerDiv">
                                <div class="sidebar-header text-center">
                                    <a href="#" class="ml-4">
                                        <%--<asp:Image ID="imgSideBarLogo" ImageUrl="../../../NewUI_V4/img/Logo.svg" Height="80px" Width="80px" CssClass="rounded-circle" runat="server" />--%>
                                    </a>
                                    <i class="btn-sidebar-close"></i>
                                </div>
                                <div class="sidebar-content">
                                    <ul>
                                        <asp:Literal ID="ltrMainMenu_Sidebar" runat="server"></asp:Literal>

                                    </ul>
                                </div>

                            </div>
                        </nav>
                        <a class="btn-sidebar-show btn btn-sm btn-light-blur" href="#"></a>
                    </div>
                    <div id="overlayBody" style="display: none;"></div>
                    <%-- <asp:ContentPlaceHolder ID="cphFilterSideBar" runat="server">
                    </asp:ContentPlaceHolder>
                    <asp:ContentPlaceHolder ID="CPB" runat="server">
                    </asp:ContentPlaceHolder>--%>
                </div>
                <div class="clearfix"></div>
                <asp:UpdatePanel ID="Upl_Message" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>

                        <!-- Custom Alert Popup (Matches UI image you provided) -->
                        <div id="CustomAlert" class="custom-alert-container d-none">
                            <div class="custom-alert-box">
                                <div id="CustomAlertIcon" class="custom-alert-icon success-icon">
                                    <i class="fa fa-check-circle"></i>
                                </div>
                                <h4 id="CustomAlertTitle" class="text-success fw-bold"></h4>
                                <p class="custom-alert-message"></p>
                                <p class="custom-alert-subtext"></p>
                                <button type="button" id="CustomAlertBtn" class="btn btn-success rounded-pill px-4">Continue</button>
                            </div>
                        </div>

                        <!-- Hidden div for any server messages -->
                        <div id="div1" runat="server" style="display: none;">
                            <asp:Label ID="Lblmsg" CssClass="form-label small" runat="server"></asp:Label>
                        </div>

                    </ContentTemplate>
                    <Triggers>
                        <%-- <asp:AsyncPostBackTrigger ControlID="BtnSave" />--%>
                    </Triggers>
                </asp:UpdatePanel>
            </article>

            <div class="content1" style="overflow-x: auto;">
                <ul id="searchtab" runat="server" class="nav nav-tabs small align-content-center" role="tablist" width="100%">
                    <li class="nav-item">
                        <a id="anh_searchtab1" runat="server" class="nav-link active" data-bs-toggle="tab" href="#searchtab1">Basic Info</a>
                    </li>
                    <li class="nav-item">
                        <a id="anh_searchtab9" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab9">Medical Care Info</a>
                    </li>
                    <li class="nav-item">
                        <a id="anh_searchtab2" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab2">Financial Info</a>
                    </li>
                    <li class="nav-item">
                        <a id="anh_searchtab3" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab3">Specialist Info</a>
                    </li>
                    <li class="nav-item">
                        <a id="anh_searchtab4" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab4">Rehabilitation</a>
                    </li>
                    <li class="nav-item">
                        <a id="anh_searchtab5" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab5">General Infrastructure</a>
                    </li>
                    <li class="nav-item">
                        <a id="anh_searchtab6" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab6">Medical Infrastructure</a>
                    </li>
                    <li class="nav-item">
                        <a id="anh_searchtab7" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab7">Authorized Applicant</a>
                    </li>
                    <li class="nav-item">
                        <a id="anh_searchtab8" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab8">Attachments</a>
                    </li>
                </ul>


                <div id="modalOverlay" class="modal-overlay" style="display: none;"></div>
                <%--<div id="divmessage" runat="server" style="width: 100%; display: none;">
                <asp:Label ID="Lbldemographic" runat="server" CssClass="form-label large"></asp:Label>
                
            </div>--%>
                <asp:HiddenField ID="hidBasicInfo" runat="server"></asp:HiddenField>
                <div class="tab-content" style="width: 100%;">
                    <div id="searchtab1" runat="server" class="container-fluid tab-pane active">
                        <div class="form-header " id="myHeader">
                            <div class="text-start">
                                <span id="refno" runat="server" style="font-size: 15px; font-weight: bold;"></span>
                            </div>
                            <div class="flex-grow-1 text-center">
                                <h6 class="mb-0">Health Care Provider Empanelment Request</h6>
                            </div>
                        </div>
                        <%--<div class="container-fluid">
                    <div id="accordion">
                        <div class="card">--%>
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse1">Basic Details</a>
                        </div>

                        <div id="collapse1" class="collapse show" data-bs-parent="#accordion">
                            <div class="card-body">

                                <div class="row">
                                    <div class="col-sm-12">
                                        <label for="LblPayerScheme" class="form-label small">Payer Scheme<sup style="color: red">*</sup></label>
                                        <div class="checkbox-container">
                                            <asp:CheckBoxList ID="ChklPayerScheme" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal" CssClass="custom-checkbox-list small" AutoPostBack="true"></asp:CheckBoxList>
                                        </div>
                                        <input type="hidden" runat="server" id="hidpayerscheme" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="txtPayerName" class="form-label small">Payer<sup style="color: red">*</sup></label>
                                        <asp:TextBox ID="txtPayerName" runat="server" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server"
                                            TargetControlID="txtPayerName" WatermarkText="Enter Payer Name" WatermarkCssClass="watermarked" />
                                        <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender3" runat="server" MinimumPrefixLength="3"
                                            ServiceMethod="GetCompletionListTPA" ServicePath="~/PPN/TPA/UI/TPAAutoComplete.asmx"
                                            OnClientItemSelected="TpaSelected" TargetControlID="txtPayerName">
                                        </ajaxToolkit:AutoCompleteExtender>
                                        <input type="hidden" runat="server" id="HidPayerCode" />
                                        <input type="hidden" runat="server" id="HidPayer" />
                                        <input type="hidden" runat="server" id="HidEtityCheck" />
                                    </div>

                                    <div class="col-sm-3">
                                        <label for="TxtEntityname" class="form-label small">Health Care Provider Entity Name<sup style="color: red">*</sup></label>
                                        <asp:TextBox ID="TxtEntityname" runat="server" MaxLength="50" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="DdlProvOwnership" class="form-label small">Health Care Provider Ownership Type</label>
                                        <asp:DropDownList ID="DdlProvOwnership" runat="server" CssClass="form-select small">
                                            <%-- <asp:ListItem Value="00">Corporate</asp:ListItem>
                                                <asp:ListItem Value="01">Government</asp:ListItem>
                                                <asp:ListItem Value="02">Semi-Government</asp:ListItem>
                                                <asp:ListItem Value="03">Trust</asp:ListItem>
                                                <asp:ListItem Value="04">Proprietary</asp:ListItem>
                                                <asp:ListItem Value="05">Charitable Trust</asp:ListItem>--%>
                                            <asp:ListItem Value="06">Private</asp:ListItem>
                                            <asp:ListItem Value="07">Public</asp:ListItem>
                                            <%--<asp:ListItem Value="08">Leased</asp:ListItem>
                                                <asp:ListItem Value="09">Partnership</asp:ListItem>
                                                <asp:ListItem Value="11">Private Public Partnership</asp:ListItem>
                                                <asp:ListItem Value="10">Others</asp:ListItem>--%>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="DdlHospitaltype" class="form-label small">Health Care Provider Treating Center<sup style="color: red">*</sup></label>
                                        <asp:DropDownList ID="DdlHospitaltype" runat="server" CssClass="form-select" OnSelectedIndexChanged="DdlHospitaltype_SelectedIndexChanged" AutoPostBack="true">
                                            <asp:ListItem Value="H">HOSPITAL</asp:ListItem>
                                            <%--<asp:ListItem Value="D">DIAGNOSTIC CENTER</asp:ListItem>
                                            <asp:ListItem Value="A">AUTISM TREATING CENTER</asp:ListItem>
                                            <asp:ListItem Value="R">EAELY INTERVENTION CENTRE/DAY CARE CENTRE/SPECIAL SCHOOLS/REHABILITATION HOMES/OTHERS</asp:ListItem>--%>
                                        </asp:DropDownList>
                                    </div>


                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="DdlHospitalSpeciality" class="form-label small">Health Care Provider Speciality<sup style="color: red">*</sup></label>
                                        <asp:DropDownList ID="DdlHospitalSpeciality" runat="server" CssClass="form-select"></asp:DropDownList>
                                    </div>

                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Health Care Provider Sub-Type<sup style="color: red">*</sup></label>
                                        <asp:DropDownList ID="ddlHospSubType" runat="server" CssClass="form-select">
                                            <asp:ListItem Value="0">Select</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-sm-3">
                                        <label for="TxtAddress" class="form-label small">Address (Site, Street, Area)<sup style="color: red">*</sup></label>
                                        <asp:TextBox ID="TxtAddress" runat="server" MaxLength="100" Rows="2" Columns="20" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="Txtcountry" class="form-label small">Country</label>
                                        <asp:TextBox ID="Txtcountry" runat="server" MaxLength="50" CssClass="form-control" Text="INDIA" Enabled="false"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="ddlState" class="form-label small">State<sup style="color: red">*</sup></label>
                                        <asp:DropDownList ID="ddlState" runat="server" CssClass="form-select" OnSelectedIndexChanged="ddlState_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="ddlDistrict" class="form-label small">District<sup style="color: red">*</sup></label>
                                        <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-select"></asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="Txtpincode" class="form-label small">Pincode<sup style="color: red">*</sup></label>
                                        <asp:TextBox ID="Txtpincode" runat="server" onkeypress="return HandleNumberInput(event, this, 6);" onkeyup="return HandleNumberInput(event, this, 6);" onpaste="return HandleNumberInput(event, this, 6);" ondrop="return HandleNumberInput(event, this, 6);" MaxLength="6" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="TxtCity" class="form-label small">City/Location<sup style="color: red">*</sup></label>
                                        <asp:TextBox ID="TxtCity" runat="server" MaxLength="50" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="TxtLandmark" class="form-label small">Landmark</label>
                                        <asp:TextBox ID="TxtLandmark" runat="server" MaxLength="200" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="TxtEntityemail" class="form-label small">Email<sup style="color: red">*</sup></label>
                                        <asp:TextBox ID="TxtEntityemail" runat="server" MaxLength="50" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="TxtEntityphone" class="form-label small">Telephone<sup style="color: red">*</sup></label>
                                        <asp:TextBox ID="TxtEntityphone" runat="server" onkeypress="return HandleTelePhoneInput(event, this, 11);" onkeyup="return HandleTelePhoneInput(event, this, 11);" onpaste="return HandleTelePhoneInput(event, this, 11);" ondrop="return HandleTelePhoneInput(event, this, 11);" MaxLength="11" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="TxtEntitymobile" class="form-label small">Mobile Number<sup style="color: red">*</sup></label>
                                        <asp:TextBox ID="TxtEntitymobile" runat="server" onkeypress="return HandleNumberInput(event, this, 10);" onkeyup="return HandleNumberInput(event, this, 10);" onpaste="return HandleNumberInput(event, this, 10);" ondrop="return HandleNumberInput(event, this, 10);" MaxLength="10" CssClass="form-control" onchange="validateMobileNumber(this)"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="TxtAltContactno" class="form-label small">Alternate Contact No.</label>
                                        <asp:TextBox ID="TxtAltContactno" runat="server" onkeypress="return HandleNumberInput(event, this, 10);" onkeyup="return HandleNumberInput(event, this, 10);" onpaste="return HandleNumberInput(event, this, 10);" ondrop="return HandleNumberInput(event, this, 10);" MaxLength="10" CssClass="form-control" onchange="validateMobileNumber(this)"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="TxtAltEmail" class="form-label small">Alternate Email Id</label>
                                        <asp:TextBox ID="TxtAltEmail" runat="server" MaxLength="50" CssClass="form-control"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="TxtAltAddress" class="form-label small">Alternate Communication Address</label>
                                        <asp:TextBox ID="TxtAltAddress" runat="server" MaxLength="100" CssClass="form-control" Rows="2" Columns="20" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="TxtWeb" class="form-label small">Web Address</label>
                                        <asp:TextBox ID="TxtWeb" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                </div>
                                <br />

                                <asp:HiddenField ID="hdnMD_CEO" runat="server" />
                                <asp:HiddenField ID="hdnMDName" runat="server" />
                                <asp:HiddenField ID="hdnMDDept" runat="server" />
                                <asp:HiddenField ID="hdnMobileMD" runat="server" />
                                <asp:HiddenField ID="hdnMDEmail" runat="server" />

                                <div class="row">
                                    <%--<div class="col-sm-12">--%>
                                    <asp:GridView CssClass="custom-grid display" ID="GV_Employee" runat="server" AutoGenerateColumns="False" Width="100%" AllowPaging="true" OnPageIndexChanging="GV_Employee_PageIndexChanging" PageSize="10" RowStyle-HorizontalAlign="Left"
                                        AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GV_Employee_RowDeleting"
                                        OnRowDataBound="GV_Employee_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                        <Columns>
                                            <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />
                                            <asp:TemplateField HeaderText="Designation">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlEmpDesignation" runat="server" CssClass="form-select" Width="200px" AppendDataBoundItems="true">
                                                        <asp:ListItem Value="-1">Select Designation</asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Department">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtEmpDept" runat="server" CssClass="form-control" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Name">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtEmpName" runat="server" CssClass="form-control" onkeypress="return AllowOnlyAlphabets(event);"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Mobile">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtEmpMobile" runat="server" onkeypress="return HandleNumberInput(event, this, 10);" onkeyup="return HandleNumberInput(event, this, 10);" onpaste="return HandleNumberInput(event, this, 10);" ondrop="return HandleNumberInput(event, this, 10);" MaxLength="10" CssClass="form-control" onchange="validateMobileNumber(this)"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Email">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtEmpEmail" runat="server" CssClass="form-control"></asp:TextBox>
                                                </ItemTemplate>
                                                <FooterStyle HorizontalAlign="Right" />
                                                <FooterTemplate>
                                                    <asp:Button ID="btnAddRow" runat="server" CssClass="btn btn-primary btn-sm-gridview" Text="Add New Row" OnClick="btnAddRow_Click" />
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />

                                        </Columns>
                                        <PagerTemplate>
                                            <div class="pager">
                                                <asp:LinkButton ID="lnkFirst" runat="server" CommandName="Page" class="form-label small" CommandArgument="First" Text="«" Font-Bold="true" />
                                                <asp:LinkButton ID="lnkPrev" runat="server" CommandName="Page" class="form-label small" CommandArgument="Prev" Text="‹" Font-Bold="true" />
                                                <asp:Label ID="lblPageInfo" runat="server" class="form-label small"
                                                    Text='<%# "Page " + (((GridView)Container.NamingContainer).PageIndex + 1) + " of " + ((GridView)Container.NamingContainer).PageCount %>' />
                                                <asp:LinkButton ID="lnkNext" runat="server" CommandName="Page" class="form-label small" CommandArgument="Next" Text="›" Font-Bold="true" />
                                                <asp:LinkButton ID="lnkLast" runat="server" CommandName="Page" class="form-label small" CommandArgument="Last" Text="»" Font-Bold="true" />
                                            </div>
                                        </PagerTemplate>

                                        <%--                                        <HeaderStyle CssClass="form-label small" />--%>
                                    </asp:GridView>

                                    <asp:Panel ID="pnlVerifierRemarks" runat="server">
                                        <label for="TxtRemarks" class="form-label small">
                                            Verifier Remarks<sup style="color: red">*</sup>
                                        </label>
                                        <asp:TextBox ID="TxtRemarks" runat="server" MaxLength="100" Rows="2" Columns="20" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                                    </asp:Panel>

                                    <%--  <label for="TxtRemarks" class="form-label small">Verifier Remarks<sup style="color: red">*</sup></label>
                                    <asp:TextBox ID="TxtRemarks" runat="server" MaxLength="100" Rows="2" Columns="20" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>--%>
                                    <%-- </div>--%>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12 text-center">
                                        <asp:Button ID="BtnSaveDemographic" runat="server" Text="Submit for Registration" CssClass="btn btn-primary btn-sm" OnClientClick="return onUpdating();" OnClick="BtnSaveDemographic_Click" Visible="true" />
                                        <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="btn btn-primary btn-sm" OnClientClick="onUpdating()" OnClick="btnNext_Click" />
                                    </div>
                                </div>
                                <br />
                                <br />

                            </div>
                            <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()'></div>

                        </div>
                    </div>
                    <div id="searchtab2" runat="server" class="container-fluid tab-pane fade" style="height: 550px;">
                        <iframe id="myIframe2" runat="server" height="100%" width="100%"></iframe>
                    </div>
                    <div id="searchtab3" runat="server" class="container-fluid tab-pane fade" style="height: 550px;">
                        <iframe id="myIframe3" runat="server" height="100%" width="100%"></iframe>
                    </div>
                    <div id="searchtab4" runat="server" class="container-fluid tab-pane fade" style="height: 550px;">
                        <iframe id="myIframe4" runat="server" height="100%" width="100%"></iframe>
                    </div>
                    <div id="searchtab5" runat="server" class="container-fluid tab-pane fade" style="height: 550px;">
                        <iframe id="myIframe5" runat="server" height="100%" width="100%"></iframe>
                    </div>
                    <div id="searchtab6" runat="server" class="container-fluid tab-pane fade" style="height: 550px;">
                        <iframe id="myIframe6" runat="server" height="100%" width="100%"></iframe>
                    </div>
                    <div id="searchtab7" runat="server" class="container-fluid tab-pane fade" style="height: 550px;">
                        <iframe id="myIframe7" runat="server" height="100%" width="100%"></iframe>
                    </div>
                    <div id="searchtab8" runat="server" class="container-fluid tab-pane fade" style="height: 550px;">
                        <iframe id="myIframe8" runat="server" height="100%" width="100%"></iframe>
                    </div>
                    <div id="searchtab9" runat="server" class="container-fluid tab-pane fade" style="height: 550px;">
                        <iframe id="myIframe9" runat="server" height="100%" width="100%"></iframe>
                    </div>
                </div>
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

            </div>
            <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none;" />
            <ajaxToolkit:ModalPopupExtender ID="MPE_ChangeRole" runat="server" BehaviorID="MPE20"
                BackgroundCssClass="modalBackground" RepositionMode="None" TargetControlID="Button1"
                PopupControlID="Panel1" CancelControlID="Btn_RoleClosePopup" />
            <asp:Panel ID="Panel1" runat="server" sHorizontalAlign="Left" Style="text-align: left; height: auto; width: 40%; position: absolute; top: 10%; right: 0; transform: translate(0%, -10%); z-index: 100001; border: none; display: none;">
                <div id="Div_RoleChange_PopUp" runat="server" visible="true" class="container-fluid card">
                    <div class="card-header">
                        <a>Change Role</a>
                    </div>
                    <div class="card-body">
                        <div class="row align-content-start">
                            <div class="col-sm-6">
                                <label for="Lbl_UserName" class="form-label small">Name</label>
                                <asp:Label ID="Lbl_UserName" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-6">
                                <label for="Txt_MemberID" class="form-label small">Role<sup style="color: red;">*</sup></label>
                                <asp:DropDownList ID="Ddl_UserRole" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12 text-center">
                                <asp:Button ID="Btn_RoleChange" runat="server" Text="Proceed" CssClass="btn btn-primary btn-sm" OnClick="Btn_RoleChange_Click" OnClientClick="return true;" />

                                <asp:Button ID="Btn_RoleClosePopup" runat="server" Text="Close" CssClass="btn btn-secondary btn-sm" OnClick="Btn_RoleClosePopup_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <footer class="page-footer">
                <div class="container-fluid1">
                    <div class="powered-by">
                        <p class="text-center form-label small text-white-50">&copy; 2025 Government of Mizoram. All rights reserved.</p>
                        <%-- <span style="display: none;">Powered by <a href="http://www.remedinet.com/" target="_blank">
                            <img alt="Remedinet" src="../NewUI_V4/img/logo.fw.png" style="border: 0; height: 20px" /></a></span>--%>
                    </div>
                </div>
                <script type="text/javascript">
                    //$(document).ready(function () {
                    //    //alert("rrt");
                    //    getOpenCaseCount();
                    //    setInterval(getOpenCaseCount, 60000);
                    //});

                    window.history.forward();
                    $(document).ready(function () {

                        $("a").each(function () {
                            if (typeof ($(this).attr("href")) != "undefined" && $(this).attr("href").indexOf("javascript:") >= 0) {
                                $(this).attr("onclick", $(this).attr("href"));
                                $(this).attr("href", "#");
                            }
                        });

                        //getOpenCaseCount();
                        //setInterval(getOpenCaseCount, 60000);
                    });
                    Sys.Application.add_load(function () {
                        $("#divprogress").css("height", $(window).height());
                        $("#divprg_img").css("height", $(window).height());
                    });
                    function OpenUrl(url, displayName, menu_id) {
                        document.getElementById('btnRedirectPage').click();
                        //if (document.getElementById('ctl00_hdnRedirectUrl') != null) {
                        //    document.getElementById('ctl00_hdnRedirectUrl').value = url;
                        //}
                        //else if (document.getElementById('hdnRedirectUrl') != null) {
                        //    document.getElementById('hdnRedirectUrl').value = url;
                        //}
                        //if (document.getElementById('ctl00_hdnActiveMenunid') != null) {
                        //    document.getElementById('ctl00_hdnActiveMenunid').value = menu_id;
                        //}
                        //else if (document.getElementById('hdnActiveMenunid') != null) {
                        //    document.getElementById('hdnActiveMenunid').value = menu_id;
                        //}
                        //if (document.getElementById('ctl00_hdnMenuDisplayName') != null) {
                        //    document.getElementById('ctl00_hdnMenuDisplayName').value = displayName;
                        //}
                        //else if (document.getElementById('hdnMenuDisplayName') != null) {
                        //    document.getElementById('hdnMenuDisplayName').value = displayName;
                        //}
                        //if (document.getElementById('ctl00_btnRedirectPage') != null) {
                        //    document.getElementById('ctl00_btnRedirectPage').click();
                        //}
                        //else if (document.getElementById('btnRedirectPage') != null) {
                        //    document.getElementById('btnRedirectPage').click();
                        //}
                    }
                    function f(url) {
                        window.open(url, '_blank');
                    }

                    function openValidation() {
                        try {
                            $('#IF_validationMsg').attr("src", "../Common/ValidationMessages.aspx");
                            $(".middleLayer").toggle();
                            $(".PopUpSample").toggle();
                            $("#poperror").show();
                        }
                        catch (err) {
                            showCustomAlert_COM("warning", "WARNING", "Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n" + "Error Stack:\n" + err.stack);
                        }
                    }
                    function OpenGrid() {
                        $('#iValidateGrid').attr("src", "../Common/UploadValidation.aspx");
                        $(".middleLayer").toggle();
                        $(".PopUp_Validation").toggle();
                    }
                </script>
                <%--      <asp:ContentPlaceHolder ID="ContentPlaceHolder1" runat="server">
                    </asp:ContentPlaceHolder>--%>

                <%-- <asp:ContentPlaceHolder ID="CPF" runat="server">
                </asp:ContentPlaceHolder>--%>
            </footer>
        </div>
    </form>
    <script type="text/javascript">
        $(document).ready(function () {
            const userIcon = $('#<%= userdetails1.ClientID %>');
            const userMenu = $('#user');

            let isHovered = false;
            let timeout;
            let isTouchDevice = 'ontouchstart' in window || navigator.maxTouchPoints > 0;

            if (!isTouchDevice) {
                // ---- Hover for desktop only ----
                userIcon.on('mouseenter', function () {
                    clearTimeout(timeout);
                    userMenu.stop(true, true).fadeIn(200);
                });

                userIcon.add(userMenu).on('mouseenter', function () {
                    isHovered = true;
                    clearTimeout(timeout);
                });

                userIcon.add(userMenu).on('mouseleave', function () {
                    isHovered = false;
                    timeout = setTimeout(function () {
                        if (!isHovered) {
                            userMenu.fadeOut(200);
                        }
                    }, 300);
                });
            }

            // ---- Click to toggle menu (mobile/tap) ----
            let justToggled = false;

            userIcon.on('click', function (e) {
                e.preventDefault();       // Prevent postback
                e.stopPropagation();      // Prevent bubbling to document
                userMenu.stop(true, true).fadeToggle(200);
                justToggled = true;
                setTimeout(() => justToggled = false, 100);
            });

            // ---- Click outside to hide ----
            $(document).on('click touchstart', function (e) {
                if (justToggled) return;

                if (!userIcon.is(e.target) && userIcon.has(e.target).length === 0 &&
                    !userMenu.is(e.target) && userMenu.has(e.target).length === 0) {
                    userMenu.fadeOut(200);
                }
            });
        });
    </script>
    <script type="text/javascript" src="../js%20files/Common.js"></script>
</body>
</html>
