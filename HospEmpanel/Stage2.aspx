<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Stage2.aspx.cs"
    Inherits="HospEmpanel_Stage2" MaintainScrollPositionOnPostback="true" EnableEventValidation="false" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Entity Empanellment Management </title>
    <%--<link rel="stylesheet" href="../stylesync.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />
    <link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />
    <link type="text/css" href="../jquery-ui-1.8.16.custom.css" rel="stylesheet" />--%>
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

        function validateTDS(input) {
            let value = input.value.replace('%', '').trim(); // Remove % for validation

            // Allow only numeric input with decimals
            if (!/^\d*\.?\d*$/.test(value)) {
                input.value = input.value.slice(0, -1); // Remove last invalid character
                return;
            }

            // Convert to float for limit check
            let tdsValue = parseFloat(value);

            if (isNaN(tdsValue) || tdsValue > 99.99) {
                document.getElementById('tdsError').style.display = 'inline';
            } else {
                document.getElementById('tdsError').style.display = 'none';
            }
        }

        function addPercentageSymbol(input) {
            let value = input.value.replace('%', '').trim(); // Remove existing % for revalidation
            let tdsValue = parseFloat(value);

            if (!isNaN(tdsValue) && tdsValue <= 99.99) {
                input.value = tdsValue.toFixed(2) + '%'; // Ensure two decimal places and add %
            } else {
                input.value = '10%'; // Reset if invalid
            }
        }

        function validatePANSection() {
            // PAN Section
            debugger
            var txtPan = document.getElementById('<%= TxtPan.ClientID %>');
            var txtNamePAN = document.getElementById('<%= TxtNamePAN.ClientID %>');
            var txtTDS = document.getElementById('<%= TxtTDS.ClientID %>');
            var fileScanned = document.getElementById('<%= FileScanned.ClientID %>');
            var lblFileScanned = document.getElementById('<%= lbl_FileScanned.ClientID %>');
            var linkFileScanned = document.getElementById('<%= LblFileScanned.ClientID %>');

            // Bank Section
            var txtBank = document.getElementById('<%= TxtBank.ClientID %>');
            var txtBankBranch = document.getElementById('<%= TxtBankBranch.ClientID %>');
            var txtIFSC = document.getElementById('<%= TxtIFSC1.ClientID %>');
            var txtAccNo = document.getElementById('<%= TxtAccNo.ClientID %>');
            var txtBeneHospital = document.getElementById('<%= TxtBeneHospital.ClientID %>');

            if (!txtPan || txtPan.value.trim() === "") {
                alert("Please enter PAN.");
                if (txtPan) txtPan.focus();
                return false;
            }

            var panValue = txtPan.value.trim();
            var panRegex = /^[A-Z]{5}[0-9]{4}[A-Z]$/i;
            if (!panRegex.test(panValue)) {
                alert("Please enter a valid PAN number (e.g. ABCDE1234F).");
                txtPan.focus();
                return false;
            }

            if (!txtNamePAN || txtNamePAN.value.trim() === "") {
                alert("Please enter Name on PAN Card.");
                if (txtNamePAN) txtNamePAN.focus();
                return false;
            }

            var hasScannedFile = fileScanned && fileScanned.value.trim() !== "";
            var hasExistingFile =
                (lblFileScanned && (lblFileScanned.textContent || lblFileScanned.innerText).trim() !== "") ||
                (linkFileScanned && (linkFileScanned.textContent || linkFileScanned.innerText).trim() !== "");

            if (hasScannedFile) {
                var fileName = fileScanned.value.trim().toLowerCase();
                var allowedExtensions = /\.(pdf|jpg|jpeg)$/;

                if (!allowedExtensions.test(fileName)) {
                    alert("Only PDF, JPG, or JPEG files are allowed.");
                    fileScanned.value = "";
                    fileScanned.focus();
                    return false;
                }
            }

            if (!hasScannedFile && !hasExistingFile) {
                alert("Please upload a scanned PAN Card.");
                if (fileScanned) fileScanned.focus();
                return false;
            }

            //var tdsValue = txtTDS ? txtTDS.value.trim().replace('%', '') : "";
            //if (tdsValue === "") {
            //    alert("Please enter TDS.");
            //    if (txtTDS) txtTDS.focus();
            //    return false;
            //}

            //var tdsNumber = parseFloat(tdsValue);
            //if (isNaN(tdsNumber) || tdsNumber < 0 || tdsNumber > 99.99) {
            //    alert("TDS must be a number between 0 and 99.99.");
            //    if (txtTDS) txtTDS.focus();
            //    return false;
            //}




            // Actual validations
            if (txtBank.value == "") {
                alert("Please enter Bank.");
                txtBank.focus();
                return false;
            }

            if (txtBankBranch.value.trim() === "") {
                alert("Please enter Bank Branch.");
                txtBankBranch.focus();
                return false;
            }

            if (txtIFSC.value.trim() === "") {
                alert("Please enter IFSC Code.");
                txtIFSC.focus();
                return false;
            }

            var ddlAccType = document.getElementById('<%= DdlAccType1.ClientID %>');
            var selectedText = ddlAccType.options[ddlAccType.selectedIndex].text;

            if (selectedText === "Select Account Type") {
                alert("Please select a valid Account Type.");
                ddlAccType.focus();
                return false;
            }

            if (txtAccNo.value.trim() === "") {
                alert("Please enter Account Number.");
                txtAccNo.focus();
                return false;
            }
            if (!/^[a-zA-Z0-9 ]+$/.test(txtAccNo.value.trim())) {
                alert("Account Number should contain only letters and numbers.");
                txtAccNo.value = '';
                txtAccNo.focus();
                return false;
            }

            if (txtBeneHospital.value.trim() === "") {
                alert("Please enter Bank Account Holder Name.");
                txtBeneHospital.focus();
                return false;
            }

            return true;
        }

    </script>
    <script type="text/javascript">

        function onIFSCChange() {
            const ifsc = document.getElementById('<%= TxtIFSC1.ClientID %>').value.trim();
            const regex = /^[A-Za-z0-9]{11}$/;

            if (!regex.test(ifsc)) {
                alert("Invalid IFSC Code. It must be exactly 11 alphanumeric characters with no special characters.");
                document.getElementById('<%= TxtIFSC1.ClientID %>').value = '';
                document.getElementById('<%= TxtIFSC1.ClientID %>').focus();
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

        function validateAlphanumeric(input) {
            const regex = /^[a-zA-Z0-9 ]+$/; // allows space
            if (!regex.test(input.value.trim())) {
                alert("Only alphanumeric characters and spaces are allowed.");
                input.value = "";
                input.focus();
            }
        }
    </script>


</head>

<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location && typeof parent.resizeCaller === 'function'){parent.resizeCaller();}" onunload="window.history.forward(1);">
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
        <asp:HiddenField ID="hidPanInfo" runat="server"></asp:HiddenField>
        <asp:HiddenField ID="hidBankInfo" runat="server"></asp:HiddenField>
       <%-- <div id="divmessage" runat="server" style="width: 100%">
            <asp:Label ID="LblSaveTax" runat="server" CssClass="form-label small"></asp:Label>            
            <asp:Label ID="lblmsgbank" runat="server" CssClass="form-label small"></asp:Label>            
        </div>--%>
        <div class="form-header" id="myHeader">
            <div class="text-start">
                <span id="refno" runat="server" style="font-size: 15px; font-weight: bold;"></span>
            </div>
            <div class="flex-grow-1 text-center">
                <h6 class="mb-0">Health Care Provider Empanelment Request</h6>
            </div>
        </div>
        <div class="container-fluid">
            <div id="accordion1">
                <div id="Div_PANDetails">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">TAX & PAN Card Details</a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="DdlPanType" class="form-label small">PAN Type</label>
                                    <asp:DropDownList ID="DdlPanType" runat="server" CssClass="form-select"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="TxtPan" class="form-label small">PAN<sup style="color: red">*</sup></label>
                                    <asp:TextBox ID="TxtPan" runat="server" MaxLength="10" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="TxtTan" class="form-label small">TAN</label>
                                    <asp:TextBox ID="TxtTan" runat="server" MaxLength="30" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="TxtServiceNo" class="form-label small">Service Tax Reg. No.</label>
                                    <asp:TextBox ID="TxtServiceNo" runat="server" MaxLength="30" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="TxtNamePAN" class="form-label small">Name on PAN Card<sup style="color: red">*</sup></label>
                                    <asp:TextBox ID="TxtNamePAN" runat="server" MaxLength="200" CssClass="form-control small" onkeypress="return AllowOnlyAlphabets(event);"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="FileScanned" class="form-label small">Scanned PanCard (PDF/JPG/DOC)<sup style="color: red">*</sup></label>
                                    <asp:UpdatePanel ID="Upl_FileScanned" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileScanned" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="lbl_FileScanned" runat="server" CssClass="form-label small"></asp:Label>
                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:PostBackTrigger ControlID="BtnSaveTax" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                    <asp:LinkButton ID="LblFileScanned" runat="server" CssClass="btn-link small" OnClick="LbDocumentDownload_Click" />
                                </div>
                                <div class="col-sm-3" id="div_tax_exemption" runat="server">
                                    <label for="FileScanned" class="form-label small">Tax Exemption Certificate (PDF/JPG/DOC)</label>
                                    <asp:UpdatePanel ID="Upl_Tax_Certificate" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div class="input-group-row">
                                                <asp:FileUpload ID="FileTaxEmemption" runat="server" CssClass="form-control small" />
                                                <asp:Label ID="lbl_TaxExemption" runat="server" CssClass="form-label small"></asp:Label>
                                            </div>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:PostBackTrigger ControlID="BtnSaveTax" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                    <asp:LinkButton ID="LinTaxEmemption" runat="server" CssClass="btn-link small" />
                                </div>
                                <div class="col-sm-3" id="div_tds" runat="server">
                                    <label for="TxtTDS" class="form-label small">TDS<sup style="color: red">*</sup></label>
                                    <asp:TextBox ID="TxtTDS" runat="server" MaxLength="6" CssClass="form-control small"
                                        oninput="validateTDS(this)" onblur="addPercentageSymbol(this)"></asp:TextBox>
                                    <span id="tdsError" style="color: red; display: none;">Invalid TDS Value! (Must be ≤ 99.99%)</span>
                                </div>
                                <asp:HiddenField ID="hfUserRole" runat="server" Value='<%= ViewState["UserRole"] != null ? ViewState["UserRole"].ToString() : string.Empty %>' />
                                <div class="col-sm-3">
                                    <label for="" class="form-label small"><span style="display: none;">Father/Promoter Name</span></label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small"><span style="display: none;">Date of Incorporation/ Date of Birth (dd/MM/yyyy)</span></label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <div id="accordion2">
                <div>
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse2">Provider Bank A/C Details
                        </a>
                    </div>
                    <div id="collapse2" class="collapse show" data-bs-parent="#accordion2">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="TxtBank" class="form-label small">Bank<sup style="color: red">*</sup></label>
                                    <%-- <asp:DropDownList ID="DdlBank1" runat="server" CssClass="content" Width="98%">--%>
                                    <asp:TextBox ID="TxtBank" runat="server" MaxLength="50" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                    <%--   <ajaxToolkit:AutoCompleteExtender ID="ACEBank" BehaviorID="ACBBank" runat="server"
                                        MinimumPrefixLength="3" ServiceMethod="GetBank" ServicePath="../Payer/BankIDAuto.asmx"
                                        TargetControlID="TxtBank" OnClientItemSelected="BankAutoSelected">
                                    </ajaxToolkit:AutoCompleteExtender>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACEBank" runat="server" TargetControlID="TxtBank"
                                        WatermarkText="Enter Bank" WatermarkCssClass="watermarked" />--%>
                                    <input type="hidden" runat="server" id="hidBank" />
                                </div>
                                <div class="col-sm-3">
                                    <label for="TxtBankBranch" class="form-label small">Bank Branch<sup style="color: red">*</sup></label>
                                    <asp:TextBox ID="TxtBankBranch" runat="server" MaxLength="100" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="TxtIFSC1" class="form-label small">IFSC Code<sup style="color: red">*</sup></label>
                                    <asp:TextBox ID="TxtIFSC1" runat="server" MaxLength="11" CssClass="form-control small" onChange="onIFSCChange()"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small"></label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="DdlAccType1" class="form-label small">Account Type<sup style="color: red">*</sup></label>
                                    <asp:DropDownList ID="DdlAccType1" runat="server" CssClass="form-select">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="TxtAccNo" class="form-label small">Account No.<sup style="color: red">*</sup></label>
                                    <asp:TextBox ID="TxtAccNo" runat="server" MaxLength="16" CssClass="form-control small" onchange="validateAlphanumeric(this);"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="TxtBeneHospital" class="form-label small">Bank Account Holder Name <sup style="color: red">*</sup></label>
                                    <asp:TextBox ID="TxtBeneHospital" runat="server" MaxLength="100" CssClass="form-control small" onkeypress="return AllowOnlyAlphabets(event);"></asp:TextBox>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small"></label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <div class="row">
                <div class="col-sm-12 text-center">
                    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="btn btn-primary btn-sm" OnClick="btnBack_Click" OnClientClick="onUpdating()" />
                    <asp:Button ID="BtnSaveTax" runat="server" Text="Save & Next" CssClass="btn btn-primary btn-sm" OnClientClick="return validatePANSection();" OnClick="BtnPanTanDetail_Click" />
                    <div class="col-sm-12 text-center">
                        <asp:Button ID="TxtTDS_Update" runat="server" Text="Update TDS" CssClass="btn btn-primary btn-sm" OnClientClick="onUpdating()" OnClick="BtnTDSUpdate_Click" />
                    </div>
                </div>
                <div class="col-sm-2"></div>
            </div>
        </div>
        <br />
        <div style="width: 100%" class="gridheader"></div>
        <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff" ondeactivate='date1()'></div>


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
    </form>
</body>
</html>
