<%@ Page Language="C#"  MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="BIS_ManagePolicy.aspx.cs" Inherits="BIS_ManagePolicy" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../ClaimTPA.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script src='<%= ResolveUrl("~/mfs100.js") %>'></script>
    <script src='<%= ResolveUrl("~/js/jquery-1.12.4.js") %>'></script>
    <script src='<%= ResolveUrl("~/js/jquery-ui.js") %>'></script>

    <%--<link type="text/css" href='<%= ResolveUrl("~/js/jquery-ui.css") %>' rel="stylesheet" />--%>
    <link type="text/css" href="../js/jquery-ui.css" rel="stylesheet" />
    <style type="text/css">
        .modal {
            z-index: 100002 !important; /* Or higher than ModalPopupExtender (usually 10000) */
        }

        .modal-backdrop {
            z-index: 100000 !important; /* Also above ASP.NET modal backdrop */
        }
    </style>
    <script type="text/javascript" language="javascript" id="cal1x">
        document.write(getCalendarStyles());
        var cal1x = new CalendarPopup("testdiv1");
        cal1x.showNavigationDropdowns();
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
            if (id == 'testdiv1' || id == 'anchor1x' || id == 'anchor2x' || id == 'anchor3x' || id == 'anchor4x')
                document.getElementById('testdiv1').style.display = 'block';
            else
                document.getElementById('testdiv1').style.display = 'none';
        });
        window.addEventListener('beforeunload', function (event) {
            document.getElementById('testdiv1').style.display = 'none';
        });
    </script>
    <script>
        $("input").on("change", function () {
            alert(1);
            this.setAttribute(
                "data-date",
                moment(this.value, "YYYY-MM-DD")
                    .format(this.getAttribute("data-date-format"))
            )
        }).trigger("change")
    </script>
    <script type="text/javascript">
        function positionTestDiv(type) {
            var txtDOB;
            if (type == "PS") {
                txtDOB = document.getElementById('<%= Txt_PolicyStartDate.ClientID %>');
            }
            else if (type == "PE") {
                txtDOB = document.getElementById('<%= Txt_PolicyEndDate.ClientID %>');
            }
            else if (type == "ES") {
                txtDOB = document.getElementById('<%= Txt_EnrollmentStartDate.ClientID %>');
            }
            else if (type == "ED") {
                txtDOB = document.getElementById('<%= Txt_EnrollmentEndDate.ClientID %>');
            }

            var testDiv = document.getElementById('testdiv1');
            var rect = txtDOB.getBoundingClientRect();
            //var scrollTop = window.pageYOffset || document.documentElement.scrollTop;
            //var scrollLeft = window.pageXOffset || document.documentElement.scrollLeft;
            testDiv.style.top = (rect.top) - 120 + 'px';
            testDiv.style.left = (rect.left) - 150 + 'px';
            testDiv.style.visibility = 'visible';
        }
    </script>
    <%--<script type="text/javascript">
        Sys.Application.add_load(function () {
            var input = $("#ctl00_CPB_Txt_PolicyStartDate");

            // Only initialize once
            if (!input.hasClass("hasDatepicker")) {
                input.datepicker({
                    changeMonth: true,
                    changeYear: true,
                    dateFormat: "dd/mm/yy",
                    minDate: -5,
                    yearRange: "-100:+0"
                });
            }
        });
    </script>--%>
    <%--<script type="text/javascript">
        $(function () {
            $("#<%= Txt_PolicyStartDate.ClientID %>").datepicker({
                buttonImage: "../images/calendar.jpg",
                changeMonth: true,
                changeYear: true,
                dateFormat: "dd/mm/yy",
                minDate: -5,
                yearRange: "-100:+0"
            });

            $(".date_format").not("#<%= Txt_PolicyStartDate.ClientID %>").datepicker({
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
        function updateMinDate(isChecked) {
            var minDate = isChecked ? -30 : -5;

            $("#<%= Txt_PolicyStartDate.ClientID %>").datepicker("destroy");

            $("#<%= Txt_PolicyStartDate.ClientID %>").datepicker({
                buttonImage: "../images/calendar.jpg",
                changeMonth: true,
                changeYear: true,
                dateFormat: "dd/mm/yy",
                minDate: minDate,
                yearRange: "-100:+0"
            });
        }
    </script>--%>
    <script type="text/javascript" language="javascript">
        function NumValidate(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            var returnValue = false;
            if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8))
                returnValue = true;
            if (navigator.appName.indexOf('Microsoft') != -1)
                window.event.returnValue = returnValue;
            return returnValue;
        }
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            var gridView = $get('<%= this.GV_PolicyMaster.ClientID %>');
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
            //$('#alertModal').css("z-index", "12000");
            //$('.modal-backdrop').css("z-index", "11000");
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <%--<header class="navbar navbar-default navbar-fixed-top input-group-row" style="margin-top: 50px; padding-bottom: 0px !important;">
        <div class="form-header-navbar" style="text-align: center; align-self: end; width: 10%; border-bottom-right-radius: 50px;">
          &nbsp;
            <asp:ImageButton ID="Btn_HeaderRefresh" runat="server" ToolTip="Click here for refresh the page" Style="cursor: pointer;" ImageUrl="~/images/ICONS/Icon-Refresh-40.png" Height="20" />
        </div>
        <div style="background: #f6f6f6; width: 90%;">
            <div class="formheader-mizoram">BIS Policy configuration</div>
        </div>
    </header>--%>
    <br />
                     <div class="card-header text-center d-flex justify-content-center align-items-center gap-2">
    <span>BIS Policy Configuration </span>
    
</div>
   
    <!-- Your page content goes here -->
    <div class="bodydiv" data-spy="scroll" data-target=".navbar" data-offset="100">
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
        <asp:UpdatePanel ID="Upl_PolicyDetails" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div id="Div_PolicyDetails" runat="server" class="container-fluid card">
                   <%-- <div class="card-header">
                        <a>Policy Details</a>
                    </div>--%>
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-12 text-align-right">
                                <asp:Button ID="Btn_NewPolicy" runat="server" Text="Create New Policy" CssClass="btn btn-primary btn-sm" OnClick="Btn_NewPolicy_Click" />
                            </div>
                        </div>
                        <div class="row" style="overflow-x: auto !important; max-height: 200px; overflow-y: scroll;">
                            <asp:GridView ID="GV_PolicyMaster" runat="server" Width="100%" CssClass="custom-grid display" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                CaptionAlign="Left" OnRowCommand="GV_PolicyMaster_RowCommand" OnRowDataBound="GV_PolicyMaster_RowDataBound"
                                DataKeyNames="POLICY_CODE,POLICY_NAME,POLICY_YEAR,POLICY_STARTDATE,POLICY_ENDDATE,POLICY_STATUS,POLICY_STATUS_TEXT,ENROLLMENT_STARTDATE,ENROLLMENT_ENDDATE,CREATED_ON,CREATED_BY,MODIFIED_ON,MODIFIED_BY">
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            SN
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:ButtonField CommandName="View" DataTextField="POLICY_CODE" HeaderText="Policy Code" ButtonType="Link" ControlStyle-Font-Underline="true" />
                                    <asp:BoundField DataField="POLICY_NAME" HeaderText="Policy Name"></asp:BoundField>
                                    <asp:BoundField DataField="POLICY_YEAR" HeaderText="Policy Year"></asp:BoundField>
                                    <asp:BoundField DataField="POLICY_STARTDATE" HeaderText="Policy Start Date"></asp:BoundField>
                                    <asp:BoundField DataField="POLICY_ENDDATE" HeaderText="Policy End Date"></asp:BoundField>
                                    <asp:BoundField DataField="POLICY_STATUS_TEXT" HeaderText="Policy Status"></asp:BoundField>
                                    <asp:BoundField DataField="ENROLLMENT_STARTDATE" HeaderText="Enrollment Start Date"></asp:BoundField>
                                    <asp:BoundField DataField="ENROLLMENT_ENDDATE" HeaderText="Enrollment End Date"></asp:BoundField>
                                    <asp:ButtonField CommandName="UpdateDetails" Text="Update" HeaderText="Update Policy" ButtonType="Image" ImageUrl="~/images/ICONS/Icon_eKyc.png" />
                                </Columns>
                                <%--<HeaderStyle CssClass="form-label small" />
                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>

                                   <PagerTemplate>
    <div class="pager">
        <asp:LinkButton ID="lnkFirst" runat="server" CommandName="Page" class="form-label small" CommandArgument="First" Text="«" Font-Bold="true" />
        <asp:LinkButton ID="lnkPrev" runat="server" CommandName="Page" class="form-label small" CommandArgument="Prev" Text="‹" Font-Bold="true" />
        <asp:Label ID="lblPageInfo" runat="server" class="form-label small"
        Text='<%# "Page " + (((GridView)Container.NamingContainer).PageIndex + 1) + " of " + ((GridView)Container.NamingContainer).PageCount %>' />
        <asp:LinkButton ID="lnkNext" runat="server" CommandName="Page" class="form-label small" CommandArgument="Next" Text="›" Font-Bold="true"  />
        <asp:LinkButton ID="lnkLast" runat="server" CommandName="Page" class="form-label small" CommandArgument="Last" Text="»" Font-Bold="true" />
    </div>
</PagerTemplate>
                            </asp:GridView>

                        </div>
                    </div>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="Btn_NewPolicy" />
                <asp:PostBackTrigger ControlID="GV_PolicyMaster" />
            </Triggers>
        </asp:UpdatePanel>
        <asp:UpdatePanel ID="Upl_CreatePolicy" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="true">
            <ContentTemplate>
                <asp:Panel ID="pnlMemberPopup" runat="server" CssClass="modelpopup w-75" HorizontalAlign="Left" Style="max-height: 550px; overflow-y: auto; z-index: 11000 !important;">
                    <asp:Button ID="btnDummyShowPopup" runat="server" Style="display: none;" />
                    <div id="Div_MemberDtls_PopUp" runat="server" class="modal-dialog ">
                        <div class="modal-content">
                                                 <div class="card-header text-center d-flex justify-content-center align-items-center gap-2">
    <span>Create / Update Policy</span>
    
</div>
                            <div class="modal-body">
                                <div class="row">
                                    <!-- Policy Code -->
                                    <div class="col-sm-3">
                                        <label for="txtPolicyCode" class="form-label small">Policy Code</label>
                                        <asp:TextBox ID="txtPolicyCode" runat="server" MaxLength="10" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <!-- Policy Name -->
                                    <div class="col-sm-3">
                                        <label for="txtPolicyName" class="form-label small">Policy Name</label>
                                        <asp:TextBox ID="txtPolicyName" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                    </div>
                                    <!-- Policy Year -->
                                    <div class="col-sm-3">
                                        <label for="DdlPolicyYear" class="form-label small">Policy Year</label>
                                        <asp:DropDownList ID="DdlPolicyYear" runat="server" CssClass="form-select small"></asp:DropDownList>
                                    </div>
                                    <!-- Policy Status -->
                                    <div class="col-sm-3">
                                        <label for="ddlPolicyStatus" class="form-label small">Policy Status</label>
                                        <asp:DropDownList ID="ddlPolicyStatus" runat="server" CssClass="form-select small">
                                            <asp:ListItem Text="Select" Value="0" />
                                            <asp:ListItem Text="Active" Value="1" />
                                            <asp:ListItem Text="Inactive" Value="2" />
                                        </asp:DropDownList>
                                    </div>
                                    <!--Remarks -->
                                    <div class="col-sm-3" style="display: none;">
                                        <label for="Txt_Remarks" class="form-label small">Remarks</label>
                                        <div class="d-flex">
                                            <asp:TextBox ID="Txt_Remarks" runat="server" CssClass="form-control small" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row mt-3">
                                    <!-- Enrollment Start Date -->
                                    <div class="col-sm-3">
                                        <label for="txtEnrollmentStartDate" class="form-label small">Enrollment Start Date</label>
                                        <div class="d-flex">
                                            <asp:TextBox ID="Txt_EnrollmentStartDate" runat="server" CssClass="date_format form-control small" />
                                            <a id="anchor3x" onclick="cal1x.select(document.getElementById('<%=Txt_EnrollmentStartDate.ClientID%>'),'anchor2x','dd/MM/yyyy');positionTestDiv('ES'); return false;">
                                                <img alt="" src="../images/calendar.jpg" style="width: 25px; height: 25px;" /></a>
                                        </div>
                                        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff; z-index: 9999;" ondeactivate='date1()'></div>
                                    </div>
                                    <!-- Enrollment End Date -->
                                    <div class="col-sm-3">
                                        <label for="txtEnrollmentEndDate" class="form-label small">Enrollment End Date</label>
                                        <div class="d-flex">
                                            <asp:TextBox ID="Txt_EnrollmentEndDate" runat="server" CssClass="date_format form-control small" />
                                            <a id="anchor4x" onclick="cal1x.select(document.getElementById('<%=Txt_EnrollmentEndDate.ClientID%>'),'anchor2x','dd/MM/yyyy');positionTestDiv('ED'); return false;">
                                                <img alt="" src="../images/calendar.jpg" style="width: 25px; height: 25px;" /></a>
                                        </div>
                                    </div>
                                    <!-- Policy Start Date -->
                                    <div class="col-sm-3">
                                        <label for="txtPolicyStartDate" class="form-label small">Policy Start Date</label>
                                        <div class="d-flex">
                                            <asp:TextBox ID="Txt_PolicyStartDate" runat="server" CssClass="date_format form-control small" />
                                            <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=Txt_PolicyStartDate.ClientID%>'),'anchor2x','dd/MM/yyyy');positionTestDiv('PS'); return false;">
                                                <img alt="" src="../images/calendar.jpg" style="width: 25px; height: 25px;" /></a>
                                        </div>
                                    </div>
                                    <!-- Policy End Date -->
                                    <div class="col-sm-3">
                                        <label for="txtPolicyEndDate" class="form-label small">Policy End Date</label>
                                        <div class="d-flex">
                                            <asp:TextBox ID="Txt_PolicyEndDate" runat="server" CssClass="date_format form-control small" />
                                            <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=Txt_PolicyEndDate.ClientID%>'),'anchor2x','dd/MM/yyyy');positionTestDiv('PE'); return false;">
                                                <img alt="" src="../images/calendar.jpg" style="width: 25px; height: 25px;" /></a>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:GridView ID="gvPolicyPricing" runat="server" AutoGenerateColumns="False" CssClass="gridView-small" DataKeyNames="Period_ID,Type_ID">
                                            <Columns>
                                                <asp:TemplateField HeaderText="S.No">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Period" DataField="Period" />
                                                <asp:BoundField HeaderText="Type" DataField="Type" />
                                                <asp:TemplateField HeaderText="Main Price">
                                                    <ItemTemplate>
                                                        <asp:HiddenField ID="HdnPricingID" runat="server" Value='<%# Bind("PRICING_ID") %>' />
                                                        <asp:TextBox ID="txtMainPrice" runat="server" CssClass="form-control small" Text='<%# Bind("MainPrice") %>' onkeypress="return NumValidate(event);" MaxLength="10"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="New Beneficiary / Lapsed Policies">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtBeneficiaryPrice" runat="server" CssClass="form-control small" Text='<%# Bind("BeneficiaryPrice") %>' onkeypress="return NumValidate(event);" MaxLength="10"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Registered User Renewal">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtRenewalPrice" runat="server" CssClass="form-control small" Text='<%# Bind("RenewalPrice") %>' onkeypress="return NumValidate(event);" MaxLength="10"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12 text-align-center">
                                        <asp:Button ID="Btn_CreatePolicy" runat="server" Text="Create" CssClass="btn btn-primary btn-sm" UseSubmitBehavior="false" OnClick="Btn_CreatePolicy_Click" />
                                        <asp:Button ID="Btn_ClosePopup" runat="server" Text="Close" CssClass="btn btn-secondary btn-sm" OnClick="Btn_ClosePopup_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
                <ajaxToolkit:ModalPopupExtender ID="MemberBasicDetailsPopExtender"
                    runat="server"
                    TargetControlID="btnDummyShowPopup" CancelControlID="Btn_ClosePopup"
                    PopupControlID="pnlMemberPopup"
                    BackgroundCssClass="modalBackground" />
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="Btn_CreatePolicy" />
                <asp:PostBackTrigger ControlID="Btn_ClosePopup" />
            </Triggers>
        </asp:UpdatePanel>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_PolicyDetails" runat="server" TargetControlID="Upl_PolicyDetails">
            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
<OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
        </ajaxToolkit:UpdatePanelAnimationExtender>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="Upae_CreatePolicy" runat="server" TargetControlID="Upl_CreatePolicy">
            <Animations><OnUpdating><Parallel duration="0"><ScriptAction Script="onUpdating();" /></Parallel></OnUpdating>
<OnUpdated><Parallel duration="0"><ScriptAction Script="onUpdated();" /></Parallel></OnUpdated></Animations>
        </ajaxToolkit:UpdatePanelAnimationExtender>

    </div>
</asp:Content>
