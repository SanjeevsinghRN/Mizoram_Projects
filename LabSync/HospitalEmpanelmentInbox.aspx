<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="HospitalEmpanelmentInbox.aspx.cs" Inherits="LabSync_HospitalEmpanelmentInbox" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Entity Empanellment Management </title>
    <link rel="stylesheet" href="../Js/jquery-ui.css" />
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-1.12.4.js"></script>
    <script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
    <script type="text/javascript" language="javascript" src="../CalendarPopup.js"></script>
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');

            pnlPopup.style.display = '';

            var x = 400;
            var y = 150;
            //Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }

        function onUpdated() {

            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');

            pnlPopup.style.display = 'none';
        }
        function Validatesearch() {

            if (document.getElementById('<%=Textsearch.ClientID %>').value.length < 3) {
                alert("Please Enter Search Text");
                document.getElementById('<%=Textsearch.ClientID %>').focus();
                return false;
            }

            if (document.getElementById('<%=Textsearch.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=Textsearch.ClientID%>").value, "Search Text")) {
                    return false;
                }
            }

        }

        function Decrement() {
            CounterStart--;
            if (CounterStart <= 0) { onUpdated(); }
            else { setTimeout('Decrement()', 100); }
        }
        function HIDENBTN(type) {
            if (type == 'btnexcel') {
                document.getElementById("<%=BtnExcel.ClientID%>").style.visibility = 'hidden';
                setTimeout("document.getElementById('<%=BtnExcel.ClientID%>').style.visibility='visible'", 10000)
            }
            if (type == 'btnexcel0') {
                document.getElementById("<%=BtnExpanded.ClientID%>").style.visibility = 'hidden';
                setTimeout("document.getElementById('<%=BtnExpanded.ClientID%>').style.visibility='visible'", 10000)
            }
            if (type == 'btnexcelMIS') {
                document.getElementById("<%=BtnACCCERTIFÌCATIONS.ClientID%>").style.visibility = 'hidden';
                setTimeout("document.getElementById('<%=BtnACCCERTIFÌCATIONS.ClientID%>').style.visibility='visible'", 10000)
            }
            if (type == 'btnexcelMIS1') {
                document.getElementById("<%=BtnFUNCTIONARIES.ClientID%>").style.visibility = 'hidden';
                setTimeout("document.getElementById('<%=BtnFUNCTIONARIES.ClientID%>').style.visibility='visible'", 10000)
            }
            if (type == 'btnexcelMIS2') {
                document.getElementById("<%=BtnSPECWISEINFDETAILS.ClientID%>").style.visibility = 'hidden';
                setTimeout("document.getElementById('<%=BtnSPECWISEINFDETAILS.ClientID%>').style.visibility='visible'", 10000)
            }
            if (type == 'btnexcelMIS3') {
                document.getElementById("<%=BtnCATEGWISEBEDINFRAST.ClientID%>").style.visibility = 'hidden';
                setTimeout("document.getElementById('<%=BtnCATEGWISEBEDINFRAST.ClientID%>').style.visibility='visible'", 10000)
            }
            if (type == 'btnexcelMIS4') {
                document.getElementById("<%=BtnCRITICALFACILITIESDETAILS.ClientID%>").style.visibility = 'hidden';
                setTimeout("document.getElementById('<%=BtnCRITICALFACILITIESDETAILS.ClientID%>').style.visibility='visible'", 10000)
            }
            if (type == 'btnexcelMIS5') {
                document.getElementById("<%=BtnEQUIPMENTDETAILS.ClientID%>").style.visibility = 'hidden';
                setTimeout("document.getElementById('<%=BtnEQUIPMENTDETAILS.ClientID%>').style.visibility='visible'", 10000)
            }
            if (type == 'btnexcelMIS6') {
                document.getElementById("<%=BtnEMPANELSTAFFDETAILS.ClientID%>").style.visibility = 'hidden';
                setTimeout("document.getElementById('<%=BtnEMPANELSTAFFDETAILS.ClientID%>').style.visibility='visible'", 10000)
            }
            if (type == 'btnexcelMIS7') {
                document.getElementById("<%=BtnEMPANELSPECIALISTSDETAIL.ClientID%>").style.visibility = 'hidden';
                setTimeout("document.getElementById('<%=BtnEMPANELSPECIALISTSDETAIL.ClientID%>').style.visibility='visible'", 10000)
            }
        }
        function ShowPopup() {
            $find('MPE2').show();
            return false;
        }
        function clospopup() {
            $find('MPE2').hide();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body>
        <%--<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>--%>
        <script type="text/javascript">
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(InIEvent);
        </script>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="true">
            <ContentTemplate>
                <div id="divmessage" runat="server" style="width: 100%">
                    <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                    <asp:Label ID="Lblmsg" runat="server" CssClass="form-label small"></asp:Label>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="Btnsearch" />
                <asp:AsyncPostBackTrigger ControlID="BtnUnProcessed" />
                <asp:AsyncPostBackTrigger ControlID="BtnProcessed" />
                <asp:AsyncPostBackTrigger ControlID="BtnAll" />
                <asp:AsyncPostBackTrigger ControlID="BtnDraft" />
                <asp:AsyncPostBackTrigger ControlID="GridEntity" />
            </Triggers>
        </asp:UpdatePanel>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender2" runat="server" TargetControlID="UpdatePanel1">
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
        <div id="modalOverlay" class="modal-overlay"></div>


        <div class="form-header" id="myHeader">
            <h6>Provider Empanelment Management</h6>
        </div>
        <div class="container-fluid">
            <div id="accordion1">
                <div id="Div_PANDetails" class="card">
                    <div class="card-header">
                        <a data-bs-toggle="collapse" href="#collapse1"></a>
                    </div>
                    <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-3">
                                    <label for="DdlDistrict" class="form-label small">District</label>
                                    <asp:DropDownList ID="DdlDistrict" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="DdlSpeciality" class="form-label small">Speciality</label>
                                    <asp:DropDownList ID="DdlSpeciality" runat="server" CssClass="form-select small"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <label for="Textsearch" class="form-label small">Reference Number</label>
                                    <asp:TextBox ID="Textsearch" runat="server" MaxLength="50" CssClass="form-control small"></asp:TextBox>
                                </div>
                                <div class="col-sm-3" style="align-content: end;">
                                    <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClick="Btnsearch_Click" OnClientClick="return Validatesearch();" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-3">
                                    <asp:DropDownList ID="DdlCity" runat="server" CssClass="form-select small" Visible="false"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3">
                                    <asp:DropDownList ID="DdlHospType" runat="server" CssClass="form-select small" Visible="false"></asp:DropDownList>
                                </div>
                                <div class="col-sm-3"></div>
                                <div class="col-sm-3"></div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12 text-center">
                                    <asp:Button ID="BtnDraft" runat="server" Text="Drafts " CssClass="btn btn-success btn-sm" OnClick="BtnDraft_Click" />
                                    <asp:Button ID="BtnUnProcessed" runat="server" Text="UnProcessed" CssClass="btn btn-success btn-sm" OnClick="BtnUnProcessed_Click" />
                                    <asp:Button ID="BtnProcessed" runat="server" Text="Processed" CssClass="btn btn-success btn-sm" OnClick="BtnProcessed_Click" />
                                    <asp:Button ID="BtnAll" runat="server" Text="All Transactions" CssClass="btn btn-success btn-sm" OnClick="BtnAll_Click" />
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12 text-center">
                                    <asp:Button ID="BtnExcel" runat="server" CssClass="btn btn-success btn-sm" Text="EXCEL MIS" OnClientClick="HIDENBTN('btnexcel');" OnClick="BtnExcel_Click"></asp:Button>
                                    <asp:Button ID="BtnExpanded" runat="server" CssClass="btn btn-success btn-sm" Text="Expanded MIS" OnClientClick="HIDENBTN('btnexcel0');" OnClick="BtnExpanded_Click"></asp:Button>
                                    <asp:Button ID="BtnACCCERTIFÌCATIONS" runat="server" CssClass="btn btn-success btn-sm" Text="Certifìcation MIS" OnClientClick="HIDENBTN('btnexcelMIS');" OnClick="BtnACCCERTIFÌCATIONS_Click"></asp:Button>
                                    <asp:Button ID="BtnFUNCTIONARIES" runat="server" CssClass="btn btn-success btn-sm" Text="Functionary MIS" OnClientClick="HIDENBTN('btnexcelMIS1');" OnClick="BtnFUNCTIONARIES_Click"></asp:Button>
                                    <asp:Button ID="BtnSPECWISEINFDETAILS" runat="server" CssClass="btn btn-success btn-sm" Text="Speciality MIS" OnClientClick="HIDENBTN('btnexcelMIS2');" OnClick="BtnSPECWISEINFDETAILS_Click"></asp:Button>
                                    <asp:Button ID="BtnCATEGWISEBEDINFRAST" runat="server" CssClass="btn btn-success btn-sm" Text="Category Infra. MIS" OnClientClick="HIDENBTN('btnexcelMIS3');" OnClick="BtnCATEGWISEBEDINFRAST_Click"></asp:Button>
                                    <asp:Button ID="BtnCRITICALFACILITIESDETAILS" runat="server" CssClass="btn btn-success btn-sm" Text="Critical/Diagnostic MIS" OnClientClick="HIDENBTN('btnexcelMIS4');" OnClick="BtnCRITICALFACILITIESDETAILS_Click"></asp:Button>
                                    <asp:Button ID="BtnEQUIPMENTDETAILS" runat="server" CssClass="btn btn-success btn-sm" Text="Equipment MIS" OnClientClick="HIDENBTN('btnexcelMIS5');" OnClick="BtnEQUIPMENTDETAILS_Click"></asp:Button>
                                    <asp:Button ID="BtnEMPANELSTAFFDETAILS" runat="server" CssClass="btn btn-success btn-sm" Text="Staff MIS" OnClientClick="HIDENBTN('btnexcelMIS6');" OnClick="BtnEMPANELSTAFFDETAILS_Click"></asp:Button>
                                    <asp:Button ID="BtnEMPANELSPECIALISTSDETAIL" runat="server" CssClass="btn btn-success btn-sm" Text="Specialist MIS" OnClientClick="HIDENBTN('btnexcelMIS7');" OnClick="BtnEMPANELSPECIALISTSDETAIL_Click"></asp:Button>
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="true">
                                    <ContentTemplate>
                                        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                        <asp:GridView CssClass="gridView-small" ID="GridEntity" runat="server"
                                            AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left"
                                            CaptionAlign="Left" AllowPaging="true" PageSize="10" RowStyle-HorizontalAlign="Left" OnPageIndexChanging="GridEntity_PageIndexChanging" OnRowDataBound="GridEntity_RowDataBound" OnRowCommand="GridEntity_OnRowCommand" OnSorting="GridEntity_Sorting" DataKeyNames="refno,PROVIDER_STATUS,HID,IS_ACTIVE">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Lock">
                                                    <ItemTemplate>
                                                        <asp:ImageButton runat="server" ID="ImgLock" />
                                                        <asp:HyperLink NavigateUrl="" ID="HlinkBlock" runat="server" ForeColor="red" Visible="false" Target="_blank"></asp:HyperLink>
                                                        <asp:Button ID="lnkUnLock" Text="UnLock" runat="server" Visible="false" CommandName="UnLock" CssClass="btn btn-success btn-sm" Width="55px"></asp:Button>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno" DataNavigateUrlFormatString="HospitalEmpanelmentHistory.aspx?refno={0}" SortExpression="refno" />
                                                <asp:BoundField DataField="PROVIDER_ENTITY_NAME" HeaderText="Entity Name" SortExpression="PROVIDER_ENTITY_NAME" />
                                                <asp:BoundField DataField="PAYER_CODE" HeaderText="Entity Code" SortExpression="PAYER_CODE" Visible="false" />
                                                <asp:BoundField DataField="PROVIDER_TYPE" HeaderText="Entity Type" SortExpression="PROVIDER_TYPE" />
                                                <asp:BoundField DataField="PROVIDER_OWNERSHIP" HeaderText="Provider Type" SortExpression="PROVIDER_OWNERSHIP" />
                                                <asp:TemplateField HeaderText="Specialities">
                                                    <ItemTemplate>
                                                        <asp:LinkButton runat="server" ID="lnkSpecialities" Text="Specialities" CommandArgument='<%# Eval("refno") %>' CommandName="Speciality" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="Location/City" DataField="CITY" SortExpression="CITY" />
                                                <asp:BoundField HeaderText="District" DataField="District" SortExpression="District" />
                                                <asp:BoundField HeaderText="Applicant" DataField="APPLICANT_NAME" SortExpression="APPLICANT_NAME" />
                                                <asp:BoundField HeaderText="Applicant Mobile" DataField="APPLICANT_MOBILE_NO" SortExpression="APPLICANT_MOBILE_NO" />
                                                <asp:BoundField HeaderText="Applicant Email" DataField="APPLICANT_EMAIL_ID" SortExpression="APPLICANT_EMAIL_ID" />
                                                <asp:BoundField HeaderText="CEO/MD Name" DataField="MD_NAME" SortExpression="MD_NAME" />
                                                <asp:BoundField HeaderText="CEO/MD Mobile" DataField="MD_MOBILE" SortExpression="MD_MOBILE" />
                                                <asp:BoundField HeaderText="Validation Status" DataField="VALIDATOR_STATUS" SortExpression="VALIDATOR_STATUS" />
                                                <asp:BoundField HeaderText="Authorization Status" DataField="APPROVE_STATUS" SortExpression="APPROVE_STATUS" />
                                                <asp:BoundField HeaderText="Current Status" DataField="CURRENT_STATUS" SortExpression="CURRENT_STATUS" />
                                                <asp:ButtonField CommandName="CreateEntity" Text="Create" HeaderText="Create Entity" ButtonType="Link" Visible="false" />
                                                <asp:ButtonField CommandName="AffiliationEntity" Text="Affiliate" HeaderText="Entity Affiliation" ButtonType="Link" Visible="false" />
                                                <asp:BoundField HeaderText="Submit Date" DataField="PROVIDER_SUBMIT_TIME" SortExpression="PROVIDER_SUBMIT_TIME" />
                                                <asp:BoundField HeaderText="Last Modified Date" DataField="LASTMODIFIEDDATE1" SortExpression="LASTMODIFIEDDATE1" />
                                                <asp:TemplateField Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblentity" runat="server" Text='<%# Eval("PROVIDER_TYPE") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <HeaderStyle CssClass="form-label-smallgrid small" />
                                            <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                        </asp:GridView>
                                        <asp:Panel ID="divPopUp" runat="server" Style="display: none;" CssClass="card">
                                            <div class="modal-fullscreen">
                                                <div class="d-flex justify-content-center align-items-center vh-100">
                                                    <div class="container-wrapper ">
                                                        <div class="card card-body">
                                                            <asp:Panel runat="Server" ID="panelDragHandle">
                                                                <asp:Label runat="server" ID="lblText" CssClass="form-label small" Text="Specialities For the RefNo : "></asp:Label>
                                                                <asp:Label ID="lblrefno" runat="server" CssClass="form-label small"></asp:Label>
                                                            </asp:Panel>
                                                            <asp:GridView ID="GvSpec" runat="server" CssClass="gridView" AutoGenerateColumns="false" HorizontalAlign="Left" CaptionAlign="Left" RowStyle-HorizontalAlign="Left" ShowHeader="false" Width="100%">
                                                                <Columns>
                                                                    <asp:BoundField DataField="SPECIALITY" HeaderStyle-Width="30%" />
                                                                </Columns>
                                                            </asp:GridView>
                                                            <asp:Label ID="LblrefSpl" runat="server" CssClass="form-label small"></asp:Label><br />
                                                            <input type="button" class="btn btn-primary btn-sm" style="width: 120px;" value="Close" onclick='clospopup();' />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                        <asp:Button runat="server" ID="btnShowModalPopup" Style="display: none" />
                                        <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" X="200" Y="100" TargetControlID="btnShowModalPopup" BehaviorID="MPE2" PopupControlID="divPopUp" BackgroundCssClass="popUpStyle" PopupDragHandleControlID="panelDragHandle" />
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="Btnsearch" />
                                        <asp:AsyncPostBackTrigger ControlID="BtnUnProcessed" />
                                        <asp:AsyncPostBackTrigger ControlID="BtnProcessed" />
                                        <asp:AsyncPostBackTrigger ControlID="BtnAll" />
                                        <asp:AsyncPostBackTrigger ControlID="BtnDraft" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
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
