<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true"
    CodeFile="OP_EditPreauth.aspx.cs" Inherits="OP_PPN_OP_EditPreauth" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>DC Edit Patient Demographic Information</title>
    <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css" rel="stylesheet" />
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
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
        }
    </script>

    <script language="javascript" type="text/javascript">
        function allownumbers(e) {
            var a = e.charCode;
            if (a == 0) { return; }
            return ((a >= 48 && a <= 57));
        }
        function clickButton(e, buttonid) {
            var evt = e ? e : window.event;
            var bt = document.getElementById(buttonid);

            if (bt) {
                if (evt.keyCode == 13) {
                    bt.click();
                    return false;

                }
            }
        }

        function validation() {

//    if(document.getElementById('<%=txtSearch.ClientID %>').value.length<3)
            //    {
            //        alert("Please Enter min 3 characters !!");
            //        return false;
            //    }
            var IsValid = true;
            if (document.getElementById('<%=txtSearch.ClientID %>').value.length < 3) {
                alert("Please Enter min 3 characters");
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtSearch.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtSearch.ClientID%>").value, "Search");
            }
            return IsValid;
        }

        function URN_validation() {
//if(document.getElementById('<%=txtUrnNo.ClientID %>').value.length<3)
//{
//alert("Please Enter URN (min 3 chr.) !!");
//document.getElementById('<%=txtUrnNo.ClientID %>').focus();
            //return false;
            //}
        }

        function FamilyCard_validation() {
//if(document.getElementById('<%=txtRationCardNo.ClientID %>').value.length<3)
//{
//alert("Please Enter Family Card No(min 3 chr.) !!");
//document.getElementById('<%=txtRationCardNo.ClientID %>').focus();
            //return false;
            //}
        }

        function FinalValidation() {
            var IsValid = true;
            if (document.getElementById('<%=txtSearch.ClientID %>').value.length < 3) {
                alert("Please Enter Ref No (min 3 char.) for Update");
                document.getElementById('<%=txtSearch.ClientID %>').focus();
                IsValid = false;
            }
            if (IsValid && document.getElementById('<%=txtSearch.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtSearch.ClientID%>").value, "Search");
            }
            // Karthick Aadhar Card No on 09/04/2015
            if (IsValid && document.getElementById('<%=txtUrnNo.ClientID %>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtUrnNo.ClientID%>").value, "URN");
            }
            if (IsValid && document.getElementById('<%=txtRationCardNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRationCardNo.ClientID%>").value, "Ration Card No./Family Card No");
            }
            if (IsValid && document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtAadharCardNo.ClientID%>").value, "Aadhar CardNo");
                if (IsValid && document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length != 12) {
                    alert("Please Enter 12 digit Aadhar CardNo");
                    document.getElementById("<%=txtAadharCardNo.ClientID%>").focus();
                    IsValid = false;
                }
            }
            if (!IsValid) {
                return false;
            }
//if(document.getElementById('<%=txtUrnNo.ClientID %>').value.length<3)
//{
//alert("Please Enter URN (min 3 chr.) !!");
//document.getElementById('<%=txtUrnNo.ClientID %>').focus();
//return false;
//}
//if(document.getElementById('<%=txtRationCardNo.ClientID %>').value.length<3)
//{
//alert("Please Enter Family Card No(min 3 chr.) !!");
//document.getElementById('<%=txtRationCardNo.ClientID %>').focus();
//return false;
//}
//if(document.getElementById('<%=ddlFamilyCardType.ClientID %>').value=="0")
//{
//alert("Please Select Card Type !!");
//document.getElementById('<%=ddlFamilyCardType.ClientID %>').focus();
//return false;
//}
//if(document.getElementById('<%=DDLtpaZone.ClientID %>').value=="0")
//{
//alert("Please Select Zone !!");
//document.getElementById('<%=DDLtpaZone.ClientID %>').focus();
//return false;
//}

//document.getElementById("<%=btnUpdate.ClientID%>").style.visibility='hidden';
//setTimeout("document.getElementById('<%=btnUpdate.ClientID%>').style.visibility='visible'",10000)

        }
    </script>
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
    <script type="text/javascript">
        function showEnrolmentPopup() {
            $find('MPsave_AadhaarSeeding').hide();

            var etype = document.getElementById('<%=hidEnrolmentType.ClientID %>').value;
            if (etype == "0" || etype == "6") {
                $find('MPsave').show();
                return false;
            }
            return true;
        }
        function Confirmation(btn_name) {
            var retvalue = true;
            var etype = document.getElementById('<%=hidEnrolmentType.ClientID %>').value;
            var aaSeeding = document.getElementById('<%=hidAadhaarSeeding.ClientID %>').value;

            if (btn_name == "confirm") {
                retvalue = FinalValidation();
                if (retvalue == false) {
                    return false;
                }
            }
            if (btn_name == "confirm" && (aaSeeding == "N")) {
                $find('MPsave_AadhaarSeeding').show();
                return false;
            }

            if (btn_name == "confirm" && (etype == "0" || etype == "6")) {
                $find('MPsave').show();
                return false;
            }
            return true;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body ondragstart="return false" draggable="false">
        <div class="form-header" id="myHeader">
            <h6>DC Edit Patient Demographic Information</h6>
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
                                <div class="col-sm-12 text-end">
                                    <asp:HyperLink ID="hlkAuditTrail" runat="server" Text="Audit Trail" CssClass="btn-link small" NavigateUrl="OP_PatientDemographicInfoEditTrail.aspx"></asp:HyperLink>
                                </div>
                            </div>
                            <div class="row" id="Tr_RefnoSearch" runat="server">
                                <div class="col-sm-3"><label for="txtSearch" class="form-label small">Search</label>
                                    <asp:TextBox ID="txtSearch" CssClass="form-control small" runat="server" ToolTip="Enter refno to Search"></asp:TextBox>
                                </div>
                                <div class="col-sm-3 mt-auto">
                                    <asp:Button ID="btnSearch" Text="Search" runat="server" OnClientClick="return validation();" CssClass="btn btn-primary btn-sm" OnClick="btnSearch_Click" EnableViewState="true" />
                                </div>
                            </div>
                            <br />
                            <div class="row">
                                <div class="col-sm-12">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label ID="lblMsg" runat="server" CssClass="form-label small"></asp:Label>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="btnSearch" />
                                            <asp:AsyncPostBackTrigger ControlID="btnUpdate" />
                                            <asp:AsyncPostBackTrigger ControlID="ImgUrnSearch" />
                                            <asp:AsyncPostBackTrigger ControlID="ImgCardSearch" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="container-fluid">
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="container" id="Tbl_Edit" runat="server" visible="false">
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">CMCHIS/NON CMCHIS<sup style="color: red;">*</sup></label>
                                <asp:DropDownList ID="ddlCmchisType" runat="server" CssClass="form-select small">
                                    <asp:ListItem Value="">Select</asp:ListItem>
                                    <asp:ListItem Value="CMCHIS">CMCHIS</asp:ListItem>
                                    <asp:ListItem Value="NON CMCHIS">NON CMCHIS</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">URN(New)</label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtUrnNo" runat="server" MaxLength="22" OnKeyPress="javascript:return allownumbers(event);" AutoPostBack="true" OnTextChanged="txtUrnNo_TextChanged" CssClass="form-control small"></asp:TextBox>
                                    <asp:ImageButton ID="ImgUrnSearch" runat="server" OnClick="ImgUrnSearch_Click" OnClientClick="return URN_validation();" ImageUrl="~/images/clicky-hover.gif" ImageAlign="Bottom" />
                                </div>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Ration Card No./Family Card No.(New)</label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtRationCardNo" runat="server" AutoPostBack="true" OnTextChanged="txtRationCardNo_TextChanged" CssClass="form-control small"></asp:TextBox>
                                    <asp:ImageButton ID="ImgCardSearch" runat="server" ImageUrl="~/images/clicky-hover.gif" OnClientClick="return  FamilyCard_validation();" OnClick="ImgCardSearch_Click" ImageAlign="Bottom" />
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">URN(Current)</label>
                                <asp:Label ID="lblCurrentUrn" runat="server" CssClass="form-label-value small" />
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Ration Card No./Family Card No.(Current)</label>
                                <asp:Label ID="lblCurrentCardNo" runat="server" CssClass="form-label-value small" />
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Enrolled Type</label>
                                <asp:Label ID="lblEnrolmentTypeDesc" runat="server" CssClass="form-label-value small" />
                                <asp:HiddenField ID="hidEnrolmentType" runat="server" />
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Aadhar Card No ( <font color="red">Optional </font>)</label>
                                <asp:TextBox ID="txtAadharCardNo" runat="server" MaxLength="12" OnKeyPress="javascript:return allownumbers(event);" TextMode="Password" ReadOnly onfocus="this.removeAttribute('readonly');" CssClass="form-control small"></></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Aadhaar Seeding</label>
                                <asp:Label ID="lblAadhaarSeeding" runat="server" CssClass="form-label-value small" />
                                <asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">PMJAY Flag</label>
                                <asp:Label ID="lblPmjayFlag" runat="server" CssClass="form-label-value small" />
                                <input id="hidPmjayFlag" type="hidden" runat="server" value="0" />
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Card Type</label>
                                <asp:DropDownList ID="ddlFamilyCardType" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Gender</label>
                                <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select small">
                                    <asp:ListItem Value="M">Male</asp:ListItem>
                                    <asp:ListItem Value="F">Female</asp:ListItem>
                                    <asp:ListItem Value="T">Transgender</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Payer Zone</label>
                                <asp:DropDownList ID="DDLtpaZone" runat="server" CssClass="form-select small"></asp:DropDownList>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Patient Name</label>
                                <asp:Label ID="lblPatientName" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">TPA/Payer</label>
                                <asp:Label ID="lblPayer" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Family Type</label>
                                <asp:Label ID="lblFamilyType" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Family Head Name</label>
                                <asp:Label ID="lblFamilyHeadName" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Relationship with Family Head</label>
                                <asp:Label ID="lblRelFamilyHead" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Member Caste/Category</label>
                                <asp:Label ID="lblMemberCast" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Date of Birth</label>
                                <asp:Label ID="lblDOB" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Age</label>
                                <asp:Label ID="lblAge" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Marital Status</label>
                                <asp:Label ID="lblMaritalStatus" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">If Patient Has Child</label>
                                <asp:Label ID="lblIfPatientHasChild" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Patient District</label>
                                <asp:Label ID="lblDistrict" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Patient City/Taluk</label>
                                <asp:Label ID="lblTaluk" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Patient Village</label>
                                <asp:Label ID="lblVillage" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Postal Code</label>
                                <asp:Label ID="lblPostalCode" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Patient State</label>
                                <asp:Label ID="lblState" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Country</label>
                                <asp:Label ID="lblCountry" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Address</label>
                                <asp:Label ID="lblAddress" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">Mobile No.</label>
                                <asp:Label ID="lblMobno" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                            <div class="col-sm-3">
                                <label for="" class="form-label small">E-Mail</label>
                                <asp:Label ID="lblEmail" runat="server" CssClass="form-label-value small"></asp:Label>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-sm-12 text-center">
                                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-primary btn-sm" OnClientClick="return Confirmation('confirm');" OnClick="BtnSaveYes_Click" />
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnSearch" />
                    <asp:AsyncPostBackTrigger ControlID="ImgUrnSearch" />
                    <asp:AsyncPostBackTrigger ControlID="ImgCardSearch" />
                </Triggers>
            </asp:UpdatePanel>
        </div>

        <div class="container-fluid">
            <asp:Panel ID="pnlEnrolment" runat="server" Style="display: none; width: 300px;" CssClass="modalPopup">
                <div class="headerContent1">
                    Enrolment Type
                </div>
                <br />
                <span class="contentField">Enrolment Type is not available. Do you want to proceed?</span>
                <div style="text-align: center;">
                    <asp:Button Text="Yes" runat="server" ID="btnEnrolmentYes" CssClass="btn btn-primary btn-sm" OnClick="BtnEnrolmentYes_Click" />
                    &nbsp;
            <asp:Button Text="No" runat="server" ID="btnEnrolmentNo" CssClass="btn btn-primary btn-sm" OnClick="BtnEnrolmentNo_Click" />
                    <asp:Button Text="Cancel" runat="server" ID="btnEnrolmentCancel" CssClass="btn btn-primary btn-sm" Style="display: none" />
                    <input type="hidden" id="Hidden1" runat="server" />
                </div>
            </asp:Panel>
            <ajaxToolkit:ModalPopupExtender ID="ModalPopupEnrolmentType" runat="server" BackgroundCssClass="modalBackground"
                TargetControlID="Hidden1" BehaviorID="MPE4" RepositionMode="None"
                PopupControlID="pnlEnrolment" CancelControlID="btnEnrolmentCancel" PopupDragHandleControlID="pnlEnrolment" />
            <asp:Panel ID="pnlEnrolmentSave" runat="server" Style="display: none; width: 300px;" CssClass="modalPopup">
                <div class="headerContent1">
                    Enrolment Type
                </div>
                <br />
                <span class="contentField">Enrolment Type is not available. Do you want to save?</span>
                <div style="text-align: center;">
                    <asp:Button Text="Yes" runat="server" ID="btnSaveYes" CssClass="btn btn-primary btn-sm" OnClick="BtnSaveYes_Click" />
                    &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo" CssClass="btn btn-primary btn-sm" OnClick="BtnSaveNo_Click" />
                    <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel" CssClass="btn btn-primary btn-sm" Style="display: none" />
                    <input type="hidden" id="hidenrolled" runat="server" />
                </div>
            </asp:Panel>
            <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave" runat="server" BackgroundCssClass="modalBackground"
                TargetControlID="hidenrolled" BehaviorID="MPsave" RepositionMode="None"
                PopupControlID="pnlEnrolmentSave" CancelControlID="btnSaveCancel" PopupDragHandleControlID="pnlEnrolmentSave" />
            <asp:Panel ID="pnlAadhaarSeeding" runat="server" Style="display: none; width: 300px;" CssClass="modalPopup">
                <div class="headerContent1">
                    Aadhaar Seeding
                </div>
                <br />
                <span class="contentField">Aadhaar Seeding is not available. Do you want to proceed?</span>
                <div style="text-align: center;">
                    <asp:Button Text="Yes" runat="server" ID="btnAadhaarSeedingYes" CssClass="btn btn-primary btn-sm" OnClick="btnAadhaarSeedingYes_Click" />
                    &nbsp;
            <asp:Button Text="No" runat="server" ID="btnAadhaarSeedingNo" CssClass="btn btn-primary btn-sm" OnClick="btnAadhaarSeedingNo_Click" />
                    <asp:Button Text="Cancel" runat="server" ID="btnAadhaarSeedingCancel" CssClass="btn btn-primary btn-sm" Style="display: none" />
                    <input type="hidden" id="Hidden4" runat="server" />
                </div>
            </asp:Panel>
            <ajaxToolkit:ModalPopupExtender ID="ModalPopupAadhaarSeeding" runat="server" BackgroundCssClass="modalBackground"
                TargetControlID="Hidden4" BehaviorID="MPE5" RepositionMode="None"
                PopupControlID="pnlAadhaarSeeding" CancelControlID="btnAadhaarSeedingCancel" PopupDragHandleControlID="pnlAadhaarSeeding" />
            <asp:Panel ID="pnlAadhaarSeedingSave" runat="server" Style="display: none; width: 300px;" CssClass="modalPopup">
                <div class="headerContent1">
                    Aadhaar Seeding
                </div>
                <br />
                <span class="contentField">Aadhaar Seeding is not available. Do you want to save?</span>
                <div style="text-align: center;">
                    <asp:Button Text="Yes" runat="server" ID="btnSaveYes_AadhaarSeeding" CssClass="btn btn-primary btn-sm" OnClientClick="return showEnrolmentPopup()" OnClick="btnSaveYes_AadhaarSeeding_Click" />
                    &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo_AadhaarSeeding" CssClass="btn btn-primary btn-sm" OnClick="btnSaveNo_AadhaarSeeding_Click" />
                    <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel_AadhaarSeeding" CssClass="btn btn-primary btn-sm" Style="display: none" />
                    <input type="hidden" id="Hidden5" runat="server" />
                </div>
            </asp:Panel>
            <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave_AadhaarSeeding" runat="server" BackgroundCssClass="modalBackground"
                TargetControlID="Hidden5" BehaviorID="MPsave_AadhaarSeeding" RepositionMode="None"
                PopupControlID="pnlAadhaarSeedingSave" CancelControlID="btnSaveCancel_AadhaarSeeding" PopupDragHandleControlID="pnlAadhaarSeedingSave" />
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
                    <div class="header">Updating...</div>
                    <div class="body">
                        <img src="../../../imagesNew/activity.gif" alt="" />
                    </div>
                </div>
            </asp:Panel>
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
