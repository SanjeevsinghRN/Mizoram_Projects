<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HospitalPreauthInbox_HMS.aspx.cs"
    MasterPageFile="~/PPN/MasterPages/TMS/TMS_Master.master" EnableEventValidation="false"
    Inherits="UI_Preauthinbox_HMS" Title="MUHCS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
    <script type="text/javascript" src="../../../dhtmlwindow/dhtmlwindow.js"></script>

    <link rel="stylesheet" type="text/css" href="path/to/dhtmlwindow.css">
    <script type="text/javascript" src="path/to/dhtmlwindow.js"></script>

    <script language="javascript" type="text/javascript">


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

        function ShowPopup() {
            $find('MPE1').show();
            return false;
        }

        function ShowPopup() {
            $find('MyMPE').show();
            return false;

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
        function loadOTNotePreauth(refno, Patientname)
        //function loadOTNotePreauth(url1)
        {
            var Url1View = '<%=ViewState["Url1View"]%>';
            // Define the URL for the iframe
            var url = "../../../CGHS/OTNotes_Preauth.aspx?refno=" + encodeURIComponent(refno) + "&Patientname=" + encodeURIComponent(Patientname);

            // Create the popup window
            var myWindow = dhtmlwindow.open("googlebox", "iframe", url, "Upload OT Notes", "width=1000px,height=350px,resize=1,scrolling=1,center=1", "recal");


            //dhtmlwindow.open("googlebox", "iframe", "../../../CGHS/OTNotes_Preauth.aspx?refno=" + refno + "&Patientname=" + Patientname + "", "Upload OT Notes ", "width=1000px,height=350px,resize=1,scrolling=1,center=1", "recal")
            //dhtmlwindow.open("googlebox", "iframe", url1, "Upload OT Notes ", "width=1000px,height=350px,resize=1,scrolling=1,center=1", "recal")
            // return false;
        }
        function loadPreauthDischargdate(refno, Patientname)
        //function loadPreauthDischargdate(url2)
        {
            var Url2View = '<%=ViewState["Url2View"]%>';
            // Define the URL for the iframe
            var url = "../../../CGHS/OTNotes_Preauth.aspx?refno=" + encodeURIComponent(refno) + "&Patientname=" + encodeURIComponent(Patientname);

            // Create the popup window
            var myWindow = dhtmlwindow.open("googlebox", "iframe", url, "Upload OT Notes", "width=1000px,height=350px,resize=1,scrolling=1,center=1", "recal");

            //dhtmlwindow.open("googlebox", "iframe", "../../../CGHS/DischargeDateUpdate.aspx?refno=" + refno + "&Patientname=" + Patientname + "", "Update Discharg Date", "width=890px,height=350px,resize=1,scrolling=1,center=1", "recal")
            //dhtmlwindow.open("googlebox", "iframe", url2, "Update Discharg Date", "width=890px,height=350px,resize=1,scrolling=1,center=1", "recal")
            // return false;
        }

        function Validatesearch() {
            var IsValid = false;

            if (document.getElementById('<%=txtRefNo.ClientID%>').value.length > 6) {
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
            if (document.getElementById('<%=ddltpa.ClientID%>').value != ' All ') {
                IsValid = true;
            }

            if (!IsValid) {
                alert("Please Enter correct value/Minimum 7 Charcters for search");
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
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPB" runat="Server">
    <header class="navbar navbar-default navbar-fixed-top input-group-row" style="margin-top: 50px; padding-bottom: 0px !important;">
        <div class="form-header-navbar" style="text-align: center; align-self: end; width: 10%; border-bottom-right-radius: 50px;">
            <asp:ImageButton ID="Btn_HeaderHome" runat="server" ToolTip="Click here for move to Home page" Style="cursor: pointer;" ImageUrl="~/images/ICONS/Icon-Home-40.png" Height="20" />&nbsp;
            <asp:ImageButton ID="Btn_HeaderRefresh" runat="server" ToolTip="Click here for refresh the page" Style="cursor: pointer;" ImageUrl="~/images/ICONS/Icon-Refresh-40.png" Height="20" />
        </div>
        <div style="background: #f6f6f6; width: 90%;">
            <div class="formheader-mizoram">PreAuth Inbox - HMS</div>
        </div>
    </header>
    <br />
    <br />
    <div class="container-fluid">
        <div id="accordion1">
            <div class="card">
                <div id="RefID" class="card-header">
                </div>
                <div id="collapse1" class="collapse show" data-bs-parent="#accordion1">
                    <div class="card-body">

                        <table width="100%" class="content">
                            <tr>
                                <td>
                                    <label for="txtRefNo" class="form-label small">Ref No.</label>
                                </td>
                                <td>
                                    <label for="txtname" class="form-label small">Name.</label>
                                </td>
                                <td>
                                    <label for="txtUrnNo" class="form-label small">URN No.</label>
                                </td>
                                <td>
                                    <label for="txtCardNo" class="form-label small">Card No.</label>
                                </td>

                            </tr>
                            <tr align="center">

                                <td class="form-control1 ">
                                    <input id="txtRefNo" type="text" runat="server" class="form-control small" /></td>


                                <td class="form-control1">
                                    <input id="txtname" type="text" runat="server" class="form-control small" />
                                    <asp:Label ID="lbltotal" CssClass="content" runat="server" Visible="False"></asp:Label></td>


                                <td class="form-control1">
                                    <input id="txtUrnNo" type="text" runat="server" class="form-control small" /></td>

                                <td class="form-control1">
                                    <input id="txtCardNo" type="text" runat="server" class="form-control small" /></td>

                            </tr>
                            <tr>
                                <td>
                                    <label for="txtCardNo" class="form-label small">Payer.</label>
                                    <br />
                                    <asp:DropDownList ID="ddltpa" runat="server" CssClass="form-control small">
                                    </asp:DropDownList>
                                </td>
                                <td class="mt-auto">
                                    <br />
                                    <asp:Button ID="BTNSearch" runat="server" Text="Search" CssClass="btn btn-primary btn-sm" OnClientClick="return Validatesearch();" OnClick="btnsearch_ServerClick" />
                                </td>
                                <td colspan="2" align="center">
                                    <br />
                                    <asp:Button ID="BTNUnProcessed" runat="server" Text="UnProcessed" CssClass="btn btn-primary btn-sm" OnClick="BTNUnProcessed_Click" />
                                    <input class="btn btn-primary btn-sm" id="btnreceived" type="button" value="Processed" runat="server" onserverclick="btnreceived_ServerClick" />
                                    <input class="btn btn-primary btn-sm" id="btnall" type="button" value="All Transaction" runat="server" onserverclick="btnall_ServerClick" />
                                </td>
                            </tr>
                            <tr>
                                <td>&nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Label ID="LBLmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
                                            <asp:Label ID="message" runat="server" CssClass="bluecontentbold"></asp:Label>
                                            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
                                            <asp:GridView ID="dgrdsearch" runat="server" CssClass="gridView" Width="100%" PageSize="20"
                                                OnRowDataBound="dgrdsearch_RowDataBound" OnRowCreated="OnRowCreated" DataSourceID="ObjectDataSource1"
                                                DataKeyNames="PREAUTHSTATUS,CLAIMSTATUS,EXPECTED_DATE_SURGERY,TREATMENT_TYPE"
                                                OnPageIndexChanging="dgrdsearch_PageIndexChanging" AllowPaging="True" CaptionAlign="Left"
                                                HorizontalAlign="Left" AllowSorting="True" AutoGenerateColumns="False" OnRowCommand="dgrdsearch_onRowCommand">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Mail">
                                                        <ItemTemplate>
                                                            <asp:ImageButton runat="server" ID="ImageButton1" ImageUrl="" CommandName="" CommandArgument="" />
                                                        </ItemTemplate>
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="Ref ID" DataField="refno" SortExpression="refno" />
                                                    <asp:BoundField HeaderText="Patient" DataField="pr_name" SortExpression="pr_name"></asp:BoundField>
                                                    <asp:BoundField HeaderText="TPA" DataField="tpaname" SortExpression="tpaname" />
                                                    <asp:BoundField HeaderText="Process Time" DataField="AUTHORIZEDTIME" SortExpression="dateorder" />
                                                    <asp:BoundField HeaderText="Preauth Status" DataField="status" SortExpression="status" />
                                                    <asp:BoundField HeaderText="App Amt." DataField="APPAMOUNT" SortExpression="APPAMOUNT" />
                                                    <asp:BoundField DataField="mailstatus" Visible="False" />
                                                    <asp:BoundField DataField="lastpostedby" Visible="False" />
                                                    <asp:BoundField DataField="PROTIME_AGING" HeaderText="Process Time Aging" />
                                                    <asp:TemplateField Visible="false">
                                                        <HeaderTemplate>
                                                            Upload Files
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:HyperLink ID="lnkUploadFiles" runat="server" Text='<%# Eval("FILENAMES")%>' NavigateUrl="" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField Visible="false">
                                                        <HeaderTemplate>
                                                            Update Discharge Date
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:HyperLink ID="lnkUpdateDischargeDate" runat="server" Text='<%# Eval("DDATE")%>' NavigateUrl="" />
                                                            <%--<asp:LinkButton ID="lnkUpdateDischargeDate" runat="Server" CommandName="UpdateDischargeDate"
  CommandArgument='<%# Eval("refno")%>' Text="Update Discharge Date"></asp:LinkButton>--%>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>

                                                    <asp:TemplateField Visible="false">
                                                        <HeaderTemplate>HMIS Remarks</HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:Image ID="ImgYes" runat="server" />
                                                            <asp:Image ID="imgNo" runat="server" />
                                                            <asp:Image ID="ImgYes1" runat="server" />
                                                            <asp:Image ID="imgNo1" runat="server" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
                                                <AlternatingRowStyle BackColor="GhostWhite" />
                                            </asp:GridView>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="BTNUnProcessed"></asp:AsyncPostBackTrigger>
                                            <asp:AsyncPostBackTrigger ControlID="btnreceived"></asp:AsyncPostBackTrigger>
                                            <asp:AsyncPostBackTrigger ControlID="btnall"></asp:AsyncPostBackTrigger>
                                            <asp:AsyncPostBackTrigger ControlID="BTNSearch"></asp:AsyncPostBackTrigger>
                                        </Triggers>
                                    </asp:UpdatePanel>
                                    <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server"
                                        TargetControlID="UpdatePanel1">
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
                                            <div class="header">
                                                Loading...
                                            </div>
                                            <div class="body">
                                                <img src="../../../imagesNew/activity.gif" alt="" />
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%--  <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
  <ContentTemplate>
   <asp:Panel Style="display: none; width: 500px" ID="pnlUpdateDischargeDate" runat="server"
 CssClass="modalPopup">
 <div class="contents">
  <asp:Panel ID="Panel5" runat="server" CssClass="headerContent">
   Update Discharge Date</asp:Panel>
  Discharge Date:<sup>*</sup>
  <br />
  <input style="width: 121px" id="txtDischargeDate" type="text" maxlength="10" runat="server"
   enableviewstate="true" />
  <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtDischargeDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
   <img alt="" src="../../../images/calendar.jpg" /></a>
  <div style="visibility: hidden; position: absolute; background-color: #f8f8ff" id="testdiv1"
   ondeactivate="date1()">
  </div>
  <br />
  <div style="text-align: center">
   <asp:Button ID="btnUpdateDischargeDate" runat="server" CssClass="btn btn-primary btn-sm" Text="Update"
 Width="80" OnClick="btnUpdateDischargeDate_Click" OnClientClick="return ValidateDate();">
   </asp:Button>
   <asp:Button ID="btnCancelDischargeDate" runat="server" CssClass="btn btn-primary btn-sm" Text="Cancel"
 Width="80"></asp:Button>
   <input id="hdnTargetDischargeDate" type="hidden" runat="server" />
  </div>
 </div>
   </asp:Panel>
   <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" TargetControlID="hdnTargetDischargeDate"
 PopupDragHandleControlID="Panel5" CancelControlID="btnCancelDischargeDate" PopupControlID="pnlUpdateDischargeDate"
 BehaviorID="MPE2" BackgroundCssClass="modalBackground">
   </ajaxToolkit:ModalPopupExtender>
  </ContentTemplate>
 </asp:UpdatePanel>--%>
</asp:Content>
