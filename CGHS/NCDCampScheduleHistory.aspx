<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NCDCampScheduleHistory.aspx.cs" Inherits="LabSync_NCDCampScheduleHistory" ValidateRequest="false" EnableEventValidation="false"%>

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



</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.loca00tion!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server"> 
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 
 <div style="width:100%" class="headerContent"> Health Camp Schedule History: Ref ID:<asp:HyperLink ID="HyperLinkRefNo" runat="server" Width="18%" NavigateUrl=""></asp:HyperLink><%-- <asp:LinkButton ID="HyperLinkRefNo" Font-Underline="true" runat="server"   CssClass="bluecontentbold"></asp:LinkButton>--%>&nbsp;
 History Id: <asp:Label ID="lblHId" runat="server" ></asp:Label>
 <asp:Label ID="LBLHistoryId" runat="server" ></asp:Label> 
 </div>
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<ContentTemplate>
 <div>
 
 <asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center"
 AutoGenerateColumns="False" OnRowDataBound="HistoryGridView_RowDataBound" Visible="false">
 <HeaderStyle CssClass="gridheader1" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns>
 <asp:HyperLinkField DataTextField="HID" DataNavigateUrlFields="HID,refno"
 DataNavigateUrlFormatString="NCDCampScheduleHistory.aspx?refno={1}&HID={0}" HeaderText="History Id" />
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
 
                 <tr>
                    <td colspan="2">
                        <table>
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
                                <td>
                                    Disease</td>
                                <td>Cx</td>
                                <td>Br</td>
                                <td>Cx</td>
                                <td>Br</td>
                            </tr>
                            <tr>
                                <td class="headerContent">
                                    Ca
                                </td>
                                <td>
                                    <asp:Label ID="lblCA_CX_SCREENED" runat="server" Width="98%" value="0"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblCA_BR_SCREENED" runat="server" Width="98%" value="0"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblCA_CX_POSITIVE" runat="server" Width="98%" value="0"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblCA_BR_POSITIVE" runat="server" Width="98%" value="0"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td colspan="2">
                    </td>
                </tr>

<tr class="headerContent">
 <td colspan="4">Health Camp Upload Files</td>
 </tr>
 <tr>
 <td colspan="4">
 <asp:Label ID="lblUPLOADEDFILES" runat="server" CssClass="bluecontentbold"></asp:Label>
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
 &nbsp; <asp:Button runat="server" ID="btnUnlock" Text="Unlock" CssClass="formbutton" Visible="false" OnClick="btnUnlock_Click"/><asp:Label ID="LblLockedBy" runat="server" CssClass="bluecontentbold" Visible="false"/> &nbsp; 
 <asp:Label ID="lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
 <asp:HiddenField ID="hdnIndent" runat="server" /> 
 <asp:HiddenField ID="indentSession" runat="server" /> 
 <br />
 </contenttemplate>
 <Triggers>
 <asp:PostBackTrigger ControlID="GV_Accreditation" /> 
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
