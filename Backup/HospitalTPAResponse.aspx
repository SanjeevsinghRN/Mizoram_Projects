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
    <style type="text/css">
        .Table-header a {
    color: #fff !important; 
    text-decoration: none;  
}

.Table-header a:hover {
    color: #f1c40f; 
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
   <%-- <header class="navbar navbar-default navbar-fixed-top input-group-row" style="margin-top: 50px; padding-bottom: 0px !important;">
       <div class="form-header-navbar" style="text-align: center; align-self: end; width: 10%; border-bottom-right-radius: 50px;">
            <asp:ImageButton ID="Btn_HeaderHome" runat="server" ToolTip="Click here for move to Home page" Style="cursor: pointer;" ImageUrl="~/images/ICONS/Icon-Home-40.png" Height="20" />&nbsp;
            <asp:ImageButton ID="Btn_HeaderRefresh" runat="server" ToolTip="Click here for refresh the page" Style="cursor: pointer;" ImageUrl="~/images/ICONS/Icon-Refresh-40.png" Height="20" />
        </div>
        <div style="background: #f6f6f6; width: 90%;">
            <div class="formheader-mizoram">Patient Re-Registration</div>
        </div>
    </header>--%>
      <header class="navbar navbar-default navbar-fixed-top" style="top: 60px; padding-bottom: 0px;">
     <div class="container-fluid justify-content-center" style="width: 100%;">
         <div class="formheader-mizoram">
             <h3>Patient Re-Registration</h3>
         </div>
     </div>
 </header>
    <br />
    <br />
    <div class="container-fluid">
        <div id="accordion1">
            <div class="card">
                <div id="RefID" class="Table-header">
                    <a data-bs-toggle="collapse" href="#collapse1">Ref ID:
                <asp:Label ID="LBLRefId" runat="server" Text="RefId"></asp:Label>&nbsp;&nbsp;&nbsp;
                <asp:Label ID="LblLockedBy" runat="server" ForeColor="red" /></a>
                </div>
                <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                    <div class="card-body">
                        <div class="row text-end">
                            <asp:HyperLink ID="HLinkClaim" runat="server" Text="Claims" Visible="false" CssClass="btn-link small"></asp:HyperLink>
                            <asp:LinkButton ID="btnCaseWithHeld" runat="server" OnClick="btnCaseWithHeld_Click" Text="Case Withheld" Visible="false" Font-Underline="true" CssClass="btn-link small"></asp:LinkButton>
                        </div>
                        <table width="100%" style="text-align: left;" class="card-body outer-table">
                            <tr>
                                <td colspan="4">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:GridView ID="HistoryGridView" CssClass="custom-grid display" runat="server" Width="100%" RowStyle-HorizontalAlign="Center"
                                                AutoGenerateColumns="False" OnRowDataBound="HistoryGridView_RowDataBound">

                                                <Columns>
                                                   <asp:HyperLinkField 
    DataTextField="historyid" 
    DataNavigateUrlFields="historyid,refno"
    DataNavigateUrlFormatString="HospitalHistoryView.aspx?refno={1}&amp;historyid={0}"
    HeaderText="History Id" 
    Target="singleTab" />

                                                    <asp:BoundField DataField="HOSPREQUEST" HeaderText="Hospital Request" />
                                                    <asp:BoundField DataField="TPARESPONSE" HeaderText="TPA Response" />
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
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <div class="Table-header"><a>Patient Information</a></div>
                                </td>
                            </tr>
                            <tr class="contentBack">
                                <td style="width: 25%;" class="form-label small">Patient Name</td>
                                <td style="width: 25%;" class="form-label small">Age</td>
                                <td class="form-label small">Sex </td>
                                <td class="form-label small">Date of Birth of the Member</td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblpname" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblage" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblsex" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblDateOfBirth" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr class="contentBack">
                                <td class="form-label small" id="TD_EmpidLbl" runat="server">Employee ID</td>
                                <td class="form-label small">TPA/Payer</td>
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label small" ID="lblEnrolment" runat="server">Enrolled Type</asp:Label></td>
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label-value small" ID="lblAadharText" runat="server" Style="width: 85%;" Visible="false"></asp:Label></td>
                            </tr>
                            <tr>
                                <td id="TD_EmpidVal" runat="server">
                                    <asp:Label CssClass="form-label-value small" ID="lblcid" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lbltpa" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblEnrolmentType" runat="server"></asp:Label></td>
                                <%--Karthick Aadhar Card No on 19/01/2015--%>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblAadharCardNo" runat="server" Style="width: 85%;" Visible="false"></asp:Label></td>
                            </tr>

                            <tr class="contentBack">
                                <td class="form-label small">Aadhaar Seeding</td>
                                <td class="form-label small">Payer Zone</td>
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label small" ID="lblcardholder" runat="server">Family Head Name</asp:Label></td>
                                <td class="form-label small">Relation with Primary Insured/Main Member</td>
                            </tr>

                            <tr>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblAadhaarSeeding" runat="server" />
                                    <asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblPayerZone" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblempname" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblrelation" runat="server"></asp:Label></td>
                            </tr>
                            <tr id="TR_PrmNum" runat="server">
                                <td class="form-label small">Family Card No./Membership ID#</td>
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label small" ID="LblTpaIDH" runat="server" />
                                </td>
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label small" ID="LblTokenVal" runat="server">Card Issue Date</asp:Label>
                                </td>
                                <td class="form-label small">Reporting Date to Hospital</td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblpolno" runat="server"></asp:Label></td>
                                <td class="bluecontentbold">
                                    <asp:Label CssClass="form-label-value small" ID="lbltpaid" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblTokenValData" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblDateOfReportingNWH" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="form-label small">Marital Status</td>
                                <td class="form-label small">If Patient Has Child </td>
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label small" ID="LblPatient" runat="server" Text="Patient Occupation"></asp:Label></td>
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label small" ID="LblOccupation" runat="server" Text="Employee/Main Member Occupation"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblMaritalStatus" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblChildYesNo" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblPatOccupation" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblMainMemberOccupation" runat="server"></asp:Label></td>
                            </tr>
                            <tr class="contentBack" style="display: none">
                                <td class="form-label small">Telephone No. (with STD)</td>
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label-value small" ID="LblMainMemberIncome" runat="server">Main Member Annual Income</asp:Label></td>
                            </tr>
                            <tr style="display: none">
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblTelephone" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblMainMemberIncomeData" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td class="form-label small">Address</td>
                                <td class="form-label small" id="TD_PolicyTypeLbl" runat="server">Policy/Card Type</td>
                                <td class="form-label small">Family Type</td>
                                <td class="form-label small">Family Card Type</td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lbladdr" runat="server"></asp:Label></td>
                                <td id="TD_PolicyTypeVal" runat="server">
                                    <asp:Label CssClass="form-label-value small" ID="lblpoltype" runat="server" Visible="false"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblFamilyType" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblFamilyCardType" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td class="form-label small">Village</td>
                                <td class="form-label small">District  </td>
                                <td class="form-label small">City/ Taluk</td>
                                <td class="form-label small">Pincode</td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblVillage" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblDistrict" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblCity" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblPostalCode" runat="server"></asp:Label></td>
                            </tr>

                            <tr class="contentBack">
                                <td class="form-label small">E-Mail ID</td>
                                <td class="form-label small">Mobile No.</td>
                                <td class="form-label small">Patient IP No.</td>
                                <td class="form-label small">Insurance Company</td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblmail" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblmobile" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LBLIPNo" runat="server" Text="IP Number"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblInscompname" runat="server"></asp:Label></td>
                            </tr>

                            <tr id="TR_EmpVillage" runat="server" visible="false" class="contentBack">
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label-value small" ID="LblEmployerVillage" runat="server">Employer/Cooperative Society Village </asp:Label></td>
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label-value small" ID="LblEmployerTaluk" runat="server">Employer/Cooperative Society Taluk    </asp:Label></td>
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label-value small" ID="LblEmployerDistrict" runat="server">Employer/Cooperative Society District    </asp:Label></td>
                            </tr>
                            <tr id="TR_EmpDistrict" runat="server" visible="false">
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblEmployerVillageData" runat="server">    </asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblEmployerTalukData" runat="server">     </asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblEmpDistrictData" runat="server">    </asp:Label></td>
                            </tr>
                            <tr class="contentBack" id="TRCGHS1" runat="server" visible="false">
                                <td class="form-label small">CGHS/ECHS Token Card Validity </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblTokenValid" runat="server"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Button ID="BtnAdmitCGHS" runat="server" Text="Admit Intimation to CGHS/ECHS" Width="210px" CssClass="btn__primary--large1" OnClick="BtnAdmitCGHS_Click" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr id="Td_PrmNum" runat="server">
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label-value small" ID="LblPrmNum" runat="server" Text="Premium paid receipt number" Visible="false"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblPrmNumData" runat="server" Visible="false"></asp:Label>
                                </td>
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label-value small" ID="lblemployer" runat="server" Style="display: none">Corporate/Employer</asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblcorporate" runat="server" Style="display: none"></asp:Label></td>
                            </tr>
                            <tr style="display: none;">
                                <td colspan="4">
                                    <div class="Table-header"><a>NK-48</a></div>
                                </td>
                            </tr>
                            <tr style="display: none;">
                                <td class="form-label small">Beneficiary is treated under NK-48</td>
                                <td class="form-label small">Ref NO</td>
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label-value small" ID="NK48RefNo" runat="server"></asp:Label></td>
                                <td class="form-label small"></td>
                            </tr>
                            <tr>
                            <tr style="display: none;">
                                <td colspan="4">
                                    <div class="Table-header"><a>Referrer Details</a></div>
                                </td>
                            </tr>
                            <tr style="display: none;">
                                <td class="form-label small">Referal Type</td>
                                <td class="form-label small">Date of Referal</td>
                                <td class="form-label small">Attendee Name</td>
                                <td class="form-label small">Referal ID</td>
                            </tr>
                            <tr style="display: none;">
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblReferalType" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblDateOfReferal" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblAttendeeName" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblReferalID" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr style="display: none;">
                                <td class="form-label small">Referred Hospital</td>
                                <td class="form-label small">Patient village</td>
                                <td class="form-label small">Remarks</td>
                            </tr>
                            <tr style="display: none;">
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblReferredHospital" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblReferredPatientVillage" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblReferalRemarks" runat="server"></asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <td colspan="4">
                                    <div class="Table-header"><a>Patient Medical Information</a></div>
                                </td>
                            </tr>
                            <tr class="contentBack">
                                <td><span class="form-label small">Chief Complaints/ Admission Ailment</span><br />
                                    <asp:Label CssClass="form-label-value small" ID="lblaail" runat="server"></asp:Label></td>
                                <td class="form-label small">Patient Injury Category<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblinjurycategory" runat="server"></asp:Label></td>
                                <td class="form-label small">Duration Of Present Ailment<br />
                                    <asp:Label CssClass="form-label-value small" ID="lbldurpail" runat="server"></asp:Label></td>

                                <td class="form-label small">Earlier History Of Present Ailment<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblehpail" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td id="TR_RelevantClinical" runat="server" class="form-label small">Relevent Clinical Findings<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblrcf" runat="server"></asp:Label></td>
                                <td id="TR_PEDComplication" runat="server" colspan="3" class="form-label small">Whether present ailment is a  complication of any Chronic /  Pre-Existing disease / Operation
                                        <asp:Label CssClass="form-label-value small" ID="lblpay" runat="server"></asp:Label></td>
                            </tr>
                            <tr id="TR_dueAlcohol" runat="server">
                                <td colspan="4">
                                    <label class="form-label small">Whether present illness is due to</label>
                                    <asp:CheckBoxList ID="CBLIllnessReasons" runat="server" RepeatDirection="Horizontal" Enabled="false" CssClass="form-check small">
                                    </asp:CheckBoxList>
                                </td>
                            </tr>
                            <tr style="width: 16%;" id="TR_BP0" runat="server">
                                <td colspan="4">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td style="width: 16%;"><label class="form-label small">B.P.</label></td>
                                            <td style="width: 16%;"><label class="form-label small">P. A.</label></td>
                                            <td style="width: 16%;"><label class="form-label small">C.S.V.</label></td>
                                            <td style="width: 16%;"><label class="form-label small">R.S.</label></td>
                                            <td style="width: 16%;"><label class="form-label small">Pulse</label></td>
                                            <td style="width: 16%;"><label class="form-label small">CNS</label></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr class="contentBack" id="TR_BP1" runat="server">
                                <td colspan="4">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td>
                                                <asp:Label CssClass="form-label-value small" ID="lblbp" runat="server"></asp:Label></td>
                                            <td>
                                                <asp:Label CssClass="form-label-value small" ID="lblpa" runat="server"></asp:Label></td>
                                            <td>
                                                <asp:Label CssClass="form-label-value small" ID="lblcsv" runat="server"></asp:Label></td>
                                            <td>
                                                <asp:Label CssClass="form-label-value small" ID="lblrs" runat="server"></asp:Label></td>
                                            <td>
                                                <asp:Label CssClass="form-label-value small" ID="LblPulse" runat="server"></asp:Label></td>
                                            <td>
                                                <asp:Label CssClass="form-label-value small" ID="LblCNS" runat="server"></asp:Label></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr id="TR_BP" runat="server">
                            </tr>
                            <tr>
                                <td class="form-label small">Temperature<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblTemperature" runat="server"></asp:Label></td>
                                <td class="form-label small"></td>
                                <td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                    <div class="Table-header"><a>Final Diagnosis</a></div>
                                </td>
                                <td>
                                    <div class="Table-header"><a>ICD Code</a></div>
                                </td>
                            </tr>
                            <tr class="contentBack">
                                <td colspan="3">
                                    <asp:Label CssClass="form-label-value small" ID="lblprodiag" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblicd" runat="server"></asp:Label></td>
                            </tr>

                            <tr runat="server" id="TRProviDiag2">
                                <td colspan="3">
                                    <asp:Label CssClass="form-label-value small" ID="LBLPDIAGNOSIS2" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LBLICD2" runat="server"></asp:Label>
                                </td>
                            </tr>

                            <tr runat="server" id="TRProviDiag3" class="contentBack">
                                <td colspan="3">
                                    <asp:Label CssClass="form-label-value small" ID="LBLPDIAGNOSIS3" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LBLICD3" runat="server"></asp:Label>
                                </td>
                            </tr>

                            <tr runat="server" id="TRProviDiag4">
                                <td colspan="3">
                                    <asp:Label CssClass="form-label-value small" ID="LBLPDIAGNOSIS4" runat="server"></asp:Label>
                                </td>

                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LBLICD4" runat="server"></asp:Label>
                                </td>
                            </tr>

                            <tr runat="server" id="TRProviDiag5" class="contentBack">
                                <td colspan="3">
                                    <asp:Label CssClass="form-label-value small" ID="LBLPDIAGNOSIS5" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LBLICD5" runat="server"></asp:Label>
                                </td>
                            </tr>



                            <tr>
                                <td colspan="3">
                                    <div class="Table-header"><a>Plan of Treatment</a></div>
                                </td>
                                <td>
                                    <div class="Table-header"><a>ICD 10 PCS Code</a></div>
                                </td>
                            </tr>
                            <tr class="contentBack">
                                <td class="form-label small">Treatment Type</td>
                                <td colspan="2">
                                    <asp:Label CssClass="form-label-value small" ID="lblTreatmentType" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr class="contentBack">
                                <td class="form-label small">Investigations</td>
                                <td colspan="2">
                                    <asp:Label CssClass="form-label-value small" ID="lblpltreat" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblcpt" runat="server"></asp:Label>
                                </td>
                            </tr>


                            <tr runat="server" id="TRPLT2">
                                <td class="form-label small ">Intensive Care</td>
                                <td colspan="2">
                                    <asp:Label CssClass="form-label-value small" ID="LBLINTENSIVECARE" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LBLCPTCODE2" runat="server"></asp:Label>
                                </td>
                            </tr>

                            <tr runat="server" id="TRPLT3" class="contentBack">
                                <td class="form-label small ">Medical Management</td>
                                <td colspan="2">
                                    <asp:Label CssClass="form-label-value small" ID="LBLMEDICALMANGEMENT" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LBLCPTCODE3" runat="server"></asp:Label>
                                </td>
                            </tr>

                            <tr runat="server" id="TRPLT4">
                                <td class="form-label small ">Surgical Management</td>
                                <td colspan="2">
                                    <asp:Label CssClass="form-label-value small" ID="LBLSURGICALMANAGEMENT" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LBLCPTCODE4" runat="server"></asp:Label>
                                </td>
                            </tr>

                            <tr runat="server" id="TRPLT5" class="contentBack">
                                <td class="form-label small ">Other Treatments</td>
                                <td colspan="2">
                                    <asp:Label CssClass="form-label-value small" ID="LBLPROPOSEDOTHERS" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LBLCPTCODE5" runat="server"></asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <td>
                                    <label class="form-label small">If surgery, type of Anesthesia</label>
                                    <asp:CheckBoxList ID="CBLAnesthesiaType" runat="server" RepeatDirection="Horizontal" Enabled="false" CssClass="form-check small">
                                    </asp:CheckBoxList>
                                </td>
                            </tr>
                            <tr runat="server" id="TR_PED">
                                <td colspan="4">
                                    <table class="content" style="width: 100%">
                                        <tr>
                                            <td colspan="4">
                                                <div class="Table-header"><a>Pre Existing Ailments</a></div>
                                            </td>
                                        </tr>
                                        <tr class="contentBack">
                                            <td class="form-label small">Hypertension<br />
                                                <asp:Label CssClass="form-label-value small" ID="lblhyper" runat="server"></asp:Label></td>
                                            <td class="form-label small">Diabetes<br />
                                                <asp:Label CssClass="form-label-value small" ID="lbldiabet" runat="server"></asp:Label></td>
                                            <td class="form-label small">Heart Disease<br />
                                                <asp:Label CssClass="form-label-value small" ID="lblheart" runat="server"> </asp:Label></td>
                                            <td class="form-label small">COPD<br />
                                                <asp:Label CssClass="form-label-value small" ID="lblcopd" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr class="contentBack">
                                            <td class="form-label small">Asthama<br />
                                                <asp:Label CssClass="form-label-value small" ID="lblastama" runat="server"></asp:Label></td>
                                            <td class="form-label small">S.T.D./HIV<br />
                                                <asp:Label CssClass="form-label-value small" ID="lblstd" runat="server"></asp:Label></td>
                                            <td class="form-label small">Epilepsy<br />
                                                <asp:Label CssClass="form-label-value small" ID="lblEpilepsy" runat="server"></asp:Label>
                                            </td>
                                            <td class="form-label small">Cancer<br />
                                                <asp:Label CssClass="form-label-value small" ID="LblCancer" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="form-label small">Arthritis<br />
                                                <asp:Label CssClass="form-label-value small" ID="lblarthiritis" runat="server"></asp:Label>
                                            </td>
                                            <td class="form-label small" style="width: 25%;">Congenital Disease<br />
                                                <asp:Label CssClass="form-label-value small" ID="LblCongDisease" runat="server"></asp:Label></td>
                                            <td class="form-label small" style="width: 25%;">Consanguineous Marriage<br />
                                                <asp:Label CssClass="form-label-value small" ID="LblConsagMarriage" runat="server"></asp:Label>
                                            </td>
                                            <td class="form-label small">Other Diseases<br />
                                                <asp:Label CssClass="form-label-value small" ID="lblothers" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td class="form-label small">Alcohol/Drugs Intoxication<br />
                                                <asp:Label CssClass="form-label-value small" ID="AlcoholLBL" runat="server"></asp:Label></td>
                                            <td class="form-label small">Smoking History<br />
                                                <asp:Label CssClass="form-label-value small" ID="lblsmoking" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <table id="TABLEMaternity" runat="server" class="content" style="width: 100%">
                                        <tr>
                                            <td colspan="4">
                                                <div class="Table-header"><a>Maternity Details</a></div>
                                            </td>
                                        </tr>
                                        <tr class="form-label small">
                                            <td style="width: 25%;"><label class="form-label small">G</label></td>
                                            <td style="width: 25%;"><label class="form-label small">P</label></td>
                                            <td style="width: 25%;"><label class="form-label small">L</label></td>
                                            <td style="width: 25%;"><label class="form-label small">A</label></td>
                                        </tr>
                                        <tr class="contentBack">
                                            <td>
                                                <asp:Label CssClass="form-label-value small" ID="LBLG" runat="server"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label CssClass="form-label-value small" ID="LBLP" runat="server"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label CssClass="form-label-value small" ID="LBLL" runat="server"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label CssClass="form-label-value small" ID="LBLA" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td><label class="form-label small">LMP</label><br />
                                                <asp:Label CssClass="form-label-value small" ID="LBLLMP" runat="server"></asp:Label>
                                            </td>
                                            <td><label class="form-label small">EDD</label><br />
                                                <asp:Label CssClass="form-label-value small" ID="LBLEDD" runat="server"></asp:Label>
                                            </td>
                                            <td><label class="form-label small">Expected</label><br />
                                                <asp:Label CssClass="form-label-value small" ID="LBLExpected" runat="server"></asp:Label>
                                            </td>
                                            <td></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>

                            <tr>
                                <td colspan="4"><b>In case of RTA </b>
                                </td>
                            </tr>
                            <tr class="contentBack">
                                <td class="form-label small">Cause Of Injury<br />
                                    <asp:Label CssClass="form-label-value small" ID="CauseOfInjuryLBL" runat="server"></asp:Label></td>
                                <td class="form-label small">Date Of Accident<br />
                                    <asp:Label CssClass="form-label-value small" ID="DateOfAccidentLBL" runat="server"></asp:Label></td>
                                <td class="form-label small">MLC/Non-MLC<br />
                                    <asp:Label CssClass="form-label-value small" ID="LblMLC" runat="server"></asp:Label>
                                </td>
                                <td class="form-label small">F.I.R/M.L.C/ Doc Certificate<br />
                                    <asp:Label CssClass="form-label-value small" ID="FIRLBL" runat="server"></asp:Label></td>

                            </tr>


                            <tr>
                                <td colspan="4">
                                    <div class="Table-header"><a>Hospital Information</a></div>
                                </td>
                            </tr>
                            <tr class="contentBack" >
                                <td class="form-label small">First Submission Time</td>
                                <td class="form-label small">Admission Date</td>
                                <td style="width: 25%; display:none;" class="form-label small">Treating Doctor 1(Dr.)</td>
                                <td class="form-label small" style="display:none;">Doctors Specialization 1</td>
                            </tr>
                            <tr class="contentBack" >
                                <td>
                                    <div class="d-flex">
                                        <asp:Label CssClass="form-label-value small" ID="lblFirstSubmitTime" runat="server"></asp:Label>&nbsp;
                                        <asp:CheckBox ID="chkFirstSubmitTime" runat="server" CssClass="form-check small" Text="Verified" />
                                    </div>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lbladate" runat="server"></asp:Label></td>
                                <td style="display:none;">
                                    <asp:Label CssClass="form-label-value small" ID="lbldoctor" runat="server"></asp:Label>
                                </td>
                                <td style="display:none;">
                                    <asp:Label CssClass="form-label-value small" ID="lblDocDesign" runat="server"></asp:Label></td>
                            </tr>
                            <tr class="contentBack" style="display:none;">
                                <td style="width: 25%;" class="form-label small">Doctor Registration No. 1</td>
                                <td class="form-label small">Doctor's Phone No. 1</td>
                                <td style="width: 25%;" class="form-label small">Treating Doctor 2(Dr.)</td>
                                <td class="form-label small">Doctors Specialization 2</td>
                            </tr>
                            <tr class="contentBack" style="display:none;">
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblregistrationno" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lbldphone" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lbldoctor2" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblDocDesign2" runat="server"></asp:Label></td>
                            </tr>
                            <tr class="contentBack" style="display:none;">
                                <td style="width: 25%;" class="form-label small">Doctor Registration No. 2</td>
                                <td class="form-label small">Doctor's Phone No. 2</td>
                                <td style="width: 25%;" class="form-label small">Treating Doctor 3(Dr.)</td>
                                <td class="form-label small">Doctors Specialization 3</td>
                            </tr>
                            <tr class="contentBack" style="display:none;">
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblregistrationno2" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lbldphone2" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lbldoctor3" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblDocDesign3" runat="server"></asp:Label></td>
                            </tr>
                            <tr class="contentBack" style="display:none;">
                                <td style="width: 25%;" class="form-label small">Doctor Registration No. 3</td>
                                <td class="form-label small">Doctor's Phone No. 3</td>
                                <td style="width: 25%;" class="form-label small">Expected Date of Surgery</td>
                                <td class="form-label small">Expected Discharge Date</td>
                            </tr>
                            <tr class="contentBack" style="display:none;">
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblregistrationno3" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lbldphone3" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblExpectedDateOfSurgery" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblddate" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="display: none">
                                <td class="form-label small">Discharge Date Updated By LO</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblddate_lo" runat="server"></asp:Label></td>
                                <td class="form-label small">FollowUp Date</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblFollowupDate" runat="server"></asp:Label></td>
                            </tr>
                            <tr class="contentBack">
                                <td class="form-label small">Duration of stay in ICU (Days) </td>
                                <td class="form-label small">Duration of Stay in Room (Days)</td>
                                <td class="form-label small">Total Duration of Stay (Days)</td>
                                <td class="form-label small">Status</td>
                            </tr>
                            <tr class="contentBack">
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblIcuDuration" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblRoomDuration" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lbldurstay" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblrqsttype" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td class="form-label small">Room Type/Room No./Bed No.<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblrtype" runat="server"></asp:Label></td>
                                <td class="form-label small">&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>

                            <tr id="TR_ConsulrDrchg" runat="server">
                                <td class="form-label small">Consultant Doctor Charges</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lbldfee" runat="server"></asp:Label></td>
                            </tr>
                            <tr id="TR_DutyDrChg" runat="server">
                                <td class="form-label small">Duty Doctor Charges</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lbldutydoctor" runat="server"></asp:Label>
                                </td>
                                <td class="form-label small">Nursing Charges</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblnursingcharges" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr class="contentBack" id="TR_RoomChg" runat="server">
                                <td class="form-label small">Room Charges/Day</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblrrent" runat="server"></asp:Label></td>
                                <td class="form-label small">ICU Charges/Day</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblicucharges" runat="server"></asp:Label></td>
                            </tr>
                            <tr class="contentBack" id="TR_medicineChg" runat="server">
                                <td class="form-label small">Medicine Charges</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblmedicine" runat="server"></asp:Label></td>
                                <td class="form-label small">Investigation Charges</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblicharge" runat="server"></asp:Label></td>
                            </tr>
                            <tr class="contentBack" id="TR_SurgeonChg" runat="server">
                                <td class="form-label small">Surgeon Charges</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblSurgeonCharges" runat="server"></asp:Label>
                                </td>
                                <td class="form-label small">Assistant Surgeon Charges</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblAsstSurgeon" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr id="TR_AnethesiaChg" runat="server">
                                <td class="form-label small">Anesthesia Charges</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblAnesthesia" runat="server"></asp:Label>
                                </td>
                                <td class="form-label small">OT Charges</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblexpen" runat="server"></asp:Label></td>
                            </tr>
                            <tr id="TR_ImplantName" runat="server">
                                <td class="form-label small">Implant Name</td>
                                <td class="bluecontentbold">
                                    <asp:Label CssClass="form-label-value small" ID="lblImplantName" runat="server"></asp:Label>
                                </td>
                                <td class="form-label small">Implant Charges</td>
                                <td class="bluecontentbold">
                                    <asp:Label CssClass="form-label-value small" ID="LblImplantCharges" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr id="TR_ConSumeChg" runat="server">
                                <td class="form-label small">Consumables Charges</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblConsumables" runat="server"></asp:Label>

                                </td>
                                <td class="form-label small">Diet Charges</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblDiet" runat="server"></asp:Label>
                                </td>

                            </tr>
                            <tr id="TR_BedSideChg" runat="server">
                                <td class="form-label small">BedSide Procedure Charges</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblBedsidecharges" runat="server"></asp:Label>
                                </td>

                                <td class="form-label small">Other Charges</td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblhosinfoothers" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="display: none">
                                <td class="form-label small">Package Description : Charges</td>
                                <td class="bluecontentbold" colspan="3">
                                    <asp:Label CssClass="form-label-value small" ID="lblPackageRate" runat="server"></asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <td class="bluecontentbold" colspan="4">
                                    <table style="width: 100%">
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
                                </td>
                            </tr>

                            <tr class="contentBack">
                                <td class="form-label small">Treatment Cost<br />
                                    <asp:Label CssClass="form-label-value small" ID="lbltcost" runat="server"></asp:Label></td>
                                <td colspan="3" class="form-label small">Treatment Cost (In Words)<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblcinwords" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="display: none">
                                <td class="form-label small">Case Sheet/Remarks<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblcasheet" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td class="form-label small">High Risk Consent Remarks<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblremarks" runat="server"></asp:Label></td>
                                <%--<td class="form-label small" id="td_lblcanelhead" visible="false" runat="server">Upload Cancellation File</td>
 <td>
 <asp:LinkButton ID="lnkCancelfile" runat="server"  OnClick="lnkCancelfile_Click"></asp:LinkButton>
 </td>--%>
                                <td class="form-label small" id="td_CancellationType" visible="false" runat="server">Cancellation Type<br />
                                    <asp:Label CssClass="form-label-value small" ID="LblCancellationType" runat="server" Visible="false"></asp:Label>
                                </td>
                                <td class="form-label small">Counseling Doctor Remarks<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblCounselingDoctorRemarks" runat="server"></asp:Label></td>
                                <td class="form-label small" id="td_lblcanelhead" visible="false" runat="server">Upload Cancellation File<br />
                                    <asp:LinkButton ID="lnkCancelfile" runat="server" OnClick="lnkCancelfile_Click"></asp:LinkButton>
                                </td>
                            </tr>

                            <tr class="contentBack" id="TRCGHS_RoomType" runat="server" visible="false">
                                <td class="form-label small">If Card Holder is choosing a higher entitlement (Room Type)
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblHigherRoomtype" runat="server"></asp:Label>
                                </td>
                                <td class="form-label small">Member Consent and Reason
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblMemberConsentReason" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                   <%-- <asp:GridView ID="GridViewShowUploadedFiles" runat="server" AutoGenerateColumns="False" CssClass="custom-grid display"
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
                                    <asp:GridView ID="GridViewShowUploadedFiles"
              runat="server"
              AutoGenerateColumns="False"
              CssClass="custom-grid display"
              Width="100%"
              OnSelectedIndexChanged="GridViewShowUploadedFiles_SelectedIndexChanged">
    <AlternatingRowStyle BackColor="GhostWhite" />
    <Columns>
        <asp:BoundField DataField="proc_code" HeaderText="Uploaded Files">
            <HeaderStyle Width="10%" />
        </asp:BoundField>
        <asp:BoundField DataField="DocumentType" HeaderText="Document Type">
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
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <asp:GridView ID="GridUploadVedio" runat="server" AutoGenerateColumns="False" CssClass="custom-grid display"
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
                                </td>
                            </tr>
                            <tr class="Table-header" id="trhispatientdetails" runat="server" visible="false">
                                <td colspan="4" style="height: 22px">HMIS Application Patient Details
                                </td>
                            </tr>
                            <tr id="trhispatientdetailsgrid" runat="server" visible="false">
                                <td colspan="4">
                                    <asp:GridView CssClass="custom-grid display" RowStyle-CssClass="content" ID="grid_hispatientdetails" runat="server" Width="100%" HeaderStyle-CssClass="Table-header"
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
                                </td>
                            </tr>
                            <tr class="Table-header" id="trnmidetails" runat="server" visible="false">
                                <td colspan="4" style="height: 22px">HMIS Application Remarks
                                </td>
                            </tr>
                            <tr id="trgridtrnmidetails" runat="server" visible="false">
                                <td colspan="4">
                                    <asp:UpdatePanel ID="UpdatePanel7" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:GridView ID="gredhisnmi" runat="server" Width="100%" CssClass="custom-grid display" HeaderStyle-CssClass="headerContent" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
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
                                </td>
                            </tr>






       <tr>
    <td colspan="4">
    
        <div class="Table-header"><a>Procedure & Doctore Details</a></div>
   
    </td>
</tr>
                               <tr>
<td colspan="4">
                             <div class="row" id="divPackageList" runat="server">                                                                           
                                        <div class="col-sm-12">
                                             <asp:UpdatePanel ID="UpdatePanelGrid" runat="server" UpdateMode="Conditional">
                                             <ContentTemplate>
                                            <asp:GridView ID="GridViewPackageDetails" runat="server" CssClass="custom-grid display" AutoGenerateColumns="False" EnableViewState="true"  >
                                            <Columns>
                                                 <asp:BoundField DataField="Type" HeaderText="Type" />
                                                 <asp:BoundField HeaderText="SpecialityID" DataField="SpecialityID"   />
                                                <asp:BoundField DataField="Speciality" HeaderText="Speciality" />
                                                  <asp:BoundField HeaderText="PackageCode" DataField="PackageCode"   />
                                                <asp:BoundField DataField="PackageName" HeaderText="Package Name" />
                                                 <asp:BoundField HeaderText="ProcedureCode" DataField="ProcedureCode"  />
                                                <asp:BoundField DataField="ProcedureName" HeaderText="Treatment/Procedure Code & Package" />
                                                <asp:BoundField HeaderText="StratCode" DataField="StratificationCode"  />
                                                <asp:BoundField HeaderText="StratDesc" DataField="StratificationDesc"  />
                                                <asp:BoundField DataField="StratificationAmt" HeaderText="StratAmt" />
                                                <asp:BoundField DataField="PackageCost" HeaderText="Package Cost" />
                                                <asp:BoundField DataField="NoOfDays" HeaderText="No of Days" />
                                                <asp:BoundField DataField="SubTotal" HeaderText="Sub Total" /> 
                                               
                                               
                                                

                                                    
                                             
                                             
                                            </Columns></asp:GridView>   

                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>                                       
                                    </div>
        </td>
</tr>
			                                                                                 <tr>

<td colspan="4">						                            <!-- Doctor List Section -->
<div class="row" id="divDoctorList" runat="server">                                                                           
    <div class="col-sm-12">
        <asp:UpdatePanel ID="UpdatePanelDoctor" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:GridView ID="GridViewDoctorDetails" runat="server" CssClass="custom-grid display" AutoGenerateColumns="False" >
                    <Columns>
                        
                        <asp:BoundField DataField="DoctorName" HeaderText="Doctor Name" />
                        <asp:BoundField DataField="DoctorRegNo" HeaderText="Doctor Reg No" />
                        <asp:BoundField DataField="DoctorSpecialization" HeaderText="Specialization" />
                        <asp:BoundField DataField="MobileNo" HeaderText="MobileNo" />
                        <asp:BoundField DataField="SpecialityId" HeaderText="Speciality ID" />
                   
                    </Columns>
                </asp:GridView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>                                       
</div>
        </td>
</tr>







                            <tr>

                                <td colspan="4">
                                    <div class="Table-header"><a>Processing Time Details</a></div>
                                </td>
                            </tr>

                            <tr class="contentBack">
                                <td class="form-label small">Submission Time<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblsubmittime" runat="server">
                                    </asp:Label>
                                </td>
                                <td class="form-label small">Process Time<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblauthtime" runat="server">
                                    </asp:Label>
                                </td>
                            </tr>
                            <tr style="display: none">
                                <td colspan="4">
                                    <div class="Table-header"><a>Payer/TPA Approved CAP Details</a></div>
                                </td>
                            </tr>
                            <tr class="contentBack" style="display: none">
                                <td class="form-label small">Room Charges/Day CAP<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblroomrent" runat="server"></asp:Label></td>
                                <td class="form-label small">ICU Charges/Day CAP<br />
                                    <asp:Label CssClass="form-label-value small" ID="LblICUCap" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr style="display: none">
                                <td class="form-label small">Medicine Charges CAP<br />
                                    <asp:Label CssClass="form-label-value small" ID="LblmedicineCAP" runat="server"></asp:Label></td>
                                <td class="form-label small">Investigation Charges CAP<br />
                                    <asp:Label CssClass="form-label-value small" ID="LblInvestigationCAP" runat="server"></asp:Label></td>
                            </tr>

                            <tr class="contentBack" style="display: none">
                                <td class="form-label small">Surgeon Charges CAP<br />
                                    <asp:Label CssClass="form-label-value small" ID="LblsurgeonCAP" runat="server"></asp:Label>
                                </td>
                                <td class="form-label small">Assistant Surgeon Charges CAP<br />
                                    <asp:Label CssClass="form-label-value small" ID="LblAsstSurgeonCAP" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr style="display: none">
                                <td class="form-label small">Anesthesia Charges CAP<br />
                                    <asp:Label CssClass="form-label-value small" ID="LblAnesthesiaCAP" runat="server"></asp:Label>
                                </td>
                                <td class="form-label small">OT Charges CAP<br />
                                    <asp:Label CssClass="form-label-value small" ID="LblOTCAP" runat="server"></asp:Label></td>
                            </tr>
                            <tr class="contentBack" style="display: none">
                                <td class="form-label small">Consultation Charges CAP<br />
                                    <asp:Label CssClass="form-label-value small" ID="lbldoctorsfee" runat="server"></asp:Label></td>

                                <td class="form-label small">Other Charges CAP<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblotherstp" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr style="display: none">
                                <td class="form-label small">Duration of Stay(Days) CAP<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblDurationCAP" runat="server"></asp:Label>
                                </td>
                                <td class="form-label small">OT Package  CAP<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblOTPackageCAP" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <div class="Table-header"><a>TPA/Payer Approved Details</a></div>
                                </td>
                            </tr>
                            <tr class="contentBack">
                                <td class="form-label small">Authorization No.<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblauthorisation" runat="server"></asp:Label></td>
                                <td class="form-label small">Claim No.<br />
                                    <asp:Label CssClass="form-label-value small" ID="LblClaimno" runat="server"></asp:Label></td>
                                <td class="form-label small">File No.<br />
                                    <asp:Label CssClass="form-label-value small" ID="Lblfileno" runat="server"></asp:Label>
                                </td>
                                  <td class="form-label small" style="height: 21px">Approved Amount<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblapproovedamt" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="display: none">
                                <td class="form-label small">Co-Payment</td>
                                <td class="form-label small">Co-Payment Type</td>
                                <td class="form-label small">Co-Payment % / Absolute</td>
                                <td class="form-label small">Co-Payment Remarks</td>
                            </tr>
                            <tr style="display: none">
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblCopayment" runat="server"></asp:Label>

                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblCopayType" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <div class="input-group-row">
                                        <asp:Label CssClass="form-label-value small" ID="lblCopayPercent" runat="server"></asp:Label>
                                        /
                <asp:Label CssClass="form-label-value small" ID="LblAbsValue" runat="server"></asp:Label>
                                    </div>
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="lblCoPayRemarks" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr class="contentBack">
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label small" ID="lblCmtAprAmt" runat="server" Text="committee Approved Amount"></asp:Label>
                                    <br />
                                    <asp:Label CssClass="form-label-value small" ID="lblCmmtApprAmnt" runat="server"></asp:Label></td>
                            </tr>
                            <tr class="contentBack">
                              
                                <td class="form-label small">Amount In Words<br />
                                    <asp:Label CssClass="form-label-value small" ID="lblamtinwords" runat="server"></asp:Label></td>
                                <td class="form-label small">Status<br />
                                    <asp:Label CssClass="form-label-value small" ID="lbltpaapproved" runat="server"></asp:Label></td>
                                <td class="form-label small" id="td_ProcessedbyHead" runat="server" visible="false">Processed By<br />
                                    <span id="td_ProcessedbyValue" runat="server">
                                        <asp:Label CssClass="form-label-value small" ID="lblapproved" runat="server" Visible="false"></asp:Label>
                                    </span>
                                </td>
                                <td<%-- colspan="3"--%> class="form-label small">Remarks<br />
                                    <asp:Label CssClass="form-label-value small" ID="LblRemarks2" runat="server"></asp:Label></td>
                            </tr>
                            <tr class="contentBack" id="TRCGHS2" runat="server" visible="false" valign="top">
                                <td class="form-label small">
                                    <asp:Label CssClass="form-label-value small" ID="LblDispClncH" runat="server" /></td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblDispClnc" runat="server"></asp:Label>

                                </td>
                                <td class="form-label small">Advised By
                                </td>
                                <td>
                                    <asp:Label CssClass="form-label-value small" ID="LblAdvBy" runat="server"></asp:Label>
                                </td>
                            </tr>
                           <%-- <tr>--%>
                                
                           <%-- </tr>--%>
                            <tr>
                                <td>
                                    <br />
                                </td>
                            </tr>
                            <tr class="contentBack">
                                <td colspan="4" align="center">
                                    <asp:Button ID="btnedit" runat="server" Text="Re-Request/Enhance" OnClick="btnedit_Click" CssClass="btn btn-primary btn-sm" />&nbsp;
 
  <asp:Button ID="BtnCancel" runat="server" Text="Cancel PreAuth" OnClientClick="return ShowCnacelAuthPanel();" CssClass="btn btn-primary btn-sm" />
                                </td>

                            </tr>
                            <tr>
                                <td colspan="4" style="padding-bottom: 30px;">
                                    <div></div>
                                    <br />
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:Panel ID="PanelCancelAuth" runat="server" Style="display: none; width: 700px;">
        <div class="modal-fullscreen">
            <div class="d-flex justify-content-center align-items-center vh-100">
                <div class="container-wrapper ">
                    <div class="body">
                        <div class="Table-header"><a>Cancel Preauth</a></div>
                        <div class="card-body" style="text-align: left;">
                            <span class="form-label small">Cancellation Type</span><sup style="color: red;">*</sup>
                            <asp:DropDownList ID="DdlCancelType" runat="server" CssClass="form-select small" AutoPostBack="false"></asp:DropDownList>
                            <br />
                            <span class="form-label small">Remarks</span><sup style="color: red;">*</sup>
                            <asp:TextBox ID="TxtCancelRemarks" runat="server" CssClass="form-control small" MaxLength="1000" Width="98%"></asp:TextBox>
                            <br />
                            <span class="form-label small">Upload Cancellation File(only PDF and JPG)</span><sup style="color: red;">*</sup>
                            <asp:FileUpload ID="File1" runat="server" CssClass="form-control small" />
                            <br />
                            <input type="hidden" id="Hidden2" runat="server" />
                            <div style="text-align: center;">
                                <asp:Button Text="Cancel Preauth" runat="server" ID="BtnCancelPreauth1" CssClass="btn btn-primary btn-sm" OnClientClick="return ValidateCloseRem();" OnClick="BtnCancelPreauth_Click" />
                                <asp:Button Text="Cancel" runat="server" ID="BtnCancel1" CssClass="btn btn-primary btn-sm" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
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
