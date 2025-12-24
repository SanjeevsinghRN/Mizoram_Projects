<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="BIS_CardDownload.aspx.cs" Inherits="Payer_BIS_CardDownload" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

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

            document.getElementById('<%= Lblmsg.ClientID %>').innerText = message;
            $('.modal-backdrop').remove();
            $('#alertModal').modal('show');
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

        function toggleSubmitButton() {
            // Get all the checkboxes in the GridView
            var checkboxes = document.querySelectorAll("#GV_MemberDetails input[type='checkbox']");
            var isAnyChecked = false;
            for (var i = 0; i < checkboxes.length; i++) {
                if (checkboxes[i].checked) {
                    isAnyChecked = true;
                    break;
                }
            }

        }

        window.onload = function () {
            toggleSubmitButton();
        };

        document.addEventListener("DOMContentLoaded", function () {
            var checkboxes = document.querySelectorAll("#GV_MemberDetails input[type='checkbox']");
            checkboxes.forEach(function (checkbox) {
                checkbox.addEventListener('change', toggleSubmitButton);
            });
        });
        function SelectAllCheckbox(source) {

            var grid = document.getElementById('<%= GV_MemberDetails.ClientID %>');
            var checkboxes = grid.getElementsByTagName('input');
            for (var i = 0; i < checkboxes.length; i++) {
                if (checkboxes[i].type == 'checkbox' && checkboxes[i].id != source.id) {
                    checkboxes[i].checked = source.checked;
                }
            }
        }

        function UpdateSelectAllCheckbox() {
            var grid = document.getElementById('<%= GV_MemberDetails.ClientID %>');
            var checkboxes = grid.getElementsByTagName('input');
            var selectAllCheckbox = document.getElementById('<%= chkSelectAll.ClientID %>');

            var allChecked = true;
            var anyUnchecked = false;

            for (var i = 0; i < checkboxes.length; i++) {

                if (checkboxes[i].type == 'checkbox' && checkboxes[i].id != selectAllCheckbox.id) {
                    if (!checkboxes[i].checked) {
                        allChecked = false;
                    } else {
                        anyUnchecked = true;
                    }
                }
            }

            if (allChecked) {
                selectAllCheckbox.checked = true;
            } else {
                selectAllCheckbox.checked = false;
            }
        }
        var countdownTimer;
        var timeLeft = 60;  // Initial countdown time

        function startCountdown() {
            // Show the timer div when the countdown starts
            document.getElementById("Div_OTP_Timer").style.display = "block";

            // Reset the timer if it's already running
            timeLeft = 60;

            // Start the countdown interval
            countdownTimer = setInterval(function () {
                // Update the timer display every second
                document.getElementById("Div_OTP_Timer").innerText = "Time remaining: " + timeLeft + " seconds";

                // Once the countdown reaches zero, stop the timer
                if (timeLeft <= 0) {
                    clearInterval(countdownTimer);
                    document.getElementById("Div_OTP_Timer").innerText = "OTP expired";
                    // Show the resend button when the timer expires
                    document.getElementById("btnstep5Resend").style.visibility = "visible"; // Make Resend button visible
                } else {
                    timeLeft--;
                }
            }, 1000);  // Update every second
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
                    Getdateofbirth();
                }
            });
        });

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

                return false;
            }
        }
        var isValid = true;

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
            alertElement.style.display = 'none';
        }

        function setContext(sender, args) {
            var ddl = document.getElementById('<%= Ddl_VCategory.ClientID %>');
            if (ddl) {
                var selectedValue = ddl.options[ddl.selectedIndex].value;
                sender.set_contextKey(selectedValue);
            }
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

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <div class="container-fluid card">
                        <header class="navbar navbar-default navbar-fixed-top" style="top: 60px; padding-bottom: 0px;">
<div class="container-fluid justify-content-center" style="width: 100%;">
    <div class="formheader-mizoram"><h3>Card Download</h3></div>
</div>
                 </header>
        <div class="bodydiv" data-spy="scroll" data-target=".navbar" data-offset="100" style="margin-top: 40px;">
        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
            <div class="card-body" >
               
                <asp:UpdatePanel ID="Upl_Member" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>

                      <%--  <div id="section1" data-target=".navbar" data-offset="0">--%>
    <%--<div class="formheader-mizoram" >Section 1</div>--%>
    <div class="container-fluid card" style="top: 5px;">
       
<%--</div>--%>


                         <div class="row" style="padding-top: 40px">
                    <div class="col-sm-3">
                        <label for="lblCategory" class="form-label small">Search By</label>
                        <asp:DropDownList ID="Ddl_VCategory" runat="server" CssClass="form-select small" AutoPostBack="true" OnSelectedIndexChanged="Ddl_VCategory_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="col-sm-3" runat="server" id="divdist" visible="false">
                        <label for="Txt_VRefID" class="form-label small">&nbsp;</label>
                        <div class="d-flex">
                            <asp:DropDownList ID="DdlDistrict" runat="server" CssClass="form-select small"></asp:DropDownList>
                            <asp:ImageButton ID="ImageButton1" runat="server" Style="border-start-end-radius: 5px; border-end-end-radius: 5px;" ImageUrl="~/images/ICONS/Icon_Search.png" BackColor="#e8e8e8" ToolTip="Click to search details" OnClick="btnAdvSearch_Click" />
                        </div>
                    </div>
                    <div class="col-sm-3" runat="server" id="divVillage" visible="false">
                        <label for="Txt_VRefID" class="form-label small">&nbsp;</label>
                        <div class="d-flex">
                            <asp:DropDownList ID="ddlVillage" runat="server" CssClass="form-select small"></asp:DropDownList>
                            <asp:ImageButton ID="ImageButton2" runat="server" Style="border-start-end-radius: 5px; border-end-end-radius: 5px;" ImageUrl="~/images/ICONS/Icon_Search.png" BackColor="#e8e8e8" ToolTip="Click to search details" OnClick="btnAdvSearch_Click" />
                        </div>
                    </div>
                    <div class="col-sm-3" runat="server" id="divid" visible="false">
                        <label for="Txt_VRefID" class="form-label small">&nbsp;</label>
                        <div class="d-flex">
                            <asp:TextBox ID="Txt_VRefID" runat="server" MaxLength="12" CssClass="form-control small"></asp:TextBox>
                            <asp:ImageButton ID="Btn_VSearch" runat="server" Style="border-start-end-radius: 5px; border-end-end-radius: 5px;" ImageUrl="~/images/ICONS/Icon_Search.png" BackColor="#e8e8e8" ToolTip="Click to search details" OnClick="btnAdvSearch_Click" />

                        </div>
                    </div>
                    <div class="col-sm-3" runat="server" id="divDownload" visible="false">
                        <label for="Txt_VRefID" class="form-label small">&nbsp;</label>
                        <div>
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Button ID="btn_download" runat="server" Text="Download" CssClass="btn btn-secondary btn-sm" OnClick="Btn_download_click" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btn_download" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>

                        <div id="section3">
                            <div id="Div_MemberDetails" runat="server" class="container-fluid card" visible="false">
                                <div class="card-header">
                                    <a>Member Details  :
                                <asp:Label ID="Lbl_RecordCount" CssClass="text-muted ms-2" runat="server" Visible="true" /></a>
                                </div>
                                <div id="section5">
                                    <div id="Div_SelectAll" runat="server" visible="false" >
                                        <div class="row mt-3">
                                            <div class="col-sm-4">
                                                <label for="chkSelectAll" class="form-check-label" style="margin-left: 10px;">Select All</label>
                                                <input type="checkbox" id="chkSelectAll" runat="server" class="form-check-input" onclick="SelectAllCheckbox(this);" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="card-body">
                                    <div class="row" style="overflow-x: auto !important; max-height: 200px; overflow-y: scroll;">
                                        <asp:GridView ID="GV_MemberDetails" runat="server" Width="100%" CssClass="custom-grid display" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                            CaptionAlign="Left" OnRowCommand="GV_MemberDetails_RowCommand"
                                            DataKeyNames="ENROLLMENT_ID,OFF_ENROLLMENT_ID,MEMBER_ID,MEMBER_NAME,FATHER_NAME,GENDER_CODE,GENDER
                                        ,RELATION_CODE,RELATION,MOTHER_NAME,DOB,Age,MOBILE_NO,AADHAAR_NO,FAMILY_ID,SOURCE_TYPE,SOURCE_ID,STATE_CODE,DISTRICT_CODE
                                        ,SUBDISTRICT_CODE,BLOCK_CODE,VILLAGE_CODE,ADDRESS,PINCODE,EKYC_STATUS,MUCHS_ID,PMJAY_ID,ABHA_ID,ENROLLMENT_STATUS,ENROLLMENT_BLOCKED">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        SN
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Select">
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelect" runat="server" onclick="UpdateSelectAllCheckbox();" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="ENROLLMENT_ID" HeaderText="Enrollment ID"></asp:BoundField>
                                                <asp:BoundField DataField="MEMBER_ID" HeaderText="Member ID"></asp:BoundField>
                                                <asp:BoundField DataField="MEMBER_NAME" HeaderText="Name"></asp:BoundField>
                                                <asp:BoundField DataField="DOB" HeaderText="DOB"></asp:BoundField>
                                                <asp:BoundField DataField="RELATION" HeaderText="Relation"></asp:BoundField>
                                                <asp:BoundField DataField="MOBILE_NO" HeaderText="Mobile Number"></asp:BoundField>
                                                <asp:BoundField DataField="MUCHS_ID" HeaderText="MUHCS ID"></asp:BoundField>
                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" />
                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                        </asp:GridView>
                                    </div>
                                </div>

                            </div>
                        </div>
        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>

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
     </ContentTemplate>
 </asp:UpdatePanel>
            </div>
        </div>
    </div>
    </div>
</asp:Content>
