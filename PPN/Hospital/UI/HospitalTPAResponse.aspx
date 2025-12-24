<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" ValidateRequest="false"
    AutoEventWireup="true" CodeFile="HospitalTPAResponse.aspx.cs" EnableEventValidation="false"
    Inherits="UI_Default" Title="MSHCS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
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
    <style>
        .custom-grid th {
    color: #8b58c1 !important;
    background-color: #f9f9f9;
    padding: 12px 10px;
    text-align: center !important;
    position: relative;
    cursor: pointer;
}
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <script language="javascript" type="text/javascript">
        function ShowCnacelAuthPanel() {
            $find('MPE3').show();
            var pnlPopup = $get('<%= this.PanelCancelAuth.ClientID %>');
            var x = 200;
            var y = document.body.scrollHeight;
            Sys.UI.DomElement.setLocation(pnlPopup, x, 1900);
            document.getElementById('<%=DdlCancelType.ClientID %>').focus();
            document.getElementById('<%=TxtCancelRemarks.ClientID %>').focus();
            return false;
        }

        function ValidateCloseRem() {
            if (document.getElementById('<%=DdlCancelType.ClientID %>').value == "0") {
                alert("Please Select Cancellation Type");
                document.getElementById('<%=DdlCancelType.ClientID %>').focus();
                return false;
            }
            if (document.getElementById('<%=TxtCancelRemarks.ClientID %>').value.length < 3) {
                alert("Please Enter Remarks");
                document.getElementById('<%=TxtCancelRemarks.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=TxtCancelRemarks.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtCancelRemarks.ClientID%>").value, "Remarks")) {
                    return false;
                }
            }
            var file1 = document.getElementById('<%=File1.ClientID%>').value;
            if ((file1.length < 3)) {
                alert("Please Upload Cancellation File");
                return false;
            }

            var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
            var control = new Array("<%=File1.ClientID%>");
            var flag = true;
            // added by karthi 28/04/2014
            var upload_size = '<%=ViewState["upload_size"]%>';
            var upload_size_mb = Math.floor(upload_size / 1024);
            upload_size_mb = Math.floor(upload_size_mb / 1024);

            for (i = 0; i < 1; i++) {
                if (document.getElementById(control[i])) {
                    if (document.getElementById(control[i]).value.length > 3) {
                        if (document.getElementById(control[i]).value.search(regexpr) == -1) {
                            flag = false;
                            break;
                        }
                        // added by karthi 28/04/2014 
                        if (parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                            //alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed ... ');
                            alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                            return false;
                        }
                        var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                        if (parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
                            alert('The fileName ' + document.getElementById(control[i]).files[0].name + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload...');
                            return false;
                        }
                    }
                }
            }
            if (!flag) {
                alert("Only PDF,JPEG and JPG File Format is Allowed");
                return false;
            }


        }
    </script>

    <div id="form1" runat="server" autocomplete="off">
        <div class="content" style="padding-top: 20px;">
            <div class="card-header">
                <a>Patient Re-Registration</a>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-sm-3 form-label small">
                        Ref ID:                                              
                        <asp:HyperLink ID="LBLRefId" runat="server" Width="210px"></asp:HyperLink>
                        <asp:Label ID="LblLockedBy" runat="server" ForeColor="red" />
                    </div>
                    <div class="col-sm-3">
                        <asp:Label ID="LBLHistoryId" runat="server" CssClass="form-label small"></asp:Label>
                    </div>
                    <div class="col-sm-6 text-right">
                        <asp:HyperLink ID="HyperLink1" runat="server" Text="Claims" Visible="false" CssClass="btn-link small"></asp:HyperLink>
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClick="btnCaseWithHeld_Click" Text="Case Withheld" Visible="false" Font-Underline="true" CssClass="btn-link small"></asp:LinkButton>
                    </div>

                </div>
                <div class="row">
                    <div class="row text-end">
                        <asp:HyperLink ID="HLinkClaim" runat="server" Text="Claims" Visible="false" CssClass="btn-link small"></asp:HyperLink>
                        <asp:LinkButton ID="btnCaseWithHeld" runat="server" OnClick="btnCaseWithHeld_Click" Text="Case Withheld" Visible="false" Font-Underline="true" CssClass="btn-link small"></asp:LinkButton>
                    </div>
                    <div class="col-sm-12">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:GridView ID="HistoryGridView" CssClass="custom-grid display" runat="server" Width="100%" RowStyle-HorizontalAlign="Center"
                                    AutoGenerateColumns="False" OnRowDataBound="HistoryGridView_RowDataBound">
                                    <Columns>
                                        <asp:HyperLinkField DataTextField="historyid" DataNavigateUrlFields="historyid,refno" DataNavigateUrlFormatString="HospitalHistoryView.aspx?refno={1}&amp;historyid={0}" HeaderText="History Id" Target="singleTab" />
                                        <asp:BoundField DataField="HOSPREQUEST" HeaderText="Hospital Request" />
                                         <asp:BoundField DataField="datetime_new" HeaderText="Submittion Time" />
                                        <asp:BoundField DataField="TPARESPONSE" HeaderText="TPA Response" />
                                        <asp:BoundField DataField="preauthstatus" HeaderText="Preauth Status" />
                                        <asp:BoundField DataField="authorizedtime" HeaderText="Process Time" />
                                        <asp:BoundField DataField="appamount" HeaderText="Approved Amt." />
                                        <asp:TemplateField HeaderText="Approval Letter" Visible="false">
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
                <div id="accordion2">
                    <div class="card" runat="server" id="divPatientInfo">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse2">Patient Information</a>
                        </div>
                        <div id="collapse2" class="collapse show" data-bs-parent="#accordion2">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Patient Name</asp:Label>
                                        <asp:Label ID="lblpname" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Age</asp:Label>
                                        <asp:Label ID="lblage" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Sex</asp:Label>
                                        <asp:Label ID="lblsex" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblcardholder" runat="server" CssClass="form-label small">Family Head Name</asp:Label>
                                        <asp:Label ID="lblempname" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">TPA/Payer</asp:Label>
                                        <asp:Label ID="lbltpa" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Relation with Primary Insured</asp:Label>
                                        <asp:Label ID="lblrelation" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small" ID="lblEnrolment">Enrolled Type</asp:Label>
                                        <asp:Label ID="lblEnrolmentType" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Aadhaar Seeding</asp:Label>
                                        <asp:Label ID="lblAadhaarSeeding" CssClass="form-label-value small" runat="server"></asp:Label>
                                        <asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3" id="TD_EmpidVal" runat="server">
                                        <asp:Label ID="TD_EmpidLbl" runat="server" CssClass="form-label small">Employee ID</asp:Label>
                                        <asp:Label ID="lblcid" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" style="display: none;">
                                        <asp:Label runat="server" CssClass="form-label small">Payer Zone</asp:Label>
                                        <asp:Label ID="LblPayerZone" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="Label5" runat="server" Style="width: 85%;" Visible="false"></asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="Label1" runat="server" Style="width: 85%;" Visible="false"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" style="display: none;">
                                        <asp:Label ID="LblTokenVal" runat="server" CssClass="form-label small">Card Issue Date</asp:Label>
                                        <asp:Label ID="LblTokenValData" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>

                                </div>
                                <div class="row" id="TR_PrmNum" runat="server">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Family Card No./Membership ID#</asp:Label>
                                        <asp:Label ID="lblpolno" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LblTpaIDH" runat="server" CssClass="form-label small">MUHCS ID</asp:Label>
                                        <asp:Label ID="lbltpaid" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Reporting Date to Hospital</asp:Label>
                                        <asp:Label ID="lblDateOfReportingNWH" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Marital Status</asp:Label>
                                        <asp:Label ID="lblMaritalStatus" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">If Patient Has Child</asp:Label>
                                        <asp:Label ID="lblChildYesNo" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Date of Birth of the Member</asp:Label>
                                        <asp:Label ID="lblDateOfBirth" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Mobile No.</asp:Label>
                                        <asp:Label ID="lblmobile" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none;">
                                      <div class="col-sm-3" style="display:none;">
                                        <asp:Label ID="LblPatient" runat="server" CssClass="form-label small">Patient Occupation</asp:Label>
                                        <asp:Label ID="LblPatOccupation" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" style="display:none;">
                                        <asp:Label ID="LblOccupation" runat="server" CssClass="form-label small">Employee/Main Member Occupation</asp:Label>
                                        <asp:Label ID="LblMainMemberOccupation" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Telephone No. (with STD)</asp:Label>
                                        <asp:Label ID="LblTelephone" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" style="display: none;">
                                        <asp:Label ID="LblMainMemberIncome" runat="server" CssClass="form-label small">Main Member Annual Income</asp:Label>
                                        <asp:Label ID="LblMainMemberIncomeData" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Address</asp:Label>
                                        <asp:Label ID="lbladdr" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                      <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small" ID="Label4">Patient IP No.</asp:Label>
                                        <asp:Label ID="LBLIPNo" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                     <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small" ID="Label8">Pincode</asp:Label>
                                        <asp:Label ID="LblPostalCode" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                      <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">District</asp:Label>
                                        <asp:Label ID="LblDistrict" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                   
                                </div>
                                <div class="row">
                                    <div class="col-sm-3" style="display: none;">
                                        <asp:Label runat="server" CssClass="form-label small">Village</asp:Label>
                                        <asp:Label ID="LblVillage" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                  
                                    <div class="col-sm-3" style="display: none;">
                                        <asp:Label runat="server" CssClass="form-label small" ID="Label6">City/ Taluk</asp:Label>
                                        <asp:Label ID="LblCity" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" style="display: none;">
                                        <asp:Label runat="server" CssClass="form-label small">E-Mail ID</asp:Label>
                                        <asp:Label ID="lblmail" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                   
                                  
                                    <div class="col-sm-3" style="display: none;">
                                        <asp:Label runat="server" CssClass="form-label small" ID="Label9">Insurance Company</asp:Label>
                                        <asp:Label ID="LblInscompname" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                               
                                <div class="row" id="TR_EmpVillage" runat="server" style="display: none;">
                                    <div class="col-sm-3" id="TR_EmpDistrict" runat="server">
                                        <asp:Label ID="LblEmployerVillage" runat="server" CssClass="form-label small">Employer/Cooperative Society Village</asp:Label>
                                        <asp:Label ID="LblEmployerVillageData" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LblEmployerTaluk" runat="server" CssClass="form-label small">Employer/Cooperative Society Taluk</asp:Label>
                                        <asp:Label ID="LblEmployerTalukData" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LblEmployerDistrict" runat="server" CssClass="form-label small">Employer/Cooperative Society District </asp:Label>
                                        <asp:Label ID="LblEmpDistrictData" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" id="TD_PolicyTypeVal" runat="server">
                                        <asp:Label ID="TD_PolicyTypeLbl" runat="server" CssClass="form-label small">Policy/Card Type</asp:Label>
                                        <asp:Label ID="lblpoltype" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    
                                </div>
                                <div class="row" id="TRCGHS1" runat="server" visible="false">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">CGHS/ECHS Token Card Validity</asp:Label>
                                        <asp:Label ID="LblTokenValid" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Button ID="BtnAdmitCGHS" runat="server" Text="Admit Intimation to CGHS/ECHS" Width="210px" CssClass="btn__primary--large1" OnClick="BtnAdmitCGHS_Click" />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="col-sm-3" style="display:none;">
                                        <asp:Label runat="server" CssClass="form-label small">Family Type</asp:Label>
                                        <asp:Label ID="LblFamilyType" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" style="display:none;">
                                        <asp:Label runat="server" CssClass="form-label small">Family Card Type</asp:Label>
                                        <asp:Label ID="LblFamilyCardType" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="Td_PrmNum" runat="server" style="display: none;">
                                    <div class="col-sm-3">
                                        <asp:Label ID="LblPrmNum" CssClass="form-label-value small" runat="server" Text="Premium paid receipt number"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LblPrmNumData" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblemployer" CssClass="form-label-value small" runat="server">Corporate/Employer</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblcorporate" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none;">
                                    <div class="card-header"><a>NK-48</a></div>
                                </div>
                                <div class="row" style="display: none;">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Beneficiary is treated under NK-48</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Ref NO</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" ID="NK48RefNo" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small" ID="Label11">Insurance Company</asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none;">
                                    <div class="card-header"><a>Referrer Details</a></div>
                                </div>
                                <div class="row" style="display: none;">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Referal Type</asp:Label>
                                        <asp:Label ID="lblReferalType" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Date of Referal</asp:Label>
                                        <asp:Label ID="lblDateOfReferal" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Attendee Name</asp:Label>
                                        <asp:Label ID="lblAttendeeName" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Referal ID</asp:Label>
                                        <asp:Label ID="lblReferalID" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none;">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Referred Hospital</asp:Label>
                                        <asp:Label ID="lblReferredHospital" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Patient village</asp:Label>
                                        <asp:Label ID="lblReferredPatientVillage" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Remarks</asp:Label>
                                        <asp:Label ID="lblReferalRemarks" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion3">
                    <div class="card" runat="server" id="div1">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse3">Patient Medical Information</a>
                        </div>
                        <div id="collapse3" class="collapse show" data-bs-parent="#accordion3">
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Chief Complaints</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblaail" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Patient Injury Category</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblinjurycategory" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Duration Of Present Illness</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lbldurpail" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Earlier History Of Present Ailment</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblehpail" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label ID="TR_RelevantClinical" runat="server" CssClass="form-label small">Relevent Clinical Findings</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblrcf" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-9" style="display: none;">
                                    <asp:Label ID="TR_PEDComplication" runat="server" CssClass="form-label small">Whether present ailment is a complication of any Chronic / Pre-Existing disease / Operation</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblpay" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_dueAlcohol" runat="server">
                                <div class="col-sm-12">
                                    <asp:Label runat="server" CssClass="form-label small">Whether present illness is due to</asp:Label>
                                    <asp:CheckBoxList ID="CBLIllnessReasons" runat="server" RepeatDirection="Horizontal" Enabled="false" CssClass="form-check small">
                                    </asp:CheckBoxList>
                                </div>
                            </div>
                            <div class="row" id="TR_BP0" runat="server">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Blood Pressure</asp:Label>
                                    <asp:Label ID="lblbp" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>

                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Physical Appearance</asp:Label>
                                    <asp:Label ID="lblpa" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>

                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Cardiovascular System</asp:Label>
                                    <asp:Label ID="lblcsv" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>

                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Respiratory System</asp:Label>
                                    <asp:Label ID="lblrs" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TR_BP" runat="server">
                            </div>
                            <div class="row" id="TR_BP1" runat="server">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Pulse</asp:Label>
                                    <asp:Label ID="LblPulse" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>

                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Central Nervous System</asp:Label>
                                    <asp:Label ID="LblCNS" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>

                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Temperature</asp:Label>
                                    <asp:Label ID="lblTemperature" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion4">
                    <div class="card" runat="server" id="div2">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse4">Final Diagnosis</a>
                            <a data-bs-toggle="collapse" href="#collapse4" style="margin-right: 19%;">ICD Code</a>
                        </div>
                        <div id="collapse4" class="collapse show" data-bs-parent="#accordion4">
                            <div class="row">
                                <div class="col-sm-9">
                                    <asp:Label ID="lblprodiag" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="lblicd" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TRProviDiag2" runat="server">
                                <div class="col-sm-9">
                                    <asp:Label ID="LBLPDIAGNOSIS2" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="LBLICD2" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TRProviDiag3" runat="server">
                                <div class="col-sm-9">
                                    <asp:Label ID="LBLPDIAGNOSIS3" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="LBLICD3" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TRProviDiag4" runat="server">
                                <div class="col-sm-9">
                                    <asp:Label ID="LBLPDIAGNOSIS4" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="LBLICD4" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TRProviDiag5" runat="server">
                                <div class="col-sm-9">
                                    <asp:Label ID="LBLPDIAGNOSIS5" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="LBLICD5" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion5">
                    <div class="card" runat="server" id="div3">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse5">Plan of Treatment</a>
                            <a data-bs-toggle="collapse" href="#collapse5" style="margin-right: 15%;">ICD 10 PCS Code</a>
                        </div>
                        <div id="collapse5" class="collapse show" data-bs-parent="#accordion5">
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Treatment Type</asp:Label>
                                </div>
                                <div class="col-sm-6">
                                    <asp:Label ID="lblTreatmentType" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Investigations</asp:Label>
                                </div>
                                <div class="col-sm-6">
                                    <asp:Label ID="lblpltreat" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="lblcpt" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="TRPLT2" runat="server">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Intensive Care</asp:Label>
                                </div>
                                <div class="col-sm-6">
                                    <asp:Label ID="LBLINTENSIVECARE" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="LBLCPTCODE2" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" runat="server" id="TRPLT3">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Medical Management</asp:Label>
                                </div>
                                <div class="col-sm-6">
                                    <asp:Label ID="LBLMEDICALMANGEMENT" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="LBLCPTCODE3" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" runat="server" id="TRPLT4">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Surgical Management</asp:Label>
                                </div>
                                <div class="col-sm-6">
                                    <asp:Label ID="LBLSURGICALMANAGEMENT" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="LBLCPTCODE4" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" runat="server" id="TRPLT5">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Other Treatments</asp:Label>
                                </div>
                                <div class="col-sm-6">
                                    <asp:Label ID="LBLPROPOSEDOTHERS" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="LBLCPTCODE5" CssClass="form-label-value small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" runat="server" id="Div4">
                                <div class="col-sm-12">
                                    <asp:Label runat="server" CssClass="form-label small">If surgery, type of Anesthesia</asp:Label>
                                    <asp:CheckBoxList ID="CBLAnesthesiaType" runat="server" RepeatDirection="Horizontal" Enabled="false" CssClass="form-check small">
                                    </asp:CheckBoxList>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion6">
                    <div class="card" runat="server" id="TR_PED">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse6">Pre Existing Ailments</a>
                        </div>
                        <div id="collapse6" class="collapse show" data-bs-parent="#accordion6">
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Hypertension</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblhyper" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Heart</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblheart" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">COPD</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblcopd" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Asthma</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblastama" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Epilepsy</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblEpilepsy" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Cancer</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LblCancer" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Arthiritis</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblarthiritis" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Congenital Disease</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LblCongDisease" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Other</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblothers" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Diabetes</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lbldiabet" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Alcohol/Drugs Intoxication</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="AlcoholLBL" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Smoking History</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblsmoking" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none;">
                                <div class="col-sm-3" style="display: none;">
                                    <asp:Label runat="server" CssClass="form-label small">Consanguineous Marriage</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LblConsagMarriage" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3" style="display: none;">
                                    <asp:Label runat="server" CssClass="form-label small">S.T.D./HIV</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblstd" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion7" style="display:none;">
                    <div class="card" runat="server" id="TABLEMaternity">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse7">Maternity Details</a>
                        </div>
                        <div id="collapse7" class="collapse show" data-bs-parent="#accordion7">
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">G</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LBLG" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">P</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LBLP" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">L</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LBLL" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">A</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LBLA" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">LMP</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LBLLMP" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">EDD</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LBLEDD" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Expected</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LBLExpected" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3"></div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:Label runat="server" CssClass="form-label small"><b>In case of RTA</b></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Cause Of Injury</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="CauseOfInjuryLBL" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Date Of Accident</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="DateOfAccidentLBL" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">MLC/Non-MLC</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LblMLC" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">F.I.R/M.L.C/ Doc Certificate</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="FIRLBL" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion8">
                    <div class="card" runat="server" id="div5">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse8">Hospital Information</a>
                        </div>
                        <div id="collapse8" class="collapse show" data-bs-parent="#accordion8">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">First Submission Time</asp:Label>
                                        <div class="d-flex">
                                            <asp:Label ID="lblFirstSubmitTime" CssClass="form-label-value small" runat="server"></asp:Label>
                                            <asp:CheckBox ID="chkFirstSubmitTime" runat="server" CssClass="form-check small" Text="Verified" />
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Admission Date</asp:Label>
                                        <asp:Label ID="lbladate" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" style="display: none;">
                                        <asp:Label runat="server" CssClass="form-label small">Treating Doctor 1(Dr.)</asp:Label>
                                        <asp:Label ID="lbldoctor" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3" style="display: none;">
                                        <asp:Label runat="server" CssClass="form-label small">Doctors Specialization 1</asp:Label>
                                        <asp:Label ID="lblDocDesign" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Doctor Registration No. 1</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lblregistrationno" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Doctor's Phone No. 1</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lbldphone" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Treating Doctor 2(Dr.)</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lbldoctor2" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Doctors Specialization 2</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lblDocDesign2" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Doctor Registration No. 2</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lblregistrationno2" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Doctor's Phone No. 2</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lbldphone2" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Treating Doctor 3(Dr.)</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lbldoctor3" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Doctors Specialization 3</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lblDocDesign3" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Doctor Registration No. 3</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lblregistrationno3" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Doctor's Phone No. 3</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lbldphone3" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Expected Date of Surgery</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lblExpectedDateOfSurgery" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Expected Discharge Date</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lblddate" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none;">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Discharge Date Updated By LO</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lblddate_lo" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">FollowUp Date</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lblFollowupDate" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Duration of stay in ICU (Days)</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lblIcuDuration" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Duration of Stay (Days)</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lblRoomDuration" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Total Duration of Stay (Days)</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lbldurstay" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Status</asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lblrqsttype" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">  Room Type/Room No./Bed No.
                                        </asp:Label>
                                        <asp:Label CssClass="form-label-value small" ID="lblrtype" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">&nbsp;</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">&nbsp;</asp:Label>
                                    </div>
                                </div>

                                <div class="row" id="TR_ConsulrDrchg" runat="server">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">  Consultant Doctor Charges </asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" runat="server" ID="lbldfee"></asp:Label>
                                    </div>

                                </div>
                                <div class="row" id="TR_DutyDrChg" runat="server">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">Duty Doctor Charges</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" runat="server" ID="lbldutydoctor">&nbsp;</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server">  Nursing Charges </asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" runat="server" ID="lblnursingcharges"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_RoomChg" runat="server">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server"> Room Charges/Day </asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="lblrrent" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server"> ICU Charges/Day</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="lblicucharges" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_medicineChg" runat="server">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server"> Medicine Charges</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="lblmedicine" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server"> Investigation Charges</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="lblicharge" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_SurgeonChg" runat="server">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server"> Surgeon Charges</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="LblSurgeonCharges" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server"> Assistant Surgeon Charges</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="LblAsstSurgeon" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_AnethesiaChg" runat="server">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server"> Anesthesia Charges</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="LblAnesthesia" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server"> OT Charges</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="lblexpen" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_ImplantName" runat="server">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server"> Implant Name</asp:Label>
                                    </div>
                                    <div class="col-sm-3 bluecontentbold">
                                        <asp:Label CssClass="form-label-value small" ID="lblImplantName" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server"> Implant Charges</asp:Label>
                                    </div>
                                    <div class="col-sm-3 bluecontentbold">
                                        <asp:Label CssClass="form-label-value small" ID="LblImplantCharges" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_ConSumeChg" runat="server">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server"> Consumables Charges</asp:Label>
                                    </div>

                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="LblConsumables" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server"> Diet Charges</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="lblDiet" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" id="TR_BedSideChg" runat="server">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server"> BedSide Procedure Charges</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="LblBedsidecharges" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server"> Other Charges</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="lblhosinfoothers" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none">
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label small" runat="server"> Package Description : Charges</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label CssClass="form-label-value small" ID="lblPackageRate" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row" style="display: none;">
                                    <div class="col-sm-12">
                                        <table class="gridView">
                                            <tr>
                                                <td class="form-label small" style="width: 25%"><a>
                                                    <asp:Label runat="server" ID="LblPackageH1"> Treatment/Procedure Code & Package</asp:Label></a></td>
                                                <td class="form-label small" style="width: 10%"><a>Package Cost</a></td>
                                                <td class="form-label small" style="width: 10%"><a>No of days</a></td>
                                                <td class="form-label small" style="width: 10%"><a>Package Sub Total</a></td>
                                            </tr>
                                            <tr class="contentBack">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate" /></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage_Count" runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr id="TR_Package2" runat="server" visible="false" class="contentBack">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage1" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate1" /></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage1_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage1_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package3" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage2" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate2" /></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage2_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage2_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr id="TR_Package4" runat="server" visible="false" class="contentBack">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage3" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate3" /></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage3_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage3_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package5" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage4" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate4" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage4_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage4_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package6" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage5" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate5" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage5_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage5_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package7" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage6" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate6" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage6_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage6_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package8" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage7" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate7" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage7_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage7_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package9" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage8" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate8" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage8_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage8_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package10" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage9" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate9" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage9_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage9_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package11" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage10" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate10" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage10_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage10_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package12" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage11" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate11" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage11_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage11_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package13" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage12" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate12" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage12_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage12_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package14" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage13" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate13" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage13_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage13_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package15" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage14" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate14" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage14_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage14_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package16" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage15" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate15" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage15_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage15_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package17" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage16" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate16" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage16_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage16_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package18" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage17" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate17" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage17_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage17_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package19" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage18" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate18" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage18_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage18_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                            <tr class="contentBack" id="TR_Package20" runat="server" visible="false">
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="TxtPackage19" runat="server" Style="width: 97%"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="TxtSelrate19" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" ID="txtPackage19_Count" runat="server" Style="width: 100px"></asp:Label></td>
                                                <td>
                                                    <asp:Label CssClass="form-label-value small" runat="server" ID="lblPackage19_SubTotal" Text=""></asp:Label></td>
                                            </tr>
                                        </table>
                                    </div>
                                </div>
                                <div class="row" style="display: none;">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Treatment Cost</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lbltcost" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Treatment Cost (In Words)</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblcinwords" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Case Sheet/Remarks</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblcasheet" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">High Risk Consent Remarks</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblremarks" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label ID="td_CancellationType" runat="server" CssClass="form-label small">Cancellation Type</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="LblCancellationType" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Counseling Doctor Remarks</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblCounselingDoctorRemarks" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="row" style="display: none;">
                                    <div class="col-sm-3">
                                        <asp:Label ID="td_lblcanelhead" runat="server" CssClass="form-label small">Upload Cancellation File</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:LinkButton ID="lnkCancelfile" runat="server" OnClick="lnkCancelfile_Click"></asp:LinkButton>
                                    </div>
                                </div>
                                <div class="row" id="TRCGHS_RoomType" runat="server" style="display: none;">
                                    <div class="col-sm-3">
                                        <asp:Label ID="Label2" runat="server" CssClass="form-label small">If Card Holder is choosing a higher entitlement (Room Type)</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblHigherRoomtype" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label runat="server" CssClass="form-label small">Member Consent and Reason</asp:Label>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="lblMemberConsentReason" CssClass="form-label-value small" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <%--<asp:GridView ID="GridViewShowUploadedFiles" runat="server" AutoGenerateColumns="False" CssClass="custom-grid display"
                                        Width="100%" OnSelectedIndexChanged="GridViewShowUploadedFiles_SelectedIndexChanged">

                                        <Columns>
                                            <asp:BoundField DataField="uploadedfiles" HeaderText="Uploaded Reports/Files">
                                                <HeaderStyle Width="40%" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="remarks" HeaderText="Remarks" HeaderStyle-Width="45%" />
                                            <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>--%>
                                        <asp:GridView ID="GridViewShowUploadedFiles" runat="server" AutoGenerateColumns="False" CssClass="custom-grid display" Width="100%"
                                            OnSelectedIndexChanged="GridViewShowUploadedFiles_SelectedIndexChanged">
                                            <AlternatingRowStyle BackColor="GhostWhite" />
                                            <Columns>
                                                <asp:BoundField DataField="proc_code" HeaderText="Procedure Code">
                                                    <HeaderStyle Width="10%" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="DocumentLabel" HeaderText="Document Type">
                                                    <HeaderStyle Width="20%" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="filepath" HeaderText="File Path">
                                                    <HeaderStyle Width="40%" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="remarks" HeaderText="Remarks">
                                                    <HeaderStyle Width="30%" />
                                                </asp:BoundField>
                                                <asp:TemplateField HeaderText="Download">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkDownload"
                                                            runat="server"
                                                            CommandName="Select"
                                                            CssClass="btn btn-primary btn-sm text-white d-inline-flex align-items-center">
                    <i class="bi bi-download me-1"></i> Download
                                                        </asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <PagerTemplate>
                                                <div class="pager d-flex align-items-center gap-2 small">
                                                    <asp:LinkButton ID="lnkFirst" runat="server" CommandName="Page"
                                                        CommandArgument="First" Text="«" CssClass="btn btn-light btn-sm" />
                                                    <asp:LinkButton ID="lnkPrev" runat="server" CommandName="Page"
                                                        CommandArgument="Prev" Text="‹" CssClass="btn btn-light btn-sm" />
                                                    <asp:Label ID="lblPageInfo" runat="server" CssClass="form-label small"
                                                        Text='<%# "Page " + (((GridView)Container.NamingContainer).PageIndex + 1) + " of " + ((GridView)Container.NamingContainer).PageCount %>' />
                                                    <asp:LinkButton ID="lnkNext" runat="server" CommandName="Page"
                                                        CommandArgument="Next" Text="›" CssClass="btn btn-light btn-sm" />
                                                    <asp:LinkButton ID="lnkLast" runat="server" CommandName="Page"
                                                        CommandArgument="Last" Text="»" CssClass="btn btn-light btn-sm" />
                                                </div>
                                            </PagerTemplate>
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:GridView ID="GridUploadVedio" runat="server" AutoGenerateColumns="False" CssClass="gridview"
                                            Width="100%" OnSelectedIndexChanged="GridUploadVedio_SelectedIndexChanged">
                                            <Columns>
                                                <asp:BoundField DataField="uploadedvediosfiles" HeaderText="Uploaded Video Files">
                                                    <HeaderStyle Width="40%" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="remarks" HeaderText="Remarks" HeaderStyle-Width="45%" />
                                                <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
                                            </Columns>
                                            <HeaderStyle CssClass="form-label small" />
                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion9">
                    <div class="card" runat="server">
                        <div class="card-header" id="trhispatientdetails" runat="server" visible="false">
                            <a data-bs-toggle="collapse" href="#collapse9">HMIS Application Patient Details</a>
                        </div>
                        <div id="collapse9" class="collapse show" data-bs-parent="#accordion9">
                            <div class="row" id="trhispatientdetailsgrid" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <asp:GridView CssClass="gridview" RowStyle-CssClass="content" ID="grid_hispatientdetails" runat="server" Width="100%" HeaderStyle-CssClass="card-header"
                                        AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" ShowHeaderWhenEmpty="true" OnSelectedIndexChanged="grid_hispatientdetails_SelectedIndexChanged"
                                        CaptionAlign="Left">
                                        <Columns>
                                            <asp:BoundField DataField="serialno" HeaderText="S No."></asp:BoundField>
                                            <asp:BoundField DataField="lab_result" HeaderText="Lab Result"></asp:BoundField>
                                            <asp:BoundField DataField="radiology_result" HeaderText="Radiology Result"></asp:BoundField>
                                            <asp:BoundField DataField="investigation_result" HeaderText="Investigation Result"></asp:BoundField>
                                            <asp:BoundField DataField="other_uploads" HeaderText="Other Uploads"></asp:BoundField>
                                            <asp:BoundField DataField="comments" HeaderText="Comments"></asp:BoundField>
                                            <asp:BoundField DataField="submission_date" HeaderText="Submission Date"></asp:BoundField>
                                            <asp:BoundField DataField="doctor_name" HeaderText="Doctor Name"></asp:BoundField>
                                            <asp:BoundField DataField="department" HeaderText="Department"></asp:BoundField>
                                            <asp:BoundField DataField="institution_name" HeaderText="Institution Name"></asp:BoundField>
                                            <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
                                        </Columns>
                                        <EmptyDataTemplate>No Record Available</EmptyDataTemplate>
                                        <HeaderStyle CssClass="form-label small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>
                                    <asp:LinkButton ID="linkhisfile" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="Hisfile"></asp:LinkButton>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion10">
                    <div class="card" runat="server">
                        <div class="card-header" id="trnmidetails" runat="server" visible="false">
                            <a data-bs-toggle="collapse" href="#collapse10">HMIS Application Remarks</a>
                        </div>
                        <div id="collapse10" class="collapse show" data-bs-parent="#accordion10">
                            <div class="row" id="trgridtrnmidetails" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <asp:UpdatePanel ID="UpdatePanel7" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>

                                            <asp:GridView ID="gredhisnmi" runat="server" Width="100%" CssClass="gridView" HeaderStyle-CssClass="headerContent"
                                                AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                                CaptionAlign="Left">
                                                <Columns>
                                                    <asp:BoundField DataField="remarks" HeaderText="Remarks"></asp:BoundField>
                                                    <%--<asp:BoundField DataField="validation_severity" HeaderText="Validation Severity" ></asp:BoundField>
                                                        <asp:BoundField DataField="cancelletion_type" HeaderText="Cancelletion Type" ></asp:BoundField>--%>
                                                    <asp:BoundField DataField="validation_Remarks" HeaderText="HMIS Remarks"></asp:BoundField>
                                                    <asp:BoundField DataField="status" HeaderText="Status"></asp:BoundField>
                                                    <asp:BoundField DataField="history_id" HeaderText="History Id"></asp:BoundField>
                                                </Columns>
                                                <HeaderStyle CssClass="form-label small" />
                                                <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                            </asp:GridView>
                                        </ContentTemplate>
                                        <Triggers>
                                            <%--<asp:AsyncPostBackTrigger ControlID="btnRelRefAdd" />--%>
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion11">
                    <div class="card" runat="server">
                        <div class="card-header" id="Div6" runat="server">
                            <a data-bs-toggle="collapse" href="#collapse11">Procedure & Doctore Details</a>
                        </div>
                        <div id="collapse11" class="collapse show" data-bs-parent="#accordion11">
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView ID="GridViewPackageDetails" runat="server"
                                        AutoGenerateColumns="False"
                                        DataKeyNames="SpecialityID,PackageCode,ProcedureCode,StratificationCode,NoOfDays,IsDeletable"
                                        CssClass="custom-grid display"
                                        ShowFooter="true">
                                        <Columns>
                                            <asp:BoundField DataField="Type" HeaderText="Type" />
                                            <asp:BoundField DataField="Speciality" HeaderText="Speciality" />
                                            <asp:BoundField DataField="PackageName" HeaderText="Package Name" />
                                            <asp:BoundField DataField="ProcedureName" HeaderText="Treatment/Procedure" />
                                            <asp:BoundField DataField="StratificationDesc" HeaderText="Stratification" />
                                            <asp:BoundField DataField="StratificationAmt" HeaderText="Stratification Amt" />
                                            <asp:BoundField DataField="SubStratificationDesc" HeaderText="Sub Stratification" />
                                            <asp:BoundField DataField="SubStratificationAmt" HeaderText="Sub Strat Amt"
                                                ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" />

                                            <asp:BoundField DataField="PackageCost" HeaderText="Procedure Cost"
                                                DataFormatString="{0:N0}" ItemStyle-Width="120px" HeaderStyle-Width="120px"
                                                ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" />

                                            <asp:BoundField DataField="ImplantCode" HeaderText="Implant Code"
                                                DataFormatString="{0:N0}" ItemStyle-Width="120px" HeaderStyle-Width="120px"
                                                ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" Visible="false" />

                                            <asp:BoundField DataField="ImplantName" HeaderText="Implant Name"
                                                DataFormatString="{0:N0}" ItemStyle-Width="120px" HeaderStyle-Width="120px"
                                                ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" />

                                            <asp:BoundField DataField="ImplantCost" HeaderText="Implant Cost"
                                                DataFormatString="{0:N0}" ItemStyle-Width="120px" HeaderStyle-Width="120px"
                                                ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" />

                                            <asp:BoundField DataField="SubTotal" HeaderText="Effective Cost"
                                                DataFormatString="{0:N0}" ItemStyle-Width="120px" HeaderStyle-Width="120px"
                                                ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" Visible="true" />


                                        </Columns>
                                    </asp:GridView>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion12">
                    <div class="card" runat="server">
                        <div class="card-header" id="Div7" runat="server" visible="false">
                            <a data-bs-toggle="collapse" href="#collapse12">Treating Doctor Details</a>
                        </div>
                        <div id="collapse12" class="collapse show" data-bs-parent="#accordion12">
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView ID="GridViewDoctorDetails" runat="server"
                                        AutoGenerateColumns="False"
                                        CssClass="custom-grid display" DataKeyNames="SpecialityId,IsDeletable">
                                        <Columns>
                                            <asp:BoundField DataField="DoctorName" HeaderText="Doctor Name" />
                                            <asp:BoundField DataField="DoctorRegNo" HeaderText="Doctor Reg No" />
                                            <asp:BoundField DataField="DoctorSpecialization" HeaderText="Specialization" />
                                            <asp:BoundField DataField="MobileNo" HeaderText="MobileNo" />
                                            <asp:BoundField DataField="SPECIALITYNAME" HeaderText="Speciality Name" />
                                            <asp:BoundField DataField="procedureCode" HeaderText="Procedure Code" />

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion13">
                    <div class="card" runat="server" id="div8">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse13">Processing Time Details</a>
                        </div>
                        <div id="collapse13" class="collapse show" data-bs-parent="#accordion13">
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Submission Time</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblsubmittime" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Process Time</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblauthtime" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Duration Of Present Illness</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="Label10" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Earlier History Of Present Ailment</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="Label12" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion14">
                    <div class="card" runat="server" id="div9">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse14">Payer/TPA Approved CAP Details</a>
                        </div>
                        <div id="collapse14" class="collapse show" data-bs-parent="#accordion14">
                            <div class="row" style="display: none;">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Room Charges/Day CAP</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblroomrent" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">ICU Charges/Day CAP</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LblICUCap" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Medicine Charges CAP</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LblmedicineCAP" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Investigation Charges CAP</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LblInvestigationCAP" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none;">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Surgeon Charges CAP</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LblsurgeonCAP" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Assistant Surgeon Charges CAP</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LblAsstSurgeonCAP" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Anesthesia Charges CAP</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LblAnesthesiaCAP" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">OT Charges</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LblOTCAP" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row" style="display: none;">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Consultation Charges CAP</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lbldoctorsfee" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Other Charges CAP</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblotherstp" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Duration of Stay(Days) CAP</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblDurationCAP" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">OT Package CAP</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblOTPackageCAP" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="accordion15">
                    <div class="card" runat="server" id="div10">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse15">TPA/Payer Approved Details</a>
                        </div>
                        <div id="collapse15" class="collapse show" data-bs-parent="#accordion15">
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Authorization No.</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblauthorisation" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Claim No.</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LblClaimno" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">File No.</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="Lblfileno" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Approved Amount</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblapproovedamt" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="row" style="display: none;">
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Co-Payment</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LblCopayment" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Co-Payment Type</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblCopayType" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Co-Payment % / Absolute</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblCopayPercent" runat="server" Style="width: 40%;"></asp:Label>

                                    / 
                                        <asp:Label CssClass="form-label-value small" ID="LblAbsValue" runat="server" Style="width: 40%;"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Co-Payment Remarks</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblCoPayRemarks" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-9">
                                    <asp:Label runat="server" CssClass="form-label small" ID="lblCmtAprAmt" Text="Committee Approved Amount"></asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblCmmtApprAmnt" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6">
                                    <asp:Label runat="server" CssClass="form-label small">Amount In Words</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lblamtinwords" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Status</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="lbltpaapproved" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" ID="td_ProcessedbyHead" CssClass="form-label small">Processed By</asp:Label>
                                    <span id="td_ProcessedbyValue" runat="server">
                                        <asp:Label CssClass="form-label-value small" ID="lblapproved" runat="server"></asp:Label>
                                    </span>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" CssClass="form-label small">Remarks</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LblRemarks2" runat="server"></asp:Label>
                                </div>


                            </div>

                            <div class="row" id="TRCGHS2" runat="server" visible="false">
                                <div class="col-sm-6">
                                    <asp:Label CssClass="form-label-value small" ID="LblDispClncH" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label CssClass="form-label-value small" ID="LblDispClnc" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label runat="server" ID="Label13" CssClass="form-label small">Advised By</asp:Label>
                                    <asp:Label CssClass="form-label-value small" ID="LblAdvBy" runat="server"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-sm-12 text-center">
                        <asp:Button ID="btnedit" runat="server" Text="Re-Request/Enhance" OnClick="btnedit_Click" CssClass="btn btn-primary btn-sm" />&nbsp;
                    <asp:Button ID="BtnCancel" runat="server" Text="Cancel PreAuth" OnClientClick="return ShowCnacelAuthPanel();" CssClass="btn btn-primary btn-sm" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:Panel ID="PanelCancelAuth" runat="server"
        Style="display: none; left: 0px !important; top: 0px !important"
        CssClass="modelpopup centered-modal w40p confirm">

        <!-- Modal Header -->
        <div class="modal-header">
            <h6 class="modal-title">Cancel Preauth</h6>
        </div>

        <!-- Modal Body -->
        <div class="modal-body">

            <label class="form-label small">Cancellation Type <sup style="color: red;">*</sup></label>
            <asp:DropDownList ID="DdlCancelType" runat="server"
                CssClass="form-select small w-100">
            </asp:DropDownList>

            <br />

            <label class="form-label small">Remarks <sup style="color: red;">*</sup></label>
            <asp:TextBox ID="TxtCancelRemarks" runat="server"
                CssClass="form-control small"
                TextMode="MultiLine" Rows="3"
                MaxLength="1000" Width="100%"></asp:TextBox>

            <br />

            <label class="form-label small">Upload Cancellation File (PDF / JPG) <sup style="color: red;">*</sup></label>
            <asp:FileUpload ID="File1" runat="server" CssClass="form-control small" />

            <input type="hidden" id="Hidden2" runat="server" />

        </div>

        <!-- Modal Footer -->
        <div class="modal-footer text-center">

            <asp:Button Text="Cancel Preauth"
                runat="server"
                ID="BtnCancelPreauth1"
                CssClass="btn btn-success btn-sm"
                OnClientClick="return ValidateCloseRem();"
                OnClick="BtnCancelPreauth_Click" />

            &nbsp;

        <asp:Button Text="Cancel"
            runat="server"
            ID="BtnCancel1"
            CssClass="btn btn-secondary btn-sm" />

        </div>

    </asp:Panel>

    <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="modalBackground"
        TargetControlID="Hidden2" BehaviorID="MPE3" RepositionMode="None"
        PopupControlID="PanelCancelAuth" CancelControlID="BtnCancel1" PopupDragHandleControlID="PanelCancelAuth" />
    <div style="padding-bottom: 30px;"></div>
    <br />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>
