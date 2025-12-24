<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TaHospitalPreauthInbox.aspx.cs"
    MasterPageFile="~/PPN/MasterPages/Hospital/HS_Hosp_User.master" EnableEventValidation="false"
     Inherits="PPN_Hospital_UI_TaHospitalPreauthInbox" Title="MSHCS"  %>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" ID="inbox" runat="server">
 
 <script type="text/javascript" language="javascript" src="../../../LoginValidate.js"></script>
<script type="text/javascript" src="../../../dhtmlwindow/dhtmlwindow.js"></script>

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
    dhtmlwindow.open("googlebox", "iframe", "../../../CGHS/OTNotes_Preauth.aspx?refno=" + refno + "&Patientname=" + Patientname + "", "Upload OT Notes ", "width=1000px,height=350px,resize=1,scrolling=1,center=1", "recal")
    //dhtmlwindow.open("googlebox", "iframe", url1, "Upload OT Notes ", "width=1000px,height=350px,resize=1,scrolling=1,center=1", "recal")
    // return false;
}
function loadPreauthDischargdate(refno, Patientname)
    //function loadPreauthDischargdate(url2)
{
    var Url2View = '<%=ViewState["Url2View"]%>';
    dhtmlwindow.open("googlebox", "iframe", "../../../CGHS/DischargeDateUpdate.aspx?refno=" + refno + "&Patientname=" + Patientname + "", "Update Discharg Date", "width=890px,height=350px,resize=1,scrolling=1,center=1", "recal")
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


 <table width="100%" class="content"  autocomplete="off" >
  <tr>
   <td colspan="4" class="gridheader">
 PreAuth Inbox
   </td>
  </tr>
  <tr>
   <td style="width: 25%" class="contentbold">Ref No.</td>
   <td style="width: 25%"> <input id="txtRefNo" type="text" runat="server" style="width: 98%" /></td>
   <td style="width: 25%"> Name </td>
   <td style="width: 25%">  <input id="txtname" type="text" runat="server" style="width: 98%" />
    <asp:Label ID="lbltotal" CssClass="content" runat="server" Visible="False"></asp:Label></td>
  </tr>

 <tr>
<td style=" width:25%;" class="contentbold"><asp:Label ID="Label1" runat="server" >TA URN No.</asp:Label></td>
<td style="width:25%;"><input id="txtUrnNo" type="text" runat="server" style="width:98%" maxlength="100" /></td>
<td style="width:25%;" class="contentbold"><asp:Label ID="Label2" runat="server" >Card No.</asp:Label></td>
<td style="width:25%;"><input id="txtCardNo" type="text" runat="server" style="width:98%" maxlength="100" /></td>
</tr>

  <tr>
   <td class="contentbold">
 Payer
   </td>
   <td>
 <asp:DropDownList ID="ddltpa" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList></td>
   <td align="center" colspan="2">
       <asp:Button ID="BTNSearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="btnsearch_ServerClick" />  
   </td>
  </tr>
  <tr>
   <td colspan="4">
 <asp:Button ID="BTNUnProcessed" runat="server" Text="UnProcessed" CssClass="formbutton"
  OnClick="BTNUnProcessed_Click" />
 &nbsp;
 <input class="formbutton" id="btnreceived" type="button" value="Processed" runat="server"
  onserverclick="btnreceived_ServerClick" />
 &nbsp;
 <input class="formbutton" id="btnall" type="button" value="All Transaction" runat="server" onserverclick="btnall_ServerClick" />
  
   </td>
  </tr>
  <tr>
   <td colspan="4">
 <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
  <ContentTemplate>
   <asp:Label ID="LBLmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
   <asp:Label ID="message" runat="server" CssClass="bluecontentbold"></asp:Label>
   <asp:ObjectDataSource ID="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
   <asp:GridView ID="dgrdsearch" runat="server" CssClass="content" Width="100%" PageSize="20"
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
  <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno"
   DataNavigateUrlFormatString="../UI/HospitalTPAResponse.aspx?refno={0}" SortExpression="refno" />
  <asp:BoundField HeaderText="Patient" DataField="pr_name" SortExpression="pr_name"></asp:BoundField>
  <asp:BoundField HeaderText="TPA" DataField="tpaname" SortExpression="tpaname" />
  <asp:BoundField HeaderText="Process Time" DataField="AUTHORIZEDTIME" SortExpression="dateorder" />
  <asp:BoundField HeaderText="Preauth Status" DataField="status" SortExpression="status" />
  <asp:BoundField HeaderText="App Amt." DataField="APPAMOUNT" SortExpression="APPAMOUNT" />
  <asp:BoundField DataField="mailstatus" Visible="False" />
  <asp:BoundField DataField="lastpostedby" Visible="False" />
  <asp:BoundField DataField="PROTIME_AGING" HeaderText="Process Time Aging" />
  <asp:TemplateField>
   <HeaderTemplate>
 Upload Files</HeaderTemplate>
   <ItemTemplate>
 <asp:HyperLink ID="lnkUploadFiles" runat="server" Text='<%# Eval("FILENAMES")%>' NavigateUrl="" /> 
   </ItemTemplate>
  </asp:TemplateField>
  <asp:TemplateField>
   <HeaderTemplate>
 Update Discharge Date</HeaderTemplate>
   <ItemTemplate>
   <asp:HyperLink ID="lnkUpdateDischargeDate" runat="server" Text='<%# Eval("DDATE")%>' NavigateUrl="" /> 
 <%--<asp:LinkButton ID="lnkUpdateDischargeDate" runat="Server" CommandName="UpdateDischargeDate"
  CommandArgument='<%# Eval("refno")%>' Text="Update Discharge Date"></asp:LinkButton>--%>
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
 Loading...</div>
   <div class="body">
 <img src="../../../imagesNew/activity.gif" alt="" />
   </div>
  </div>
 </asp:Panel>
   </td>
  </tr>
 </table>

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
   <asp:Button ID="btnUpdateDischargeDate" runat="server" CssClass="formbutton" Text="Update"
 Width="80" OnClick="btnUpdateDischargeDate_Click" OnClientClick="return ValidateDate();">
   </asp:Button>
   <asp:Button ID="btnCancelDischargeDate" runat="server" CssClass="formbutton" Text="Cancel"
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
