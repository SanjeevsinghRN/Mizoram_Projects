<%@ Page Language="C#"  MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="BIS_Renewal.aspx.cs" Inherits="Payer_BIS_Renewal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/bootstrap.min.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <%--<link href="../Content/bootstrap_3.4.1.min.css" rel="stylesheet" />--%>
    <link rel="stylesheet" href="../Js/jquery-ui.css" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.4/css/all.min.css" rel="stylesheet">
    <style>
        .fw-small {
            width: 75px;
        }
        .custom-textbox {
    width: 50%; /* Adjust the width to 50% or any other value */
    height: auto; /* Height will automatically adjust based on the 'Rows' property */
       }
        .datepicker {
            border-radius: 15px;
            padding-left: 8px;
            font-size: 0.9rem;
            padding: 0;
            width: 300px;
            border: 1px solid lightgrey;
        }

        body {
            overflow: scroll !important;
            padding-right: 10px !important;
        }

        #godown {
            height: 60px;
        }
    </style>
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.2.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"></script>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js"></script>
    <%--<script type="text/javascript" src="https://www.google.com/jsapi"></script>--%>
    <script type="text/javascript" src="../js/google_jsapi.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>

    <script src="../jquery-1.8.2.js"></script>
    <script src="../mfs100.js"></script>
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
        function HideMessage() {
            $('#alertModal').modal('hide');
        }
        function showMessage(message) {
            // Set the message in the label inside the div
            document.getElementById('<%= Lblmsg.ClientID %>').innerText = message;
            //alert(message);
            // Show the modal
            $('.modal-backdrop').remove();
            $('#alertModal').modal('show');
            onUpdated();
            return false;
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
    </script>
    <script language="javascript" type="text/javascript">
        var quality = 60; //(1 to 100) (recommanded minimum 55)
        var timeout = 10; // seconds (minimum=10(recommanded), maximum=60, unlimited=0 )
        function NumValidate(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            var returnValue = false;
            if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8))
                returnValue = true;
            if (navigator.appName.indexOf('Microsoft') != -1)
                window.event.returnValue = returnValue;
            return returnValue;
        }




        <%--function Validate_BIS7_Controls() {
            if (document.getElementById('<%=Txt_AadhaarNo_BIS7.ClientID %>').value == "" && document.getElementById('<%=Txt_RationCardNo_BIS7.ClientID %>').value == "") {
                alert('Please Enter Aadhaar / Ration Card Number');
                document.getElementById("<%=Txt_AadhaarNo_BIS7.ClientID%>").focus();
                return false;
            }
            return true;
        }--%>
      

        document.write(getCalendarStyles());
        var cal1x = new CalendarPopup("testdiv1");
        cal1x.showNavigationDropdowns();
        var cal2x = new CalendarPopup("testdiv2");
        cal2x.showNavigationDropdowns();
        function CP_stop(e) {
            if (e && e.stopPropagation) {
                e.stopPropagation();
            }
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
<%--        function Getdateofbirth() {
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
        }--%>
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
        function ShowHide_eKycPopup(type) {
            if (type == "S") {
                $('#Model_eKyc').modal("show");
            }
            else if (type == "H") {
                $('#Model_eKyc').modal("hide");
                $('.modal-backdrop').remove();
            }
            onUpdated();
            //document.getElementById("Model_AddMember").modal("show");
        }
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
            // Set the message in the label inside the div
            document.getElementById('<%= Lblmsg.ClientID %>').innerText = message;
            //alert(message);
            // Show the modal
            $('.modal-backdrop').remove();
            $('#alertModal').modal('show');
            onUpdated();
            return false;
        }
        function HideModel_AddMember() {
            // Hide the modal
            $('#Model_AddMember').modal('hide');
        }
        function HideModel_eKyc() {
            $('#Model_eKyc').modal('hide');
        }
        function HideModel_EnrollResponse() {
            $('#Model_EnrollResponse').modal('hide');
        }
        function HideMessage() {
            $('#alertModal').modal('hide');
        }
    </script>

    <style>
        .bodydiv {
            position: relative;
        }

        #section1 {
            padding-top: 50px;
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
    <%--Page Client Events--%>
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
   
        <header class="navbar navbar-default navbar-fixed-top" style="top: 60px; padding-bottom: 0px;">
    <div class="container-fluid justify-content-center" style="width: 100%;">
        <div class="formheader-mizoram">
            <h3>BIS RENEWAL</h3>
        </div>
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
        <%--<ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_PlanPayment" runat="server" TargetControlID="Upl_PlanPayment">
        <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
        <OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
    </ajaxToolkit:UpdatePanelAnimationExtender>--%>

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
          
        </asp:UpdatePanel>
        <asp:UpdatePanel ID="Upl_Member" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div id="section2" data-target=".navbar" data-offset="0">               
                    <div id="Div_MemberVerify" runat="server" class="container-fluid card" visible="true">
                        <div class="card-header">
                            <a>Enrollment Search</a>
                        </div>
                        <div class="card-body">
                            <div class="row">
                               <%-- <div class="col-sm-3 ">
                                    <label for="txtEnrollmentID" class="form-label small">Enrollment ID</label>
                                    <asp:TextBox ID="txtEnrollmentID" runat="server" MaxLength="22" CssClass="form-control medium"></asp:TextBox>
                                </div>
                                <div class="col-sm-3 ">
                                    <label for="txtURN" class="form-label small">Member ID</label>
                                    <asp:TextBox ID="txtURN" runat="server" MaxLength="15" CssClass="form-control medium"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="lblrationcard" class="form-label small">Family ID</label>
                                    <asp:TextBox ID="txtRationCard" runat="server" MaxLength="22" CssClass="form-control medium"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="lblBeneficiaryName" class="form-label small">MUHCS ID</label>
                                    <asp:TextBox ID="txtMuhcs" runat="server" MaxLength="22" CssClass="form-control medium"></asp:TextBox>
                                </div>--%>
                                 <div class="col-sm-3">
                                <label for="Ddl_VCategory" class="form-label small"><b>Search By</b></label>
                                <asp:DropDownList ID="Ddl_VCategory" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_VRefID" class="form-label small">&nbsp;</label>
                                <div class="d-flex">
                                    <asp:TextBox ID="Txt_VRefID" runat="server" MaxLength="12" CssClass="form-control small"></asp:TextBox>
                                    <asp:ImageButton ID="Btn_VSearch" runat="server" Style="border-start-end-radius: 5px; border-end-end-radius: 5px;" ImageUrl="~/images/ICONS/Icon_Search.png" BackColor="#e8e8e8" ToolTip="Click to search details" OnClick="btnAdvSearch_Click" />
                                </div>
                            </div>
                            </div>
                            <%--<div class="row">                       
                                <div class="col-sm-3 mt-auto">
                                    <asp:Button ID="btnAdvSearch" runat="server" OnClientClick="return validateAdvSeachControl();" Text="Search" CssClass="btn btn-primary btn-sm" OnClick="btnAdvSearch_Click" />&nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="BtnReset" runat="server" Text="Reset" CssClass="btn btn-secondary btn-sm" OnClick="BtnReset_Click" />
                                </div>
                            </div>  --%>                       
                        </div>
                    </div>
                </div>
                <div id="section3">
                    <%--<div class="formheader-mizoram" >Section 3</div>--%>               
                    <div id="Div_MemberDetails" runat="server" class="container-fluid card" visible="false">
                        <div class="card-header">
                            <a>Member Details</a>
                            <a id="Div_VEnrollID" runat="server" visible="false">(Enrollment ID :
                                <asp:Label ID="Lbl_VEnrollID" runat="server" MaxLength="50" CssClass="form-label small"></asp:Label>)</a>
                        </div>              
                        <div class="card-body">
                            <div class="row" style="overflow-x: auto !important; max-height: 200px; /*overflow-y: scroll;*/">
                                <%--                        <div class="col-sm-12">
                            <asp:UpdatePanel ID="Upl_MemberDetails" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>--%>
                                <asp:GridView ID="GV_MemberDetails" runat="server" Width="100%" CssClass="custom-grid display" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                    CaptionAlign="Left" OnRowCommand="GV_MemberDetails_RowCommand" 
                                    DataKeyNames="ENROLLMENT_ID,OFF_ENROLLMENT_ID,MEMBER_ID,MEMBER_NAME,FATHER_NAME,GENDER_CODE,GENDER
                                        ,RELATION_CODE,RELATION,MOTHER_NAME,DOB,Age,MOBILE_NO,AADHAAR_NO,FAMILY_ID,SOURCE_TYPE,SOURCE_ID,STATE_CODE,DISTRICT_CODE
                                        ,SUBDISTRICT_CODE,BLOCK_CODE,VILLAGE_CODE,ADDRESS,PINCODE,EKYC_STATUS,ENROLLMENT_STARTDATE,ENROLLMENT_ENDDATE,MUCHS_ID,PMJAY_ID,ABHA_ID,ENROLLMENT_STATUS,ENROLLMENT_BLOCKED,Verified_Date,RenewalStatus" AlternatingRowStyle-BackColor="GhostWhite">
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                SN
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="ENROLLMENT_ID" HeaderText="Enrollment ID"></asp:BoundField>
                                        <%--<asp:BoundField DataField="MEMBER_ID" HeaderText="Member ID"></asp:BoundField>--%>
                                        <asp:BoundField DataField="MEMBER_ID" HeaderText="Member ID"></asp:BoundField>
                                        <asp:ButtonField CommandName="View" DataTextField="MEMBER_NAME" HeaderText="Name" ButtonType="Link" ControlStyle-Font-Underline ="true"/>                                                                                                                                                       
                                        <%-- <asp:BoundField DataField="AADHAAR_NO" HeaderText="Aadhar Number"></asp:BoundField>--%>
                                        <asp:BoundField DataField="MUCHS_ID" HeaderText="MUHCS ID"></asp:BoundField>    
                                        <asp:BoundField DataField="ENROLLMENT_STARTDATE" HeaderText="Enrollment Start Date"></asp:BoundField>    
                                        <asp:BoundField DataField="ENROLLMENT_ENDDATE" HeaderText="Enrollment End Date"></asp:BoundField>  
                                        <asp:ButtonField CommandName="RenewEnrollment" Text="RenewEnrollment" HeaderText="Renew Enrollment" ButtonType="Image" ImageUrl="~/images/ICONS/Icon_Renewal.png" />    
                                        <asp:BoundField DataField="RenewalStatus" HeaderText="Status"></asp:BoundField> 
                                    </Columns>
                                  <%--  <HeaderStyle CssClass="form-label small" />
                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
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
                                </asp:GridView>
                                     
                            </div>
                        </div>
                    </div>
                </div>                                      
            </ContentTemplate>
        </asp:UpdatePanel>      
           <asp:UpdatePanel ID="Upl_MemberModel" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Panel ID="pnlMemberPopup" runat="server" CssClass="modelpopup w40p" HorizontalAlign="Left" Style="display: none; text-align: left; height: auto; width: 80%; position: absolute; top: 10%; left: 50%; transform: translate(0%, -10%); z-index: 100001; border: none;">
                <div id="Div_MemberDtls_PopUp" runat="server" visible="true" class="container-fluid">
                    <div class="card-header" style="text-align: center;">
                        <a>Basic Details</a>
                    </div>
                    <div class="card-body">
                        <asp:HiddenField ID="Hdn_Member_Seq_ID" runat="server" />
                        <asp:HiddenField ID="Hdn_Member_Reg_No" runat="server" />
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="Txt_FamilyID" class="form-label small">Family ID<sup style="color: red;">*</sup></label>
                                <asp:TextBox ID="Txt_FamilyID" runat="server" CssClass="form-control small" onkeypress="return NumValidate(event);" onkeyup="showMe(this,event)" MaxLength="30"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_MemberID" class="form-label small">Reference ID<sup style="color: red;">*</sup></label>
                                <asp:TextBox ID="Txt_MemberID" runat="server" CssClass="form-control small" MaxLength="15"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_MemberName" class="form-label small">Name<sup style="color: red;">*</sup></label>
                                <asp:TextBox ID="Txt_MemberName" runat="server" onkeypress="return NameTextValidate(event);" MaxLength="50" CssClass="form-control small"></asp:TextBox>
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
                                <asp:TextBox ID="Txt_FatherSpouse" runat="server" onkeypress="return NameTextValidate(event);" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_MotherName" class="form-label small">Mother Name</label>
                                <asp:TextBox ID="Txt_MotherName" runat="server" onkeypress="return NameTextValidate(event);" onpaste="return false;" ondrop="return false;" MaxLength="50" Width="98%" CssClass="form-control small"></asp:TextBox>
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
                                <asp:TextBox ID="Txt_AadhaarNumber_Add" runat="server" onkeypress="return NumValidate(event);" onpaste="return false;" ondrop="return false;" MaxLength="12" Width="98%" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="Txt_MobileNumber" class="form-label small">Mobile Number<sup style="color: red;">*</sup></label>
                                <asp:TextBox ID="Txt_MobileNumber" runat="server" onkeypress="return NumValidate(event);" onpaste="return false;" ondrop="return false;" MaxLength="10" Width="98%" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div id="Div_RationCardType" runat="server" class="col-sm-3">
                                <label for="Ddl_RationCardType" class="form-label small">Ration Card Type</label>
                                <asp:DropDownList ID="Ddl_RationCardType" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                            </div>
                            <div id="Div_RationCardNumber" runat="server" class="col-sm-3">
                                <label for="Txt_RationCardNumber" class="form-label small">Ration Card Number</label>
                                <asp:TextBox ID="Txt_RationCardNumber" runat="server" onkeypress="return NumValidate(event);" onpaste="return false;" ondrop="return false;" MaxLength="12" Width="98%" CssClass="form-control small"></asp:TextBox>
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
                                <asp:DropDownList ID="DdlDistrict" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                                <asp:Label ID="LblDistrict_V" runat="server"></asp:Label>
                            </div>
                            <div id="Div_SubDistrict" runat="server" class="col-sm-3">
                                <label for="DdlSubDistrict" id="Label1" runat="server" class="form-label small">Sub District<sup style="color: red;">*</sup></label>
                                <asp:DropDownList ID="DdlSubDistrict" runat="server" CssClass="form-select small">
                                </asp:DropDownList>
                                <asp:Label ID="Label2" runat="server"></asp:Label>
                            </div>
                            <div id="Div_Block" runat="server" class="col-sm-3">
                                <label for="lblAddressTamil" class="form-label small">Block<sup style="color: red;">*</sup></label>
                                <asp:DropDownList ID="DdlBlock" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div id="Div_Village" runat="server" class="col-sm-3">
                                <label for="lblAddressTamil" class="form-label small">Village<sup style="color: red;">*</sup></label>
                                <asp:DropDownList ID="ddlVillage" runat="server" CssClass="form-select small"></asp:DropDownList>

                            </div>
                        </div>
                        <div class="row">
                            <div id="Div_Address" runat="server" class="col-sm-9">
                                <label for="TxtAddress" class="form-label small">Address<sup style="color: red;">*</sup></label>
                                <asp:TextBox ID="TxtAddress" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                            </div>
                            <div id="Div_PINCode" runat="server" class="col-sm-3">
                                <label for="Txt_PINCode" class="form-label small">PIN Code<sup style="color: red;">*</sup></label>
                                <asp:TextBox ID="Txt_PINCode" runat="server" onkeypress="return NumValidate(event);" onpaste="return false;" ondrop="return false;" MaxLength="6" Width="98%" CssClass="form-control small"></asp:TextBox>
                            </div>
                        </div>
                        <div id="Div_Attachment_PopUp" runat="server" visible="false" class="container-fluid p5px">
                            <div class="card-header">
                                <a>Attachment Detail</a>
                            </div>
                            <div class="card-body">
                                <div class="row" style="overflow-x: auto !important;">
                                    <div class="col-sm-12">
                                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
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
                                                <asp:BoundField DataField="FileComments" HeaderText="Remarks"></asp:BoundField>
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
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12 text-align-center">

                                <asp:Label ID="Lbl_AddMemberPopup1" runat="server" />
                                <asp:Button ID="Btn_CloseMemberPopup" runat="server" Text="Close" CssClass="btn btn-secondary btn-sm" OnClick="Btn_CloseMemberPopup_Click" />
                            </div>
                        </div>
                    </div>
                </div>
                <ajaxToolkit:ModalPopupExtender ID="MemberBasicDetailsPopExtender"
                    runat="server"
                    TargetControlID="Lbl_AddMemberPopup1"
                    PopupControlID="pnlMemberPopup"
                    BackgroundCssClass="modalBackground" />
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
       <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
              <asp:Panel ID="Panel1" runat="server" CssClass="modelpopup w40p" HorizontalAlign="Left" Style="display: none; text-align: left; height: auto; width: 80%; position: absolute; top: 10%; left: 50%; transform: translate(0%, -10%); z-index: 100001; border: none;">   
                    <div style="position: absolute; top: 10px; right: 10px;">
                            <asp:ImageButton ID="ImageButton1" runat="server" 
                                 ImageUrl="~/images/CloseIcon.png" 
                                 OnClick="Btn_CloseRenewalPop_Click" 
                                 Height="25px" Width="25px" />
                    </div>
                  <div id="Div1" runat="server" visible="true" class="container-fluid">
                                <div class="card-header" style="text-align:center;">
                                    <a>Renewal Details</a>
                                </div>
                                <div class="card-body">
                                    <asp:HiddenField ID="HiddenField1" runat="server" />
                                    <asp:HiddenField ID="HiddenField2" runat="server" />
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="Txt_FamilyID" class="form-label small">Enrollment Id<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="TxtEnrollId" runat="server" CssClass="form-control small" onkeypress="return NumValidate(event);" onkeyup="showMe(this,event)" MaxLength="30"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Txt_MemberID" class="form-label small">Member Ref ID<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="TxtMemberId" runat="server" CssClass="form-control small" MaxLength="15"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Txt_MemberName_Add" class="form-label small">Name<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="TxtName" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Txt_FatherSpouse" class="form-label small">Father/Spouse<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="txtFatherName" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="Ddl_Gender" class="form-label small">Gender<sup style="color: red;">*</sup></label>
                                            <asp:DropDownList ID="ddl_vGender" runat="server" CssClass="form-select small">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="ddl_vRelation" class="form-label small">Relation<sup style="color: red;">*</sup></label>
                                            <asp:DropDownList ID="ddl_vRelation" runat="server" CssClass="form-select small">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Txt_MobileNumber" class="form-label small">Mobile Number<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="TxtMobile" runat="server" onkeypress="return NumValidate(event);" MaxLength="10" Width="98%" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Txt_AadhaarNumber_Add" class="form-label small">Aadhaar Number</label>
                                            <asp:TextBox ID="TxtAadhar" runat="server" onkeypress="return NumValidate(event);" MaxLength="12" Width="98%" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">                                                                         
                                        <div class="col-sm-3">
                                            <label for="Txt_RationCardNumber" class="form-label small">Ration Card Number<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="TxtRationCardNumber" runat="server" MaxLength="15" Width="98%" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="Txt_MotherName" class="form-label small">Mother Name</label>
                                            <asp:TextBox ID="TxtMotherName" runat="server" MaxLength="50" Width="98%" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                         <div class="col-sm-3">
                                            <label for="lblMaritalStatus" class="form-label small">Enrollment Start Date<sup style="color: red;">*</sup></label>
                                            <div class="input-group-row">
                                                <asp:TextBox ID="TextEnrollStartDate" runat="server" MaxLength="15" Width="98%" CssClass="date_format form-control small" onpaste="JavaScript:return false;"></asp:TextBox>
                                                <a id="anchor5x" onclick="cal1x.select(document.getElementById('<%=Txt_DOB.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;">
                                                    <img alt="" src="../images/calendar.jpg" /></a>
                                            </div>
                                            <div id="testdiv3" style="visibility: hidden; position: initial; background-color: #f8f8ff;" ondeactivate='date1()'></div>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="lblMaritalStatus" class="form-label small">Enrollment End Date<sup style="color: red;">*</sup></label>
                                            <div class="input-group-row">
                                                <asp:TextBox ID="TextEnrollEndDate" runat="server" MaxLength="15" Width="98%" CssClass="date_format form-control small" onpaste="JavaScript:return false;"></asp:TextBox>
                                                <a id="anchor6x" onclick="cal1x.select(document.getElementById('<%=Txt_DOB.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;">
                                                    <img alt="" src="../images/calendar.jpg" /></a>
                                            </div>
                                            <div id="testdiv4" style="visibility: hidden; position: initial; background-color: #f8f8ff;" ondeactivate='date1()'></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="lblMaritalStatus" class="form-label small">DOB<sup style="color: red;">*</sup></label>
                                            <div class="input-group-row">
                                                <asp:TextBox ID="TxtDoB" runat="server" MaxLength="15" Width="98%" CssClass="date_format form-control small" onpaste="JavaScript:return false;"></asp:TextBox>
                                                <a id="anchor4x" onclick="cal1x.select(document.getElementById('<%=Txt_DOB.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;">
                                                    <img alt="" src="../images/calendar.jpg" /></a>
                                            </div>
                                            <div id="testdiv2" style="visibility: hidden; position: initial; background-color: #f8f8ff;" ondeactivate='date1()'></div>
                                        </div>
                                        <div class="col-sm-9">
                                            <label for="TxtAddress" class="form-label small">Address<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="Txt_Address" runat="server" MaxLength="100" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3" style="display: none;">
                                            <label for="lblRelationwithPolicy" class="form-label small">Age<sup style="color: red;">*</sup></label>
                                            <asp:TextBox ID="TxtAge" runat="server" MaxLength="3" Width="98%" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                    </div> 
                                    <div class="row">
                                        <div class="col-sm-12 text-align-center">                                       
                                              <asp:Label ID="Label3" runat="server" />
                                              <asp:Button ID="Button2" runat="server" Text="Renew" CssClass="btn btn-secondary btn-sm" OnClick="Btn_SaveRenewal_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                             <div id="Div_Plan" runat="server" visible="false" class="container-fluid card">
                        <div class="card-header">
                            <div class="col-sm-12"><a>Plan / Payment</a></div>
                        </div>
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-6">
                                    <label for="Ddl_Plan" class="form-label small">Select Plan<sup style="color: red;">*</sup></label>
                                    <asp:RadioButtonList ID="Ddl_Plan" runat="server" CssClass="form-check-radio small" AutoPostBack="true" OnSelectedIndexChanged="Ddl_Plan_SelectedIndexChanged">
                                        <asp:ListItem Value="1" Text="Renewal of the policy provides one year of coverage for INR 2,500."></asp:ListItem>
                                       <%-- <asp:ListItem Value="S" Text="Standard Premium of INR 5,000 for Semi-private."></asp:ListItem>
                                        <asp:ListItem Value="P" Text="Private Premium of INR 10,000 for Private."></asp:ListItem>--%>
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
                            </div>
                            <%--<asp:DropDownList ID="Ddl_Plan" runat="server" CssClass="form-select small">
                        <asp:ListItem Value="G" Text="General"></asp:ListItem>
                        <asp:ListItem Value="S" Text="Standard"></asp:ListItem>
                        <asp:ListItem Value="P" Text="Private"></asp:ListItem>
                    </asp:DropDownList>--%>
                            <div class="row">
                                <div class="col-sm-12 text-align-center" id="Div_PayPremium" runat="server" style="display: none;">
                                    <asp:Button ID="Btn_PayPremium" runat="server" Text="Pay" CssClass="btn btn-primary" OnClick="Btn_PayPremium_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                           <ajaxToolkit:ModalPopupExtender ID="RenewalPagePopupExteder" 
                                               runat="server" 
                                               TargetControlID="Label3" 
                                               PopupControlID="Panel1" 
                                               BackgroundCssClass="modalBackground" />                                            
                </asp:Panel>
                              </ContentTemplate>
                                </asp:UpdatePanel>

    </div>
</asp:Content>
