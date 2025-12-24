<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HospitalEmpanelmentHistory.aspx.cs" Inherits="LabSync_HospitalEmpanelmentHistory" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Entity Empanellment Management </title>
    <%--<link rel="stylesheet" href="../stylesync.css" type="text/css" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 450;
            var y = 100;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }


        function txtvalidate(eventRef) {
            var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
            if (keyCode >= 97 && keyCode <= 122) {
                return true;
            }
            else if (keyCode >= 48 && keyCode <= 57) {
                return true;
            }
            else if (keyCode >= 65 && keyCode <= 90) {
                return true;
            }
            else if ((keyCode == 95) || (keyCode == -1) || (keyCode == 8) || (keyCode == 47) || (keyCode == 45)) {
                return true;
            }
            else {
                return false;
            }
        }


        function FloatValidate(eventRef) {
            if (DigitValidate(eventRef) == false) {
                var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
                if (keyCode == 46) { return true; }
                else { return false; }
            }
            else { return true; }
        }

        function Validatorstatus() {
            var status = document.getElementById('<%=DdlValidationStatus.ClientID %>').selectedIndex;
            if (status == "0") {
                alert("Please Select Validator Status !!");
                return false;
            }
            if (status == "1") {
                if (document.getElementById('<%=TxtValidationRemarks.ClientID%>').value.length < 5) {
                    alert("Please Enter Validator Status Remark !!");
                    return false;
                }
            }
            document.getElementById("<%=BtnValidate.ClientID%>").style.visibility = 'hidden';
            setTimeout("document.getElementById('<%=BtnValidate.ClientID%>').style.visibility='visible'", 10000)
        }

        function Approverstatus() {
            var status = document.getElementById('<%=DdlStatusPayer.ClientID %>').selectedIndex;
            if (status == "0") {
                alert("Please Select Approver Status !!");
                return false;
            }
            if ((status != "2")) {
                if (document.getElementById('<%=TxtpayerRemark.ClientID%>').value.length < 5) {
                    alert("Please Enter Aprover Status Remark !!");
                    return false;
                }
            }
            document.getElementById("<%=BtnPayerSubmit.ClientID%>").style.visibility = 'hidden';
            setTimeout("document.getElementById('<%=BtnPayerSubmit.ClientID%>').style.visibility='visible'", 10000)
        }

    </script>
    <style type="text/css">
        .headerContent2 {
            color: white;
            font-family: Verdana;
            font-size: 0.8rem !important;
            background-color: #6aa7da;
            text-align: left;
            font-weight: 400;
        }
    </style>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
        <div class="container-fluid">
            <a id="a_ppnhome" href="" class="btn btn-primary btn-sm" runat="server">&nbsp; < Back &nbsp; </a>
        </div>
        <br />
        <div class="form-header" id="myHeader">
            <h6>Hospital Empanelment History</h6>
        </div>
        <div class="container-fluid">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Hospital Empanelment History: Ref ID:
                        <asp:HyperLink ID="HyperLinkRefNo" runat="server" Width="22%"></asp:HyperLink><asp:Label class="form-label small" ID="LBLHistoryId" runat="server" Visible="false"></asp:Label>
                            <asp:Label class="form-label small" ID="LblLockedBy" runat="server" ForeColor="red"></asp:Label></a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row">
                                <asp:Label class="form-label small" ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                                <asp:GridView ID="HistoryGridView" runat="server" CssClass="gridView" DataKeyNames="HID,REFNO" AutoGenerateColumns="False" OnRowCommand="HistoryGridView_RowCommand" OnRowDataBound="HistoryGridView_RowDataBound">
                                    <Columns>
                                        <asp:HyperLinkField DataTextField="HID" DataNavigateUrlFields="HID,REFNO" DataNavigateUrlFormatString="HospitalEmpanelmentHistory.aspx?refno={1}&amp;HID={0}" HeaderText="History Id" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PROVIDER_STATUS" HeaderText="Hospital Request" />
                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="VALIDATOR_STATUS" HeaderText="Validator Response" />
                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="APPROVE_STATUS" HeaderText="Payer Response" />
                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="CURRENT_STATUS" HeaderText="Status" />
                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="PROVIDER_SUBMIT_TIME1" HeaderText="Submit Time" />
                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="VALIDATOR_TIME1" HeaderText="Validation Time" />
                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="APPROVE_TIME1" HeaderText="Process Time" />
                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TATV" HeaderText="TAT-V" />
                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="TATA" HeaderText="TAT-P" />
                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="VALIDATOR_BY" HeaderText="Validator ID" />
                                        <asp:BoundField ControlStyle-CssClass="form-label small" DataField="APPROVE_BY" HeaderText="Payer ID" />
                                        <asp:TemplateField HeaderText="Validator Letter">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LBValLetter" runat="server" CommandName="ValDownload" Text="View"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Payer Letter">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LBAppLetter" runat="server" CommandName="AppDownload" Text="View"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle CssClass="form-label small" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <div id="accordion2">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse2">Hospital/Provider Empanelment Demographic Information </a>
                    </div>
                    <div id="collapse2" class="collapse show" data-bs-parent="#accordion2">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="LblPayerName LblPayerCode" class="form-label small">Payer</label>
                                    <asp:Label class="form-label-value small" ID="LblPayerName" runat="server"></asp:Label>
                                    <asp:Label class="form-label-value small" ID="LblPayerCode" runat="server" Visible="false"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblPayerScheme" class="form-label small">Payer Scheme</label>
                                    <asp:Label class="form-label-value small" ID="LblPayerScheme" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblEntityName" class="form-label small">Provider Entity Name</label>
                                    <asp:Label class="form-label-value small" ID="LblEntityName" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblProviderOwnership" class="form-label small">Hospital/Provider Ownership</label>
                                    <asp:Label class="form-label-value small" ID="LblProviderOwnership" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="lblHospSpeciality" class="form-label small">Hospital Speciality</label>
                                    <asp:Label class="form-label-value small" ID="lblHospSpeciality" runat="server"></asp:Label>
                                    <asp:Label class="form-label-value small" ID="LblProviderNew" runat="server" Visible="false"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblProviderType" class="form-label small">Hospital/Diagnostic Center/Autism Treating Center</label>
                                    <asp:Label class="form-label-value small" ID="LblProviderType" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblAddress" class="form-label small">Address (Site, Street, Area)</label>
                                    <asp:Label class="form-label-value small" ID="LblAddress" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="lblHospSubType" class="form-label small">Hospital Type</label>
                                    <asp:Label class="form-label-value small" ID="lblHospSubType" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="LblCity" class="form-label small">City/Location</label>
                                    <asp:Label class="form-label-value small" ID="LblCity" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblPincode" class="form-label small">Pincode</label>
                                    <asp:Label class="form-label-value small" ID="LblPincode" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblDistrict" class="form-label small">District</label>
                                    <asp:Label class="form-label-value small" ID="LblDistrict" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblLandmark" class="form-label small">Landmark</label>
                                    <asp:Label class="form-label-value small" ID="LblLandmark" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="LblState" class="form-label small">State</label>
                                    <asp:Label class="form-label-value small" ID="LblState" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblCountry" class="form-label small">Country</label>
                                    <asp:Label class="form-label-value small" ID="LblCountry" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblEntityTelephone" class="form-label small">Telephone</label>
                                    <asp:Label class="form-label-value small" ID="LblEntityTelephone" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblEntityMobile" class="form-label small">Mobile</label>
                                    <asp:Label class="form-label-value small" ID="LblEntityMobile" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="LblEntityFax" class="form-label small">Fax</label>
                                    <asp:Label class="form-label-value small" ID="LblEntityFax" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblEntityEmail" class="form-label small">Email</label>
                                    <asp:Label class="form-label-value small" ID="LblEntityEmail" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblAlternateContactNo" class="form-label small">Alternate Contact No.</label>
                                    <asp:Label class="form-label-value small" ID="LblAlternateContactNo" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblAlternateEmail" class="form-label small">Alternate Email Id</label>
                                    <asp:Label class="form-label-value small" ID="LblAlternateEmail" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6 small">
                                    <label for="LblAlternateAddress" class="form-label small">Alternate Communication Address</label>
                                    <asp:Label class="form-label-value small" ID="LblAlternateAddress" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="Lblweblink" class="form-label small">Web Address</label>
                                    <asp:Label class="form-label-value small" ID="Lblweblink" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="lblNABH_GOI_Standard" class="form-label small">NABH/GOI Standard</label>
                                    <asp:Label class="form-label-value small" ID="lblNABH_GOI_Standard" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="lblMD_CEO" class="form-label small">MD/CEO</label>
                                    <asp:Label class="form-label-value small" ID="lblMD_CEO" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="lblMDDepartment" class="form-label small">MD Department</label>
                                    <asp:Label class="form-label-value small" ID="lblMDDepartment" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblMDName" class="form-label small">MD/CEO Name</label>
                                    <asp:Label class="form-label-value small" ID="LblMDName" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblMDMobile" class="form-label small">MD/CEO Mobile</label>
                                    <asp:Label class="form-label-value small" ID="LblMDMobile" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="LblMDEmail" class="form-label small">MD/CEO Email</label>
                                    <asp:Label class="form-label-value small" ID="LblMDEmail" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblMDFax" class="form-label small">MD/CEO Fax</label>
                                    <asp:Label class="form-label-value small" ID="LblMDFax" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-12">Medical Care Establishment Registration Details </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <label for="LblHospRegNo" class="form-label small">Registration Number</label>
                                    <asp:Label class="form-label-value small" ID="LblHospRegNo" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblRegDate" class="form-label small">Registration Date</label>
                                    <asp:Label class="form-label-value small" ID="LblRegDate" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblExpiryDate" class="form-label small">Expiry Date</label>
                                    <asp:Label class="form-label-value small" ID="LblExpiryDate" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LBDownloadRegDoc" class="form-label small">Registration Doc (PDF/DOC/JPG)</label>
                                    <asp:LinkButton ID="LBDownloadRegDoc" runat="server" CssClass="btn-link small" OnClick="LBDownloadRegDoc_Click">Registration Doc</asp:LinkButton>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <label for="LBDeclarationDoc" class="form-label small">Declaration form (PDF/DOC/JPG)</label>
                                    <asp:LinkButton ID="LBDeclarationDoc" runat="server" CssClass="btn-link small" OnClick="LBDeclarationDoc_Click">Declaration Doc</asp:LinkButton>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LBHospitalPhoto" class="form-label small">Hospital Photo (PDF/DOC/JPG)</label>
                                    <asp:LinkButton ID="LBHospitalPhoto" runat="server" CssClass="btn-link small" OnClick="LBHospitalPhoto_Click">Hospital Photo</asp:LinkButton>
                                </div>
                                <div class="col-sm-3 small"></div>
                                <div class="col-sm-3 small"></div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12">
                                    <div class="card-header">
                                        <a>Employee Details</a>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_Employee" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="REFNO,HID">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Designation"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="Department"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Name"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Mobile"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column5" HeaderText="Email"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column6" HeaderText="Fax"></asp:BoundField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>

                                </div>
                            </div>


                            <div class="row" style="display: none">
                                <div class="col-sm-12">Accreditations And Certifications</div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_Accreditation" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="REFNO,HID" OnRowCommand="GV_Accreditation_RowCommand">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Accreditation or Certification Type" HeaderStyle-Width="25%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="EFFECTIVE_DATE" HeaderText="Effective Date" HeaderStyle-Width="27%" />
                                            <asp:TemplateField HeaderText="Uploaded File" HeaderStyle-Width="50%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="LBApprovalLetter" runat="server" CommandName="Download" CommandArgument='<%# Eval("UPLOAD_FILE")%>' Text='<%# Eval("UPLOAD_FILE")%>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />

                                    </asp:GridView>
                                    <asp:UpdatePanel ID="UpdatePanelAAC" runat="server">
                                        <ContentTemplate>
                                            <asp:Label class="form-label small" ID="Lblaac1" runat="server" CssClass="bluecontentbold"></asp:Label>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <div id="accordion3">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse3">TAX & PAN Card Details</a>
                    </div>
                    <div id="collapse3" class="collapse show" data-bs-parent="#accordion3">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="LblPANType" class="form-label small">PAN Type</label>
                                    <asp:Label class="form-label-value small" ID="LblPANType" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblProviderPAN" class="form-label small">PAN</label>
                                    <asp:Label class="form-label-value small" ID="LblProviderPAN" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblProviderTAN" class="form-label small">TAN</label>
                                    <asp:Label class="form-label-value small" ID="LblProviderTAN" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblProviderServiceTax" class="form-label small">Service Tax Reg. No.</label>
                                    <asp:Label class="form-label-value small" ID="LblProviderServiceTax" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="LblProviderPANname" class="form-label small">Name on PAN Card</label>
                                    <asp:Label class="form-label-value small" ID="LblProviderPANname" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LBPANDoc" class="form-label small">Scanned PanCard (PDF/JPG/DOC)</label>
                                    <asp:LinkButton ID="LBPANDoc" runat="server" CssClass="btn-link small" OnClick="LBPANDoc_Click">PAN Doc</asp:LinkButton>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblFatherPromoter" class="form-label small"><span style="display: none">Father/Promoter Name</span></label>
                                    <asp:Label class="form-label small" ID="LblFatherPromoter" CssClass="btn-link small" runat="server" Visible="false"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblDoB" class="form-label small"><span style="display: none">Date of Incorporation/ Date of Birth</span></label>
                                    <asp:Label class="form-label small" ID="LblDoB" runat="server" CssClass="btn-link small" Visible="false"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <label for="LblTaxExempt" class="form-label small">Tax Exempt - TDS%</label>
                                    <asp:Label class="form-label-value small" ID="LblTaxExempt" runat="server"></asp:Label>-<asp:Label class="form-label small" ID="LblTDS" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblFromDateExempt LblToDateExempt" class="form-label small">Exempt : From Date - To Date [DD/MM/YYYY]</label>
                                    <asp:Label class="form-label-value small" ID="LblFromDateExempt" runat="server"></asp:Label>
                                    -<asp:Label class="form-label-value small" ID="LblToDateExempt" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblExemptReason" class="form-label small">Tax Exempt Reason</label>
                                    <asp:Label class="form-label-value small" ID="LblExemptReason" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblServiceTaxFrom LblServiceTaxTo" class="form-label small">Service Tax Reg. Validity From-To [DD/MM/YYYY]</label>
                                    <asp:Label class="form-label-value small" ID="LblServiceTaxFrom" runat="server"></asp:Label>
                                    -<asp:Label class="form-label-value small" ID="LblServiceTaxTo" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <label for="LbTaxExempt" class="form-label small">Tax Exempt Certificate (PDF/JPG/DOC)</label>
                                    <asp:LinkButton ID="LbTaxExempt" runat="server" CssClass="btn-link small" OnClick="LbTaxExempt_Click">Tax Exempt Certificate</asp:LinkButton>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LbTANDoc" class="form-label small">TAN Certificate (PDF/JPG/DOC)</label>
                                    <asp:LinkButton ID="LbTANDoc" runat="server" CssClass="btn-link small" OnClick="LbTANDoc_Click">TAN Certificate</asp:LinkButton>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LbServiceTaxDoc" class="form-label small">Service Tax Certificate (PDF/JPG/DOC)</label>
                                    <asp:LinkButton ID="LbServiceTaxDoc" runat="server" CssClass="btn-link small" OnClick="LbServiceTaxDoc_Click">Service Tax Certificate</asp:LinkButton>
                                </div>
                                <div class="col-sm-3 small"></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <div id="accordion4">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse4">Provider Bank A/C Details</a>
                    </div>
                    <div id="collapse4" class="collapse show" data-bs-parent="#accordion4">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="LblBank" class="form-label small">Bank</label>
                                    <asp:Label class="form-label-value small" ID="LblBank" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblBankBranch" class="form-label small">Bank Branch</label>
                                    <asp:Label class="form-label-value small" ID="LblBankBranch" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblBankIFSC" class="form-label small">IFSC Code</label>
                                    <asp:Label class="form-label-value small" ID="LblBankIFSC" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small"></div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="LblAccType" class="form-label small">Account Type</label>
                                    <asp:Label class="form-label-value small" ID="LblAccType" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblAccNo" class="form-label small">Account No.</label>
                                    <asp:Label class="form-label-value small" ID="LblAccNo" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblAccBeneficiary" class="form-label small">Beneficiary Name of the Account</label>
                                    <asp:Label class="form-label-value small" ID="LblAccBeneficiary" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small"></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <div id="accordion5">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse5">Provider Functionaries/Users Details</a>
                    </div>
                    <div id="collapse5" class="collapse show" data-bs-parent="#accordion5">
                        <div class="card-body">
                            <div class="row" style="display: none">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_Functionary" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Functionary Type" HeaderStyle-Width="25%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="FUNCTIONARY" HeaderText="Functionary" HeaderStyle-Width="27%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MOBILE" HeaderText="Mobile" HeaderStyle-Width="12%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="FAX" HeaderText="Fax" HeaderStyle-Width="13%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="EMAIL" HeaderText="Email" HeaderStyle-Width="25%" />
                                        </Columns>
                                        <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                                    </asp:GridView>
                                    <asp:UpdatePanel ID="UpdatePanelfun" runat="server">
                                        <ContentTemplate>
                                            <asp:Label class="form-label small" ID="Lblfun" runat="server" CssClass="bluecontentbold"></asp:Label>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <div id="accordion6">
                <div id="tr_SpecialityDetails" runat="server" class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse6">Speciality Details </a>
                    </div>
                    <div id="collapse6" class="collapse show" data-bs-parent="#accordion6">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:Panel ID="panel1" runat="server"></asp:Panel>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:PlaceHolder ID="panelSpeciality" runat="server"></asp:PlaceHolder>
                                    <asp:GridView CssClass="gridView" ID="GridAff" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True"
                                        HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" DataKeyNames="SPECIALITYID,REFNO,HID" CaptionAlign="Left" AllowPaging="false" OnRowDataBound="GridAff_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="SPECIALITYNAME" HeaderText="Speciality" HeaderStyle-Width="12%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="Available" HeaderStyle-Width="5%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABE_CAMP" HeaderText="Available CAMP" HeaderStyle-Width="7%" Visible="false" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="ANESTHETIST_24BY7" HeaderText="Anesthetist 24x7" HeaderStyle-Width="7%" Visible="false" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="OT" HeaderText="OT" HeaderStyle-Width="7%" Visible="false" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="STERILLITY" HeaderText="Sterillity" HeaderStyle-Width="7%" Visible="false" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="TOTAL_BEDS" HeaderText="Total Beds" HeaderStyle-Width="5%" Visible="false" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="ICU_BEDS" HeaderText="ICU Beds" Visible="false" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="NO_BEDS_POST_OP_FACILITY" HeaderText="#Beds for Post-op facility" Visible="false" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="NO_BEDS_STEP_DOWN_FACILITY" HeaderText="#Beds for Step-down facility" Visible="false" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="EQUIPMENT_IN_THEATRES" HeaderText="Equipment in theatres" HeaderStyle-Width="15%" Visible="false" />
                                            <asp:TemplateField HeaderText="Validator/ISA Approved" Visible="false">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelect1" runat="server" EnableViewState="true" Enabled="false" ToolTip='<%# Eval("VALIDATER_APPROVE")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Payer Approved" Visible="false">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelect" runat="server" EnableViewState="true" Enabled="false" ToolTip='<%# Eval("APPROVER_APPROVE")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row" id="TR_SpecialityV" runat="server">
                                <div class="col-sm-12">
                                    <asp:Button ID="BtnHospSpecialityV" runat="server" Text="Validate Speciality Info" OnClick="BtnHospSpecialityV_click" CssClass="btn btn-primary btn-sm" Visible="false" />
                                    <asp:Button ID="BtnHospSpecialityP" runat="server" Text="Payer Authorization" OnClick="BtnHospSpecialityP_click" CssClass="btn btn-primary btn-sm" Visible="false" />
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label class="form-label small" ID="lblspecialityinfo" runat="server" CssClass="bluecontentbold"></asp:Label>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="BtnHospSpecialityV" />
                                            <asp:AsyncPostBackTrigger ControlID="BtnHospSpecialityP" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <div id="accordion7">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse7">Provider/Hospital Infrastructure</a>
                    </div>
                    <div id="collapse7" class="collapse show" data-bs-parent="#accordion7">
                        <div class="card-body">
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">Provider/Hospital Bed Strength</div>
                                <div class="col-sm-3 small">General Ward Beds (Total)</div>
                                <div class="col-sm-3 small">No. of Beds (Male)</div>
                                <div class="col-sm-3 small">No. of Beds (Female)</div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblTotalBeds" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblTotalBedsGen" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblBedsMale" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblBedsFemale" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <div id="accordion8">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse8">THEATRES Infrastructure</a>
                    </div>
                    <div id="collapse8" class="collapse show" data-bs-parent="#accordion8">
                        <div class="card-body">
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">General Ward Theatres</div>
                                <div class="col-sm-3 small">ICU facility (No. of beds)</div>
                                <div class="col-sm-3 small">Post-op facility(No. of beds)</div>
                                <div class="col-sm-3 small">Step-down facility(No. of beds)</div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblGeneralWardsTheatres" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblICUBeds" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblPostOpBeds" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblStepDownBeds" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <div id="accordion9">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse9">General Infrastructure</a>
                    </div>
                    <div id="collapse9" class="collapse show" data-bs-parent="#accordion9">
                        <div class="card-body">

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GVcategoryDetails" runat="server" AutoGenerateColumns="False" AllowSorting="True"
                                        HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" DataKeyNames="CATEGORYID" OnRowCommand="GVcategoryDetails_RowCommand" OnRowDataBound="GVcategoryDetails_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Category" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="Available" Visible="false" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="TOTAL_BEDS" HeaderText="Total Beds" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="NO_BEDS_FEMALE" HeaderText="#Beds for Female" Visible="false" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="NO_BEDS_MALE" HeaderText="#Beds for Male" Visible="false" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="EQUIPMENTS" HeaderText="Equipments" Visible="false" />

                                            <asp:TemplateField HeaderText="Equipment Photo File" Visible="false">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="LBApprovalLetter" runat="server" CommandName="Download" CommandArgument='<%# Eval("EQUPMENT_PHOTO_FILE")%>' Text='<%# Eval("EQUPMENT_PHOTO_FILE")%>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Validator/ISA Approved" Visible="false">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkValidator" runat="server" EnableViewState="true" ToolTip='<%# Eval("VALIDATER_APPROVE")%>' Enabled="false" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Payer Approved" Visible="false">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkApprover" runat="server" EnableViewState="true" ToolTip='<%# Eval("APPROVER_APPROVE")%>' Enabled="false" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row" id="TR_CategoryV" runat="server" style="display: none">
                                <div class="col-sm-12">
                                    <asp:Button ID="BtnCategoryV" runat="server" Text="Validate Category Info" OnClick="BtnCategoryV_click" Visible="false" CssClass="btn btn-primary btn-sm" />
                                    <asp:Button ID="BtnCategoryP" runat="server" Text="Payer Authorization" OnClick="BtnCategoryP_click" Visible="false" CssClass="btn btn-primary btn-sm" />
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label class="form-label small" ID="LblCategoryInfo" runat="server" CssClass="bluecontentbold"></asp:Label>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="BtnCategoryV" />
                                            <asp:AsyncPostBackTrigger ControlID="BtnCategoryP" />
                                            <asp:AsyncPostBackTrigger ControlID="BtnHospSpecialityP" />
                                            <asp:AsyncPostBackTrigger ControlID="BtnHospSpecialityV" />
                                            <asp:AsyncPostBackTrigger ControlID="HistoryGridView" />
                                            <asp:AsyncPostBackTrigger ControlID="DdlStatusPayer" />
                                            <asp:AsyncPostBackTrigger ControlID="BtnReRequest" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="row" id="tr_HospInfraDesignation" runat="server" visible="false">
                                <div class="row">
                                    <div class="col-sm-12">
                                        <label for="" class="form-label small">Radiologist</label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:GridView CssClass="gridView" ID="GV_Radiologist" runat="server" AutoGenerateColumns="False"
                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                            <Columns>
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                <%--<asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" />
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <label for="" class="form-label small">Pathologist</label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:GridView CssClass="gridView" ID="GV_Pathologist" runat="server" Width="100%" AutoGenerateColumns="False"
                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                            <Columns>
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" />
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <label for="" class="form-label small">Sonologist</label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:GridView CssClass="gridView" ID="GV_Sonologist" runat="server" Width="100%" AutoGenerateColumns="False"
                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                            <Columns>
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" />
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <label for="" class="form-label small">Duty Medical Officier</label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:GridView CssClass="gridView" ID="GV_DMO" runat="server" Width="100%" AutoGenerateColumns="False"
                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                            <Columns>
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" />
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <label for="" class="form-label small">Nursing Staff</label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:GridView CssClass="gridView" ID="GV_NursingStaff_Infra" runat="server" Width="100%" AutoGenerateColumns="False"
                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                            <Columns>
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" />
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <label for="" class="form-label small">Other Technicians (ECHO, USG, X-ray etc,.)</label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:GridView CssClass="gridView" ID="GV_OtherTech" runat="server" Width="100%" AutoGenerateColumns="False"
                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                            <Columns>
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" />
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <label for="" class="form-label small">Ambulance Paramedics</label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:GridView CssClass="gridView" ID="GV_Ambulance" runat="server" Width="100%" AutoGenerateColumns="False"
                                            AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                            <Columns>
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>

                            <div class="row" id="tr_AutismInfraDesignation" runat="server" visible="false">
                                <div class="col-sm-12">

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <label for="" class="form-label small">Occupational Therapy</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <asp:GridView CssClass="gridView" ID="GVA_OccupationalTherapy" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="form-label small" />
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <label for="" class="form-label small">Speech & Language Therapy</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <asp:GridView CssClass="gridView" ID="GVA_SpeechLanguageTherapy" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="form-label small" />
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <label for="" class="form-label small">Developmental Therapy</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <asp:GridView CssClass="gridView" ID="GVA_DevelopmentalTherapy" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="form-label small" />
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <label for="" class="form-label small">Psychological Services</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <asp:GridView CssClass="gridView" ID="GVA_PsychologicalServices" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="form-label small" />
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <label for="" class="form-label small">Physiotherapy</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <asp:GridView CssClass="gridView" ID="GVA_Physiotherapy" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="form-label small" />
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <label for="" class="form-label small">Other Therapies</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <asp:GridView CssClass="gridView" ID="GVA_OtherTherapies" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="form-label small" />
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <label for="" class="form-label small">Other Specialists</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <asp:GridView CssClass="gridView" ID="GVA_OtherSpecialists" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="form-label small" />
                                            </asp:GridView>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <label for="" class="form-label small">Additional Facilities</label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <asp:GridView CssClass="gridView" ID="GVA_AdditionalFacilities" runat="server" Width="100%" AutoGenerateColumns="False"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="Link_RowCommand">
                                                <Columns>
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column1" HeaderText="Name" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column2" HeaderText="RegNo" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column3" HeaderText="Qualification" ItemStyle-Width="20%" />
                                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column4" HeaderText="Other Practicing Hospitals" ItemStyle-Width="20%" />
                                                    <%--<asp:BoundField ItemStyle-CssClass="form-label small" DataField="Column5" HeaderText="Documnet" ItemStyle-Width="20%" />--%>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="Column5" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("Column5")%>' Text='<%# Eval("Column5")%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="form-label small" />
                                            </asp:GridView>
                                        </div>
                                    </div>


                                </div>
                            </div>

                            <div class="row" style="display: none">
                                <div class="col-sm-12">
                                    <label for="" class="form-label small">Diagnostic facilities available: (in house)</label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">Basic Diagnostic Details</label>
                                </div>
                                <div class="col-sm-9">
                                    <asp:Label class="form-label small" ID="LblBasicDiagnosticData" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">Pathology and Biochemistry (PDF/JPG/DOC)</label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">ECG</label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">X-Ray/Radiology</label>
                                </div>
                                <div class="col-sm-3 small"></div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <asp:LinkButton ID="LbPathologyDoc" runat="server" OnClick="LbPathologyDoc_Click">Pathology and Biochemistry</asp:LinkButton>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:LinkButton ID="LbECGDoc" runat="server" OnClick="LbECGDoc_Click">ECG Doc</asp:LinkButton>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:LinkButton ID="LbXRayDoc" runat="server" OnClick="LbXRayDoc_Click">X-Ray/Radiology Doc</asp:LinkButton>
                                </div>
                                <div class="col-sm-3 small"></div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">Advanced Diagnostic Facilities Available</label>
                                </div>
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">Details</label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">Document (PDF/JPG/DOC)</label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblAdvanceDiagnosticAvailable" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-6">
                                    <asp:Label class="form-label small" ID="LblAdvanceDiagnosticDetails" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:LinkButton ID="LbAdvanceDiagnosticDoc" runat="server" OnClick="LbAdvanceDiagnosticDoc_Click">Advance Diagnostic Doc</asp:LinkButton>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">If No Advanced Diagnostic, Then TieUp Facility</label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">Distance of TieUp Facility (KM)</label>
                                </div>
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">MoU Document (PDF/JPG/DOC)</label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblTieUpFacility" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblTieUpdistance" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-6">
                                    <asp:LinkButton ID="LbTieUpMoU" runat="server" OnClick="LbTieUpMoU_Click">MoU Doc</asp:LinkButton>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-12">
                                    <label for="" class="form-label small">Critical Facilities Details</label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GridView2" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="" OnRowCommand="GridView2_RowCommand">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Critical facilities" HeaderStyle-Width="25%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="Available" HeaderStyle-Width="13%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="TWENTY4BY7" HeaderText="24x7" HeaderStyle-Width="12%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="WORKING_TIME" HeaderText="If No, Working Hours" HeaderStyle-Width="13%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="IS_INHOUSE" HeaderText="InHouse or OutSourced" HeaderStyle-Width="12%" />
                                            <asp:TemplateField HeaderText="Affidavit File" HeaderStyle-Width="25%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="LBApprovalLetter" runat="server" CommandName="Download" CommandArgument='<%# Eval("UPLOAD_AFFIDAVIT_FILE")%>' Text='<%# Eval("UPLOAD_AFFIDAVIT_FILE")%>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />

                                    </asp:GridView>
                                    <asp:UpdatePanel ID="UpdatePaneCFD" runat="server">
                                        <ContentTemplate>
                                            <asp:Label class="form-label small" ID="LblCriFd" runat="server" CssClass="bluecontentbold"></asp:Label>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-12">
                                    <label for="" class="form-label small">Equipment Details</label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GVEquipment" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                        CaptionAlign="Left" DataKeyNames="" OnRowCommand="GVEquipment_RowCommand">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Equipment Type" HeaderStyle-Width="25%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="NO_EQUIPMENTS" HeaderText="#Equipments" HeaderStyle-Width="25%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="EQUIPMENT_MODELS" HeaderText="Equipment Models" HeaderStyle-Width="25%" />
                                            <asp:TemplateField HeaderText="Uploaded File" HeaderStyle-Width="25%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="LBApprovalLetter" runat="server" CommandName="Download" CommandArgument='<%# Eval("UPLOAD_FILE")%>' Text='<%# Eval("UPLOAD_FILE")%>'></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />

                                    </asp:GridView>
                                    <asp:UpdatePanel ID="UpdateEqup" runat="server">
                                        <ContentTemplate>
                                            <asp:Label class="form-label small" ID="Lblequp" runat="server" CssClass="bluecontentbold"></asp:Label>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-12">
                                    <label for="" class="form-label small">Anesthetist Details</label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">Round the clock anesthetist facility</label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">Anesthetist</label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">Mobile</label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">Email</label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblAnesthetist24Hrs" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblAnesthetists" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblAnesthetistMobile" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblAnesthetistEmail" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">Registration Number</label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">Qualification</label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">College/University</label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">Years of Experience</label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblAnesthRegNo" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblAnesthEdu" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblAnesthUni" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblAnesthExp" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-12">
                                    <div class="headerContent">
                                        <label for="" class="form-label small">Provider Past Performance</label>
                                    </div>
                                    <div class="headerContent2">
                                        <label for="" class="form-label small">OP and IP Patient Cases Volume</label>
                                    </div>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">Department</label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">#Cases Current Year</label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">#Cases Previous Year</label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">#Cases Two Years in Past</label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">Out-Patients </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblCasesOP1" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblCasesOP2" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblCasesOP3" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">In-Patients</label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblCasesIP1" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblCasesIP2" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:Label class="form-label small" ID="LblCasesIP3" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GVSpecialityPerformance" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="DCTESTID">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="DCTESTNAME" HeaderText="Speciality Code" HeaderStyle-Width="25%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="DESCRIPTION" HeaderText="Speciality" HeaderStyle-Width="25%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="DCTESTNAME" HeaderText="No. Of Cases Current Year" HeaderStyle-Width="13%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="DESCRIPTION" HeaderText="No. Of Cases Previous Year" HeaderStyle-Width="12%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="DCTESTNAME" HeaderText="No. Of Cases 2 Years In Past" HeaderStyle-Width="13%" />
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="DESCRIPTION" HeaderText="Overall % of Bed occupancy Specialty wise" HeaderStyle-Width="12%" />
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />

                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-12">
                                    <label for="" class="form-label small">Specialists Details</label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GridView3" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="REFNO,HID">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="SPECIALIST_NAME" HeaderText="Specialist" HeaderStyle-Width="13%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="SPECIALITYNAME" HeaderText="Speciality" HeaderStyle-Width="12%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="QUALIFICATION" HeaderText="Qualification" HeaderStyle-Width="13%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REGISTRATION_NO" HeaderText="Registration Number" HeaderStyle-Width="12%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="EXPERIENCE" HeaderText="Experience Years" HeaderStyle-Width="13%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="CONTRACT_TYPE" HeaderText="Contract Type" HeaderStyle-Width="12%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="NO_CASES_HANDLED" HeaderText="#Cases Handled" HeaderStyle-Width="13%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MOBILE_NO" HeaderText="Mobile" HeaderStyle-Width="12%"></asp:BoundField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />

                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-12">
                                    <label for="" class="form-label small">Other Staff Details</label>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GridView4" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="REFNO,HID">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="STAFF_NAME" HeaderText="Staff Name" HeaderStyle-Width="13%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="DEPARTMENTID" HeaderText="Department" HeaderStyle-Width="12%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="JOB_ROLE" HeaderText="Job Role" HeaderStyle-Width="13%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="QUALIFICATION" HeaderText="Qualification" HeaderStyle-Width="12%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="EXPERIENCE" HeaderText="Experience Years" HeaderStyle-Width="13%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="CONTRACT_TYPE" HeaderText="Contract Type" HeaderStyle-Width="12%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MOBILE_NO" HeaderText="Mobile" HeaderStyle-Width="9%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" HeaderStyle-Width="16%"></asp:BoundField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />

                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-6">
                                    <label for="" class="form-label small">Details of Faculty-Full time,Consultants, Duty Doctors and Para Medical Staff (DOC/PDF)</label>
                                </div>
                                <div class="col-sm-6">
                                    <asp:LinkButton ID="LbDoc_StaffDoc" runat="server" OnClick="LbDoc_StaffDoc_Click"><label for="" class="form-label small">Staff Details</label></asp:LinkButton>
                                </div>
                            </div>
                            <div class="row" style="display: none">
                                <div class="col-sm-3 small">
                                    <label for="" class="form-label small">Future Expansion Plans</label>
                                </div>
                                <div class="col-sm-9">
                                    <asp:Label class="form-label small" ID="LblFutureExpansionPlan" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <label for="" class="form-label small">Criterion for Empanelment</label>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_Certificates" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCommand="Link_RowCommand"
                                        AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Certificates" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>

                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>
                            </div>
                        </div>
                    </div>
                </div>

                            <br />
            <div id="accordion12">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse12">Medical Infrastructure</a>
                    </div>
                    <div id="collapse12" class="collapse show" data-bs-parent="#accordion12">
                        <div class="card-body">

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_Toilet" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCommand="Link_RowCommand"
                                        AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Barrier free access toilet" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>

                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_Water" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCommand="Link_RowCommand"
                                        AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Drinking Water" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>

                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GVAccess" runat="server" Width="100%" AutoGenerateColumns="False" OnRowCommand="Link_RowCommand"
                                        AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Access" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>

                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GVRamp" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Ramp" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GVLift" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Lift" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_Maintanance" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Maintanance" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_FireSafety" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Fire Safety" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_IMS" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="IMS" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_BMW" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="BMW" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_Laboratory" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Laboratory" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_Imaging" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Imaging" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_Pharmacy" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Pharmacy" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_Ambulance_Criteria" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Ambulance" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_MRD" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="MRD" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>


                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_HIC" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="HIC" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_Operating_Theatre" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Operating Theatre" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_ICU" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="ICU" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_Ward" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Ward" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_BloodBank" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Blood Bank" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row" id="tr_CommonSpecialities" runat="server" visible="false">
                                <div class="col-sm-12">Common for all Specialities</div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_HR" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="HR" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_NursingStaff" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Nursing Staff" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_LaboratoryC" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Laboratory" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_MaintananceC" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Maintanance" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_Radiology" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Radiology" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_ICUC" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="ICU" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GV_Accident" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" OnRowCommand="Link_RowCommand"
                                        CaptionAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" OnRowDataBound="GVAccess_RowDataBound">
                                        <Columns>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Accident and Emergency care" ItemStyle-Width="40%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="AVAILABLE" HeaderText="YES/NO" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="REMARKS" HeaderText="Remarks" ItemStyle-Width="20%"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="DOCUMENT1" runat="server" Checked="true" EnableViewState="true" CommandName="Download" CommandArgument='<%# Eval("DOCUMENT1")%>' Text='<%# Eval("DOCUMENT1")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <div id="accordion10">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse10">Authorized Applicant Information </a>
                    </div>
                    <div id="collapse10" class="collapse show" data-bs-parent="#accordion10">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="LblDepartmentApplicant" class="form-label small">Department</label>
                                    <asp:Label class="form-label-value small" ID="LblDepartmentApplicant" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblApplicantName" class="form-label small">Applicant Name</label>
                                    <asp:Label class="form-label-value small" ID="LblApplicantName" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblApplicantJobRole" class="form-label small">Job Role</label>
                                    <asp:Label class="form-label-value small" ID="LblApplicantJobRole" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblApplicantEmail" class="form-label small">Email ID</label>
                                    <asp:Label class="form-label-value small" ID="LblApplicantEmail" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 small">
                                    <label for="LblApplicantTelephone" class="form-label small">Telephone Number</label>
                                    <asp:Label class="form-label-value small" ID="LblApplicantTelephone" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblApplicantFax" class="form-label small">Fax Number</label>
                                    <asp:Label class="form-label-value small" ID="LblApplicantFax" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small">
                                    <label for="LblApplicantMobile" class="form-label small">Mobile Number</label>
                                    <asp:Label class="form-label-value small" ID="LblApplicantMobile" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 small"></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <div id="accordion11">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse11">Attachments</a>
                    </div>
                    <div id="collapse11" class="collapse show" data-bs-parent="#accordion11">
                        <div class="card-body">
                            <div class="row">
                                <table class="gridView">
                                    <thead>
                                        <tr>
                                            <th>
                                                <label for="">Documents</label></th>
                                            <th>
                                                <label for="">Uploaded Files</label></th>
                                            <th style="width: 30%;">
                                                <label for="">Remarks</label></th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr>
                                            <td>
                                                <label for="LbSignedAppForm" class="form-label small">Signed and Sealed Application Form</label></td>
                                            <td>
                                                <asp:LinkButton ID="LbSignedAppForm" runat="server" OnClick="LbSignedAppForm_Click"></asp:LinkButton></td>
                                            <td>
                                                <asp:Label class="form-label-value small" ID="LblApplicationFormRemarks" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <label for="LbSignedPackageRate" class="form-label small">Signed and Sealed Package Rate List</label></td>
                                            <td>
                                                <asp:LinkButton ID="LbSignedPackageRate" runat="server" CssClass="btn-link small" OnClick="LbSignedPackageRate_Click">Signed and Sealed Package Rate List</asp:LinkButton></td>
                                            <td>
                                                <asp:Label class="form-label-value small" ID="LblPackageRateFileRemarks" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <label for="lbNABH_GOI" class="form-label small">NABH/GOI Standard Certificate</label></td>
                                            <td>
                                                <asp:LinkButton ID="lbNABH_GOI" runat="server" CssClass="btn-link small" OnClick="LbSignedAppForm_Click">NABH/GOI Standard Certificate</asp:LinkButton></td>
                                            <td>
                                                <asp:Label class="form-label-value small" ID="lblNABH_GOI_Remarks" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <label for="lbDocument1" class="form-label small">Document 1</label></td>
                                            <td>
                                                <asp:LinkButton ID="lbDocument1" runat="server" CssClass="btn-link small" OnClick="LbSignedAppForm_Click">Document 1</asp:LinkButton></td>
                                            <td>
                                                <asp:Label class="form-label-value small" ID="lblDocument_Remarks1" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <label for="lbDocument2" class="form-label small">Document 2</label></td>
                                            <td>
                                                <asp:LinkButton ID="lbDocument2" runat="server" CssClass="btn-link small" OnClick="LbSignedAppForm_Click">Document 2</asp:LinkButton></td>
                                            <td>
                                                <asp:Label class="form-label-value small" ID="lblDocument_Remarks2" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <label for="lbDocument3" class="form-label small">Document 3</label></td>
                                            <td>
                                                <asp:LinkButton ID="lbDocument3" runat="server" CssClass="btn-link small" OnClick="LbSignedAppForm_Click">Document 3</asp:LinkButton></td>
                                            <td>
                                                <asp:Label class="form-label-value small" ID="lblDocument_Remarks3" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <label for="lbDocument4" class="form-label small">Document 4</label></td>
                                            <td>
                                                <asp:LinkButton ID="lbDocument4" runat="server" CssClass="btn-link small" OnClick="LbSignedAppForm_Click">Document 4</asp:LinkButton></td>
                                            <td>
                                                <asp:Label class="form-label-value small" ID="lblDocument_Remarks4" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <label for="lbDocument5" class="form-label small">Document 5</label></td>
                                            <td>
                                                <asp:LinkButton ID="lbDocument5" runat="server" CssClass="btn-link small" OnClick="LbSignedAppForm_Click">Document 5</asp:LinkButton></td>
                                            <td>
                                                <asp:Label class="form-label-value small" ID="lblDocument_Remarks5" runat="server"></asp:Label></td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row" id='trCheck' runat="server" visible="false">
                <div class="col-sm-12">
                    DECLARATION:
                    <asp:CheckBox ID="CBDeclaration" runat="server" />
                    We accept the Procedure List with the Respective Rates and the other Terms & Conditions of the Payer Scheme.
                </div>
            </div>
            <div class="row">
                <div class="col-sm-12"></div>
            </div>
            <div class="row" id="TR_Validator" runat="server" visible="false">
                <div class="col-sm-12">
                    <div class="headerContent">Empanelment Request Validation and Verification</div>


                    <div class="row">
                        <div class="col-sm-12">
                            <asp:GridView CssClass="gridView" ID="GV_ValidationRemarks" runat="server" Width="100%"
                                AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                CaptionAlign="Left" AllowPaging="false" OnRowDataBound="GV_ValidationRemarks_RowDataBound" DataKeyNames="MASTER_TYPE_DATA_ID">
                                <Columns>

                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Validation Type" HeaderStyle-Width="25%"></asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA_ID" HeaderText="Validation Code" Visible="false"></asp:BoundField>
                                    <asp:TemplateField HeaderText="Validation Remarks:To Provider">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TxtVRemarksHosp" runat="server" Text='<%# Eval("Val_Remark_provider") %>' Width="96%" MaxLength="500" Enabled="false" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Validation Remarks:To Payer" Visible="false">
                                        <ItemTemplate>
                                            <asp:TextBox ID="TxtVRemarksPayer" runat="server" Text='<%# Eval("Val_Remark_Payer") %>' Width="96%" MaxLength="500" Enabled="false" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                            </asp:GridView>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-3 small">Status</div>
                        <div class="col-sm-3 small">
                            <asp:UpdatePanel ID="UpdatePanel7" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DdlValidationStatus" runat="server" CssClass="content" Visible="false" AutoPostBack="true" OnSelectedIndexChanged="DdlValidationStatus_OnSelectedIndexChanged">
                                    </asp:DropDownList>
                                    <input type="hidden" runat="server" id="HidValidationStatus" />
                                    <asp:Label class="form-label small" ID="LblValidationStatus" runat="server"></asp:Label>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="BtnValidate" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </div>
                        <div class="col-sm-3 small"></div>
                        <div class="col-sm-3 small">
                            <asp:Label class="form-label small" ID="lblvalidatorproc" runat="server" Text=""></asp:Label>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-3 small">
                            Overall Validation Remarks
                        </div>
                        <div class="col-sm-9">
                            <asp:TextBox ID="TxtValidationRemarks" runat="server" MaxLength="2000" Width="98%" TextMode="MultiLine"></asp:TextBox>
                        </div>
                    </div>

                </div>
            </div>
            <br />
            <div class="card">
                <div class="card-body">
                    <div class="row" id="TR_PayerApprover" runat="server" visible="false">
                        <div class="col-sm-12">
                            <div class="card-header"><a>Empanelment Request Final Authorization</a></div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridView" ID="GridView1" runat="server" Width="100%"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" DataKeyNames="MASTER_TYPE_DATA_ID" AlternatingRowStyle-BackColor="GhostWhite"
                                        CaptionAlign="Left" AllowPaging="false" OnRowDataBound="GridView1_RowDataBound">
                                        <Columns>

                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA" HeaderText="Authorization Type" HeaderStyle-Width="25%"></asp:BoundField>
                                            <asp:BoundField ItemStyle-CssClass="form-label small" DataField="MASTER_TYPE_DATA_ID" HeaderText="Authorization Code" Visible="false"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Payer Remarks:To Provider">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="TxtVRemarksHosp" runat="server" Text='<%# Eval("Auth_Remark_provider") %>' Width="96%" MaxLength="500" Enabled="false" />
                                                </ItemTemplate>

                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Payer Remarks:To Payer" Visible="false">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="TxtVRemarksPayer" runat="server" Text='<%# Eval("Auth_Remark_Payer") %>' Width="96%" MaxLength="500" Enabled="false" />
                                                </ItemTemplate>

                                            </asp:TemplateField>

                                        </Columns>
                                        <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>

                                </div>

                            </div>
                            <div class="row">
                                <div class="col-sm-3 form-label small">Status</div>
                                <div class="col-sm-3 small">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="DdlStatusPayer" runat="server" CssClass="form-select small" AutoPostBack="true" OnSelectedIndexChanged="DdlStatusPayer_OnSelectedIndexChanged">
                                            </asp:DropDownList>
                                            <input type="hidden" runat="server" id="hidStatusPayer" />
                                            <asp:Label class="form-label small" ID="LblStatusPayer" runat="server"></asp:Label>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Payer Letter
                                </div>
                                <div class="col-sm-3 small">
                                    <asp:FileUpload ID="FilePayerLetter" runat="server" CssClass="form-control small" />
                                    <asp:LinkButton ID="LbPayerUploadedLetter" runat="server" OnClick="LbPayerUploadedLetter_Click" CssClass="btn-link small">Signed and Sealed Letter</asp:LinkButton>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 form-label small">
                                    Overall Payer Remarks
                                </div>
                                <div class="col-sm-9">
                                    <asp:TextBox ID="TxtpayerRemark" runat="server" MaxLength="2000" Width="98%" TextMode="MultiLine" Visible="false" CssClass="form-control small"></asp:TextBox>
                                    <asp:Label class="form-label small" ID="LblpayerRemark" runat="server" Text=""></asp:Label>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
            <br />
            <div class="row">
                <div class="col-sm-12 text-center">
                    <asp:Button ID="BtnReRequest" runat="server" CssClass="btn btn-primary btn-sm" Text="Re-Request" Visible="false" Width="120px" OnClick="BtnReRequest_Click"></asp:Button>&nbsp;&nbsp;
                <asp:Button ID="BtnValidate" runat="server" CssClass="btn btn-check btn-sm" Text="Validate" Visible="false" Width="120px" OnClick="BtnValidate_Click" OnClientClick="return Validatorstatus();"></asp:Button>&nbsp;&nbsp;
                <asp:Button ID="BtnPayerSubmit" runat="server" CssClass="btn btn-primary btn-sm" Text="Process Request" Visible="false" Width="120px" OnClick="BtnPayerSubmit_Click" OnClientClick="return Approverstatus();"></asp:Button>&nbsp;&nbsp;
                <asp:Button runat="server" ID="BtnUnlock" Text="Unlock" CssClass="btn btn-primary btn-sm" Visible="false" OnClick="BtnUnlock_Click" />
                </div>
            </div>
            <div class="page-footer">
            </div>
        </div>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
            <Animations>
 <OnUpdating>
 <Parallel duration="0">
 
 <ScriptAction Script="onUpdating();" /> 
 </Parallel>
 </OnUpdating>
 <OnUpdated>
 <Parallel duration="0">
 
 <ScriptAction Script="onUpdated();" /> 
 </Parallel> 
 </OnUpdated>
            </Animations>
        </ajaxToolkit:UpdatePanelAnimationExtender>
        <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
            <div class="container">
                <div class="header">Checking...</div>
                <div class="body">
                    <img src="../imagesNew/activity.gif" alt="" />
                </div>
            </div>
        </asp:Panel>
    </form>
</body>
</html>
