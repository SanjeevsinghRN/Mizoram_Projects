<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" EnableEventValidation="false" ValidateRequest="false"
    AutoEventWireup="true" CodeFile="TPAhistoryView.aspx.cs" Inherits="PPN_TPA_UI_TPAhistoryView"
    Title="MSHCS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%--<link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />--%>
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
    <br />
    <div class="container-fluid1">
        <div class="input-group-row">
            <div id="RefID" class="form-label small">
                Ref ID:
                    <a data-bs-toggle="collapse" href="#collapse1">
                        <asp:HyperLink ID="HyperLinkRefId" runat="server">HyperLink</asp:HyperLink>
                        PreAuth History Id:
 <asp:Label CssClass="form-label small" ID="LBLHistoryId" runat="server" Text="HistoryId"></asp:Label>
                        <asp:Label CssClass="form-label small" ID="lblEmergencySubmit_Text" runat="server" Visible="false"></asp:Label>
                        <asp:Label CssClass="form-label small" ID="lblEmergencySubmit_Time" runat="server" Visible="false"></asp:Label>
                    </a>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-12">
                <asp:GridView ID="HistoryGridView" runat="server" Width="100%" RowStyle-HorizontalAlign="Center"
                    AutoGenerateColumns="False" CssClass="gridView" OnRowDataBound="HistoryGridView_RowDataBound" DataKeyNames="refno,historyid">
                    <Columns>
                        <asp:HyperLinkField DataTextField="historyid" DataNavigateUrlFields="historyid,refno"
                            DataNavigateUrlFormatString="TPAhistoryView.aspx?refno={1}&amp;historyid={0}"
                            HeaderText="History Id" />
                        <asp:BoundField DataField="hosprequest" HeaderText="Hospital Request" />
                        <asp:BoundField DataField="status" HeaderText="Payer Response" />
                        <asp:BoundField DataField="preauthstatus" HeaderText="Preauth Status" />
                        <asp:BoundField DataField="authorizedtime" HeaderText="Process Time" />
                        <asp:BoundField DataField="appamount" HeaderText="Approved Amt." />
                    </Columns>
                    <HeaderStyle CssClass="form-label small" />
                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                </asp:GridView>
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
                            <div class="col-sm-3 form-label small" style="width: 25%;">
                                Patient Name
             <asp:Label CssClass="form-label-value small" ID="lblpname" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small" style="width: 25%;">
                                Age
             <asp:Label CssClass="form-label-value small" ID="lblage" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small" style="width: 25%;">
                                Sex
             <asp:Label CssClass="form-label-value small" ID="lblsex" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small" style="width: 25%;" id="TR_employee" runat="server">
                                <asp:Label CssClass="form-label small" ID="lblcardholder" runat="server"></asp:Label>
                                <asp:Label CssClass="form-label-value small" ID="lblempname" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" id="TD_Empid" runat="server">
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label-value small" ID="lblemployer" runat="server"></asp:Label>
                                <asp:Label CssClass="form-label-value small" ID="lblcorporate" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small" runat="server" id="TDempId">
                                Employee ID
             <asp:Label CssClass="form-label-value small" ID="lblcid" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Payer
             <asp:Label CssClass="form-label-value small" ID="lbltpa" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Relation with Main Member
             <asp:Label CssClass="form-label-value small" ID="lblrelation" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Enrolled Type
             <asp:Label CssClass="form-label-value small" ID="lblEnrolmentType" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label small" ID="lblcardtype" runat="server"></asp:Label>
                                <asp:Label CssClass="form-label-value small" ID="lblpoltype" runat="server"></asp:Label>
                            </div>
                            <%--Karthick Aadhar Card No on 19/01/2015--%>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label small" ID="lblAadharText" runat="server" Style="width: 85%;" Visible="false"></asp:Label>
                                <asp:Label CssClass="form-label-value small" ID="LblAadharCardNo" runat="server" Style="width: 85%;" Visible="false"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Aadhaar Seeding
             <asp:Label CssClass="form-label-value small" ID="lblAadhaarSeeding" runat="server" />
                                <asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
                            </div>
                            <div class="col-sm-3 form-label small">
                                Payer Zone
             <asp:Label CssClass="form-label-value small" ID="LblPayerZone" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label small" ID="lblcardno" runat="server"></asp:Label>
                                <asp:Label CssClass="form-label-value small" ID="lblpolno" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                <asp:Label CssClass="form-label small" ID="LblTPAIdH" runat="server" />
                                <asp:Label CssClass="form-label-value small" ID="lbltpaid" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Patient IP No.
                         <asp:Label CssClass="form-label-value small" ID="LBLIPNo" runat="server" Text="IP Number"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Preauth Ref No.
                         <asp:Label CssClass="form-label-value small" ID="lblpreqno" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-6 row" id="TR_familyType" runat="server" visible="false">
                                <div class="col-sm-6 form-label small">
                                    Family Type
                         <asp:Label CssClass="form-label-value small" ID="DdlFamilyType" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-6 form-label small">
                                    Family Card Type
                         <asp:Label CssClass="form-label-value small" ID="DdlFamilyCardType" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                Village
             <asp:Label CssClass="form-label-value small" ID="DdlVillage" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Address
             <asp:Label CssClass="form-label-value small" ID="lbladdr" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                City
             <asp:Label CssClass="form-label-value small" ID="LblCity" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Pincode
             <asp:Label CssClass="form-label-value small" ID="LblPostalCode" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                District
             <asp:Label CssClass="form-label-value small" ID="LblDistrict" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                State
             <asp:Label CssClass="form-label-value small" ID="LblState" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                E-Mail ID
             <asp:Label CssClass="form-label-value small" ID="lblmail" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small">
                                Mobile Number
             <asp:Label CssClass="form-label-value small" ID="lblmobile" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3 form-label small">
                                If Patient Has Child
             <asp:Label CssClass="form-label-value small" ID="lblChildYesNo" runat="server"></asp:Label>
                            </div>
                            <div class="col-sm-3 form-label small" runat="server" id="TDInscomp">
                                Insurance Company
             <asp:Label CssClass="form-label-value small" ID="LblInscompname" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row" id="TR_Village" runat="server" visible="false">
                            <div class="col-sm-3 form-label small" style="display: none">
                                <asp:Label CssClass="form-label-value small" ID="LblTokenH" runat="server" />
                                <asp:Label CssClass="form-label-value small" ID="LblToken" runat="server" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div id="accordion2">
                <div class="card" runat="server" id="div1">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse2">Referrer Details</a>
                    </div>
                    <div id="collapse2" class="collapse show" data-bs-parent="#accordion2">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3 form-label small">
                                    Referal Type
        <asp:Label CssClass="form-label-value small" ID="lblReferalType" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Date of Referal
        <asp:Label CssClass="form-label-value small" ID="lblDateOfReferal" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Referal ID
        <asp:Label CssClass="form-label-value small" ID="lblReferalID" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Remarks
        <asp:Label CssClass="form-label-value small" ID="lblReferalRemarks" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div id="accordion3">
                <div class="card" runat="server" id="div2">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse3">Medical Information</a>
                    </div>
                    <div id="collapse3" class="collapse show" data-bs-parent="#accordion3">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3 form-label small">
                                    Admission Ailment
                    <asp:Label CssClass="form-label-value small" ID="lblaail" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Duration of Present Ailment
                    <asp:Label CssClass="form-label-value small" ID="lbldurpail" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Earlier History of Present Ailment
                    <asp:Label CssClass="form-label-value small" ID="lblehpail" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Relevent Clinical Findings
                    <asp:Label CssClass="form-label-value small" ID="lblrcf" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-9 form-label small">
                                    Whether present ailment is a complication of any CHRONIC/ PRE-EXISTING disease/Operation
                    <asp:Label CssClass="form-label-value small" ID="lblpay" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_dueAlcohol" runat="server">
                                <div class="col-sm-12 form-label small">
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
                                    C.S.V.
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
                    <asp:Label CssClass="form-label-value small" ID="lblTemperature" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small"></div>
                            </div>
                            <div class="row">
                                <div class="col-sm-9 card-header">
                                    <a>Provisional Diagnosis</a>
                                </div>
                                <div class="col-sm-3 card-header"><a>ICD Code</a></div>
                            </div>
                            <div class="row">
                                <div class="col-sm-9">
                                    <asp:Label CssClass="form-label-value small" ID="lblprodiag" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="lblicd" runat="server"></asp:Label>
                                </div>
                            </div>



                            <div class="row" runat="server" id="ProvDiag1">
                                <div class="col-sm-9">
                                    <asp:Label CssClass="form-label-value small" ID="LBLPDIAGNOSIS2" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="LBLICD2" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="row" runat="server" id="ProvDiag2">
                                <div class="col-sm-9">
                                    <asp:Label CssClass="form-label-value small" ID="LBLPDIAGNOSIS3" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="LBLICD3" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="row" runat="server" id="ProvDiag3">
                                <div class="col-sm-9">
                                    <asp:Label CssClass="form-label-value small" ID="LBLPDIAGNOSIS4" runat="server"></asp:Label>
                                </div>

                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="LBLICD4" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" runat="server" id="ProvDiag4">
                                <div class="col-sm-9">
                                    <asp:Label CssClass="form-label-value small" ID="LBLPDIAGNOSIS5" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="LBLICD5" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-9 card-header">
                                    <a>Proposed Line of Treatment</a>
                                </div>
                                <div class="col-sm-3 card-header"><a>ICD 10 PCS Code</a></div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 form-label small">
                                    Treatment Type
                                    <asp:Label CssClass="form-label-value small" ID="lblTreatmentType" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-6 form-label small">
                                    Investigations
                                    <asp:Label CssClass="form-label-value small" ID="lblInvest" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    &nbsp;
                                    <asp:Label CssClass="form-label-value small" ID="lblcpt" runat="server"></asp:Label>
                                </div>
                            </div>


                            <div class="row" runat="server" id="TRPLT1">
                                <div class="col-sm-3 form-label small">Intensive Care</div>
                                <div class="col-sm-6">
                                    <asp:Label CssClass="form-label-value small" ID="LBLINTENSIVECARE" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="LBLCPTCODE2" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="row" runat="server" id="TRPLT2">
                                <div class="col-sm-3 form-label small">Medical Management</div>
                                <div class="col-sm-6">
                                    <asp:Label CssClass="form-label-value small" ID="LBLMEDICALMANGEMENT" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="LBLCPTCODE3" runat="server"></asp:Label>

                                </div>
                            </div>

                            <div class="row" runat="server" id="TRPLT3">
                                <div class="col-sm-3 form-label small">Surgical Management</div>
                                <div class="col-sm-6">
                                    <asp:Label CssClass="form-label-value small" ID="LBLSURGICALMANAGEMENT" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="LBLCPTCODE4" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="row" runat="server" id="TRPLT4">
                                <div class="col-sm-3 form-label small">Other Treatments</div>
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
                                <div class="col-sm-9">
                                    <asp:CheckBoxList ID="CBLAnesthesiaType" runat="server" RepeatDirection="Horizontal" Enabled="false" CssClass="content">
                                    </asp:CheckBoxList>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-3 card-header" colspan="4" id="TR_Pre1" runat="server">
                                    <a>Pre Existing Ailments</a>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 form-label small" id="TR_Pre0" runat="server">
                                    Hypertension
                    <asp:Label CssClass="form-label-value small" ID="lblhyper" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small" id="TR_Pre2" runat="server">
                                    Diabetes
                    <asp:Label CssClass="form-label-value small" ID="lbldiabet" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small" id="TR_Pre3" runat="server">
                                    Heart Disease
                    <asp:Label CssClass="form-label-value small" ID="lblheart" runat="server"> </asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small" id="TR_Pre4" runat="server">
                                    COPD
                    <asp:Label CssClass="form-label-value small" ID="lblcopd" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 form-label small" id="TR_Pre5" runat="server">
                                    Bronchail Asthma
                    <asp:Label CssClass="form-label-value small" ID="lblastama" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small" id="TR_Pre6" runat="server">
                                    S.T.D.
                    <asp:Label CssClass="form-label-value small" ID="lblstd" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small" id="TR_Pre8" runat="server">
                                    Epilepsy
                    <asp:Label CssClass="form-label-value small" ID="lblEpilepsy" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small" id="TR_Pre9" runat="server">
                                    Cancer
                    <asp:Label CssClass="form-label-value small" ID="LblCancer" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 form-label small" id="TR_Pre10" runat="server">
                                    Arthritis
                    <asp:Label CssClass="form-label-value small" ID="lblarthiritis" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small" id="TR_Pre11" runat="server">
                                    Congenital Disease
                    <asp:Label CssClass="form-label-value small" ID="LblCongDisease" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Consanguineous Marriage
                    <asp:Label CssClass="form-label-value small" ID="LblConsagMarriage" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small" id="TR_Pre12" runat="server">
                                    Other Diseases
                    <asp:Label CssClass="form-label-value small" ID="lblothers" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 form-label small" id="TR_Pre13" runat="server">
                                    Alcohol/Drugs Intoxication
                    <asp:Label CssClass="form-label-value small" ID="lbldrugs" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small" id="TR_Pre14" runat="server">
                                    Smoking History
                    <asp:Label CssClass="form-label-value small" ID="lblsmoking" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" runat="server" id="TR_Maternity">
                                <div class="col-sm-12" runat="server" id="TABLEMaternity">
                                    <div class="row">
                                        <div class="col-sm-12 card-header">Maternity Details</div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3  form-label small">
                                            G
                                                <asp:Label CssClass="form-label-value small" ID="LBLG" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3  form-label small">
                                            P
                                                <asp:Label CssClass="form-label-value small" ID="LBLP" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3  form-label small">
                                            L
                                                <asp:Label CssClass="form-label-value small" ID="LBLL" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3  form-label small">
                                            A
                                                <asp:Label CssClass="form-label-value small" ID="LBLA" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            LMP
                                                <asp:Label CssClass="form-label-value small" ID="LBLLMP" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            EDD
                                                <asp:Label CssClass="form-label-value small" ID="LBLEDD" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Expected
                                                <asp:Label CssClass="form-label-value small" ID="LBLEXPECTED" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3"></div>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-3 card-header" colspan="4">
                                    <a>In case of RTA </a>
                                </div>
                            </div>
                            <div class="row" runat="server" id="TR_RTA0">
                                <div class="col-sm-3 form-label small" colspan="2">
                                    Cause of Injury
                    <textarea id="txtinjuri" rows="2" runat="server" readonly="readOnly" cols="4" class="form-control small" style="width: 98%"></textarea>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Date of Accident
                    <asp:Label CssClass="form-label-value small" ID="txtinjurydate" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <span class="form-label small">F.I.R/M.L.C/ Doc Certificate</span>
                                    <asp:Label CssClass="form-label-value small" ID="lblfir" runat="server"></asp:Label>
                                </div>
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
                                    Expected Date of Surgery
                    <asp:Label CssClass="form-label-value small" ID="lblExpectedDateOfSurgery" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Discharge Date
                    <asp:Label CssClass="form-label-value small" ID="lblddate" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    FollowUp Date
                    <asp:Label CssClass="form-label-value small" ID="lblFollowupDate" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display:none;">
                                <div class="col-sm-3 form-label small">
                                    Treating Doctor 1
                    <asp:Label CssClass="form-label-value small" ID="lbldoctor" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Doctors Specialization 1
                    <asp:Label CssClass="form-label-value small" ID="lblDocDesign" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Doctor Registration No 1
                    <asp:Label CssClass="form-label-value small" ID="lblregistrationno" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Doctor's Phone No 1
                    <asp:Label CssClass="form-label-value small" ID="lbldphone" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display:none;">
                                <div class="col-sm-3 form-label small">
                                    Treating Doctor 2
                    <asp:Label CssClass="form-label-value small" ID="lbldoctor2" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Doctors Specialization 2
                    <asp:Label CssClass="form-label-value small" ID="lblDocDesign2" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Doctor Registration No 2
                    <asp:Label CssClass="form-label-value small" ID="lblregistrationno2" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Doctor&#39;s Phone No 2
                    <asp:Label CssClass="form-label-value small" ID="lbldphone2" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display:none;">
                                <div class="col-sm-3 form-label small">
                                    Treating Doctor 3
                    <asp:Label CssClass="form-label-value small" ID="lbldoctor3" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Doctors Specialization 3
                    <asp:Label CssClass="form-label-value small" ID="lblDocDesign3" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Doctor Registration No 3
                    <asp:Label CssClass="form-label-value small" ID="lblregistrationno3" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Doctor&#39;s Phone No 3
                    <asp:Label CssClass="form-label-value small" ID="lbldphone3" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" >
                                <div class="col-sm-3 form-label small">
                                    Duration of stay ( ICU )
                    <asp:Label CssClass="form-label-value small" ID="lblIcuDuration" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Duration of Stay ( Room )
                    <asp:Label CssClass="form-label-value small" ID="lblRoomDuration" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Total Duration of Stay (Days)
                    <asp:Label CssClass="form-label-value small" ID="Label1" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Duration of Stay (Days)
                    <asp:Label CssClass="form-label-value small" ID="lbldurstay" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 form-label small">
                                    Room Type
                    <asp:Label CssClass="form-label-value small" ID="lblrtype" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Request Type
                    <asp:Label CssClass="form-label-value small" ID="lblreqtypeh" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_ConsultDrChg" runat="server">
                                <div class="col-sm-3 form-label small">
                                    Consultant Doctor Charges
                    <asp:Label CssClass="form-label-value small" ID="lbldfee" runat="server"></asp:Label>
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
                            <div class="row" id="Tr_RoomChg" runat="server">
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
                                <div class="col-sm-3 form-label small">Package Description : Charges</div>
                                <div class="col-sm-9">
                                    <asp:Label CssClass="form-label-value small" ID="lblPackageRate" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row card-header" style="display:none;">
                                <div class="col-sm-3 form-label small"><a>Treatment/Procedure Code & Package</a></div>
                                <div class="col-sm-3 form-label small"><a>Package Cost</a></div>
                                <div class="col-sm-3 form-label small"><a>No of days</a></div>
                                <div class="col-sm-3 form-label small"><a>Package Sub Total</a></div>
                            </div>
                            <div class="row" style="display:none;">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage" runat="server" Style="width: 97%"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="txtPackage_Count" runat="server" Style="width: 00px"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage_SubTotal" Text=""></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_Package2" runat="server" visible="false">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage1" runat="server" Style="width: 97%"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate1" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="txtPackage1_Count" runat="server" Style="width: 100px"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage1_SubTotal" Text=""></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_Package3" runat="server" visible="false">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage2" runat="server" Style="width: 97%"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate2" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="txtPackage2_Count" runat="server" Style="width: 100px"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage2_SubTotal" Text=""></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_Package4" runat="server" visible="false">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage3" runat="server" Style="width: 97%"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate3" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="txtPackage3_Count" runat="server" Style="width: 100px"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage3_SubTotal" Text=""></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_Package5" runat="server" visible="false">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage4" runat="server" Style="width: 97%"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate4" Text=""></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="txtPackage4_Count" runat="server" Style="width: 100px"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage4_SubTotal" Text=""></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_Package6" runat="server" visible="false">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage5" runat="server" Style="width: 97%"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate5" Text=""></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="txtPackage5_Count" runat="server" Style="width: 100px"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage5_SubTotal" Text=""></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_Package7" runat="server" visible="false">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage6" runat="server" Style="width: 97%"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate6" Text=""></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="txtPackage6_Count" runat="server" Style="width: 100px"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage6_SubTotal" Text=""></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_Package8" runat="server" visible="false">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage7" runat="server" Style="width: 97%"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate7" Text=""></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="txtPackage7_Count" runat="server" Style="width: 100px"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage7_SubTotal" Text=""></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_Package9" runat="server" visible="false">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage8" runat="server" Style="width: 97%"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate8" Text=""></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="txtPackage8_Count" runat="server" Style="width: 100px"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage8_SubTotal" Text=""></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_Package10" runat="server" visible="false">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage9" runat="server" Style="width: 97%"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate9" Text=""></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="txtPackage9_Count" runat="server" Style="width: 100px"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage9_SubTotal" Text=""></asp:Label>
                                </div>
                            </div>

                            <div class="row" id="TR_CommteAppFile" runat="server" visible="false">
                                <div class="col-sm-3 form-label small">Upload Commite Approved File</div>
                                <div class="col-sm-9">
                                    <asp:LinkButton ID="lnkCommteAppFile" runat="server" OnClick="lnkCommteAppFile_Click"></asp:LinkButton>
                                    <asp:HiddenField ID="hidCommteAppFile" runat="server" Value="1" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 form-label small">
                                    Treatment Cost
                    <asp:Label CssClass="form-label-value small" ID="lbltcost" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-9 form-label small">
                                    Treatment Cost (In Words)
                    <asp:Label CssClass="form-label-value small" ID="lblcinwords" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="Tr_cancelfile" runat="server" visible="false">
                                <div class="col-sm-3 form-label small" id="td_CancellationType" runat="server">
                                    Cancellation Type
                    <asp:Label CssClass="form-label-value small" ID="LblCancellationType" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Upload Cancellation File
                    <asp:LinkButton ID="lnkCancelfile" runat="server" OnClick="lnkCancelfile_Click"></asp:LinkButton>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6 form-label small">
                                    High Risk Consent Remarks
                    <asp:TextBox ID="lblcaseSheet" runat="server" TextMode="MultiLine" ReadOnly="True" CssClass="form-control small" Rows="2" Width="98%"></asp:TextBox>
                                </div>
                                <div class="col-sm-6 form-label small">
                                    Counseling Doctor Remarks
                    <asp:TextBox ID="txtCounselingDoctorRemarks" Width="98%" TextMode="MultiLine" Rows="2" CssClass="form-control small" ReadOnly="True" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <%--<div class="row" id="Tr_cancelfile" runat="server" visible="false">
<div class="col-sm-3 form-label small">Upload Cancellation File</div>
<div class="col-sm-9">
<asp:LinkButton ID="lnkCancelfile" runat="server"  OnClick="lnkCancelfile_Click"></asp:LinkButton>
</div>
</div>--%>
                            <div class="row">
                                <div class="col-sm-3" colspan="4">
                                    <asp:GridView ID="GridViewShowUploadedFiles" runat="server" AutoGenerateColumns="False"
                                        Width="100%" OnSelectedIndexChanged="GridViewShowUploadedFiles_SelectedIndexChanged" CssClass="gridView">
                                        <AlternatingRowStyle BackColor="GhostWhite" />
                                        <Columns>
                                            <asp:BoundField DataField="uploadedfiles" HeaderText="Uploaded Reports/Files">
                                                <HeaderStyle Width="40%" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="remarks" HeaderText="Remarks">
                                                <HeaderStyle Width="45%" />
                                            </asp:BoundField>
                                            <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download">
                                                <HeaderStyle />
                                            </asp:CommandField>
                                        </Columns>
                                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                    </asp:GridView>

                                    <asp:GridView ID="GridUploadVedio" runat="server" AutoGenerateColumns="False" CssClass="gridView" OnSelectedIndexChanged="GridUploadVedio_SelectedIndexChanged" Width="100%">
                                        <AlternatingRowStyle BackColor="GhostWhite" />
                                        <Columns>
                                            <asp:BoundField DataField="uploadedvediosfiles" HeaderText="Uploaded Video Files">
                                                <HeaderStyle Width="40%" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="remarks" HeaderText="Remarks">
                                                <HeaderStyle Width="45%" />
                                            </asp:BoundField>
                                            <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True" />
                                        </Columns>
                                        <HeaderStyle CssClass="card-header" HorizontalAlign="Left" />
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div id="accordion5">
                <div class="card" runat="server" id="div4">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse5">Processing Time Details</a>
                    </div>
                    <div id="collapse5" class="collapse show" data-bs-parent="#accordion5">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3 form-label small">
                                    Submission Time
        <asp:Label CssClass="form-label-value small" ID="lbluptime" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Authorised Time
        <asp:Label CssClass="form-label-value small" ID="lblauthtime" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    First Submission Time
        <div class="input-group-row">
            <asp:Label CssClass="form-label-value small" ID="lblFirstSubmitTime" runat="server"></asp:Label>&nbsp;&nbsp;<asp:CheckBox ID="chkFirstSubmitTime" runat="server" Text="Verified" />
        </div>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    <asp:Label CssClass="form-label small" ID="lblDraftSubmitTimeHead" runat="server" Text="Draft Submission Time" Visible="false"></asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblDraftSubmitTime" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div id="accordion6">
                <div class="card" runat="server" id="div5">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse6">Payer/TPA CAP Details</a>
                    </div>
                    <div id="collapse6" class="collapse show" data-bs-parent="#accordion6">
                        <div class="card-body" runat="server" id="TR_CAP0">
                            <div class="row" runat="server" id="TR_CAP1">
                                <div class="col-sm-3 form-label small">
                                    Room Charges/Day CAP
        <asp:Label CssClass="form-label-value small" ID="txtrrent" runat="server"></asp:Label>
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
                                <div class="col-sm-6">
                                    <div class="container-fluid1" style="width: 100%">
                                        <div class="row" runat="server" id="TR_CAP2">
                                            <div class="col-sm-6 form-label small">
                                                Consultation Charges CAP
                    <asp:Label CssClass="form-label-value small" ID="txtdfee" runat="server"></asp:Label>
                                            </div>
                                            <div class="col-sm-6 form-label small">
                                                Other Charges CAP
                    <asp:Label CssClass="form-label-value small" ID="txtothers" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <div class="container-fluid1" style="width: 100%">
                                        <div class="row">
                                            <div class="col-sm-6 form-label small">
                                                Duration of Stay(Days) CAP
                    <asp:Label CssClass="form-label-value small" ID="lblDurationCAP" runat="server"></asp:Label>
                                            </div>
                                            <div class="col-sm-6 form-label small">
                                                OT Package CAP
                    <asp:Label CssClass="form-label-value small" ID="lblOTPackageCAP" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div id="accordion7">
                <div class="card" runat="server" id="div6">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse7">Payer/TPA Approved Details</a>
                    </div>
                    <div id="collapse7" class="collapse show" data-bs-parent="#accordion7">
                        <div class="card-body">
                            <div class="row" runat="server" id="TR_Auth">
                                <div class="col-sm-3 form-label small">
                                    Authorization No.
        <asp:Label CssClass="form-label-value small" ID="lblauthorisation" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Type
        <asp:Label CssClass="form-label-value small" ID="lblreqtypet" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Claim No.
        <asp:Label CssClass="form-label-value small" ID="LblClaimno" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    File No.
        <asp:Label CssClass="form-label-value small" ID="Lblfileno" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 form-label small">Plan of Treatment</div>
                                <div class="col-sm-3 form-label small">Room Type</div>
                                <div class="col-sm-3 form-label small">ICD 10 Code</div>
                                <div class="col-sm-3 form-label small">Insurance Company</div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="LblTreatmentPlan" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="LblRoomType" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="Lblicd10" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="LblInsuranceCompany" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row card-header">
                                <div class="col-sm-3 form-label small">Co-Payment</div>
                                <div class="col-sm-3 form-label small">Co-Payment Type</div>
                                <div class="col-sm-3 form-label small">Co-Payment % / Absolute</div>
                                <div class="col-sm-3 form-label small">Co-Payment Remarks</div>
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
                                <div class="col-sm-3 form-label small" runat="server" id="TR_CmmtAppAmt">
                                    <asp:Label CssClass="form-label small" ID="lblCmtAprAmt" runat="server" Text="committee Approved Amount"></asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblCmmtApprAmnt" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" runat="server" id="TR_AppAmt0">
                                <div class="col-sm-3 form-label small">
                                    Approved Amount
        <asp:Label CssClass="form-label-value small" ID="txtappamount" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-9 form-label small">
                                    Approved Amount in words
        <asp:Label CssClass="form-label-value small" ID="amountinwords" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TRCGHS1" runat="server">
                                <div class="col-sm-3 form-label small">
                                    <asp:Label CssClass="form-label small" ID="LblDispClncsH" runat="server" />
                                    <asp:Label CssClass="form-label-value small" ID="LblDispClncs" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Advised By
        <asp:Label CssClass="form-label-value small" ID="LblAdvBy" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 form-label small">
                                    Status
        <asp:Label CssClass="form-label-value small" ID="LBLstatus" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3 form-label small">
                                    Approved By
        <asp:Label CssClass="form-label-value small" ID="llblappname" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-6 form-label small" colspan="2">
                                    Remarks
        <textarea id="txtaremarks" runat="server" class="form-control small" readonly="readOnly" style="width: 98%;" rows="2" cols="4"></textarea>
                                </div>
                            </div>
                            <div class="row" id="TR_CGHS_ECHS" runat="server" visible="false">
                                <div class="col-sm-3 form-label small">
                                    Validation Remarks
        <asp:TextBox ID="TxtValidation" runat="server" TextMode="MultiLine" Width="98%" Rows="5" ReadOnly="true"></asp:TextBox>
                                    <asp:Label CssClass="form-label-value small" ID="LblValidatorTime" runat="server"></asp:Label>

                                    <asp:Label CssClass="form-label-value small" ID="LblAdmitTime" runat="server"></asp:Label>
                                </div>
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
