<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampScheduleHistory.aspx.cs" Inherits="LabSync_HealthCampScheduleHistory" ValidateRequest="false" EnableEventValidation="false"%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Health Camp Schedule History </title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=450;
 var y=100; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
 
function txtvalidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 		
if(keyCode >= 97 && keyCode <= 122)
{
return true;
}
else if(keyCode >= 48 && keyCode <= 57)
{
return true;
}
else if(keyCode >= 65 && keyCode <= 90)
{
return true;
} 
else if((keyCode ==95)||(keyCode ==-1)||(keyCode ==8) ||(keyCode ==47) ||(keyCode ==45))
{
return true;
} 	
else
{
	return false;
}
}
function FormFieldValidate()
{ 

 if(document.getElementById('<%=ddlStatus.ClientID%>').value=="0")
 {
 alert('Please Select Status');
 return false;
 }
}
function validateCancel()
{
if(document.getElementById("<%=TxtCancelremarks.ClientID%>").value.length<3)
{
alert("Please Enter Cancellation Remarks");
document.getElementById("<%=TxtCancelremarks.ClientID%>").focus();
return false;
}
else
{
return true;
}
}
function Confirmation(btn_name)
{
if(btn_name=="cancel")
 { 
     document.getElementById("<%=TxtCancelremarks.ClientID%>").value="";
     $find('MPE2').show(); 
     return false;
 } 
}


</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.loca00tion!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" autocomplete="off"> 
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 
 <div style="width:100%" class="headerContent"> Health Camp Schedule History: Ref ID:<asp:HyperLink ID="HyperLinkRefNo" runat="server" Width="18%" NavigateUrl=""></asp:HyperLink><%-- <asp:LinkButton ID="HyperLinkRefNo" Font-Underline="true" runat="server"   CssClass="bluecontentbold"></asp:LinkButton>--%>&nbsp;
 History Id: <asp:Label ID="lblHId" runat="server" ></asp:Label>
 <asp:Label ID="LBLHistoryId" runat="server" ></asp:Label> 
 </div>
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<ContentTemplate>
 <div>
 
 <asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center"
 AutoGenerateColumns="False" OnRowDataBound="HistoryGridView_RowDataBound">
 <HeaderStyle CssClass="gridheader1" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns>
 <asp:HyperLinkField DataTextField="HID" DataNavigateUrlFields="HID,refno"
 DataNavigateUrlFormatString="HealthCampScheduleHistory.aspx?refno={1}&HID={0}" HeaderText="History Id" />
 <asp:BoundField DataField="TPANAME" HeaderText="Payer Name" />
 <asp:BoundField DataField="SUBMIT_STATUS" HeaderText="Payer Status" />
 <asp:BoundField DataField="APPROVE_STATUS" HeaderText="Hospital Status" Visible="false" />
 <asp:BoundField DataField="SUBMIT_BY" HeaderText="Submitted By" />
 <asp:BoundField DataField="SUBMIT_TIME" HeaderText="Submit Time" />
  <asp:BoundField DataField="APPROVE_BY" HeaderText="Processed By" Visible="false"/>
 <asp:BoundField DataField="APPROVE_TIME" HeaderText="Processed Time" Visible="false"/>
<asp:TemplateField HeaderText="Approval Letter" Visible="false"> 
<ItemTemplate>
<asp:LinkButton ID="LBApprovalLetter" runat="server" CommandName="Download1" CommandArgument='' Text="View" ></asp:LinkButton>
</ItemTemplate>
</asp:TemplateField>
<%-- <asp:BoundField DataField="CURRENT_STATUS" HeaderText="HC Status" />--%>
 </Columns>
 </asp:GridView>
 </div>
 <table style="width:100%" class="content">
 <tr class="headerContent">
 <td colspan="4">Health Camp Info</td>
 </tr>
<tr class="headerContent2">
 <td style="width: 25%" >Health Camp Scheme</td>
 <td style="width: 25%" >Health Camp Type/Purpose</td>
 <td style="width: 25%" >Hospital Zone</td>
<td style="width:25%">Hospital</td>
</tr>
 <tr>
 <td><asp:Label ID="lblScheme" runat="server" ></asp:Label></td>
  <td><asp:Label ID="lblHealthCampType" runat="server" ></asp:Label></td> 
 <td><asp:Label ID="lblZone" runat="server" ></asp:Label></td>
 <td> <asp:Label ID="lblHospital" runat="server" ></asp:Label><asp:HiddenField ID="HdnHospcode" runat="server" /></td>
 
 </tr>
 <tr class="headerContent2">
  <td >Health Camp District</td>
<td >Health Camp Taluk</td>
<td >Health Camp Village</td>
<td>Health Camp Address</td>
</tr>
 <tr>
 <td><asp:Label ID="lblDistrict" runat="server" ></asp:Label></td>
 <td><asp:Label ID="lblTaluk" runat="server" ></asp:Label></td>
 <td><asp:Label ID="lblVillage" runat="server" ></asp:Label></td>
 <td><asp:Label ID="lblCampAddress" runat="server" ></asp:Label></td>
 
 
 </tr>
 <tr class="headerContent2"> 

 <td >Health Camp From Date </td>
 <td >To Date</td>
 <td ></td>
 <td ></td>

 </tr>
 <%--<tr class="headerContent2">
<td>Date From</td>
<td>Date To</td>
<td>Time</td>
<td>Duration</td>
</tr>--%>
 <tr>
 <td><asp:Label ID="lblDateFrom" runat="server" ></asp:Label></td>
 <td><asp:Label ID="lblDateTo" runat="server" ></asp:Label>&nbsp;(<asp:Label ID="lblDuration" runat="server" />)</td>
 <td><asp:Label ID="lblTime" runat="server"  Visible="false"></asp:Label> </td>
 <td><asp:Label ID="lblCampEndtime" runat="server" Visible="false"></asp:Label>
 <asp:HiddenField ID="hdnschemeid" runat="server" />
 <asp:HiddenField ID="hdnpayercode" runat="server" />
 <asp:HiddenField ID="HdnZone" runat="server" />
 </td>
 </tr>
<%-- Karthick NCD Update 14/02/2015--%>
     <tr>
         <td colspan="4">
               <table style="width: 100%">
                            <tr class="headerContent2">
                                <td>
                                </td>
                                <td colspan="2" align="center">
                                    Screened Numbers
                                </td>
                                <td colspan="2" align="center">
                                    Positive Numbers
                                </td>
                            </tr>
                            <tr class="headerContent2">
                                <td>Disease</td>
                                <td>Male</td>
                                <td>Female</td>
                                <td>Male</td>
                                <td>Female</td>
                            </tr>
                            <tr>
                                <td class="headerContent" width="20%">DM</td>
                                <td>
                                    <asp:Label ID="lblDM_MALE_SCREENED" runat="server" Width="98%" value="0"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblDM_FEMALE_SCREENED" runat="server" Width="98%" value="0"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblDM_MALE_POSITIVE" runat="server" Width="98%" value="0"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblDM_FEMALE_POSITIVE" runat="server" Width="98%" value="0"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="headerContent">
                                    HT
                                </td>
                                <td>
                                    <asp:Label ID="lblHT_MALE_SCREENED" runat="server" Width="98%" value="0"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblHT_FEMALE_SCREENED" runat="server" Width="98%" value="0"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblHT_MALE_POSITIVE" runat="server" Width="98%" value="0"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblHT_FEMALE_POSITIVE" runat="server" Width="98%" value="0"></asp:Label>
                                </td>
                            </tr>
                        </table></td>
     </tr>
 <tr class="headerContent2">
 <td >Health Camp Doctor/Supervisor</td>
 <td >Contact No</td>
 <td></td>
 <td></td>
 </tr>
 <tr>
 <td><asp:Label ID="lblCampDoctorName" runat="server" ></asp:Label><asp:HiddenField ID="hdnDocId" runat="server" /></td>
 <td><asp:Label ID="lblContactNo" runat="server" ></asp:Label></td>
 <td></td>
 <td></td>
 </tr>
 
 <tr class="headerContent">
 <td colspan="4">Specialities</td>
 </tr>
<tr>
<td colspan="4">
 <asp:GridView CssClass="content" ID="gvSpecialities" runat="server" Width="100%" GridLines="None" 
 AutoGenerateColumns="False" AllowSorting="False" HorizontalAlign="Left" CaptionAlign="Left" OnRowDataBound="gvSpecialities_RowDataBound">
 <Columns>
 <asp:TemplateField HeaderStyle-Width="2%">
 <ItemTemplate>
 <asp:CheckBox ID="chkSpeciality1" runat="server" Enabled="false" ToolTip='<%#Eval("SPECIALITYID1") %>'/> 
 </ItemTemplate>
</asp:TemplateField>
 <asp:BoundField DataField="SPECIALITY1" HeaderStyle-Width="23%">
 </asp:BoundField>
 
<asp:TemplateField HeaderStyle-Width="2%">
 <ItemTemplate>
 <asp:CheckBox ID="chkSpeciality2" runat="server" Enabled="false" ToolTip='<%#Eval("SPECIALITYID2") %>'/>
 </ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="SPECIALITY2" HeaderStyle-Width="23%">
 </asp:BoundField>

<asp:TemplateField HeaderStyle-Width="2%">
 <ItemTemplate>
 <asp:CheckBox ID="chkSpeciality3" runat="server" Enabled="false" ToolTip='<%#Eval("SPECIALITYID3") %>'/>
 </ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="SPECIALITY3" HeaderStyle-Width="23%">
 </asp:BoundField>

<asp:TemplateField HeaderStyle-Width="2%">
 <ItemTemplate>
 <asp:CheckBox ID="chkSpeciality4" runat="server" Enabled="false" ToolTip='<%#Eval("SPECIALITYID4") %>'/>
 </ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="SPECIALITY4" HeaderStyle-Width="23%">
 </asp:BoundField>

 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
</td>
</tr>
 <%--<tr class="headerContent">
 <td colspan="4">Health Camp Packages</td>
 </tr>--%>
 <tr>
 <td colspan="4">
 <asp:Label ID="lblPackage" runat="server" CssClass="bluecontentbold" Visible="false"></asp:Label>
 <asp:GridView CssClass="content" ID="gvPackages" runat="server" Width="100%" Visible="false" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left"
 OnRowDataBound="gvPackages_RowDataBound">
 <Columns> 
 <asp:BoundField DataField="PACKAGE_NAME" HeaderText="Package Name" HeaderStyle-Width="24%"/>
 <asp:TemplateField HeaderText="Package Items" HeaderStyle-Width="60%">
 <ItemTemplate >
 <%-- <asp:ImageButton ID="ImgSpl" runat="server" ImageAlign="Middle" CommandName="ShowSpl" ImageUrl="~/images/plus.gif" />--%>
 <asp:GridView ID="GvPkgItems" runat="server" AutoGenerateColumns="False" HorizontalAlign="Left" 
 AlternatingRowStyle-BackColor="GhostWhite" BorderStyle="None" CaptionAlign="Left" RowStyle-HorizontalAlign="Left" Width="100%" DataKeyNames="PACKAGE_AFFILIATE_ID">
 <Columns> 
 <asp:TemplateField >
 <ItemTemplate >
 <asp:HiddenField ID="hdnpkgid" runat="server" Value='<%#Eval("PACKAGE_ID") %>' Visible="false"/>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <ItemTemplate >
 <asp:HiddenField ID="hdnpkgItemsid" runat="server" Value='<%#Eval("PACKAGE_ITEM_ID") %>' Visible="false"/>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:BoundField DataField="PACKAGE_ITEM" HeaderText="Package Item" HeaderStyle-Width="40%"/>
 <asp:BoundField DataField="AMOUNT" HeaderText="Amount" HeaderStyle-Width="10%"/>
<asp:TemplateField HeaderText="Quantity" HeaderStyle-Width="12%" > 
 <ItemTemplate >
 <asp:TextBox ID="txtQty" runat="server" MaxLength="12" Width="98%" ></asp:TextBox>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField HeaderText="Bill" HeaderStyle-Width="12%"> 
 <ItemTemplate>
 <asp:TextBox ID="txtBill" runat="server"  MaxLength="12" Width="98%"></asp:TextBox>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField HeaderText="Remarks" HeaderStyle-Width="25%"> 
 <ItemTemplate>
 <asp:TextBox ID="txtRemarks" runat="server" Width="98%"></asp:TextBox>
 </ItemTemplate>
 </asp:TemplateField> 
 </Columns>
 </asp:GridView>
</ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="TOTAL_PACKAGE_CHARGES" HeaderText="Total Package Rate" HeaderStyle-Width="10%"/> 
<asp:TemplateField Visible="false" >
 <ItemTemplate >
 <asp:HiddenField ID="hdnpackgid" runat="server" Value='<%#Eval("PACKAGE_ID") %>' Visible="false"/>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView> 
<%--  <asp:LinkButton ID="btnManualIndentation"  runat="server" OnClick="btnManualIndentation_Click"  CssClass="bluecontentbold" Text="Manual HealthCamp Bill Indentation"></asp:LinkButton>
 <asp:Label ID="lblManualIndentation" runat="server" CssClass="bluecontentbold"></asp:Label>--%>
 
 </td>
 </tr>

<tr class="headerContent">
 <td colspan="4">Health Camp Upload Files</td>
 </tr>
 <tr>
 <td colspan="4">
 <asp:Label ID="lblUPLOADEDFILES" runat="server" CssClass="bluecontentbold"></asp:Label>
 <br /> <asp:LinkButton ID="LbDownloadAll" Visible="false" Text="Download Consolidated File" runat="server" OnClick="LbDownloadAll_OnClick" CssClass="formbutton"></asp:LinkButton> <br /> 
 <asp:GridView CssClass="content" ID="GV_Accreditation" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" 
 CaptionAlign="Left" OnRowCommand="GV_Accreditation_RowCommand" >
 <Columns>
 <asp:BoundField DataField="UPLOADEDFILES" HeaderText="File Name" HeaderStyle-Width="25%" />
 <asp:BoundField DataField="REMARKS" HeaderText="Remarks" HeaderStyle-Width="50%" />
<asp:TemplateField HeaderText="Download" HeaderStyle-Width="25%"> 
 <ItemTemplate>
 <asp:LinkButton ID="lnkDownload" runat="server" CommandName="Download" CommandArgument='<%# Eval("UPLOADEDFILES")%>' Text="Download" ></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </td>
 </tr>


 <tr>
 <td colspan="4">
 <%--<asp:Button id="btnManualIndentation" runat="server" CssClass="formbutton" Text="Manual Indentation"  ></asp:Button> --%>

 <asp:Button ID="btnHidden" runat="Server" style="display:none" OnClick="btnHidden_Click" />
 </td>
 </tr>
 <tr>
 <td class="contentbold">Status<sup>*</sup></td>
 <td><asp:DropDownList ID="ddlStatus" runat="server" CssClass="content" ></asp:DropDownList>
 <asp:Label ID="lblStatus" runat="server" CssClass="bluecontentbold" Visible="false"/>
 </td>
 <td></td>
 <td></td>
 </tr>
  <tr>
 <td ><span class="contentbold">Payer Remarks</span> 
 <td colspan="3"><asp:Label ID="lblPayerRemarks" runat="server"></asp:Label><asp:TextBox ID="txtPayerRemarks" runat="server" TextMode="MultiLine" MaxLength="2000" Width="98%"></asp:TextBox>   
 </td>

 </tr>
 
 <tr>
 <td class="contentbold" style="width: 25%"><asp:Label ID="Label1" runat="server" CssClass="contentbold" Text="Provider Remarks"/></td>
 <td colspan="3">
 <asp:TextBox ID="txtProviderRemarks" runat="server" TextMode="MultiLine" MaxLength="2000" Width="98%"></asp:TextBox> 
 <asp:Label ID="lblProviderRemarks" runat="server"></asp:Label>
 </td>
 </tr>
 </table>
 <asp:Button id="btnReRequest" runat="server" CssClass="formbutton" Text="Re-Request" Visible="false" Width="120px" OnClick="btnReRequest_Click" ></asp:Button> 
<%-- <asp:Button id="btnValidate" runat="server" CssClass="formbutton" Text="Validate" Visible="false" Width="120px"></asp:Button>--%>
<asp:Button id="btnPayerSubmit" runat="server" CssClass="formbutton" Text="Submit" Visible="false" Width="120px" OnClientClick="return FormFieldValidate();" OnClick="btnPayerSubmit_Click"></asp:Button>
&nbsp;&nbsp;
<asp:Button ID="btnResubmit" runat="server" Text="Resubmit" CssClass="formbutton"  OnClick="btnResubmit_Click"/>
&nbsp;&nbsp;
<asp:Button ID="btnCacel" runat="server" Text="Cancel" CssClass="formbutton"  OnClientClick="return Confirmation('cancel');"/>
 &nbsp; <asp:Button runat="server" ID="btnUnlock" Text="Unlock" CssClass="formbutton" Visible="false" OnClick="btnUnlock_Click"/><asp:Label ID="LblLockedBy" runat="server" CssClass="bluecontentbold" Visible="false"/> &nbsp; 
 <asp:Label ID="lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
 <asp:HiddenField ID="hdnIndent" runat="server" /> 
  <asp:HiddenField ID="indentSession" runat="server" /> 
 <br />
 <asp:Panel ID="PanelCancel" runat="server" Style="display: none" CssClass="modalPopup">
 <div class="contents">
 <asp:Panel ID="Panel4" runat="server" CssClass="headerContent">
 Are You Sure to Cancel HealthCamp? 
 </asp:Panel> 
 Please Enter Cancellation Remarks: <br /><asp:TextBox ID="TxtCancelremarks" runat="server" Width="90%" MaxLength="500"></asp:TextBox>
 </div>
 <br /> 
 <div style="text-align: center;"> 
 <asp:Button ID="BtnCancelYes" runat="server" Text="OK" Width="80" CssClass="formbutton" OnClientClick="return validateCancel();" OnClick="BtnCancelYes_Click"/>&nbsp;&nbsp;
 <asp:Button ID="BtnCancelNo" runat="server" Width="80" Text="Cancel" CssClass="formbutton"/> 
 <input type="hidden" id="HidTarget" runat="server" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="HidTarget" BehaviorID="MPE2" 
 PopupControlID="PanelCancel" 
 CancelControlID="BtnCancelNo" PopupDragHandleControlID="Panel4" />
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="btnPayerSubmit"/> 
 <asp:PostBackTrigger ControlID="GV_Accreditation" />
 <asp:PostBackTrigger ControlID="LbDownloadAll" /> 
 </Triggers> 
 </asp:UpdatePanel>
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
<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Checking...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 </form>
</body>
</html>
