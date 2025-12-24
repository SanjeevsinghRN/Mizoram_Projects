<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" EnableEventValidation="false"
    CodeFile="HospitalHistoryView.aspx.cs" Inherits="PPN_Hospital_UI_HospitalHistoryView" ValidateRequest="false"
    Title="MSHCS" %>

<asp:Content ContentPlaceHolderID="head" ID="preenhance" runat="server">
    <%--<link type="text/css" href="../../../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../../../Content/Custom.css" rel="stylesheet" />--%>
    <script type="text/javascript" language="javascript" src="../../../ClaimTPA.js"></script>
    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
    <script type="text/javascript">
        if (document.layers) {
            //Capture the MouseDown event.
            document.captureEvents(Event.MOUSEDOWN);

            //Disable the OnMouseDown event handler.
            document.onmousedown = function () {
                return false;
            };
        }
        else {
            //Disable the OnMouseUp event handler.
            document.onmouseup = function (e) {
                if (e != null && e.type == "mouseup") {
                    //Check the Mouse Button which is clicked.
                    if (e.which == 2 || e.which == 3) {
                        //If the Button is middle or right then disable.
                        return false;
                    }
                }
            };
        }

        //Disable the Context Menu event.
        document.oncontextmenu = function () {
            return false;
        };
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <header class="navbar navbar-default navbar-fixed-top" style="top: 60px; padding-bottom: 0px; width: 100%; background-color: #fff; z-index: 1000;">
        <div class="container-fluid justify-content-center" style="width: 100%;">
            <div class="formheader-mizoram">
                <h3>Preauth History</h3>
            </div>
        </div>
    </header>
    <br />

    <div class="container-fluid1">
        <div class="input-group-row">
            <div id="RefID" class="card-header">
                <asp:Label ID="Lbl_RefID" runat="server" CssClass="form-label small">Ref ID: </asp:Label>
                <a data-bs-toggle="collapse" href="#collapse1">
                    <asp:HyperLink ID="HyperLinkRefNo" runat="server" CssClass="btn-link small">HyperLink</asp:HyperLink>
                </a>
                <asp:Label ID="Lbl_PreauthHisID" runat="server" CssClass="form-label small">PreAuth History Id:</asp:Label>
                <asp:Label CssClass="form-label small" ID="LBLHistoryId" runat="server"></asp:Label>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-12">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:GridView ID="HistoryGridView" runat="server"  CssClass="custom-grid display" RowStyle-HorizontalAlign="Center" AutoGenerateColumns="False" OnRowDataBound="HistoryGridView_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="HOSPREQUEST" HeaderText="Hospital Request" />
                                <asp:BoundField DataField="TPARESPONSE" HeaderText="Payer Response" />
                                <asp:BoundField DataField="preauthstatus" HeaderText="Preauth Status" />
                                <asp:BoundField DataField="authorizedtime" HeaderText="Process Time" />
                                <asp:BoundField DataField="appamount" HeaderText="Approved Amt." />
                                <asp:TemplateField HeaderText="Approval Letter">
                                    <EditItemTemplate>
                                        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="LBApprovalLetter" runat="server" Text="View" OnClick="LBApprovalLetter_Click"></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <HeaderStyle CssClass="form-label small" />
                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                        </asp:GridView>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="HistoryGridView" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
        <div id="accordion1">
            <div class="card" runat="server" id="divPatientInfo">
                <div class="card-header">
                    <a data-bs-toggle="collapse" href="#collapse1">Patient Information</a>
                </div>
                <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Patient Name
        <asp:Label CssClass="form-label-value small" ID="lblpname" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Age
        <asp:Label CssClass="form-label-value small" ID="lblage" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Date of Birth of the Member
        <asp:Label CssClass="form-label-value small" ID="LblMemberDOB" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Sex
        <asp:Label CssClass="form-label-value small" ID="lblsex" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Family Head Name
        <asp:Label CssClass="form-label-value small" ID="lblempname" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                TPA/Payer
        <asp:Label CssClass="form-label-value small" ID="lbltpa" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Relation with Primary Insured/Main Member
        <asp:Label CssClass="form-label-value small" ID="lblrelation" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Family Card No.
        <asp:Label CssClass="form-label-value small" ID="lblpolno" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <%--Karthick Aadhar Card No on 19/01/2015--%>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label small" ID="lblEnrolment" runat="server">Enrolled Type</asp:Label>
                                <asp:Label CssClass="form-label-value small" ID="lblEnrolmentType" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Aadhaar Seeding
        <asp:Label CssClass="form-label-value small" ID="lblAadhaarSeeding" runat="server" />
                                <asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
                            </div>
                            <div class="col-sm-3 form-label small" style="display:none;">
                                Payer Zone
        <asp:Label CssClass="form-label-value small" ID="LblPayerZone" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label small" ID="lblAadharText" runat="server" Style="width: 85%;" Visible="false"></asp:Label>
                                <asp:Label CssClass="form-label-value small" ID="LblAadharCardNo" runat="server" Style="width: 85%;" Visible="false"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-6 row" id="TR_familyType" runat="server">
                                <div class="col-sm-6 form-label small">
                                    Family Type
                    <asp:Label CssClass="form-label-value small" ID="LblFamilyType" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-6 form-label small">
                                    Family Card Type
                    <asp:Label CssClass="form-label-value small" ID="LblFamilyCardType" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="col-sm-6" id="TR_Village" runat="server">
                                <div class="row">
                                    <div class="col-sm-6 form-label small">
                                        Village
                    <asp:Label CssClass="form-label-value small" ID="LblVillage" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-6 form-label small">
                                        District
                    <asp:Label CssClass="form-label-value small" ID="LblDistrict" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Address of Insured
        <asp:Label CssClass="form-label-value small" ID="lbladdr" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                E-Mail ID
        <asp:Label CssClass="form-label-value small" ID="lblmail" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Phone No.
        <asp:Label CssClass="form-label-value small" ID="lblmobile" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                If Patient Has Child
        <asp:Label CssClass="form-label-value small" ID="LblIsChild" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Patient IP No.
        <asp:Label CssClass="form-label-value small" ID="LBLIPNo" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Insurance Company
        <asp:Label CssClass="form-label-value small" ID="LblInscompname" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Reporting Date to Hospital
        <asp:Label CssClass="form-label-value small" ID="LblDateOfNWH" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Martial Status
        <asp:Label CssClass="form-label-value small" ID="LblMaritalStatus" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-label small" style="visibility: hidden">Policy/Card Type</div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label-value small" ID="lblpoltype" runat="server" Style="visibility: hidden"></asp:Label>
                            </div>
                            <div class="form-label small" id="TD_CorporateLbl" runat="server">Corporate</div>
                            <div class="col-sm-3">
                                <span id="TD_CorporateVal" runat="server">
                                    <asp:Label CssClass="form-label-value small" ID="lblcorporate" runat="server" Visible="false"></asp:Label></span>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-label small" id="TD_EmpidLbl" runat="server">
                                Employee ID
                        <span id="TD_EmpidVal" runat="server">
                            <asp:Label CssClass="form-label-value small" ID="lblcid" runat="server"></asp:Label>
                        </span>
                            </div>
                            <div class="form-label small" style="visibility: hidden">
                                Patient TPA/CGHS ID
                        <asp:Label CssClass="form-label-value small" ID="lbltpaid" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" runat="server" id="TRCGHS1">
                            <div class="col-sm-3 form-label small">
                                CGHS/ECHS Token Card Validity
                        <asp:Label CssClass="form-label-value small" ID="LblTokenValid" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div id="accordion2">
            <div class="card" runat="server" id="div1">
                <div class="card-header">
                    <a data-bs-toggle="collapse" href="#collapse2">Referal Details</a>
                </div>
                <div id="collapse2" class="collapse show" data-bs-parent="#accordion2">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Referal Type
                            <asp:Label CssClass="form-label-value small" ID="LblReferalType" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Date of Referal
                            <asp:Label CssClass="form-label-value small" ID="LblReferalDate" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Attendee Name
                            <asp:Label CssClass="form-label-value small" ID="lblAttendeeName" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Referal ID
                            <asp:Label CssClass="form-label-value small" ID="LblReferalId" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Referred Hospital
                            <asp:Label CssClass="form-label-value small" ID="lblReferredHospital" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Patinet village
                            <asp:Label CssClass="form-label-value small" ID="lblReferredPatientVillage" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-6 form-label small">
                                Remarks
                            <asp:Label CssClass="form-label-value small" ID="LblReferalRemark" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div id="accordion3">
            <div class="card" runat="server" id="div2">
                <div class="card-header">
                    <a data-bs-toggle="collapse" href="#collapse3">Patient Medical Information</a>
                </div>
                <div id="collapse3" class="collapse show" data-bs-parent="#accordion3">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Admission Ailment
                            <asp:Label CssClass="form-label-value small" ID="lblaail" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Duration Of Present Ailment
                            <asp:Label CssClass="form-label-value small" ID="lbldurpail" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Ealier History Of Present Ailment
                            <asp:Label CssClass="form-label-value small" ID="lblehpail" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Relevent Clinical Findings
                            <asp:Label CssClass="form-label-value small" ID="lblrcf" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div colspan="4" class="form-label small">
                                Whether present ailment is a 
 complication of any Chronic /
 Pre-Existing disease / Operation
                            <asp:Label CssClass="form-label-value small" ID="lblpay" runat="server"></asp:Label>
                            </div>

                        </div>
                        <div class="row">
                            <div colspan="4" class="form-label small">
                                Whether present illness is due to
                                            
                            <asp:CheckBoxList ID="CBLIllnessReasons" runat="server" RepeatDirection="Horizontal" Enabled="false" CssClass="form-check small">
                            </asp:CheckBoxList>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                B.P.
                            <asp:Label CssClass="form-label-value small" ID="lblbp" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                P. A.
                            <asp:Label CssClass="form-label-value small" ID="lblpa" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                C.S.V
                            <asp:Label CssClass="form-label-value small" ID="lblcsv" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                R.S.
                            <asp:Label CssClass="form-label-value small" ID="lblrs" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Pulse
                            <asp:Label CssClass="form-label-value small" ID="LblPulse" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                CNS
                                            
                            <asp:Label CssClass="form-label-value small" ID="LblCNS" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Temperature
                            <asp:Label CssClass="form-label-value small" ID="LblTemperature" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row card-header">
                            <div class="col-sm-9">
                                <a>Diagnosis</a>
                            </div>
                            <div class="col-sm-3"><a>ICD Code</a></div>
                        </div>
                        <div class="row">
                            <div class="col-sm-9">
                                <asp:Label CssClass="form-label-value small" ID="lblprodiag" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label-value small" ID="lblicd" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" runat="server" id="TRProviDiag2">
                            <div class="col-sm-9">
                                <asp:Label CssClass="form-label-value small" ID="LBLPDIAGNOSIS2" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label-value small" ID="LBLICD2" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" runat="server" id="TRProviDiag3">
                            <div class="col-sm-9">
                                <asp:Label CssClass="form-label-value small" ID="LBLPDIAGNOSIS3" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label-value small" ID="LBLICD3" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" runat="server" id="TRProviDiag4">
                            <div class="col-sm-9">
                                <asp:Label CssClass="form-label-value small" ID="LBLPDIAGNOSIS4" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label-value small" ID="LBLICD4" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" runat="server" id="TRProviDiag5">
                            <div class="col-sm-9">
                                <asp:Label CssClass="form-label-value small" ID="LBLPDIAGNOSIS5" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label-value small" ID="LBLICD5" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row card-header">
                            <div class="col-sm-9">
                                <a>Plan of Treatment</a>
                            </div>
                            <div class="col-sm-3"><a>ICD 10 PCS Code</a></div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Treatment Type
                                <div class="input-group-row">
                                    <asp:Label CssClass="form-label-value small" ID="LblTreatmentType" runat="server"></asp:Label></div>
                            </div>
                            <div class="col-sm-6 form-label small">
                                Investigation
                                <div class="input-group-row">
                                    <asp:Label CssClass="form-label-value small" ID="lblInvest" runat="server"></asp:Label></div>
                            </div>
                            <div class="col-sm-3 mt-auto">
                                <asp:Label CssClass="form-label-value small" ID="lblcpt" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" runat="server" id="TRPLT2">
                            <div class="col-sm-3 form-label small ">Intensive Care</div>
                            <div class="col-sm-6">
                                <asp:Label CssClass="form-label-value small" ID="LBLINTENSIVECARE" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label-value small" ID="LBLCPTCODE2" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" runat="server" id="TRPLT3">
                            <div class="col-sm-3 form-label small ">Medical Management</div>
                            <div class="col-sm-6">
                                <asp:Label CssClass="form-label-value small" ID="LBLMEDICALMANGEMENT" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label-value small" ID="LBLCPTCODE3" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" runat="server" id="TRPLT4">
                            <div class="col-sm-3 form-label small ">Surgical Management</div>
                            <div class="col-sm-6">
                                <asp:Label CssClass="form-label-value small" ID="LBLSURGICALMANAGEMENT" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label-value small" ID="LBLCPTCODE4" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" runat="server" id="TRPLT5">
                            <div class="col-sm-3 form-label small ">Other Treatments</div>
                            <div class="col-sm-6">
                                <asp:Label CssClass="form-label-value small" ID="LBLPROPOSEDOTHERS" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label-value small" ID="LBLCPTCODE5" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                If surgery, type of Anesthesia
                            </div>
                            <div colspan="3">
                                <asp:CheckBoxList ID="CBLAnesthesiaType" runat="server" RepeatDirection="Horizontal" Enabled="false" CssClass="content">
                                </asp:CheckBoxList>
                            </div>
                        </div>
                        <div class="row">
                            <div class="card-header" colspan="4">
                                <a>Pre Existing Ailments</a>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Hypertension
                            <asp:Label CssClass="form-label-value small" ID="lblhyper" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Diabetes
                            <asp:Label CssClass="form-label-value small" ID="lbldiabet" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Heart Disease
                            <asp:Label CssClass="form-label-value small" ID="lblheart" runat="server"> </asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                COPD
                            <asp:Label CssClass="form-label-value small" ID="lblcopd" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Bronchail Asthma
                            <asp:Label CssClass="form-label-value small" ID="lblastama" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                S.T.D
                            <asp:Label CssClass="form-label-value small" ID="lblstd" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Epilepsy
                            <asp:Label CssClass="form-label-value small" ID="lblEpilepsy" runat="server"></asp:Label>

                            </div>
                            <div class="col-sm-3 form-label small">
                                Cancer
                            <asp:Label CssClass="form-label-value small" ID="LblCancer" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Arthritis
                            <asp:Label CssClass="form-label-value small" ID="lblarthiritis" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Congenital Disease
                            <asp:Label CssClass="form-label-value small" ID="LblCongDisease" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Consanguineous Marriagev
                            <asp:Label CssClass="form-label-value small" ID="LblConsagMarriage" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Other Diseases
                            <asp:Label CssClass="form-label-value small" ID="lblothers" runat="server"></asp:Label>
                            </div>

                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Alcohol/Drugs Intoxication
                            <asp:Label CssClass="form-label-value small" ID="AlcoholLBL" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Smoking History
                            <asp:Label CssClass="form-label-value small" ID="lblsmoking" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div colspan="4">

                                <div class="container-fluid1" id="TABLEMaternity" runat="server" style="width: 100%">
                                    <div class="row">
                                        <div class="card-header " colspan="4 "><a>Maternity Details</a></div>
                                    </div>
                                    <div class="row form-label small">
                                        <div class="col-sm-3 form-label small">
                                            G
                                            <asp:Label CssClass="form-label-value small" ID="LBLG" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            P
                                            <asp:Label CssClass="form-label-value small" ID="LBLP" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            L
                                            <asp:Label CssClass="form-label-value small" ID="LBLL" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            A
                                            <asp:Label CssClass="form-label-value small" ID="LBLA" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small ">
                                            LMP
                                            <asp:Label CssClass="form-label-value small" ID="LBLLMP" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3 form-label small ">
                                            EDD
                                            <asp:Label CssClass="form-label-value small" ID="LBLEDD" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3 form-label small ">
                                            Expected
                                            <asp:Label CssClass="form-label-value small" ID="LBLExpected" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3"></div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="card-header" colspan="4">
                                <a>In case of RTA</a>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Cause Of Injury
                            <asp:Label CssClass="form-label-value small" ID="CauseOfInjuryLBL" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Date Of Accident
                            <asp:Label CssClass="form-label-value small" ID="DateOfAccidentLBL" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                F.I.R/M.L.C/ Doc Certificate
                            <asp:Label CssClass="form-label-value small" ID="FIRLBL" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small"></div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div id="accordion4">
            <div class="card" runat="server" id="div3">
                <div class="card-header">
                    <a data-bs-toggle="collapse" href="#collapse4">Hospital Information</a>
                </div>
                <div id="collapse4" class="collapse show" data-bs-parent="#accordion4">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Admission Date
                            <asp:Label CssClass="form-label-value small" ID="lbladate" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Discharge Date
                            <asp:Label CssClass="form-label-value small" ID="lblddate" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                FollowUp Date
                            <asp:Label CssClass="form-label-value small" ID="lblFollowupDate" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Expected Date of Surgery
                            <asp:Label CssClass="form-label-value small" ID="LblExpDateOfSurgery" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" style="display: none;">
                            <div style="width: 25%;" class="form-label small">
                                Treating Doctor 1(Dr.)
                            <asp:Label CssClass="form-label-value small" ID="lbldoctor" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Doctors Specialization 1
                            <asp:Label CssClass="form-label-value small" ID="lblDocDesign" runat="server"></asp:Label>
                            </div>
                            <div style="width: 25%;" class="form-label small">
                                Doctor Registration No. 1
                            <asp:Label CssClass="form-label-value small" ID="lblregistrationno" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Doctor's Phone No. 1
                            <asp:Label CssClass="form-label-value small" ID="lbldphone" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" style="display: none;">
                            <div style="width: 25%;" class="form-label small">
                                Treating Doctor 2(Dr
                            <asp:Label CssClass="form-label-value small" ID="lbldoctor2" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Doctors Specialization 2
                            <asp:Label CssClass="form-label-value small" ID="lblDocDesign2" runat="server"></asp:Label>
                            </div>
                            <div style="width: 25%;" class="form-label small">
                                Doctor Registration No. 2
                            <asp:Label CssClass="form-label-value small" ID="lblregistrationno2" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Doctor's Phone No. 2
                            <asp:Label CssClass="form-label-value small" ID="lbldphone2" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" style="display: none;">
                            <div style="width: 25%;" class="form-label small">
                                Treating Doctor 3(Dr.)
                            <asp:Label CssClass="form-label-value small" ID="lbldoctor3" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Doctors Specialization 3
                            <asp:Label CssClass="form-label-value small" ID="lblDocDesign3" runat="server"></asp:Label>
                            </div>
                            <div style="width: 25%;" class="form-label small">
                                Doctor Registration No. 3
                            <asp:Label CssClass="form-label-value small" ID="lblregistrationno3" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Doctor's Phone No. 3
                            <asp:Label CssClass="form-label-value small" ID="lbldphone3" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Room Type
                            <asp:Label CssClass="form-label-value small" ID="lblrtype" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Status
                            <asp:Label CssClass="form-label-value small" ID="lblrqsttype" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Duration of stay in ICU (Days )
                            <asp:Label CssClass="form-label-value small" ID="lblIcuDuration" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Duration of Stay in Room (Days)
                            <asp:Label CssClass="form-label-value small" ID="lblRoomDuration" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Total Duration Stay (Days)
                            <asp:Label CssClass="form-label-value small" ID="lbldurstay" runat="server"></asp:Label>
                            </div>
                            <div class="form-label small" id="TD_ConsulrDrchgLbl" runat="server">
                                Consultant Doctor Charges
                            <span id="TD_ConsulrDrchgVal" runat="server">
                                <asp:Label CssClass="form-label-value small" ID="lbldfee" runat="server"></asp:Label></span>
                            </div>
                        </div>
                        <div class="row" id="TR_DutyDrChg" runat="server">
                            <div class="col-sm-3 form-label small">
                                Duty Doctor Charges
                            <asp:Label CssClass="form-label-value small" ID="lbldutydoctor" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Nursing Charges
                            <asp:Label CssClass="form-label-value small" ID="lblnursingcharges" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" id="TR_RoomChg" runat="server">
                            <div class="col-sm-3 form-label small">
                                Room Charges/Day
                            <asp:Label CssClass="form-label-value small" ID="lblrrent" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                ICU Charges/Day
                            <asp:Label CssClass="form-label-value small" ID="lblicucharges" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" id="TR_medicineChg" runat="server">
                            <div class="col-sm-3 form-label small">
                                Medicine Charges
                            <asp:Label CssClass="form-label-value small" ID="lblmedicine" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Investigation Charges
                            <asp:Label CssClass="form-label-value small" ID="lblicharge" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" id="TR_SurgeonChg" runat="server">
                            <div class="col-sm-3 form-label small">
                                Surgeon Charges
                            <asp:Label CssClass="form-label-value small" ID="LblSurgeonCharges" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Assistant Surgeon Charges
                            <asp:Label CssClass="form-label-value small" ID="LblAsstSurgeon" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" id="TR_AnethesiaChg" runat="server">
                            <div class="col-sm-3 form-label small">
                                Anesthesia Charges
                            <asp:Label CssClass="form-label-value small" ID="LblAnesthesia" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                OT Charges
                            <asp:Label CssClass="form-label-value small" ID="lblexpen" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" id="TR_ImplantName" runat="server">
                            <div class="col-sm-3 form-label small">
                                Implant Name
                            <asp:Label CssClass="form-label-value small" ID="lblImplantName" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Implant Charges
                            <asp:Label CssClass="form-label-value small" ID="LblImplantCharges" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" id="TR_ConSumeChg" runat="server">
                            <div class="col-sm-3 form-label small">
                                Consumables Charges
                            <asp:Label CssClass="form-label-value small" ID="LblConsumables" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Diet Charges
                            <asp:Label CssClass="form-label-value small" ID="lblDiet" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" id="TR_BedSideChg" runat="server">
                            <div class="col-sm-3 form-label small">
                                BedSide Procedure Charges
                            <asp:Label CssClass="form-label-value small" ID="LblBedsidecharges" runat="server"></asp:Label>
                            </div>

                            <div class="col-sm-3 form-label small">
                                Other Charges
                            <asp:Label CssClass="form-label-value small" ID="lblhosinfoothers" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" style="display: none">
                            <div class="col-sm-3 form-label small">
                                Package Description : Charges
                                            <asp:Label CssClass="form-label-value small" ID="lblPackageRate" runat="server"></asp:Label>

                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                <a>
                                    <asp:Label CssClass="form-label small" runat="server" ID="LblPackageH1">Treatment/Procedure Code & Package</asp:Label></a>
                            </div>
                            <div class="col-sm-3 form-label small"><a>Package Cost</a></div>
                            <div class="col-sm-3 form-label small"><a>No of days</a></div>
                            <div class="col-sm-3 form-label small"><a>Package Sub Total</a></div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" ID="TxtPackage" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate" />
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" ID="txtPackage_Count" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage_SubTotal" Text=""></asp:Label>
                            </div>
                        </div>
                        <div class="row" id="TR_Package2" runat="server" visible="false">
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" ID="TxtPackage1" runat="server" Style="width: 97%"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate1" />
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" ID="txtPackage1_Count" runat="server" Style="width: 100px"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage1_SubTotal" Text=""></asp:Label>
                            </div>
                        </div>
                        <div class="row" id="TR_Package3" runat="server" visible="false">
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" ID="TxtPackage2" runat="server" Style="width: 97%"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate2" />
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" ID="txtPackage2_Count" runat="server" Style="width: 100px"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage2_SubTotal" Text=""></asp:Label>
                            </div>
                        </div>
                        <div class="row" id="TR_Package4" runat="server" visible="false">
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" ID="TxtPackage3" runat="server" Style="width: 97%"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate3" />
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" ID="txtPackage3_Count" runat="server" Style="width: 100px"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage3_SubTotal" Text=""></asp:Label>
                            </div>
                        </div>
                        <div class="row" id="TR_Package5" runat="server" visible="false">
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" ID="TxtPackage4" runat="server" Style="width: 97%"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate4" Text=""></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" ID="txtPackage4_Count" runat="server" Style="width: 100px"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage4_SubTotal" Text=""></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Treatment Cost
                            <asp:Label CssClass="form-label-value small" ID="lbltcost" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-6 form-label small">
                                Treatment Cost (In Words)
                            <asp:Label CssClass="form-label-value small" ID="lblcinwords" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                High Risk Consent Remarks
                            <asp:Label CssClass="form-label-value small" ID="lblcasheet" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Counseling Doctor Remarks
                                            <asp:Label CssClass="form-label-value small" ID="LblConstDrRemark" runat="server"></asp:Label>
                            </div>
                            <div class="form-label small" id="td_CancellationType" visible="false" runat="server">
                                Cancellation Type
                            <asp:Label CssClass="form-label-value small" ID="LblCancellationType" runat="server" Visible="false"></asp:Label>
                            </div>
                            <div class="col-sm-6 form-label small" id="td_lblcanelhead" visible="false" runat="server">
                                Upload Cancellation File
                                            <asp:LinkButton ID="lnkCancelfile" runat="server" OnClick="lnkCancelfile_Click"></asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div id="accordion5">
            <div class="card" runat="server" id="div4">
                <div class="card-header">
                    <a data-bs-toggle="collapse" href="#collapse5">Document Details</a>
                </div>
                <div id="collapse5" class="collapse show" data-bs-parent="#accordion5">
                    <div class="card-body">
                        <div class="row">
                            <div colspan="4">
                                <asp:GridView ID="GridViewShowUploadedFiles" runat="server" AutoGenerateColumns="False" CssClass="custom-grid display"
                                    Width="100%" OnSelectedIndexChanged="GridViewShowUploadedFiles_SelectedIndexChanged">
                                    <HeaderStyle CssClass="form-label small" />
                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    <Columns>
                                        <asp:BoundField DataField="uploadedfiles" HeaderText="Uploaded Files">
                                            <HeaderStyle Width="40%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="remarks" HeaderText="Remarks">
                                            <HeaderStyle Width="45%" />
                                        </asp:BoundField>
                                        <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
                                    </Columns>
                                    <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                </asp:GridView>
                                <asp:GridView ID="GridUploadVedio" runat="server" AutoGenerateColumns="False" CssClass="custom-grid display" Width="100%" OnSelectedIndexChanged="GridUploadVedio_SelectedIndexChanged">
                                    <HeaderStyle CssClass="form-label small" />
                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    <Columns>
                                        <asp:BoundField DataField="uploadedvediosfiles" HeaderText="Uploaded video Files">
                                            <HeaderStyle Width="40%" />
                                        </asp:BoundField>
                                        <asp:BoundField DataField="remarks" HeaderText="Remarks">
                                            <HeaderStyle Width="45%" />
                                        </asp:BoundField>
                                        <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
                                    </Columns>
                                    <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div id="accordion6">
            <div class="card" runat="server" id="div5">
                <div class="card-header">
                    <a data-bs-toggle="collapse" href="#collapse6">Processing Time Details</a>
                </div>
                <div id="collapse6" class="collapse show" data-bs-parent="#accordion6">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Submission Time
                            <asp:Label CssClass="form-label-value small" ID="lblsubmittime" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Authorised Time
                            <asp:Label CssClass="form-label-value small" ID="lblauthtime" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div id="accordion7">
            <div class="card" runat="server" id="div6">
                <div class="card-header">
                    <a data-bs-toggle="collapse" href="#collapse7">Payer/TPA Approved CAP Details</a>
                </div>
                <div id="collapse7" class="collapse show" data-bs-parent="#accordion7">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Room Charges/Day CAP
                            <asp:Label CssClass="form-label-value small" ID="lblroomrent" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                ICU Charges/Day CAP
                            <asp:Label CssClass="form-label-value small" ID="LblICUCap" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Medicine Charges CAP
                            <asp:Label CssClass="form-label-value small" ID="LblmedicineCAP" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Investigation Charges CAP
                            <asp:Label CssClass="form-label-value small" ID="LblInvestigationCAP" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Surgeon Charges CAP
                            <asp:Label CssClass="form-label-value small" ID="LblsurgeonCAP" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Assistant Surgeon Charges CAP
                            <asp:Label CssClass="form-label-value small" ID="LblAsstSurgeonCAP" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Anesthesia Charges CAP
                            <asp:Label CssClass="form-label-value small" ID="LblAnesthesiaCAP" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                OT Charges CAP
                            <asp:Label CssClass="form-label-value small" ID="LblOTCAP" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Consultation Charges CAP
                            <asp:Label CssClass="form-label-value small" ID="lbldoctorsfee" runat="server"></asp:Label>
                            </div>

                            <div class="col-sm-3 form-label small">
                                Other Charges CAP
                            <asp:Label CssClass="form-label-value small" ID="lblotherstp" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Duration of Stay(Days) CAP
                            <asp:Label CssClass="form-label-value small" ID="lblDurationCAP" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                OT Package  CAP
                            <asp:Label CssClass="form-label-value small" ID="lblOTPackageCAP" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div id="accordion8">
            <div class="card" runat="server" id="div7">
                <div class="card-header">
                    <a data-bs-toggle="collapse" href="#collapse8">Payer/TPA Approved Details</a>
                </div>
                <div id="collapse8" class="collapse show" data-bs-parent="#accordion8">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Authorization No
                            <asp:Label CssClass="form-label-value small" ID="lblauthorisation" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Claim No
                            <asp:Label CssClass="form-label-value small" ID="LblClaimno" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                File No
                            <asp:Label CssClass="form-label-value small" ID="Lblfileno" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small"><a>Co-Payment</a></div>
                            <div class="col-sm-3 form-label small"><a>Co-Payment Type</a></div>
                            <div class="col-sm-3 form-label small"><a>Co-Payment % / Absolute</a></div>
                            <div class="col-sm-3 form-label small"><a>Co-Payment Remarks</a></div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label-value small" ID="LblCopayment" runat="server"></asp:Label>

                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label-value small" ID="lblCopayType" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <div class="input-group-row">
                                    <asp:Label CssClass="form-label-value small" ID="lblCopayPercent" runat="server"></asp:Label>
                                    /
                                            <asp:Label CssClass="form-label-value small" ID="LblAbsValue" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label-value small" ID="lblCoPayRemarks" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" ID="lblCmtAprAmt" runat="server" Text="committee Approved Amount"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <asp:Label CssClass="form-label-value small" ID="lblCmmtApprAmnt" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Approved Amount
                            <asp:Label CssClass="form-label-value small" ID="lblapproovedamt" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Amount In Words
                            <asp:Label CssClass="form-label-value small" ID="lblamtinwords" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Preauth Status
                            <asp:Label CssClass="form-label-value small" ID="lbltpaapproved" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label small" ID="lblApprovedBy" runat="server" Text="Approved By"></asp:Label>
                                <asp:Label CssClass="form-label-value small" ID="lblapproved" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div colspan="4" class="form-label small">
                                Remarks
                                            <asp:Label CssClass="form-label-value small" ID="lblremarks" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        &nbsp;&nbsp;
    </div>
</asp:Content>
