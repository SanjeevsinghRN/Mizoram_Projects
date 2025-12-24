<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Stage6.aspx.cs"
    Inherits="HospEmpanel_Stage6" MaintainScrollPositionOnPostback="true" EnableEventValidation="false" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Entity Empanellment Management </title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="../hConnect/ajaxtabs/tabcontent.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
    <script src="../jquery-1.6.2.min.js" type="text/javascript"></script>
    <script src="../jquery-ui-1.8.16.custom.min.js" type="text/javascript"></script>
    <style>
        .form-label,
        .gridView tr td,
        .form-control,
        .form-select,
        .btn,
        .headerContent2 {
            font-size: 0.9rem !important;
        }

        a {
            color: #8B58C1;
            text-decoration: none;
        }

        .gridView tbody tr th {
            color: #8B58C1;
        }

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

    <script type="text/javascript" language="javascript">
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
    </script>

    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 450;
            var y = 500;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }

        function validateApplicantForm() {
            var dept = document.getElementById("DdlApplicantDepartment");
            var name = document.getElementById("TxtApplicantName");
            var email = document.getElementById("TxtApplicantEmail");
            var telephone = document.getElementById("TxtApplicantTelephone");
            var mobile = document.getElementById("TxtApplicantMobile");

            if (dept && dept.value === "0") {
                alert("Please select a Department.");
                dept.focus();
                return false;
            }

            if (name && name.value.trim() === "") {
                alert("Applicant Name is required.");
                name.focus();
                return false;
            }

            if (email && email.value.trim() === "") {
                alert("Email ID is required.");
                email.focus();
                return false;
            }

            if (telephone && telephone.value.trim() === "") {
                alert("Telephone Number is required.");
                telephone.focus();
                return false;
            }

            if (mobile && mobile.value.trim() === "") {
                alert("Mobile Number is required.");
                mobile.focus();
                return false;
            }

            var mobileNumber = mobile.value.trim();
            var mobileRegex = /^[6-9]\d{9}$/;
            if (!mobileRegex.test(mobileNumber)) {
                alert("Please enter a valid 10-digit mobile number starting with 6, 7, 8, or 9.");
                mobile.focus();
                return false;
            }

            return true;
        }

        function onClientValidateAndShowPopup() {
            if (validateApplicantForm()) {
                onUpdating();
                return true;
            }
            return false;
        }

    </script>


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

        function TelValidate(eventRef, inputRef) {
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

    </script>

</head>

<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" onunload="window.history.forward(1);">
    <form id="form1" runat="server" autocomplete="off">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
        </ajaxToolkit:ToolkitScriptManager>
        <%--<div style="width: 100%; text-align: center;">
            <img alt="" height="50px" src="http://cmchistn.com/img/logo.jpg" id="hconlogo1" />
        </div>--%>
        <div id="divmessage" runat="server" style="width: 100%">
            <input type="hidden" runat="server" id="Hidden1" />
            <asp:Label ID="lblAuthApplicant" runat="server" CssClass="form-label small"></asp:Label>
            <asp:HiddenField ID="hidApplicantInfo" runat="server"></asp:HiddenField>
        </div>
        <div class="form-header" id="myHeader">
            <div class="text-start">
                <span id="refno" runat="server" style="font-size: 15px; font-weight: bold;"></span>
            </div>
            <div class="flex-grow-1 text-center">
                <h6 class="mb-0">Health Care Provider Empanelment Request</h6>
            </div>
        </div>
        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()'></div>
        <div class="container-fluid">
            <div id="accordion1">
                <%--<div id="Div_SpecialityDetails" class="card">--%>
                <div class="card-header">
                    <a data-bs-toggle="collapse" href="#collapse1">Authorized Applicant Information</a>
                </div>
                <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="DdlApplicantDepartment" class="form-label small">Department<sup style="color: red">*</sup></label>
                                <asp:DropDownList CssClass="form-select" ID="DdlApplicantDepartment" runat="server" OnSelectedIndexChanged="DdlApplicantDepartment_SelectedIndexChanged"
                                    AutoPostBack="true">
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="TxtApplicantName" class="form-label small">Applicant Name<sup style="color: red">*</sup></label>
                                <asp:TextBox ID="TxtApplicantName" runat="server" MaxLength="50" CssClass="form-control" onkeypress="return AllowOnlyAlphabets(event);"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="ApplicantJobRole" class="form-label small">Job Role</label>
                                <%--<asp:TextBox ID="TxtApplicantJobRole" runat="server" MaxLength="50" Width="98%"></asp:TextBox>--%>
                                <asp:UpdatePanel ID="ApplicantJobRole" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:DropDownList CssClass="form-select" ID="ddlApplicantJobRole" runat="server">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="DdlApplicantDepartment" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-sm-3">
                                <label for="TxtApplicantEmail" class="form-label small">Email ID<sup style="color: red">*</sup></label>
                                <asp:TextBox ID="TxtApplicantEmail" runat="server" MaxLength="100" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-sm-3">
                                <label for="TxtApplicantTelephone" class="form-label small">Telephone Number<sup style="color: red">*</sup></label>
                                <asp:TextBox ID="TxtApplicantTelephone" runat="server" MaxLength="15" CssClass="form-control" onkeypress="return TelValidate(event, this);" OnPaste="javascript:return false;"
                                    ondragstart="return false" draggable="false" ondrop="filterOnDragDrop(event);"
                                    ondragenter="filterOnDragDrop(event);" ondragover="filterOnDragDrop(event);"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="TxtApplicantFax" class="form-label small">Fax Number</label>
                                <asp:TextBox ID="TxtApplicantFax" runat="server" MaxLength="15" CssClass="form-control" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;" ondragstart="return false"
                                    draggable="false" ondrop="filterOnDragDrop(event);" ondragenter="filterOnDragDrop(event);"
                                    ondragover="filterOnDragDrop(event);"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="TxtApplicantMobile" class="form-label small">Mobile Number<sup style="color: red">*</sup></label>
                                <asp:TextBox ID="TxtApplicantMobile" runat="server" MaxLength="10" CssClass="form-control" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;" ondragstart="return false"
                                    draggable="false" ondrop="filterOnDragDrop(event);" ondragenter="filterOnDragDrop(event);"
                                    ondragover="filterOnDragDrop(event);"></asp:TextBox>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small"></label>
                            </div>
                        </div>
                    </div>
                    <%--</div>--%>
                </div>
            </div>
            <br />
            <div class="row">
                <div class="col-sm-12 text-center">
                    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-primary btn-sm" OnClick="btnBack_Click" OnClientClick="onUpdating()" />
                    <asp:Button ID="btnAuthApplicant" runat="server" Text="Save & Next" CssClass="btn btn-primary btn-sm" OnClick="btnAuthApplicant_Click" OnClientClick="return onClientValidateAndShowPopup()" />
                </div>
            </div>
            <br />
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
        <div >
            <br />
            <br />
        </div>
    </form>
</body>
</html>
