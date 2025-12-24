<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Stage8.aspx.cs" Inherits="HospEmpanel_Stage8"
    MaintainScrollPositionOnPostback="true" EnableEventValidation="false" ValidateRequest="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Medical Care Establishment Registration Details</title>
    <link type="text/css" rel="stylesheet" href="../NewUI_V4/css/sidebar.css?V1.4" />
    <link type="text/css" rel="stylesheet" href="../Content/bootstrap.min.css" />
    <link type="text/css" rel="stylesheet" href="../NewUI_V4/Dasboard/css/all.min.css" />
    <link type="text/css" href="../js/jquery-ui.css" rel="stylesheet" />
    <link type="text/css" rel="stylesheet" href="../Content/Custom.css" />
    <script type="text/javascript" src='<%= ResolveUrl("~/NewUI_V4/js/jquery-3.5.1.slim.min.js") %>'></script>
    <script type="text/javascript" src='<%= ResolveUrl("~/NewUI_V4/js/popper.min.js") %>'></script>
    <script type="text/javascript" src='<%= ResolveUrl("~/NewUI_V4/js/sidebar.js") %>'></script>
    <script type="text/javascript" src="<%= ResolveUrl("~/Scripts/bootstrap.bundle.min.js") %> "></script>
    <script type="text/javascript" src="<%= ResolveUrl("~/Scripts/bootstrap.bundle.js") %> "></script>
    <script type="text/javascript" src="<%= ResolveUrl("~/Scripts/bootstrap.min.js") %> "></script>
    
    <script type="text/javascript" src="<%= ResolveUrl("~/CalendarPopup.js") %> "></script>
    <script type="text/javascript" src="<%= ResolveUrl("~/HISClientValidate1.js") %> "></script>
    <script type="text/javascript" src="<%= ResolveUrl("~/jquery-1.6.2.min.js") %> "></script>
    <script type="text/javascript" src="<%= ResolveUrl("~/jquery-ui-1.8.16.custom.min.js") %> "></script>




    <style type="text/css">
        .form-label,
        .gridView tr td,
        .form-control,
        .btn {
            font-size: 0.9rem !important;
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

        a {
            color: #8B58C1;
            text-decoration: none;
        }

        .gridView tbody tr th {
            color: #8B58C1;
        }
    </style>
    <script type="text/javascript" language="javascript">
        $(function () {
            $(".date_format").datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: "dd/mm/yy",
                onSelect: function () {
                    return false;
                }
                //yearRange: "-100:+10", 
            });
        });
    </script>
    <script type="text/javascript" language="javascript">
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

    <script type="text/javascript" language="javascript">
        function onUpdating() {

            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 450;
            var y = 500;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
            var isValid = ValidateForm();
            if (!isValid) {
                pnlPopup.style.display = 'none';
                return false;
            }
            return true;
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }

        function ValidateForm() {
            debugger;
            var TxtHospRegNo = document.getElementById("TxtHospRegNo");
            var TxtRegDate = document.getElementById("TxtRegDate");
            var TxtRegExpiryDate = document.getElementById("TxtRegExpiryDate");
            var FileRegDoc = document.getElementById("FileRegDoc");
            var linkRegDoc = document.getElementById("LinkFileDoc");
            var lblRegDoc = document.getElementById("LblFileRegDoc");

            var FileDeclarationDoc = document.getElementById("FileDeclarationForm");
            var linkDeclarationDoc = document.getElementById("LinkDeclaration");
            var lblDeclarationDoc = document.getElementById("LblDeclarationForm");

            var HospitalPhoto = document.getElementById("FileHospitalPhoto");
            var linkphoto = document.getElementById("LinkHospitalPhoto");
            var lblphoto = document.getElementById("LblHospitalPhoto");

            var allowedExtensions = /\.(pdf|jpg|jpeg)$/i;

            if (TxtHospRegNo.value.trim() === "") {
                showCustomAlert_COM("warning", "WARNING", "Please enter Registration Number.", "Please try again to complete the request.", "Try Again", function () { TxtHospRegNo.focus(); });
                return false;
            }
            if (TxtRegDate.value.trim() === "") {
                showCustomAlert_COM("warning", "WARNING", "Please enter Registration Date (dd/MM/yyyy).", "Please try again to complete the request.", "Try Again", function () { TxtRegDate.focus(); });
                return false;
            }
            if (TxtRegExpiryDate.value.trim() === "") {
                showCustomAlert_COM("warning", "WARNING", "Please Enter Expiry Date (dd/MM/yyyy).", "Please try again to complete the request.", "Try Again", function () { TxtRegExpiryDate.focus(); });
                return false;
            }

            var fileregdoc = FileRegDoc && FileRegDoc.value.trim() !== "";
            var linkfilereg = (linkRegDoc && linkRegDoc.innerText.trim() !== "") || (lblRegDoc && lblRegDoc.innerText.trim() !== "");
            if (!fileregdoc && !linkfilereg) {
                showCustomAlert_COM("warning", "WARNING", "Please upload a Registration Document.", "Please try again to complete the request.", "Try Again", function () { FileRegDoc.focus(); });
                return false;
            }
            if (fileregdoc && !allowedExtensions.test(FileRegDoc.value.trim())) {
                showCustomAlert_COM("warning", "WARNING", "Invalid file type for Registration Document. Allowed: pdf, jpg, jpeg.", "Please try again to complete the request.", "Try Again", function () { FileRegDoc.focus(); });
                return false;
            }

            var filedeclarationdoc = FileDeclarationDoc && FileDeclarationDoc.value.trim() !== "";
            var linkdeclarationdoc = (linkDeclarationDoc && linkDeclarationDoc.innerText.trim() !== "") || (lblDeclarationDoc && lblDeclarationDoc.innerText.trim() !== "");
            if (!filedeclarationdoc && !linkdeclarationdoc) {
                showCustomAlert_COM("warning", "WARNING", "Please upload a Declaration Document.", "Please try again to complete the request.", "Try Again", function () { FileDeclarationDoc.focus(); });
                return false;
            }
            if (filedeclarationdoc && !allowedExtensions.test(FileDeclarationDoc.value.trim())) {
                showCustomAlert_COM("warning", "WARNING", "Invalid file type for Declaration Document. Allowed: pdf, jpg, jpeg.", "Please try again to complete the request.", "Try Again", function () { FileDeclarationDoc.focus(); });
                return false;
            }

            var filephoto = HospitalPhoto && HospitalPhoto.value.trim() !== "";
            var isLinkPhotoPresent = (linkphoto && linkphoto.innerText.trim() !== "") || (lblphoto && lblphoto.innerText.trim() !== "");
            if (!filephoto && !isLinkPhotoPresent) {
                showCustomAlert_COM("warning", "WARNING", "Please Upload Hospital Photo", "Please try again to complete the request.", "Try Again", function () { HospitalPhoto.focus(); });
                return false;
            }
            if (filephoto && !allowedExtensions.test(HospitalPhoto.value.trim())) {
                showCustomAlert_COM("warning", "WARNING", "Invalid file type for Hospital Photo. Allowed: pdf, jpg, jpeg.", "Please try again to complete the request.", "Try Again", function () { HospitalPhoto.focus(); });
                return false;
            }

            var grid = document.getElementById('<%= GV_HosRegCertificate.ClientID %>');
            if (grid) {
                var rows = grid.getElementsByTagName('tr');
                for (var i = 1; i < rows.length; i++) {
                    var row = rows[i];

                    var txtDate = row.querySelector('[id*="TxtEffectiveDate"]');
                    if (txtDate && txtDate.value.trim() !== "") {
                        var dateVal = txtDate.value.trim();
                        var datePattern = /^(0[1-9]|[12][0-9]|3[01])\/(0[1-9]|1[012])\/\d{4}$/;
                        if (!datePattern.test(dateVal)) {
                            showCustomAlert_COM("warning", "WARNING", "Invalid Effective Date at row " + i + ". Please use dd/MM/yyyy format.", "Please try again to complete the request.", "Try Again", function () { txtDate.focus(); });
                            return false;
                        }
                    }

                    var fileInput = row.querySelector('[id*="File_GVAccreditation"]');
                    if (fileInput && fileInput.value.trim() !== "") {
                        if (!allowedExtensions.test(fileInput.value.trim())) {
                            showCustomAlert_COM("warning", "WARNING", "Invalid file type in row " + i + ". Allowed: pdf, jpg, jpeg.", "Please try again to complete the request.", "Try Again", function () { fileInput.focus(); });
                            return false;
                        }
                    }
                }
            }

            return true;
        }


        function validateAlphanumeric(input) {
            const regex = /^[a-zA-Z0-9 ]+$/;
            if (!regex.test(input.value)) {
                showCustomAlert_COM("warning", "WARNING", "Only alphanumeric characters are allowed.", "Please try again to complete the request.", "Try Again", function () { input.value = ""; input.focus(); });
                return false;
            }
        }

        function validateFileExtension(input) {
            const filePath = input.value;
            if (filePath.trim() === "") return; // Skip check if no file selected

            const allowedExtensions = /\.(jpg|jpeg|pdf)$/i;
            if (!allowedExtensions.test(filePath)) {
                showCustomAlert_COM("warning", "WARNING", "Only .jpg, .jpeg, and .pdf files are allowed.", "Please try again to complete the request.", "Try Again", function () { input.value = ''; input.focus(); });
                return false;
            }
        }

        //function ValidateForm() {
        //    debugger
        //    var TxtHospRegNo = document.getElementById("TxtHospRegNo");
        //    var TxtRegDate = document.getElementById("TxtRegDate");
        //    var TxtRegExpiryDate = document.getElementById("TxtRegExpiryDate");
        //    var FileRegDoc = document.getElementById("FileRegDoc");
        //    var linkRegDoc = document.getElementById("LinkFileDoc");
        //    var lblRegDoc = document.getElementById("LblFileRegDoc");

        //    var FileDeclarationDoc = document.getElementById("FileDeclarationForm");
        //    var linkDeclarationDoc = document.getElementById("LinkDeclaration");
        //    var lblDeclarationDoc = document.getElementById("LblDeclarationForm");

        //    var HospitalPhoto = document.getElementById("FileHospitalPhoto");
        //    var linkphoto = document.getElementById("LinkHospitalPhoto");
        //    var lblphoto = document.getElementById("LblHospitalPhoto");

        //    if (TxtHospRegNo.value.trim() == "") {
        //        alert("Please enter Registration Number.");
        //        TxtHospRegNo.focus();
        //        return false;
        //    }
        //    if (TxtRegDate.value.trim() === "") {
        //        alert("Please enter Registration Date (dd/MM/yyyy).");
        //        TxtRegDate.focus();
        //        return false;
        //    }
        //    if (TxtRegExpiryDate.value.trim() === "") {
        //        alert("Please Enter Expiry Date (dd/MM/yyyy).");
        //        TxtRegExpiryDate.focus();
        //        return false;
        //    }

        //    var fileregdoc = FileRegDoc && FileRegDoc.value.trim() !== "";
        //    var linkfilereg = (linkRegDoc && linkRegDoc.innerText.trim() !== "") || (lblRegDoc && lblRegDoc.innerText.trim() !== "");
        //    if (!fileregdoc && !linkfilereg)
        //    {
        //        alert("Please upload a Registration Document.");
        //        FileRegDoc.focus();
        //        return false;
        //    }

        //    var filedeclarationdoc = FileDeclarationDoc && FileDeclarationDoc.value.trim() !== "";
        //    var linkdeclarationdoc = (linkDeclarationDoc && linkDeclarationDoc.innerText.trim() !== "") || (lblDeclarationDoc && lblDeclarationDoc.innerText.trim() !== "");
        //    if (!filedeclarationdoc && !linkdeclarationdoc) {
        //        alert("Please upload a Declaration Document.");
        //        FileDeclarationDoc.focus();
        //        return false;
        //    }

        //    var filephoto = HospitalPhoto && HospitalPhoto.value.trim() !== "";
        //    var linkphoto = (linkphoto && linkphoto.innerText.trim() !== "") || (lblphoto && lblphoto.innerText.trim() !== "");
        //    if (!filephoto && !linkphoto) {
        //        alert("Please Upload Hospital Photo");
        //        HospitalPhoto.focus();
        //        return false;
        //    }
        //    return true;
        //}

    </script>


</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" onunload="window.history.forward(1);">
    <form id="form1" runat="server" autocomplete="off">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
        </ajaxToolkit:ToolkitScriptManager>
        <%-- <div id="divmessage" runat="server" style="width: 100%">            
            <asp:Label ID="lblMsgRegistration" runat="server" CssClass="form-label small"></asp:Label>
        </div>--%>
        <%--<a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>--%>
        <div class="form-header" id="myHeader">
            <div class="text-start">
                <span id="refno" runat="server" style="font-size: 15px; font-weight: bold;"></span>
            </div>
            <div class="flex-grow-1 text-center">
                <h6 class="mb-0">Health Care Provider Empanelment Request</h6>
            </div>
        </div>

        <%--<ul id="searchtab" runat="server" class="nav nav-tabs small align-content-center" role="tablist" width="100%">
            <li class="nav-item">
                <a id="anh_searchtab1" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab1">Basic Details</a>
            </li>
             <li class="nav-item">
                <a id="anh_searchtab9" runat="server" class="nav-link active" data-bs-toggle="tab" href="#searchtab9">Medical Care Establishment Registration Details</a>
            </li>
            <li class="nav-item">
                <a id="anh_searchtab2" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab2">Financial Details</a>
            </li>
            <li class="nav-item">
                <a id="anh_searchtab3" runat="server" class="nav-link" data-bs-toggle="tab" href="#searchtab3">Speciality Details</a>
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
        </ul>--%>
        <div class="container-fluid">
            <div id="accordion1">
                <div id="div_Registration_Details">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Medical Care Establishment Registration Details</a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="lbl_reg_no" class="form-label small">Registration Number<sup style="color: red">*</sup></label>
                                    <asp:TextBox ID="TxtHospRegNo" runat="server" CssClass="form-control small" MaxLength="15" Width="98%" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="Lbl_reg_date" class="form-label small">Registration Date (dd/MM/yyyy)<sup style="color: red">*</sup></label><br />
                                    <asp:TextBox ID="TxtRegDate" CssClass="date_format form-control small" runat="server" MaxLength="10" AutoPostBack="true" onpaste="JavaScript:return false;" />
                                </div>
                                <%--<div class="col-sm-3">
                                    <label for="lbl_reg_expiry_date" class="form-label small">Expiry Date (dd/MM/yyyy)<sup style="color: red">*</sup></label><br />
                                    <asp:TextBox ID="TxtRegExpiryDate" CssClass="date_format form-control small" runat="server" MaxLength="10" AutoPostBack="true" onpaste="JavaScript:return false;" />

                                </div>--%>
                                <div class="col-sm-3">
                                    <label for="lbl_reg_expiry_date" class="form-label small">Expiry Date (dd/MM/yyyy)<sup style="color: red">*</sup></label><br />
                                    <asp:TextBox ID="TxtRegExpiryDate" CssClass="date_format form-control small" runat="server" MaxLength="10" AutoPostBack="true" onpaste="JavaScript:return false;" />

                                </div>
                                <div class="col-sm-3">
                                    <label for="lbl_file_reg_doc" class="form-label small">Registration Doc (PDF/DOC/JPG)<sup style="color: red">*</sup></label>
                                    <asp:UpdatePanel ID="Upl_File_Doc" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileRegDoc" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="LblFileRegDoc" runat="server" CssClass="form-label small"></asp:Label>
                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <%--                                            <asp:PostBackTrigger ControlID="BtnSaveHospRegCertificate" />--%>
                                        </Triggers>
                                    </asp:UpdatePanel>
                                    <asp:LinkButton ID="LinkFileDoc" runat="server" CssClass="btn-link small" OnClick="LnkRegistration_Click" />
                                    <%--OnClick="LbDocumentDownload_Click"--%>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="lbl_declaration_form_doc" class="form-label small">Declaration form (PDF/DOC/JPG)<sup style="color: red">*</sup></label>
                                    <asp:UpdatePanel ID="Upl_Declaration_Doc" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileDeclarationForm" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="LblDeclarationForm" runat="server" CssClass="form-label small"></asp:Label>
                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <%--                                            <asp:PostBackTrigger ControlID="BtnSaveHospRegCertificate" />--%>
                                        </Triggers>
                                    </asp:UpdatePanel>
                                    <asp:LinkButton ID="LinkDeclaration" runat="server" CssClass="btn-link small" OnClick="LnkDeclaration_Click" />
                                </div>
                                <div class="col-sm-3">
                                    <label for="lbl_file_reg_doc" class="form-label small">Hospital Photo (PDF/DOC/JPG)<sup style="color: red">*</sup></label>
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileHospitalPhoto" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="LblHospitalPhoto" runat="server" CssClass="form-label small"></asp:Label>
                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <%--                                            <asp:PostBackTrigger ControlID="BtnSaveHospRegCertificate" />--%>
                                        </Triggers>
                                    </asp:UpdatePanel>
                                    <asp:LinkButton ID="LinkHospitalPhoto" runat="server" CssClass="btn-link small" OnClick="LnkPhoto_Click" />
                                </div>
                                <%-- <div class="col-sm-3">
                                    <label for="lbl_HFR" class="form-label small">Health Facility Registry (HFR)<sup style="color: red">*</sup></label>
                                    <asp:TextBox ID="txtHFR" runat="server" CssClass="form-control small" MaxLength="100" Width="98%"></asp:TextBox>
                                </div>--%>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12" id="trAccreditation" runat="server">
                                    <asp:GridView CssClass="custom-grid display" ID="GV_HosRegCertificate" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True"
                                        HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" ShowFooter="false" OnRowDataBound="GV_HosRegCertificate_RowDataBound" AlternatingRowStyle-BackColor="GhostWhite">
                                        <Columns>
                                            <asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="OTHER INFO or Accreditation or Certification" />
                                            <asp:TemplateField HeaderText="Effective Date (dd/MM/yyyy)">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="TxtEffectiveDate" runat="server" CssClass="form-control date_format" MaxLength="10" AutoPostBack="true" onpaste="JavaScript:return false;" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Upload File">
                                                <ItemTemplate>
                                                    <asp:UpdatePanel ID="Upl_Certificate_Doc" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <div class="input-group-row">
                                                                <asp:FileUpload ID="File_GVAccreditation" CssClass="form-control small" runat="server" onchange="validateFileExtension(this);" />
                                                                <asp:Label ID="LblAccreditation" CssClass="form-label small" runat="server"></asp:Label>
                                                            </div>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <%--<asp:PostBackTrigger ControlID="BtnSaveHospRegCertificate" />--%>
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                    <asp:LinkButton ID="LinkAccreditationDoc" runat="server" CssClass="btn-link small" OnClick="LnkAccreditation_Click" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <%--<HeaderStyle CssClass="form-label small" />--%>
                                    </asp:GridView>
                                </div>
                            </div>
                            <input type="hidden" runat="server" id="HidPayerCode" />

                        </div>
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
            <div class="row">
                <div class="col-sm-12 text-center">
                    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-primary btn-sm" OnClientClick="onUpdating()" OnClick="btnBack_Click" />
                    <asp:Button ID="BtnSaveHospRegCertificate" runat="server" Text="Save & Next" CssClass="btn btn-primary btn-sm" OnClientClick="return onUpdating();" OnClick="BtnHospRegCertificate_Click" />
                </div>
                <%--<asp:Label ID="LblHospRegCertificate" runat="server" CssClass="bluecontentbold"></asp:Label>--%>

                <div class="col-sm-2"></div>
            </div>
        </div>
        <div>
            <br />
            <br />
        </div>
        <asp:UpdatePanel ID="Upl_Message" runat="server" UpdateMode="Conditional">
            <ContentTemplate>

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

                <!-- Hidden div for any server messages -->
                <div id="div1" runat="server" style="display: none;">
                    <asp:Label ID="Lblmsg" CssClass="form-label small" runat="server"></asp:Label>
                </div>

            </ContentTemplate>
            <Triggers>
                <%-- <asp:AsyncPostBackTrigger ControlID="BtnSave" />--%>
            </Triggers>
        </asp:UpdatePanel>
    </form>
    <script type="text/javascript" src="../js%20files/Common.js"></script>
</body>
</html>

