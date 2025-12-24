<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReferredAttendeeBulkUpload.aspx.cs" Inherits="CGHS_ReferredAttendeeBulkUpload" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Referred Attendee Bulk Upload</title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript">
function validateFields() 
{ 
 
if(document.getElementById("<%=FileUpload1.ClientID%>").value.length<3)      
{
alert("Please Select Upload File");
document.getElementById("<%=FileUpload1.ClientID%>").focus();
return false;
}
}
</script>
</head>


<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <table style="width:100%;" class="contents" >
 <tr class="headerContent" >
 <td colspan="4" >
<table  cellspacing="0" style="width:100%;" class="contents">

<tr >
<td style="width:40%">Referred Attendee Bulk Upload</td>
<td align="center" style="width:40%">
<asp:Button ID="btndownloadTemp" runat="server" Text="Download Template" OnClick="Onclick_btndownloadTemplate" CssClass="formbutton"/>
 </td>
 <td></td>
  <td></td>
</tr>
</table>
 </td> 
 </tr>
 <tr >
<td style="width:10%" class="contentField" >Upload Excel<sup>*</sup></td>
 <td style="width:20%"> 
 <asp:FileUpload ID="FileUpload1" runat="server" />
 </td>

 <td style="width:30%"> 
 <asp:Button ID="BTNUpdate" runat="server" Width="100px" Text="Upload" CssClass="formbutton" OnClick ="BTNUpdate_OnCLICK" OnClientClick="return validateFields();" />
</td>
 <td style="width:20%"> 
 </td>
 </tr>
 <tr>
<td  colspan="4">
<br />

 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </td>
 </tr>
  <tr>
<td  colspan="4">
<br />
 <asp:GridView ID="GVAttendee" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center"
 AutoGenerateColumns="False" OnRowCommand="GVAttendee_RowCommand" DataKeyNames="UPLOAD_ID">
 <HeaderStyle CssClass="gridheader1" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns> 
 <asp:BoundField DataField="ATTENDEESIZE" HeaderText="Total No Of Uploaded Attendees" />
 <asp:BoundField DataField="FILENAME" HeaderText="Uploaded Excel" />
 <asp:BoundField DataField="UPLOADEDBY" HeaderText="Uploaded By" />
 <asp:BoundField DataField="UPLOADTIME" HeaderText="Uploaded Date" />
 <asp:TemplateField HeaderText="Download" HeaderStyle-Width="25%"> 
 <ItemTemplate >
 <asp:LinkButton ID="lnkDownload" runat="server" CommandName="Download" CommandArgument='<%# Eval("UPLOAD_ID")%>' Text="Download" ></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 </asp:GridView>
 </td>
 </tr>
 
 <tr>
 <td colspan="4">
 <table style="width:100%;" id="Table1" runat="server">
 
 <tr class="headerContent"><td style="width:100%" colspan="4">Successful Bulk Upload Details</td>
 </tr>
  <tr >
 <td style="width:25%" class="contentField">
Total No of Successfully Attendees : 
 </td>
  <td style="width:10%" class="contentField" align="left">
    <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>  
<asp:Label ID="lblSuccessAttendees" runat="server"></asp:Label></contenttemplate>
 <Triggers> 
<asp:PostBackTrigger ControlID="BTNUpdate" /> 
 </Triggers>
 </asp:UpdatePanel> </td>
<td colspan="2" align="left"><asp:Button ID="btnSuccesFullAttendee" runat="server" Text="Download Total Successfully uploaded Attendees" OnClick="OnClick_btnSuccesFullAttendee" CssClass="formbutton"/>
  </td>
 </tr>
 </table>
 
 </td>
 </tr>
 <tr >
 <td colspan ="4">

<table style="width:100%;" id="trFailed" runat="server">
 
 <tr class="headerContent"><td style="width:100%" colspan="4">Failed Bulk Upload Details</td>
 </tr>
  <tr >
 <td style="width:20%" class="contentField">
Total No of Failed Attendees : 
 </td>
  <td style="width:10%" class="contentField">
    <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>  
<asp:Label ID="lblFailedAttendees" runat="server"></asp:Label></contenttemplate>
 <Triggers> 
<asp:PostBackTrigger ControlID="BTNUpdate" /> 
 </Triggers>
 </asp:UpdatePanel> </td>
<td colspan="2" align="left"><asp:Button ID="btnTotalfailedAttendees" runat="server" Text="Download Total Failed Attendees" OnClick="OnClick_btnTotalfailedAttendees" CssClass="formbutton"/>
  </td>
 </tr>
 </table>
 
</td>
</tr>
 <tr>
 <td colspan="4">
  <asp:GridView CssClass="content" ID="GVUpload" runat="server" Width="100%"  EnableViewState="false"
 AutoGenerateColumns="False" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" >
 
<Columns>
 
 <asp:BoundField DataField="Attendee Name" HeaderText="Attendee Name" />
 <asp:BoundField DataField="URN" HeaderText="URN" />
 <asp:BoundField DataField="Card Type" HeaderText="Card Type" />
 <asp:BoundField DataField="Card Number" HeaderText="Card Number"  />
 <asp:BoundField DataField="Contact no" HeaderText="Contact no" />
 <asp:BoundField DataField="Age" HeaderText="Age" />
 <asp:BoundField DataField="Gender" HeaderText="Gender" />
 <asp:BoundField DataField="Provisional Diagnosis" HeaderText="Provisional Diagnosis"  />
 <asp:BoundField DataField="Screening Doctor" HeaderText="Screening Doctor" />
 <asp:BoundField DataField="Referral Status" HeaderText="Referral Status" />
 <asp:BoundField DataField="Referred Hospital" HeaderText="Referred Hospital" />
 <asp:BoundField DataField="Zone" HeaderText="Zone"  />
 <asp:BoundField DataField="ADDRESS" HeaderText="Address" />
 <asp:BoundField DataField="Referred Date(dd/mm/yyyy)" HeaderText="Referred Date(dd/mm/yyyy)" />

 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>  
   
 
 </td>
 </tr>
 </table>
 <%--<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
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
 </ajaxToolkit:UpdatePanelAnimationExtender>--%> 
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
    </form>
</body>
</html>
