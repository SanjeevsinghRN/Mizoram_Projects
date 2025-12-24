<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Stage7.aspx.cs"
    Inherits="HospEmpanel_Stage7" MaintainScrollPositionOnPostback="true" EnableEventValidation="false" ValidateRequest="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Entity Empanellment Management </title>

    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <%-- <link rel="stylesheet" href="../stylesync.css" type="text/css" />
     <link type="text/css" href="../jquery-ui-1.8.16.custom.css" rel="stylesheet" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <%-- <link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />--%>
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
            font-size: 0.9em !important;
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

        function Validateattachments() {
            var fileInput = document.getElementById('<%=FileApplicationForm.ClientID%>');
            var filePath = fileInput.value;

            var allowedExtensions = /(\.pdf|\.doc|\.docx|\.xls|\.xlsx|\.jpg)$/i;

            if (filePath.length === 0) {
                if (document.getElementById('<%=lblApplicationForm.ClientID%>').innerHTML === "") {
                    alert("Please Upload Signed and Sealed Application Form !!!");
                    fileInput.focus();
                    return false;
                }
            }
            else {
                if (!allowedExtensions.exec(filePath)) {
                    alert("Invalid file type. Only PDF, DOC, XLS, XLSX, and JPG files are allowed.");
                    fileInput.value = ''; // Clear the input
                    fileInput.focus();
                    return false;
                }
            }

            return true;
        }
    </script>
</head>

<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}" onunload="window.history.forward(1);">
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
        <%--<div style="width: 100%; text-align: center;">
            <img alt="" height="50px" src="http://cmchistn.com/img/logo.jpg" id="hconlogo1" />
        </div>--%>
        <%-- <div class="bluecontent" style=" width:100%; background-image:url('../hConnect/ajaxtabs/shade.gif'); text-align:right">
 
 Powered By <a href="http://www.remedinet.com" target="remedinet"> Remedinet <img alt="Remedinet" src="../images/logo.png" style="border:0;" /></a>
 </div>--%>
        <%--<a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>--%>
        <%--<div id="divmessage" runat="server" style="width: 100%">            
            <asp:Label ID="lblMsgEmpanellment" runat="server" CssClass="form-label small"></asp:Label>
        </div>--%>
        <div class="form-header" id="myHeader">
            <div class="text-start">
                <span id="refno" runat="server" style="font-size: 15px; font-weight: bold;"></span>
            </div>
            <div class="flex-grow-1 text-center">
                <h6 class="mb-0">Health Care Provider Empanelment Request</h6>
            </div>
        </div>

        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()'></div>
        <asp:HiddenField ID="HdnCurrentStatus" runat="server"></asp:HiddenField>

        <div class="container-fluid">
            <div id="accordion1">
                <div id="Div_SpecialityDetails">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Application Form Upload</a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row" style="display:none;">
                                <div class="col-sm-12" align="right" style="background-color: white;">
                                    <asp:Button ID="BtnEmpanelAppForm" runat="server" Text="Empanelment Application Form" OnClick="BtnEmpanelAppForm_Click" CssClass="btn btn-primary btn-sm" OnClientClick="onUpdating(); return validateEmpanelAppForm();" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <br />
                                    <table class="custom-grid display" cellspacing="0" align="left" rules="all" border="1" style="width: 100%; border-collapse: collapse;">

                                        <%--<table class="gridView">--%>
                                        <thead>
                                            <tr>
                                                <th>Documents</th>
                                                <th>Upload Files(PDF/DOC/XLS/XLSX/JPG)</th>
                                                <%-- <th></th>--%>
                                                <th>Remarks</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>
                                                    <label for="lblsigned1" class="form-label small">Signed and Sealed Application Form<sup style="color: red">*</sup></label></td>
                                                <td>
                                                    <div class="input-group-row">
                                                        <asp:FileUpload ID="FileApplicationForm" runat="server" CssClass="form-control" />
                                                        <asp:UpdatePanel ID="up_payer_res_letter" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional" RenderMode="Block">
                                                            <ContentTemplate>
                                                                <asp:Label ID="lblFileApplicationForm" runat="server" CssClass="form-label small"></asp:Label>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                        <asp:HiddenField ID="hdnview" runat="server"></asp:HiddenField>
                                                    </div>
                                                    <asp:HyperLink ID="lnkDownloadFileApplicationForm" runat="server" CssClass="btn btn-sm btn-link" Target="_blank" Visible="false">Download</asp:HyperLink>
                                                    <asp:LinkButton ID="lblApplicationForm" runat="server" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="TxtApplicationFormRemarks" runat="server" MaxLength="500" CssClass="form-control"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <label for="lblNABH" class="form-label small">NABH/GOI Standard Certificate</label></td>
                                                <td>
                                                    <asp:FileUpload ID="FileNABH_GOI_STANDARD" runat="server" CssClass="form-control" />
                                                    <div class="input-group-row">
                                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:Label ID="lblFileNABH_GOI_STANDARD" runat="server"></asp:Label>
                                                            </ContentTemplate>
                                                            <Triggers>
                                                                <asp:PostBackTrigger ControlID="BtnSaveEdit" />
                                                            </Triggers>
                                                        </asp:UpdatePanel>
                                                        <%--<asp:Button ID="btnFileNABH" runat="server" Text="Upload attachment" OnClientClick="javascript:return clickUploadCtrl('FileNABH_GOI_STANDARD');" CssClass="buttonlink" />--%>
                                                        <%--<ajaxToolkit:AsyncFileUpload ID="FileNABH_GOI_STANDARD" runat="server" OnClientUploadComplete="UploadbtnviewClick" OnClientUploadStarted="UploadStarted" OnUploadedComplete="Uploadbtnview" OnClientUploadError="UploadFailMsg" ClientIDMode="AutoID" />--%>
                                                        <%--<asp:Button ID="btnFileNABHClick" runat="server" OnClick="uploadDocumentComplete" Style="display: none;" ClientIDMode="Static" />--%>
                                                    </div>
                                                    <asp:LinkButton ID="lblNABH_GOI_STANDARD" runat="server" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtNABH_GOI_STANDARD" runat="server" MaxLength="500" CssClass="form-control"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <label for="lblDocument1" class="form-label small">Document 1</label></td>
                                                <td>
                                                    <div class="input-group-row">
                                                        <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control" />
                                                        <asp:Label ID="lbl_FileUpload1" runat="server" CssClass="form-label small"></asp:Label>
                                                        <%--<ajaxToolkit:AsyncFileUpload ID="FileUpload1" runat="server" OnClientUploadComplete="UploadbtnviewClick" OnClientUploadStarted="UploadStarted" OnUploadedComplete="Uploadbtnview" OnClientUploadError="UploadFailMsg" ClientIDMode="AutoID" />--%>
                                                    </div>
                                                    <asp:LinkButton ID="lblFileUpload1" runat="server" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                </td>

                                                <td>
                                                    <asp:TextBox ID="txtFileUpload1" runat="server" MaxLength="500" CssClass="form-control"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <label for="lblDocument2" class="form-label small">Document 2</label>
                                                </td>
                                                <td>
                                                    <div class="input-group-row">
                                                        <asp:FileUpload ID="FileUpload2" runat="server" CssClass="form-control" />
                                                        <asp:Label ID="lbl_FileUpload2" runat="server" CssClass="form-label small"></asp:Label>
                                                        <%--<ajaxToolkit:AsyncFileUpload ID="FileUpload2" runat="server" OnClientUploadComplete="UploadbtnviewClick" OnClientUploadStarted="UploadStarted" OnUploadedComplete="Uploadbtnview" OnClientUploadError="UploadFailMsg" ClientIDMode="AutoID" />--%>
                                                    </div>
                                                    <asp:LinkButton ID="lblFileUpload2" runat="server" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />

                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtFileUpload2" runat="server" MaxLength="500" CssClass="form-control"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <label for="lblDocument3" class="form-label small">Document 3</label>
                                                </td>
                                                <td>
                                                    <div class="input-group-row">
                                                        <asp:FileUpload ID="FileUpload3" runat="server" CssClass="form-control" />
                                                        <asp:Label ID="lbl_FileUpload3" runat="server" CssClass="form-label small"></asp:Label>
                                                        <%--<ajaxToolkit:AsyncFileUpload ID="FileUpload3" runat="server" OnClientUploadComplete="UploadbtnviewClick" OnClientUploadStarted="UploadStarted" OnUploadedComplete="Uploadbtnview" OnClientUploadError="UploadFailMsg" ClientIDMode="AutoID" />--%>
                                                    </div>
                                                    <asp:LinkButton ID="lblFileUpload3" runat="server" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtFileUpload3" runat="server" MaxLength="500" CssClass="form-control"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <label for="lblDocument4" class="form-label small">Document 4</label>
                                                </td>
                                                <td>
                                                    <div class="input-group-row">
                                                        <asp:FileUpload ID="FileUpload4" runat="server" CssClass="form-control" />
                                                        <asp:Label ID="lbl_FileUpload4" runat="server" CssClass="form-label small"></asp:Label>
                                                        <%--<ajaxToolkit:AsyncFileUpload ID="FileUpload4" runat="server" OnClientUploadComplete="UploadbtnviewClick" OnClientUploadStarted="UploadStarted" OnUploadedComplete="Uploadbtnview" OnClientUploadError="UploadFailMsg" ClientIDMode="AutoID" />--%>
                                                    </div>
                                                    <asp:LinkButton ID="lblFileUpload4" runat="server" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />
                                                </td>

                                                <td>
                                                    <asp:TextBox ID="txtFileUpload4" runat="server" MaxLength="500" CssClass="form-control"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <label for="lblDocument5" class="form-label small">Document 5</label>
                                                </td>
                                                <td>
                                                    <div class="input-group-row">
                                                        <asp:FileUpload ID="FileUpload5" runat="server" CssClass="form-control" />
                                                        <asp:Label ID="lbl_FileUpload5" runat="server" CssClass="form-label small"></asp:Label>
                                                        <%--<ajaxToolkit:AsyncFileUpload ID="FileUpload5" runat="server" OnClientUploadComplete="UploadbtnviewClick" OnClientUploadStarted="UploadStarted" OnUploadedComplete="Uploadbtnview" OnClientUploadError="UploadFailMsg" ClientIDMode="AutoID" />--%>
                                                    </div>
                                                    <asp:LinkButton ID="lblFileUpload5" runat="server" CssClass="btn-link" OnClick="LbDocumentDownload_Click" />

                                                </td>

                                                <td>
                                                    <asp:TextBox ID="txtFileUpload5" runat="server" MaxLength="500" CssClass="form-control"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>

                            <div class="row card-header">
                                <div class="col-sm-12">
                                    <label for="lblDECLARATION" class="form-label small"><a>DECLARATION:</a></label>
                                    <asp:CheckBox ID="CBDeclaration" runat="server" />
                                    <label for="lblTC" class="form-label small"><a>We accept the T & C of the this Scheme</a></label>
                                </div>
                            </div>
                            <asp:HiddenField ID="hfUserRole" runat="server" Value='<%= ViewState["UserRole"] != null ? ViewState["UserRole"].ToString() : string.Empty %>' />


                            <asp:Panel ID="pnlDeclaration" runat="server" Visible="false">
                                <div class="row card-header">
                                    <div class="col-sm-12">
                                        <label for="lblDeclaration" class="form-label small">
                                            <a>SUBMISSION CONFIRMATION:</a>
                                        </label>
                                        <asp:CheckBox ID="chkSubmitToSVC" runat="server" />
                                        <label for="lblSubmitToSVC" class="form-label small">
                                            <a>Submit for Review and Approval by SVC</a>
                                        </label>
                                    </div>
                                </div>
                            </asp:Panel>
                            <br />
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <table style="width: 100%">
                <tr style="display: none">
                    <td class="contentbold">Signed and Sealed Package Rate List</td>
                    <td>
                        <asp:FileUpload ID="FilePackageList" runat="server" />
                        <%--<ajaxToolkit:AsyncFileUpload ID="FilePackageList" runat="server" OnClientUploadComplete="UploadbtnviewClick" OnClientUploadStarted="UploadStarted" OnUploadedComplete="Uploadbtnview" OnClientUploadError="UploadFailMsg" ClientIDMode="AutoID" />--%>
                        <br />
                        <asp:Label ID="lblPackageList" runat="server" CssClass="btn-link" />
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="TxtPackageListRemarks" runat="server" MaxLength="500" Width="98%"></asp:TextBox>
                    </td>
                </tr>
                <tr id='trStatus' runat="server" visible="false">
                    <td class="contentbold">Provider Status</td>
                    <td colspan="3">
                        <asp:DropDownList ID="Ddlproviderstatus" runat="server" class="form-select" Style="width: 30%;">
                        </asp:DropDownList>
                        <asp:HiddenField runat="server" ID="Hiddenstatus" />
                    </td>
                </tr>
                <tr id='trremarks' runat="server" visible="false">
                    <td class="contentbold">Provider Remarks</td>
                    <td colspan="3">
                        <asp:TextBox ID="TxtStage7ProviderRemarks" runat="server" class="form-control small" type="text" MaxLength="500" Width="30%"></asp:TextBox>
                    </td>
                </tr>
                <tr id='trhidstatus' runat="server" visible="false">
                    <td colspan="4">
                        <asp:GridView ID="GV_EmpanelmentStatus" runat="server"
                            AutoGenerateColumns="False" CssClass="custom-grid display"
                            ShowFooter="false" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" Style="margin-top: 15px;">
                            <Columns>
                                <asp:BoundField DataField="HID" HeaderText="HID" />
                                <asp:BoundField DataField="VERIFIER_REMARKS" HeaderText="Verifier Remarks" />
                                <asp:BoundField DataField="VALIDATOR_REMARKS" HeaderText="Validator Remarks" />
                                <asp:BoundField DataField="APPROVE_REMARKS" HeaderText="Approver Remarks" />
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>

                <tr id='trbtn' runat="server" visible="false">
                    <td colspan="3">
                        <asp:Button ID="btn_rerequest" runat="server" Text="Re-Request" CssClass="btn btn-primary btn-sm" Style="margin-top: 10px; margin-right: 90%;" OnClick="Btn_Rerequest_Click" OnClientClick="onUpdating();" />
                    </td>
                </tr>
            </table>

            <div class="row" style="margin-top: 10px;" id="trsubmit" runat="server">
                <div class="col-sm-12 text-center">
                    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-primary btn-sm" OnClick="btnBack_Click" OnClientClick="onUpdating();" />
                    <asp:Button ID="BtnSaveEdit" runat="server" Text="Submit Empanelment Request" CssClass="btn btn-primary btn-sm" OnClick="BtnSaveEdit_Click" OnClientClick="return Validateattachments();" />
                </div>
            </div>

            <%--<div class="row">
                <div class="col-sm-12">
                    <div class="col-sm-3">
                        <label for="DdlVerifierStatus" class="form-label small">Status</label>
                        <asp:DropDownList ID="DdlVerifierStatus" runat="server" CssClass="form-select small">
                        </asp:DropDownList>
                    </div>
                    <label for="TxtStage7Remarks" class="form-label small">Remarks<sup style="color: red">*</sup></label>
                    <asp:TextBox ID="TxtStage7Remarks" runat="server" MaxLength="100" Rows="2" Columns="20" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="col-sm-12 text-center">
                    <asp:Button ID="BtnValidate" runat="server" Text="Verify" CssClass="btn btn-primary btn-sm" OnClick="Btn_UpdateVerificationStatus_Click" OnClientClick="return validateSection(9);" />
                </div>
                <br />
            </div>--%>

            <div class="row">
                <div class="col-sm-12">
                    <asp:Panel ID="pnlVerifierSection" runat="server" Visible="false">
                        <div class="col-sm-3">
                            <label for="DdlVerifierStatus" class="form-label small">Status</label>
                            <asp:DropDownList ID="DdlVerifierStatus" runat="server" CssClass="form-select small">
                            </asp:DropDownList>
                        </div>

                        <div class="col-sm-12">
                            <label for="TxtStage7Remarks" class="form-label small">Remarks<sup style="color: red">*</sup></label>
                            <asp:TextBox ID="TxtStage7Remarks" runat="server" MaxLength="100" Rows="4" Columns="20" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                        </div>

                        <div class="col-sm-12 text-center">
                            <asp:Button ID="BtnValidate" runat="server" Text="Submit" CssClass="btn btn-primary btn-sm" OnClick="Btn_UpdateVerificationStatus_Click" OnClientClick="onUpdating();" />
                        </div>
                    </asp:Panel>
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
    </form>
</body>
</html>
