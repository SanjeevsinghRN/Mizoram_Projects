<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HighEndFollowup.aspx.cs" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" Inherits="HighEnd_HighEndFollowup" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>MSHCS : HighEnd Followup</title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="../jquery-1.2.6.js"></script>
    <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
    <script src="../js/jquery-1.12.4.js"></script>
    <script src="../js/jquery-ui.js"></script>
    <script type="text/javascript" language="javascript">      

        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = '';
            var x = 400;
            var y = 140;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
            var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
            pnlLoad.style.display = 'none';
        }
        function onLoading() {
            var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
            pnlLoad.style.display = '';
            var x = 400;
            var y = 140;
            Sys.UI.DomElement.setLocation(pnlLoad, x, y);
        }
        function onLoaded() {
            var pnlLoad = $get('<%= this.pnlLoad.ClientID %>');
            pnlLoad.style.display = 'none';
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            pnlPopup.style.display = 'none';
        }
    </script>
    <script language="javascript" type="text/javascript">
        function allownumbers(e) {
            var a = e.charCode;
            if (a == 0) { return; }
            return ((a >= 48 && a <= 57));
        }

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
    <script language="javascript" type="text/javascript">

        function Validation() {
            var flag = true;
            var userrole = '<%=Session["userrole"]%>';
            if (userrole.toLocaleLowerCase() == "highend dmo") {
                flag = FinalValidation("SUBMITTED");
            }
            else if (userrole.toLocaleLowerCase() == "highend validator") {
                flag = FinalValidation_Validator();
            }
            else {
                flag = FinalValidation_UserRole();
            }

            return flag;
        }

        function FinalValidation_UserRole() {
            var userrole = '<%=Session["userrole"]%>';

            return true;
        }

        function FinalValidation_Validator() {
            var userrole = '<%=Session["userrole"]%>';

            if (userrole != "HighEnd VALIDATOR") {
                alert("Invalid login. Please logout and try again");
                return false;
            }

            return true;
        }

        function FinalValidation(tpaRequest) {
            var userrole = '<%=Session["userrole"]%>';

            if (userrole != "HighEnd DMO") {
                alert("Invalid login. Please logout and try again");
                return false;
            }

            return true;
        }
    </script>
    <script type="text/javascript" language="javascript" id="cal1x">
        document.write(getCalendarStyles());
        var cal1x = new CalendarPopup("testdiv1");
        cal1x.showNavigationDropdowns();
        //Added by Vigneshvel On 30-08-2024 {Hide calendar controls, if date not selected}
        document.addEventListener('click', function (event) {
            var clickedElement = event.target;
            var id = clickedElement.id;
            if (!id) {
                var parentWithId = clickedElement.closest('[id]');
                if (parentWithId) {
                    id = parentWithId.id;
                }
            }
            if (id == 'testdiv1' || id == 'anchor1x' || id == 'anchor2x' || id == 'Q1_MO_anchor2x' || id == 'Q2_anchor2x' || id == 'Q2_MO_anchor2x' || id == 'Q3_anchor2x' || id == 'Q3_MO_anchor2x' || id == 'Q4_anchor2x' || id == 'Q4_MO_anchor2x')
                document.getElementById('testdiv1').style.display = 'block';
            else
                document.getElementById('testdiv1').style.display = 'none';
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
        <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
        <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">
            <div class="modal-fullscreen">
                <div class="d-flex justify-content-center align-items-center vh-100">
                    <div class="container-wrapper ">
                        <div class="body">
                            <span style="color: white;">Saving...</span>
                            <br />
                            <img src="../imagesNew/ajax2.gif" height="25" width="25" alt="" />
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlLoad" runat="server" Style="display: none;">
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
        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel5">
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
        <div id="modalOverlay" class="modal-overlay"></div>
        <div style="width: 100%; text-align: center; visibility: hidden;">
            <img alt="" src="../imagesNew/activity.gif" id="hconlogo1" />
        </div>
        <div class="form-header" id="myHeader">
            <h6>HighEnd FollowUp</h6>
        </div>
        <div class="container-fluid" style="min-height: 400px;">
            <div id="accordion1">
                <div class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Patient/Member Information</a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row" id="TR_RefNo" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <asp:HyperLink CssClass="btn-link small" ID="HyperLinkHOME" runat="server" Text="HOME" NavigateUrl="~/HighEnd/HighEndFollowupInbox.aspx"></asp:HyperLink>&nbsp;
                                    <asp:Label CssClass="form-label small" ID="lbl_HyperLinkRefNo" runat="server">Ref ID:</asp:Label>&nbsp;
                                    <asp:HyperLink CssClass="btn-link small" ID="HyperLinkRefNo" runat="server" Target="_blank"></asp:HyperLink>&nbsp;
                                    <asp:Label CssClass="form-label small" ID="LblLockedBy" runat="server" Width="48%" ForeColor="red"></asp:Label>&nbsp;
                                    <asp:HiddenField ID="hidCreatedDate" runat="server"></asp:HiddenField>
                                    &nbsp;
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="gridView" OnRowDataBound="HistoryGridView_RowDataBound"
                                        AutoGenerateColumns="False">
                                        <Columns>
                                            <asp:HyperLinkField DataTextField="HISTORYID" DataNavigateUrlFields="HISTORYID,REFNO,TPACODE"
                                                DataNavigateUrlFormatString="HighEndFollowup.aspx?refno={1}&amp;historyid={0}&amp;payercode={2}" HeaderText="History Id" />
                                            <asp:BoundField DataField="CURRENT_QUARTER" HeaderText="Current Followup" />
                                            <asp:BoundField DataField="QUARTER1_VISIT_DATE1" HeaderText="Visit Date" />
                                            <asp:BoundField DataField="QUARTER1_SUBMITTED_BY" HeaderText="Submitted By" />
                                            <asp:BoundField DataField="QUARTER1_SUBMITTED_DATE1" HeaderText="Submitted On" />
                                            <asp:BoundField DataField="QUARTER1_DCMO_STATUS" HeaderText="DCMO Status" />
                                            <asp:BoundField DataField="QUARTER1_DCMO_DATE" HeaderText="DCMO Date" />
                                            <asp:BoundField DataField="QUARTER1_MO_BY" HeaderText="MO By" />
                                            <asp:BoundField DataField="QUARTER1_MO_DATE" HeaderText="MO Date" />
                                        </Columns>
                                        <HeaderStyle CssClass="form-label small" />
                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                    </asp:GridView>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3 form-label small"></div>
                                <div class="col-sm-3 form-label small"></div>
                                <div class="col-sm-3 form-label small"></div>
                                <div class="col-sm-3 form-label small"></div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Patient Information</a></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Patient Name
                                            <asp:Label CssClass="form-label-value small" ID="TextBox1" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3">
                                            <asp:Label CssClass="form-label small" ID="LblTPAIdH" runat="server">URN Number</asp:Label>
                                            <asp:Label CssClass="form-label-value small" ID="TextBox2" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            <asp:Label CssClass="form-label small" ID="LblcardHolder1" runat="server">Family Head Name</asp:Label>
                                            <asp:Label CssClass="form-label-value small" ID="TextBox3" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            <asp:Label CssClass="form-label small" ID="lblcardno" runat="server">Family Card No./ Policy No.</asp:Label>
                                            <asp:Label CssClass="form-label-value small" ID="TextBox4" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Enrolled Type
                                            <asp:Label CssClass="form-label-value small" ID="lblEnrolmentTypeDesc" runat="server" />
                                            <asp:HiddenField ID="hidEnrolmentType" runat="server" />
                                        </div>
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
                                            Patient IP No.
                                            <asp:Label CssClass="form-label-value small" ID="TextBox5" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Hospital
                                            <asp:Label CssClass="form-label-value small" ID="LblHospital" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Admission Date and Time
                                            <asp:Label CssClass="form-label-value small" ID="lbladmittime" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Discharge Date and Time
                                            <asp:Label CssClass="form-label-value small" ID="Label1" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Discharge Type
                                            <asp:Label CssClass="form-label-value small" ID="LblDischargeType" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Surgery Date and Time
                                            <asp:Label CssClass="form-label-value small" ID="lblSurgeryDate" runat="server"></asp:Label>
                                            <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff;margin-top:-110px;"></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-9 form-label small">
                                            Package Code : Description : Rate
                                            <div class="input-group-row">
                                                <asp:Label CssClass="form-label-value small" ID="lblPackage1_Name" runat="server"></asp:Label>
                                                :<asp:Label CssClass="form-label-value small" ID="lblPackage1_Rate" runat="server"></asp:Label>
                                                :<asp:Label CssClass="form-label-value small" ID="lblPackage1_Cycle" runat="server"></asp:Label>
                                                <asp:HiddenField ID="hidFollowup1Duration" runat="server" />
                                                <asp:HiddenField ID="hidFollowup2Duration" runat="server" />
                                                <asp:HiddenField ID="hidFollowup3Duration" runat="server" />
                                                <asp:HiddenField ID="hidFollowup4Duration" runat="server" />
                                                <asp:Label CssClass="form-label-value small" ID="hidCommitteePackageRate" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row" id="TR_Q1_DMO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 1 - DMO</a></div>
                                            <asp:HiddenField ID="hidQ1_dmoStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ1_pmStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ1_dcmoStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ1_moStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ1" runat="server" />
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Patient Visit Date<sup>*</sup>
                                            <div class="input-group-row">
                                                <input  class="form-control small" id="Q1_txtVisitDate" runat="server" type="text" enableviewstate="true" maxlength="10" style="width: 120px;" readonly="readOnly" />
                                                <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=Q1_txtVisitDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                                    <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                                <asp:DropDownList ID="Q1_ddlhour" runat="server" CssClass="form-select small" Width="80px">
                                                    <asp:ListItem>1</asp:ListItem>
                                                    <asp:ListItem>2</asp:ListItem>
                                                    <asp:ListItem>3</asp:ListItem>
                                                    <asp:ListItem>4</asp:ListItem>
                                                    <asp:ListItem>5</asp:ListItem>
                                                    <asp:ListItem>6</asp:ListItem>
                                                    <asp:ListItem>7</asp:ListItem>
                                                    <asp:ListItem>8</asp:ListItem>
                                                    <asp:ListItem>9</asp:ListItem>
                                                    <asp:ListItem>10</asp:ListItem>
                                                    <asp:ListItem>11</asp:ListItem>
                                                    <asp:ListItem>12</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:TextBox CssClass="form-control small" ID="Q1_TxtMin" MaxLength="2" Text="0" runat="server" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                                <asp:DropDownList ID="Q1_ddlampm" runat="server" CssClass="form-select small" Width="80px" >
                                                    <asp:ListItem>AM</asp:ListItem>
                                                    <asp:ListItem>PM</asp:ListItem>
                                                </asp:DropDownList>
                                                <ajaxToolkit:NumericUpDownExtender ID="NUD1" runat="server" Step="1" TargetControlID="Q1_TxtMin" Minimum="0" Maximum="59" Width="60" Tag="1" />
                                            </div>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Requested Amount<sup>*</sup>
                                            <asp:TextBox CssClass="form-control small" ID="Q1_txtRequestedAmount" runat="server" Text="" MaxLength="20" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Discharge Type<sup>*</sup>
                                            <asp:DropDownList ID="Q1_ddlDischargetype" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-3 form-label-small">
                                            Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q1_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row" id="tr_fileupload_old1" runat="server" visible="false">
                                        <div class="col-sm-12">
                                            <table width="100%" class="gridView">
                                                <thead>
                                                    <tr>
                                                        <th colspan="2" class="gridheader" style="width: 50%">Upload Files/Reports/ID/Scanned details &nbsp;<asp:Label ID="Q1_lblupl_1" runat="server"></asp:Label></th>
                                                        <th colspan="2" class="gridheader" style="width: 50%">Remarks</th>
                                                    </tr>
                                                </thead>
                                                <tr>
                                                    <td colspan="2">
                                                        <div class="input-group-row">
                                                            1.<asp:FileUpload CssClass="form-control small" ID="Q1_fupUploadFiles1" runat="server" /><asp:LinkButton CssClass="btn-link small" ID="Q1_LBFile1" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton>
                                                        </div>
                                                    </td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q1_txtUploadFilesRemarks1" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <div class="input-group-row">
                                                            2.<asp:FileUpload CssClass="form-control small" ID="Q1_fupUploadFiles2" runat="server" /><asp:LinkButton CssClass="btn-link small" ID="Q1_LBFile2" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton>
                                                        </div>
                                                    </td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q1_txtUploadFilesRemarks2" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <div class="input-group-row">
                                                            3.
                                            <asp:FileUpload CssClass="form-control small" ID="Q1_fupUploadFiles3" runat="server" /><asp:LinkButton CssClass="btn-link small" ID="Q1_LBFile3" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton>
                                                        </div>
                                                    </td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q1_txtUploadFilesRemarks3" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <div class="input-group-row">
                                                            4.Others
                                            <asp:FileUpload CssClass="form-control small" ID="Q1_fupUploadFiles4" runat="server" /><asp:LinkButton CssClass="btn-link small" ID="Q1_LBFile4" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton>
                                                        </div>
                                                    </td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q1_txtUploadFilesRemarks4" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <div class="input-group-row">
                                                            5.Others
                                            <asp:FileUpload CssClass="form-control small" ID="Q1_fupUploadFiles5" runat="server" /><asp:LinkButton CssClass="btn-link small" ID="Q1_LBFile5" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton>
                                                        </div>
                                                    </td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q1_txtUploadFilesRemarks5" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>

                                                <tr class="gridheader" style="display: none">
                                                    <td colspan="2">Video Files (<asp:Label ID="Q1_lblvidupl_1" runat="server"></asp:Label>)</td>
                                                    <td colspan="2">Remarks</td>
                                                </tr>

                                                <tr id="tr1" runat="server" visible="false">
                                                    <td colspan="2">
                                                        <div class="input-group-row">
                                                            1.
                                            <asp:FileUpload CssClass="form-control small" ID="Q1_FileVideo1" runat="server" /><asp:LinkButton CssClass="btn-link small" ID="Q1_lblFileVideo1" runat="server" Visible="false"></asp:LinkButton>
                                                        </div>
                                                    </td>
                                                    <td colspan="2">
                                                        <input id="Q1_txtVideoRemarks1" runat="server" class="form-control small" type="text" maxlength="150" style="width: 98%" /></td>
                                                </tr>
                                                <tr id="tr2" runat="server">
                                                    <td colspan="2">
                                                        <div class="input-group-row">
                                                            2.
                                            <asp:FileUpload CssClass="form-control small" ID="Q1_FileVideo2" runat="server" /><asp:LinkButton CssClass="btn-link small" ID="Q1_lblFileVideo2" runat="server" Visible="false"></asp:LinkButton>
                                                        </div>
                                                    </td>
                                                    <td colspan="2">
                                                        <input id="Q1_txtVideoRemarks2" runat="server" class="form-control small" type="text" maxlength="150" style="width: 98%" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </div>
                                    <div class="row" id="tr_fileupload_new1" runat="server" visible="false">
                                        <div class="col-sm-12">
                                            <div class="row">
                                                <div class="card-header col-sm-12" id="td_grid_file_header1" runat="server" visible="false"><a>Eligibility Documents</a></div>
                                            </div>
                                            <div class="row">
                                                <div class="col-sm-12 form-label small">
                                                    <asp:GridView CssClass="gridView" ID="GVFollowup1" runat="server" Width="100%" AutoGenerateColumns="False" EnableViewState="true" OnRowCreated="GVFiles_RowCreated"
                                                        AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="INVESTIGATION_DOCUMENT_SETTING_ID,ENTITYCODE,MODULE,USERROLE,PROCEDURENAME,ACTIVE,HID" OnRowDataBound="GVFiles_RowDataBound">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="30%">
                                                                <ItemTemplate>
                                                                    <asp:Label CssClass="form-label small" ID="lblDocumentTitle" runat="server" Text='<%# Eval("DOCUMENT_TITLE") %>' />
                                                                    <asp:Label CssClass="form-label small" ID="lblDocumentMandatory" runat="server" Text="" ForeColor="Red" Font-Bold="true" />
                                                                    <br />
                                                                    <asp:Label CssClass="form-label small" ID="lblDocumentDescription" runat="server" Text='<%# Eval("DOCUMENT_DESCRIPTION") %>' />
                                                                    <asp:HiddenField ID="hidDocumentMandatory" runat="server" Value='<%# Eval("MANDATORY") %>' />
                                                                    <asp:HiddenField ID="hidFileSize" runat="server" Value='<%# Eval("SIZE_IN_BYTES") %>' />
                                                                    <asp:HiddenField ID="hidFileType" runat="server" Value='<%# Eval("FILETYPE") %>' />
                                                                    <asp:HiddenField ID="hidRowOrder" runat="server" Value='<%# Eval("ROWORDER") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Available" ItemStyle-Width="10%">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="15%">
                                                                <ItemTemplate>
                                                                    <asp:FileUpload ID="fbDocument1" runat="server"></asp:FileUpload>
                                                                    <asp:LinkButton CssClass="btn-link small" ID="lblDocument1" runat="server" MaxLength="100" Text='<%# Eval("DOCUMENT1") %>' OnClick="LbDocumentDownload_Click" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%">
                                                                <ItemTemplate>
                                                                    <asp:TextBox CssClass="form-control small" ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>' Width="95%"></asp:TextBox>
                                                                    <asp:HiddenField ID="hidRemarksDesc" runat="server" Value="Remarks" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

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
                            <div class="row" id="TR_Q1_Uiic_PM" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 1 - UIIC Project Manager</a></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Status<sup>*</sup>
                                            <asp:DropDownList ID="Q1_Uiic_PM_ddlStatus" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-9 form-label small">
                                            Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q1_Uiic_PM_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row" id="TR_Q1_DCMO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 1 - DCMO</a></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Patient visited for follow-up<sup>*</sup>
                                            <asp:DropDownList ID="Q1_DCMO_ddlStatus" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-9 form-label small">
                                            Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q1_DCMO_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row" id="TR_Q1_MO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 1 - MO</a></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Status<sup>*</sup>
                                            <asp:DropDownList ID="Q1_MO_ddlStatus" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Approved Amount<sup>*</sup>
                                            <asp:TextBox CssClass="form-control small" ID="Q1_MO_txtApprovedAmount" runat="server" Text="" MaxLength="20"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Payment Released Date<sup>*</sup>
                                            <div class="input-group-row">
                                            <input  class="form-control small" id="Q1_MO_txtPaymentReleasedDate" runat="server" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
                                            <a id="Q1_MO_anchor2x" onclick="cal1x.select(document.getElementById('<%=Q1_MO_txtPaymentReleasedDate.ClientID%>'),'Q1_MO_anchor2x','dd/MM/yyyy'); return false;">
                                                <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                                </div>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q1_MO_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row" id="TR_Q2_DMO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 2 - DMO</a></div>
                                            <asp:HiddenField ID="hidQ2_dmoStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ2_pmStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ2_dcmoStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ2_moStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ2" runat="server" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Patient Visit Date<sup>*</sup>
                                            <div class="input-group-row">
                                            <input  class="form-control small" style="width:120px" id="Q2_txtVisitDate" runat="server" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
                                            <a id="Q2_anchor2x" onclick="cal1x.select(document.getElementById('<%=Q2_txtVisitDate.ClientID%>'),'Q2_anchor2x','dd/MM/yyyy'); return false;">
                                                <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                            <asp:DropDownList ID="Q2_ddlhour" runat="server" CssClass="form-select small" Width="80px">
                                                <asp:ListItem>1</asp:ListItem>
                                                <asp:ListItem>2</asp:ListItem>
                                                <asp:ListItem>3</asp:ListItem>
                                                <asp:ListItem>4</asp:ListItem>
                                                <asp:ListItem>5</asp:ListItem>
                                                <asp:ListItem>6</asp:ListItem>
                                                <asp:ListItem>7</asp:ListItem>
                                                <asp:ListItem>8</asp:ListItem>
                                                <asp:ListItem>9</asp:ListItem>
                                                <asp:ListItem>10</asp:ListItem>
                                                <asp:ListItem>11</asp:ListItem>
                                                <asp:ListItem>12</asp:ListItem>
                                            </asp:DropDownList><asp:TextBox CssClass="form-control small" ID="Q2_TxtMin" MaxLength="2" Text="0" runat="server" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                            <asp:DropDownList ID="Q2_ddlampm" runat="server" CssClass="form-select small" Width="80px">
                                                <asp:ListItem>AM</asp:ListItem>
                                                <asp:ListItem>PM</asp:ListItem>
                                            </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NumericUpDownExtender1" runat="server" Step="1" TargetControlID="Q2_TxtMin" Minimum="0" Maximum="59" Width="60" Tag="1" />
                                                </div>

                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Requested Amount<sup>*</sup>
                                            <asp:TextBox CssClass="form-control small" ID="Q2_txtRequestedAmount" runat="server" Text="" MaxLength="20" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Discharge Type<sup>*</sup>
                                            <asp:DropDownList ID="Q2_ddlDischargetype" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q2_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row" id="tr_fileupload_old2" runat="server" visible="false">
                                        <div class="col-sm-12">
                                            <table width="100%" class="gridView">
                                                <thead>
                                                    <tr>
                                                        <th colspan="2" class="gridheader" style="width: 50%">Upload Files/Reports/ID/Scanned details &nbsp;<asp:Label ID="Q2_lblupl_1" runat="server"></asp:Label></th>
                                                        <th colspan="2" class="gridheader" style="width: 50%">Remarks</th>
                                                    </tr>
                                                </thead>
                                                <tr>
                                                    <td colspan="2">1.
                                <asp:FileUpload ID="Q2_fupUploadFiles1" runat="server" /><asp:LinkButton ID="Q2_LBFile1" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q2_txtUploadFilesRemarks1" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">2.
                                <asp:FileUpload ID="Q2_fupUploadFiles2" runat="server" /><asp:LinkButton ID="Q2_LBFile2" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q2_txtUploadFilesRemarks2" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">3.
                                <asp:FileUpload ID="Q2_fupUploadFiles3" runat="server" /><asp:LinkButton ID="Q2_LBFile3" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q2_txtUploadFilesRemarks3" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">4.
                                <asp:FileUpload ID="Q2_fupUploadFiles4" runat="server" /><asp:LinkButton ID="Q2_LBFile4" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q2_txtUploadFilesRemarks4" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">5.
                                <asp:FileUpload ID="Q2_fupUploadFiles5" runat="server" /><asp:LinkButton ID="Q2_LBFile5" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q2_txtUploadFilesRemarks5" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>

                                                <tr class="gridheader">
                                                    <td colspan="2">Video Files (<asp:Label ID="Q2_lblvidupl_1" runat="server"></asp:Label>)</td>
                                                    <td colspan="2">Remarks</td>
                                                </tr>

                                                <tr id="tr3" runat="server">
                                                    <td colspan="2">1.
                                <asp:FileUpload ID="Q2_FileVideo1" runat="server" /><asp:LinkButton ID="Q2_lblFileVideo1" runat="server" Visible="false"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <input  class="form-control small" id="Q2_txtVideoRemarks1" runat="server" type="text" maxlength="150" style="width: 98%" /></td>
                                                </tr>
                                                <tr id="tr4" runat="server">
                                                    <td colspan="2">2.
                                <asp:FileUpload ID="Q2_FileVideo2" runat="server" /><asp:LinkButton ID="Q2_lblFileVideo2" runat="server" Visible="false"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <input  class="form-control small" id="Q2_txtVideoRemarks2" runat="server" type="text" maxlength="150" style="width: 98%" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </div>
                                    <div class="row" id="tr_fileupload_new2" runat="server" visible="false">
                                        <div class="col-sm-12">
                                            <div class="row">
                                                <div class="card-header col-sm-12" id="td_grid_file_header2" runat="server" visible="false"><a>Eligibility Documents</a></div>
                                            </div>
                                            <div class="row">
                                                <div class="col-sm-3 form-label small">
                                                    <asp:GridView CssClass="gridView" ID="GVFollowup2" runat="server" Width="100%" AutoGenerateColumns="False" EnableViewState="true" OnRowCreated="GVFiles_RowCreated"
                                                        AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="INVESTIGATION_DOCUMENT_SETTING_ID,ENTITYCODE,MODULE,USERROLE,PROCEDURENAME,ACTIVE,HID" OnRowDataBound="GVFiles_RowDataBound">
                                                        <Columns>

                                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="30%">
                                                                <ItemTemplate>
                                                                    <asp:Label CssClass="form-label small" ID="lblDocumentTitle" runat="server" Text='<%# Eval("DOCUMENT_TITLE") %>' />
                                                                    <asp:Label CssClass="form-label small" ID="lblDocumentMandatory" runat="server" Text="" ForeColor="Red" Font-Bold="true" />
                                                                    <br />
                                                                    <asp:Label CssClass="form-label small" ID="lblDocumentDescription" runat="server" Text='<%# Eval("DOCUMENT_DESCRIPTION") %>' />
                                                                    <asp:HiddenField ID="hidDocumentMandatory" runat="server" Value='<%# Eval("MANDATORY") %>' />
                                                                    <asp:HiddenField ID="hidFileSize" runat="server" Value='<%# Eval("SIZE_IN_BYTES") %>' />
                                                                    <asp:HiddenField ID="hidFileType" runat="server" Value='<%# Eval("FILETYPE") %>' />
                                                                    <asp:HiddenField ID="hidRowOrder" runat="server" Value='<%# Eval("ROWORDER") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Available" ItemStyle-Width="10%">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="15%">
                                                                <ItemTemplate>
                                                                    <asp:FileUpload ID="fbDocument1" runat="server"></asp:FileUpload>
                                                                    <asp:LinkButton CssClass="btn-link small" ID="lblDocument1" runat="server" MaxLength="100" Text='<%# Eval("DOCUMENT1") %>' OnClick="LbDocumentDownload_Click" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%">
                                                                <ItemTemplate>
                                                                    <asp:TextBox CssClass="form-control small" ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>' Width="95%"></asp:TextBox>
                                                                    <asp:HiddenField ID="hidRemarksDesc" runat="server" Value="Remarks" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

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
                            <br />
                            <div class="row" id="TR_Q2_Uiic_PM" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 2 - UIIC Project Manager</a></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Status<sup>*</sup>
                                            <asp:DropDownList ID="Q2_Uiic_PM_ddlStatus" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-9 form-label small">
                                            Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q2_Uiic_PM_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row" id="TR_Q2_DCMO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 2 - DCMO</a></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Patient visited for follow-up<sup>*</sup>
                                            <asp:DropDownList ID="Q2_DCMO_ddlStatus" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-9 form-label small">
                                            Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q2_DCMO_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row" id="TR_Q2_MO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 2 - MO</a></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Status<sup>*</sup>
                                            <asp:DropDownList ID="Q2_MO_ddlStatus" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Approved Amount<sup>*</sup>
                                            <asp:TextBox CssClass="form-control small" ID="Q2_MO_txtApprovedAmount" runat="server" Text="" MaxLength="20"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Payment Released Date<sup>*</sup>
                                            <div class="input-group-row">
                                            <input  class="form-control small" id="Q2_MO_txtPaymentReleasedDate" runat="server" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
                                            <a id="Q2_MO_anchor2x" onclick="cal1x.select(document.getElementById('<%=Q2_MO_txtPaymentReleasedDate.ClientID%>'),'Q2_MO_anchor2x','dd/MM/yyyy'); return false;">
                                                <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                                </div>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q2_MO_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row" id="TR_Q3_DMO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 3 - DMO</a></div>
                                            <asp:HiddenField ID="hidQ3_dmoStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ3_pmStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ3_dcmoStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ3_moStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ3" runat="server" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Patient Visit Date<sup>*</sup>
                                            <div class="input-group-row">
                                            <input  class="form-control small"  style="width:120px" id="Q3_txtVisitDate" runat="server" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
                                            <a id="Q3_anchor2x" onclick="cal1x.select(document.getElementById('<%=Q3_txtVisitDate.ClientID%>'),'Q3_anchor2x','dd/MM/yyyy'); return false;">
                                                <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                            <asp:DropDownList ID="Q3_ddlhour" runat="server" CssClass="form-select small" Width="80px">
                                                <asp:ListItem>1</asp:ListItem>
                                                <asp:ListItem>2</asp:ListItem>
                                                <asp:ListItem>3</asp:ListItem>
                                                <asp:ListItem>4</asp:ListItem>
                                                <asp:ListItem>5</asp:ListItem>
                                                <asp:ListItem>6</asp:ListItem>
                                                <asp:ListItem>7</asp:ListItem>
                                                <asp:ListItem>8</asp:ListItem>
                                                <asp:ListItem>9</asp:ListItem>
                                                <asp:ListItem>10</asp:ListItem>
                                                <asp:ListItem>11</asp:ListItem>
                                                <asp:ListItem>12</asp:ListItem>
                                            </asp:DropDownList><asp:TextBox CssClass="form-control small" ID="Q3_TxtMin" MaxLength="2" Text="0" runat="server" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                            <asp:DropDownList ID="Q3_ddlampm" runat="server" CssClass="form-select small" Width="80px">
                                                <asp:ListItem>AM</asp:ListItem>
                                                <asp:ListItem>PM</asp:ListItem>
                                            </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NumericUpDownExtender2" runat="server" Step="1" TargetControlID="Q3_TxtMin" Minimum="0" Maximum="59" Width="60" Tag="1" />
                                                </div>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Requested Amount<sup>*</sup>
                                            <asp:TextBox CssClass="form-control small" ID="Q3_txtRequestedAmount" runat="server" Text="" MaxLength="20" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Discharge Type<sup>*</sup>
                                            <asp:DropDownList ID="Q3_ddlDischargetype" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q3_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row" id="tr_fileupload_old3" runat="server" visible="false">
                                        <div class="col-sm-12">
                                            <table width="100%" class="gridView">
                                                <thead>
                                                    <tr>
                                                        <th colspan="2" class="gridheader" style="width: 50%">Upload Files/Reports/ID/Scanned details &nbsp;<asp:Label ID="Q3_lblupl_1" runat="server"></asp:Label></th>
                                                        <th colspan="2" class="gridheader" style="width: 50%">Remarks</th>
                                                    </tr>
                                                </thead>
                                                <tr>
                                                    <td colspan="2">1.
                                <asp:FileUpload ID="Q3_fupUploadFiles1" runat="server" /><asp:LinkButton ID="Q3_LBFile1" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q3_txtUploadFilesRemarks1" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">2.
                                <asp:FileUpload ID="Q3_fupUploadFiles2" runat="server" /><asp:LinkButton ID="Q3_LBFile2" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q3_txtUploadFilesRemarks2" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">3.
                                <asp:FileUpload ID="Q3_fupUploadFiles3" runat="server" /><asp:LinkButton ID="Q3_LBFile3" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q3_txtUploadFilesRemarks3" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">4.
                                <asp:FileUpload ID="Q3_fupUploadFiles4" runat="server" /><asp:LinkButton ID="Q3_LBFile4" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q3_txtUploadFilesRemarks4" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">5.
                                <asp:FileUpload ID="Q3_fupUploadFiles5" runat="server" /><asp:LinkButton ID="Q3_LBFile5" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q3_txtUploadFilesRemarks5" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>

                                                <tr class="gridheader">
                                                    <td colspan="2">Video Files (<asp:Label ID="Q3_lblvidupl_1" runat="server"></asp:Label>)</td>
                                                    <td colspan="2">Remarks</td>
                                                </tr>

                                                <tr id="tr5" runat="server">
                                                    <td colspan="2">1.
                                <asp:FileUpload ID="Q3_FileVideo1" runat="server" /><asp:LinkButton ID="Q3_lblFileVideo1" runat="server" Visible="false"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <input  class="form-control small" id="Q3_txtVideoRemarks1" runat="server" type="text" maxlength="150" style="width: 98%" /></td>
                                                </tr>
                                                <tr id="tr6" runat="server">
                                                    <td colspan="2">2.
                                <asp:FileUpload ID="Q3_FileVideo2" runat="server" /><asp:LinkButton ID="Q3_lblFileVideo2" runat="server" Visible="false"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <input  class="form-control small" id="Q3_txtVideoRemarks2" runat="server" type="text" maxlength="150" style="width: 98%" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </div>
                                    <div class="row" id="tr_fileupload_new3" runat="server" visible="false">
                                        <div class="col-sm-12">
                                            <div class="row">
                                                <div class="col-sm-12" id="td_grid_file_header3" runat="server" visible="false"><a>Eligibility Documents</a></div>
                                            </div>
                                            <div class="row">
                                                <div class="col-sm-12 form-label small">
                                                    <asp:GridView CssClass="gridView" ID="GVFollowup3" runat="server" Width="100%" AutoGenerateColumns="False" EnableViewState="true" OnRowCreated="GVFiles_RowCreated"
                                                        AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="INVESTIGATION_DOCUMENT_SETTING_ID,ENTITYCODE,MODULE,USERROLE,PROCEDURENAME,ACTIVE,HID" OnRowDataBound="GVFiles_RowDataBound">
                                                        <Columns>

                                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="30%">
                                                                <ItemTemplate>
                                                                    <asp:Label CssClass="form-label small" ID="lblDocumentTitle" runat="server" Text='<%# Eval("DOCUMENT_TITLE") %>' />
                                                                    <asp:Label CssClass="form-label small" ID="lblDocumentMandatory" runat="server" Text="" ForeColor="Red" Font-Bold="true" />
                                                                    <br />
                                                                    <asp:Label CssClass="form-label small" ID="lblDocumentDescription" runat="server" Text='<%# Eval("DOCUMENT_DESCRIPTION") %>' />
                                                                    <asp:HiddenField ID="hidDocumentMandatory" runat="server" Value='<%# Eval("MANDATORY") %>' />
                                                                    <asp:HiddenField ID="hidFileSize" runat="server" Value='<%# Eval("SIZE_IN_BYTES") %>' />
                                                                    <asp:HiddenField ID="hidFileType" runat="server" Value='<%# Eval("FILETYPE") %>' />
                                                                    <asp:HiddenField ID="hidRowOrder" runat="server" Value='<%# Eval("ROWORDER") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Available" ItemStyle-Width="10%">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="15%">
                                                                <ItemTemplate>
                                                                    <asp:FileUpload ID="fbDocument1" runat="server"></asp:FileUpload>
                                                                    <asp:LinkButton CssClass="btn-link small" ID="lblDocument1" runat="server" MaxLength="100" Text='<%# Eval("DOCUMENT1") %>' OnClick="LbDocumentDownload_Click" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%">
                                                                <ItemTemplate>
                                                                    <asp:TextBox CssClass="form-control small" ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>' Width="95%"></asp:TextBox>
                                                                    <asp:HiddenField ID="hidRemarksDesc" runat="server" Value="Remarks" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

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
                            <br />
                            <div class="row" id="TR_Q3_Uiic_PM" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 3 - UIIC Project Manager</a></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Status<sup>*</sup>
                                            <asp:DropDownList ID="Q3_Uiic_PM_ddlStatus" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-9 form-label small">
                                            Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q3_Uiic_PM_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row" id="TR_Q3_DCMO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 3 - DCMO</a></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Patient visited for follow-up<sup>*</sup>
                                            <asp:DropDownList ID="Q3_DCMO_ddlStatus" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-9 form-label small">
                                            Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q3_DCMO_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row" id="TR_Q3_MO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 3 - MO</a></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Status<sup>*</sup>
                                            <asp:DropDownList ID="Q3_MO_ddlStatus" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Approved Amount<sup>*</sup>
                                            <asp:TextBox CssClass="form-control small" ID="Q3_MO_txtApprovedAmount" runat="server" Text="" MaxLength="20"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Payment Released Date<sup>*</sup>
                                            <div class="input-group-row">
                                            <input  class="form-control small" id="Q3_MO_txtPaymentReleasedDate" runat="server" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
                                            <a id="Q3_MO_anchor2x" onclick="cal1x.select(document.getElementById('<%=Q3_MO_txtPaymentReleasedDate.ClientID%>'),'Q3_MO_anchor2x','dd/MM/yyyy'); return false;">
                                                <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                                </div>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q3_MO_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row" id="TR_Q4_DMO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 4 - DMO</a></div>
                                            <asp:HiddenField ID="hidQ4_dmoStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ4_pmStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ4_dcmoStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ4_moStatus" runat="server" />
                                            <asp:HiddenField ID="hidQ4" runat="server" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">
                                            Patient Visit Date<sup>*</sup>
                                            <div class="input-group-row">
                                            <input  class="form-control small" style="width:120px" id="Q4_txtVisitDate" runat="server" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
                                            <a id="Q4_anchor2x" onclick="cal1x.select(document.getElementById('<%=Q4_txtVisitDate.ClientID%>'),'Q4_anchor2x','dd/MM/yyyy'); return false;">
                                                <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                            <asp:DropDownList ID="Q4_ddlhour" runat="server" CssClass="form-select small" Width="80px">
                                                <asp:ListItem>1</asp:ListItem>
                                                <asp:ListItem>2</asp:ListItem>
                                                <asp:ListItem>3</asp:ListItem>
                                                <asp:ListItem>4</asp:ListItem>
                                                <asp:ListItem>5</asp:ListItem>
                                                <asp:ListItem>6</asp:ListItem>
                                                <asp:ListItem>7</asp:ListItem>
                                                <asp:ListItem>8</asp:ListItem>
                                                <asp:ListItem>9</asp:ListItem>
                                                <asp:ListItem>10</asp:ListItem>
                                                <asp:ListItem>11</asp:ListItem>
                                                <asp:ListItem>12</asp:ListItem>
                                            </asp:DropDownList><asp:TextBox CssClass="form-control small" ID="Q4_TxtMin" MaxLength="2" Text="0" runat="server" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                            <asp:DropDownList ID="Q4_ddlampm" runat="server" CssClass="form-select small" Width="80px">
                                                <asp:ListItem>AM</asp:ListItem>
                                                <asp:ListItem>PM</asp:ListItem>
                                            </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NumericUpDownExtender3" runat="server" Step="1" TargetControlID="Q4_TxtMin" Minimum="0" Maximum="59" Width="60" Tag="1" />
                                                </div>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Requested Amount<sup>*</sup>
                                            <asp:TextBox CssClass="form-control small" ID="Q4_txtRequestedAmount" runat="server" Text="" MaxLength="20" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Discharge Type<sup>*</sup>
                                            <asp:DropDownList ID="Q4_ddlDischargetype" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-3 form-label small">
                                            Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q4_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row" id="tr_fileupload_old4" runat="server" visible="false">
                                        <div class="col-sm-12">
                                            <table width="100%" class="gridView">
                                                <thead>
                                                    <tr>
                                                        <th colspan="2" class="gridheader" style="width: 50%">Upload Files/Reports/ID/Scanned details &nbsp;<asp:Label ID="Q4_lblupl_1" runat="server"></asp:Label></th>
                                                        <th colspan="2" class="gridheader" style="width: 50%">Remarks</th>
                                                    </tr>
                                                </thead>
                                                <tr>
                                                    <td colspan="2">1.
                                <asp:FileUpload ID="Q4_fupUploadFiles1" runat="server" /><asp:LinkButton ID="Q4_LBFile1" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q4_txtUploadFilesRemarks1" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">2.
                                <asp:FileUpload ID="Q4_fupUploadFiles2" runat="server" /><asp:LinkButton ID="Q4_LBFile2" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q4_txtUploadFilesRemarks2" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">3.
                                <asp:FileUpload ID="Q4_fupUploadFiles3" runat="server" /><asp:LinkButton ID="Q4_LBFile3" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q4_txtUploadFilesRemarks3" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">4.
                                <asp:FileUpload ID="Q4_fupUploadFiles4" runat="server" /><asp:LinkButton ID="Q4_LBFile4" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q4_txtUploadFilesRemarks4" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">5.
                                <asp:FileUpload ID="Q4_fupUploadFiles5" runat="server" /><asp:LinkButton ID="Q4_LBFile5" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <asp:TextBox CssClass="form-control small" ID="Q4_txtUploadFilesRemarks5" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                                </tr>

                                                <tr class="gridheader">
                                                    <td colspan="2">Video Files (<asp:Label ID="Q4_lblvidupl_1" runat="server"></asp:Label>)</td>
                                                    <td colspan="2">Remarks</td>
                                                </tr>

                                                <tr id="tr7" runat="server">
                                                    <td colspan="2">1.
                                <asp:FileUpload ID="Q4_FileVideo1" runat="server" /><asp:LinkButton ID="Q4_lblFileVideo1" runat="server" Visible="false"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <input  class="form-control small" id="Q4_txtVideoRemarks1" runat="server" type="text" maxlength="150" style="width: 98%" /></td>
                                                </tr>
                                                <tr id="tr8" runat="server">
                                                    <td colspan="2">2.
                                <asp:FileUpload ID="Q4_FileVideo2" runat="server" /><asp:LinkButton ID="Q4_lblFileVideo2" runat="server" Visible="false"></asp:LinkButton></td>
                                                    <td colspan="2">
                                                        <input  class="form-control small" id="Q4_txtVideoRemarks2" runat="server" type="text" maxlength="150" style="width: 98%" /></td>
                                                </tr>

                                            </table>
                                        </div>
                                    </div>
                                    <div class="row" id="tr_fileupload_new4" runat="server" visible="false">
                                        <div class="col-sm-12">
                                            <div class="row">
                                                <div class="card-header col-sm-12" id="td_grid_file_header4" runat="server" visible="false"><a>Eligibility Documents</a></div>
                                            </div>
                                            <div class="row">
                                                <div class="col-sm-3 form-label small">
                                                    <asp:GridView CssClass="gridView" ID="GVFollowup4" runat="server" Width="100%" AutoGenerateColumns="False" EnableViewState="true" OnRowCreated="GVFiles_RowCreated"
                                                        AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="INVESTIGATION_DOCUMENT_SETTING_ID,ENTITYCODE,MODULE,USERROLE,PROCEDURENAME,ACTIVE,HID" OnRowDataBound="GVFiles_RowDataBound">
                                                        <Columns>

                                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="30%">
                                                                <ItemTemplate>
                                                                    <asp:Label CssClass="form-label small" ID="lblDocumentTitle" runat="server" Text='<%# Eval("DOCUMENT_TITLE") %>' />
                                                                    <asp:Label CssClass="form-label small" ID="lblDocumentMandatory" runat="server" Text="" ForeColor="Red" Font-Bold="true" />
                                                                    <br />
                                                                    <asp:Label CssClass="form-label small" ID="lblDocumentDescription" runat="server" Text='<%# Eval("DOCUMENT_DESCRIPTION") %>' />
                                                                    <asp:HiddenField ID="hidDocumentMandatory" runat="server" Value='<%# Eval("MANDATORY") %>' />
                                                                    <asp:HiddenField ID="hidFileSize" runat="server" Value='<%# Eval("SIZE_IN_BYTES") %>' />
                                                                    <asp:HiddenField ID="hidFileType" runat="server" Value='<%# Eval("FILETYPE") %>' />
                                                                    <asp:HiddenField ID="hidRowOrder" runat="server" Value='<%# Eval("ROWORDER") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Available" ItemStyle-Width="10%">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="checkAvailable" runat="server" ToolTip='<%# Eval("AVAILABLE") %>'></asp:CheckBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Document" ItemStyle-Width="15%">
                                                                <ItemTemplate>
                                                                    <asp:FileUpload ID="fbDocument1" runat="server"></asp:FileUpload>
                                                                    <asp:LinkButton CssClass="btn-link small" ID="lblDocument1" runat="server" MaxLength="100" Text='<%# Eval("DOCUMENT1") %>' OnClick="LbDocumentDownload_Click" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%">
                                                                <ItemTemplate>
                                                                    <asp:TextBox CssClass="form-control small" ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>' Width="95%"></asp:TextBox>
                                                                    <asp:HiddenField ID="hidRemarksDesc" runat="server" Value="Remarks" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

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
                            <br />
                            <div class="row" id="TR_Q4_Uiic_PM" runat="server" visible="false">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 4 - UIIC Project Manager</a></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">Status<sup>*</sup>
                                            <asp:DropDownList ID="Q4_Uiic_PM_ddlStatus" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-9 form-label small">Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q4_Uiic_PM_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row" id="TR_Q4_DCMO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 4 - DCMO</a></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">Patient visited for follow-up<sup>*</sup>
                                            <asp:DropDownList ID="Q4_DCMO_ddlStatus" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-9 form-label small">Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q4_DCMO_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row" id="TR_Q4_MO" runat="server">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="card-header"><a>Followup - 4 - MO</a></div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-3 form-label small">Status<sup>*</sup>
                                            <asp:DropDownList ID="Q4_MO_ddlStatus" runat="server" CssClass="form-select small" />
                                        </div>
                                        <div class="col-sm-3 form-label small">Approved Amount<sup>*</sup>
                                            <asp:TextBox CssClass="form-control small" ID="Q4_MO_txtApprovedAmount" runat="server" Text="" MaxLength="20"></asp:TextBox>
                                        </div>
                                        <div class="col-sm-3 form-label small">Payment Released Date<sup>*</sup>
                                            <div class="input-group-row">
                                            <input  class="form-control small" id="Q4_MO_txtPaymentReleasedDate" runat="server" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
                                            <a id="Q4_MO_anchor2x" onclick="cal1x.select(document.getElementById('<%=Q4_MO_txtPaymentReleasedDate.ClientID%>'),'Q4_MO_anchor2x','dd/MM/yyyy'); return false;">
                                                <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                                </div>
                                        </div>
                                        <div class="col-sm-3  form-label small">Remarks
                                            <asp:TextBox CssClass="form-control small" ID="Q4_MO_txtRemarks" runat="server" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12" align="center">
                                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary btn-sm"  OnClick="BtnSaveYes_Click" OnClientClick="return Validation();" />
                                    &nbsp;<asp:Button runat="server" ID="BtnUnlock" Text="Unlock" CssClass="btn btn-primary btn-sm" Visible="false" OnClick="BtnUnlock_Click" />
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </div>

        <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Label CssClass="form-label small" ID="lblMessage" runat="server"></asp:Label>
                <br />
                <br />
                <asp:HiddenField ID="hidRefno" runat="server" />
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>

    </body>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="CPF" runat="Server">
    <div class="container-fluid">
        <br />
        <br />
        <br />
        &nbsp;&nbsp;
    </div>
</asp:Content>
