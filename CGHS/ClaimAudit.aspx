<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimAudit.aspx.cs" Inherits="CGHS_ClaimAudit" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>MSHCS : CGHS Authorization Request</title>
    <%--<link rel="stylesheet" href="../Style.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css?v1.2" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css?v1.7" rel="stylesheet" />
    <script type="text/javascript" src="../HISClientValidate.js"> </script>
    <script type="text/javascript" language="javascript">

        function RdoSurgeryChanged() {
            var rdo = document.getElementsByName('<%=RadSurgery0.ClientID%>');
            for (var x = 0; x < rdo.length; x++) {
                if (rdo[x].checked) {
                    if (rdo[x].value == "0") {

                        document.getElementById('TRSurgery').style.display = '';
                        document.getElementById('TRConsumables').style.display = 'none';
                        document.getElementById('TRConsultaion').style.display = 'none';
                        document.getElementById('TRRoomrent').style.display = 'none';
                        document.getElementById('TRInvestigation').style.display = 'none';
                    }
                    else {
                        document.getElementById('TRSurgery').style.display = 'none';
                        document.getElementById('TRConsumables').style.display = '';
                        document.getElementById('TRConsultaion').style.display = '';
                        document.getElementById('TRRoomrent').style.display = '';
                        document.getElementById('TRInvestigation').style.display = '';
                    }
                    break;
                }
            }
        }

        function PrintForm() {
            document.getElementById('DivBtnRemark').style.display = 'none';
            window.print();
        }

        function validateRemarks() {

            var radioButtons = document.getElementsByName('<%=RadServRet.ClientID%>');
            var ischkd = false;
            for (var x = 0; x < radioButtons.length; x++) {
                if (radioButtons[x].checked) {
                    ischkd = true;
                    break;
                }
            }
            if (!ischkd) {
                alert("Please Choose Serving or Retired !!");
                return false;
            }

            if (document.getElementById('<%=TxtValidDemograph.ClientID %>').value == "Enter Validation Remarks for Patient/Member Information") {
                alert("Please Enter Validator Remarks For Patient Demographics !!");
                document.getElementById('<%=TxtValidDemograph.ClientID %>').focus();
                return false;
            }
            else if (document.getElementById('<%=TxtValidDemograph.ClientID %>').value.length < 3) {
                alert("Please Enter Validator Remarks For Patient Demographics !!");
                document.getElementById('<%=TxtValidDemograph.ClientID %>').focus();
                return false;
            }

            radioButtons = document.getElementsByName('<%=RadEligibility.ClientID%>');
            ischkd = false;
            for (var x = 0; x < radioButtons.length; x++) {
                if (radioButtons[x].checked) {
                    ischkd = true;
                    break;
                }
            }
            if (!ischkd) {
                alert("Please Choose Provider Eligibility for Procedure !!");
                return false;
            }

            radioButtons = document.getElementsByName('<%=RadEntitlement.ClientID%>');
            ischkd = false;
            for (var x = 0; x < radioButtons.length; x++) {
                if (radioButtons[x].checked) {
                    ischkd = true;
                    break;
                }
            }
            if (!ischkd) {
                alert("Please Choose Entitlement !!");
                return false;
            }

            radioButtons = document.getElementsByName('<%=RadTreatNature.ClientID%>');
            ischkd = false;
            for (var x = 0; x < radioButtons.length; x++) {
                if (radioButtons[x].checked) {
                    ischkd = true;
                    break;
                }
            }
            if (!ischkd) {
                alert("Please Choose Admission/Treatment Nature !!");
                return false;
            }

            if (document.getElementById('<%=TxtRem2.ClientID %>').value == "Enter Validation Remarks for Treatment") {
                alert("Please Enter Claims Validation Remarks for Treatment !!");
                document.getElementById('<%=TxtRem2.ClientID %>').focus();
                return false;
            }
            else if (document.getElementById('<%=TxtRem2.ClientID %>').value.length < 3) {
                alert("Please Enter Claims Validation Remarks for Treatment !!");
                document.getElementById('<%=TxtRem2.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=TxtValidation.ClientID %>').value == "Enter Validation Summary") {
                alert("Please Enter Claims Validation Remarks !!");
                document.getElementById('<%=TxtValidation.ClientID %>').focus();
                return false;
            }
            else if (document.getElementById('<%=TxtValidation.ClientID %>').value.length < 3) {
                alert("Please Enter Claims Validation Remarks !!");
                document.getElementById('<%=TxtValidation.ClientID %>').focus();
                return false;
            }
        }

        function validatePayerRemarks() {
            if (document.getElementById('<%=TxtCGHSRem.ClientID %>').value == "Enter Payer/CGHS Validation Remarks") {
                alert("Please Enter Payer Validation Remarks !!");
                document.getElementById('<%=TxtCGHSRem.ClientID %>').focus();
                return false;
            }
            else if (document.getElementById('<%=TxtCGHSRem.ClientID %>').value.length < 5) {
                alert("Please Enter Payer Validation Remarks !!");
                document.getElementById('<%=TxtCGHSRem.ClientID %>').focus();
                return false;
            }
        }
    </script>
</head>
<body ondragstart="return false" draggable="false" onload="RdoSurgeryChanged();">
    <form id="form1" runat="server">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
        <div class="form-header" id="myHeader">
            <h6>Online Claims Audit Information</h6>
        </div>
        <div class="container-fluid">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1"></a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Claim Ref ID:</label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="LBLRefId" runat="server" CssClass="form-label small"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Claim History Id:</label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="LBLHistoryId" runat="server" CssClass="form-label small"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="card-header col-sm-12">
                                    <a>Patient Information</a>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Patient Name</label>
                                    <asp:Label CssClass="form-label-value small" ID="lblpname" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Office in which Employed/Retired</label>
                                    <asp:Label CssClass="form-label-value small" ID="lblcorporate" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Age</label>
                                    <asp:Label CssClass="form-label-value small" ID="lblage" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3" runat="server" id="TDempId" visible="false">
                                    <label for="" class="form-label small">Employee ID</label>
                                    <asp:Label CssClass="form-label-value small" ID="lblcid" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Sex</label>
                                    <asp:Label CssClass="form-label-value small" ID="lblsex" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Card Holder Name</label>
                                    <asp:Label CssClass="form-label-value small" ID="lblempname" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Payer</label>
                                    <asp:Label CssClass="form-label-value small" ID="lbltpa" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Relation</label>
                                    <asp:Label CssClass="form-label-value small" ID="lblrelation" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Card No.</label>
                                    <asp:Label CssClass="form-label-value small" ID="lblpolno" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Card Type</label>
                                    <asp:Label CssClass="form-label-value small" ID="lblpoltype" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Patient IP No.</label>
                                    <asp:Label CssClass="form-label-value small" ID="LBLIPNo" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label small" ID="LblPayerDispensary" runat="server"></asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="Lblcghsdisp1" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Address</label>
                                    <asp:Label CssClass="form-label-value small" ID="lbladdr" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Patient Payer/CGHS/ECHS Beneficiary ID</label>
                                    <asp:Label CssClass="form-label-value small" ID="lbltpaid" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">City</label>
                                    <asp:Label CssClass="form-label-value small" ID="LBLPatientCity" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3" id="TDuhid" runat="server" visible="false">
                                    <label for="" class="form-label small">Individual Id No. (UHID)</label>
                                    <asp:Label CssClass="form-label-value small" ID="PatientUHID" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">E-Mail ID</label>
                                    <asp:Label CssClass="form-label-value small" ID="lblmail" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Mobile No./Telephone</label>
                                    <asp:Label CssClass="form-label-value small" ID="lblmobile" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Authorization Number</label>
                                    <asp:Label CssClass="form-label-value small" ID="LblPreAuth" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Entitlement (Room type at Hospital)</label>
                                    <asp:Label CssClass="form-label-value small" ID="lblentitle" runat="server"></asp:Label>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="card-header col-sm-12"><a>CGHS/ECHS/Payer Card Holder/Member Information</a></div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Card Holder/Member Name</label>
                                    <asp:Label CssClass="form-label-value small" ID="PhNameLB" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Serving or Retired<sup>*</sup></label>
                                    <asp:Label CssClass="form-label-value small" ID="UHIDLB" runat="server" Visible="false"></asp:Label>
                                    <asp:RadioButtonList CssClass="form-check small" ID="RadServRet" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="Serving" />
                                        <asp:ListItem Value="Retired" />
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Address</label>
                                    <asp:Label CssClass="form-label-value small" ID="PH_AddLB" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Telephone</label>
                                    <asp:Label CssClass="form-label-value small" ID="PhoneLB" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">City</label>
                                    <asp:Label CssClass="form-label-value small" ID="CityLB" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Email</label>
                                    <asp:Label CssClass="form-label-value small" ID="EmailLB" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">Validator Remarks<sup>*</sup></label>
                                    <asp:TextBox CssClass="form-control small" ID="TxtValidDemograph" runat="server" Width="100%" TextMode="MultiLine" Rows="2" MaxLength="500"></asp:TextBox>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server" TargetControlID="TxtValidDemograph"
                                        WatermarkText="Enter Validation Remarks for Patient/Member Information" WatermarkCssClass="form-control" />
                                </div>
                            </div>
                            <div id="DivRef" runat="server" visible="false">
                                <div class="row">
                                    <div class="card-header col-sm-12"><a>Referral/Permission Information</a></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">CGHS Dispensary</label>
                                        <asp:Label CssClass="form-label-value small" ID="LblCghsDisp" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Permission Letter No.</label>
                                        <asp:Label CssClass="form-label-value small" ID="LblRefLetterNo" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Dispensary In-Charge</label>
                                        <asp:Label CssClass="form-label-value small" ID="LblDispCMO" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Advised By (Dr.)</label>
                                        <asp:Label CssClass="form-label-value small" ID="Lbladvisedby" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Date of Issue & Validity</label>
                                        <asp:Label CssClass="form-label-value small" ID="LblDateValidity" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Referred Hospital</label>
                                        <asp:Label CssClass="form-label-value small" ID="LblRefHospital" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Treatment Referred For</label>
                                        <asp:Label CssClass="form-label-value small" ID="Lbladailment" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <label for="" class="form-label small">Approved Admission Date</label>
                                        <asp:Label CssClass="form-label-value small" ID="Lbladdate" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="card-header col-sm-12"><a>Admission Information</a></div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <label for="" class="form-label small">Provisional Diagnosis</label>
                                    <asp:Label CssClass="form-label-value small" ID="LblprovDiag" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Provider Eligibility for Procedure<sup>*</sup></label>
                                    <asp:RadioButtonList CssClass="form-check small" ID="RadEligibility" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="Yes" />
                                        <asp:ListItem Value="No" />
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Room  Entitlement<sup>*</sup></label>
                                    <asp:RadioButtonList CssClass="form-check small" ID="RadEntitlement" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="0">General</asp:ListItem>
                                        <asp:ListItem Value="1">Semi-Private</asp:ListItem>
                                        <asp:ListItem Value="2">Private</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Admission Date and Time</label>
                                    <asp:Label CssClass="form-label-value small" ID="ConfirmAddmDateLB" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Admission Type</label>
                                    <asp:RadioButtonList CssClass="form-check small" ID="RadAdtype" runat="server" Enabled="False" RepeatDirection="Horizontal">
                                        <asp:ListItem>Referral</asp:ListItem>
                                        <asp:ListItem>Emergency</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Patient Status at Discharge</label>
                                    <asp:Label CssClass="form-label-value small" ID="ConfirmPatientStatusLB" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small"><span>Notes:</span></label>
                                    <asp:Label CssClass="form-label-value small" ID="ConfirmNotesLB" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">First Occurence Date</label>
                                    <asp:Label CssClass="form-label-value small" ID="ConfirmFODLB" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Discharge Date and Time</label>
                                    <asp:Label CssClass="form-label-value small" ID="ConfirmDischargeDate" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Admission/Treatment Nature<sup>*</sup></label>
                                    <asp:RadioButtonList CssClass="form-check small" ID="RadTreatNature" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem>Curative</asp:ListItem>
                                        <asp:ListItem>Investigative</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Patient Paid Net Amount</label>
                                    <asp:Label CssClass="form-label-value small" ID="ConfirmPaidAmtLB" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-6">
                                    <div class="input-group-row">
                                        <asp:TextBox ID="TxtRem2" runat="server" Width="100%" TextMode="MultiLine" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="TxtRem2" WatermarkText="Enter Validation Remarks for Treatment" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox1" runat="server" Width="100%" TextMode="MultiLine" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender23" runat="server" TargetControlID="TextBox1" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Principal Diagnosis:</label>
                                    <asp:Label CssClass="form-label-value small" ID="ConfirmPrincipleDiagnoLB" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Other Diagnosis Information:</label>
                                    <asp:Label CssClass="form-label-value small" ID="ConfirmOthDiagnoLB" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Procedure Code</label>
                                    <asp:Label CssClass="form-label-value small" ID="ConfirmProcedureCodeLB" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Procedure description</label>
                                    <asp:Label CssClass="form-label-value small" ID="ConfirmProcDescLB" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">If Emergency Admission Justified by Treating Doctor</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadJustify" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem3" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                            TargetControlID="TxtRem3" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox2" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender24" runat="server"
                                            TargetControlID="TextBox2" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">If Period of Stay is Reasonable</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadStay" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem4" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server"
                                            TargetControlID="TxtRem4" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox3" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender25" runat="server"
                                            TargetControlID="TextBox3" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="card-header col-sm-12"><a>Reports & Bills Validation</a></div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">Discount On Cash Payment</label>
                                    <asp:RadioButtonList CssClass="form-check small" ID="RadDisccash" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="Yes" />
                                        <asp:ListItem Value="No" />
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">Discharge Summary</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="Radds" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem5" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server"
                                            TargetControlID="TxtRem5" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox4" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender26" runat="server"
                                            TargetControlID="TextBox4" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">Prescriptions & Bills</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="Radbills" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem6" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server"
                                            TargetControlID="TxtRem6" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <br />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox5" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server"
                                            TargetControlID="TextBox5" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">Investigation & Test Reports</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadTest" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem7" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server"
                                            TargetControlID="TxtRem7" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox6" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender28" runat="server"
                                            TargetControlID="TextBox6" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">Implant Details & Bills</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="Radimplant" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem8" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server"
                                            TargetControlID="TxtRem8" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox7" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender29" runat="server"
                                            TargetControlID="TextBox7" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="card-header col-sm-12"><a>Treatment Details Validation</a></div>
                            </div>
                            <div class="row">
                                <div class="col-sm-4">
                                    <label for="" class="form-label small">If treatment is as per present Illness</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadIllness" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem9" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server"
                                            TargetControlID="TxtRem9" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox8" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender30" runat="server"
                                            TargetControlID="TextBox8" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                                <div class="col-sm-2"></div>
                                <div class="col-sm-4">
                                    <label for="" class="form-label small">If any investigation is ir-relevant</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadIrelvInvst" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem10" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server"
                                            TargetControlID="TxtRem10" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox9" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender31" runat="server"
                                            TargetControlID="TextBox9" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                                <div class="col-sm-2">
                                    <label for="" class="form-label small">Cost of ir-relevant Tests</label>
                                    <div class="input-group-row">
                                        <asp:TextBox CssClass="form-control small" ID="TxtCostTest" runat="server" MaxLength="10"></asp:TextBox>
                                        &#x20B9;
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-4">
                                    <label for="" class="form-label small">Ir-relevant Prescriptions</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadPres1" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem11" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server"
                                            TargetControlID="TxtRem11" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox10" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender32" runat="server"
                                            TargetControlID="TextBox10" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                                <div class="col-sm-2">
                                    <label for="" class="form-label small">Cost of Such Prescriptions</label>
                                    <div class="input-group-row">
                                        <asp:TextBox CssClass="form-control small" ID="TxtCostPres" runat="server" MaxLength="10"></asp:TextBox>
                                        &#x20B9;
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <label for="" class="form-label small">Ir-relevant Procedures</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadIrProc" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtIrProc" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender22" runat="server"
                                            TargetControlID="TxtIrProc" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox11" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender33" runat="server"
                                            TargetControlID="TextBox11" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                                <div class="col-sm-2">
                                    <label for="" class="form-label small">Cost of Such Procedures</label>
                                    <div class="input-group-row">
                                        <asp:TextBox CssClass="form-control small" ID="TxtCostProc" runat="server" MaxLength="10"></asp:TextBox>
                                        &#x20B9;
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-4">
                                    <label for="" class="form-label small">Non-Medical Expenses</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadNonMed" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem12" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server"
                                            TargetControlID="TxtRem12" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox12" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender34" runat="server"
                                            TargetControlID="TextBox12" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                                <div class="col-sm-2">
                                    <label for="" class="form-label small">Cost of Non-Medical Expenses</label>
                                    <div class="input-group-row">
                                        <asp:TextBox CssClass="form-control small" ID="TxtCostNonMed" runat="server" MaxLength="10"></asp:TextBox>
                                        &#x20B9;
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <label for="" class="form-label small">Whether Expenses are charged as per agreed Tariff</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadCGHStariff" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem13" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server"
                                            TargetControlID="TxtRem13" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox13" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender35" runat="server"
                                            TargetControlID="TextBox13" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                                <div class="col-sm-2">
                                    <label for="" class="form-label small">Cost of Such Expenses</label>
                                    <div class="input-group-row">
                                        <asp:TextBox CssClass="form-control small" ID="TxtCostCGHSTariff" runat="server" MaxLength="10"></asp:TextBox>
                                        &#x20B9;
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">Whether Package rate are adhered for following</label>
                                    <asp:RadioButtonList CssClass="form-check small" ID="RadSurgery0" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="1" Selected="True">Conservative Line of Treatment</asp:ListItem>
                                        <asp:ListItem Value="0">Surgery</asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                                <div class="col-sm-6" id="TRRoomrent" style="display: none;">
                                    <label for="" class="form-label small">Room Rent</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadRent" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem14" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server"
                                            TargetControlID="TxtRem14" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox14" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender36" runat="server"
                                            TargetControlID="TextBox14" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6" id="TRInvestigation" style="display: none;">
                                    <label for="" class="form-label small">Investigations</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="Radinv" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem15" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server"
                                            TargetControlID="TxtRem15" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox15" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender37" runat="server"
                                            TargetControlID="TextBox15" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                                <div class="col-sm-6" id="TRConsultaion" style="display: none;">
                                    <label for="" class="form-label small">Consultation</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="Radsurgery" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem16" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender16" runat="server"
                                            TargetControlID="TxtRem16" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox16" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender38" runat="server"
                                            TargetControlID="TextBox16" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6" id="TRConsumables" style="display: none;">
                                    <label for="" class="form-label small">Consumables</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="RadConsum" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem17" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server"
                                            TargetControlID="TxtRem17" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox17" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender39" runat="server"
                                            TargetControlID="TextBox17" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                                <div class="col-sm-6" id="TRSurgery" style="display: none;">
                                    <label for="" class="form-label small">Surgery</label>
                                    <div class="input-group-row">
                                        <asp:RadioButtonList CssClass="form-check small" ID="Radsurgery1" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Yes" />
                                            <asp:ListItem Value="No" />
                                        </asp:RadioButtonList>
                                        <asp:TextBox CssClass="form-control small" ID="TxtRem16_1" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender21" runat="server"
                                            TargetControlID="TxtRem16_1" WatermarkText="Enter Validator Remarks" WatermarkCssClass="form-control" />
                                        <asp:TextBox CssClass="form-control small" ID="TextBox18" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender40" runat="server"
                                            TargetControlID="TextBox18" WatermarkText="Enter Payer/CGHS/ECHS Remarks" WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                            </div>
                            <div class="row" id="TR_Matern" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <label for="" class="form-label small">In case Of Maternity</label>
                                </div>
                            </div>
                            <div class="row" id="TR_Matern1" runat="server" visible="false">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Number of Living Children</label>
                                </div>
                                <div class="col-sm-3" colspan="3">
                                    <asp:TextBox CssClass="form-control small" ID="TxtNumber" runat="server" MaxLength="2"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row" id="TR_Matern2" runat="server" visible="false">
                                <div class="col-sm-3">
                                    <label for="" class="form-label small">Whether any limitations on Gravida status applied?</label>
                                </div>
                                <div class="col-sm-3" colspan="3">
                                    <asp:RadioButtonList CssClass="form-check small" ID="Radmaternity" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="Yes" />
                                        <asp:ListItem Value="No" />
                                    </asp:RadioButtonList>
                                    <asp:TextBox CssClass="form-control small" ID="TxtRem18" runat="server" Width="100%" MaxLength="500"></asp:TextBox>
                                    <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server"
                                        TargetControlID="TxtRem18"
                                        WatermarkText="Enter Validator Remarks"
                                        WatermarkCssClass="form-control" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">Claims Validation Summary<sup>*</sup></label>
                                    <div class="input-group-row">
                                        <asp:TextBox CssClass="form-control small" ID="TxtValidation" runat="server" TextMode="MultiLine" Width="100%" Rows="2" MaxLength="1000" ReadOnly="true"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server"
                                            TargetControlID="TxtValidation"
                                            WatermarkText="Enter Validation Summary"
                                            WatermarkCssClass="form-control" />
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Label CssClass="form-label-value small" ID="LblValidatorTime" runat="server"></asp:Label>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="BtnClaimRem" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">CGHS/Payer Validation Remarks</label>
                                    <div class="input-group-row">
                                        <asp:TextBox CssClass="form-control small" ID="TxtCGHSRem" runat="server" TextMode="MultiLine" Width="100%" Rows="2" MaxLength="1000" ReadOnly="true"></asp:TextBox>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender20" runat="server"
                                            TargetControlID="TxtCGHSRem"
                                            WatermarkText="Enter Payer/CGHS Validation Remarks"
                                            WatermarkCssClass="form-control" />
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label CssClass="form-label small" ID="LblCGHSValidator" runat="server"></asp:Label>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="BtnCGHSRem" />
                                            <asp:AsyncPostBackTrigger ControlID="BtnPrint" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div>
                                <div class="text-center" style="vertical-align: top;" id="DivBtnRemark">
                                    <asp:Button ID="BtnClaimRem" runat="server" Text="Update Validation Remarks" CssClass="btn btn-primary btn-sm" Visible="false" OnClick="BtnClaimRem_Click" OnClientClick="return validateRemarks();" />
                                    <asp:Button ID="BtnCGHSRem" runat="server" Text="Update CGHS Remarks" CssClass="btn btn-primary btn-sm" Visible="false" OnClick="BtnCGHSRem_Click" OnClientClick="return validatePayerRemarks();" />
                                    <asp:Button ID="BtnPrint" runat="server" Text="Print" CssClass="btn btn-primary btn-sm" OnClick="BtnPrint_Click" />
                                </div>
                                <div style="height: 60px;"></div>
                                <asp:Label ID="UAuditor" runat="server" CssClass="form-label small" Width="49%"></asp:Label>
                                <asp:Label ID="ProvidorAuth" runat="server" CssClass="form-label small" Width="49%"></asp:Label>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </form>
</body>
</html>
