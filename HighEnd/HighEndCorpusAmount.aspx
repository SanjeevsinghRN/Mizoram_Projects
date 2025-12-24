<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HighEndCorpusAmount.aspx.cs" Inherits="HighEnd_HighEndCorpusAmount" EnableEventValidation="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>MSHCS : HighEnd Corpus</title>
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
             if (id == 'testdiv1' || id == 'Q1_MO_anchor2x')
                 document.getElementById('testdiv1').style.display = 'block';
             else
                 document.getElementById('testdiv1').style.display = 'none';
         });
     </script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
    <form id="form1" runat="server" autocomplete="off">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <asp:Panel ID="pnlPopup" runat="server" Style="display: none;">
            <div class="modal-fullscreen">
                <div class="d-flex justify-content-center align-items-center vh-100">
                    <div class="container-wrapper ">
                        <div class="body">
                            <span style="color: white;">Processing...</span>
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


        <div id="modalOverlay" class="modal-overlay"></div>
        <div style="width: 100%; text-align: center; visibility: hidden;">
            <img alt="" src="../imagesNew/activity.gif" id="hconlogo1" />
        </div>
        <div class="form-header" id="myHeader">
            <h6>Patient/Member Information</h6>
        </div>
        <div class="container-fluid" style="min-height: 400px;">
            <div id="accordion1">
                <div class="card">
                    <div id="TR_RefNo" runat="server" visible="false">
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:HyperLink ID="HyperLinkHOME" runat="server" CssClass="btn btn-primary btn-sm" Text="HOME" NavigateUrl="~/HighEnd/HighEndCorpusAmountInbox.aspx"></asp:HyperLink>
                                <asp:Label ID="lbl_HyperLinkRefNo" runat="server">Ref ID:</asp:Label>
                                <asp:HyperLink ID="HyperLinkRefNo" runat="server" CssClass="btn-link small" Target="_blank"></asp:HyperLink>
                                <asp:Label ID="LblLockedBy" runat="server" CssClass="form-label small" ForeColor="red"></asp:Label>
                                <asp:HiddenField ID="hidCreatedDate" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidtpacode" runat="server"></asp:HiddenField>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-12">
                                <asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="gridView" OnRowDataBound="HistoryGridView_RowDataBound"
                                    AutoGenerateColumns="False">
                                    <Columns>
                                        <asp:HyperLinkField DataTextField="HISTORYID" HeaderText="History Id" />
                                        <asp:BoundField DataField="CORPUS_AMOUNT_MO" HeaderText="CORPUS AMOUNT" />
                                        <asp:BoundField DataField="CORPUS_RELEASED_DATE_MO" HeaderText="CORPUS RELEASED DATE" />
                                        <asp:BoundField DataField="CORPUS_STATUS_MO" HeaderText="CORPUS STATUS" />
                                        <asp:BoundField DataField="CORPUS_MO_DATE" HeaderText="MO Date" />
                                    </Columns>
                                    <HeaderStyle CssClass="form-label-smallgrid small" />
                                    <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1">Patient Information</a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label ID="Label2" runat="server" CssClass="form-label small">Patient Name</asp:Label>
                                    <asp:Label ID="TextBox1" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="LblTPAIdH" runat="server" CssClass="form-label small">URN Number</asp:Label>
                                    <asp:Label ID="TextBox2" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="LblcardHolder1" runat="server" CssClass="form-label small">Family Head Name</asp:Label>
                                    <asp:Label ID="TextBox3" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="lblcardno" runat="server" CssClass="form-label small">Family Card No./ Policy No.</asp:Label>
                                    <asp:Label ID="TextBox4" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label ID="Label3" runat="server" CssClass="form-label small">Enrolled Type</asp:Label>
                                    <asp:Label ID="lblEnrolmentTypeDesc" runat="server" CssClass="form-label-value small"></asp:Label>
                                    <asp:HiddenField ID="hidEnrolmentType" runat="server" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="lblAadharText" runat="server" CssClass="form-label small" Visible="false"></asp:Label>
                                    <asp:Label ID="LblAadharCardNo" runat="server" CssClass="form-label-value small" Visible="false"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="Label4" runat="server" CssClass="form-label small">Aadhaar Seeding</asp:Label>
                                    <asp:Label ID="lblAadhaarSeeding" runat="server" CssClass="form-label-value small"></asp:Label>
                                    <asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="Label5" runat="server" CssClass="form-label small">Payer Zone</asp:Label>
                                    <asp:Label ID="LblPayerZone" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label ID="Label6" runat="server" CssClass="form-label small">Patient IP No.</asp:Label>
                                    <asp:Label ID="TextBox5" runat="server" CssClass="form-label small"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="Label7" runat="server" CssClass="form-label small">Hospital</asp:Label>
                                    <asp:Label ID="LblHospital" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="Label8" runat="server" CssClass="form-label small">Admission Date and Time</asp:Label>
                                    <asp:Label ID="lbladmittime" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="Label9" runat="server" CssClass="form-label small">Discharge Date and Time</asp:Label>
                                    <asp:Label ID="Label1" runat="server" CssClass="form-label small-value"></asp:Label>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:Label ID="Label10" runat="server" CssClass="form-label small">Discharge Type</asp:Label>
                                    <asp:Label ID="LblDischargeType" runat="server" CssClass="form-label-value small"></asp:Label>
                                </div>
                                <div class="col-sm-3">
                                    <asp:Label ID="Label11" runat="server" CssClass="form-label small">Surgery Date and Time</asp:Label>
                                    <asp:Label ID="lblSurgeryDate" runat="server" CssClass="form-label-value small"></asp:Label>
                                    <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff;margin-top:-50px;"></div>
                                </div>
                                <div class="col-sm-6">
                                    <asp:Label ID="Label12" runat="server" CssClass="form-label small">Package Code : Description : Rate</asp:Label>
                                    <div class="input-group-row">
                                        <asp:Label ID="lblPackage1_Name" runat="server" CssClass="form-label-value small" Width="80%"></asp:Label>
                                        :<asp:Label ID="lblPackage1_Rate" runat="server" CssClass="form-label-value small" Width="10%"></asp:Label>
                                        <%--<asp:Label ID="lblPackage1_Cycle" runat="server"></asp:Label>--%>
                                        <%--<asp:HiddenField ID="hidFollowup1Duration" runat="server" />
                                <asp:HiddenField ID="hidFollowup2Duration" runat="server" />
                                <asp:HiddenField ID="hidFollowup3Duration" runat="server" />
                                <asp:HiddenField ID="hidFollowup4Duration" runat="server" />--%>
                                :<asp:Label ID="hiCommitteePackageRate" runat="server" CssClass="form-label-value small" Width="10%"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div id="TR_Q1_MO" runat="server">
                                <div class="row">
                                    <div class="col-sm-12 card-header">
                                        <a>MO</a>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <asp:Label ID="Label13" runat="server" CssClass="form-label small">Corpus Amount Released Status<sup style="color:Red;">*</sup></asp:Label>
                                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select small" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                            <asp:ListItem Value="">Please Select</asp:ListItem>
                                            <asp:ListItem Value="YES"></asp:ListItem>
                                            <asp:ListItem Value="NO"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-sm-3">
                                        <asp:Label ID="Label14" runat="server" CssClass="form-label small">Corpus Amount<sup style="color:Red;">*</sup></asp:Label>
                                        <asp:TextBox ID="Q1_MO_txtApprovedAmount" runat="server" CssClass="form-control small" Text="" MaxLength="20"></asp:TextBox>
                                    </div>
                                    <div id="paymentreleasedatelbl" runat="server" class="col-sm-3">
                                        <asp:Label ID="Label15" runat="server" CssClass="form-label small">Corpus Amount Released Date<sup style="color:Red;">*</sup></asp:Label>
                                        <div class="input-group-row">
                                            <span id="paymentreleasedatetxt" runat="server">
                                                <input id="Q1_MO_txtPaymentReleasedDate" runat="server" class="form-control small" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
                                            </span>
                                            <a id="Q1_MO_anchor2x" onclick="cal1x.select(document.getElementById('<%=Q1_MO_txtPaymentReleasedDate.ClientID%>'),'Q1_MO_anchor2x','dd/MM/yyyy'); return false;">
                                                <img alt="Calendar" src="../images/calendar.jpg" /></a>
                                        </div>
                                    </div>
                                    <div class="col-sm-3"></div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:Label ID="Label16" runat="server" CssClass="form-label small">Remarks</asp:Label>
                                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control small" MaxLength="500" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12 text-center">
                                    <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary btn-sm" Width="120px" OnClick="BtnSaveYes_Click" OnClientClick="return Validation();" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3"></div>
                                <div class="col-sm-3"></div>
                                <div class="col-sm-3"></div>
                                <div class="col-sm-3"></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <%--<tr id="TR_Q1_DMO" runat="server">
                <td colspan="4">
                    <table width="100%" class="contents">
                        <tr>
                            <td colspan="4">
                                <div class="headerContent">Followup - 1 - DMO</div>
                                <asp:HiddenField ID="hidQ1_dmoStatus" runat="server" />
                                <asp:HiddenField ID="hidQ1_pmStatus" runat="server" />
                                <asp:HiddenField ID="hidQ1_dcmoStatus" runat="server" />
                                <asp:HiddenField ID="hidQ1_moStatus" runat="server" />
                                <asp:HiddenField ID="hidQ1" runat="server" />
                            </td>
                        </tr>

                        <tr>
                            <td class="contentField">Patient Visit Date<sup style="color:Red;">*</sup></td>
                            <td>
                                <input id="Q1_txtVisitDate" runat="server" style="width: 100px" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
                                <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=Q1_txtVisitDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;">
                                    <img alt="Calendar" src="../images/calendar.jpg" /></a>                                
                                <asp:DropDownList ID="Q1_ddlhour" runat="server" CssClass="content">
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
                                </asp:DropDownList><asp:TextBox ID="Q1_TxtMin" MaxLength="2" Text="0" runat="server" onkeypress="return isNumberKey(event)" CssClass="content"></asp:TextBox><asp:DropDownList ID="Q1_ddlampm" runat="server" CssClass="content">
                                    <asp:ListItem>AM</asp:ListItem>
                                    <asp:ListItem>PM</asp:ListItem>
                                </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NUD1" runat="server" Step="1" TargetControlID="Q1_TxtMin" Minimum="0" Maximum="59" Width="39" Tag="1" />

                            </td>
                            <td class="contentField">Requested Amount<sup style="color:Red;">*</sup></td>
                            <td>
                                <asp:TextBox ID="Q1_txtRequestedAmount" runat="server" Text="" MaxLength="20" Enabled="true"></asp:TextBox></td>
                        </tr>

                        <tr>
                            <td class="contentField">Discharge Type<sup style="color:Red;">*</sup></td>
                            <td>
                                <asp:DropDownList ID="Q1_ddlDischargetype" runat="server" /></td>
                            <td></td>
                            <td></td>
                        </tr>

                        <tr class="gridheader">
                            <td colspan="4">Remarks</td>
                        </tr>

                        <tr>
                            <td colspan="4">
                                <asp:TextBox ID="Q1_txtRemarks" runat="server" Width="98%" MaxLength="500" TextMode="MultiLine"></asp:TextBox></td>
                        </tr>


                        <tr id="tr_fileupload_old1" runat="server" visible="false">
                            <td colspan="4">
                                <table width="100%">
                                    <tr>
                                        <td colspan="2" class="gridheader" style="width: 50%">Upload Files/Reports/ID/Scanned details &nbsp;<asp:Label ID="Q1_lblupl_1" runat="server"></asp:Label></td>
                                        <td colspan="2" class="gridheader" style="width: 50%">Remarks</td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">1.
                                            <asp:FileUpload ID="Q1_fupUploadFiles1" runat="server" /><asp:LinkButton ID="Q1_LBFile1" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                        <td colspan="2">
                                            <asp:TextBox ID="Q1_txtUploadFilesRemarks1" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">2.
                                            <asp:FileUpload ID="Q1_fupUploadFiles2" runat="server" /><asp:LinkButton ID="Q1_LBFile2" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                        <td colspan="2">
                                            <asp:TextBox ID="Q1_txtUploadFilesRemarks2" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">3.
                                            <asp:FileUpload ID="Q1_fupUploadFiles3" runat="server" /><asp:LinkButton ID="Q1_LBFile3" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                        <td colspan="2">
                                            <asp:TextBox ID="Q1_txtUploadFilesRemarks3" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">4.Others
                                            <asp:FileUpload ID="Q1_fupUploadFiles4" runat="server" /><asp:LinkButton ID="Q1_LBFile4" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                        <td colspan="2">
                                            <asp:TextBox ID="Q1_txtUploadFilesRemarks4" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">5.Others
                                            <asp:FileUpload ID="Q1_fupUploadFiles5" runat="server" /><asp:LinkButton ID="Q1_LBFile5" runat="server" OnClick="LbDocumentDownload_Click"></asp:LinkButton></td>
                                        <td colspan="2">
                                            <asp:TextBox ID="Q1_txtUploadFilesRemarks5" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
                                    </tr>

                                    <tr class="gridheader" style="display: none">
                                        <td colspan="2">Video Files (<asp:Label ID="Q1_lblvidupl_1" runat="server"></asp:Label>)</td>
                                        <td colspan="2">Remarks</td>
                                    </tr>

                                    <tr id="tr1" runat="server" visible="false">
                                        <td colspan="2">1.
                                            <asp:FileUpload ID="Q1_FileVideo1" runat="server" /><asp:LinkButton ID="Q1_lblFileVideo1" runat="server" Visible="false"></asp:LinkButton></td>
                                        <td colspan="2">
                                            <input id="Q1_txtVideoRemarks1" runat="server" type="text" maxlength="150" style="width: 98%" /></td>
                                    </tr>
                                    <tr id="tr2" runat="server">
                                        <td colspan="2">2.
                                            <asp:FileUpload ID="Q1_FileVideo2" runat="server" /><asp:LinkButton ID="Q1_lblFileVideo2" runat="server" Visible="false"></asp:LinkButton></td>
                                        <td colspan="2">
                                            <input id="Q1_txtVideoRemarks2" runat="server" type="text" maxlength="150" style="width: 98%" /></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                        <tr id="tr_fileupload_new1" runat="server" visible="false">
                            <td colspan="4">
                                <table width="100%">
                                    <tr>
                                        <td id="td_grid_file_header1" class="gridheader" runat="server" visible="false">Eligibility Documents</td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:GridView CssClass="content" ID="GVFollowup1" runat="server" Width="100%" AutoGenerateColumns="False" EnableViewState="true" OnRowCreated="GVFiles_RowCreated"
                                                AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="INVESTIGATION_DOCUMENT_SETTING_ID,ENTITYCODE,MODULE,USERROLE,PROCEDURENAME,ACTIVE,HID" OnRowDataBound="GVFiles_RowDataBound">
                                                <Columns>

                                                    <asp:TemplateField HeaderText="Document" ItemStyle-Width="30%">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDocumentTitle" runat="server" Text='<%# Eval("DOCUMENT_TITLE") %>' />
                                                            <asp:Label ID="lblDocumentMandatory" runat="server" Text="" ForeColor="Red" Font-Bold="true" />
                                                            <br />
                                                            <asp:Label ID="lblDocumentDescription" runat="server" Text='<%# Eval("DOCUMENT_DESCRIPTION") %>' />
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
                                                            <asp:LinkButton ID="lblDocument1" runat="server" Width="98%" MaxLength="100" CssClass="bluecontentbold" Text='<%# Eval("DOCUMENT1") %>' OnClick="LbDocumentDownload_Click" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Remarks" ItemStyle-Width="15%">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtRemarks" runat="server" Text='<%# Eval("REMARKS") %>' Width="95%"></asp:TextBox>
                                                            <asp:HiddenField ID="hidRemarksDesc" runat="server" Value="Remarks" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                </Columns>
                                                <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                                <AlternatingRowStyle BackColor="GhostWhite" />
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                    </table>
                </td>
            </tr>--%>
        <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
                <br />
                <br />
                <asp:HiddenField ID="hidRefno" runat="server" />
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnSubmit" />
            </Triggers>
        </asp:UpdatePanel>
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


    </form>
</body>
</html>
