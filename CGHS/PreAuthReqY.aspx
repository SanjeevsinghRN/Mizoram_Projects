<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PreAuthReqY.aspx.cs"
    MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" EnableEventValidation="false"
    Inherits="CGHS_CGHS_AuthorizationReq" Title="MUHCS" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%-- <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/select2@4.0.13/dist/css/select2.min.css" />--%>
    <link href="../NewUI_V4/css/select2.css" rel="stylesheet" />
    <script type="text/javascript" src="https://cdn.jsdelivr.net/npm/select2@4.0.13/dist/js/select2.min.js"></script>
    <title>MUHCS</title>
    <script type="text/javascript">
        function validateBabyAge() {
            var ddl = document.getElementById('<%= DDl_BabyAgeType.ClientID %>');
        var txt = document.getElementById('<%= Txt_BabyAge.ClientID %>');
            var ageType = ddl.value;
            var ageValue = txt.value.trim();
            if (ageValue === "") return;
            var age = parseInt(ageValue);
            if (ageType === "01") {
                if (age < 1 || age > 5) {
                    showCustomAlert_COM("warning", "WARNING", "Please enter a valid Year: it should not be more than five.", "", "Check Again", () => ageValue.focus());
                    txt.value = "";
                    txt.focus();
                    return false;
                }
            }
            else if (ageType === "02") {
                if (age < 1 || age > 12) {
                    showCustomAlert_COM("warning", "WARNING", "Please enter a valid Month: it should be between one and twelve.", "", "Check Again", () => ageValue.focus());
                    txt.value = "";
                    txt.focus();
                    return false;
                }
            }
            else if (ageType === "03") {
                if (age < 1 || age > 30) {
                    showCustomAlert_COM("warning", "WARNING", "Please enter a valid Day: it should not exceed thirty-one.", "", "Check Again", () => ageValue.focus());
                    txt.value = "";
                    txt.focus();
                    return false;
                }
            }
            return true;
        }
    </script>
    <script type="text/javascript">
        function handlenewtab() {
            this.close();
            window.open('../DownLoad/DownloadPdf.aspx');
        }
        if (window.top && window.top.resetLogoutTimer) {
            window.top.resetLogoutTimer();
        }
</script>
    <script type="text/javascript">


        // Parse numeric value from string, remove commas, currency symbols
        function parseAmount(value) {
            if (!value) return 0;
            value = value.replace(/,/g, '').replace(/[^\d.-]/g, ''); // remove ₹, spaces, non-numeric
            return parseFloat(value) || 0;
        }

        // Main calculation
        function CalculateTotalCost() {
            try {
                var packageRate = parseAmount(document.getElementById("<%= DdlPackageRate.ClientID %>")?.value);
                var stratificationAmt = parseAmount(document.getElementById("<%= txtStratificationAmt.ClientID %>")?.value);
                var subStratificationAmt = parseAmount(document.getElementById("<%= txtSubStratificationAmt.ClientID %>")?.value);
                var los = parseInt(document.getElementById("<%= txtlos.ClientID %>")?.value) || 1; // LOS = 0 treated as 1

                // Total = PackageRate + (StratificationAmt × LOS) + (SubStratAmt × LOS)
                var total = packageRate + (stratificationAmt * los) + (subStratificationAmt * los);

                // Update total cost
                var txtTotalCost = document.getElementById("<%= txttotalcost.ClientID %>");
                if (txtTotalCost) {
                    txtTotalCost.value = total.toLocaleString('en-IN', { style: 'currency', currency: 'INR' });
                }

                // Subtotal (PackageRate × LOS)
                var subTotal = packageRate * los;
                var lblSubTotal = document.getElementById("<%= lblPackage_SubTotal.ClientID %>");
                if (lblSubTotal) {
                    if (lblSubTotal.tagName === "INPUT" || lblSubTotal.tagName === "TEXTAREA") {
                        lblSubTotal.value = subTotal.toLocaleString('en-IN', { style: 'currency', currency: 'INR' });
                    } else {
                        lblSubTotal.innerText = subTotal.toLocaleString('en-IN', { style: 'currency', currency: 'INR' });
                    }
                }

                // Convert total to words if function exists
                if (typeof convert1 === "function") {
                    var costwords = convert1(total) + " Rupees Only";
                    var txtWords = document.getElementById('<%= Txttcostwords.ClientID %>');
                    var hidWords = document.getElementById('<%= HidCostWords.ClientID %>');
                    if (txtWords) txtWords.value = costwords;
                    if (hidWords) hidWords.value = costwords;
                }
            } catch (err) {
                console.error("Error in CalculateTotalCost(): " + err.message);
            }
        }

        // Ensure event handlers reattach after UpdatePanel partial postbacks

    </script>

    <style>
        .pointer {
    cursor: pointer;
}
        /* Row styles for procedure weights */
        .refno-box {
    font-size: 1.4rem;
    font-weight: 500;
    color: #0d6efd;
    background: #eef4ff;
    border: 1px solid #c9d8ff;
    padding: 6px 14px;
    border-radius: 8px;
    white-space: nowrap;
}

        .amount-card {
    display: inline-block;
    background-color: #f8f9fa;
    border: 1px solid #dee2e6;
    border-radius: 8px;
    padding: 10px 20px;
    margin-top: 8px;
    font-size: 14px;
    font-weight: 500;
    color: #0056b3;
    text-align: center;
    box-shadow: 0 2px 6px rgba(0,0,0,0.1);
}
.amount-card i {
    color: #0d6efd;
}

        .grid-footer-total {
    background-color: #007BFF;   /* Bootstrap blue */
    color: #fff;                 /* White text */
    font-weight: bold;
    border: none !important;     /* Remove table borders */
    border-radius: 0 0 12px 12px; /* Rounded bottom corners */
    text-align: right;
}
.grid-footer-total td {
    border: none !important;     /* Remove cell borders */
    padding: 8px 12px;           /* Nice padding */
}

        /* Card container for tabs */
        #Ul1 {
            position: fixed;
            top: 60px;
            left: 50%;
            transform: translateX(-50%);
            z-index: 999;
            width: 95%;
            background: white;
            border-radius: 16px;
            padding: 12px 16px;
            box-shadow: var(--shadow-lg);
            display: flex;
            justify-content: flex-start;
            gap: 8px;
            flex-wrap: wrap;
            border: none;
        }

            /* Individual nav link styling */
            #Ul1 .nav-link {
                border: none;
                color: var(--text-secondary);
                font-weight: 500;
                padding: 10px 20px;
                border-radius: 12px;
                transition: all 0.3s ease;
                display: flex;
                align-items: center;
                gap: 8px;
                font-size: 14px;
                background: var(--light-gray);
            }

                /* Hover effect for tabs */
                #Ul1 .nav-link:hover {
                    background: var(--secondary-color);
                    color: white;
                    transform: translateY(-2px);
                    box-shadow: var(--shadow-sm);
                }

                /* Active tab style with gradient */
                #Ul1 .nav-link.active {
                    background: linear-gradient(135deg, var(--primary-color), var(--primary-dark));
                    color: white;
                    box-shadow: var(--shadow-md);
                }

        /* Responsive adjustments */
        @media (max-width: 768px) {
            #Ul1 {
                width: 90%;
                padding: 8px 12px;
                gap: 4px;
            }

                #Ul1 .nav-link {
                    flex: 1 1 48%;
                    font-size: 13px;
                    padding: 8px 10px;
                }
        }

        /* Fade-in animation */
        #Ul1.animate-fade-in {
            animation: fadeIn 0.5s ease-in-out;
        }

        @keyframes fadeIn {
            from {
                opacity: 0;
                transform: translateY(-10px);
            }

            to {
                opacity: 1;
                transform: translateY(0);
            }
        }
        @keyframes slideInRight {
  from { transform: translateX(100%); opacity: 0; }
  to { transform: translateX(0); opacity: 1; }
}
@keyframes slideOutRight {
  from { transform: translateX(0); opacity: 1; }
  to { transform: translateX(100%); opacity: 0; }
}
@keyframes shake {
  0%, 100% { transform: translateX(0); }
  20%, 60% { transform: translateX(-8px); }
  40%, 80% { transform: translateX(8px); }
}

.slide-in {
  animation: slideInRight 0.5s ease-out;
}
.slide-out {
  animation: slideOutRight 0.5s ease-in forwards;
}
.shake {
  animation: shake 0.6s ease-in-out;
}
        .cost-display {
            background: linear-gradient(135deg, #f0f9ff, #e0f2fe);
            border-radius: 12px;
            padding: 1rem;
            border: 2px solid #06B6D4;
            text-align: center;
        }

            .cost-display .form-control {
                border: none !important;
                background: transparent !important;
                font-size: 1.8rem;
                font-weight: 700;
                color: #06B6D4;
                text-align: center;
                box-shadow: none !important;
                pointer-events: none; /* acts like label */
            }

        .cost-words {
            color: #64748B;
            font-size: 14px;
            font-style: italic;
            margin-top: 6px;
        }


        /*  .form-control {
    border: 1px solid #e8e8e8;
    height: 40px !important;
}
        .form-select {
            height: 40px !important;
        }
select.form-select {
    height: 40px !important;
    min-height: 40px !important;
    line-height: 40px !important;
}*/
        .input-wrapper {
            position: relative;
            width: 100%;
        }

            .input-wrapper input,
            .input-wrapper .form-control {
                padding-left: 30px !important; /* leave space for ₹ */
            }

            .input-wrapper .currency {
                position: absolute;
                left: 10px;
                top: 50%;
                transform: translateY(-50%);
                color: #4b5563;
                font-size: 14px;
                pointer-events: none;
            }

        .select2-selection__clear {
            display: none !important;
        }
        /* Make nav-tabs fixed at top */
        .sticky-nav-tabs {
            position: sticky;
            top: 100px; /* Match the distance from the top of page where tabs normally start */
            z-index: 900;
            background-color: #fff;
            padding-top: 5px;
            padding-bottom: 5px;
            border-bottom: 1px solid #ddd;
        }

        /* toggle btn start*/
        .tgl {
            position: relative;
            width: 46px;
            height: 22px;
            display: inline-block;
        }

        .tgl-chk {
            opacity: 0;
            width: 0;
            height: 0;
        }

        .tgl span {
            position: absolute;
            inset: 0;
            background: #ccc;
            border-radius: 22px;
            transition: .3s;
        }

            .tgl span:before {
                content: "";
                position: absolute;
                width: 18px;
                height: 18px;
                left: 2px;
                top: 2px;
                background: #fff;
                border-radius: 50%;
                transition: .3s;
            }

        .tgl-chk:checked + span {
            background: #4caf50;
        }

            .tgl-chk:checked + span:before {
                transform: translateX(24px);
            }
        /* toggle btn end*/
    </style>
    <style type="text/css">
        .select2-container--default .select2-results__option--highlighted[aria-selected] {
            background-color: #6a64c5 !important;
            color: white;
        }

        body {
            font-family: 'Open Sans', sans-serif;
        }

        /* Progress Tracker Wrapper */
        .progress-tracker {
            margin: 30px auto;
            padding: 0 10px;
            max-width: 1000px;
        }

        /* Step List */
        .progressbar {
            counter-reset: step;
            display: flex;
            justify-content: space-between;
            list-style: none;
            padding: 0;
            margin: 0;
        }

            /* Each Step */
            .progressbar li {
                position: relative;
                text-align: center;
                flex: 1;
            }

                /* Connecting lines */
                .progressbar li::before,
                .progressbar li::after {
                    content: '';
                    position: absolute;
                    top: 18px;
                    height: 3px;
                    background-color: #ddd;
                    z-index: 0;
                }

                .progressbar li::before {
                    left: -50%;
                    width: 100%;
                }

                .progressbar li:first-child::before {
                    content: none;
                }

        /* Circle Number */
        .step-number {
            display: inline-block;
            background: #ddd;
            color: white;
            width: 36px;
            height: 36px;
            line-height: 36px;
            border-radius: 50%;
            position: relative;
            z-index: 1;
            margin-bottom: 5px;
            font-weight: bold;
        }

        /* Step Title */
        .step-title {
            display: block;
            font-size: 13px;
            color: #555;
        }

        /* Active Step */
        .progressbar li.active .step-number {
            background: #0c95be;
        }

        .progressbar li.active .step-title {
            color: #0c95be;
        }

        /* Completed Steps */
        .progressbar li.done .step-number {
            background: #a93900;
        }

        .progressbar li.done .step-title {
            color: #a93900;
        }

        /* Show connecting lines only after .active or .done */
        .progressbar li.done::before,
        .progressbar li.active::before {
            background-color: #a93900;
        }

        a {
            color: #dee2e5;
            text-decoration: none;
        }
   

    </style>
    <%--<script type="text/javascript"> 
    var i = 1;
    $('.progress .circle').removeClass().addClass('circle');
    $('.progress .bar').removeClass().addClass('bar');

    var progressInterval = setInterval(function () {
        $('.progress .circle:nth-of-type(' + i + ')').addClass('active');
        $('.progress .circle:nth-of-type(' + (i - 1) + ')').removeClass('active').addClass('done');
        $('.progress .circle:nth-of-type(' + (i - 1) + ') .label').html('✔');
        $('.progress .bar:nth-of-type(' + (i - 1) + ')').addClass('active');
        $('.progress .bar:nth-of-type(' + (i - 2) + ')').removeClass('active').addClass('done');
        i++;
        if (i > 6) clearInterval(progressInterval);
    }, 1500);
</script>--%>
    <style type="text/css">
        .custom-async-upload input[type="file"]::file-selector-button {
            background-color: #048680; /* Bootstrap btn-danger red */
            color: white;
            border: none;
            padding: 5px 12px;
            border-radius: 4px;
            cursor: pointer;
        }



            .custom-async-upload input[type="file"]::file-selector-button:hover {
                background-color: #084298;
            }
          .effcost-high {
    color: #2E8B57 !important; /* SeaGreen */
   
}

.effcost-medium {
    color: #FF8C00 !important; /* DarkOrange */
   
}

.effcost-low {
    color: #708090 !important; /* SlateGray */
}

    </style>
    <script type="text/javascript">
        function UploadButtonClick() {
            $(document).ready(function () {
                // alert("Sanjeev");
                $("#btnRefreshUploads").click();
            });
        }

        $(function () {
            $("#txtPackage").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: "/api/Common/GetPackageRate",
                        type: "POST",
                        contentType: "application/json",
                        data: JSON.stringify({
                            PrefixText: request.term,
                            Count: 10,
                            ContextKey: "H|DEMOTPA|DEMOH01"
                        }),
                        success: function (data) {
                            response($.map(data, function (item) {
                                var parts = item.split("|");
                                return {
                                    label: parts[0],
                                    value: parts[0],
                                    data: parts[1]
                                };
                            }));
                        }
                    });
                },
                minLength: 3,
                select: function (event, ui) {
                    $("#hfSelectedPackage").val(ui.item.data);
                }
            });

            if (typeof window.allowedPastDays !== "undefined") {
                var minDate = -window.allowedPastDays;  
                $("#<%= txtFromDate.ClientID %>").datepicker("destroy");

               $("#<%= txtFromDate.ClientID %>").datepicker({
                   dateFormat: "dd/mm/yy",
                   maxDate: 0,
                   minDate: minDate,        // allowedpastdays 30 or 5 days
                   changeMonth: true,
                   changeYear: true
               });
           }

        });
    </script>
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
    <script type="text/javascript">
        // Initialize the datepicker for all elements with class 'datepicker'
        $(document).ready(function () {
            $('.datepicker').datepicker({
                format: 'dd/mm/yyyy',  // Set the format for the datepicker
                autoclose: true,       // Automatically close the calendar after selecting a date
                todayHighlight: true   // Highlight today's date
            });
        });
    </script>
    <script type="text/javascript">
        function activateTab(tabId) {
            // alert(tabId);
            // Remove the 'active' class from all tabs
            document.querySelectorAll('.nav-link').forEach(function (tab) {
                tab.classList.remove('active');
            });

            // Remove 'active' class from all tab content
            document.querySelectorAll('.tab-pane').forEach(function (tabContent) {
                tabContent.classList.remove('show', 'active');
            });

            // Add 'active' class to the specific tab
            var tabToActivate = document.getElementById(tabId);
            tabToActivate.classList.add('active');

            // Get the corresponding tab content (the href matches the id of the content)
            var tabContentId = tabToActivate.getAttribute('href').substring(1); // Remove the '#' from href
            var tabContentToActivate = document.getElementById(tabContentId);

            // Add 'active' class to the corresponding tab content
            tabContentToActivate.classList.add('show', 'active');

            // Optional: Activate the corresponding tab content by triggering the Bootstrap tab
            var bootstrapTab = new bootstrap.Tab(tabToActivate);
            bootstrapTab.show();
        }
    </script>
    <script type="text/javascript" language="javascript">
        function showCustomAlert_COM(type, title, message, subtext, buttonText, callback) {
            const container = document.getElementById("CustomAlert");
            const icon = document.getElementById("CustomAlertIcon");
            const titleEl = document.getElementById("CustomAlertTitle");
            const msgEl = document.querySelector(".custom-alert-message");
            const subtextEl = document.querySelector(".custom-alert-subtext");
            const btn = document.getElementById("CustomAlertBtn");

            // Reset previous styles
            icon.className = "custom-alert-icon";
            titleEl.className = "fw-bold";
            btn.className = "btn rounded-pill px-4";

            // Apply alert styles by type
            if (type === 'success') {
                icon.innerHTML = '<i class="fas fa-check-circle fa-beat" style="font-size: 50px !important; color: #a93900;"></i>';
                titleEl.classList.add("text-success");
                btn.classList.add("btn-success");
            } else if (type === 'danger' || type === 'error') {
                icon.innerHTML = '<i class="fas fa-times-circle fa-shake" style="font-size: 50px !important; color: #dc3545;"></i>';
                titleEl.classList.add("text-danger");
                btn.classList.add("btn-danger");
            } else if (type === 'warning') {
                icon.innerHTML = '<i class="fas fa-exclamation-triangle fa-bounce" style="font-size: 50px !important; color: #ffc107;"></i>';
                titleEl.classList.add("text-warning");
                btn.classList.add("btn-warning");
            } else if (type === 'info') {
                icon.innerHTML = '<i class="fas fa-info-circle gradient-icon" style="font-size: 50px !important;"></i>';
                titleEl.classList.add("gradient-icon");
                btn.classList.add("btn-gradient-icon");
            }

            // Set dynamic content
            titleEl.innerText = title;
            msgEl.innerHTML = formatMessage(message);
            subtextEl.innerHTML = subtext;
            btn.innerText = buttonText;

            // Show alert
            container.classList.remove("d-none");

            // Close button action
            btn.onclick = function () {
                container.classList.add("d-none");
                if (typeof callback === 'function') {
                    callback(); // ✅ Execute the callback after closing
                }
            };
        }
        function formatMessage(input) {
            const items = input.split('~').filter(item => item.trim() !== '');
            let html = "Thank you for your request.<ul style='list-style-type:none;padding:0;'>";
            items.forEach(item => {
                html += `<li><span class='form-label small'>${item.trim()}</span></li>`;
            });
            html += "</ul>";
            return html;
        }
        function showMessage(message) {
            //alert(message);
            document.getElementById('<%= Lblmsg.ClientID %>').innerText = message;
            setTimeout(function () {
                $('.modal-backdrop').remove();
                var modal = new bootstrap.Modal(document.getElementById('alertModal'));
                modal.show();
            }, 200);

            return false;
        }
        function HideMessage() {
            // Hide the modal
            $('#alertModal').modal('hide');
        }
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

    </script>
    <script type="text/javascript" language="javascript" id="jscal1x">
        // document.write(getCalendarStyles());
        //var cal1x = new CalendarPopup("testdiv1");
        //cal1x.showNavigationDropdowns();
        //var cal2x = new CalendarPopup("testdiv2");
        //cal2x.showNavigationDropdowns();
        //var cal3x = new CalendarPopup("testdiv3");
        //cal3x.showNavigationDropdowns();

        //Added by Vigneshvel On 30-08-2024 {Hide calendar controls, if date not selected}
        document.addEventListener('click', function (event) {
            // Ignore clicks on the toggle switch (checkbox or slider)
            if (event.target.classList.contains("tgl-chk") ||
                event.target.closest(".tgl")) {
                return;
            }
            var clickedElement = event.target;
            var id = clickedElement.id;
            if (!id) {
                var parentWithId = clickedElement.closest('[id]');
                if (parentWithId) {
                    id = parentWithId.id;
                }
            }
            if (id == 'Div1' || id == 'a1')
                document.getElementById('Div1').style.display = 'block';
            else
                document.getElementById('Div1').style.display = 'none';
            if (id == 'Div2' || id == 'anchor121')
                document.getElementById('Div2').style.display = 'block';
            else
                document.getElementById('Div2').style.display = 'none';
            if (id == 'Div3' || id == 'a3')
                document.getElementById('Div3').style.display = 'block';
            else
                document.getElementById('Div3').style.display = 'none';
            if (id == 'Div4' || id == 'a4')
                document.getElementById('Div4').style.display = 'block';
            else
                document.getElementById('Div4').style.display = 'none';
            if (id == 'Div5' || id == 'a5')
                document.getElementById('Div5').style.display = 'block';
            else
                document.getElementById('Div5').style.display = 'none';

            if (id == 'testdiv1' || id == 'anchor1x' || id == 'anchor2x' || id == 'anchorFollowup')
                document.getElementById('testdiv1').style.display = 'block';
            else
                document.getElementById('testdiv1').style.display = 'none';


            if (id == 'testdiv3' || id == 'anchor3x') {
                document.getElementById('testdiv3').style.display = 'block';
                //document.getElementById('testdiv3').style.position = 'absolute';
            }
            else
                document.getElementById('testdiv3').style.display = 'none';
        });

        function closeCalendarOnClickOutside(event, calendarPopup) {
            alert(1);
            var calendarDiv = document.getElementById(calendarPopup.divName);
            calendarPopup.hideCalendar();
            // If the click is outside the calendar div and the anchor, hide the calendar
            if (!calendarDiv.contains(event.target) && event.target !== calendarPopup.lastAnchor) {
                calendarPopup.hideCalendar();

                // Remove the event listener after hiding the calendar
                document.removeEventListener('click', arguments.callee);
            }
        }
    </script>
    <script language="javascript" type="text/javascript">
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


            //if (btn_name == "confirm") {
            //    retvalue = FinalValidation();
            //    if (retvalue == false) {
            //        return false;
            //    }
            //}


            //if (btn_name == "confirm" && (aaSeeding == "N")) {
            //    $find('MPsave_AadhaarSeeding').show();
            //    return false;ModalPopupSave
            //}

            if (btn_name == "confirm") {
                $find('MPsave').show();
                return false;
            }

            return true;
        }
        //function FinalValidate(btntype)
        //{
        //    $find('MPsave').hide(); 
        //}

        function date1() {
            //alert(1);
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
            if (parseInt(Min) < 0) {
                document.getElementById("<%=TxtMin.ClientID%>").value = "0";
            }
        }
        function ValidateDate() {
            var lmpdt = document.getElementById('<%=txtlmp.ClientID %>');
            if (lmpdt) {
                if (lmpdt.value.length > 0) {
                    if (isDate1(lmpdt.value) == false) {
                        lmpdt.focus();
                        return false;
                    }
                }
            }


            var edddt = document.getElementById('<%=txtedd.ClientID %>');
            if (edddt) {
                if (edddt.value.length > 0) {
                    if (isDate1(edddt.value) == false) {
                        edddt.focus();
                        return false;
                    }
                }
            }

            var injdt = document.getElementById('<%=txtinjurydate.ClientID %>');
            if (injdt) {
                if (injdt.value.length > 0) {
                    if (isDate1(injdt.value) == false) {
                        injdt.focus();
                        return false;
                    }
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

        }

        var isvalid = false;
        function SetContextKey(flag) {
            a = document.getElementById('<%=DdlProvider.ClientID %>').value;
            b = document.getElementById('<%=LBLRefId.ClientID %>').innerHTML; //Added by vinoth
            // a = 'H|' + a;
            a = 'H|' + a + '|' + b; //Added by vinoth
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
                document.getElementById('<%=txtPackage_Count.ClientID %>').disabled = true;
            }
            ShowHideMaternity();
        }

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
            //debugger
            var noofstayCount = 0;
            console.log(source);
            console.log(eventArgs);
            var rates = eventArgs.get_value();
            var pkg = rates.split("-");
            rates = pkg[0];
            var txtid = source.get_element().id;

            var noofStay = pkg[2];
            noofstayCount = pkg[3];


            var TxtControl = new Array("TxtPackage", "TxtPackage1", "TxtPackage2", "TxtPackage3", "TxtPackage4", "TxtPackage5", "TxtPackage6", "TxtPackage7", "TxtPackage8", "TxtPackage9")
            var HidControl = new Array("<%=TxtHidRebind.ClientID %>", "<%=TxtHidRebind1.ClientID %>", "<%=TxtHidRebind2.ClientID %>", "<%=TxtHidRebind3.ClientID %>", "<%=TxtHidRebind4.ClientID %>", "<%=TxtHidRebind5.ClientID %>", "<%=TxtHidRebind6.ClientID %>", "<%=TxtHidRebind7.ClientID %>", "<%=TxtHidRebind8.ClientID %>", "<%=TxtHidRebind9.ClientID %>")
            var DdlControl = new Array("<%=DdlPackageRate.ClientID %>", "<%=DdlPackageRat1.ClientID %>", "<%=DdlPackageRat2.ClientID %>", "<%=DdlPackageRat3.ClientID %>", "<%=DdlPackageRat4.ClientID %>", "<%=DdlPackageRat5.ClientID %>", "<%=DdlPackageRat6.ClientID %>", "<%=DdlPackageRat7.ClientID %>", "<%=DdlPackageRat8.ClientID %>", "<%=DdlPackageRat9.ClientID %>")
            var pack = new Array("<%=hidpack1.ClientID %>", "<%=hidpack2.ClientID %>", "<%=hidpack3.ClientID %>", "<%=hidpack4.ClientID %>", "<%=hidpack5.ClientID %>", "<%=hidpack6.ClientID %>", "<%=hidpack7.ClientID %>", "<%=hidpack8.ClientID %>", "<%=hidpack9.ClientID %>", "<%=hidpack10.ClientID %>")

            var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay.ClientID %>", "<%=hidPackage1_NoofStay.ClientID %>", "<%=hidPackage2_NoofStay.ClientID %>", "<%=hidPackage3_NoofStay.ClientID %>", "<%=hidPackage4_NoofStay.ClientID %>", "<%=hidPackage5_NoofStay.ClientID %>", "<%=hidPackage6_NoofStay.ClientID %>", "<%=hidPackage7_NoofStay.ClientID %>", "<%=hidPackage8_NoofStay.ClientID %>", "<%=hidPackage9_NoofStay.ClientID %>")
            var PkgCntControl = new Array("<%=txtPackage_Count.ClientID %>", "<%=txtPackage1_Count.ClientID %>", "<%=txtPackage2_Count.ClientID %>", "<%=txtPackage3_Count.ClientID %>", "<%=txtPackage4_Count.ClientID %>", "<%=txtPackage5_Count.ClientID %>", "<%=txtPackage6_Count.ClientID %>", "<%=txtPackage7_Count.ClientID %>", "<%=txtPackage8_Count.ClientID %>", "<%=txtPackage9_Count.ClientID %>");
            var PkgSubTotControl = new Array("<%=lblPackage_SubTotal.ClientID %>", "<%=lblPackage1_SubTotal.ClientID %>", "<%=lblPackage2_SubTotal.ClientID %>", "<%=lblPackage3_SubTotal.ClientID %>", "<%=lblPackage4_SubTotal.ClientID %>", "<%=lblPackage5_SubTotal.ClientID %>", "<%=lblPackage6_SubTotal.ClientID %>", "<%=lblPackage7_SubTotal.ClientID %>", "<%=lblPackage8_SubTotal.ClientID %>", "<%=lblPackage9_SubTotal.ClientID %>")

            var pkgNoofStayCountControl = new Array("<%=hidPackage_NoofStay_Count.ClientID %>", "<%=hidPackage1_NoofStay_Count.ClientID %>", "<%=hidPackage2_NoofStay_Count.ClientID %>", "<%=hidPackage3_NoofStay_Count.ClientID %>", "<%=hidPackage4_NoofStay_Count.ClientID %>", "<%=hidPackage5_NoofStay_Count.ClientID %>", "<%=hidPackage6_NoofStay_Count.ClientID %>", "<%=hidPackage7_NoofStay_Count.ClientID %>", "<%=hidPackage8_NoofStay_Count.ClientID %>", "<%=hidPackage9_NoofStay_Count.ClientID %>")
            var txtHidstayhid = new Array("<%=txtHidstay.ClientID %>", "<%=txtHidstay1.ClientID %>", "<%=txtHidstay2.ClientID %>", "<%=txtHidstay3.ClientID %>", "<%=txtHidstay4.ClientID %>", "<%=txtHidstay5.ClientID %>", "<%=txtHidstay6.ClientID %>", "<%=txtHidstay7.ClientID %>", "<%=txtHidstay8.ClientID %>", "<%=txtHidstay9.ClientID %>")


            document.getElementById("TR_UploadAppFile").style.display = 'none';
            document.getElementById("hidUploadAppFile").value = '0';

            for (var i = 0; i < TxtControl.length; i++) {
                if (txtid == TxtControl[i]) {
                    if (pkg[1] == 'True') {
                        document.getElementById(pack[i]).value = '1';
                    }
                    else {
                        document.getElementById(pack[i]).value = '0';
                    }

                    //document.getElementById(PkgCntControl[i]).value = "0";
                    document.getElementById(pkgNoofStayControl[i]).value = noofStay;
                    document.getElementById(pkgNoofStayCountControl[i]).value = noofstayCount;
                    document.getElementById(txtHidstayhid[i]).value = "";
                    if (noofStay.toLowerCase() == "yes") {
                        //document.getElementById(PkgCntControl[i]).removeAttribute('disabled');
                        document.getElementById(PkgCntControl[i]).disabled = false;
                    }
                    else {
                        //document.getElementById(PkgCntControl[i]).setAttribute('disabled', true);
                        document.getElementById(PkgCntControl[i]).disabled = true;
                    }

                }
                if (document.getElementById(pack[i]).value == '1') {

                    document.getElementById("TR_UploadAppFile").style.display = 'Inline';
                    document.getElementById("TR_UploadAppFile").style.display = 'table-row';
                    document.getElementById("FileCommte").style.display = 'table-row';
                    document.getElementById("FileCommte").style.display = 'Inline';
                    document.getElementById("hidUploadAppFile").value = '1';
                    document.getElementById("hidUploadAppFileVAL").value = '1';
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


            for (var i = 0; i < TxtControl.length; i++) {
                if (txtid == TxtControl[i]) {
                    document.getElementById(HidControl[i]).value = rates;
                    if (rates.length >= 1) {
                        isvalid = true;
                        document.getElementById(DdlControl[i]).disabled = false;
                        var pkgRate = rates.split("|");

                        var ddl = document.getElementById(DdlControl[i]);
                        var theOption = new Option;
                        theOption.text = "Select";
                        theOption.value = "Select";
                        ddl.options[0] = theOption;
                        for (var j = 0; j < pkgRate.length; j++) {
                            if (pkgRate[j].length > 0) {
                                theOption = new Option;
                                theOption.text = pkgRate[j];
                                theOption.value = pkgRate[j];
                                ddl.options[j + 1] = theOption;
                            }
                        }
                    }
                    else {
                        //document.getElementById(txtid).value = "";
                    }
                }
            }

        }

        function ValidatePackagename(control, ddlcontrol, ddlpkgCntCtrl) {
            if (control.value.length > 0) {
                if (!isvalid) {
                    alert('Please Enter Valid Packagename');
                    control.value = "";
                    var theOption1 = new Option;
                    theOption1.text = "Select";
                    theOption1.value = "Select";
                    ddlcontrol.options[0] = theOption1;
                    ddlcontrol.options[1] = theOption1;

                    ddlpkgCntCtrl.value = "0";

                    isvalid = true;
                    CalculateTrCost();
                    return false;
                }
            }
            else {
                ddlcontrol.value = "Select";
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
        function fillCostWordsFromHidden() {
            var totalAmt = document.getElementById('<%= txtTotalAppAmt.ClientID %>').value || "0";
            var words = convert1(parseInt(totalAmt)) + " Rupees Only";
            document.getElementById('<%= Txttcostwords.ClientID %>').value = words;
            document.getElementById('<%= HidCostWords.ClientID %>').value = words; ds = convert1(rupees) + " Rupees Only";
        }
       <%-- function CalculateTotalCost() {
            try {
                // Get values from server controls
                var rate = parseFloat(document.getElementById("<%= DdlPackageRate.ClientID %>").value) || 0;
                var days = parseInt(document.getElementById("<%= txtlos.ClientID %>").value) || 1;

                // Calculate subtotal
                var subTotal = rate * days;

                // Set subtotal
                document.getElementById("<%= lblPackage_SubTotal.ClientID %>").value = subTotal;

                // Update total amount (both visible and hidden)
                document.getElementById("<%= txtTotalAppAmt.ClientID %>").value = subTotal;
                document.getElementById("<%= txttotalcost.ClientID %>").value = subTotal;
                document.getElementById("<%= hidtcost.ClientID %>").value = subTotal;

                // Convert total cost to words (optional function, assumed defined elsewhere)
                var costwords = convert1(subTotal) + " Rupees Only";
                document.getElementById('<%= Txttcostwords.ClientID %>').value = costwords;
                document.getElementById('<%= HidCostWords.ClientID %>').value = costwords;
            } catch (err) {
                console.error("Error in CalculateTrCost(): " + err.message);
            }

        }--%>
        function isNumberKey_new(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;

            // Allow: backspace (8), tab (9), delete (46), arrow keys (37-40)
            if (charCode === 8 || charCode === 9 || charCode === 46 ||
                (charCode >= 37 && charCode <= 40)) {
                return true;
            }

            // Allow only numbers (48–57 are ASCII codes for 0–9)
            if (charCode < 48 || charCode > 57) {
                return false;
            }
            return true;
        }


        function validateLOS(input) {
            var allowed = parseInt(document.getElementById('<%= lbllos.ClientID %>').innerText || "0");
            var entered = parseInt(input.value || "0");

            // If not a number, reset but don’t block typing
            if (isNaN(entered)) {
                input.value = "";
                return;
            }

            if (entered > allowed) {
                alert("Entered LOS exceeds allowed limit!");
                input.value = allowed; // reset only when invalid
            }
        }
     <%--   function parseAmount(value) {
            if (!value) return 0;

            // Remove currency symbols, commas, spaces, NBSP
            value = value.toString()
                .replace(/\u00A0/g, '')       // NBSP
                .replace(/[₹$,]/g, '')        // ₹ $ ,
                .replace(/\s+/g, '')          // all spaces
                .trim();

            return parseFloat(value) || 0;
        }

        function CalculateTotalCost() {
            try {
                // Helper to safely get numeric value from input or label
                function getNumericValue(ctrlId) {
                    var el = document.getElementById(ctrlId);
                    if (!el) return 0;
                    var raw = el.value || el.innerText || "0"; // read value or innerText
                    return parseAmount(raw);
                }

                // Read values
                var packageRate = getNumericValue("<%= DdlPackageRate.ClientID %>");
        var stratificationAmt = getNumericValue("<%= txtStratificationAmt.ClientID %>");
        var subStratificationAmt = getNumericValue("<%= txtSubStratificationAmt.ClientID %>");
                var los = parseInt(document.getElementById("<%= txtlos.ClientID %>")?.value) || 1; // LOS = 0 treated as 1
                alert(stratificationAmt);
        // Formula: Total = PackageRate + (StratAmt × LOS) + (SubStratAmt × LOS)
        var total = (packageRate) + (stratificationAmt * los) + (subStratificationAmt * los);

        // Display result
        var txtTotalCost = document.getElementById("<%= txttotalcost.ClientID %>");
        if (txtTotalCost) {
            txtTotalCost.value = total.toLocaleString('en-IN', { style: 'currency', currency: 'INR' });
        }

        // Subtotal (PackageRate × LOS)
        var subTotal = packageRate * los;
        var lblSubTotal = document.getElementById("<%= lblPackage_SubTotal.ClientID %>");
        if (lblSubTotal) {
            if (lblSubTotal.tagName === "INPUT" || lblSubTotal.tagName === "TEXTAREA") {
                lblSubTotal.value = subTotal.toLocaleString('en-IN', { style: 'currency', currency: 'INR' });
            } else {
                lblSubTotal.innerText = subTotal.toLocaleString('en-IN', { style: 'currency', currency: 'INR' });
            }
        }

        // Convert total cost to words if function exists
        if (typeof convert1 === "function") {
            var costwords = convert1(total) + " Rupees Only";
            var txtWords = document.getElementById('<%= Txttcostwords.ClientID %>');
                    var hidWords = document.getElementById('<%= HidCostWords.ClientID %>');
                    if (txtWords) txtWords.value = costwords;
                    if (hidWords) hidWords.value = costwords;
                }

            } catch (err) {
                console.error("Error in CalculateTotalCost(): " + err.message);
            }
        }--%>



        function convert1(number) {
            var a = [
                '', 'One', 'Two', 'Three', 'Four', 'Five', 'Six', 'Seven',
                'Eight', 'Nine', 'Ten', 'Eleven', 'Twelve', 'Thirteen',
                'Fourteen', 'Fifteen', 'Sixteen', 'Seventeen', 'Eighteen', 'Nineteen'
            ];
            var b = ['', '', 'Twenty', 'Thirty', 'Forty', 'Fifty', 'Sixty', 'Seventy', 'Eighty', 'Ninety'];

            if ((number = number.toString()).length > 9) return 'Overflow';
            var n = ('000000000' + number).substr(-9).match(/^(\d{2})(\d{2})(\d{2})(\d{3})$/);
            if (!n) return '';

            var str = '';

            // Crores
            str += (n[1] != '00') ?
                ((a[Number(n[1])] || b[n[1][0]] + ' ' + a[n[1][1]]) + ' Crore ') : '';

            // Lakhs
            str += (n[2] != '00') ?
                ((a[Number(n[2])] || b[n[2][0]] + ' ' + a[n[2][1]]) + ' Lakh ') : '';

            // Thousands
            str += (n[3] != '00') ?
                ((a[Number(n[3])] || b[n[3][0]] + ' ' + a[n[3][1]]) + ' Thousand ') : '';

            // Last 3 digits (Hundreds + Tens + Units)
            var last3 = n[4];
            var hundredsDigit = parseInt(last3[0]);
            var tensUnits = parseInt(last3.substring(1));

            if (hundredsDigit > 0) {
                str += a[hundredsDigit] + ' Hundred ';
            }

            if (tensUnits > 0) {
                if (tensUnits < 20) {
                    str += a[tensUnits] + ' ';
                } else {
                    str += b[parseInt(last3[1])] + ' ' + a[parseInt(last3[2])] + ' ';
                }
            }

            return str.trim();
        }

        function CalculateTrCost() {


            <%--var PkgCntControl = new Array("<%=txtPackage_Count.ClientID %>", "<%=txtPackage1_Count.ClientID %>", "<%=txtPackage2_Count.ClientID %>", "<%=txtPackage3_Count.ClientID %>", "<%=txtPackage4_Count.ClientID %>", "<%=txtPackage5_Count.ClientID %>", "<%=txtPackage6_Count.ClientID %>", "<%=txtPackage7_Count.ClientID %>", "<%=txtPackage8_Count.ClientID %>", "<%=txtPackage9_Count.ClientID %>");
            var PkgSubTotControl = new Array("<%=lblPackage_SubTotal.ClientID %>", "<%=lblPackage1_SubTotal.ClientID %>", "<%=lblPackage2_SubTotal.ClientID %>", "<%=lblPackage3_SubTotal.ClientID %>", "<%=lblPackage4_SubTotal.ClientID %>", "<%=lblPackage5_SubTotal.ClientID %>", "<%=lblPackage6_SubTotal.ClientID %>", "<%=lblPackage7_SubTotal.ClientID %>", "<%=lblPackage8_SubTotal.ClientID %>", "<%=lblPackage9_SubTotal.ClientID %>");
            var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay.ClientID %>", "<%=hidPackage1_NoofStay.ClientID %>", "<%=hidPackage2_NoofStay.ClientID %>", "<%=hidPackage3_NoofStay.ClientID %>", "<%=hidPackage4_NoofStay.ClientID %>", "<%=hidPackage5_NoofStay.ClientID %>", "<%=hidPackage6_NoofStay.ClientID %>", "<%=hidPackage7_NoofStay.ClientID %>", "<%=hidPackage8_NoofStay.ClientID %>", "<%=hidPackage9_NoofStay.ClientID %>")

            var DdlControl = new Array("<%=DdlPackageRate.ClientID %>", "<%=DdlPackageRat1.ClientID %>", "<%=DdlPackageRat2.ClientID %>", "<%=DdlPackageRat3.ClientID %>", "<%=DdlPackageRat4.ClientID %>", "<%=DdlPackageRat5.ClientID %>", "<%=DdlPackageRat6.ClientID %>", "<%=DdlPackageRat7.ClientID %>", "<%=DdlPackageRat8.ClientID %>", "<%=DdlPackageRat9.ClientID %>")

            var trcost = 0;
            for (var i = 0; i < DdlControl.length; i++) {
                if (document.getElementById(DdlControl[i])) {
                    var pkgrate = document.getElementById(DdlControl[i]).value;
                    var pkgcnt = document.getElementById(PkgCntControl[i]).value;
                    var pkgNoofStay = document.getElementById(pkgNoofStayControl[i]).value;

                    //if ((pkgrate.length > 1) && (pkgrate != "Select")) {
                    //    trcost += parseFloat(pkgrate);
                    //}
                    document.getElementById(PkgSubTotControl[i]).value = "";
                    if ((pkgrate.length >= 1) && (pkgrate != "Select")) {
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
            //document.getElementById("txttcost").value=trcost; 
            //Added by Nithya on 27/10/2014 - procedure capping 
            var tAppCost = document.getElementById("txtTotalAppAmt").value;
            document.getElementById("txttcost").value = trcost - tAppCost;
            document.getElementById("hidtcost").value = document.getElementById("txttcost").value;
            //END

            var costwords = convert1(document.getElementById("txttcost").value) + " Rupees Only";
            document.getElementById('<%=Txttcostwords.ClientID%>').value = costwords;
            document.getElementById('<%=HidCostWords.ClientID%>').value = costwords;--%>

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

    </script>
    <script type="text/javascript" language="javascript">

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

            //ShowHideMaternity();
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
                // document.getElementById('TRMAT0').style.display = 'none';
                // document.getElementById('TRMAT1').style.display = 'none';
                // document.getElementById('TRMAT2').style.display = 'none'; 
                // document.getElementById('TRMAT3').style.display = 'none'; 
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
            var IsValid = true;
            if (IsValid && document.getElementById('<%=txtAttendeeName.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtAttendeeName.ClientID%>").value, "Attendee Name");
            }
            if (IsValid && document.getElementById('<%=txtReferredHospital.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtReferredHospital.ClientID%>").value, "Referred Hospital");
            }
            if (IsValid && document.getElementById('<%=txtPatinetHCvillage.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPatinetHCvillage.ClientID%>").value, "Patient village");
            }

          <%--  if (IsValid && document.getElementById('<%=txtailment.ClientID %>').value.length < 3) {
                alert("Please Enter Admission Ailment");
                document.getElementById('<%=txtailment.ClientID %>').focus();
                IsValid = false;
            }--%>
            if (IsValid && document.getElementById('<%=txtailment.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtailment.ClientID%>").value, "Chief Complaints");
            }
            if (IsValid && document.getElementById('<%=txtdofpail.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtdofpail.ClientID%>").value, "Duration of Present Ailment");
            }
            if (IsValid && document.getElementById('<%=txtehistory.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtehistory.ClientID%>").value, "Past History of Present Ailment");
            }
            if (IsValid && document.getElementById('<%=txtcfinding.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtcfinding.ClientID%>").value, "Relevant Clinical Findings");
            }
            if (IsValid && document.getElementById('<%=TxtComplication.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtComplication.ClientID%>").value, "Chronic/ Pre-Existing Disease/ Operation");
            }
           <%-- if (IsValid && document.getElementById('<%=txtpdiagnosis1.ClientID %>').value.length < 3) {
                alert("Please Enter Diagnosis");
                document.getElementById('<%=txtpdiagnosis1.ClientID %>').focus();
                IsValid = false;
            }--%>
            if (IsValid && document.getElementById('<%=txtpdiagnosis1.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtpdiagnosis1.ClientID%>").value, "Diagnosis");
            }
            if (IsValid && document.getElementById('<%=txtpdiagnosis2.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtpdiagnosis2.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtpdiagnosis2.ClientID%>").value, "Diagnosis 2");
                }
            }
            if (IsValid && document.getElementById('<%=TxtICD1.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtICD1.ClientID%>").value, "Diagnosis ICD Code");
            }
            if (IsValid && document.getElementById('<%=TxtICD2.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtICD2.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtICD2.ClientID%>").value, "Diagnosis ICD Code2");
                }
            }
            if (IsValid && window.document.forms[0].rbtnTreatementType[0].checked == true) {
                if (IsValid && document.getElementById("txtmedical").value < 3) {
                    alert("Please Enter Medical Management");
                    document.getElementById('<%=txtmedical.ClientID %>').focus();
                    IsValid = false;
                }
            }
            else {
                if (IsValid && document.getElementById("txtsmanage").value < 3) {
                    alert("Please Enter Surgical Management");
                    document.getElementById('<%=txtsmanage.ClientID %>').focus();
                    IsValid = false;
                }
            }
            if (IsValid && document.getElementById('<%=txtinvest.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtinvest.ClientID%>").value, "Investigations");
            }
            if (IsValid && document.getElementById('<%=TxtCPT1.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCPT1.ClientID%>").value, "Investigations ICD 10 PCS Code");
            }

            if (IsValid && document.getElementById('<%=txtintensive.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtintensive.ClientID%>").value, "Intensive Care");
            }
            if (IsValid && document.getElementById('<%=TxtCPT2.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCPT2.ClientID%>").value, "Intensive Care ICD 10 PCS Code");
            }
            if (IsValid && document.getElementById('<%=txtmedical.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtmedical.ClientID%>").value, "Medical Management");
            }
            if (IsValid && document.getElementById('<%=TxtCPT3.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCPT3.ClientID%>").value, "Medical Management ICD 10 PCS Code");
            }
            if (IsValid && document.getElementById('<%=txtsmanage.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtsmanage.ClientID%>").value, "Surgical Management");
            }
            if (IsValid && document.getElementById('<%=TxtCPT4.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCPT4.ClientID%>").value, "Surgical Management ICD 10 PCS Code");
            }
            if (IsValid && document.getElementById('<%=txtprothers.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtprothers.ClientID%>").value, "Other Treatments");
            }
            if (IsValid && document.getElementById('<%=TxtCPT5.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCPT5.ClientID%>").value, "Other Treatments ICD 10 PCS Code");
            }
            if (IsValid && document.getElementById('<%=txtBP.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtBP.ClientID%>").value, "Clinical Findings BP");
            }
            if (IsValid && document.getElementById('<%=Txtpulse.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txtpulse.ClientID%>").value, "Clinical Findings Pulse");
            }
            if (IsValid && document.getElementById('<%=txtCVS.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtCVS.ClientID%>").value, "Clinical Findings C.V.S");
            }
            if (IsValid && document.getElementById('<%=txtPA.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPA.ClientID%>").value, "Clinical Findings P.A");
            }
            if (IsValid && document.getElementById('<%=txtRS.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRS.ClientID%>").value, "Clinical Findings R.S");
            }
            if (IsValid && document.getElementById('<%=TxtCNS.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCNS.ClientID%>").value, "Clinical Findings CNS");
            }
            if (IsValid && document.getElementById('<%=txtTemperature.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtTemperature.ClientID%>").value, "Clinical Findings Temperature");
            }
            if (IsValid && document.getElementById('<%=txtHT.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtHT.ClientID%>").value, "Pre-Existing Diseases Hyper Tension");
            }
            if (IsValid && document.getElementById('<%=txtDiabetic.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtDiabetic.ClientID%>").value, "Pre-Existing Diseases Diabetes");
            }
            if (IsValid && document.getElementById('<%=txtHeart.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtHeart.ClientID%>").value, "Pre-Existing Diseases Heart");
            }
            if (IsValid && document.getElementById('<%=txtcopd.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtcopd.ClientID%>").value, "Pre-Existing Diseases COPD");
            }
            if (IsValid && document.getElementById('<%=txtstd.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtstd.ClientID%>").value, "Pre-Existing Diseases S.T.D./HIV");
            }
            if (IsValid && document.getElementById('<%=txtAsthama.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtAsthama.ClientID%>").value, "Pre-Existing Diseases Asthama");
            }
            if (IsValid && document.getElementById('<%=TxtEpilepsy.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtEpilepsy.ClientID%>").value, "Pre-Existing Diseases Epilepsy");
            }
            if (IsValid && document.getElementById('<%=TxtCancer.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCancer.ClientID%>").value, "Pre-Existing Diseases Cancer");
            }
            if (IsValid && document.getElementById('<%=TxtArthritis.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtArthritis.ClientID%>").value, "Pre-Existing Diseases Arthritis");
            }
            if (IsValid && document.getElementById('<%=txtDiseases.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtDiseases.ClientID%>").value, "Pre-Existing Diseases Other Diseases");
            }
            if (IsValid && document.getElementById('<%=txtAlcoholDrug.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtAlcoholDrug.ClientID%>").value, "Alcohol/Drugs Intoxication");
            }
            if (IsValid && document.getElementById('<%=TxtSmoking.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtSmoking.ClientID%>").value, "Smoking History");
            }
            if (IsValid && document.getElementById('<%=txtg.ClientID%>') && document.getElementById('<%=txtg.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtg.ClientID%>").value, "Maternity Details G");
            }
            if (IsValid && document.getElementById('<%=txtp.ClientID%>') && document.getElementById('<%=txtp.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtp.ClientID%>").value, "Maternity Details P");
            }
            if (IsValid && document.getElementById('<%=txtl.ClientID%>') && document.getElementById('<%=txtl.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtl.ClientID%>").value, "Maternity Details L");
            }
            if (IsValid && document.getElementById('<%=txta.ClientID%>') && document.getElementById('<%=txta.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txta.ClientID%>").value, "Maternity Details A");
            }
            if (IsValid && document.getElementById('<%=txtlmp.ClientID%>') && document.getElementById('<%=txtlmp.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtlmp.ClientID%>").value, "Maternity Details LMP [dd/mm/yyyy]");
            }
            if (IsValid && document.getElementById('<%=txtedd.ClientID%>') && document.getElementById('<%=txtedd.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtedd.ClientID%>").value, "Maternity Details EDD [dd/mm/yyyy]");
            }
            if (IsValid && document.getElementById('<%=txtinjuri.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtinjuri.ClientID%>").value, "Cause of Injury");
            }
            if (IsValid && document.getElementById('<%=txtinjurydate.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtinjurydate.ClientID%>").value, "Date of Accident [dd/mm/yyyy]");
            }




            var IsYeshswini = document.getElementById('<%=TxtHisMandatory.ClientID %>').value;

            if (IsValid && IsYeshswini == "Y") {
                if (IsValid && document.getElementById('<%=txtcorporate.ClientID %>').value.length < 3 || document.getElementById('<%=txtcorporate.ClientID %>').value == "Enter Cooperative Society Name") {
                    alert("Please Enter Cooperative Society Name");
                    document.getElementById('<%=txtcorporate.ClientID %>').focus();
                    IsValid = false;
                }

                if (IsValid && document.getElementById('<%=txtpolno.ClientID %>').value.length < 1) {
                    alert("Please Enter Family Card No./Membership ID#");
                    document.getElementById('<%=txtpolno.ClientID %>').focus();
                    IsValid = false;
                }
            }

            var isempid = false;
            if (IsValid && document.getElementById('<%=txtpolno.ClientID %>').value.length < 1) {
                if (document.getElementById('<%=txttpaid.ClientID %>')) {
                    if (document.getElementById('<%=txttpaid.ClientID %>').value.length < 1) {
                        if (document.getElementById('<%=txtEmpID.ClientID %>')) {
                            if (document.getElementById('<%=txtEmpID.ClientID %>').value.length < 1) {
                                alert("Please Enter Family Card/Policy No. or Payer Id Or Employee ID");
                                IsValid = false;
                            }
                            else {
                                isempid = true;
                            }
                        }
                    }
                }
                else {
                    if (IsValid && document.getElementById('<%=txtEmpID.ClientID %>')) {
                        if (document.getElementById('<%=txtEmpID.ClientID %>').value.length < 1) {
                            alert("Please Enter Family Card/Policy No. Or Employee ID");
                            IsValid = false;
                        }
                        else {
                            isempid = true;
                        }
                    }
                }
            }


            if (IsValid && isempid) {
                if (IsValid && document.getElementById('<%=txtcorporate.ClientID %>').value.length < 3 || document.getElementById('<%=txtcorporate.ClientID %>').value == "Enter Employer/Corporate") {
                    alert("Please Enter Corporate");
                    document.getElementById('<%=txtcorporate.ClientID %>').focus();
                    IsValid = false;
                }
                if (IsValid && document.getElementById('<%=txtEmpName.ClientID %>').value.length < 1) {
                    alert("Please Enter Employee Name");
                    document.getElementById('<%=txtEmpName.ClientID %>').focus();
                    IsValid = false;
                }
                if (IsValid && document.getElementById('<%=DdlRelation.ClientID %>').value == "0") {
                    alert("Please Select Relation");
                    document.getElementById('<%=DdlRelation.ClientID %>').focus();
                    IsValid = false;
                }
            }
            if (IsValid && document.getElementById('<%=DdlProvider.ClientID %>').value == "0") {
                alert("Please Select Tpa/Payer");
                document.getElementById('<%=DdlProvider.ClientID %>').focus();
                IsValid = false;
            }
            // Karthick Aadhar Card No on 09/04/2015
            if (IsValid && document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length > 0) {
                if (IsValid && isNaN(parseInt(document.getElementById('<%=txtAadharCardNo.ClientID%>').value))) {
                    alert("Please Enter Aadhaar CardNo in Numbers");
                    document.getElementById("<%=txtAadharCardNo.ClientID%>").focus();
                    IsValid = false;
                }
                else if (IsValid && parseInt(document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length) != 12) {
                    alert("Please Enter 12 digit Aadhaar CardNo");
                    document.getElementById("<%=txtAadharCardNo.ClientID%>").focus();
                    IsValid = false;
                }
            }



            if (IsValid && IsYeshswini == "Y") {
                if (IsValid && document.getElementById('<%=txtinvest.ClientID %>')) {
                    if (IsValid && document.getElementById('<%=txtinvest.ClientID %>').value.length < 3) {
                        alert("Please Enter Investigations");
                        document.getElementById('<%=txtinvest.ClientID %>').focus();
                        IsValid = false;
                    }
                }

                if (IsValid && document.getElementById('<%=txtmedical.ClientID %>').value.length < 3) {
                    if (IsValid && document.getElementById('<%=txtsmanage.ClientID %>').value.length < 3) {
                        alert("Please Enter either Medical Management or Surgical Management");
                        document.getElementById('<%=txtmedical.ClientID %>').focus();
                        IsValid = false;
                    }
                }
            }
            else {
                if (IsValid && document.getElementById('<%=txtinvest.ClientID %>')) {
                    if (document.getElementById('<%=txtinvest.ClientID %>').value.length < 3) {
                        if (document.getElementById('<%=txtintensive.ClientID %>').value.length < 3) {
                            if (document.getElementById('<%=txtmedical.ClientID %>').value.length < 3) {
                                if (document.getElementById('<%=txtsmanage.ClientID %>').value.length < 3) {
                                    if (document.getElementById('<%=txtprothers.ClientID %>').value.length < 3) {
                                        alert("Please Enter Atleast One Proposed Line of Treatment");
                                        document.getElementById('<%=txtinvest.ClientID %>').focus();
                                        IsValid = false;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            if (IsValid && document.getElementById('<%=txtFromDate.ClientID %>').value.length < 3) {
                alert("Please Enter Admission Date");
                document.getElementById('<%=txtFromDate.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtFromDate.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtFromDate.ClientID%>").value, "Admission Date/Time");
            }
           <%-- if (IsValid && document.getElementById('<%=txtToDate.ClientID %>').value.length < 3) {
                alert("Please Enter Expected Discharge Date");
                document.getElementById('<%=txtToDate.ClientID %>').focus();
                IsValid = false;
            }--%>
            if (IsValid && document.getElementById('<%=txtToDate.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtToDate.ClientID%>").value, "Expected Discharge Date");
            }
            var objFromDate1 = document.getElementById("txtFromDate").value;
            var objToDate1 = document.getElementById("txtToDate").value;

            if (IsValid && document.getElementById('<%=txtFromDate.ClientID %>').value.length < 10) {
                alert("Please Enter Admission Date in DD/MM/YYYY format");
                document.getElementById('<%=txtFromDate.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtFromDate.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtFromDate.ClientID %>').value) == false) {
                document.getElementById('<%=txtFromDate.ClientID %>').focus();
                IsValid = false;
            }
          <%--  if (IsValid && document.getElementById('<%=txtToDate.ClientID %>').value.length < 10) {
                alert("Please Enter Expected Discharge Date in DD/MM/YYYY format");
                document.getElementById('<%=txtToDate.ClientID %>').focus();
                IsValid = false;
            }--%>
            if (IsValid && document.getElementById('<%=txtToDate.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtToDate.ClientID %>').value) == false) {
                document.getElementById('<%=txtToDate.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtinjurydate.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtinjurydate.ClientID %>').value) == false) {
                document.getElementById('<%=txtinjurydate.ClientID %>').focus();
                IsValid = false;
            }

            if (IsValid && compareDate(objToDate1, objFromDate1)) {
                alert("Expected Discharge Date should be Greater Than Admission Date");
                IsValid = false;
            }



            if (IsValid && window.document.forms[0].rbtnTreatementType[1].checked == true) {
                var objFromDate = document.getElementById("txtFromDate").value;
                var objToDate = document.getElementById("txtToDate").value;


                var date3 = document.getElementById("txtExpectedDateSurgery").value;
                if (IsValid && document.getElementById('<%=txtExpectedDateSurgery.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtExpectedDateSurgery.ClientID %>').value) == false) {
                    document.getElementById('<%=txtExpectedDateSurgery.ClientID %>').focus();
                    IsValid = false;
                }
                if (IsValid && date3.length >= 10) {
                    /*if (IsValid && compareDate(date3, objFromDate))
            {
                alert("Expected Date of Surgery should be Greater Than Admission Date");
                IsValid = false;
            }
                    else if (IsValid && compareDate(objToDate, date3))
            {
                alert("Expected Date of Surgery should be less than Expected Discharge Date");
                IsValid = false;
            }*/
                    var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
                    var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;
                    var date3 = document.getElementById('<%=txtExpectedDateSurgery.ClientID%>').value;
                    var array1 = date1.split("/");
                    var array2 = date2.split("/");
                    var array3 = date3.split("/");
                    var month1 = array1[1];
                    var day1 = array1[0];
                    var year1 = array1[2];
                    var month2 = array2[1];
                    var day2 = array2[0];
                    var year2 = array2[2];
                    var month3 = array3[1];
                    var day3 = array3[0];
                    var year3 = array3[2];
                    var admDate = new Date(parseInt(year1, 10), parseInt(month1, 10) - 1, parseInt(day1, 10));
                    var disDate = new Date(parseInt(year2, 10), parseInt(month2, 10) - 1, parseInt(day2, 10));
                    var surDate = new Date(parseInt(year3, 10), parseInt(month3, 10) - 1, parseInt(day3, 10));
                    //alert(surDate  + " -- " + admDate + " -- " + disDate);
                    if (surDate < admDate || surDate > disDate) {
                        alert("Date of surgery should be between Date of Admission and Date of Discharge");
                        IsValid = false;
                    }
                }
                else {
                    alert("Please Enter Expected Date of Surgery");
                    document.getElementById('<%=txtExpectedDateSurgery.ClientID %>').focus();
                    IsValid = false;
                }
            }

            var objFromDate2 = document.getElementById("txtFromDate").value;
            var dateAccident = document.getElementById("txtinjurydate").value;
            if (IsValid && dateAccident.length >= 10) {
                if (IsValid && !compareDate(dateAccident, objFromDate2)) {
                    alert("Date of Accident should be Less Than or Equal to Admission Date");
                    document.getElementById("txtinjurydate").focus();
                    IsValid = false;
                }
            }

            if (IsValid && document.getElementById("txtdurstay").value.length > 0) {
                var maxValue;
                if (IsValid && document.getElementById("txtICUStay").value >= document.getElementById("txtRoomStay").value) {
                    maxValue = document.getElementById("txtICUStay").value;
                }
                else {
                    maxValue = document.getElementById("txtRoomStay").value;
                }
                if (IsValid && maxValue > document.getElementById("txtdurstay").value) {
                    alert("Total Duration of Stay should be Greater than or Equal to Duration of stay in ICU or Room");
                    document.getElementById('<%=txtICUStay.ClientID %>').focus();
                    IsValid = false;
                }
            }

            //if(document.getElementById("txtDateReportingNWH").value.length >=10)
            //{
            //   var objDateNWH = document.getElementById("txtDateReportingNWH").value;
            //  var objAdmDateNWH = document.getElementById("txtFromDate").value;

            //   if(!compareDate(objDateNWH,objAdmDateNWH))
            //   {
            //     alert("Admission Date should be Greater than or Equal to Reporting Date to Hospital");
//     document.getElementById('<%=txtFromDate.ClientID %>').focus();
            //     return false; 
            //   }
            // }

            if (IsValid && document.getElementById('<%=TxtRoomType.ClientID %>').value.length < 1) {
                alert("Please Enter Room Type");
                document.getElementById('<%=TxtRoomType.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=TxtRoomType.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtRoomType.ClientID%>").value, "Room/Ward Type");
            }
            if (IsValid && document.getElementById('<%=TxtRoomNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtRoomNo.ClientID%>").value, "Room No");
            }
            if (IsValid && document.getElementById('<%=TxtBedNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtBedNo.ClientID%>").value, "Bed No");
            }
          <%--  if (IsValid && document.getElementById('<%=TxtDocName.ClientID %>').value.length < 3) {
                alert("Please Enter Treating Doctor Name1");
                document.getElementById('<%=TxtDocName.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=TxtDocName.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocName.ClientID%>").value, "Treating Doctor Name1");
            if (IsValid && document.getElementById('<%=ddlDocDesign.ClientID %>').value == "Select") {
                alert("Please Select Doctor Designation1");
                document.getElementById('<%=ddlDocDesign.ClientID %>').focus();
                IsValid = false;
            }--%>
            if (IsValid && document.getElementById('<%=txtExpectedDateSurgery.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtExpectedDateSurgery.ClientID%>").value, "Expected Date of Surgery1");
            }
            if (IsValid && document.getElementById('<%=txtdphone.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtdphone.ClientID%>").value, "Doctor's Phone No1");
            }
            if (IsValid && document.getElementById('<%=txtregno.ClientID %>').value.length < 3) {
                alert("Please Enter the Doctor Registration No");
                document.getElementById('<%=txtregno.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtregno.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtregno.ClientID%>").value, "Doctor Registration No");
            }
            if (IsValid && (document.getElementById('<%=TxtDocName2.ClientID%>').value.length > 0 || document.getElementById('<%=ddlDocDesign2.ClientID %>').value != "Select" || document.getElementById('<%=txtregno2.ClientID%>').value.length > 0)) {

                if (IsValid && document.getElementById('<%=TxtDocName2.ClientID %>').value.length < 3) {
                    alert("Please Enter Treating Doctor Name 2");
                    document.getElementById('<%=TxtDocName2.ClientID %>').focus();
                    IsValid = false;
                }
                if (IsValid && document.getElementById('<%=TxtDocName2.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocName2.ClientID%>").value, "Treating Doctor Name 2");
                }
                if (IsValid && document.getElementById('<%=ddlDocDesign2.ClientID %>').value == "Select") {
                    alert("Please Select Doctor Designation2");
                    document.getElementById('<%=ddlDocDesign2.ClientID %>').focus();
                    IsValid = false;
                }

                if (IsValid && document.getElementById('<%=txtregno2.ClientID %>').value.length < 3) {
                    alert("Please Enter the Doctor Registration No 2");
                    document.getElementById('<%=txtregno2.ClientID %>').focus();
                    IsValid = false;
                }
                if (IsValid && document.getElementById('<%=txtregno2.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtregno2.ClientID%>").value, "Doctor Registration No 2");
                }
            }
            if (IsValid && document.getElementById('<%=txtdphone2.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtdphone2.ClientID%>").value, "Doctor's Phone No 2");
            }

            if (IsValid && (document.getElementById('<%=TxtDocName3.ClientID%>').value.length > 0 || document.getElementById('<%=ddlDocDesign3.ClientID %>').value != "Select" || document.getElementById('<%=txtregno3.ClientID%>').value.length > 0)) {

                if (IsValid && document.getElementById('<%=TxtDocName3.ClientID %>').value.length < 3) {
                    alert("Please Enter Treating Doctor Name 3");
                    document.getElementById('<%=TxtDocName3.ClientID %>').focus();
                    IsValid = false;
                }
                if (IsValid && document.getElementById('<%=TxtDocName3.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocName3.ClientID%>").value, "Treating Doctor Name 3");
                }
                if (IsValid && document.getElementById('<%=ddlDocDesign3.ClientID %>').value == "Select") {
                    alert("Please Select Doctor Designation3");
                    document.getElementById('<%=ddlDocDesign3.ClientID %>').focus();
                    IsValid = false;
                }

                if (IsValid && document.getElementById('<%=txtregno3.ClientID %>').value.length < 3) {
                    alert("Please Enter the Doctor Registration No 3");
                    document.getElementById('<%=txtregno3.ClientID %>').focus();
                    IsValid = false;
                }
                if (IsValid && document.getElementById('<%=txtregno3.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtregno3.ClientID%>").value, "Doctor Registration No 3");
                }
            }
            if (IsValid && document.getElementById('<%=txtdphone3.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtdphone3.ClientID%>").value, "Doctor's Phone No 3");
            }

            if (IsValid && document.getElementById('<%=txtICUStay.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtICUStay.ClientID%>").value, "Duration of stay in ICU (Days)");
            }
            if (IsValid && document.getElementById('<%=txtRoomStay.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtRoomStay.ClientID%>").value, "Duration of Stay (Days)");
            }
            if (IsValid && document.getElementById('<%=txtdurstay.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtdurstay.ClientID%>").value, "Total Duration of Stay (Days)");
            }
            if (IsValid && document.getElementById('<%=Txtdutydoctor.ClientID%>')) {
                if (IsValid && document.getElementById('<%=Txtdutydoctor.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=Txtdutydoctor.ClientID%>"), "Duty Doctor Charges");
                }
            }
            if (IsValid && document.getElementById('<%=Txtnursingcharges.ClientID%>')) {
                if (IsValid && document.getElementById('<%=Txtnursingcharges.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=Txtnursingcharges.ClientID%>"), "Nursing Charges");
                }
            }
            if (IsValid && document.getElementById('<%=txtrrent.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtrrent.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txtrrent.ClientID%>"), "Room Charges/Day");
                }
            }
            if (IsValid && document.getElementById('<%=txtdfee.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtdfee.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txtdfee.ClientID%>"), "Consultation Charges");
                }
            }
            if (IsValid && document.getElementById('<%=txticucharge.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txticucharge.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txticucharge.ClientID%>"), "ICU Charges/Day");
                }
            }
            if (IsValid && document.getElementById('<%=txtmedicine.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtmedicine.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txtmedicine.ClientID%>"), "Medicine Charges");
                }
            }
            if (IsValid && document.getElementById('<%=txticharge.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txticharge.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txticharge.ClientID%>"), "Investigation Charges");
                }
            }
            if (IsValid && document.getElementById('<%=TxtSurgeonCharges.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtSurgeonCharges.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtSurgeonCharges.ClientID%>"), "Surgeon Charges");
                }
            }
            if (IsValid && document.getElementById('<%=TxtAsstSurgeon.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtAsstSurgeon.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtAsstSurgeon.ClientID%>"), "Assistant Surgeon Charges");
                }
            }
            if (IsValid && document.getElementById('<%=TxtAnesthesia.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtAnesthesia.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtAnesthesia.ClientID%>"), "Anesthesia Charges");
                }
            }
            if (IsValid && document.getElementById('<%=txtexpen.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtexpen.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txtexpen.ClientID%>"), "OT Charges");
                }
            }
            if (IsValid && document.getElementById('<%=TxtImplantName.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtImplantName.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtImplantName.ClientID%>").value, "Implant/Stent Name");
                }
            }
            if (IsValid && document.getElementById('<%=TxtImplantCharge.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtImplantCharge.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtImplantCharge.ClientID%>"), "Implant/Stent Charges");
                }
            }
            if (IsValid && document.getElementById('<%=TxtConsumables.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtConsumables.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtConsumables.ClientID%>"), "Consumables Charges");
                }
            }
            if (IsValid && document.getElementById('<%=TxtDiet.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtDiet.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtDiet.ClientID%>"), "Diet Charges");
                }
            }
            if (IsValid && document.getElementById('<%=TxtBedsidecharges.ClientID%>')) {
                if (IsValid && document.getElementById('<%=TxtBedsidecharges.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=TxtBedsidecharges.ClientID%>"), "BedSide Procedure Charges");
                }
            }
            if (IsValid && document.getElementById('<%=txtothers.ClientID%>')) {
                if (IsValid && document.getElementById('<%=txtothers.ClientID%>').value.length > 0) {
                    IsValid = isDouble(document.getElementById("<%=txtothers.ClientID%>"), "Other Charges");
                }
            }
            //if(IsYeshswini!="Y")
            //{
// if(document.getElementById('<%=txtrrent.ClientID %>').value.length<3)
            // {
            // alert("Please Enter Room Rent");
// document.getElementById('<%=txtrrent.ClientID %>').focus();
            // return false;
            // }
            // }
            //cmchistn mandatory start 
            var pacakegename = document.getElementById('<%=TxtPackage.ClientID %>').value;
            if (IsValid && ((pacakegename.length < 3) || (pacakegename == "Enter at least 3 Character of Package Name"))) {
                alert("Please Select atleast One Treatment/Procedure Package");
                document.getElementById('<%=TxtPackage.ClientID %>').focus();
                IsValid = false;
            }
            else {
                if (IsValid && document.getElementById('<%=DdlPackageRate.ClientID %>').value == "Select") {
                    alert("Please Select Package Rate");
                    document.getElementById('<%=DdlPackageRate.ClientID %>').focus();
                    IsValid = false;
                }
            }
            //cmchistn mandatory end

            pacakegename = document.getElementById('<%=TxtPackage.ClientID %>').value;
            if (IsValid && ((pacakegename.length < 3) || (pacakegename == "Enter at least 3 Character of Package Name"))) {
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
         //if (IsValid && document.getElementById('<%=TxtPackage.ClientID%>').value.length > 0) {
         //    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage.ClientID%>").value, "Package");
                //} 
         //if (IsValid && document.getElementById('<%=TxtPackage1.ClientID%>')) {
         //    if (IsValid && document.getElementById('<%=TxtPackage1.ClientID%>').value.length > 0) {
         //        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage1.ClientID%>").value, "Package 2");
                //   }
                //}
         //if (IsValid && document.getElementById('<%=TxtPackage2.ClientID%>')) {
         //    if (IsValid && document.getElementById('<%=TxtPackage2.ClientID%>').value.length > 0) {
         //        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage2.ClientID%>").value, "Package 3");
                //    }
                //}
         //if (IsValid && document.getElementById('<%=TxtPackage3.ClientID%>')) {
         //    if (IsValid && document.getElementById('<%=TxtPackage3.ClientID%>').value.length > 0) {
         //        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage3.ClientID%>").value, "Package 4");
                //    }
                //}
         //if (IsValid && document.getElementById('<%=TxtPackage4.ClientID%>')) {
         //    if (IsValid && document.getElementById('<%=TxtPackage4.ClientID%>').value.length > 0) {
         //        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage4.ClientID%>").value, "Package 5");
                //    } 
                //}
                if (IsValid && document.getElementById('<%=Txttcostwords.ClientID%>').value.length > 0) {
                    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txttcostwords.ClientID%>").value, "Cost (In Words)");
                }



                var TxtPackageCtrl = new Array("<%=TxtPackage.ClientID %>", "<%=TxtPackage1.ClientID %>", "<%=TxtPackage2.ClientID %>", "<%=TxtPackage3.ClientID %>", "<%=TxtPackage4.ClientID %>", "<%=TxtPackage5.ClientID%>", "<%=TxtPackage6.ClientID%>", "<%=TxtPackage7.ClientID%>", "<%=TxtPackage8.ClientID%>", "<%=TxtPackage9.ClientID%>")
                var HidPackageCtrl = new Array("<%=TxtHidRebind.ClientID %>", "<%=TxtHidRebind1.ClientID %>", "<%=TxtHidRebind2.ClientID %>", "<%=TxtHidRebind3.ClientID %>", "<%=TxtHidRebind4.ClientID %>", "<%=TxtHidRebind5.ClientID %>", "<%=TxtHidRebind6.ClientID %>", "<%=TxtHidRebind7.ClientID %>", "<%=TxtHidRebind8.ClientID %>", "<%=TxtHidRebind9.ClientID %>")
                var DdlPackageCtrl = new Array("<%=DdlPackageRate.ClientID %>", "<%=DdlPackageRat1.ClientID %>", "<%=DdlPackageRat2.ClientID %>", "<%=DdlPackageRat3.ClientID %>", "<%=DdlPackageRat4.ClientID %>", "<%=DdlPackageRat5.ClientID %>", "<%=DdlPackageRat6.ClientID %>", "<%=DdlPackageRat7.ClientID %>", "<%=DdlPackageRat8.ClientID %>", "<%=DdlPackageRat9.ClientID %>")

                for (var i = 0; i < TxtPackageCtrl.length; i++) {
                    if (IsValid && document.getElementById(TxtPackageCtrl[i])) {
                        var pacakegename1 = document.getElementById(TxtPackageCtrl[i]).value;
                        if (IsValid && (pacakegename1.length > 2) && (pacakegename1 != "Enter at least 3 Character of Package Name")) {
                            if (IsValid && document.getElementById(HidPackageCtrl[i]).value.length <= 0) {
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


            if (IsValid && document.getElementById("hidUploadAppFileVAL").value == '1') {
                if (IsValid && document.getElementById('<%=FileCommte.ClientID %>').value < 3) {
                    if (IsValid && document.getElementById('<%=FileCommte.ClientID %>').value.length < 3) {
                        if (document.getElementById('<%=lbl_FileCommte.ClientID %>').value.length < 3) {
                            alert("Please upload Commitee approved File");
                            document.getElementById('<%=FileCommte.ClientID %>').focus();
                            IsValid = false;
                        }
                    }
                }
            }
            if (IsValid && document.getElementById('<%=txttcost.ClientID %>').value.length == 0) {
                alert("Please Enter Treatment Cost");
                document.getElementById('<%=txttcost.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && isNaN(document.getElementById('<%=txttcost.ClientID %>').value)) {
                alert("Please Enter Valid Treatment Cost");
                document.getElementById('<%=txttcost.ClientID %>').focus();
                IsValid = false;
            }

            if (IsValid && document.getElementById('<%=txttcost.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txttcost.ClientID%>").value, "Treatment Cost");
            }

            if (IsValid && document.getElementById('<%=txtcasheet.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtcasheet.ClientID%>").value, "High Risk Consent Remarks");
            }
            if (IsValid && document.getElementById('<%=txtCounselingRemarks.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtCounselingRemarks.ClientID%>").value, "Counseling Doctor Remarks");
            }
            if (IsValid && document.getElementById('<%=txtRelatedRefNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRelatedRefNo.ClientID%>").value, "Earlier Related Preauth Ref. No");
            }
            var controlfileremarks = new Array("<%=txtremark1.ClientID%>", "<%=txtremark2.ClientID%>", "<%=txtremark3.ClientID%>", "<%=txtremark4.ClientID%>", "<%=txtremark5.ClientID%>", "<%=txtremark6.ClientID%>", "<%=txtremark7.ClientID%>", "<%=txtremark8.ClientID%>", "<%=txtremark9.ClientID%>", "<%=txtremark10.ClientID%>", "<%=txtremark11.ClientID%>", "<%=txtremark12.ClientID%>", "<%=txtremark13.ClientID%>", "<%=txtremark14.ClientID%>", "<%=txtremark15.ClientID%>", "<%=txtremark16.ClientID%>", "<%=txtremark17.ClientID%>", "<%=txtremark18.ClientID%>", "<%=txtremark19.ClientID%>", "<%=txtremark20.ClientID%>");
            for (var i = 0; i < 20; i++) {
                if (IsValid && document.getElementById(controlfileremarks[i])) {
                    if (IsValid && document.getElementById(controlfileremarks[i]).value.length > 0) {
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

            var controlfileVideoremarks = new Array("<%=txtVideoRemarks1.ClientID%>", "<%=txtVideoRemarks2.ClientID%>", "<%=txtVideoRemarks3.ClientID%>", "<%=txtVideoRemarks4.ClientID%>", "<%=txtVideoRemarks5.ClientID%>");
            for (var i = 0; i < 5; i++) {
                if (IsValid && document.getElementById(controlfileVideoremarks[i])) {
                    if (IsValid && document.getElementById(controlfileVideoremarks[i]).value.length > 0) {
                        IsValid = chkSpecialCharsByCntrl(document.getElementById(controlfileVideoremarks[i]).value, "File Video Remarks " + (i + 1));
                        if (!IsValid) {
                            return false;
                        }
                    }
                }
            }


            var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
            var flag = true;
            var control = new Array("<%=File1.ClientID%>", "<%=File2.ClientID%>", "<%=File3.ClientID%>", "<%=File4.ClientID%>", "<%=File5.ClientID%>", "<%=File6.ClientID%>", "<%=File7.ClientID%>", "<%=File8.ClientID%>", "<%=File9.ClientID%>", "<%=File10.ClientID%>", "<%=File11.ClientID%>", "<%=File12.ClientID%>", "<%=File13.ClientID%>", "<%=File14.ClientID%>", "<%=File15.ClientID%>", "<%=File16.ClientID%>", "<%=File17.ClientID%>", "<%=File18.ClientID%>", "<%=File19.ClientID%>", "<%=File20.ClientID%>", '<%=FileCommte.ClientID%>');
            var lbl_control = new Array("<%=lbl_File1.ClientID%>", "<%=lbl_File2.ClientID%>", "<%=lbl_File3.ClientID%>", "<%=lbl_File4.ClientID%>", "<%=lbl_File5.ClientID%>", "<%=lbl_File6.ClientID%>", "<%=lbl_File7.ClientID%>", "<%=lbl_File8.ClientID%>", "<%=lbl_File9.ClientID%>", "<%=lbl_File10.ClientID%>", "<%=lbl_File11.ClientID%>", "<%=lbl_File12.ClientID%>", "<%=lbl_File13.ClientID%>", "<%=lbl_File14.ClientID%>", "<%=lbl_File15.ClientID%>", "<%=lbl_File16.ClientID%>", "<%=lbl_File17.ClientID%>", "<%=lbl_File18.ClientID%>", "<%=lbl_File19.ClientID%>", "<%=lbl_File20.ClientID%>", '<%=lbl_FileCommte.ClientID%>');
            // added by karthi 28/04/2014
            var upload_size = '<%=ViewState["upload_size"]%>';
            var upload_size_mb = Math.floor(upload_size / 1024);
            upload_size_mb = Math.floor(upload_size_mb / 1024);

            if ('<%=ViewState["btnType"]%>' != 'Re-Request') {
                var filechecking = false;
                for (var i = 0; i < 21; i++) {
                    if (IsValid && document.getElementById(control[i])) {
                        if (IsValid && document.getElementById(control[i]).value.length > 3) {
                            filechecking = true;
                        }
                    }
                }
                for (var i = 0; i < 21; i++) {
                    if (IsValid && document.getElementById(lbl_control[i])) {
                        if (IsValid && document.getElementById(lbl_control[i]).value.length > 3) {
                            filechecking = true;
                        }
                    }
                }
                if (IsValid && !filechecking) {
                    alert('Please upload the files');
                    IsValid = false;
                }
            }
            for (var i = 0; i < 21; i++) {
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
                        var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                        if (IsValid && parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
                            alert('The fileName ' + document.getElementById(control[i]).files[0].name + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload...');
                            IsValid = false;
                        }
                    }
                }
            }


            if (IsValid && !flag) {
                alert("Only pdf, jpg and jpeg File Format is Allowed");
                IsValid = false;
            }

            //Added by Nithya on 28/3/2014 - upload video files
            if (IsValid && ValidateVideoFileExtAndUpload() == false) {
                IsValid = false;
            }

            if (IsValid && ValidateDuplicateVideoFileUpload() == false) {
                IsValid = false;
            }

            //END
            //added by Karthick on 25-06-2015 - file upload validation same file name
            if (IsValid && ValidateDuplicateFileUpload() == false) {
                return false;
            }

            if (IsValid && !ValidateDate()) {
                return false;
            }
            if (!IsValid) {
                return false;
            }
            //if (Confirmation('confirm') == false) {
            //    return false;
            //}
            document.getElementById('<%=BtnSubmit.ClientID%>').style.display = 'none';
            setTimeout("document.getElementById('<%=BtnSubmit.ClientID%>').style.display=''", 10000);

            //onUpdating();  
        }


        function ValidateVideoFileExtAndUpload() {
            var regexpr = /(.AVI|.FLV|.3GP|.MP4|.WMV|.MKV|.MPG|.avi|.flv|.3gp|.mp4|.wmv|.mkv|.mpg)$/;   // karthi added on 28/04/2014
            var flag = true;
            var control = new Array("<%=FileVideo1.ClientID%>","<%=FileVideo2.ClientID%>","<%=FileVideo3.ClientID%>","<%=FileVideo4.ClientID%>","<%=FileVideo5.ClientID%>");
            var isupload = false;
            // added by karthi 28/04/2014
            var upload_size = '<%=ViewState["vid_upload_size"]%>';
            var upload_size_mb = Math.floor(upload_size / 1024);
            upload_size_mb = Math.floor(upload_size_mb / 1024);

            for (var i = 0; i < 5; i++) {
                if (document.getElementById(control[i]).value.length > 3) {
                    if (document.getElementById(control[i]).value.search(regexpr) == -1) {
                        flag = false;
                        break;
                    }
                    else {
                        isupload = true;
                    }
                    // added by karthi 28/04/2014 
                    if (parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                        alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                        return false;
                        break;
                    }
                    var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                    if (parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
                        alert('The fileName ' + document.getElementById(control[i]).files[0].name + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload...');
                        return false;
                    }
                }
            }
            var j = 0;

            for (var i = 0; i < 5; i++) {

                if (document.getElementById(control[i]).disabled == true) {
                    j++;
                }
            }
            if (j == 5) {
                return true;
            }
            if (!flag) {
                alert(" Please Upload Video File. Only avi, flv, wmv, mp4, mkv, mpg and 3gp  File Format is Allowed ");
                return false;
            }

        }

        function ValidateDuplicateVideoFileUpload() {
            var control = new Array("<%=FileVideo1.ClientID%>","<%=FileVideo2.ClientID%>","<%=FileVideo3.ClientID%>","<%=FileVideo4.ClientID%>","<%=FileVideo5.ClientID%>");
            var x = 0;
            var y = 0;

            for (var x = 0; x < 5; x++) {
                for (var y = 0; y < 5; y++) {
                    if (document.getElementById(control[x]).value.length > 3 && document.getElementById(control[y]).value.length > 3) {
                        if (x != y) {
                            if (document.getElementById(control[x]).value.toLowerCase() == document.getElementById(control[y]).value.toLowerCase()) {
                                //y += 6;
                                //alert("Uploaded Video File  Name " + document.getElementById(control[y]).value + " is Duplicated,, Please check the File");
                                //return false;
                            }
                        }
                    }
                }
            }
        }
        //added by Karthick on 25-06-2015 - file upload validation same file name
        function ValidateDuplicateFileUpload() {
            var control = new Array("<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>","<%=File4.ClientID%>","<%=File5.ClientID%>","<%=File6.ClientID%>","<%=File7.ClientID%>","<%=File8.ClientID%>","<%=File9.ClientID%>","<%=File10.ClientID%>","<%=File11.ClientID%>","<%=File12.ClientID%>","<%=File13.ClientID%>","<%=File14.ClientID%>","<%=File15.ClientID%>","<%=File16.ClientID%>","<%=File17.ClientID%>","<%=File18.ClientID%>","<%=File19.ClientID%>","<%=File20.ClientID%>");
            var x = 0;
            var y = 0;

            for (var x = 0; x < 20; x++) {
                if (document.getElementById(control[x])) {
                    for (var y = 0; y < 20; y++) {
                        if (document.getElementById(control[y])) {
                            if (document.getElementById(control[x]).value.length > 3 && document.getElementById(control[y]).value.length > 3) {
                                if (x != y) {
                                    if (document.getElementById(control[x]).value.toLowerCase() == document.getElementById(control[y]).value.toLowerCase()) {
                                        //alert("Uploaded Filename  " + document.getElementById(control[x]).value + " is Duplicated,, Please check the File");
                                        //return false;
                                    }
                                }
                            }
                        }
                    }
                }
            }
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
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;

            return true;
        }

    </script>
    <%--  <script type="text/javascript">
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


        function NK48BenficiaryON() {
            document.getElementById("lbl1").style.visibility = "visible";
            document.getElementById("TextBox2").style.visibility = "visible";
            document.getElementById("CheckBox1").style.visibility = "visible";
            document.getElementById("Label3").style.visibility = "visible";
            document.getElementById("Vid").style.visibility = "visible";
        }
        function NK48BenficiaryOFF() {
            document.getElementById("lbl1").style.visibility = "hidden";
            document.getElementById("TextBox2").style.visibility = "hidden";
            document.getElementById("CheckBox1").style.visibility = "hidden";
            document.getElementById("Label3").style.visibility = "hidden";
            document.getElementById("Vid").style.visibility = "hidden";
        }

        function HideCalendar() {
            document.getElementById('testdiv3').style.visibility = 'hidden';
        }
    </script>--%>
    <%-- <style>
        /* Add the pointer cursor to the datepicker inputs */
        input[type="text"].datepicker, 
        input[type="date"].datepicker {
            cursor: pointer;  /* Show the hand pointer when hovering */
        }
    </style>--%>
   
<%--<style>
/* Toast container centered */
#toastContainer {
    position: fixed;
   /* top: 50%;
    left: 50%;*/
    transform: translate(-50%, -50%);
    z-index: 9999;
    width: 450px;       /* adjust width */
    max-width: 90%;
    min-height: 120px;  /* adjust height */
    display: flex;
    flex-direction: column;
    align-items: center;
}

/* Toast styling */
.toast {
    /*background-color: #ffffff;*/ /* white background */
    /*border: 1px solid #ccc;*/    /* light border */
    /*border-radius: 8px;
    padding: 15px 20px;
    margin-bottom: 10px;*/
    box-shadow: 0 4px 8px rgba(0,0,0,0.2);
    font-size: 16px;           /* increase text size */
    line-height: 1.5;
    color: #333;
    width: 100%;               /* make toast full width of container */
}

/* Toast title bold */
.toast-body strong {
    font-size: 18px;           /* bigger title */
    font-weight: 700;
}

/* Close button */
.toast button.btn-close {
    font-size: 16px;
}
</style>--%>

<script>
    function showToast(title, body) {
        const container = document.getElementById('toastContainer');
        if (!container) return;

        // 🧹 Remove any existing toasts before adding a new one
        container.innerHTML = '';

        const id = 't' + Date.now();
        const toast = document.createElement('div');
        toast.className = 'toast align-items-center show border-0 mb-2 slide-in';
        toast.id = id;
        toast.role = 'alert';
        toast.innerHTML = `
<div class="d-flex bg-light shadow-sm p-2 rounded-3">
    <div class="toast-body">
        <h4 class="fw-bold mb-1">${title}</h4><br />
        <h4>${body}</h4>
    </div>
    <button type="button" class="btn-close me-2 m-auto"
            onclick="this.closest('.toast').remove()"></button>
</div>`;

        container.appendChild(toast);

        // Optional: Add animation and auto remove
        setTimeout(() => {
            toast.classList.add('shake');
            setTimeout(() => {
                toast.classList.remove('slide-in', 'shake');
                toast.classList.add('slide-out');
                setTimeout(() => toast.remove(), 500);
            }, 10000);
        }, 600);
    }

</script>
<script>
    function OnChangeTreatmentType()
    {
        var rbtnList = document.getElementById("<%= rbtnTreatementType.ClientID %>");
        var selectedValue = rbtnList.querySelector("input[type='radio']:checked").value;

       if (selectedValue == "M") {
            document.getElementById("<%= tr_medmgt.ClientID %>").style.display = "block";
            document.getElementById("<%= tr_surmgt.ClientID %>").style.display = "none";
        } else {
            document.getElementById("<%= tr_medmgt.ClientID %>").style.display = "none";
            document.getElementById("<%= tr_surmgt.ClientID %>").style.display = "block";
        }
        document.getElementById("<%= TR_TypeOfAnesthesia.ClientID %>").style.display = "block";
     }
</script>
    <script type="text/javascript">
        window.addEventListener("load", function () {
            debugger
            var dayCareValue = document.getElementById("<%= hdndaycare.ClientID %>").value;
            var chk = document.getElementById("<%= Chk_Daycare.ClientID %>");

            if (dayCareValue === "True") {
                chk.checked = true;
                chk.disabled = true;
            }
            else if (dayCareValue === "False") {
                chk.checked = false;
                chk.disabled = true;
            }
            else {
                chk.checked = false;
                chk.disabled = false;
            }
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <div id="toastContainer"     style="position: fixed; top: 60px; right: 10px; z-index: 9999; font-size: 12px;"></div>

    <div>
        <a id="a_ppnhome" href="../PPN/Hospital/UI/HospitalPreauthInbox.aspx" runat="server" class="btn btn-primary btn-sm" visible="false">&nbsp; Home &nbsp; </a>
        <%--<asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label>--%>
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
   <%-- <header style="height: 50px;">
        <div class="header">
            <div class="container-fluid">
                <div class="row text-align-center">
                    <div class="col-4 col-sm-2 d-flex justify-content-center">
                        <div class="logo" style="text-align: center;">
                            <img src="../NewUI_V4/img/Logo.png" id="hconlogo" class="rounded-circle" style="height: 50px; width: 50px;" alt="Mizoram Logo" />
                        </div>
                    </div>
                    <div class="col-4 col-sm-8 d-flex justify-content-center">
                        <div class="header-text align-content-center" style="height: 100%;">MUHCS</div>
                    </div>
                    <div class="col-4 col-sm-2 d-flex justify-content-center">
                        <div class="logo" style="text-align: center;">
                            <img src="../NewUI_V4/img/MHSSP.png" id="Img1" class="rounded-circle" style="height: 50px; width: 50px;" alt="Mizoram Logo" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </header>--%>
    <%-- <header class="navbar navbar-default navbar-fixed-top input-group-row" style="margin-top: 50px; padding-bottom: 0px !important;">
            <div class="form-header-navbar" style="text-align: center; align-self: end; width: 10%; border-bottom-right-radius: 50px;">
                <asp:ImageButton ID="Btn_HeaderHome" runat="server" ToolTip="Click here for move to Home page" Style="cursor: pointer;" ImageUrl="~/images/ICONS/Icon-Home-40.png" Height="20" />&nbsp;
            <asp:ImageButton ID="Btn_HeaderRefresh" runat="server" ToolTip="Click here for refresh the page" Style="cursor: pointer;" ImageUrl="~/images/ICONS/Icon-Refresh-40.png" Height="20" />
            </div>
            <div style="background: #f6f6f6; width: 90%;">
                <div class="formheader-mizoram">Patient Registration</div>
            </div>
        </header>--%>

    <header class="navbar navbar-default navbar-fixed-top" style="top: 60px; padding-bottom: 0px;">
        <div class="container-fluid justify-content-center" style="width: 100%;">
            <div class="formheader-mizoram">
                <h3 style="font-weight: 700;">Patient Registration</h3>
            </div>
        </div>

    </header>

    <%--  <br />--%>
    <div class="progress-tracker" style="display: none;">
        <ul id="progressSteps" runat="server" class="progressbar">
            <li id="liStep1" runat="server">
                <span id="spStep1" runat="server" class="step-number">1</span>
                <span class="step-title">Patient Search</span>
            </li>
            <li id="liStep2" runat="server">
                <span id="spStep2" runat="server" class="step-number">2</span>
                <span class="step-title">Patient Registration</span>
            </li>
            <li id="liStep3" runat="server">
                <span id="spStep3" runat="server" class="step-number">3</span>
                <span class="step-title">Medical Details</span>
            </li>
            <li id="liStep4" runat="server">
                <span id="spStep4" runat="server" class="step-number">4</span>
                <span class="step-title">Hospital Details</span>
            </li>
            <li id="liStep5" runat="server">
                <span id="spStep5" runat="server" class="step-number">5</span>
                <span class="step-title">Attachments</span>
            </li>
        </ul>

    </div>


    <%--<ul id="Ul1" runat="server" class="nav nav-tabs small align-content-center" role="tablist">
            <li class="nav-item">
                <a id="anh_searchtab1" runat="server" class="nav-link-custom active" data-bs-toggle="tab" href="#searchtab1" role="tab" aria-controls="searchtab1" aria-selected="true">Patient Search</a>
            </li>
            <li class="nav-item">
                <a id="anh_searchtab2" runat="server" class="nav-link-custom" data-bs-toggle="tab" href="#searchtab2" role="tab" aria-controls="searchtab2" aria-selected="true">Patient Registration</a>
            </li>
            <li class="nav-item">
                <a id="anh_searchtab3" runat="server" class="nav-link-custom" data-bs-toggle="tab" href="#searchtab3" role="tab" aria-controls="searchtab3" aria-selected="true">Patient Medical Details</a>
            </li>
            <li class="nav-item">
                <a id="anh_searchtab4" runat="server" class="nav-link-custom" data-bs-toggle="tab" href="#searchtab4" role="tab" aria-controls="searchtab4" aria-selected="true">Hospital Details</a>
            </li>
            <li class="nav-item">
                <a id="anh_searchtab5" runat="server" class="nav-link-custom" data-bs-toggle="tab" href="#searchtab5" role="tab" aria-controls="searchtab5" aria-selected="true">Procedure Codes</a>
            </li>
            <li class="nav-item">
                <a id="anh_searchtab6" runat="server" class="nav-link-custom" data-bs-toggle="tab" href="#searchtab6" role="tab" aria-controls="searchtab6" aria-selected="true">Attachments</a>
            </li>
            <li class="nav-item">
                <a id="anh_searchtab7" runat="server" class="nav-link-custom" data-bs-toggle="tab" href="#searchtab7" role="tab" aria-controls="searchtab7" aria-selected="true"></a>
            </li>
            <li class="nav-item">
                <a id="anh_searchtab8" runat="server" class="nav-link-custom" data-bs-toggle="tab" href="#searchtab8" role="tab" aria-controls="searchtab8" aria-selected="true"></a>
            </li>
        </ul>--%>
    
   <ul id="Ul1" runat="server"
    class="nav nav-tabs nav-tabs-custom animate-fade-in d-flex align-items-center"
    role="tablist"
    style="position: fixed; top: 60px; right: 0; left: 0; z-index: 999; width: 100%; 
           background: rgba(255,255,255,0.95); backdrop-filter: blur(10px);
           border-bottom: 1px solid #E2E8F0; box-shadow: 0 1px 2px 0 rgb(0 0 0 / 0.05);
           padding: 8px; border-radius: 0 0 12px 12px;">

        <li class="nav-item">
            <a class="nav-link active" id="anh_searchtab1" runat="server" clientidmode="Static"
                data-bs-toggle="tab" href="#searchtab1" role="tab" aria-controls="searchtab1" aria-selected="true">
                <i class="fa fa-search me-2"></i>Patient Search
            </a>
        </li>

        <li class="nav-item">
            <a class="nav-link" id="anh_searchtab2" runat="server" clientidmode="Static"
                data-bs-toggle="tab" href="#searchtab2" role="tab" aria-controls="searchtab2" aria-selected="false">
                <i class="fas fa-user-plus me-2"></i>Patient Registration
            </a>
        </li>

        <li class="nav-item">
            <a class="nav-link" id="anh_searchtab3" runat="server" clientidmode="Static"
                data-bs-toggle="tab" href="#searchtab3" role="tab" aria-controls="searchtab3" aria-selected="false">
                <i class="fas fa-file-medical me-2"></i>Patient Medical Details
            </a>
        </li>

        <li class="nav-item">
            <a class="nav-link" id="anh_searchtab4" runat="server" clientidmode="Static"
                data-bs-toggle="tab" href="#searchtab4" role="tab" aria-controls="searchtab4" aria-selected="false">
                <i class="fas fa-hospital me-2"></i>Hospital Details
            </a>
        </li>

        <li class="nav-item">
            <a class="nav-link" id="anh_searchtab5" runat="server" clientidmode="Static"
                data-bs-toggle="tab" href="#searchtab5" role="tab" aria-controls="searchtab5" aria-selected="false">
                <i class="fas fa-code me-2"></i>Procedure Codes
            </a>
        </li>

        <li class="nav-item">
            <a class="nav-link" id="anh_searchtab6" runat="server" clientidmode="Static"
                data-bs-toggle="tab" href="#searchtab6" role="tab" aria-controls="searchtab6" aria-selected="false">
                <i class="fas fa-paperclip me-2"></i>Attachments
            </a>
        </li>

      <%--  <li class="nav-item">
            <a class="nav-link" id="anh_searchtab7" runat="server" clientidmode="Static"
                data-bs-toggle="tab" href="#searchtab7" role="tab" aria-controls="searchtab7" aria-selected="false"></a>
        </li>

        <li class="nav-item">
            <a class="nav-link" id="anh_searchtab8" runat="server" clientidmode="Static"
                data-bs-toggle="tab" href="#searchtab8" role="tab" aria-controls="searchtab8" aria-selected="false"></a>
        </li>--%>
       <li class="flex-grow-1"></li>

    <!-- Ref No box on right side -->
    <li class="nav-item ms-auto">
    <span class="refno-box pointer">
         <span id="lblRefNo" runat="server"></span>
    </span>
</li>

    </ul>
   

    <br />
    <div class="tab-content" style="overflow-x: auto; width: 100%;">
        <div id="searchtab1" runat="server" class="tab-pane fade show active" clientidmode="Static" role="tabpanel" aria-labelledby="anh_searchtab1">
            <%--111--%>
            <%--<asp:UpdatePanel ID="Upl_PatientSearch" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>--%>
            <div class="card">
                <div class="Table-header row">
                    <a data-bs-toggle="collapse" href="#collapse1">Patient Search</a>
                </div>
                <div id="collapse1" runat="server" class="collapse show" data-bs-parent="#accordion1">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3">
                                <asp:Label for="Ddl_VCategory" runat="server" CssClass="form-label small" Text="Search By"></asp:Label>
                                <asp:DropDownList ID="Ddl_VCategory" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label for="Txt_VRefID" runat="server" CssClass="form-label small"></asp:Label>
                                <div class="d-flex">
                                    <asp:TextBox ID="Txt_VRefID" runat="server" MaxLength="12" CssClass="form-control small" Placeholder="Enter Detail"></asp:TextBox>
                                    &nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="Btn_VSearch" runat="server" Text="Retrieve" CssClass="btn btn-primary btn-sm" OnClick="Btn_VSearch_Click" />
                                    <%-- <asp:ImageButton ID="Btn_VSearch" runat="server" Style="border-start-end-radius: 5px; border-end-end-radius: 5px;" ImageUrl="~/images/ICONS/Icon_Search.png" BackColor="#e8e8e8" ToolTip="Click to search details" OnClick="Btn_VSearch_Click--%>
                                </div>
                            </div>
                        </div>

                        <div class="container">
                            <%-- <div class="row">
        <!-- Ref ID Row -->
        <div class="col-12">
            <div id="TR_RefNo" runat="server" visible="false" style="color: gray;">
                <a>
                    Ref ID:
                    <asp:Label ID="Label2" runat="server" CssClass="form-label small"></asp:Label>
                    &nbsp;
                    <asp:Label ID="Label4" runat="server" Width="48%" ForeColor="red"></asp:Label>
                </a>
            </div>
        </div>
    </div>
    <div class="row" style="display: none;">
      
        <div class="col-md-3">
            <label class="form-label small" for="TextBox1">MUHCS ID<sup style="color: red;">*</sup></label>
            <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server" MaxLength="22" AutoPostBack="true" OnKeyPress="javascript:return allownumbers(event);" />
            <asp:ImageButton ID="ImageButton1" runat="server" Style="border-radius: 5px;" ImageUrl="~/images/ICONS/Icon_Search.png" BackColor="#ffffff" ToolTip="Click to Search" />
        </div>
        <div class="col-md-3">
            <label class="form-label small" for="txtFamilyCardNo">Ration Card<sup style="color: red;">*</sup></label>
            <asp:TextBox ID="txtFamilyCardNo" CssClass="form-control" runat="server" MaxLength="50" AutoPostBack="true" />
            <asp:ImageButton ID="btnSrchCardNo" runat="server" Style="border-radius: 5px;" ImageUrl="~/images/ICONS/Icon_Search.png" BackColor="#ffffff" ToolTip="Click to Search" />
        </div>
        <div class="col-md-3">
            <asp:UpdatePanel ID="UpdatePanelprovider" UpdateMode="Conditional" runat="server">
                <ContentTemplate>
                    <label class="form-label small" for="DropDownList1">TPA/Payer<sup style="color: red;">*</sup></label>
                    <asp:DropDownList ID="DropDownList1" CssClass="form-select" runat="server" AutoPostBack="true">
                       
                    </asp:DropDownList>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
        <div class="col-md-3">
            <label class="form-label small" for="TextBox3">Aadhar Card No ( <font color="red">Optional</font>)</label>
            <asp:TextBox ID="TextBox3" CssClass="form-control" OnKeyPress="javascript:return allownumbers(event);" runat="server" MaxLength="12" TextMode="Password" ReadOnly onfocus="this.removeAttribute('readonly');" />
        </div>
    </div>
    <div class="row" style="display: none;">
      
        <div class="col-md-3">
            <label class="form-label small" for="DropDownList2">Card Type<sup style="color:red;">*</sup></label>
            <asp:DropDownList ID="DropDownList2" CssClass="form-select" runat="server">
             
            </asp:DropDownList>
        </div>
        <div class="col-md-3">
            <label class="form-label small" for="DropDownList3">Family Type</label>
            <asp:DropDownList ID="DropDownList3" CssClass="form-select" runat="server">
               
            </asp:DropDownList>
        </div>
        <div class="col-md-3">
            <label class="form-label small" for="Label7">Aadhaar Seeding</label>
            <asp:Label ID="Label7" runat="server" CssClass="form-label-value small" />
            <input id="Hidden2" type="hidden" runat="server" value="N" />
        </div>
        <div class="col-md-3">
            <label class="form-label small" for="Label8">PMJAY Flag</label>
            <asp:Label ID="Label8" runat="server" CssClass="form-label-value small" />
            <input id="Hidden3" type="hidden" runat="server" value="0" />
        </div>
    </div>
    <div class="row" style="display: none;">
        <div class="col-12 text-center">
           
        </div>
    </div>--%>
                        </div>

                    </div>
                </div>
            </div>
            <%--</ContentTemplate>
                </asp:UpdatePanel>--%>
        </div>
        <div id="searchtab2" runat="server" class="tab-pane fade" clientidmode="Static" role="tabpanel" aria-labelledby="anh_searchtab2">
            <%--222--%>
            <%-- <asp:UpdatePanel ID="UpdatePanel8" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>--%>
            <div class="card" runat="server">
                <div class="Table-header">
                    <a data-bs-toggle="collapse" href="#collapse2">Patient Details</a>
                </div>
                <div id="collapse2" class="collapse show" data-bs-parent="#accordion2">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblTPAPayer" runat="server"> TPA/Payer <sup style="color:red;">*</sup></asp:Label>
                                <asp:DropDownList ID="DdlProvider" runat="server" OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged" AutoPostBack="true" CssClass="form-select small">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblTPAZone" runat="server" Style="display: none;"> TPA/Payer Zone<sup style="color:red;display:none;">*</sup></asp:Label>
                                <asp:Label CssClass="form-label small" ID="lblschme" runat="server"> MUCHS Scheme<sup style="color:red;">*</sup></asp:Label>
                                <asp:DropDownList ID="ddlScheme" runat="server"
                                    AutoPostBack="true" class="form-select small" OnSelectedIndexChanged="ddlScheme_SelectedIndexChanged">
                                </asp:DropDownList>
                                <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="form-select small" Style="display: none;">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblTpaid_H1" runat="server">MUHCS ID</asp:Label><%--Enrolled Type--%>
                                <input id="txttpaid" type="text" runat="server" maxlength="30" class="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblTpaid_H" runat="server">Family Card No</asp:Label>
                                <input id="txtpolno" runat="server" type="text" style="display: none;" maxlength="50" class="form-control small" />
                                <input id="txtFamilyCardNo" runat="server" type="text" maxlength="15" class="form-control small" />
                                <input id="hidIsAadhaarValidated" type="hidden" runat="server" value="2" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3"></div>
                            <div class="col-sm-3"></div>
                            <div class="col-sm-3">
                                <div class="row">
                                    <div class="col-sm-6">
                                    </div>
                                    <div class="col-sm-6"></div>
                                </div>

                            </div>
                            <div class="col-sm-3">
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Patient Name</label><sup style="color: red;">*</sup>
                                <input id="txtpname" type="text" runat="server" maxlength="100" class="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Date of Birth<sup style="color: red;">*</sup></label>
                                <input id="txtDateOfBirth" runat="server" class="datepicker form-control" type="text" placeholder="dd/mm/yyyy" />

                                <%-- <div class="input-group-row">
                                                    <input id="txtDateOfBirth" runat="server" type="text" enableviewstate="true" maxlength="10" class="form-control small" />
                                                    <a id="a3" onclick="cal1x.select(document.getElementById('<%=txtDateOfBirth.ClientID%>'),'a3','dd/MM/yyyy'); return false;"
                                                        <img alt="" src="../images/calendar.jpg" /></a>
                                                </div>
                                                <div id="Div3" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()' />--%>
                            </div>
                            <div class="col-sm-1">
                                <asp:Label CssClass="form-label small" ID="LblEmployer" runat="server">Age</asp:Label>
                                <input id="txtage" type="text" runat="server" maxlength="3" class="form-control small" />
                            </div>
                            <div class="col-sm-2">
                                <label for="DDlage"></label>
                                <asp:DropDownList ID="DDlage" runat="server" CssClass="form-select small">
                                    <asp:ListItem Value="0">Select</asp:ListItem>
                                    <asp:ListItem Value="01" Selected="True">Years</asp:ListItem>
                                    <asp:ListItem Value="02">Months</asp:ListItem>
                                    <asp:ListItem Value="03">Days</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <span class="form-label small">Sex</span><sup style="color: red;">*</sup>
                                <asp:DropDownList ID="ddlsex" runat="server"
                                    CssClass="form-select small" Style="width: 96%;">
                                    <%--<asp:ListItem Value="Male">Male</asp:ListItem>
                                                        <asp:ListItem Value="Female">Female</asp:ListItem>
                                                        <asp:ListItem Value="Transgender">Transgender</asp:ListItem>--%>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblEmployee" runat="server">Family Head Name</asp:Label>
                                <input id="txtEmpName" type="text" runat="server" maxlength="30" class="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="Label120" runat="server">Is Daycare / OPD</asp:Label><br />
<%--                                <asp:CheckBox ID="Chk_Daycare" runat="server" CssClass="form-check small" />--%>
                                <label class="tgl">
                                    <input type="checkbox" id="Chk_Daycare" runat="server" class="tgl-chk" />
                                    <span></span>
                                </label>
                                 <asp:HiddenField ID="hdndaycare" runat="server" />
                            </div>
                            <div class="col-sm-6">
                                <asp:UpdatePanel ID="Upnl_Babyof" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="col-sm-2">
                                            <label class="form-label small" id="Lbl_BabyOf" runat="server">Baby of</label>
                                            <asp:CheckBox ID="Chk_BabyOf" AutoPostBack="true" runat="server" CssClass="form-check small" OnCheckedChanged="chkbabyof_CheckedChanged" />
                                        </div>
                                        <div id="Div_BabyName" runat="server" class="col-sm-4" visible="false">
                                            <label class="form-label small" id="Lbl_BabyName" runat="server">Baby Name</label>
                                            <asp:TextBox ID="Txt_BabyName" runat="server" CssClass="form-control small" />
                                        </div>
                                         <div id="Div_BabyAge" runat="server" class="col-sm-2" visible="false">
                                            <label class="form-label small" id="Lbl_BabyAge" runat="server">Baby Age</label>
                                            <asp:TextBox ID="Txt_BabyAge" runat="server" MaxLength="2" onkeypress="return isNumberKey_new(event)" CssClass="form-control small" oninput="validateBabyAge()" />
                                        </div>
                                        <div id="Div_BabyAgeType" runat="server" class="col-sm-4" visible="false">
                                            <label for="DDl_BabyAgeType">&nbsp;</label>
                                            <asp:DropDownList ID="DDl_BabyAgeType" runat="server" CssClass="form-select small"  onchange="validateBabyAge()">
                                                <asp:ListItem Value="0">Select</asp:ListItem>
                                                <asp:ListItem Value="01" Selected="True">Years</asp:ListItem>
                                                <asp:ListItem Value="02">Months</asp:ListItem>
                                                <asp:ListItem Value="03">Days</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="Chk_BabyOf" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div class="row" style="display: none">
                            <div class="col-sm-3">Aadhaar Seeding</div>
                            <div class="col-sm-3">
                                <asp:Label ID="lblAadhaarSeeding" runat="server" />
                                <asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
                            </div>
                            <div class="col-sm-3">PMJAY Flag</div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="lblPmjayFlag" runat="server" />
                                <input id="hidPmjayFlag" type="hidden" runat="server" value="0" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label13" runat="server">Enrolled Type</label>
                                <input id="txtEnrolmentTypeDesc" type="text" runat="server" maxlength="100" class="form-control small" />
                                <input id="hidEnrolmentType" type="hidden" runat="server" value="0" />
                            </div>

                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblMembCast" runat="server">Member Caste/Category<sup style="color:red;">*</sup></asp:Label>
                                <asp:DropDownList ID="DdlMembCategory" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label16" runat="server">Marital Status</label>
                                <asp:DropDownList ID="ddlMaritalStatus" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblRelation" runat="server">Relation with Primary Insured </asp:Label>
                                <asp:DropDownList ID="DdlRelation" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="row" runat="server" id="TR_PolicyProduct" visible="false">
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label2" runat="server">Card/Policy Product Type</label>
                                <asp:TextBox ID="txtcardtype" runat="server" MaxLength="60" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label4" runat="server">Employee ID</label>
                                <input id="txtEmpID" runat="server" type="text" maxlength="20" class="form-control small" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-2">
                                <label class="form-label small" id="Label5" runat="server">Aadhaar Number(<font color="red">Optional</font>)</label>
                                <div class=" d-flex">
                                    <asp:TextBox ID="txtAadharCardNo" runat="server" MaxLength="12" ReadOnly="true" onfocus="this.removeAttribute('readonly');" CssClass="form-control small"></asp:TextBox>
                                    <asp:ImageButton ID="ImgBtn_AadhaarVerification" runat="server" src="../images/ICONS/Icon_View.png" alt="eKyc" Height="25" Width="25" />
                                    <input id="Hidden4" type="hidden" runat="server" value="2" />
                                </div>
                            </div>
                            <div class="col-sm-1">
                                <div id="Div_Offline" runat="server">
                                    <label class="form-label small" id="Label118" runat="server">Offline</label>

                                    <asp:CheckBox ID="Chk_OfflineRegister" runat="server" CssClass="form-check small" OnCheckedChanged="Chk_OfflineRegister_CheckedChanged" AutoPostBack="true" />

                                </div>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblTokenVal" runat="server">MUCHS Card Issue Date</asp:Label>
                                <input id="txtCardIssueDate" runat="server" class="datepicker form-control" type="text" placeholder="dd/mm/yyyy" />
                                <%--<div class="input-group-row">
                                                    <input id="txtCardIssueDate" runat="server" type="text" enableviewstate="true" maxlength="10" class="form-control small" />
                                                    <a id="a1" onclick="cal1x.select(document.getElementById('<%=txtCardIssueDate.ClientID%>'),'a1','dd/MM/yyyy'); return false;">
                                                        <img alt="" src="../images/calendar.jpg" visible="false" /></a>
                                                </div>
                                                <div id="Div1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()' />--%>
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label7" runat="server">Reporting Date to Hospital</label>
                                <input id="txtDateReportingNWH" runat="server" disabled="disabled" class="datepicker form-control" type="text" placeholder="dd/mm/yyyy" />
                                <%--  <div class="input-group-row">
                                                    <input id="txtDateReportingNWH" runat="server" type="text" enableviewstate="true" maxlength="10" class="form-control small" />
                                                    <a id="anchor121" onclick="cal1x.select(document.getElementById('<%=txtDateReportingNWH.ClientID%>'),'anchor121','dd/MM/yyyy'); return false;">
                                                        <img alt="" src="../images/calendar.jpg" /></a>
                                                </div>
                                                <div id="Div2" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()' />--%>
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label8" runat="server">Patient IP No.</label>
                                <sup style="color: red;">*</sup>
                                <input id="TXTIPNum" type="text" runat="server" maxlength="25" class="form-control small" />
                            </div>
                            <div class="col-sm-3" style="display: none;">
                                <label class="form-label small" id="Label6" runat="server">If Patient Has Child</label>
                                <asp:DropDownList ID="ddlChildYesNo" runat="server" CssClass="form-select small">
                                    <asp:ListItem Text="Yes" Value="Y" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="row" style="display: none;">
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblPrmNum" runat="server" Text="Premium paid receipt number" Visible="false"></asp:Label>
                            </div>
                            <div class="col-sm-3" id="TD_Corporate_lbl" runat="server">
                                <label class="form-label small" id="Label9" runat="server">Employer/Corporate</label>
                            </div>
                        </div>
                        <div class="row" style="display: none;">
                            <div class="col-sm-3">
                                <asp:TextBox ID="TxtPrmNum" runat="server" MaxLength="50" Visible="false" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3" id="TD_Corporate_Val" runat="server">
                                <asp:TextBox ID="txtcorporate" runat="server" MaxLength="50" Visible="false" CssClass="form-control small" />
                                <ajaxToolkit:AutoCompleteExtender ID="ACECorporate" BehaviorID="ACBCorporate" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCorporate" ServicePath="~/CGHS/CorporateAuto.asmx" TargetControlID="txtcorporate" OnClientItemSelected="CorporateAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACECorporate" runat="server" TargetControlID="txtcorporate" WatermarkText="Enter Employer/Corporate" WatermarkCssClass="form-control small" />
                            </div>
                        </div>
                        <div class="row" id="Tr_Occupation" visible="false" runat="server">
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblPatient" runat="server" Text="Patient Occupation"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <input id="TxtPatOccupation" type="text" runat="server" maxlength="50" class="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblOccupation" runat="server" Text="Employee/Primary Insured Occupation"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <input id="TxtEmpOccupation" type="text" runat="server" maxlength="50" class="form-control small" />
                            </div>
                        </div>
                        <div class="row" visible="false" runat="server" id="TR_AnnualIncome">
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label10" runat="server">Telephone No. (with STD)</label>
                            </div>
                            <div class="col-sm-3">
                                <input id="TxtPhone" type="text" runat="server" maxlength="15" class="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblMainMemberIncome" runat="server" Text="Main Member Annual Income"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <input id="TxtMainMemIncome" type="text" runat="server" maxlength="10" class="form-control small" />
                            </div>
                        </div>
                        <div class="row">


                            <div class="col-sm-3" style="display: none;">
                                <label class="form-label small" id="Label11" runat="server">Insurance Company</label>
                            </div>
                        </div>
                        <div class="row">

                            <div class="col-sm-3" style="display: none;">
                                <asp:DropDownList ID="DdlInsComp" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="row">

                            <%-- <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
                                                <ContentTemplate>--%>

                            <div class="row" id="TR_familyType" runat="server" visible="true">
                                <div class="col-sm-3">
                                    <label class="form-label small" id="Label12" runat="server">Mobile No.</label>
                                    <input id="txtmobile" type="text" runat="server" maxlength="15" class="form-control small" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="LblFamilyType" runat="server">Family Type</asp:Label>
                                    <asp:DropDownList ID="DdlFamilyType" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label class="form-label small" id="Label14" runat="server">Family Card Type</label><sup style="color: red;">*</sup>
                                    <asp:DropDownList ID="DdlFamilyCardType" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label class="form-label small" id="Label15" runat="server">E-Mail</label>
                                    <input id="txtmail" runat="server" type="text" maxlength="45" class="form-control small" />
                                    <asp:RegularExpressionValidator ID="revmailtor1" runat="server" ControlToValidate="txtmail"
                                        ErrorMessage="Enter Correct Mail Format" Font-Size="XX-Small" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">Enter Correct Mail Format</asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <%--</ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                                                </Triggers>
                                            </asp:UpdatePanel>--%>
                        </div>
                        <div class="row">
                            <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                    <div class="row" id="TR_Village" runat="server" visible="true">
                                        <div class="col-sm-3">
                                            <asp:Label CssClass="form-label small" ID="LblPatDistrict" runat="server">Patient District </asp:Label>
                                            <asp:DropDownList ID="ddlDistrict" runat="server" CssClass="form-select small" AutoPostBack="true" Visible="false">
                                            </asp:DropDownList>
                                            <asp:TextBox ID="TxtDistrict" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                            <ajaxToolkit:AutoCompleteExtender ID="ACEDistrict" BehaviorID="ACBDistrict" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx" TargetControlID="TxtDistrict" OnClientItemSelected="DistrictAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                            <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict" runat="server" TargetControlID="TxtDistrict" WatermarkText="Enter Patient District" WatermarkCssClass="form-control small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label CssClass="form-label small" ID="LblVillageH" runat="server">Patient Village </asp:Label>
                                            <asp:DropDownList ID="ddlVillage" runat="server" CssClass="form-select small" Style="display: none;"></asp:DropDownList>
                                            <asp:TextBox ID="TxtVillage" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                            <ajaxToolkit:AutoCompleteExtender ID="ACEVillage" BehaviorID="ACBVillage" runat="server" MinimumPrefixLength="3" ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx" TargetControlID="TxtVillage" OnClientItemSelected="VillageAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                            <ajaxToolkit:TextBoxWatermarkExtender ID="TBEVillage" runat="server" TargetControlID="TxtVillage" WatermarkText="Enter Village Name" WatermarkCssClass="form-control small" />
                                        </div>
                                        <div class="col-sm-3">
                                            <label class="form-label small" id="Label19" runat="server">Postal Code</label>
                                            <asp:TextBox ID="PostalCodeTB" runat="server" MaxLength="10" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label CssClass="form-label small" ID="LblAddress" runat="server">Address </asp:Label>
                                            <textarea id="txtaddr" runat="server" rows="1" cols="2" class="form-control small"></textarea>
                                        </div>
                                    </div>


                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                                </Triggers>
                            </asp:UpdatePanel>

                            <div class="col-sm-6">
                                <div class="row">

                                    <div class="col-sm-3" style="width: 25%; display: none;">
                                        <label class="form-label small" id="Label20" runat="server">State</label>
                                    </div>

                                </div>
                                <div class="row">

                                    <div class="col-sm-3" style="display: none;">
                                        <asp:TextBox ID="TxtState" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>

                                    </div>

                                </div>


                            </div>
                        </div>
                        <div id="Div_RegisterDoc" runat="server" class="row">
                            <asp:UpdatePanel ID="UpdatePanel21" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" ID="Label121" runat="server">Upload Document</asp:Label><sup style="color:red;">*</sup>
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="fupUploadFiles1" runat="server" CssClass="form-control small" OnChange="TriggerFileUpload();" />
                                            <asp:Label ID="lbl_fupUploadFiles1" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="LB_DraftFile1" runat="server" Visible="false" OnClick="LB_DraftFile1_Click"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" ID="Label122" runat="server">Comments</asp:Label>
                                        <asp:TextBox ID="txtUploadFilesRemarks1" CssClass="form-control-multi small" runat="server" Width="98%" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="Btn_Register" />
                                    <asp:PostBackTrigger ControlID="LB_DraftFile1" />

                                </Triggers>
                            </asp:UpdatePanel>
                            <div class="col-sm-3" style="display: none;">
                                <asp:Label CssClass="form-label small" ID="Label123" runat="server">Upload Document 2</asp:Label>
                                <div class="input-group-row">
                                    <asp:FileUpload ID="fupUploadFiles2" CssClass="form-control small" runat="server" />
                                    <asp:Label ID="lbl_fupUploadFiles2" runat="server" CssClass="form-label small"></asp:Label>
                                    <asp:LinkButton CssClass="btn-link small" ID="LB_DraftFile2" runat="server" Visible="false"></asp:LinkButton>
                                </div>
                            </div>
                            <div class="col-sm-3" style="display: none;">
                                <asp:Label CssClass="form-label small" ID="Label124" runat="server">Comments 2</asp:Label>
                                <asp:TextBox ID="txtUploadFilesRemarks2" CssClass="form-control-multi small" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox></td>
                            </div>
                        </div>
                        <div class="row" runat="server" style="display: none;">
                            <div class="col-sm-3" colspan="1">
                                <div class="row">
                                    <div class="col-sm-3" style="width: 25%; display: none;">
                                        <asp:Label CssClass="form-label small" ID="LblCity" runat="server">Patient City/Taluk  </asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3" style="width: 25%; display: none;">
                                        <asp:TextBox ID="CityTB" runat="server" MaxLength="20" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:AutoCompleteExtender ID="ACETaluk" BehaviorID="ACBTaluk" runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx" TargetControlID="CityTB" OnClientItemSelected="TalukAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk" runat="server" TargetControlID="CityTB" WatermarkText="Enter Taluk Name" WatermarkCssClass="form-control small" />
                                    </div>
                                </div>


                            </div>

                        </div>

                        <div class="row" id="TR_Country" runat="server" style="display: none;">
                            <div class="col-sm-3" style="display: none;">
                                <asp:Label CssClass="form-label small" ID="LblCountryH" runat="server" Style="display: none;">Country </asp:Label><br />
                                <asp:TextBox ID="CountryTB" runat="server" MaxLength="20" CssClass="form-control small" Style="display: none;"></asp:TextBox>
                            </div>

                        </div>
                        <div class="row" id="TR_EmployerVillage" visible="false" runat="server">
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblEmployerVillage" runat="server">Employer/Cooperative Society Village    </asp:Label><br />
                                <asp:TextBox ID="TxtEmployerVillage" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                <ajaxToolkit:AutoCompleteExtender ID="ACEVillage1" BehaviorID="ACBVillage1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx" TargetControlID="TxtEmployerVillage" OnClientItemSelected="VillageAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender26" runat="server" TargetControlID="TxtEmployerVillage" WatermarkText="Enter Cooperative Society Village" WatermarkCssClass="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblEmployerTaluk" runat="server">Employer/Cooperative Society Taluk    </asp:Label><br />
                                <asp:TextBox ID="TxtEmployerTaluk" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                <ajaxToolkit:AutoCompleteExtender ID="ACETaluk1" BehaviorID="ACBTaluk1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx" TargetControlID="TxtEmployerTaluk" OnClientItemSelected="TalukAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk1" runat="server" TargetControlID="TxtEmployerTaluk" WatermarkText="Enter Cooperative Society Taluk" WatermarkCssClass="form-control small" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblEmployerDistrict" runat="server" Visible="false">                                                Employer/Cooperative Society District</asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <asp:TextBox ID="TxtEmployerDistrict" runat="server" MaxLength="50" Visible="false" CssClass="form-control small"></asp:TextBox>
                                <ajaxToolkit:AutoCompleteExtender ID="ACEDistrict1" BehaviorID="ACBDistrict1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx" TargetControlID="TxtEmployerDistrict" OnClientItemSelected="DistrictAutoSelected"></ajaxToolkit:AutoCompleteExtender>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict1" runat="server" TargetControlID="TxtEmployerDistrict" WatermarkText="Enter Cooperative Society District" WatermarkCssClass="form-control small" />
                            </div>
                        </div>

                    </div>
                </div>
            </div>
           <asp:UpdatePanel ID="UpdatePanel19" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
            <div class="card" runat="server" visible="false">
                <div class="Table-header">
                    <a data-bs-toggle="collapse" href="#collapse3">Referrer Details</a>
                </div>
                <div id="collapse3" class="collapse show" data-bs-parent="#accordion3">
                    <div class="card-body">

                        <div class="row">
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label26" runat="server">Referrer Type</label><sup style="color: red;">*</sup>
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label27" runat="server">Date of Referal</label>
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label28" runat="server">Attendee Name</label>
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label29" runat="server">Referal ID</label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">

                                <asp:DropDownList ID="ddlReferrer" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <div class="input-group-row">
                                    <input id="txtreferaldate" runat="server" type="text" enableviewstate="true" maxlength="10" class="form-control small" />
                                    <a id="a5" onclick="cal1x.select(document.getElementById('<%=txtreferaldate.ClientID%>'),'a5','dd/MM/yyyy'); return false;">
                                        <img alt="" src="../images/calendar.jpg" /></a>
                                </div>
                                <div id="Div5" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()' />
                            </div>
                            <div class="col-sm-3">
                                <asp:TextBox ID="txtAttendeeName" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <asp:TextBox ID="TxtReferalId" runat="server" MaxLength="30" CssClass="form-control small" />
                            </div>
                        </div>
                        <div class="row">
                            <asp:CheckBox ID="ckbHC" Checked="false" runat="server" Text="Referred By Health Camp" Enabled="false" Style="font-size: 12px;" />
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label30" runat="server">Referred Hospital</label>
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label31" runat="server">Patient village</label>
                            </div>
                            <div class="col-sm-6">
                                <label class="form-label small" id="Label32" runat="server">Referal Remarks</label>
                            </div>
                        </div>
                        <div class="row align-text-top">
                            <div class="col-sm-3">
                                <asp:TextBox ID="txtReferredHospital" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <asp:TextBox ID="txtPatinetHCvillage" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-6">
                                <asp:TextBox ID="txtReferrerRemarks" runat="server" MaxLength="500" TextMode="MultiLine" CssClass="form-control small"></asp:TextBox>
                            </div>
                        </div>



                    </div>


                    <div style="margin-top: 10px;">

                        <div class="row">
                            <div class="col-sm-3" align="center">
                                <asp:HiddenField ID="hdnCardNo" runat="server" />
                                <asp:HiddenField ID="HidTpaid" runat="server" />

                                &nbsp;
                    <asp:Button runat="server" ID="BtnUnlock" Text="Unlock" CssClass="btn btn-primary btn-sm" Visible="false" />
                                <%--OnClick="BtnUnlock_Click"--%>
                            </div>
                        </div>

                    </div>
                </div>
            </div>
                         <div class="container-fluid text-center" runat="server">
     <asp:Button ID="Btn_Register" runat="server" Text="Verify & Register" CssClass="btn btn-primary btn-sm" OnClick="Btn_Register_Click" />
 </div>
                              </ContentTemplate>
                </asp:UpdatePanel>
           
            <%--</ContentTemplate>
                </asp:UpdatePanel>--%>
        </div>
        <div id="searchtab3" runat="server" class="tab-pane fade" clientidmode="Static" role="tabpanel" aria-labelledby="anh_searchtab3">
            <%--333--%>
            <div id="divMedicalDetails">
                <div id="accordion5">
                    <div class="card" runat="server">
                        <div class="Table-header">
                            <a data-bs-toggle="collapse" href="#collapse5">Treatment Details</a>
                        </div>
                        <div id="collapse5" class="collapse show" data-bs-parent="#accordion5">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-sm-6">
                                        <label class="form-label small" id="Label33" runat="server">Chief Complaints</label>
                                        <input id="txtailment" runat="server" type="text" maxlength="200" class="form-control small" />
                                    </div>
                                    <div class="col-sm-6">
                                        <label class="form-label small" id="Label34" runat="server">Duration of Present Illness</label>
                                        <input id="txtdofpail" runat="server" type="text" maxlength="200" class="form-control small" />
                                    </div>
                                </div>
                                <div class="row">
                                     <div class="col-sm-6" id="TR_RelevantClinical" runat="server">
                                        <label class="form-label small" id="Label36" runat="server">Relevant Clinical Findings</label>
                                        <input id="txtcfinding" runat="server" type="text" maxlength="200" class="form-control small" />
                                    </div>
                                    <div class="col-sm-6">
                                        <label class="form-label small" id="Label35" runat="server" visible="false">Past History of Present Ailment</label>
                                        <input id="txtehistory" runat="server" type="text" maxlength="200" class="form-control small"  visible="false" />
                                    </div>
                                   
                                </div>
                                <div class="row">
                                    <div class="col-sm-12" id="TR_PEDComplication" runat="server" visible="false">
                                        <label class="form-label small" id="Label37" runat="server">Whether Present Ailment is a Complication of any Chronic/ Pre-Existing Disease/ Operation</label>
                                        <div class="input-group-row">
                                            <asp:RadioButtonList ID="rbPredis" runat="server" CssClass="form-check-radio small" RepeatDirection="Horizontal" Width="60%">
                                                <asp:ListItem>Yes</asp:ListItem>
                                                <asp:ListItem>No</asp:ListItem>
                                                <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                            </asp:RadioButtonList>
                                            <asp:TextBox ID="TxtComplication" runat="server" MaxLength="185" CssClass="form-control small"></asp:TextBox>
                                            <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server"
                                                TargetControlID="TxtComplication"
                                                WatermarkText="If Yes, Since When and Remarks"
                                                WatermarkCssClass="form-control small" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row" id="TR_Causes" runat="server">
                                    <div class="col-sm-12">
                                        <label class="form-label small" id="Label38" runat="server">Whether present illness is due to</label>
                                        <div class="d-flex">
                                            <asp:CheckBoxList ID="CBLIllnessReasons" runat="server" RepeatDirection="Horizontal" CssClass="form-check small"></asp:CheckBoxList>
                                            <br />
                                            <br />
                                            <br />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion6">
                    <div class="card" runat="server" id="divDiagnose">
                        <div class="Table-header">
                            <a data-bs-toggle="collapse" href="#collapse6">Diagnosis</a>
                        </div>
                        <div id="collapse6" class="collapse" data-bs-parent="#accordion6">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-sm-9">
                                        <label class="form-label small">Diagnosis<sup style="color: red;">*</sup></label>
                                        <asp:TextBox ID="txtpdiagnosis1" runat="server" Rows="2" TextMode="MultiLine" MaxLength="200" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server" ID="LblIcd_H">ICD Code</asp:Label>
                                        <asp:TextBox ID="TxtICD1" runat="server" MaxLength="15" Width="95%" CssClass="form-control small"></asp:TextBox>
                                        <%--<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="TxtICD1" OnClientItemSelected ="ICDSelected" > </ajaxToolkit:AutoCompleteExtender>--%>
                                        <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageIDC" ServicePath="../CGHS/GetICDPackages.asmx" TargetControlID="TxtICD1"></ajaxToolkit:AutoCompleteExtender>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server"
                                            TargetControlID="TxtICD1" WatermarkText="Enter ICD code" WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                <div class="row" id="TR_Diff1" runat="server">
                                    <div class="col-sm-9">
                                        <label class="form-label small" id="Label39" runat="server">Differential Diagnosis</label>
                                        <asp:TextBox ID="txtpdiagnosis2" runat="server" Rows="3" TextMode="MultiLine" MaxLength="200" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label40" runat="server">ICD Code</label>
                                        <asp:TextBox ID="TxtICD2" runat="server" MaxLength="15" Width="95%" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender3" BehaviorID="AutoCompleteBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="TxtICD2" OnClientItemSelected="ICDSelected"></ajaxToolkit:AutoCompleteExtender>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server"
                                            TargetControlID="TxtICD2" WatermarkText="Enter ICD code" WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion7">
                    <div class="card" runat="server" id="divTreatment">
                        <div class="Table-header">
                            <a data-bs-toggle="collapse" href="#collapse7">Plan of Treatment</a>
                        </div>
                        <div id="collapse7" class="collapse" data-bs-parent="#accordion7">
                                <%--<div class="card-body">--%>
                                <div class="row" style="display:none;">
                                    <div class="col-sm-9">
                                        <label class="form-label small" id="Label17" runat="server"><b>Treatment Name</b><sup style="color: red;">*</sup></label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server" ID="LblIcd_H1"> <b> ICD 10 PCS Code</b></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label41" runat="server">Treatment Type<sup style="color: red;">*</sup></label>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:RadioButtonList ID="rbtnTreatementType" runat="server" RepeatDirection="Horizontal" CssClass="form-check small" onclick="OnChangeTreatmentType()">
                                            <asp:ListItem Selected="True" Value="M">Medical Management</asp:ListItem>
                                            <asp:ListItem Value="S">Surgical Management</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label42" runat="server">Investigations</label>
                                    </div>
                                    <div class="col-sm-6">
                                        <input id="txtinvest" runat="server" type="text" maxlength="200" class="form-control small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="TxtCPT1" runat="server" MaxLength="15" Width="95%" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender5" BehaviorID="AutoCompleteBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT1" OnClientItemSelected="ICDSelected"></ajaxToolkit:AutoCompleteExtender>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server"
                                            TargetControlID="TxtCPT1" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                              
                                <div class="row" id="tr_medmgt" runat="server" style="display:none;">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label44" runat="server">Medical Management<sup style="color: red;">*</sup></label>
                                    </div>
                                    <div class="col-sm-6">
                                        <input id="txtmedical" runat="server" type="text" maxlength="200" class="form-control small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="TxtCPT3" runat="server" MaxLength="15" Width="95%" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender7" BehaviorID="AutoCompleteBehavior7" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT3" OnClientItemSelected="ICDSelected"></ajaxToolkit:AutoCompleteExtender>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server"
                                            TargetControlID="TxtCPT3" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                <div class="row" id="tr_surmgt" runat="server" style="display:none;">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label45" runat="server">Surgical Management</label><sup style="color: red;">*</sup>
                                    </div>
                                    <div class="col-sm-6">
                                        <input id="txtsmanage" runat="server" type="text" maxlength="200" class="form-control small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="TxtCPT4" runat="server" MaxLength="15" Width="95%" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender8" BehaviorID="AutoCompleteBehavior8" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT4" OnClientItemSelected="ICDSelected"></ajaxToolkit:AutoCompleteExtender>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server"
                                            TargetControlID="TxtCPT4" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                               
                                <div class="row" id="TR_TypeOfAnesthesia" runat="server">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label47" runat="server">If surgery, type of Anesthesia</label>
                                    </div>
                                    <div class="col-sm-9">
                                        <asp:CheckBoxList ID="CBLAnesthesiaType" runat="server" RepeatDirection="Horizontal" CssClass="form-check small">
                                        </asp:CheckBoxList>
                                    </div>
                                </div>
                                <div class="row" style="display:none;">
                                    <div class="col-sm-3">
                                        <label class="form-label small" for="Label46" id="Label46" runat="server">Other Treatments</label>

                                    </div>
                                    <div class="col-sm-6">
                                        <input id="txtprothers" runat="server" type="text" maxlength="200" class="form-control small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="TxtCPT5" runat="server" MaxLength="15" Width="95%" CssClass="form-control small" ></asp:TextBox>
                                        <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender9" BehaviorID="AutoCompleteBehavior9" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT5" OnClientItemSelected="ICDSelected"></ajaxToolkit:AutoCompleteExtender>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server"
                                            TargetControlID="TxtCPT5" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                <div class="row" style="display:none;">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label43" runat="server">Intensive Care</label>
                                    </div>
                                    <div class="col-sm-6">
                                        <input id="txtintensive" runat="server" type="text" maxlength="200" class="form-control small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:TextBox ID="TxtCPT2" runat="server" MaxLength="15" Width="95%" CssClass="form-control small" ></asp:TextBox>
                                        <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender6" BehaviorID="AutoCompleteBehavior6" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT2" OnClientItemSelected="ICDSelected"></ajaxToolkit:AutoCompleteExtender>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server"
                                            TargetControlID="TxtCPT2" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                <%--</div>--%>
                        </div>
                    </div>
                </div>
                <div id="accordion8">
                    <div class="card" runat="server" id="divFindings">
                        <div class="Table-header">
                            <a data-bs-toggle="collapse" href="#collapse8">Clinical Findings</a>
                        </div>
                        <div id="collapse8" class="collapse" data-bs-parent="#accordion8">
                            <div class="card-body" id="TR_ClinicalFindings" runat="server">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label48" runat="server">Blood Pressure</label>
                                        <asp:TextBox ID="txtBP" runat="server" MaxLength="15" Style="width: 95%" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label49" runat="server">Pulse</label>
                                        <asp:TextBox ID="Txtpulse" runat="server" MaxLength="15" Style="width: 95%" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label50" runat="server">Cardiovascular System</label>
                                        <asp:TextBox ID="txtCVS" runat="server" MaxLength="15" Style="width: 95%" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label51" runat="server">Physical Appearance</label>
                                        <asp:TextBox ID="txtPA" runat="server" MaxLength="15" Style="width: 95%" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label52" runat="server">Respiratory System</label>
                                        <asp:TextBox ID="txtRS" runat="server" MaxLength="15" Style="width: 95%" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label53" runat="server">Central Nervous System</label>
                                        <asp:TextBox ID="TxtCNS" runat="server" MaxLength="100" Style="width: 95%" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label54" runat="server">Temperature</label>
                                        <asp:TextBox ID="txtTemperature" runat="server" MaxLength="100" Style="width: 95%" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-3"></div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion9">
                    <div class="card" runat="server" id="divExistingDis">
                        <div class="Table-header">
                            <a data-bs-toggle="collapse" href="#collapse9">Pre-Existing Diseases</a>
                        </div>
                        <div id="collapse9" class="collapse" data-bs-parent="#accordion9">
                            <div class="card-body" id="TR_PEDTable" runat="server">
                                <div class="row text-left">
                                    <div class="col-sm-6">
                                        <label class="form-label small" id="Label18" runat="server"><b>Disease Name</b></label>
                                    </div>
                                    <div class="col-sm-6">
                                        <label class="form-label small" id="Label21" runat="server"><b>Since When & Remarks</b></label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label55" runat="server">Hypertension</label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:RadioButtonList CssClass="form-check small" ID="rbHT" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtHT" runat="server" MaxLength="300" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server"
                                            TargetControlID="txtHT"
                                            WatermarkText="If Yes, Since When and Remarks"
                                            WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label56" runat="server">Diabetes</label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:RadioButtonList CssClass="form-check small" ID="rbDiabetic" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtDiabetic" runat="server" MaxLength="185" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="txtDiabetic" WatermarkText="If Yes, Since When and Remarks"
                                            WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label57" runat="server">Heart</label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:RadioButtonList CssClass="form-check small" ID="rbHeart" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtHeart" runat="server" MaxLength="185" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="txtHeart" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label58" runat="server">COPD</label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:RadioButtonList ID="rbCOPD" runat="server" CssClass="form-check small" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtcopd" runat="server" MaxLength="185" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender16" runat="server" TargetControlID="txtcopd" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                <div class="row" style="display:none;">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label59" runat="server">S.T.D./HIV</label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:RadioButtonList CssClass="form-check small" ID="rbSTD" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtstd" runat="server" MaxLength="185" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server" TargetControlID="txtstd" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label60" runat="server">Asthma</label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:RadioButtonList CssClass="form-check small" ID="rbAsthama" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtAsthama" runat="server" MaxLength="185" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="txtAsthama" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label61" runat="server">Epilepsy</label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadEpilepsy" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="TxtEpilepsy" runat="server" MaxLength="185" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender25" runat="server" TargetControlID="TxtEpilepsy" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label62" runat="server">Cancer</label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadCancer" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="TxtCancer" runat="server" MaxLength="185" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender23" runat="server" TargetControlID="TxtCancer" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label63" runat="server">Arthritis</label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadArthritis" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="TxtArthritis" runat="server" MaxLength="185" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender24" runat="server" TargetControlID="TxtArthritis" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label64" runat="server">Congenital Disease</label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadCongDis" runat="server" RepeatDirection="Horizontal" >
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label66" runat="server">Other</label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:RadioButtonList CssClass="form-check small" ID="rbDiseases" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                            <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtDiseases" runat="server" MaxLength="185" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server" TargetControlID="txtDiseases" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label65" runat="server" visible="false">Consanguineous Marriage</label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadConsangMarriage" runat="server" RepeatDirection="Horizontal"  visible="false">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem Selected="True">No</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <label class="form-label small" id="Label22" runat="server"><b>Alcohol and Smoking Information</b></label>
                                    </div>
                                    <div class="col-sm-6">
                                        <label class="form-label small" id="Label23" runat="server"><b>Since When & Remarks</b></label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label67" runat="server">Alcohol/Drugs Intoxication</label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:RadioButtonList CssClass="form-check small" ID="rbDrugsIntox" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtAlcoholDrug" runat="server" MaxLength="195" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtAlcoholDrug" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label68" runat="server">Smoking History </label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RdoSmoking" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem>Yes</asp:ListItem>
                                            <asp:ListItem>No</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="TxtSmoking" runat="server" MaxLength="195" CssClass="form-control small"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="TxtSmoking" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="form-control small" />
                                    </div>
                                </div>
                                <div class="row" id="TRMAT0" runat="server" visible="false">
                                    <div class="col-sm-12">
                                        <label class="form-label small" id="Label24" runat="server"><b>Maternity Details</b></label>
                                    </div>
                                </div>
                                <div class="row" id="TRMAT1" runat="server" visible="false">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label69" runat="server">G</label>
                                        <input id="txtg" runat="server" maxlength="10" type="text" class="form-control small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label70" runat="server">P</label>
                                        <input id="txtp" runat="server" maxlength="10" type="text" class="form-control small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label71" runat="server">L</label>
                                        <input id="txtl" runat="server" maxlength="10" type="text" class="form-control small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label72" runat="server">A</label>
                                        <input id="txta" runat="server" maxlength="10" type="text" class="form-control small" />
                                    </div>
                                </div>
                                <div class="row" id="TRMAT2" runat="server" visible="false">
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label73" runat="server">LMP [dd/mm/yyyy]</label>
                                        <div class="d-flex">
                                            <input id="txtlmp" runat="server" readonly="readonly" maxlength="10" type="text" class="date_format form-control small" />
                                            <img src="../images/calendar.jpg" alt="Calendar Icon" class="datepicker-icon"
                                                onclick="$('#<%= txtlmp.ClientID %>').datepicker('show');" style="width: 25px; height: 25px;" />
                                            <div id="testdiv2" style="visibility: hidden; position: fixed; background-color: #f8f8ff; z-index: 10039;"></div>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label74" runat="server">EDD [dd/mm/yyyy]</label>
                                        <div class="d-flex">
                                            <input id="txtedd" runat="server" readonly="readonly" maxlength="10" type="text" class="date_format form-control small" />
                                            <img src="../images/calendar.jpg" alt="Calendar Icon" class="datepicker-icon"
                                                onclick="$('#<%= txtedd.ClientID %>').datepicker('show');" style="width: 25px; height: 25px;" />
                                        </div>
                                    </div>
                                    <div class="col-sm-3" id="TRMAT3" runat="server">
                                        <label class="form-label small" id="Label75" runat="server">Expected Delivery Mode</label>
                                        <asp:DropDownList ID="ddlexpected" runat="server" EnableViewState="true" CssClass="form-select small">
                                            <%--<asp:ListItem></asp:ListItem>--%>
                                            <asp:ListItem Value="02">Normal</asp:ListItem>
                                            <asp:ListItem Value="01">LCS</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3"></div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-12" align="center">
                        <asp:UpdatePanel ID="UpdatePanel6" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:Button ID="btnMediDetails" runat="server" Text="Save Medical Details" CssClass="btn btn-primary btn-sm" OnClick="btnMediDetails_Click" />
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnMediDetails" />
                            </Triggers>
                        </asp:UpdatePanel>
                        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender9" runat="server" TargetControlID="UpdatePanel6">
                            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
    <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
                        </ajaxToolkit:UpdatePanelAnimationExtender>
                    </div>
                </div>
                <br />
            </div>
        </div>
        <div id="searchtab4" runat="server" class="tab-pane fade" clientidmode="Static" role="tabpanel" aria-labelledby="anh_searchtab4">
            <%--444--%>
            <div class="card" runat="server" id="divHospDetails">
                <div class="Table-header">
                    <a data-bs-toggle="collapse" href="#collapse11">Hospital Details</a>
                </div>
                <div id="collapse11" class="collapse show" data-bs-parent="#accordion11">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3" id="Div_AdmissionDate" runat="server">
                                <label class="form-label small" id="Label25" runat="server">Admission Date/Time</label><sup style="color: red;">*</sup>

                                <div class="d-flex align-items-center flex-wrap gap-2">
                                    <!-- Date Input -->
                                    <input id="txtFromDate" runat="server" type="text"
                                        class="date_format form-control form-control-sm"
                                        style="width: 110px;" readonly="readonly" />
                                    <img src="../images/calendar.jpg" alt="Calendar Icon" class="datepicker-icon"
                                        onclick="$('#<%= txtFromDate.ClientID %>').datepicker('show');" style="width: 25px; height: 25px;" />
                                    <asp:DropDownList ID="ddlhour" runat="server" CssClass="form-select form-select-sm"
                                        Width="45px" Style="height: 30px; font-size: 13px; padding: 2px 6px;">
                                        <asp:ListItem>01</asp:ListItem>
                                        <asp:ListItem>02</asp:ListItem>
                                        <asp:ListItem>03</asp:ListItem>
                                        <asp:ListItem>04</asp:ListItem>
                                        <asp:ListItem>05</asp:ListItem>
                                        <asp:ListItem>06</asp:ListItem>
                                        <asp:ListItem>07</asp:ListItem>
                                        <asp:ListItem>08</asp:ListItem>
                                        <asp:ListItem>09</asp:ListItem>
                                        <asp:ListItem>10</asp:ListItem>
                                        <asp:ListItem>11</asp:ListItem>
                                        <asp:ListItem>12</asp:ListItem>
                                    </asp:DropDownList>
                                    <!-- Minute Textbox -->
                                    <asp:TextBox ID="TxtMin" MaxLength="2" Text="00" runat="server" onkeypress="return isNumberKey_new(event)" CssClass="form-control form-control-sm"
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
                            <div class="col-sm-3" id="Div_DischargeDate" runat="server">
                                <label class="form-label small" id="Label76" runat="server">Expected Discharge Date</label><sup style="color: red;">*</sup>
                                <div class="input-group-row">
                                    <input id="txtToDate" runat="server" readonly="readonly" type="text" onchange='date1()' enableviewstate="true" maxlength="10" class="date_format form-control small" />
                                    <img src="../images/calendar.jpg" alt="Calendar Icon" class="datepicker-icon"
                                        onclick="$('#<%= txtToDate.ClientID %>').datepicker('show');" style="width: 25px; height: 25px;" />
                                </div>
                            </div>
                            <div class="col-sm-3" id="Div_ServiceDate" runat="server" visible="false">
                                <label class="form-label small" id="Label125" runat="server">Service Date</label><sup style="color: red;">*</sup>
                                <div class="input-group-row">
                                    <input id="txtServiceDate" runat="server" readonly="readonly" type="text" onchange='date1()' enableviewstate="true" maxlength="10" class="date_format form-control small" />
                                    <img src="../images/calendar.jpg" alt="Calendar Icon" class="datepicker-icon"
                                        onclick="$('#<%= txtServiceDate.ClientID %>').datepicker('show');" style="width: 25px; height: 25px;" />
                                </div>
                            </div>
                            <div class="col-sm-3" style="display:none;">
                                <label class="form-label small" id="Label77" runat="server">FollowUp Date</label>
                                <div class="input-group-row">
                                    <input id="txtFollowUpDate" runat="server" readonly="readonly" type="text" onchange='date1()' enableviewstate="true" maxlength="10" class="date_format form-control small" />
                                    <img src="../images/calendar.jpg" alt="Calendar Icon" class="datepicker-icon"
                                        onclick="$('#<%= txtFollowUpDate.ClientID %>').datepicker('show');" style="width: 25px; height: 25px;" />
                                </div>
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label82" runat="server">Expected Date of Surgery</label>
                                <div class="input-group-row">
                                    <input id="txtExpectedDateSurgery" runat="server" type="text" readonly="readonly" enableviewstate="true" maxlength="10" disabled="disabled" class="date_format form-control small" />
                                    <asp:ImageButton ID="imgCalendar" runat="server"
                                        ImageUrl="~/images/calendar.jpg"
                                        OnClientClick="$('#<%= txtExpectedDateSurgery.ClientID %>').datepicker('show'); return false;"
                                        Width="25px" Height="25px" Style="pointer-events: none; opacity: 0.5;" />
                                </div>
                                <div id="Div4" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()'></div>
                            </div>
                        </div>
                        <asp:UpdatePanel ID="UpdatePanel10" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="row">
                                    <div class="col-sm-3" style="display:none;">
                                        <label class="form-label small" id="Label78" runat="server">Room/Ward Type</label><sup style="color: red;">*</sup>
                                        <input id="TxtRoomType" runat="server" type="text" maxlength="20" class="form-control small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label79" runat="server">Room No./Bed No.</label>
                                        <div class="input-group-row">
                                            <asp:TextBox ID="TxtRoomNo" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>/<asp:TextBox ID="TxtBedNo" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <label class="form-label small" id="Label80" runat="server">First Submission Time</label>
                                        <asp:Label CssClass="form-label-value small" ID="lblFirstSubmitTime" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="input-group-row">
                                            <label class="form-label small" id="Label117" runat="server">Ward Entitled</label>
                                        </div>
                                        <div class="input-group-row">
                                            <asp:TextBox ID="txtward" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>
                                        </div>

                                    </div>
                                    <div class="col-sm-3">
                                        <div class="input-group-row">
                                            <label class="form-label small" id="Label119" runat="server">Amount</label>
                                        </div>
                                        <div class="input-group-row">
                                            <asp:TextBox ID="txtwardAmount" runat="server" MaxLength="15" CssClass="form-control small"></asp:TextBox>
                                        </div>

                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div class="row">
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label83" runat="server">Duration of stay in ICU (Days)</label>
                                <input id="txtICUStay" type="text" runat="server" maxlength="5" class="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label84" runat="server">Duration of Stay (Days)</label>
                                <input id="txtRoomStay" type="text" runat="server" maxlength="5" class="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label85" runat="server">Total Duration of Stay (Days)</label>
                                <input id="txtdurstay" type="text" runat="server" maxlength="20" class="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label81" runat="server">Request Type</label><sup style="color: red;">*</sup>
                                <asp:HiddenField ID="hidHospRequest" runat="server" />
                                <asp:DropDownList ID="RadioButtonList1" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="row" id="TR_DutyDrChg" runat="server">
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label86" runat="server">Duty Doctor Charges</label>
                                <input id="Txtdutydoctor" type="text" runat="server" maxlength="10" class="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label87" runat="server">Nursing Charges</label>
                                <input id="Txtnursingcharges" type="text" runat="server" maxlength="10" class="form-control small" />
                            </div>
                        </div>
                        <div class="row" id="Tr_RoomChg" runat="server">
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label small" ID="LblRoomCharge_H" runat="server">Room Charges/Day<sup style="color:red;">*</sup></asp:Label>
                                <input id="txtrrent" type="text" class="form-control small" runat="server" maxlength="10" />
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label88" runat="server">Consultation Charges</label>
                                <input id="txtdfee" type="text" runat="server" class="form-control small" maxlength="10" />
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label89" runat="server">ICU Charges/Day</label>
                                <input id="txticucharge" type="text" runat="server" maxlength="10" class="form-control small" />
                            </div>
                        </div>
                        <div class="row" id="TR_medicineChg" runat="server">
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label90" runat="server">Medicine Charges</label>
                                <input id="txtmedicine" type="text" runat="server" maxlength="10" class="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label91" runat="server">Investigation Charges</label>
                                <input id="txticharge" type="text" runat="server" maxlength="10" class="form-control small" />
                            </div>
                        </div>
                        <div class="row" id="TR_SurgeonChg" runat="server">
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label92" runat="server">Surgeon Charges</label>
                                <input id="TxtSurgeonCharges" type="text" runat="server" maxlength="10" class="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label93" runat="server">Assistant Surgeon Charges</label>
                                <input id="TxtAsstSurgeon" type="text" runat="server" maxlength="10" class="form-control small" />
                            </div>
                        </div>
                        <div class="row" id="TR_AnethesiaChg" runat="server">
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label94" runat="server">Anesthesia Charges</label>
                                <input id="TxtAnesthesia" type="text" runat="server" maxlength="10" class="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label95" runat="server">OT Charges</label>
                                <input id="txtexpen" type="text" runat="server" maxlength="10" class="form-control small" />
                            </div>
                        </div>
                        <div class="row" id="TR_ImplantName" runat='server'>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label96" runat="server">Implant/Stent Name</label>
                                <asp:TextBox ID="TxtImplantName" runat="server" CssClass="form-control small" MaxLength="50"></asp:TextBox>
                            </div>

                            <div class="col-sm-3">
                                <label class="form-label small" id="Label97" runat="server">Implant/Stent Charges</label>
                                <input id="TxtImplantCharge" type="text" runat="server" maxlength="10" class="form-control small" />
                            </div>
                        </div>
                        <div class="row" id="TR_ConSumeChg" runat="server">
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label98" runat="server">Consumables Charges</label>
                                <input id="TxtConsumables" type="text" runat="server" maxlength="10" class="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label99" runat="server">Diet Charges</label>
                                <asp:TextBox ID="TxtDiet" runat="server" CssClass="form-control small" MaxLength="10"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row" id="TR_BedSideChg" runat="server">
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label100" runat="server">BedSide Procedure Charges</label>
                                <input id="TxtBedsidecharges" type="text" runat="server" maxlength="10" class="form-control small" />
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label101" runat="server">Other Charges</label>
                                <input id="txtothers" type="text" runat="server" maxlength="10" class="form-control small" />
                            </div>
                        </div>
                        <div class="row" id="Tr_doctordetails" runat="server">
                            <div class="col-sm-12">
                                <%--<asp:UpdatePanel id="UpdatePanel_implants" runat="server" UpdateMode="Conditional" >
                                         <contenttemplate>--%>

                                <div class="row" id="tr_doctor2" runat="server" visible="false">
                                    <div class="col-sm-1">
                                        <label class="form-label small" id="Label108" runat="server">2.</label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:DropDownList ID="ddlDocDesign2" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </div>
                                    <div class="col-sm-2">
                                        <asp:TextBox ID="TxtDocName2" runat="server" MaxLength="30" CssClass="form-control small"></asp:TextBox>
                                    </div>

                                    <div class="col-sm-3">
                                        <input id="txtregno2" type="text" runat="server" maxlength="20" class="form-control small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <input id="txtdphone2" type="text" runat="server" maxlength="10" class="form-control small" />
                                    </div>
                                </div>
                                <div class="row" id="tr_doctor3" runat="server" visible="false">
                                    <div class="col-sm-1">
                                        <label class="form-label small" id="Label109" runat="server">3.</label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:DropDownList ID="ddlDocDesign3" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </div>
                                    <div class="col-sm-2">
                                        <asp:TextBox ID="TxtDocName3" runat="server" MaxLength="200" CssClass="form-control small"></asp:TextBox>
                                    </div>

                                    <div class="col-sm-3">
                                        <input id="txtregno3" type="text" runat="server" maxlength="20" class="form-control small" />
                                    </div>
                                    <div class="col-sm-3">
                                        <input id="txtdphone3" type="text" runat="server" maxlength="10" class="form-control small" />
                                    </div>
                                </div>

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

                            <div class="col-sm-1">
                                <label class="form-label small"><b></b></label>
                            </div>
                            <div class="col-sm-2">
                                <label class="form-label small"><b></b></label>
                            </div>
                            <div class="col-sm-1"></div>
                        </div>
                        <div style="display: none;">



                            <div class="row" id="TR_Package2">
                                <div class="col-sm-6">
                                    <asp:TextBox ID="TxtPackage1" runat="server" onDrop="blur();return false;" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-2">
                                    <asp:DropDownList ID="DdlPackageRat1" runat="server" EnableViewState="true" CssClass="form-select small" />
                                </div>
                                <div class="col-sm-1">
                                    <asp:DropDownList ID="txtPackage1_Count" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-2">
                                    <asp:TextBox runat="server" ID="lblPackage1_SubTotal" Text="" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-1">
                                    <asp:LinkButton CssClass="btn-link small" ID="LinkButton1" runat="server" OnClientClick="showpre('TR_Package3'); return false;" Text="Add"></asp:LinkButton>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server" TargetControlID="TxtPackage1" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="form-control small" />
                                    <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender4" BehaviorID="PackageBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage1" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                    <input type="hidden" runat="server" id="TxtSelrate1" />
                                    <input type="hidden" runat="server" id="TxtHidRebind1" />
                                    <input type="hidden" runat="server" id="hidpack2" />
                                    <input type="hidden" runat="server" id="hidPackage1_NoofStay" />
                                    <input type="hidden" runat="server" id="hidPackage1_NoofStay_Count" />
                                    <input type="hidden" runat="server" id="txtHidstay1" />
                                </div>
                            </div>
                            <div class="row" id="TR_Package3">
                                <div class="col-sm-6">
                                    <asp:TextBox ID="TxtPackage2" runat="server" onDrop="blur();return false;" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-2">
                                    <asp:DropDownList ID="DdlPackageRat2" runat="server" EnableViewState="true" CssClass="form-select small" />
                                </div>
                                <div class="col-sm-1">
                                    <asp:DropDownList ID="txtPackage2_Count" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-2">
                                    <asp:TextBox runat="server" ID="lblPackage2_SubTotal" Text="" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-1">
                                    <asp:LinkButton CssClass="btn-link small" ID="LinkButton2" runat="server" OnClientClick="showpre('TR_Package4'); return false;" Text="Add"></asp:LinkButton>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender20" runat="server" TargetControlID="TxtPackage2" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="form-control small" />
                                    <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender10" BehaviorID="PackageBehavior3" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage2" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                    <input type="hidden" runat="server" id="TxtSelrate2" />
                                    <input type="hidden" runat="server" id="TxtHidRebind2" />
                                    <input type="hidden" runat="server" id="hidpack3" />
                                    <input type="hidden" runat="server" id="hidPackage2_NoofStay" />
                                    <input type="hidden" runat="server" id="hidPackage2_NoofStay_Count" />
                                    <input type="hidden" runat="server" id="txtHidstay2" />
                                </div>
                            </div>
                            <div class="row" id="TR_Package4">
                                <div class="col-sm-6">
                                    <asp:TextBox ID="TxtPackage3" runat="server" onDrop="blur();return false;" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-2">
                                    <asp:DropDownList ID="DdlPackageRat3" runat="server" EnableViewState="true" CssClass="form-select small" />
                                </div>
                                <div class="col-sm-1">
                                    <asp:DropDownList ID="txtPackage3_Count" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-2">
                                    <asp:TextBox runat="server" ID="lblPackage3_SubTotal" Text="" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-1">
                                    <asp:LinkButton CssClass="btn-link small" ID="LinkButton3" runat="server" OnClientClick="showpre('TR_Package5'); return false;" Text="Add"></asp:LinkButton>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender21" runat="server" TargetControlID="TxtPackage3" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="form-control small" />
                                    <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender11" BehaviorID="PackageBehavior4" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage3" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                    <input type="hidden" runat="server" id="TxtSelrate3" />
                                    <input type="hidden" runat="server" id="TxtHidRebind3" />
                                    <input type="hidden" runat="server" id="hidpack4" />
                                    <input type="hidden" runat="server" id="hidPackage3_NoofStay" />
                                    <input type="hidden" runat="server" id="hidPackage3_NoofStay_Count" />
                                    <input type="hidden" runat="server" id="txtHidstay3" />
                                </div>
                            </div>
                            <div class="row" id="TR_Package5">
                                <div class="col-sm-6">
                                    <asp:TextBox ID="TxtPackage4" runat="server" onDrop="blur();return false;" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-2">
                                    <asp:DropDownList ID="DdlPackageRat4" runat="server" EnableViewState="true" CssClass="form-select small" />
                                </div>
                                <div class="col-sm-1">
                                    <asp:DropDownList ID="txtPackage4_Count" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-2">
                                    <asp:TextBox runat="server" ID="lblPackage4_SubTotal" Text="" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-1">
                                    <asp:LinkButton CssClass="btn-link small" ID="LinkButton4" runat="server" OnClientClick="showpre('TR_Package6'); return false;" Text="Add"></asp:LinkButton>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender22" runat="server" TargetControlID="TxtPackage4" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="form-control small" />
                                    <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender12" BehaviorID="PackageBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage4" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                    <input type="hidden" runat="server" id="TxtSelrate4" />
                                    <input type="hidden" runat="server" id="TxtHidRebind4" />
                                    <input type="hidden" runat="server" id="hidpack5" />
                                    <input type="hidden" runat="server" id="hidPackage4_NoofStay" />
                                    <input type="hidden" runat="server" id="hidPackage4_NoofStay_Count" />
                                    <input type="hidden" runat="server" id="txtHidstay4" />
                                </div>
                            </div>
                            <div class="row" id="TR_Package6">
                                <div class="col-sm-6">
                                    <asp:TextBox ID="TxtPackage5" runat="server" onDrop="blur();return false;" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-2">
                                    <asp:DropDownList ID="DdlPackageRat5" runat="server" EnableViewState="true" CssClass="form-select small" />
                                </div>
                                <div class="col-sm-1">
                                    <asp:DropDownList ID="txtPackage5_Count" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-2">
                                    <asp:TextBox runat="server" ID="lblPackage5_SubTotal" Text="" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-1">
                                    <asp:LinkButton CssClass="btn-link small" ID="LinkButton5" runat="server" OnClientClick="showpre('TR_Package7'); return false;" Text="Add"></asp:LinkButton>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="TxtPackage5" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="form-control small" />
                                    <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender13" BehaviorID="PackageBehavior6" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage5" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                    <input type="hidden" runat="server" id="TxtSelrate5" />
                                    <input type="hidden" runat="server" id="TxtHidRebind5" />
                                    <input type="hidden" runat="server" id="hidpack6" />
                                    <input type="hidden" runat="server" id="hidPackage5_NoofStay" />
                                    <input type="hidden" runat="server" id="hidPackage5_NoofStay_Count" />
                                    <input type="hidden" runat="server" id="txtHidstay5" />
                                </div>
                            </div>
                            <div class="row" id="TR_Package7">
                                <div class="col-sm-6">
                                    <asp:TextBox ID="TxtPackage6" runat="server" onDrop="blur();return false;" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-2">
                                    <asp:DropDownList ID="DdlPackageRat6" runat="server" EnableViewState="true" CssClass="form-select small" />
                                </div>
                                <div class="col-sm-1">
                                    <asp:DropDownList ID="txtPackage6_Count" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-2">
                                    <asp:TextBox runat="server" ID="lblPackage6_SubTotal" Text="" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-1">
                                    <asp:LinkButton CssClass="btn-link small" ID="LinkButton6" runat="server" OnClientClick="showpre('TR_Package8'); return false;" Text="Add"></asp:LinkButton>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender28" runat="server" TargetControlID="TxtPackage6" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="form-control small" />
                                    <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender14" BehaviorID="PackageBehavior7" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage6" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                    <input type="hidden" runat="server" id="TxtSelrate6" />
                                    <input type="hidden" runat="server" id="TxtHidRebind6" />
                                    <input type="hidden" runat="server" id="hidpack7" />
                                    <input type="hidden" runat="server" id="hidPackage6_NoofStay" />
                                    <input type="hidden" runat="server" id="hidPackage6_NoofStay_Count" />
                                    <input type="hidden" runat="server" id="txtHidstay6" />
                                </div>
                            </div>
                            <div class="row" id="TR_Package8">
                                <div class="col-sm-6">
                                    <asp:TextBox ID="TxtPackage7" runat="server" onDrop="blur();return false;" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-2">
                                    <asp:DropDownList ID="DdlPackageRat7" runat="server" EnableViewState="true" CssClass="form-select small" />
                                </div>
                                <div class="col-sm-1">
                                    <asp:DropDownList ID="txtPackage7_Count" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-2">
                                    <asp:TextBox runat="server" ID="lblPackage7_SubTotal" Text="" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-1">
                                    <asp:LinkButton CssClass="btn-link small" ID="LinkButton7" runat="server" OnClientClick="showpre('TR_Package9'); return false;" Text="Add"></asp:LinkButton>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender29" runat="server" TargetControlID="TxtPackage7" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="form-control small" />
                                    <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender15" BehaviorID="PackageBehavior8" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage7" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                    <input type="hidden" runat="server" id="TxtSelrate7" />
                                    <input type="hidden" runat="server" id="TxtHidRebind7" />
                                    <input type="hidden" runat="server" id="hidpack8" />
                                    <input type="hidden" runat="server" id="hidPackage7_NoofStay" />
                                    <input type="hidden" runat="server" id="hidPackage7_NoofStay_Count" />
                                    <input type="hidden" runat="server" id="txtHidstay7" />
                                </div>
                            </div>
                            <div class="row" id="TR_Package9">
                                <div class="col-sm-6">
                                    <asp:TextBox ID="TxtPackage8" runat="server" onDrop="blur();return false;" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-2">
                                    <asp:DropDownList ID="DdlPackageRat8" runat="server" EnableViewState="true" CssClass="form-select small" />
                                </div>
                                <div class="col-sm-1">
                                    <asp:DropDownList ID="txtPackage8_Count" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-2">
                                    <asp:TextBox runat="server" ID="lblPackage8_SubTotal" Text="" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-1">
                                    <asp:LinkButton CssClass="btn-link small" ID="LinkButton8" runat="server" OnClientClick="showpre('TR_Package10'); return false;" Text="Add"></asp:LinkButton>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender30" runat="server" TargetControlID="TxtPackage8" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="form-control small" />
                                    <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender16" BehaviorID="PackageBehavior9" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage8" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                    <input type="hidden" runat="server" id="TxtSelrate8" />
                                    <input type="hidden" runat="server" id="TxtHidRebind8" />
                                    <input type="hidden" runat="server" id="hidpack9" />
                                    <input type="hidden" runat="server" id="hidPackage8_NoofStay" />
                                    <input type="hidden" runat="server" id="hidPackage8_NoofStay_Count" />
                                    <input type="hidden" runat="server" id="txtHidstay8" />
                                </div>
                            </div>
                            <div class="row" id="TR_Package10">
                                <div class="col-sm-6">
                                    <asp:TextBox ID="TxtPackage9" runat="server" onDrop="blur();return false;" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-2">
                                    <asp:DropDownList ID="DdlPackageRat9" runat="server" EnableViewState="true" CssClass="form-select small" />
                                </div>
                                <div class="col-sm-1">
                                    <asp:DropDownList ID="txtPackage9_Count" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-2">
                                    <asp:TextBox runat="server" ID="lblPackage9_SubTotal" Text="" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-1">
                                    <%--<asp:LinkButton CssClass="btn-link small" ID="LinkButton9" runat="server" OnClientClick="showpre('TR_Package11'); return false;" Text="Add"></asp:LinkButton>--%>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender31" runat="server" TargetControlID="TxtPackage9" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="form-control small" />
                                    <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender17" BehaviorID="PackageBehavior10" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage9" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                    <input type="hidden" runat="server" id="TxtSelrate9" />
                                    <input type="hidden" runat="server" id="TxtHidRebind9" />
                                    <input type="hidden" runat="server" id="hidpack10" />
                                    <input type="hidden" runat="server" id="hidPackage9_NoofStay" />
                                    <input type="hidden" runat="server" id="hidPackage9_NoofStay_Count" />
                                    <input type="hidden" runat="server" id="txtHidstay9" />
                                </div>
                            </div>
                            <div class="row" id="TR_UploadAppFile" style="display: none; width: 100%;" runat="server">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="lblCommteApp" runat="server">Upload Commite Approved File<sup style="color:red;">*</sup></asp:Label>
                                </div>
                                <div class="col-sm-9">
                                    <div class="input-group-row">
                                        <asp:FileUpload ID="FileCommte" runat="server" CssClass="form-control small" />
                                        <asp:Label CssClass="form-label small" ID="lbl_FileCommte" runat="server"></asp:Label>
                                        <asp:LinkButton CssClass="btn-link small" ID="lnkCommteAppFile" runat="server" OnClick="lnkCommteAppFile_Click"></asp:LinkButton>
                                        <asp:HiddenField ID="hidUploadAppFile" runat="server" Value="0" />
                                        <asp:HiddenField ID="hidUploadAppFileVAL" runat="server" Value="0" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label112" runat="server">High Risk Consent Remarks</label>
                                <textarea id="txtcasheet" runat="server" rows="2" cols="4" class="form-control small"></textarea>
                            </div>
                            <div class="col-sm-3">
                                <label class="form-label small" id="Label113" runat="server">Counseling Doctor Remarks</label>
                                <textarea id="txtCounselingRemarks" runat="server" rows="2" cols="4" maxlength="500" class="form-control small"></textarea>
                            </div>
                           
                            <div class="col-sm-3 mt-auto" style="display:none;">
                                <asp:Button ID="btnRelRefAdd" runat="server" Text="Add" CssClass="btn btn-primary btn-sm" Width="100px" OnClientClick="return validateRelatedRenNo();" OnClick="btnRelRefAdd_Click" />
                            </div>
                             <div class="col-sm-3">
                                <label class="form-label small" id="Label114" runat="server" style="display:none;">Earlier Related Preauth Ref. No.</label>
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtRelatedRefNo" runat="server" MaxLength="30" CssClass="form-control small" visible="false"></asp:TextBox>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btnRelRefAdd" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="GV_RelRefNo" runat="server" CssClass="custom-grid display" HeaderStyle-CssClass="Table-header" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                            CaptionAlign="Left" Visible="false" OnRowDeleting="GV_RelRefNo_RowDeleting" OnRowCommand="GV_RelRefNo_RowCommand" OnRowDataBound="GV_RelRefNo_RowDataBound">
                                            <Columns>
                                                <asp:BoundField DataField="REFNO" HeaderText="Ref. No." Visible="false"></asp:BoundField>
                                                <asp:BoundField DataField="REL_REFNO" HeaderText="Related Ref. No."></asp:BoundField>
                                                <asp:ButtonField CommandName="Delete" Text="Delete" HeaderText="Delete" ButtonType="Link" />
                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" HorizontalAlign="Left" />
                                            <AlternatingRowStyle BackColor="GhostWhite" />
                                        </asp:GridView>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btnRelRefAdd" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div class="row Table-header" id="trhispatientdetails" runat="server" visible="false">
                            <div class="col-sm-12">
                                HMIS Application Patient Details
                            </div>
                        </div>
                        <div class="row" id="trhispatientdetailsgrid" runat="server" visible="false">
                            <div class="col-sm-12">
                                <%-- <asp:UpdatePanel ID="updpnlhispatientdetails" runat="server" UpdateMode="Conditional">
<ContentTemplate>--%>
                                <asp:GridView ID="grid_hispatientdetails" runat="server" Width="100%" HeaderStyle-CssClass="headerContent" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    OnSelectedIndexChanged="grid_hispatientdetails_SelectedIndexChanged"
                                    CaptionAlign="Left">
                                    <Columns>
                                        <asp:BoundField DataField="serialno" HeaderText="S No."></asp:BoundField>
                                        <asp:BoundField DataField="lab_result" HeaderText="Lab Result"></asp:BoundField>
                                        <asp:BoundField DataField="radiology_result" HeaderText="Radiology Result"></asp:BoundField>
                                        <asp:BoundField DataField="investigation_result" HeaderText="Investigation Result"></asp:BoundField>
                                        <asp:BoundField DataField="other_uploads" HeaderText="Other Uploads"></asp:BoundField>
                                        <asp:BoundField DataField="comments" HeaderText="Comments"></asp:BoundField>
                                        <asp:BoundField DataField="submission_date" HeaderText="Submission Date"></asp:BoundField>
                                        <asp:BoundField DataField="doctor_name" HeaderText="Doctor Name"></asp:BoundField>
                                        <asp:BoundField DataField="department" HeaderText="Department"></asp:BoundField>
                                        <asp:BoundField DataField="institution_name" HeaderText="Institution Name"></asp:BoundField>
                                        <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
                                    </Columns>
                                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                                    <AlternatingRowStyle BackColor="GhostWhite" />
                                </asp:GridView>
                                <%--</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnRelRefAdd" />
</Triggers>
</asp:UpdatePanel>--%>
                                <asp:LinkButton CssClass="btn-link small" ID="linkhisfile" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="Hisfile"></asp:LinkButton>
                            </div>
                        </div>
                        <div class="row" id="trnmidetails" runat="server" visible="false">
                            <div class="col-sm-12">
                                HMIS Application Remarks
                            </div>
                        </div>
                        <div class="row" id="trgridtrnmidetails" runat="server" visible="false">
                            <div class="col-sm-12">
                                <%-- <asp:UpdatePanel ID="UpdatePanel6" runat="server" UpdateMode="Conditional">
<ContentTemplate>--%>
                                <asp:GridView ID="gredhisnmi" runat="server" Width="100%" HeaderStyle-CssClass="headerContent" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left">
                                    <Columns>
                                        <asp:BoundField DataField="remarks" HeaderText="Remarks"></asp:BoundField>
                                        <%--<asp:BoundField DataField="validation_severity" HeaderText="Validation Severity" ></asp:BoundField>
<asp:BoundField DataField="cancelletion_type" HeaderText="Cancelletion Type" ></asp:BoundField>--%>
                                        <asp:BoundField DataField="validation_Remarks" HeaderText="HMIS Remarks"></asp:BoundField>
                                        <asp:BoundField DataField="status" HeaderText="Status"></asp:BoundField>
                                        <asp:BoundField DataField="history_id" HeaderText="History Id"></asp:BoundField>
                                    </Columns>
                                    <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
                                    <AlternatingRowStyle BackColor="GhostWhite" />
                                </asp:GridView>
                                <%--</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnRelRefAdd" />
</Triggers>
</asp:UpdatePanel>--%>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-12" align="center">
                    <asp:UpdatePanel ID="UpdatePanel9" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Button ID="btnHospitalDetails" runat="server" Text="Save Hospital Details" CssClass="btn btn-primary btn-sm" OnClick="btnHospitalDetails_Click" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnHospitalDetails" />
                        </Triggers>
                    </asp:UpdatePanel>
                    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender10" runat="server" TargetControlID="UpdatePanel9">
                        <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
    <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
                    </ajaxToolkit:UpdatePanelAnimationExtender>
                </div>
            </div>
        </div>
        <div id="searchtab5" runat="server" class="tab-pane fade" clientidmode="Static" role="tabpanel" aria-labelledby="anh_searchtab5">
            <div id="accordion15">
                <div class="card" runat="server" id="divProcedures">
                    <div class="Table-header">
                        <a data-bs-toggle="collapse" href="#collapse15"><i class="fas fa-procedures me-2"></i>Procedure Codes</a>
                    </div>
                    <div id="collapse15" class="collapse show" data-bs-parent="#accordion15">
                        <div class="card-body">
                            <asp:UpdatePanel ID="UpdatePanel8" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                   
                                    <!-- Header Row (Labels) -->
                                    <div class="row mb-1 fw-bold">
                                        <div class="col-sm-3">
                                            <label class="form-label small" id="Label102" runat="server"><b><i class="fas fa-tag me-2"></i>Treatment Type</b></label>
                                        </div>
                                        <div class="col-sm-2">
                                            <asp:Label CssClass="form-label small" runat="server" ID="Label1"><b><i class="fas fa-stethoscope me-2"></i>Speciality</b></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label CssClass="form-label small" runat="server"><b><i class="fas fa-box me-2"></i>Package</b></asp:Label>
                                        </div>
                                        <div class="col-sm-4">
                                            <asp:Label CssClass="form-label small" runat="server" ID="Label103"><b><i class="fas fa-notes-medical me-2"></i>Procedure</b></asp:Label>
                                        </div>
                                    </div>




                                    <!-- Input Row -->
                                    <div class="row mb-3">
                                        <div class="col-sm-3">
                                            <asp:Label ID="lblTreatmentType" runat="server" CssClass="form-control small"></asp:Label>

                                        </div>
                                        <div class="col-sm-2">
                                            <asp:DropDownList ID="ddlpkgSpeciality" runat="server" AutoPostBack="true"
                                                CssClass="form-select small searchable-dropdown"
                                                AppendDataBoundItems="true"
                                                OnSelectedIndexChanged="ddlpkgSpeciality_SelectedIndexChanged">
                                                <asp:ListItem Text="" Value=""></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>

                                        <div class="col-sm-3">
                                            <asp:DropDownList ID="ddlPackage" runat="server" AutoPostBack="true"
                                                CssClass="form-select small searchable-dropdown"
                                                AppendDataBoundItems="true"
                                                OnSelectedIndexChanged="ddlPackage_SelectedIndexChanged">
                                                <asp:ListItem Text="" Value=""></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>

                                        <div class="col-sm-4">
                                            <asp:DropDownList ID="ddlprocedureCodes" runat="server" AutoPostBack="true"
                                                CssClass="form-select small searchable-dropdown"
                                                AppendDataBoundItems="true"
                                                OnSelectedIndexChanged="ddlprocedureCodes_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-3">
                                            <asp:Label CssClass="form-label small" runat="server">
        <b><i class="fa fa-inr"></i> Procedure Cost</b>
                                            </asp:Label>
                                        </div>

                                        <div class="col-sm-2">
                                            <asp:Label CssClass="form-label small" runat="server"><b><i class="fas fa-clock me-2"></i>LOS</b></asp:Label>
                                        </div>
                                        <div class="col-sm-3" runat="server" id="divstratificationcat" visible="false">
                                       
    <label class="form-label small"><b><i class="fas fas fa-project-diagram me-2"></i>Stratification Category</b></label>

                                        </div>
                                    </div>
                                    <div class="row mb-3">
                                        <div class="col-sm-3">
                                            <asp:DropDownList ID="DdlPackageRate" runat="server"
                                                CssClass="form-select small">
                                            </asp:DropDownList>
                                        </div>

                                        <div class="col-sm-2 d-flex align-items-center gap-4">
                                            <asp:DropDownList ID="txtPackage_Count" runat="server" Visible="false"
                                                CssClass="form-select form-select-sm">
                                                <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                            </asp:DropDownList>

                                            <asp:TextBox runat="server"
                                                ID="txtlos"
                                                CssClass="form-control form-control-sm text-center"
                                                Style="width: 75%;"
                                                onkeypress="return isNumberKey_new(event)" OnTextChanged="txtlos_TextChanged" AutoPostBack="true" />


                                            <asp:Label CssClass="form-label small mb-0" runat="server" ID="lbllos"></asp:Label>
                                        </div>

                                       <div class="col-sm-3" runat="server" id="divddlstratificationcat" visible="false">
    <asp:DropDownList 
    ID="ddlstratificationcat" 
    runat="server" 
    AutoPostBack="true" 
    EnableViewState="true"
    AppendDataBoundItems="true"
    OnSelectedIndexChanged="ddlstratificationcat_SelectedIndexChanged"
    CssClass="form-select small">
</asp:DropDownList>

 </div>
                                    </div>

                                    <!-- Hidden Sub Total outside grid -->
                                    <asp:TextBox ID="lblPackage_SubTotal" runat="server" CssClass="form-control d-none"></asp:TextBox>



                                </ContentTemplate>
                                <Triggers>

                                    <asp:AsyncPostBackTrigger ControlID="ddlprocedureCodes" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPackage" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlpkgSpeciality" />
                                </Triggers>

                            </asp:UpdatePanel>

                            <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel8">
                                <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
    <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
                            </ajaxToolkit:UpdatePanelAnimationExtender>
                            <asp:UpdatePanel ID="UpdatePanel13" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="pnlStratificationSection" runat="server" Visible="false">
                                        <div class="row">
                                            <div class="col-sm-3">
                                                <label class="form-label small"><b><i class="fas fa-layer-group me-2"></i>Stratification Code</b></label>
                                            </div>
                                            <div class="col-sm-2">
                                                <label class="form-label small"><b><i class="fas fa-percentage me-2"></i>Stratification Rate</b></label>
                                            </div>
                                            <div class="col-sm-3" runat="server" id="subStratificationlbl" style="display: none;">
                                                <label class="form-label small"><b>Sub-Stratification Code</b></label>
                                            </div>
                                            <div class="col-sm-3" runat="server" id="subStratificationRateLbl" style="display: none;">
                                                <label class="form-label small"><b>Sub-Stratification Rate</b></label>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-3">
                                                <asp:DropDownList ID="ddlStratification"
                                                    OnSelectedIndexChanged="ddlStratification_SelectedIndexChanged"
                                                    AutoPostBack="true"
                                                    runat="server"
                                                    EnableViewState="true"
                                                    AppendDataBoundItems="true"
                                                    CssClass="form-select small searchable-dropdown">
                                                    <asp:ListItem Text="" Value=""></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-sm-2">
                                                <asp:TextBox runat="server" ID="txtStratificationAmt" CssClass="form-control small" Enabled="false"></asp:TextBox>
                                            </div>
                                            <div class="col-sm-3" runat="server" id="SubStratificationVal" style="display: none;">
                                                <asp:DropDownList ID="ddlSubStratification"
                                                    runat="server" AutoPostBack="true"
                                                    EnableViewState="true"
                                                    CssClass="form-select small searchable-dropdown"
                                                    AppendDataBoundItems="true"
                                                    OnSelectedIndexChanged="ddlSubStratification_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-sm-3" runat="server" id="SubStratificationAmtVal" style="display: none;">
                                                <asp:TextBox runat="server" ID="txtSubStratificationAmt" CssClass="form-control small" Enabled="false"></asp:TextBox>
                                            </div>
                                        </div>
                                    </asp:Panel>

                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="BtnOthers" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlStratification" EventName="SelectedIndexChanged" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlprocedureCodes" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPackage" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlpkgSpeciality" />
                                </Triggers>
                            </asp:UpdatePanel>
                            <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender3" runat="server" TargetControlID="UpdatePanel13">
                                <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
    <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
                            </ajaxToolkit:UpdatePanelAnimationExtender>

                            <asp:UpdatePanel ID="UpdatePanel15" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="pnlImplants" runat="server" Visible="false">
                                        <div class="row">
                                            <div class="col-sm-3">
                                                <asp:Label class="form-label small" runat="server"><b><i class="fas fa-cog me-2"></i>Implants Code</b></asp:Label>
                                            </div>
                                            <div class="col-sm-2">
                                                <label class="form-label small"><b>Multiplier</b></label>
                                            </div>
                                            <div class="col-sm-3">
                                                <label class="form-label small"><b>Amount</b></label>
                                            </div>
                                            <div class="col-sm-3">
                                                <label class="form-label small"><b>Total</b></label>
                                            </div>
                                        </div>

                                        <div class="row align-items-center">
                                            <!-- Dropdown -->
                                            <div class="col-sm-3">
                                                <asp:DropDownList ID="ddlImpants"
                                                    OnSelectedIndexChanged="ddlImpants_SelectedIndexChanged"
                                                    AutoPostBack="true" runat="server" EnableViewState="true"
                                                    CssClass="form-select small searchable-dropdown">
                                                </asp:DropDownList>
                                            </div>
                                            <!-- Multiplier -->
                                            <div class="col-sm-2 d-flex align-items-center">
                                                <asp:TextBox runat="server" ID="txtMultiplier"
                                                    CssClass="form-control small me-2"
                                                    Style="width: 120px;"
                                                    OnTextChanged="txtMultiplier_TextChanged"
                                                    onkeypress="return isNumberKey_new(event)"
                                                    AutoPostBack="true"
                                                    placeholder="Enter Multiplier"></asp:TextBox>
                                                <asp:Label CssClass="form-label small mb-0" runat="server" ID="lblMultiplier"><b>0</b></asp:Label>
                                            </div>

                                            <!-- Amount -->
                                            <div class="col-sm-3">
                                                <div class="input-wrapper text-end">
                                                    <span class="currency">₹</span>
                                                    <asp:TextBox runat="server" ID="txtImpantsAMt"
                                                        CssClass="form-control small"
                                                        Enabled="false"
                                                        placeholder="Amount"></asp:TextBox>
                                                </div>
                                            </div>

                                            <!-- Total (disabled) -->
                                            <div class="col-sm-3">
                                                <div class="input-wrapper text-end">
                                                    <span class="currency">₹</span>
                                                    <asp:TextBox runat="server" ID="txtImplantTotal"
                                                        CssClass="form-control small"
                                                        Enabled="false"
                                                        placeholder="Total Amount"></asp:TextBox>
                                                </div>
                                            </div>

                                            <!-- Add button -->
                                            <div class="col-sm-1 d-flex align-items-center">
                                                <asp:ImageButton ID="imgImpantsAdd_Click" OnClick="imgImpantsAdd_Click"
                                                    ImageUrl="../NewUI_V4/img/add.png"
                                                    Style="width: 20px; height: 20px;"
                                                    CssClass="icon-button" />
                                            </div>
                                        </div>

                                    </asp:Panel>

                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="BtnOthers" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlImpants" EventName="SelectedIndexChanged" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlprocedureCodes" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlPackage" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlpkgSpeciality" />
                                </Triggers>
                            </asp:UpdatePanel>

                              <asp:UpdatePanel ID="UpdatePanel18" runat="server" UpdateMode="Conditional">
      <ContentTemplate>

                          <div id="accordion16">
                    <div class="card" runat="server" id="divTreatDoctor">
                        <div class="Table-header">
                            <a data-bs-toggle="collapse" href="#collapse16"><i class="fas fa-user-md me-2"></i>Treating Doctor</a>
                        </div>
                        <div id="collapse16" class="collapse show" data-bs-parent="#accordion16">
                            <div class="card-body">
                                <div class="row" id="tr_doctordesc" runat="server">

                                    <div class="col-sm-2">
                                        <a>
                                            <label class="form-label small" id="Label104" runat="server"><b><i class="fas fa-user-md me-2"></i>Treating Doctor</b></label><sup style="color: red;">*</sup></a>
                                    </div>

                                    <div class="col-sm-3">
                                        <a>
                                            <label class="form-label small" id="Label105" runat="server"><b><i class="fas fa-id-card me-2"></i>Doctor Registration No.</b></label><sup style="color: red;">*</sup></a>
                                    </div>
                                    <div class="col-sm-3">
                                        <a>
                                            <label class="form-label small" id="Label106" runat="server"><b><i class="fas fa-graduation-cap me-2"></i>Doctor Specialization</b></label><sup style="color: red;">*</sup></a>
                                    </div>
                                    <div class="col-sm-3">
                                        <a>
                                            <label class="form-label small" id="Label107" runat="server"><b><i class="fas fa-phone me-2"></i>Doctor Phone No.</b></label></a>
                                    </div>
                                    <div class="col-sm-1"></div>
                                </div>
                                <asp:UpdatePanel ID="UpdatePanel11" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                      <div class="row" id="tr_doctor1" runat="server">

    <!-- Treating Doctor -->
    <div class="col-sm-2">
        <asp:DropDownList ID="DDlTreatingDoctor"
            AutoPostBack="true"
            runat="server"
            CssClass="form-select small"
            OnSelectedIndexChanged="DDlTreatingDoctor_SelectedIndexChanged"
            AppendDataBoundItems="true">
           
        </asp:DropDownList>
    </div>

    <!-- Registration Number -->
    <div class="col-sm-3">
        <input id="txtregno"
               type="text"
               disabled="disabled"
               runat="server"
               maxlength="20"
               class="form-control small"
               placeholder="Doctor Registration No." />
    </div>

    <!-- Doctor Designation -->
    <div class="col-sm-3">
        <input id="txtDocDesign"
               type="text"
               disabled="disabled"
               runat="server"
               class="form-control small"
               placeholder="Doctor Designation" />
    </div>

    <!-- Doctor Phone -->
    <div class="col-sm-3">
        <input id="txtdphone"
               type="text"
               disabled="disabled"
               runat="server"
               maxlength="10"
               class="form-control small"
               placeholder="Doctor Phone No." />
    </div>

    <!-- Add Doctor -->
    <div class="col-sm-1 text-center">
        <asp:LinkButton CssClass="btn btn-success btn-sm d-flex align-items-center justify-content-center gap-1"
                        ID="Lb1_Doctor"
                        runat="server"
                        OnClick="Lb1_Doctor_Click"
                        ToolTip="Click to add a new doctor">
            <!-- Icon always visible -->
            <i class="fas fa-user-md"></i>
            <!-- Text visible only on sm and above -->
            <span class="d-none d-sm-inline">Add</span>
        </asp:LinkButton>

        <!-- Hidden fields -->
        <input type="hidden" runat="server" id="TxtSelrate" />
        <input type="hidden" runat="server" id="TxtHidRebind" />
        <input type="hidden" runat="server" id="TxtHisMandatory" />
        <input type="hidden" runat="server" id="hidIsCommitApp" />
        <input type="hidden" runat="server" id="hidpack1" />
        <input type="hidden" runat="server" id="hidPackage_NoofStay" />
        <input type="hidden" runat="server" id="hidPackage_NoofStay_Count" />
        <input type="hidden" runat="server" id="txtHidstay" />
    </div>
</div>


                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender6" runat="server" TargetControlID="UpdatePanel11">
                                    <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
    <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
                                </ajaxToolkit:UpdatePanelAnimationExtender>
                                <!-- Doctor List Section -->
                                <div class="row" id="divDoctorList" runat="server">
                                    <div class="col-sm-12">
                                        <asp:UpdatePanel ID="UpdatePanelDoctor" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                             <asp:GridView ID="GridViewDoctorDetails" runat="server"
    AutoGenerateColumns="False"
    CssClass="custom-grid display"
    OnRowCommand="GridViewDoctorDetails_RowCommand" OnRowDataBound="GridViewDoctorDetails_RowDataBound"
    DataKeyNames="SpecialityId,IsDeletable">
    <Columns>
        <asp:BoundField DataField="DoctorName" HeaderText="Doctor Name" />
        <asp:BoundField DataField="DoctorRegNo" HeaderText="Doctor Reg No" />
        <asp:BoundField DataField="DoctorSpecialization" HeaderText="Specialization" />
        <asp:BoundField DataField="MobileNo" HeaderText="MobileNo" />
        <asp:BoundField DataField="SPECIALITYNAME" HeaderText="Speciality Name" />
        <asp:BoundField DataField="procedureCode" HeaderText="Procedure Code" />
        <asp:TemplateField HeaderText="Action">
            <ItemTemplate>
                <asp:ImageButton ID="btnDeleteDoctor" runat="server"
                    ImageUrl="../NewUI_V4/img/Delete.png"
                    CommandName="DeleteDoctorRow"
                    CommandArgument="<%# Container.DataItemIndex %>"
                    OnClientClick="return confirm('Are you sure you want to delete this doctor?');"
                    ToolTip="Delete Doctor" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>

                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender7" runat="server" TargetControlID="UpdatePanelDoctor">
                                            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
    <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
                                        </ajaxToolkit:UpdatePanelAnimationExtender>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>


                                     <div class="row justify-content-center">
    <div class="col-sm-3 d-flex flex-column gap-1">
        <asp:LinkButton ID="imgSubProc_new"
            runat="server"
            CssClass="btn btn-success btn-sm d-flex align-items-center justify-content-center gap-1"
            OnClick="imgSubProc_new_Click"
            ToolTip="Click to add procedure" Visible="false">
            <i class="fas fa-plus-circle"></i>
            <span class="d-none d-sm-inline">Add Procedure</span>
        </asp:LinkButton>

      <%--  <asp:LinkButton CssClass="btn btn-link small" ID="Lb1" runat="server" Visible="false"
            Text="Add New Proc" OnClick="Lb1_Click"></asp:LinkButton>--%>
        <asp:LinkButton CssClass="btn btn-link small" ID="lbAddproc" runat="server" Visible="false"
            Text="Add" OnClick="lbAddproc_Click"></asp:LinkButton>
        <asp:ImageButton ID="imgSubProc" runat="server" Visible="false"
            OnClick="imgSubProc_Click" ImageUrl="../NewUI_V4/img/add.png"
            Style="width: 20px; height: 20px;" CssClass="icon-button mx-auto" />
        <input type="hidden" runat="server" id="hdnPkgSelectionType" />
    </div>
</div>
           </ContentTemplate>
                                      <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="imgSubProc_new" />
                                
                            </Triggers>
                        </asp:UpdatePanel>
                        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender12" runat="server" TargetControlID="UpdatePanel18">
                            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
<OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
                        </ajaxToolkit:UpdatePanelAnimationExtender>

                            <asp:UpdatePanel ID="UpdatePanel14" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div class="border-top pt-2">
                                  <div class="card shadow-sm mb-3" style="width:98%;">
  <div class="card-body" >

    <div class="row g-0">
     
      <!-- Incentive -->
      <div class="col-sm-2 border-end px-2">
        <asp:Label class="form-label small fw-bold text-primary" ID="lblIncentive" runat="server">
          <i class="fas fa-gift me-1"></i> Incentive Percentage
        </asp:Label>
        <div class="input-wrapper text-end">
         
          <asp:TextBox ID="txtIncentivePercent" runat="server"
              CssClass="form-control small cleartext"
              MaxLength="5"
              onkeypress="return event.charCode >= 48 && event.charCode <= 57"
              Placeholder="Enter Incentive %" Enabled="false"/>
        </div>
      </div>

      <!-- Treatment Cost -->
      <div class="col-sm-2 border-end px-2" style="display:none;">
        <asp:Label class="form-label small fw-bold text-primary" ID="Label110" runat="server" style="display:none">
          <i class="fas fa-calculator me-1"></i> Treatment Cost <span class="text-danger">*</span>
        </asp:Label>
        <div class="input-wrapper" style="display:none">
          <span class="currency">₹</span>
          <asp:TextBox ID="txttotalcost" runat="server"
              CssClass="form-control small cleartext"
              Enabled="false"
              Placeholder="Auto-calculated Treatment Cost" />
        </div>
        <input id="txttcost" disabled="disabled" style="display:none"
            type="text" runat="server"
            maxlength="15" class="form-control small"
            placeholder="Treatment Cost" />
        <input id="txtTotalAppAmt" type="hidden" runat="server" />
        <input id="hidtcost" type="hidden" runat="server" class="form-control small" />
      </div>

      <!-- Total Package Cost -->
      <div class="col-sm-3 border-end px-2">
        <asp:Label class="form-label small fw-bold text-primary" ID="lbltotalPackage" runat="server">
          <i class="fas fa-coins me-1"></i> Total Procedure Cost
        </asp:Label>
        <div class="input-wrapper">
          <span class="currency">₹</span>
          <asp:TextBox ID="txtTotalPackage" runat="server"
              CssClass="form-control small cleartext"
              Enabled="false"
              Placeholder="Auto-calculated Total Package" />
        </div>
      </div>

      <!-- Cost in Words -->
      <div class="col-sm-6 px-2">
        <asp:Label class="form-label small fw-bold text-primary" ID="lblTotalinwrds" runat="server">
          <i class="fas fa-spell-check me-1"></i> Cost (In Words)
        </asp:Label>
        <asp:TextBox ID="Txttcostwords" runat="server"
            EnableViewState="true" MaxLength="200" ReadOnly="true"
            CssClass="form-control small"
            Placeholder="Total cost in words"></asp:TextBox>
        <input type="hidden" runat="server" id="HidCostWords" />
      </div>

    </div>
  </div>
</div>

                                        </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender5" runat="server" TargetControlID="UpdatePanel14">
                                <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
    <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
                            </ajaxToolkit:UpdatePanelAnimationExtender>

                            <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender4" runat="server" TargetControlID="UpdatePanel15">
                                <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
    <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
                            </ajaxToolkit:UpdatePanelAnimationExtender>

                            <div class="row" style="display: none">
                                <div class="col-sm-1">
                                    <asp:Label CssClass="form-label small" runat="server" ID="LblPackageH1" Visible="false"> Treatment/Procedure Code & Package 1</asp:Label>
                                    <asp:TextBox ID="TxtPackage" runat="server" onDrop="blur();return false;" CssClass="form-control small"></asp:TextBox>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtPackage" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="form-control small" />
                                    <%--<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="PackagerateAuto.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>--%>
                                    <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemaster.asmx" OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true" EnableCaching="false"></ajaxToolkit:AutoCompleteExtender>
                                </div>
                            </div>

                            <div class="row" id="divPackageList" runat="server">
                                <div class="col-sm-12">
                                    <asp:UpdatePanel ID="UpdatePanelGrid" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                           <asp:GridView ID="GridViewPackageDetails" runat="server" 
    AutoGenerateColumns="False" 
    DataKeyNames="SpecialityID,PackageCode,ProcedureCode,StratificationCode,NoOfDays,IsDeletable,SubStratificationDesc"
    CssClass="table table-bordered table-striped"
    OnRowDataBound="GridViewPackageDetails_RowDataBound" OnRowCommand="GridViewPackageDetails_RowCommand" ShowFooter="true">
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
    ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" Visible="true"/>

       <asp:TemplateField HeaderText="Action">
    <ItemTemplate>
       <asp:ImageButton ID="btnDeletePackage" runat="server"
    ImageUrl="../NewUI_V4/img/Delete.png"
    CommandName="DeletePackageRow"
    CommandArgument="<%# Container.DataItemIndex %>"
    OnClientClick="return confirm('Are you sure you want to delete this package item?');"
    ToolTip="Delete Package" />
    </ItemTemplate>
</asp:TemplateField>
    </Columns>
</asp:GridView>

                                            <asp:Label ID="lblAmountInWords" runat="server" CssClass="amount-card" />

                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender11" runat="server" TargetControlID="UpdatePanelGrid">
                                        <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
    <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
                                    </ajaxToolkit:UpdatePanelAnimationExtender>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-12" align="center">
                        <asp:UpdatePanel ID="UpdatePanel12" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:Button ID="btnPackageSave" runat="server" Text="Save Procedure Details" CssClass="btn btn-primary btn-sm" OnClick="btnPackageSave_Click" />
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="btnPackageSave" />
                                <asp:AsyncPostBackTrigger ControlID="ddlprocedureCodes" />
                                <asp:AsyncPostBackTrigger ControlID="ddlPackage" />
                                <asp:AsyncPostBackTrigger ControlID="ddlpkgSpeciality" />
                            </Triggers>
                        </asp:UpdatePanel>
                        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender8" runat="server" TargetControlID="UpdatePanel12">
                            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
    <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
                        </ajaxToolkit:UpdatePanelAnimationExtender>
                    </div>
                </div>
            </div>
            <div>
                <asp:UpdatePanel ID="Upl_Modals" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <!-- Your Implants Modal -->
                        <div class="modal fade" id="implantsModal" tabindex="-1" aria-labelledby="implantsModalLabel" aria-hidden="true">
                            <div class="modal-dialog modal-dialog-centered">
                                <div class="modal-content">
                                    <div class="modal-header">

                                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                    </div>
                                    <div class="modal-body">
                                        <div class="mb-3">
                                            <label for="ddlOtherOptions" class="form-label fw-bold">Choose an Option:</label>
                                            <asp:DropDownList ID="ddlOtherOptions" runat="server" EnableViewState="true" CssClass="form-select small">
                                            </asp:DropDownList>
                                        </div>
                                        <asp:Button ID="BtnOthers" runat="server" Text="Proceed"
                                            CssClass="btn btn-primary w-100 py-2"
                                            OnClientClick="$('#implantsModal').modal('hide');"
                                            OnClick="BtnOthers_Click" />
                                        <input type="hidden" id="hdnOtherOption" runat="server" />
                                    </div>
                                </div>
                            </div>
                        </div>



                    </ContentTemplate>
                </asp:UpdatePanel>

            </div>


            <div id="Div2" runat="server" class="tab-pane fade">
                <%--555--%>
                <div class="card" runat="server" id="div3">
                    <div class="Table-header">
                        <a data-bs-toggle="collapse" href="#collapse12">Documents</a>
                    </div>
                    <div id="collapse12" class="collapse show" data-bs-parent="#accordion12">
                        <div class="card-body">



                            <%--<asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>

<asp:Label ID="lblStatus" runat="server" ForeColor="Red" />
                            --%>



                            <asp:Image ID="Image1" runat="server" ImageUrl="../imagesNew/ajax2.gif" Style="display: none;" />

                            <asp:UpdatePanel ID="UpdatePanel16" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div class="container-fluid mt-4">
                                        <asp:PlaceHolder ID="PlaceHolder1" runat="server" />
                                        <asp:Button ID="Button2" runat="server" OnClick="btnRefreshUploads_Click" Style="display: none;" ClientIDMode="Static" />
                                        <div class="text-end mt-4">
                                            <asp:Button ID="Button3" runat="server" Text="+" CssClass="btn btn-success btn-sm" OnClick="btnAddMore_Click" />
                                        </div>

                                        <div class="text-end mt-4" style="display: none;">
                                            <asp:Button ID="Button4" runat="server" Text="Upload Files" CssClass="btn btn-primary" OnClick="BtnSaveYes1_Click" />
                                        </div>
                                    </div>
                                </ContentTemplate>
                                <%--                            <Triggers>
        <asp:PostBackTrigger ControlID="btnRefreshUploads" />
    </Triggers>  --%>
                            </asp:UpdatePanel>
                            <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="updFileUpload">
                                <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
     <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
                            </ajaxToolkit:UpdatePanelAnimationExtender>




                            <div class="row" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <label class="form-label small" id="Label127" runat="server"><b>Upload Files/Reports/ID /Scanned details</b></label>
                                            <asp:Label CssClass="form-label small" ID="Label128" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-6">
                                            <label class="form-label small" id="Label129" runat="server"><b>Remarks</b></label>
                                        </div>
                                    </div>


                                    <div class="row">
                                        <div class="col-sm-1">1.</div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control small" />
                                                <asp:Label CssClass="form-label small" ID="Label130" runat="server"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton9" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File1"></asp:LinkButton></>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox1" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">2.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload2" runat="server" CssClass="form-control small" />
                                                <asp:Label CssClass="form-label small" ID="Label131" runat="server"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton10" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File2"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox3" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">3.&nbsp;</div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload3" runat="server" CssClass="form-control small" />
                                                <asp:Label CssClass="form-label small" ID="Label132" runat="server"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton11" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File3"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox4" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">4.&nbsp;</div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload4" runat="server" CssClass="form-control small" />
                                                <asp:Label CssClass="form-label small" ID="Label133" runat="server"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton12" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File4"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox5" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">5.</div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload5" runat="server" CssClass="form-control small" />
                                                <asp:Label CssClass="form-label small" ID="Label134" runat="server"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton13" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File5"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox6" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6 form-label small">
                                            <b>Medical Information ( 
     <asp:Label ID="Label135" runat="server" CssClass="form-label small"></asp:Label>
                                                )</b>
                                        </div>
                                        <div class="col-sm-6 form-label small"><b>Remarks</b></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">6.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload6" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label136" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton14" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File6"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox7" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">7.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload7" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label137" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton15" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File7"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox8" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">8.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload8" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label138" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton16" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File8"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox9" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">9.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload9" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label139" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton17" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File9"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox10" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">10.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload10" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label140" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton18" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File10"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox11" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6 form-label small">
                                            <b>Bill Information ( 
     <asp:Label ID="Label141" runat="server" CssClass="form-label small"></asp:Label>
                                                )</b>
                                        </div>
                                        <div class="col-sm-6 form-label small"><b>Remarks</b></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">11.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload11" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label142" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton19" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File11"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox12" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">12.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload12" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label143" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton20" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File12"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox13" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">13.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload13" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label144" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton21" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File13"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox14" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">14.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload14" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label145" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton22" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File14"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox15" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">15.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload15" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label146" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton23" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File15"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox16" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6 form-label small">
                                            <b>Other Information ( 
     <asp:Label ID="Label147" runat="server" CssClass="form-label small"></asp:Label>
                                                )</b>
                                        </div>
                                        <div class="col-sm-6 form-label small"><b>Remarks</b></div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">16.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload16" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label148" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton24" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File16"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox17" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">17.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload17" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label149" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton25" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File17"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox18" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">18.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload18" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label150" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton26" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File18"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox19" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">19.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload19" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label151" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton27" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File19"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox20" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-1">20.&nbsp; </div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload20" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label152" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton28" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File20"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="TextBox21" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6 form-label small">
                                            <b>Video Files ( 
     <asp:Label ID="Label153" runat="server" CssClass="form-label small"></asp:Label>)</b>
                                        </div>
                                        <div class="col-sm-6 form-label small"><b>Remarks</b></div>
                                    </div>
                                    <div class="row" id="Div41" runat="server">
                                        <div class="col-sm-1">1.</div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload21" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label154" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton29" runat="server" Visible="false"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <input id="Text1" runat="server" type="text" maxlength="150" class="form-control small" />
                                        </div>
                                    </div>
                                    <div class="row" id="Div6" runat="server">
                                        <div class="col-sm-1">2.</div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload22" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label155" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton30" runat="server" Visible="false"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <input id="Text2" runat="server" type="text" maxlength="150" class="form-control small" />
                                        </div>
                                    </div>
                                    <div class="row" id="Div7" runat="server">
                                        <div class="col-sm-1">3.</div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload23" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label156" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton31" runat="server" Visible="false"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <input id="Text3" runat="server" type="text" maxlength="150" class="form-control small" />
                                        </div>
                                    </div>
                                    <div class="row" id="Div8" runat="server">
                                        <div class="col-sm-1">4.</div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload24" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label157" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton32" runat="server" Visible="false"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <input id="Text4" runat="server" type="text" maxlength="150" class="form-control small" />
                                        </div>
                                    </div>
                                    <div class="row" id="Div9" runat="server">
                                        <div class="col-sm-1">5.</div>
                                        <div class="col-sm-5">
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileUpload25" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="Label158" runat="server" CssClass="form-label small"></asp:Label>
                                                <asp:LinkButton CssClass="btn-link small" ID="LinkButton33" runat="server" Visible="false"></asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <input id="Text5" runat="server" type="text" maxlength="150" class="form-control small" />
                                        </div>
                                    </div>

                                </div>

                            </div>

                        </div>
                    </div>
                </div>
                <%--<div class="container-fluid">--%>
                <div id="accordion113">
                    <asp:UpdatePanel ID="UpdatePanel17" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <%--                            <div class="card">
                                <div id="collapse13" class="collapse show" data-bs-parent="#accordion13">
                                    <div class="card-body">--%>
                            <div class="row" runat="server" id="div10">
                                <div class="col-sm-12" align="center">
                                    <asp:Button ID="Button5" runat="server" Text="Submit !!" CssClass="btn btn-primary btn-sm" OnClientClick="return Confirmation('confirm');" OnClick="BtnSaveYes_Click" />
                                    <asp:Button ID="Button6" type="reset" Text="Reset" CssClass="btn btn-secondary btn-sm" runat="server" Style="display: none;" />
                                </div>
                            </div>
                            <%--                                    </div>
                                </div>
                            </div>--%>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="BtnSubmit" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
                <%-- </div>--%>
            </div>
            <div id="Div11" runat="server" class="container-fluid tab-pane fade">
                666
            </div>
            <div id="Div12" runat="server" class="container-fluid tab-pane fade">
                777
            </div>
            <div id="searchtab9" runat="server" class="container-fluid tab-pane fade">
                888
            </div>
        </div>
        <div id="searchtab6" runat="server" class="tab-pane fade" clientidmode="Static" role="tabpanel" aria-labelledby="anh_searchtab6">
            <div class="card" runat="server" id="divDocuments">
                <div class="Table-header">
                    <a data-bs-toggle="collapse" href="#collapse112">Documents</a>
                </div>
                <div id="collapse112" class="collapse show" data-bs-parent="#accordion12">
                    <div class="card-body">



                        <%--<asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>

<asp:Label ID="lblStatus" runat="server" ForeColor="Red" />
                        --%>



                        <asp:Image ID="spinner" runat="server" ImageUrl="../imagesNew/ajax2.gif" Style="display: none;" />

                        <asp:UpdatePanel ID="updFileUpload" runat="server" ChildrenAsTriggers="true" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="container-fluid mt-4">
                                    <asp:PlaceHolder ID="phUploads" runat="server" />
                                    <asp:Button ID="btnRefreshUploads" runat="server" OnClick="btnRefreshUploads_Click" Style="display: none;" ClientIDMode="Static" />
                                    <div class="text-end mt-4">
                                        <asp:Button ID="btnAddMore" runat="server" Text="+" CssClass="btn btn-success btn-sm" OnClick="btnAddMore_Click" />
                                    </div>

                                    <div class="text-end mt-4" style="display: none;">
                                        <asp:Button ID="Button1" runat="server" Text="Upload Files" CssClass="btn btn-primary" OnClick="BtnSaveYes1_Click" />
                                    </div>
                                </div>
                            </ContentTemplate>
                            <%--                            <Triggers>
        <asp:PostBackTrigger ControlID="btnRefreshUploads" />
    </Triggers>  --%>
                        </asp:UpdatePanel>
                        <ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_eKyc" runat="server" TargetControlID="updFileUpload">
                            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
     <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
                        </ajaxToolkit:UpdatePanelAnimationExtender>




                        <div class="row" runat="server" visible="false">
                            <div class="col-sm-12">
                                <div class="row">
                                    <div class="col-sm-6">
                                        <label class="form-label small" id="Label115" runat="server"><b>Upload Files/Reports/ID /Scanned details</b></label>
                                        <asp:Label CssClass="form-label small" ID="lblupl_1" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-6">
                                        <label class="form-label small" id="Label116" runat="server"><b>Remarks</b></label>
                                    </div>
                                </div>


                                <div class="row">
                                    <div class="col-sm-1">1.</div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File1" runat="server" CssClass="form-control small" />
                                            <asp:Label CssClass="form-label small" ID="lbl_File1" runat="server"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile1" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File1"></asp:LinkButton></>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark1" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">2.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File2" runat="server" CssClass="form-control small" />
                                            <asp:Label CssClass="form-label small" ID="lbl_File2" runat="server"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile2" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File2"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark2" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">3.&nbsp;</div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File3" runat="server" CssClass="form-control small" />
                                            <asp:Label CssClass="form-label small" ID="lbl_File3" runat="server"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile3" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File3"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark3" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">4.&nbsp;</div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File4" runat="server" CssClass="form-control small" />
                                            <asp:Label CssClass="form-label small" ID="lbl_File4" runat="server"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile4" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File4"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark4" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">5.</div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File5" runat="server" CssClass="form-control small" />
                                            <asp:Label CssClass="form-label small" ID="lbl_File5" runat="server"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile5" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File5"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark5" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6 form-label small">
                                        <b>Medical Information ( 
     <asp:Label ID="lblupl_2" runat="server" CssClass="form-label small"></asp:Label>
                                            )</b>
                                    </div>
                                    <div class="col-sm-6 form-label small"><b>Remarks</b></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">6.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File6" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_File6" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile6" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File6"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark6" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">7.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File7" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_File7" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile7" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File7"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark7" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">8.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File8" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_File8" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile8" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File8"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark8" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">9.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File9" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_File9" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile9" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File9"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark9" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">10.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File10" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_File10" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile10" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File10"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark10" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6 form-label small">
                                        <b>Bill Information ( 
     <asp:Label ID="lblupl_3" runat="server" CssClass="form-label small"></asp:Label>
                                            )</b>
                                    </div>
                                    <div class="col-sm-6 form-label small"><b>Remarks</b></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">11.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File11" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_File11" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile11" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File11"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark11" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">12.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File12" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_File12" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile12" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File12"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark12" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">13.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File13" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_File13" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile13" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File13"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark13" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">14.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File14" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_File14" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile14" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File14"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark14" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">15.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File15" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_File15" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile15" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File15"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark15" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6 form-label small">
                                        <b>Other Information ( 
     <asp:Label ID="lblupl_4" runat="server" CssClass="form-label small"></asp:Label>
                                            )</b>
                                    </div>
                                    <div class="col-sm-6 form-label small"><b>Remarks</b></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">16.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File16" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_File16" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile16" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File16"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark16" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">17.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File17" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_File17" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile17" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File17"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark17" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">18.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File18" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_File18" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile18" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File18"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark18" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">19.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File19" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_File19" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile19" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File19"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark19" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-1">20.&nbsp; </div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="File20" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_File20" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lbFile20" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File20"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtremark20" runat="server" MaxLength="150" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6 form-label small">
                                        <b>Video Files ( 
     <asp:Label ID="lblvidupl_1" runat="server" CssClass="form-label small"></asp:Label>)</b>
                                    </div>
                                    <div class="col-sm-6 form-label small"><b>Remarks</b></div>
                                </div>
                                <div class="row" id="tr1" runat="server">
                                    <div class="col-sm-1">1.</div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="FileVideo1" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_FileVideo1" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lblFileVideo1" runat="server" Visible="false"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <input id="txtVideoRemarks1" runat="server" type="text" maxlength="150" class="form-control small" />
                                    </div>
                                </div>
                                <div class="row" id="tr2" runat="server">
                                    <div class="col-sm-1">2.</div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="FileVideo2" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_FileVideo2" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lblFileVideo2" runat="server" Visible="false"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <input id="txtVideoRemarks2" runat="server" type="text" maxlength="150" class="form-control small" />
                                    </div>
                                </div>
                                <div class="row" id="tr3" runat="server">
                                    <div class="col-sm-1">3.</div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="FileVideo3" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_FileVideo3" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lblFileVideo3" runat="server" Visible="false"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <input id="txtVideoRemarks3" runat="server" type="text" maxlength="150" class="form-control small" />
                                    </div>
                                </div>
                                <div class="row" id="tr4" runat="server">
                                    <div class="col-sm-1">4.</div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="FileVideo4" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_FileVideo4" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lblFileVideo4" runat="server" Visible="false"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <input id="txtVideoRemarks4" runat="server" type="text" maxlength="150" class="form-control small" />
                                    </div>
                                </div>
                                <div class="row" id="tr5" runat="server">
                                    <div class="col-sm-1">5.</div>
                                    <div class="col-sm-5">
                                        <div class="input-group-row">
                                            <asp:FileUpload ID="FileVideo5" runat="server" CssClass="form-control small" />
                                            <asp:Label ID="lbl_FileVideo5" runat="server" CssClass="form-label small"></asp:Label>
                                            <asp:LinkButton CssClass="btn-link small" ID="lblFileVideo5" runat="server" Visible="false"></asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <input id="txtVideoRemarks5" runat="server" type="text" maxlength="150" class="form-control small" />
                                    </div>
                                </div>

                            </div>

                        </div>

                    </div>
                </div>
            </div>
            <%--<div class="container-fluid">--%>
            <div id="accordion13">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <%--                            <div class="card">
                                <div id="collapse13" class="collapse show" data-bs-parent="#accordion13">
                                    <div class="card-body">--%>
                        <div class="row" runat="server" id="divSubmit">
                            <div class="col-sm-12" align="center">
                                <asp:Button ID="BtnSubmit" runat="server" Text="Initiate Preauth" CssClass="btn btn-primary btn-sm" OnClientClick="return Confirmation('confirm');" OnClick="BtnSaveYes_Click" />
                                <asp:Button ID="Reset1" type="reset" Text="Reset" CssClass="btn btn-secondary btn-sm" runat="server" OnClick="Reset1_Click" />
                            </div>
                        </div>
                        <%--                                    </div>
                                </div>
                            </div>--%>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="BtnSubmit" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
        <div id="searchtab7" runat="server" class="container-fluid tab-pane fade" clientidmode="Static" role="tabpanel" aria-labelledby="anh_searchtab7">
            777
        </div>
        <div id="searchtab8" runat="server" class="container-fluid tab-pane fade" clientidmode="Static" role="tabpanel" aria-labelledby="anh_searchtab8">
            888
        </div>
    </div>
    <div class="container-fluid">
        <div id="accordion4">
            <div class="card" runat="server" id="divMemberInfo" style="display: none;">
                <div class="Table-header">
                    <div class="w-100">
                        <a data-bs-toggle="collapse" href="#collapse4">Patient/Member Information Ref ID:
                        <asp:Label CssClass="form-label small" ID="LBLRefId" runat="server"></asp:Label>
                            &nbsp;
                                 <asp:HiddenField ID="hidRefno" runat="server" />
                            <asp:Label CssClass="form-label small" ID="LblLockedBy" runat="server" Width="48%" ForeColor="red"></asp:Label>
                        </a>
                    </div>
                </div>
                <div id="collapse4" class="collapse show" data-bs-parent="#accordion4">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-12 Table-header"><a>NK-48</a></div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 align-text-top form-label small">
                                Whether the beneficiary is treated under NK-48 <sup style="color: red;">*</sup><br />
                                <div class="input-group-row">
                                    <asp:RadioButton ID="chkYes" GroupName="groupYN" Text="Yes" Checked="true" runat="server" onclick="NK48BenficiaryON()" CssClass="form-check small" />
                                    <asp:RadioButton ID="chkNo" GroupName="groupYN" Text="No" runat="server" onclick="NK48BenficiaryOFF()" CssClass="form-check small" />
                                </div>
                            </div>
                            <div class="col-sm-9">
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:Label CssClass="form-label small" ID="lbl1" runat="server" Visible="true">If yes, Enter Beneficiary NK-48 Ref No:  </asp:Label>
                                        <br />
                                        <asp:UpdatePanel ID="UpdatePanel7" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <div class="row">
                                                    <div class="col-sm-3" width="50%">
                                                        <div class="input-group-row">
                                                            <asp:TextBox ID="TextBox2" Visible="true" runat="server" TextMode="SingleLine" MaxLength="18" CssClass="form-control small"></asp:TextBox>
                                                            <span id="msg1" visible="true" style="margin-left: 10px; color: gray;">Ex:13TH_1848960077667 </span>
                                                        </div>
                                                    </div>
                                                    <div class="col-sm-3" width="10%"></div>
                                                    <div class="col-sm-3" width="10%">
                                                        <asp:CheckBox ID="CheckBox1" Visible="true" runat="server" AutoPostBack="true" OnCheckedChanged="ChckedChanged" /><span id="Vid" visible="true">Verify</span>
                                                    </div>
                                                    <div class="col-sm-3" width="30%">
                                                        <asp:Label CssClass="form-label small" ID="Label3" runat="server" Visible="true" Text="Name: "></asp:Label>
                                                    </div>
                                                </div>

                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="CheckBox1" EventName="CheckedChanged" />
                                            </Triggers>
                                        </asp:UpdatePanel>

                                    </div>
                                </div>

                            </div>
                        </div>


                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="container-fluid">
        <div id="accordion10">
            <div class="card" runat="server" id="divAccident" style="display: none;">
                <div class="Table-header">
                    <a data-bs-toggle="collapse" href="#collapse10">Accident / Injury</a>
                </div>
                <div id="collapse10" class="collapse show" data-bs-parent="#accordion10">
                    <div class="card-body">

                        <div class="row">
                            <div class="col-sm-3">
                                Cause of Injury<br />
                                <textarea id="txtinjuri" runat="server" rows="2" cols="1" class="form-control small"></textarea>
                            </div>
                            <div class="col-sm-3">
                                Date of Accident [dd/mm/yyyy]<br />
                                <div class="input-group-row">
                                    <asp:TextBox ID="txtinjurydate" CssClass="form-control small" MaxLength="10" ReadOnly="true" runat="server"></asp:TextBox>
                                    <a id="anchor3x" onclick="cal3x.select(document.getElementById('<%=txtinjurydate.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;">
                                        <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                </div>
                                <div id="testdiv3" style="visibility: hidden; position: fixed; background-color: #f8f8ff; z-index: 10039;" ondeactivate='date1()'></div>
                            </div>
                            <div class="col-sm-3">
                                MLC/Non-MLC
                                        <br />
                                <asp:RadioButtonList ID="RBMLC" runat="server" RepeatDirection="Horizontal">
                                    <asp:ListItem>MLC</asp:ListItem>
                                    <asp:ListItem>Non MLC</asp:ListItem>
                                </asp:RadioButtonList>

                            </div>
                            <div class="col-sm-3">
                                F.I.R/M.L.C/Non-MLC/Doc Certificate<br />
                                <asp:RadioButtonList ID="rbDocCer" runat="server" RepeatDirection="Horizontal">
                                    <asp:ListItem>Yes</asp:ListItem>
                                    <asp:ListItem Selected="True">No</asp:ListItem>
                                </asp:RadioButtonList>

                            </div>

                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>
   <asp:UpdatePanel ID="UpdatePanel20" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        <asp:Panel ID="pnlEnrolmentSave" runat="server" 
                   Style="display: none; left: 0px !important; top: 0px !important" 
                   CssClass="modelpopup centered-modal w40p confirm">
            <div class="modal-header">
                <h6 class="modal-title">MUHCS Confirmation</h6>
            </div>
            <div class="modal-body">
                <p class="form-label small">Are you sure you want to proceed with this action?</p>
            </div>
            <div class="modal-footer text-center">
                <asp:Button Text="Yes" runat="server" ID="btnSaveYes" CssClass="btn btn-success btn-sm" OnClick="BtnSaveYes_Click" />
                &nbsp;
                <asp:Button Text="No" runat="server" ID="btnSaveNo" CssClass="btn btn-danger btn-sm" OnClick="BtnSaveNo_Click" Style="display: none" />
                <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel" CssClass="btn btn-secondary btn-sm" />
                <input type="hidden" id="Hidden1" runat="server" />
            </div>
        </asp:Panel>

       

    


   <ajaxToolkit:ModalPopupExtender 
    ID="ModalPopupSave" 
    runat="server"
    BackgroundCssClass="modalBackground"
    TargetControlID="Hidden1" 
    BehaviorID="MPsave" 
    RepositionMode="None"
    PopupControlID="pnlEnrolmentSave" 
    CancelControlID="btnSaveCancel" 
    PopupDragHandleControlID="pnlEnrolmentSave">

    <Animations>
       
        <OnShowing>
            <Parallel duration="0">
                <ScriptAction Script="onUpdating();" />
            </Parallel>
        </OnShowing>

     
        <OnShown>
            <Parallel duration="0">
                <ScriptAction Script="onUpdated();" />
            </Parallel>
        </OnShown>

     
        <OnHiding>
            <Parallel duration="0">
                <ScriptAction Script="onHiding();" />
            </Parallel>
        </OnHiding>

      
        <OnHidden>
            <Parallel duration="0">
                <ScriptAction Script="onHidden();" />
            </Parallel>
        </OnHidden>
    </Animations>
</ajaxToolkit:ModalPopupExtender>


            </ContentTemplate>
</asp:UpdatePanel>

    <asp:Panel ID="pnlAadhaarSeedingSave" runat="server" Style="display: none; width: 300px;" CssClass="modalPopup">
        <div class="headerContent1">
            Aadhaar Seeding
        </div>
        <br />
        <span class="form-label small">Aadhaar Seeding is not available. Do you want to save?</span>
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
    <asp:UpdatePanel ID="Upl_Message" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="modal fade" id="alertModal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-dialog-centered" role="document">
                    <!-- Notice modal-dialog-centered -->
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title label_head textAlignCenter fontWeightBold" style="float: left; color: #BA4A00">
                                <b>Message</b>
                            </h5>
                            <button type="button" class="align-content-end" data-dismiss="modal" onclick="HideMessage();" style="background: none; border: none; font-weight: bold; color: red; float: right;">❌</button>
                        </div>
                        <div class="modal-body">
                            <div id="Div_AlertSuccess" runat="server" class="alert alert-success"></div>
                            <div id="Div_AlertInfo" runat="server" class="alert alert-info">
                                <strong>Info!</strong> Indicates a neutral informative change or action.
                            </div>
                            <div id="Div_AlertWarning" runat="server" class="alert alert-warning"></div>
                            <div id="Div_AlertDanger" runat="server" class="alert alert-danger"></div>
                            <div id="divmessage" runat="server" style="display: none;">
                                <i class="fa fa-info-circle" style="padding-top: -1%;"></i>
                                <asp:Label ID="Lblmsg" CssClass="form-label small" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <input type="hidden" id="hidPayer" runat="server" />
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
        </Triggers>
    </asp:UpdatePanel>
    <%--<asp:UpdatePanel ID="UpdatePanel8" runat="server" UpdateMode="Conditional">
    <ContentTemplate>--%>

    <!-- Custom Alert Popup (Matches UI image you provided) -->
    <div id="CustomAlert" class="custom-alert-container d-none">
        <div class="custom-alert-box">
            <div id="CustomAlertIcon" class="custom-alert-icon success-icon">
                <i class="fa fa-check-circle"></i>
            </div>
            <h4 id="CustomAlertTitle" class="text-success fw-bold">SUCCESS</h4>
            <p class="custom-alert-message">
                Thank you for your request.<br />
                We are working hard to find the best service and deals for you.
            </p>
            <p class="custom-alert-subtext">Shortly you will find a confirmation in your email.</p>
            <button type="button" id="CustomAlertBtn" class="btn btn-success rounded-pill px-4">Continue</button>
        </div>
    </div>
    <script type="text/javascript">
        function applySelect2() {
            $('.searchable-dropdown').select2({
                width: '100%',
                placeholder: "Select an option",
                allowClear: false
            });
        }
        $('.searchable-dropdown').on('select2:clear', function (e) {
            $(this).val(null).trigger('change');
        });
        // On initial load
        $(document).ready(function () {
            applySelect2();
            OnChangeTreatmentType();
            $("input[name='<%= rbtnTreatementType.UniqueID %>']").change(function () {
                OnChangeTreatmentType();
            });
        });

        // Re-apply after every async postback
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
            applySelect2();
        });

    </script>
    <%-- <script type="text/javascript">
        function attachMultiplierValidation() {
            var txtMultiplier = document.getElementById('<%= txtMultiplier.ClientID %>');
          var lblMultiplier = document.getElementById('<%= lblMultiplier.ClientID %>');

    if (txtMultiplier && lblMultiplier) {
        txtMultiplier.addEventListener('input', function () {
            var txtValue = parseFloat(txtMultiplier.value) || 0;
            var lblValue = parseFloat(lblMultiplier.innerText) || 0;

            if (txtValue > lblValue) {
                // Restrict the value immediately
                txtMultiplier.value = lblValue;

                // Trigger server-side alert
                __doPostBack('<%= txtMultiplier.UniqueID %>', 'ValueExceeded');
            }
        });
            }
        }



        // Attach on first page load
        document.addEventListener('DOMContentLoaded', attachMultiplierValidation);

        // Attach after every async postback
        if (typeof Sys !== "undefined" && Sys.WebForms && Sys.WebForms.PageRequestManager) {
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                attachMultiplierValidation();
            });
        }
    </script>--%>

    <!-- Hidden div for any server messages -->
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
</asp:Content>
