<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DraftInbox.aspx.cs" Inherits="CGHS_DraftInbox" ValidateRequest="false" %>--%>

<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="DraftInbox.aspx.cs" Inherits="CGHS_DraftInbox" EnableEventValidation="false" ViewStateEncryptionMode="Never" EnableViewStateMac="false" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <title>hConnect: Claims  Management Platform </title>
    <%-- <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />--%>
    <%--  <link href="../NEWCSS/Preauth.css?v1.2" rel="stylesheet" />
    <link type="text/css" href="../Progress.css" rel="stylesheet" />--%>

    <link type="text/css" href="../Content/bootstrap.css?v1.2" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css?v1.6" rel="stylesheet" />
    <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    <script type="text/javascript" language="javascript">
        function onUpdating() {
            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
            var gridView = $get('<%= this.GridDraft.ClientID %>');

            pnlPopup.style.display = '';
            var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
            var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);

            var x = gridViewBounds.x;
            var y = gridViewBounds.y + 50;
            Sys.UI.DomElement.setLocation(pnlPopup, x, y);
        }
        function onUpdated() {

            var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');

            pnlPopup.style.display = 'none';
        }
        function validate_checkbox(rdo) {
            all = document.getElementsByTagName("input");
            count = 0;

            for (i = 0; i < all.length; i++) {
                if (all[i].type == "checkbox") {

                    if (all[i].checked == true) {
                        count++;
                    }
                }
            }

            if (count > 1) {
                for (i = 0; i < all.length; i++) {
                    if (all[i].type == "checkbox") {
                        all[i].checked = false;
                    }
                }
            }
            if (count != 0) {
                rdo.checked = true;
            }

        }
        var rowindex = 0;
        function Confirmation(btn_name) {
            if (AppmtSelectedOrNot()) {
                var gridViewId = '<%=GridDraft.ClientID%>';
                var gridViewCtl = document.getElementById(gridViewId);
                var cus_name = gridViewCtl.rows[rowindex].cells[2].innerHTML;
                var sched_status;
                var iscancel = false;
                if (document.getElementById("<%=DDLtpaZone.ClientID%>")) {
                    sched_status = gridViewCtl.rows[rowindex].cells[9].innerHTML;
                    iscancel = false;
                }
                else {
                    sched_status = gridViewCtl.rows[rowindex].cells[10].innerHTML;
                    iscancel = true;
                }
                if (sched_status == "CANCELLED") {
                    alert("This Claim  is Already Canceled.");
                    return false;
                }

                switch (btn_name) {
                    case "cancel":
                        message = "Are You Sure to Cancel " + cus_name + "'s Draft.";
                        break;
                }
                if (btn_name == "cancel") {
                    var freeze_refno = gridViewCtl.rows[rowindex].cells[2].getElementsByTagName("a")[0].innerHTML;
                    if (freeze_refno.length > 0) {
                        var freeze_setting = '<%=ViewState["freeze_cases"]%>';

                        var freeze = freeze_setting.split(',');
                        for (var i = 0; i < freeze.length; i++) {
                            var s = freeze[i];
                            if (freeze_refno.startsWith(s)) {
                                document.getElementById("<%=BtnCancelYes.ClientID%>").style.visibility = "hidden";
                                break;
                            }
                        }
                    }
                }

                if (btn_name == "cancel") {
                    document.getElementById("<%=TxtCancelremarks.ClientID%>").value = "";
                    document.getElementById("<%=LblCusName.ClientID%>").innerHTML = cus_name;
                    //$find('ctl00$CPB$MPE2').show();
                    var modalPopup = $find('MPE2');
                    if (modalPopup) {
                        modalPopup.show();
                    }
                    else {
                        var modalPopup1 = document.getElementById('PanelCancel');
                        modalPopup1.style.display = "block";
                        //if (modalPopup1) {
                        //    modalPopup1.show();
                        //}
                    }
                    return false;
                }
                else {
                    if (confirm(message)) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
            }
            else {
                return false;
            }

        }
        function AppmtSelectedOrNot() {
            all = document.getElementsByTagName("input");
            flag = false;
            count = 0;
            for (i = 0; i < all.length; i++) {
                if (all[i].type == "checkbox") {
                    count++;
                    if (all[i].checked == true) {
                        flag = true;
                        break;
                    }
                }
            }
            if (flag) {
                rowindex = count;
                return true;
            }
            else {
                alert("Please Select a Draft.");
                return false;
            }
        }
        function Validatesearch() {
            var IsValid = false;
            if (document.getElementById('<%=txtRefNo.ClientID%>').value.length > 0) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtname.ClientID%>').value.length > 0) {
                IsValid = true;
            }
            if (document.getElementById('<%=txtUrnNo.ClientID%>').value.length > 0) {
                IsValid = true;
            }

            if (document.getElementById('<%=txtCardNo.ClientID%>').value.length > 0) {
                IsValid = true;
            }
            if (document.getElementById('<%=ddltpa.ClientID%>').value != '  All ') {
                IsValid = true;
            }

            if (!IsValid) {
                alert("Please Enter correct value for search");
            }

            if (IsValid && document.getElementById('<%=txtUrnNo.ClientID %>').value.length > 0 && document.getElementById('<%=txtUrnNo.ClientID %>').value.length != 22) {
                alert("Please Enter URN (22 digit)");
                IsValid = false;
            }

            if (IsValid && document.getElementById('<%=txtUrnNo.ClientID %>').value.length > 0) {
                IsValid = isNumeric(document.getElementById("<%=txtUrnNo.ClientID%>").value, "URN");
            }

            if (IsValid && document.getElementById('<%=txtRefNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRefNo.ClientID%>").value, "RefNo");
            }
            if (IsValid && document.getElementById('<%=txtname.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtname.ClientID%>").value, "Name");
            }
            if (IsValid && document.getElementById('<%=txtUrnNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtUrnNo.ClientID%>").value, "URN");
            }
            if (IsValid && document.getElementById('<%=txtCardNo.ClientID%>').value.length > 0) {
                IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtCardNo.ClientID%>").value, "Card No");
            }

            return IsValid;
        }
        function validateCancel() {
            if (document.getElementById('<%=TxtCancelremarks.ClientID%>').value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtCancelremarks.ClientID%>").value, "Cancellation Remarks")) {
                    return false;
                }
            }

            if (document.getElementById("<%=TxtCancelremarks.ClientID%>").value.length < 3) {
                alert("Please Enter Cancellation Remarks.");
                document.getElementById("<%=TxtCancelremarks.ClientID%>").focus();
                return false;
            }

            if (document.getElementById('<%=ddCancelationType.ClientID%>').value == "select") {
                alert("Please Enter Cancellation Type.");

                return false;
            }
            else {
                var modalPopup1 = document.getElementById('PanelCancel');
                modalPopup1.style.display = "none";
                document.getElementById("ModalPopupExtender2").removeAttribute("class");
                alert(11);
                return true;
            }

        }
    </script>
<%--    <script>
        var varReload = 0;
        function updateTabStatus() {
            if (document.visibilityState === 'visible') {
                if (varReload == 0) {
                    //alert('Tab is focused');
                    varReload = 1;
                    //window.location.reload();
                }
            } else {
                //alert('Tab is not focused');
            }
        }

        // Initial check
        updateTabStatus();

        // Listen for visibility change
        document.addEventListener('visibilitychange', updateTabStatus);
    </script>--%>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <body>
        <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" ClientIDMode="Static" BackgroundCssClass="modalBackground"
            TargetControlID="HidTarget" BehaviorID="MPE2"
            PopupControlID="PanelCancel"
            CancelControlID="BtnCancelNo" PopupDragHandleControlID="Panel4" />
        <asp:Panel ID="PanelCancel" runat="server" ClientIDMode="Static" Style="display: none" CssClass="modal-fullscreen-notransform">
            <div class="d-flex justify-content-center align-items-center vh-100">
                <div class="container-wrapper">
                    <div class="card form-label small">
                        <asp:Panel ID="Panel4" runat="server" ClientIDMode="Static" CssClass="form-label small">
                            Are You Sure to Cancel
                                            <asp:Label ID="LblCusName" runat="server" CssClass="form-label small" ClientIDMode="Static"></asp:Label>'s Claim? 
                        </asp:Panel>
                        Please Enter Cancellation Remarks:
                                        <br />
                        <asp:TextBox ID="TxtCancelremarks" runat="server" CssClass="form-control small" ClientIDMode="Static" Width="90%" MaxLength="500"></asp:TextBox>
                        Cancellation Type
                                        <br />

                        <asp:DropDownList ID="ddCancelationType" runat="server" ClientIDMode="Static" Width="90%" CssClass="form-select small">
                            <asp:ListItem Selected="True">select</asp:ListItem>
                            <asp:ListItem>Unfit for surgery</asp:ListItem>
                            <asp:ListItem>Surgery postponed</asp:ListItem>
                            <asp:ListItem>Patient not willing  </asp:ListItem>
                            <asp:ListItem>Death</asp:ListItem>
                            <asp:ListItem>Not confirmed with beneficiary </asp:ListItem>
                            <asp:ListItem>Relevant record or document not available</asp:ListItem>
                        </asp:DropDownList>
                        <br />
                        <div style="text-align: center;">
                            <asp:Button ID="BtnCancelYes" runat="server" ClientIDMode="Static" Text="OK" Width="80" CssClass="btn btn-primary btn-sm" OnClientClick="return validateCancel();" OnClick="BtnCancelYes_Click" />&nbsp;&nbsp;
 <asp:Button ID="BtnCancelNo" runat="server" Width="80" Text="Cancel" CssClass="btn btn-primary btn-sm" />
                            <input type="hidden" id="HidTarget" runat="server" clientidmode="Static" />
                        </div>
                        <br />
                    </div>

                </div>
            </div>
        </asp:Panel>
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
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="true">
            <ContentTemplate>
                <div id="divmessage" runat="server" style="width: 100%">
                    <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                    <asp:Label ID="Lblmsg" runat="server" CssClass="form-label small"></asp:Label>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="Btnsearch" />
                <asp:AsyncPostBackTrigger ControlID="BtnCancelYes" />
                <asp:AsyncPostBackTrigger ControlID="BtnProcessed" />
                <asp:AsyncPostBackTrigger ControlID="DDLtpaZone" />
                <asp:AsyncPostBackTrigger ControlID="BtnEmergency" />
                <asp:AsyncPostBackTrigger ControlID="UpdateTimer" />
                <asp:AsyncPostBackTrigger ControlID="GridDraft" />
            </Triggers>
        </asp:UpdatePanel>
        <div class="form-header" id="myHeader">
            <h6>Preauth Draft Management</h6>
        </div>
        <div class="card-header Pr_drft_header">
            <a></a>
        </div>
        <asp:Timer runat="server" ID="UpdateTimer" Interval="120000" OnTick="UpdateTimer_Tick" />
        <div style="width: 100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
            <div class="container-fluid">
                <div id="accordion1">
                    <div id="Div_SpecialityDetails" class="card">
                        <div class="card-header">
                            <a data-bs-toggle="collapse" href="#collapse1">Details</a>
                        </div>
                        <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                            <div class="card-body">
                                <table style="width: 100%; text-align: left">
                                    <tr>
                                        <td style="width: 25%">
                                            <label class="form-label small">Ref No.</label>
                                        </td>
                                        <td style="width: 25%">
                                            <label class="form-label small">Name.</label>
                                        </td>
                                        <td style="width: 25%">
                                            <label class="form-label small">URN No</label>
                                        </td>
                                        <td style="width: 25%">
                                            <label class="form-label small">Card No.</label>
                                        </td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td style="width: 25%">
                                            <input id="txtRefNo" type="text" runat="server" style="width: 90%;" class="form-control small" /></td>
                                        <td style="width: 25%">
                                            <input id="txtname" type="text" runat="server" style="width: 90%;" class="form-control small" /></td>
                                        <td style="width: 25%">
                                            <input id="txtUrnNo" type="text" runat="server" style="width: 90%;" class="form-control small" /></td>
                                        <td style="width: 25%">
                                            <input id="txtCardNo" type="text" runat="server" style="width: 90%;" class="form-control small" /></td>
                                        <td>
                                            <asp:Button ID="Btnsearch" type="submit" Text="Search" class="btn btn-primary btn-sm" runat="server" OnClick="Btnsearch_Click" OnClientClick="return Validatesearch();" Style="width: 100px;" /></td>
                                    </tr>
                                    <tr style="text-align: right">
                                        <td>
                                            <asp:TextBox ID="Textsearch" runat="server" class="form-control small" Visible="false"></asp:TextBox>
                                        </td>
                                        <td colspan="1">
                                            <%-- <asp:DropDownList ID="DDLtpaZone" runat="server" Width="120px" CssClass="content-new" AutoPostBack="True" OnSelectedIndexChanged="DDLtpaZone_SelectedIndexChanged"></asp:DropDownList>&nbsp;
                         <asp:DropDownList ID="ddltpa" runat="server" Width="120px" CssClass="content-new" OnSelectedIndexChanged="DDLentity_SelectedIndexChanged"></asp:DropDownList>&nbsp;
                         <asp:Button ID="BtnEditDraft" Text="Edit Draft" class="btn__primary--large1 form__button--floating" runat="server" OnClientClick="return AppmtSelectedOrNot();" OnClick="BtnEditDraft_Click" />&nbsp;
                         <asp:Button ID="BtnCancel" Text="Cancel Draft" class="btn__primary--large1 form__button--floating" runat="server" OnClientClick="return Confirmation('cancel');" />&nbsp; 
                         <asp:Button ID="BtnProcessed" Text="Processed" class="btn__primary--large1 form__button--floating" runat="server" OnClick="BtnProcessed_Click" />&nbsp;  
                        
     <asp:UpdatePanel runat="server" ID="TimedPanel" UpdateMode="Conditional" RenderMode="Inline">
         <ContentTemplate>
             <asp:Button ID="BtnEmergency" Text="Emergency" class="btn__primary--large1 form__button--floating" runat="server" OnClick="BtnEmergency_Click" />&nbsp;    
         </ContentTemplate>
         <Triggers>
             <asp:AsyncPostBackTrigger ControlID="UpdateTimer" EventName="Tick" />
         </Triggers>
     </asp:UpdatePanel>--%>
                                            
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 25%">
                                            <label class="form-label small">Select Payer</label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:DropDownList ID="ddltpa" runat="server" Width="90%" CssClass="form-select small" OnSelectedIndexChanged="DDLentity_SelectedIndexChanged"></asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr style="text-align: center">
                                        <td colspan="4">
                                            <asp:DropDownList ID="DDLtpaZone" runat="server" Width="120px" AutoPostBack="True" OnSelectedIndexChanged="DDLtpaZone_SelectedIndexChanged"></asp:DropDownList>
                                            <asp:Button ID="BtnEditDraft" Text="Edit Draft" class="btn btn-primary btn-sm" runat="server" OnClientClick="return AppmtSelectedOrNot();" OnClick="BtnEditDraft_Click" />
                                            <asp:Button ID="BtnCancel" Text="Cancel Draft" class="btn btn-primary btn-sm" runat="server" OnClientClick="return Confirmation('cancel');" />
                                            <asp:Button ID="BtnProcessed" Text="Processed" class="btn btn-primary btn-sm" runat="server" OnClick="BtnProcessed_Click" />
                                            <asp:Button ID="BtnUnProcessed" runat="server" Text="UnProcessed" CssClass="btn btn-primary btn-sm" OnClick="BtnUnProcessed_Click" />

                                            <asp:UpdatePanel runat="server" ID="TimedPanel" UpdateMode="Conditional" RenderMode="Inline">
                                                <ContentTemplate>
                                                    <asp:Button ID="BtnEmergency" runat="server" Text="Emergency" CssClass="btn btn-primary btn-sm" OnClick="BtnEmergency_Click" />
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="UpdateTimer" EventName="Tick" />
                                                </Triggers>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td colspan="5">
                                            <br />
                                            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
                                            <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:GridView CssClass="gridview" ID="GridDraft" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
                                                        CaptionAlign="Left" AllowPaging="true" PageSize="10" DataKeyNames="REFNO" OnPageIndexChanging="GridDraft_PageIndexChanging" OnRowDataBound="GridDraft_RowDataBound" OnRowCommand="GridDraft_OnRowCommand">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Lock">
                                                                <ItemTemplate>
                                                                    <asp:ImageButton runat="server" ID="ImgLock" />
                                                                    <asp:HyperLink NavigateUrl="" ID="HlinkBlock" runat="server" ForeColor="red" Visible="false" Target="_blank"></asp:HyperLink>
                                                                    <asp:Button ID="lnkUnLock" Text="UnLock" runat="server" Visible="false" CommandName="UnLock" CssClass="btn btn-primary btn-sm" Width="55px"></asp:Button>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Center" />
                                                                <HeaderStyle HorizontalAlign="Center" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Select">
                                                                <ItemTemplate>
                                                                    <asp:CheckBox ID="chkSelect" runat="server" OnLoad="CheckBox_Load" />
                                                                </ItemTemplate>
                                                                <HeaderTemplate>
                                                                </HeaderTemplate>
                                                                <ItemStyle HorizontalAlign="Center" />
                                                                <HeaderStyle Width="20px" />
                                                            </asp:TemplateField>
                                                            <asp:HyperLinkField DataTextField="REFNO" HeaderText="Ref ID" DataNavigateUrlFields="REFNO,CURRENT_STATUS,IsEmergency"
                                                                DataNavigateUrlFormatString="PreAuthReqY.aspx?refno={0}&DraftStatus={1}&IsEmergency={2}" SortExpression="refno" Target="_blank" />
                                                            <asp:BoundField DataField="PATIENT_NAME" HeaderText="Patient" SortExpression="PATIENT_NAME" />
                                                            <asp:BoundField DataField="TPANAME" HeaderText="Payer" SortExpression="TPANAME" />
                                                            <asp:BoundField DataField="PAYER_ZONE" HeaderText="Zone" SortExpression="PAYER_ZONE" />
                                                            <asp:BoundField DataField="pr_tpaid" HeaderText="Payer Member ID" SortExpression="pr_tpaid" />
                                                            <asp:BoundField DataField="CURRENT_STATUS" HeaderText="Status" SortExpression="CURRENT_STATUS">
                                                                <ItemStyle ForeColor="RoyalBlue" />
                                                            </asp:BoundField>
                                                            <asp:BoundField DataField="SUBMIT_DATE1" HeaderText="Submit Time" SortExpression="SUBMIT_DATE" />
                                                            <asp:BoundField DataField="CREATED_BY" HeaderText="Submitted By" />
                                                            <asp:BoundField DataField="PROCESSED_TIME1" HeaderText="Process Time" SortExpression="PROCESSED_TIME" />
                                                            <asp:BoundField DataField="PROCESSED_BY" HeaderText="Processed By" />
                                                            <asp:BoundField DataField="CANCEL_REMARKS" HeaderText="Cancelled Remark" />
                                                            <asp:BoundField DataField="CancellationType" HeaderText="Cancellation Type" />
                                                        </Columns>
                                                        <HeaderStyle CssClass="form-label-smallgrid small" />
                                                        <PagerStyle CssClass="btn_gridpage" BorderStyle="None" />
                                                    </asp:GridView>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="Btnsearch" />
                                                    <asp:AsyncPostBackTrigger ControlID="BtnCancelYes" />
                                                    <asp:AsyncPostBackTrigger ControlID="BtnProcessed" />
                                                    <asp:AsyncPostBackTrigger ControlID="DDLtpaZone" />
                                                    <asp:AsyncPostBackTrigger ControlID="BtnEmergency" />
                                                    <asp:AsyncPostBackTrigger ControlID="UpdateTimer" />
                                                </Triggers>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                       <%-- <iframe id="myIframe" style="display:block; width:100%; height:600px;" runat="server"></iframe>--%>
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

