<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Stage3.aspx.cs"
    Inherits="HospEmpanel_Stage3" MaintainScrollPositionOnPostback="true" EnableEventValidation="false" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Entity Empanellment Management </title>
    <%--    <link rel="stylesheet" href="../stylesync.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
            <link type="text/css" href="../jquery-ui-1.8.16.custom.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />--%>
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

    <style type="text/css">
        .form-label,
        .gridView tr td,
        .form-control,
        .form-select,
        .btn {
            font-size: 0.9rem !important;
        }

        body .card .card-header a {
            font-size: 0.9rem !important;
            font-weight: bold !important;
            display: flex !important;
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

        .form-label small {
            background: linear-gradient(98deg, #6d4fb3 0%, #165FC7 100%);
            padding: 8px 16px;
            color: #fff;
            border-radius: 6px;
            display: inline-flex;
            justify-content: center;
            align-items: center;
            min-height: 30px;
            font-size: 0.875rem;
            margin-right: 10px;
        }

        .nav-link {
            color: #8B58C1;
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



    </script>
    <script type="text/javascript">

        function validateBtnSpecialistInfo_ClientSide() {
            //const specialCharPattern = /[~!@#$%^&*()+={ }\[\]|\\:;"'<>,?\/]/;
            const specialCharPattern = /[~!@#$%^&*()+={}\[\]|\\:;"'<>,?\/]/;

            const ddlSpeciality = document.getElementById("DdlSpeciality");
            if (ddlSpeciality.selectedIndex < 1) {
                showError("Please Select Speciality.");
                return false;
            }

            const criteriaRows = document.querySelectorAll("#GV_SpecialityCriteria tr");
            if (criteriaRows.length > 1) {
                let criteriaSelected = false;
                criteriaRows.forEach(row => {
                    const radios = row.querySelectorAll("input[type=radio]");
                    if (radios.length > 0 && Array.from(radios).some(r => r.checked)) {
                        criteriaSelected = true;
                    }
                });
                if (!criteriaSelected) {
                    showError("Please Enter Minimum One Criteria Details.");
                    return false;
                }
            }

            let hasUnit = false;

            for (let i = 1; i <= 7; i++) {
                const gridHasData = Array.from(document.querySelectorAll(`#GridView${i} select[name*=ddlDesignation]`))
                    .some(select => select.selectedIndex > 0);

                if (gridHasData) {
                    hasUnit = true;
                    if (!validateGridUnit(`GridView${i}`, specialCharPattern, i)) {
                        return false;
                    }
                }
            }

            if (!hasUnit) {
                showError("Please Enter Minimum One Unit Details.");
                return false;
            }

            let hasProcedure = false;
            document.querySelectorAll("#GV_SpecialityProc input[type=checkbox]").forEach(chk => {
                if (chk.checked) hasProcedure = true;
            });
            if (!hasProcedure) {
                showError("Please Enter Minimum One Procedure Details.");
                return false;
            }

            if (document.getElementById("chkICU").checked) {
                const icu1HasData = Array.from(document.querySelectorAll("#GV_ICU1 input[name*=txtName]"))
                    .some(input => input.value.trim().length > 0);
                const icu2HasData = Array.from(document.querySelectorAll("#GV_ICU2 input[name*=txtName]"))
                    .some(input => input.value.trim().length > 0);

                if (!icu1HasData && !icu2HasData) {
                    showError("Please Enter Minimum One ICU Details in either ICU - Intensivist or ICU - Staff.");
                    return false;
                }

                // Validate only the filled ICU grid
                if (icu1HasData && !validateICUGrid("GV_ICU1", specialCharPattern, "ICU - Intensivist")) return false;
                if (icu2HasData && !validateICUGrid("GV_ICU2", specialCharPattern, "ICU - Staff")) return false;

                // If any ICU grid has data, validate uploaded documents
                if ((icu1HasData || icu2HasData) && !validateUploadedDocuments()) return false;
            }
            else {
                return validateUploadedDocuments();
            }

            onUpdating();
            return true;
        }

        function showError(msg) {
            alert(msg);
        }

        function validateGridUnit(gridId, pattern, unitIndex) {
            const rows = document.querySelectorAll(`#${gridId} tr`);
            let rowNo = 0;
            for (const row of rows) {
                const desg = row.querySelector("select[name*=ddlDesignation]");
                const name = row.querySelector("input[name*=txtName]");
                const reg = row.querySelector("input[name*=txtRegNo]");
                const qual = row.querySelector("input[name*=txtQualification]");
                const other = row.querySelector("input[name*=txtOtherHosp]");
                const fileUpload = row.querySelector("input[type='file'][id*=fbDocument1]");

                if (name && name.value.trim().length > 0 && desg && desg.selectedIndex === -1) {
                    showError(`Please enter Name for row ${rowNo} Unit-${unitIndex}.`);
                    return false;
                }

                if (desg && desg.selectedIndex !== -1) {
                    if (!name || name.value.trim() === "") {
                        showError(`Please enter Name for row ${rowNo} Unit-${unitIndex}.`);
                        return false;
                    }
                    if (!reg || reg.value.trim() === "") {
                        showError(`Please enter RegNo for row ${rowNo} Unit-${unitIndex}.`);
                        return false;
                    }
                    if (!qual || qual.value.trim() === "") {
                        showError(`Please enter Qualification for row ${rowNo} Unit-${unitIndex}.`);
                        return false;
                    }
                }

                if (name && name.value.trim().length > 0 && pattern.test(name.value.trim())) {
                    showError(`Invalid characters in Name ${rowNo} Unit-${unitIndex}.`);
                    return false;
                }

                if (reg && reg.value.trim().length > 0 && pattern.test(reg.value.trim())) {
                    showError(`Invalid characters in RegNo ${rowNo} Unit-${unitIndex}.`);
                    return false;
                }

                if (qual && qual.value.trim().length > 0 && pattern.test(qual.value.trim())) {
                    showError(`Invalid characters in Qualification ${rowNo} Unit-${unitIndex}.`);
                    return false;
                }

                if (other && other.value.trim().length > 0 && pattern.test(other.value.trim())) {
                    //showError(`Invalid characters in other practicing hospitals ${rowNo} Unit-${unitIndex}.`);
                    //return false;
                }

                if (fileUpload && fileUpload.value) {
                    const fileName = fileUpload.value.toLowerCase();
                    const validExtensions = /\.(pdf|jpg|jpeg)$/;
                    if (!validExtensions.test(fileName)) {
                        showError(`Invalid file type in row ${rowNo} Unit-${unitIndex}. Only PDF, JPG, JPEG are allowed.`);
                        return false;
                    }
                }

                rowNo++;
            }
            return true;
        }

        function validateICUGrid(gridId, pattern, label) {
            const rows = document.querySelectorAll(`#${gridId} tr`);
            let rowNo = 0;
            for (const row of rows) {
                const name = row.querySelector("input[name*=txtName]");
                const reg = row.querySelector("input[name*=txtRegNo]");
                const qual = row.querySelector("input[name*=txtQualification]");
                const other = row.querySelector("input[name*=txtOtherHosp]");
                const fileUpload = row.querySelector("input[type='file'][id*=fbDocument1]");

                // Check if all fields are empty - then skip validation for this row
                const allEmpty =
                    (!name || name.value.trim() === "") &&
                    (!reg || reg.value.trim() === "") &&
                    (!qual || qual.value.trim() === "") &&
                    (!other || other.value.trim() === "");

                if (allEmpty) {
                    // skip validation for empty rows
                    rowNo++;
                    continue;
                }

                // If any field is filled, all mandatory fields must be filled
                if (!name || name.value.trim() === "") {
                    showError(`Please enter Name in row ${rowNo} of ${label}.`);
                    return false;
                }
                if (!reg || reg.value.trim() === "") {
                    showError(`Please enter RegNo in row ${rowNo} of ${label}.`);
                    return false;
                }
                if (!qual || qual.value.trim() === "") {
                    showError(`Please enter Qualification in row ${rowNo} of ${label}.`);
                    return false;
                }
                // Assuming 'Other practicing hospitals' is optional, skip mandatory check here.
                // If mandatory, uncomment below:
                // if (!other || other.value.trim() === "") {
                //     showError(`Please enter Other practicing hospitals in row ${rowNo} of ${label}.`);
                //     return false;
                // }
                if (fileUpload && fileUpload.value) {
                    const fileName = fileUpload.value.toLowerCase();
                    const validExtensions = /\.(pdf|jpg|jpeg)$/;
                    if (!validExtensions.test(fileName)) {
                        showError(`Invalid file type in row ${rowNo} of ${label}. Only PDF, JPG, JPEG are allowed.`);
                        return false;
                    }
                }


                // Now validate invalid characters
                if (name && pattern.test(name.value.trim())) {
                    showError(`Invalid characters in Name in row ${rowNo} of ${label}.`);
                    return false;
                }
                if (reg && pattern.test(reg.value.trim())) {
                    showError(`Invalid characters in RegNo in row ${rowNo} of ${label}.`);
                    return false;
                }
                if (qual && pattern.test(qual.value.trim())) {
                    showError(`Invalid characters in Qualification in row ${rowNo} of ${label}.`);
                    return false;
                }
                if (other != null) {
                    //showError(`Invalid characters in Other practicing hospitals in row ${rowNo} of ${label}.`);
                    //return false;
                }
                if (fileUpload && fileUpload.value) {
                    const fileName = fileUpload.value.toLowerCase();
                    const validExtensions = /\.(pdf|jpg|jpeg)$/;
                    if (!validExtensions.test(fileName)) {
                        showError(`Invalid file type in row ${rowNo} of ${label}. Only PDF, JPG, JPEG are allowed.`);
                        return false;
                    }
                }
                rowNo++;
            }
            return true;
        }

        function validateUploadedDocuments() {
            const allowedExtensions = ['pdf', 'jpg', 'jpeg'];

            const fileInputIds = [
        '<%= FileUpload1.ClientID %>',
        '<%= FileUpload2.ClientID %>',
        '<%= FileUpload3.ClientID %>',
        '<%= FileUpload4.ClientID %>',
        '<%= FileUpload5.ClientID %>'
            ];

            const linkButtonIds = [
        '<%= lblFileUpload1.ClientID %>',
        '<%= lblFileUpload2.ClientID %>',
        '<%= lblFileUpload3.ClientID %>',
        '<%= lblFileUpload4.ClientID %>',
                '<%= lblFileUpload5.ClientID %>'
            ];

            let hasValidFile = false;

            for (let i = 0; i < fileInputIds.length; i++) {
                const fileInput = document.getElementById(fileInputIds[i]);
                const linkButton = document.getElementById(linkButtonIds[i]);

                if (fileInput && fileInput.value) {
                    const fileName = fileInput.value.toLowerCase();
                    const extension = fileName.substring(fileName.lastIndexOf('.') + 1);
                    if (allowedExtensions.includes(extension)) {
                        hasValidFile = true;
                        break;
                    } else {
                        alert('Please upload Valid file of type PDF, JPG, or JPEG.');
                        return false;
                    }
                } else if (linkButton && linkButton.innerText.trim() !== "") {
                    hasValidFile = true;
                    break;
                }
            }

            if (!hasValidFile) {
                alert('Please upload at least one file of type PDF, JPG, or JPEG in Documents tab.');
                return false;
            }

            return true;
        }

        function validateSpecialitySelection() {
            var ddl = document.getElementById('<%= DdlSpeciality.ClientID %>');
            if (!ddl || ddl.value == "0") {
                alert('Please Select Speciality for Downloading Documents based on Speciality.');
                return false; // Stops postback
            }
            return true; // Allows postback
        }

        function validateAlphanumeric(input) {
            const regex = /^[a-zA-Z0-9 ]+$/;
            if (!regex.test(input.value)) {
                alert("Only alphanumeric characters are allowed.");
                input.value = "";
                input.focus();
            }
        }
    </script>

</head>

<%--<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" onunload="window.history.forward(1);">--%>

<body ondragstart="return false" draggable="false" onload="if (top !== self && typeof parent.resizeCaller === 'function') { parent.resizeCaller(); }" onunload="window.history.forward(1);">
    <form id="form1" runat="server" autocomplete="off">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
        </ajaxToolkit:ToolkitScriptManager>
        <%--<div style="width: 100%; text-align: center;">
            <img alt="" height="50px" src="http://cmchistn.com/img/logo.jpg" id="hconlogo1" />
        </div>--%>
        <%--<a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>--%>
        <input type="hidden" runat="server" id="hidSecDetail" />
        <%--<div id="divmessage" runat="server" style="width: 100%">
            <asp:Label ID="LblSpecialityDetails" runat="server" CssClass="form-label small"></asp:Label>
        </div>--%>
        <div class="form-header" id="myHeader">
            <div class="text-start">
                <span id="refno" runat="server" style="font-size: 15px; font-weight: bold;"></span>
            </div>
            <div class="flex-grow-1 text-center">
                <h6 class="mb-0">Health Care Provider Empanelment Request</h6>
            </div>
        </div>
        <%--<div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()'></div>--%>
        <div class="container-fluid">
            <div id="accordion1">
                <div id="Div_SpecialityDetails" class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Specialists Details</a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-12">
                                    <a href="Speciality wise Checklist.pdf" target="_blank" class="btn-label small">Please read the Check list before updating the below details</a>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="DdlSpeciality" class="form-label small">Speciality<sup style="color: red">*</sup></label>
                                        <asp:DropDownList ID="DdlSpeciality" runat="server" CssClass="form-select small" OnSelectedIndexChanged="DdlSpeciality_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small"></label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small"></label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small"></label>
                                    </div>
                                </div>
                                <div id="tblHOD" runat="server">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtSpecialistName" class="form-label small">HOD Name<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtSpecialistName" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtSpecialistRegNo" class="form-label small">HOD Registration No.<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtSpecialistRegNo" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtSpecialistQualification" class="form-label small">HOD Qualification</label>
                                            <asp:TextBox ID="TxtSpecialistQualification" runat="server" CssClass="form-control small"> </asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small"></label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="TxtSpecialistYears" class="form-label small">Experience Years</label>
                                            <asp:TextBox ID="TxtSpecialistYears" runat="server" MaxLength="2" CssClass="form-control small" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtSpecialistNoCases" class="form-label small">#Cases handled</label>
                                            <asp:TextBox ID="TxtSpecialistNoCases" runat="server" MaxLength="10" CssClass="form-control small" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="DDlContractType" class="form-label small">Contract Type</label>
                                            <asp:DropDownList ID="DDlContractType" runat="server" CssClass="form-select small"></asp:DropDownList>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="TxtSpecialistMobile" class="form-label small">Mobile Number<sup style="color: red">*</sup></label>
                                            <asp:TextBox ID="TxtSpecialistMobile" runat="server" MaxLength="10" CssClass="form-control small" onkeypress="return NumValidate(event);" OnPaste="javascript:return false;"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <label for="txtSpecialistOtherPracticingHospitals" class="form-label small">Other practicing hospitals</label>
                                            <asp:TextBox ID="txtSpecialistOtherPracticingHospitals" runat="server" MaxLength="10" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="SpecialistCertificate" class="form-label small">Registration/Speciality Certificate <sup style="color: red">*</sup></label>
                                            <asp:FileUpload ID="SpecialistCertificate" runat="server" CssClass="form-control small" /><br />
                                            <asp:LinkButton ID="LblSpecialistCertificate" runat="server" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="txtSpecialistRemarks" class="form-label small">Remarks</label>
                                            <asp:TextBox ID="txtSpecialistRemarks" runat="server" MaxLength="10" CssClass="form-control small"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3">
                                            <label for="" class="form-label small"></label>
                                        </div>
                                    </div>
                                </div>
                                <ul id="searchtab" runat="server" class="nav nav-tabs small" role="tablist">
                                    <li id="liCriteria" runat="server" class="nav-item">
                                        <a id="aCriteria" runat="server" class="nav-link active" data-bs-toggle="tab" href="#searchtab1">Criteria</a>
                                    </li>
                                    <li id="liUnit" runat="server" class="nav-item">
                                        <a id="aUnit" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab2">Unit</a>
                                    </li>
                                    <li id="liProcedure" runat="server" class="nav-item">
                                        <a id="aProcedure" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab3">Procedure</a>
                                    </li>
                                    <li id="liICU" runat="server" class="nav-item">
                                        <a id="aICU" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab4">ICU</a>
                                    </li>
                                    <li id="liDocument" runat="server" class="nav-item">
                                        <a id="aDocument" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab5">Document</a>
                                    </li>
                                </ul>
                                <!-- Tab panes -->
                                <div id="TR_Tabs" class="tab-content" runat="server">
                                    <div id="searchtab1" class="container-fluid tab-pane active" runat="server">
                                        <asp:UpdatePanel ID="UpdatePanel18" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Label ID="lblSpecialityCriteria" runat="server" CssClass="btn-link small" Text="Select Speciality and Proceed"></asp:Label>

                                                <asp:GridView CssClass="custom-grid display" ID="GV_SpecialityCriteria" runat="server" Width="100%"
                                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                                    CaptionAlign="Left" DataKeyNames="CRITERIAID" AllowPaging="false" OnRowDataBound="GV_SpecialityCriteria_RowDataBound">
                                                    <Columns>

                                                        <asp:BoundField DataField="CRITERIA" HeaderText="Criteria" HeaderStyle-Width="40%" />
                                                        <asp:TemplateField HeaderText="Yes / No" HeaderStyle-Width="10%">
                                                            <ItemTemplate>
                                                                <asp:RadioButtonList ID="optCriteria" runat="server" CssClass="form-check small" RepeatDirection="Horizontal">
                                                                    <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                                                    <asp:ListItem Value="No">No</asp:ListItem>
                                                                </asp:RadioButtonList>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Remarks" HeaderStyle-Width="30%">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtCriteriaNumber" runat="server" CssClass="form-control small"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>

                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="DdlSpeciality" EventName="SelectedIndexChanged" />

                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div id="searchtab2" class="container-fluid tab-pane fade" runat="server">
                                        <ul id="searchtab_unit" class="nav nav-tabs small" role="tablist">
                                            <li class="nav-item">
                                                <a id="unit1" runat="server" class="nav-link active" data-bs-toggle="tab" href="#searchtab_U1">Unit 1</a>
                                            </li>
                                            <li class="nav-item">
                                                <a id="unit2" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab_U2">Unit 2</a>
                                            </li>
                                            <li class="nav-item">
                                                <a id="unit3" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab_U3">Unit 3</a>
                                            </li>
                                            <li class="nav-item">
                                                <a id="unit4" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab_U4">Unit 4</a>
                                            </li>
                                            <li class="nav-item">
                                                <a id="unit5" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab_U5">Unit 5</a>
                                            </li>
                                            <li class="nav-item">
                                                <a id="unit6" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab_U6">Unit 6</a>
                                            </li>
                                            <li class="nav-item">
                                                <a id="unit7" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab_U7">Unit 7</a>
                                            </li>
                                        </ul>
                                        <div class="tab-content">
                                            <div id="searchtab_U1" class="container-fluid tab-pane active" runat="server">
                                                <asp:UpdatePanel ID="UpdatePanel19" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:GridView CssClass="custom-grid display" ID="GridView1" runat="server" AutoGenerateColumns="False" OnRowCreated="GV_Unit_RowCreated"
                                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GridView1_RowDeleting" OnRowDataBound="GridView1_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                                            <Columns>
                                                                <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />
                                                                <asp:TemplateField HeaderText="Designation">
                                                                    <ItemTemplate>
                                                                        <asp:DropDownList ID="ddlDesignation" Width="180px" runat="server" CssClass="form-select small" AppendDataBoundItems="true">
                                                                            <asp:ListItem Value="-1">Select Designation</asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Name">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Registration Number">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control small" MaxLength="15" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Qualification">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Other practicing hospitals">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Document">
                                                                    <ItemTemplate>
                                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control small"></asp:FileUpload>
                                                                        <%--                                                                        <asp:Label ID="lbDocument1" runat="server" CssClass="form-label small" Visible="false"></asp:Label>--%>
                                                                        <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                                    </ItemTemplate>
                                                                    <FooterStyle HorizontalAlign="Right" />
                                                                    <FooterTemplate>
                                                                        <asp:Button ID="ButtonAdd" runat="server" CssClass="btn btn-primary btn-sm-gridview" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="Unit1" />
                                                                    </FooterTemplate>
                                                                </asp:TemplateField>
                                                                <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                                            </Columns>
                                                            <%--   <HeaderStyle CssClass="form-label small" />
                                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
                                                        </asp:GridView>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="DdlSpeciality" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </div>
                                            <div id="searchtab_U2" class="container-fluid tab-pane fade" runat="server">
                                                <asp:UpdatePanel ID="UpdatePanel21" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:GridView CssClass="custom-grid display" ID="GridView2" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCreated="GV_Unit_RowCreated"
                                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GridView2_RowDeleting" OnRowDataBound="GridView1_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                                            <Columns>
                                                                <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                                                <asp:TemplateField HeaderText="Designation">
                                                                    <ItemTemplate>
                                                                        <asp:DropDownList ID="ddlDesignation" Width="180px" runat="server" AppendDataBoundItems="true" CssClass="form-select small">
                                                                            <asp:ListItem Value="-1">Select Designation</asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Name">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Registration Number">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control small" MaxLength="15" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Qualification">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="other practicing hospitals">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Document">
                                                                    <ItemTemplate>
                                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control small"></asp:FileUpload>
                                                                        <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                                    </ItemTemplate>
                                                                    <FooterStyle HorizontalAlign="Right" />
                                                                    <FooterTemplate>
                                                                        <asp:Button ID="ButtonAdd" runat="server" CssClass="btn btn-primary btn-sm-gridview" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="Unit2" />
                                                                    </FooterTemplate>
                                                                </asp:TemplateField>
                                                                <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                                            </Columns>
                                                            <%-- <HeaderStyle CssClass="form-label small" />
                                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
                                                        </asp:GridView>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="DdlSpeciality" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </div>
                                            <div id="searchtab_U3" class="container-fluid tab-pane fade" runat="server">
                                                <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:GridView CssClass="custom-grid display" ID="GridView3" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCreated="GV_Unit_RowCreated"
                                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GridView3_RowDeleting" OnRowDataBound="GridView1_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                                            <Columns>
                                                                <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                                                <asp:TemplateField HeaderText="Designation">
                                                                    <ItemTemplate>
                                                                        <asp:DropDownList ID="ddlDesignation" Width="180px" runat="server" AppendDataBoundItems="true" CssClass="form-select small">
                                                                            <asp:ListItem Value="-1">Select Designation</asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Name">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Registration Number">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control small" MaxLength="15" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Qualification">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="other practicing hospitals">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Document">
                                                                    <ItemTemplate>
                                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control small"></asp:FileUpload>
                                                                        <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                                    </ItemTemplate>
                                                                    <FooterStyle HorizontalAlign="Right" />
                                                                    <FooterTemplate>
                                                                        <asp:Button ID="ButtonAdd" runat="server" CssClass="btn btn-primary btn-sm-gridview" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="Unit3" />
                                                                    </FooterTemplate>
                                                                </asp:TemplateField>
                                                                <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                                            </Columns>
                                                            <%-- <HeaderStyle CssClass="form-label small" />
                                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
                                                        </asp:GridView>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="DdlSpeciality" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </div>
                                            <div id="searchtab_U4" class="container-fluid tab-pane fade" runat="server">
                                                <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Always">
                                                    <ContentTemplate>
                                                        <asp:GridView CssClass="custom-grid display" ID="GridView4" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCreated="GV_Unit_RowCreated"
                                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GridView4_RowDeleting" OnRowDataBound="GridView1_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                                            <Columns>
                                                                <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                                                <asp:TemplateField HeaderText="Designation">
                                                                    <ItemTemplate>
                                                                        <asp:DropDownList ID="ddlDesignation" Width="180px" runat="server" AppendDataBoundItems="true" CssClass="form-select small">
                                                                            <asp:ListItem Value="-1">Select Designation</asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Name">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Registration Number">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control small" MaxLength="15" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Qualification">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="other practicing hospitals">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Document">
                                                                    <ItemTemplate>
                                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control small"></asp:FileUpload>
                                                                        <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                                    </ItemTemplate>
                                                                    <FooterStyle HorizontalAlign="Right" />
                                                                    <FooterTemplate>
                                                                        <asp:Button ID="ButtonAdd" runat="server" CssClass="btn btn-primary btn-sm-gridview" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="Unit4" />
                                                                    </FooterTemplate>
                                                                </asp:TemplateField>
                                                                <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                                            </Columns>
                                                            <%--  <HeaderStyle CssClass="form-label small" />
                                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
                                                        </asp:GridView>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="DdlSpeciality" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </div>
                                            <div id="searchtab_U5" class="container-fluid tab-pane fade" runat="server">
                                                <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:GridView CssClass="custom-grid display" ID="GridView5" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCreated="GV_Unit_RowCreated"
                                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GridView5_RowDeleting" OnRowDataBound="GridView1_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                                            <Columns>
                                                                <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                                                <asp:TemplateField HeaderText="Designation">
                                                                    <ItemTemplate>
                                                                        <asp:DropDownList ID="ddlDesignation" Width="180px" runat="server" AppendDataBoundItems="true" CssClass="form-select small">
                                                                            <asp:ListItem Value="-1">Select Designation</asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Name">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Registration Number">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control small" MaxLength="15" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Qualification">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="other practicing hospitals">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Document">
                                                                    <ItemTemplate>
                                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control small"></asp:FileUpload>
                                                                        <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                                    </ItemTemplate>
                                                                    <FooterStyle HorizontalAlign="Right" />
                                                                    <FooterTemplate>
                                                                        <asp:Button ID="ButtonAdd" runat="server" CssClass="btn btn-primary btn-sm-gridview" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="Unit5" />
                                                                    </FooterTemplate>
                                                                </asp:TemplateField>
                                                                <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                                            </Columns>
                                                            <%--  <HeaderStyle CssClass="form-label small" />
                                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
                                                        </asp:GridView>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="DdlSpeciality" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </div>
                                            <div id="searchtab_U6" class="container-fluid tab-pane fade" runat="server">
                                                <asp:UpdatePanel ID="UpdatePanel6" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:GridView CssClass="custom-grid display" ID="GridView6" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCreated="GV_Unit_RowCreated"
                                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GridView6_RowDeleting" OnRowDataBound="GridView1_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                                            <Columns>
                                                                <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                                                <asp:TemplateField HeaderText="Designation">
                                                                    <ItemTemplate>
                                                                        <asp:DropDownList ID="ddlDesignation" Width="180px" runat="server" AppendDataBoundItems="true" CssClass="form-select small">
                                                                            <asp:ListItem Value="-1">Select Designation</asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Name">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Registration Number">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control small" MaxLength="15" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Qualification">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="other practicing hospitals">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Document">
                                                                    <ItemTemplate>
                                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control small"></asp:FileUpload>
                                                                        <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                                    </ItemTemplate>
                                                                    <FooterStyle HorizontalAlign="Right" />
                                                                    <FooterTemplate>
                                                                        <asp:Button ID="ButtonAdd" runat="server" CssClass="btn btn-primary btn-sm-gridview" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="Unit6" />
                                                                    </FooterTemplate>
                                                                </asp:TemplateField>
                                                                <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                                            </Columns>
                                                            <%--<HeaderStyle CssClass="form-label small" />
                                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
                                                        </asp:GridView>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="DdlSpeciality" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </div>
                                            <div id="searchtab_U7" class="container-fluid tab-pane fade" runat="server">
                                                <asp:UpdatePanel ID="UpdatePanel7" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:GridView CssClass="custom-grid display" ID="GridView7" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCreated="GV_Unit_RowCreated"
                                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GridView7_RowDeleting" OnRowDataBound="GridView1_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                                            <Columns>
                                                                <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                                                <asp:TemplateField HeaderText="Designation">
                                                                    <ItemTemplate>
                                                                        <asp:DropDownList ID="ddlDesignation" Width="180px" runat="server" AppendDataBoundItems="true" CssClass="form-select small">
                                                                            <asp:ListItem Value="-1">Select Designation</asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Name">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Registration Number">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control small" MaxLength="15" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Qualification">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="other practicing hospitals">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="Document">
                                                                    <ItemTemplate>
                                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control small"></asp:FileUpload>
                                                                        <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                                    </ItemTemplate>
                                                                    <FooterStyle HorizontalAlign="Right" />
                                                                    <FooterTemplate>
                                                                        <asp:Button ID="ButtonAdd" runat="server" CssClass="btn btn-primary btn-sm-gridview" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="Unit7" />
                                                                    </FooterTemplate>
                                                                </asp:TemplateField>
                                                                <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                                            </Columns>
                                                            <%-- <HeaderStyle CssClass="form-label small" />
                                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
                                                        </asp:GridView>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="DdlSpeciality" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>
                                    <div id="searchtab3" class="container-fluid tab-pane fade" runat="server">
                                        <asp:UpdatePanel ID="UpdatePanel20" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Label ID="lblSpecialityProc" runat="server" CssClass="btn-link small" Text="Select Speciality and Proceed"></asp:Label>

                                                <asp:GridView CssClass="custom-grid display" ID="GV_SpecialityProc" runat="server" Width="100%"
                                                    AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                                    CaptionAlign="Left" DataKeyNames="PROCEDUREID" AllowPaging="false" OnRowDataBound="GV_SpecialityProc_RowDataBound">
                                                    <Columns>

                                                        <asp:BoundField DataField="PROCEDURENAME" HeaderText="PROCEDURENAME"></asp:BoundField>

                                                        <asp:TemplateField HeaderText="YES/NO" HeaderStyle-Width="10%" ItemStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="checkProc" runat="server"></asp:CheckBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>
                                                    <%--<HeaderStyle CssClass="form-label small" />
                                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
                                                </asp:GridView>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="DdlSpeciality" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div id="searchtab4" class="container-fluid tab-pane fade" runat="server">
                                        <table style="width: 100%" class="content">
                                            <tr class="headerContent2">
                                                <td class="form-label small" colspan="4">Intensive Care Unit Available (YES/NO)<asp:CheckBox ID="chkICU" runat="server" Checked="true" /></td>
                                            </tr>

                                            <tr>
                                                <td class="form-label small" colspan="4">ICU - Intensivist</td>
                                            </tr>
                                            <tr>
                                                <td colspan="4">
                                                    <table style="width: 100%" class="content">
                                                        <tr>
                                                            <td>
                                                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:GridView CssClass="custom-grid display" ID="GV_ICU1" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCreated="GV_ICU1_RowCreated"
                                                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GV_ICU1_RowDeleting" OnRowDataBound="GV_ICU1_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                                                            <Columns>
                                                                                <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                                                                <asp:TemplateField HeaderText="Name">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="Registration Number">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtRegNo" runat="server" CssClass="form-control small" MaxLength="15" onchange="validateAlphanumeric(this);"></asp:TextBox>

                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="Qualification">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="Other practicing hospitals">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="Document">
                                                                                    <ItemTemplate>
                                                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control small"></asp:FileUpload>
                                                                                        <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                                                    </ItemTemplate>
                                                                                    <FooterStyle HorizontalAlign="Right" />
                                                                                    <FooterTemplate>
                                                                                        <asp:Button ID="ButtonAdd" runat="server" CssClass="btn btn-primary btn-sm-gridview" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="ICU1" />
                                                                                    </FooterTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                                                            </Columns>
                                                                            <%--  <HeaderStyle CssClass="form-label small" />
                                                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />--%>
                                                                        </asp:GridView>
                                                                    </ContentTemplate>
                                                                    <Triggers>
                                                                        <asp:AsyncPostBackTrigger ControlID="DdlSpeciality" />
                                                                        <%--<asp:AsyncPostBackTrigger ControlID="fbDocument1" />--%>
                                                                    </Triggers>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                    </table>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="4" class="form-label small">ICU - Staff (Nurses, Paramedics, Technicians)</td>
                                            </tr>
                                            <tr>
                                                <td colspan="4">
                                                    <table style="width: 100%" class="content">
                                                        <tr>
                                                            <td>
                                                                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                                                    <ContentTemplate>
                                                                        <asp:GridView CssClass="custom-grid display" ID="GV_ICU2" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCreated="GV_ICU1_RowCreated"
                                                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" ShowFooter="true" OnRowDeleting="GV_ICU2_RowDeleting" OnRowDataBound="GV_ICU2_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                                                            <Columns>
                                                                                <asp:BoundField DataField="RowNumber" HeaderText="Row Number" />

                                                                                <asp:TemplateField HeaderText="Name">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="Registration Number">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtRegNo" runat="server" MaxLength="15" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="Qualification">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtQualification" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="Other practicing hospitals">
                                                                                    <ItemTemplate>
                                                                                        <asp:TextBox ID="txtOtherHosp" runat="server" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>

                                                                                <asp:TemplateField HeaderText="Document">
                                                                                    <ItemTemplate>
                                                                                        <asp:FileUpload ID="fbDocument1" runat="server" CssClass="form-control small"></asp:FileUpload>
                                                                                        <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                                                    </ItemTemplate>
                                                                                    <FooterStyle HorizontalAlign="Right" />
                                                                                    <FooterTemplate>
                                                                                        <asp:Button ID="ButtonAdd" runat="server" CssClass="btn btn-primary btn-sm-gridview" Text="Add New Row" OnClick="ButtonAdd_Click" CommandName="ICU2" />
                                                                                    </FooterTemplate>
                                                                                </asp:TemplateField>

                                                                                <asp:CommandField ControlStyle-CssClass="btn-link small" ShowDeleteButton="True" />
                                                                            </Columns>
                                                                            <%--                                                                            <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />--%>
                                                                        </asp:GridView>
                                                                    </ContentTemplate>
                                                                    <Triggers>
                                                                        <asp:AsyncPostBackTrigger ControlID="DdlSpeciality" />
                                                                    </Triggers>
                                                                </asp:UpdatePanel>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>

                                        </table>
                                    </div>
                                    <%--  <asp:UpdatePanel ID="UpdatePanelDocuments" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>--%>
                                    <div id="searchtab5" class="container-fluid tab-pane" runat="server">
                                        <asp:UpdatePanel ID="UpdatePanelDocuments" runat="server" UpdateMode="Always">
                                            <ContentTemplate>
                                                <table class="custom-grid display" cellspacing="0" align="left" rules="all" border="1" style="width: 100%; border-collapse: collapse;">
                                                    <thead>
                                                        <tr>
                                                            <th>Documents</th>
                                                            <th>Uploaded Files(PDF/DOC/XLS/XLSX/JPG)<sup style="color: red">*</sup>
                                                            </th>
                                                            <th></th>
                                                            <th colspan="2">Remarks</th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        <tr>
                                                            <td>Document 1</td>
                                                            <td>
                                                                <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control small" /></td>
                                                            <td>
                                                                <asp:LinkButton ID="lblFileUpload1" runat="server" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" OnClientClick="return validateSpecialitySelection();" />
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:TextBox ID="txtFileUpload1" runat="server" MaxLength="500" CssClass="form-control small"></asp:TextBox>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td>Document 2</td>
                                                            <td>
                                                                <asp:FileUpload ID="FileUpload2" runat="server" CssClass="form-control small" /></td>
                                                            <td>
                                                                <asp:LinkButton ID="lblFileUpload2" runat="server" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:TextBox ID="txtFileUpload2" runat="server" MaxLength="500" CssClass="form-control small"></asp:TextBox>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td>Document 3</td>
                                                            <td>
                                                                <asp:FileUpload ID="FileUpload3" runat="server" CssClass="form-control small" /></td>
                                                            <td>
                                                                <asp:LinkButton ID="lblFileUpload3" runat="server" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:TextBox ID="txtFileUpload3" runat="server" MaxLength="500" CssClass="form-control small"></asp:TextBox>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td>Document 4</td>
                                                            <td>
                                                                <asp:FileUpload ID="FileUpload4" runat="server" CssClass="form-control small" /></td>
                                                            <td>
                                                                <asp:LinkButton ID="lblFileUpload4" runat="server" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:TextBox ID="txtFileUpload4" runat="server" MaxLength="500" CssClass="form-control small"></asp:TextBox>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td>Document 5</td>
                                                            <td>
                                                                <asp:FileUpload ID="FileUpload5" runat="server" CssClass="form-control small" /></td>
                                                            <td>
                                                                <asp:LinkButton ID="lblFileUpload5" runat="server" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:TextBox ID="txtFileUpload5" runat="server" MaxLength="500" CssClass="form-control small"></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <%--    </ContentTemplate>
                                    </asp:UpdatePanel>--%>
                                </div>

                            </div>
                            <br />
                            <table style="width: 100%">
                                <tr>
                                    <td colspan="4">
                                        <div class="table-responsive">
                                            <asp:GridView CssClass="gridView table table-bordered table-sm" ID="GV_SpecialityList" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" EnableViewState="true" OnSelectedIndexChanged="GV_SpecialityList_SelectedIndexChanged"
                                                OnRowDataBound="GV_SpecialityList_OnRowDataBound" OnRowCommand="GV_SpecialityList_RowCommand"
                                                CaptionAlign="Left" OnRowDeleting="GV_SpecialityList_RowDeleting" DataKeyNames="SPECIALIST_ID,SPECIALIST_NAME,SPECIALITY_ID">
                                                <Columns>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="SPECIALIST_NAME" HeaderText="HOD Name"></asp:BoundField>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="SPECIALITYNAME" HeaderText="Speciality"></asp:BoundField>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="QUALIFICATION" HeaderText="HOD Qualification"></asp:BoundField>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REGISTRATION_NO" HeaderText="HOD RegNo"></asp:BoundField>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="EXPERIENCE" HeaderText="Experience Years"></asp:BoundField>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="CONTRACT_TYPE" HeaderText="Contract Type"></asp:BoundField>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="NO_CASES_HANDLED" HeaderText="#Cases Handled"></asp:BoundField>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MOBILE_NO" HeaderText="Mobile"></asp:BoundField>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="SPECIALIST_CERTIFICATE" HeaderText="HOD Certificate"></asp:BoundField>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="SPECIALIST_REMARKS" HeaderText="Remarks"></asp:BoundField>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="SPECIALIST_OTHER_PRACTICING_HOSPITALS" HeaderText="Other Practicing Hospitals"></asp:BoundField>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="ICU" HeaderText="ICU"></asp:BoundField>
                                                    <asp:CommandField ControlStyle-CssClass="btn-link small" ShowSelectButton="True" HeaderText="Update" SelectText="Update" />
                                                    <asp:ButtonField ControlStyle-CssClass="btn-link small" CommandName="Delete" Text="Delete" HeaderText="Delete" ButtonType="Link" />
                                                </Columns>
                                                <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                                            </asp:GridView>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-sm-12 text-center">
                    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-primary btn-sm" OnClientClick="onUpdating()" OnClick="btnBack_Click" />
                    <asp:Button ID="BtnSaveSpecialist" runat="server" Text="Add/Save Specialist Info" CssClass="btn btn-primary btn-sm" OnClientClick="return validateBtnSpecialistInfo_ClientSide();" OnClick="BtnSpecialistInfo_Click" />
                    <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="btn btn-primary btn-sm" OnClientClick="onUpdating()" OnClick="btnNext_Click" />
                </div>
                <div class="col-sm-6"></div>
            </div>

            <br />
            <br />
        </div>
        <br />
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
        <div>
            <br />
            <br />
        </div>
        <script type="text/javascript">

            var myprofile = new ddtabcontent("searchtab")
            myprofile.setpersist(true)
            myprofile.setselectedClassTarget("link") //"link" or "linkparent"
            myprofile.init()


            var myprofileunit = new ddtabcontent("searchtab_unit")
            myprofileunit.setpersist(true)
            myprofileunit.setselectedClassTarget("link") //"link" or "linkparent"
            myprofileunit.init()

        </script>
        <script type="text/javascript" src="https://code.jquery.com/jquery-3.5.1.slim.min.js"></script>
    </form>
</body>
</html>
