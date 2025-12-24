<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerMemberInfo.aspx.cs" Inherits="Payer_PayerMemberInfo" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Payer Member Information MultiView</title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link rel="stylesheet" type="text/css" href="../ddtabmenufiles/glowtabs.css" />
<script type="text/javascript" src="../hConnect/ajaxtabs/ajaxtabs.js"></script>
<script type="text/javascript">

var iframeids=["_ddajaxtabsiframe-countrydivcontainer"]

var iframehide="yes"

function resizeCaller() 
{
 var dyniframe=new Array()
 for (i=0; i<iframeids.length; i++)
 {
 if (document.getElementById)
 resizeIframe(iframeids[i])
 //reveal iframe for lower end browsers? (see var above):
 if ((document.all || document.getElementById) && iframehide=="no")
 {
 var tempobj=document.all? document.all[iframeids[i]] : document.getElementById(iframeids[i])
 tempobj.style.display="block"
 }
 }
}

function resizeIframe(frameid)
{
 
var currentfr=document.getElementById(frameid)

 if (currentfr && !window.opera)
 { 
 currentfr.style.display="block" 
 
 if (currentfr.contentDocument && currentfr.contentDocument.body.offsetHeight) //ns6 syntax
 {
 currentfr.height = currentfr.contentDocument.body.offsetHeight+FFextraHeight; 
 } 
 else if (currentfr.Document && currentfr.Document.body.scrollHeight)
 {
 currentfr.height = currentfr.Document.body.scrollHeight; 
 }
 
 }
 else
 {
 var ffheight=document.getElementsByTagName("iframe").item(0).contentDocument.body.offsetHeight;
 ffheight=ffheight+'px';
 document.getElementsByTagName("iframe").item(0).style.height=ffheight; 
 }
}

function readjustIframe(loadevt) 
{
 var crossevt=(window.event)? event : loadevt
 var iframeroot=(crossevt.currentTarget)? crossevt.currentTarget : crossevt.srcElement
 if (iframeroot)
 resizeIframe(iframeroot.id);
}

function loadintoIframe(iframeid, url)
{
 if (document.getElementById)
 document.getElementById(iframeid).src=url
 
}

if (window.addEventListener)
{
 window.addEventListener("load", resizeCaller, false) 
}
else if (window.attachEvent)
{
 window.attachEvent("onload", resizeCaller) 
 
 }
else
{
 window.onload=resizeCaller 
 }
 
 
 function ShowPopup()
 {
 var cus_name=document.getElementById('<%=LblMembName.ClientID%>').innerHTML;
 var status=document.getElementById('<%=LblMembStatus.ClientID%>').innerHTML; 
 if(status=='Active')
 {
 document.getElementById('<%=LblCusName.ClientID%>').innerHTML=" De-activate "+cus_name;
 }
 else
 {
  document.getElementById('<%=LblCusName.ClientID%>').innerHTML=" Activate "+cus_name;
 }
 $find('MPE1').show(); 
 return false;
 }
 
   function Remarksalert()
 {
     var remarks= document.getElementById('<%=TxtCancelremarks.ClientID%>').value; 
        if(remarks.length<1)
        {
           alert("Please Enter Remarks");
           document.getElementById('<%=TxtCancelremarks.ClientID%>').focus();
           return false;
        }
 }
 
</script>
 
</head>
<body ondragstart="return false" draggable="false" >
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <table style="width: 100%; text-align:left" class="contents" cellpadding="0" cellspacing="0">
 <tr >
 <td align="right">
 Welcome &nbsp;<asp:Label ID="LblUserName" runat="server" CssClass="bluecontent" ></asp:Label>
  &nbsp; &nbsp; <a href="../hConnect/Logout.aspx"> Log-Out</a></td>
 </tr>
<tr style="background-color:#f8f8ff; font-size:9px" >
<td class="glowingtabs" > 
<ul id="ddtabs2" >
<li><a href="MemberDemographic.aspx" rel="#iframe" class="selected" runat="server" id="a_demographic"><span>Member Info.</span></a></li>
<li><a href="MemberPolicy.aspx?memberid=<%=LblMembId.Text%>" rel="#iframe" ><span>Policy </span></a></li>
<li visible="false" style="display:none"><a href="MemberPreauth.aspx?memberid=<%=LblMembId.Text%>" rel="#iframe" ><span>Pre-Auth</span></a></li>
<li visible="false" style="display:none"><a href="MemberClaim.aspx?memberid=<%=LblMembId.Text%>" rel="#iframe" ><span>Claims</span></a></li>

<li id="a_ReImbursement" runat="server" visible="false"><a href="MemberClaimsReIm.aspx?memberid=<%=LblMembId.Text%>" rel="#iframe" ><span>Re-Imbursement</span></a></li>
<li ><a href="MemberDocs.aspx?memberid=<%=LblMembId.Text%>" rel="#iframe" ><span>Docs</span></a></li>
<li visible="false" style="display:none"><a href="MemberMedical.aspx?memberid=<%=LblMembId.Text%>" rel="#iframe" ><span>Medical Data</span></a></li>
<li visible="false" runat="server"><a href="MemberNominee.aspx?memberid=<%=LblMembId.Text%>" rel="#iframe"  ><span>Nominees</span></a></li>
<li visible="false" runat="server"><a href="MemberDependant.aspx?memberid=<%=LblMembId.Text%>" rel="#iframe" ><span>Dependants</span></a></li>
<li visible="false" runat="server"><a href="MemberPremium.aspx" rel="#iframe" runat="server" id="a_premium"><span>Premium</span></a></li>
<li><a id="a_ppnhome"   runat="server"><span> Home </span></a></li>
</ul>
 </td>
 </tr>
 <tr>
 <td>
 <table style="width: 100%;">
 <tr >
<td class="contentField">Member Name </td>
 <td> <asp:Label ID="LblMembName" runat="server"> <br /> </asp:Label><asp:Label ID="LblMembName_V" Visible="false" Font-Names="LT-ET-Ramya" runat="server"/> <a id="a_card" runat="server" target="_blank" >Create Card</a></td>
 <td class="contentField">Member Mobile </td>
 <td>
 <asp:Label ID="LblMembMob" runat="server"></asp:Label>
 </td>
</tr>
 <tr class="contentBack" style="display:none" >
 <td class="contentField" style="width:25%"><asp:Label ID="LblBranchZoneH" runat="server" >Branch Zone/Project Office</asp:Label></td>
 <td style="width:25%"><asp:Label ID="LblZone" runat="server"></asp:Label> </td>
 <td class="contentField" style="width:25%"> <asp:Label ID="LblBranchNameH" runat="server" >Branch Name/Circle</asp:Label></td>
 <td style="width:25%"> <asp:Label ID="LblBranch" runat="server"></asp:Label>
 </td>
 </tr> 
<tr>
 <td class="contentField">
 Member Id
 </td>
 <td><asp:Label ID="LblMembId" runat="server" CssClass="bluecontentbold"></asp:Label></td>
 <td class="contentField">
 Member Date of Birth </td>
 <td><asp:Label ID="LblDob" runat="server"></asp:Label></td>
  </tr>
 <tr class="contentBack">
 <td class="contentField">
 Member Gender </td>
 <td><asp:Label ID="LblGender" runat="server"></asp:Label>
</td>
 <td class="contentField">
 Member Photo ID Card </td>
 <td><asp:Label ID="LblIdcard" runat="server"></asp:Label></td>
 </tr>
 <tr runat="server" id="TR_EmpNPSNo" visible="false">
 <td class="contentField">
Main Member/ Employee National Pension Scheme No./ID</td>
 <td><asp:Label ID="LblNPSNo" runat="server"></asp:Label>
 </td>
 <td class="contentField">
Main Member Employee Grade </td>
 <td><asp:Label ID="LblEmpGrade" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" runat="server" id="TR_FamilyType" visible="false">
 <td class="contentField">
 Card Type </td>
 <td><asp:Label ID="LblCardType" runat="server"></asp:Label>
 </td>
 <td class="contentField">
Family Type </td>
 <td><asp:Label ID="LblfamilyType" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField">
 Policy No./URN No. </td>
 <td>
 <a id="LblPolNo" runat="server" target="_ddajaxtabsiframe-countrydivcontainer" ></a>

&nbsp;
     <asp:Button ID="BtnAdd" runat="server" Text="Add Dependent" CssClass="formbutton" Width="120px" OnClick="BtnAdd_Click" />
 </td>
 <td class="contentField" >
 Aadhar card no </td>
 <td ><asp:Label ID="lblAadharCardNo" runat="server"></asp:Label><asp:Label ID="LblPolPremium" runat="server" Visible ="false"></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 EId </td>
 <td ><asp:Label ID="lblEid" runat="server"></asp:Label>
 </td>
  <td class="contentField">
 Others</td>
 <td>
<asp:Label ID="lblOther" runat="server"></asp:Label>
 </td>
 </tr>
<tr>
 <td class="contentField" >
 Dependent Member Count </td>
 <td ><asp:Label ID="lblMemberCount" runat="server"></asp:Label>
 </td>
  <td class="contentField">
 </td>
 <td>
 </td>
 </tr>
 
 <tr class="contentBack" style="display:none">
 <td class="contentField">
 Policy Product/Insurance Co. </td>
 <td><asp:Label ID="LblPolType" runat="server"></asp:Label> / <asp:Label ID="lblinsurance" runat="server"></asp:Label>
 </td>
 <td class="contentField">
 Policy Sum Assured (Remaining Amount) </td>
 <td><asp:Label ID="LblPolSumAssured" runat="server" CssClass="bluecontentbold"></asp:Label>
 </td>
 </tr>
 <tr>

 <td class="contentField" style ="display:none">
 Member Type</td>
 <td style ="display:none"><asp:Label ID="LblmembType" runat="server"></asp:Label>
 </td>
 <td class="contentField" style="display:none">
 Member Status 
 </td>
 <td style="display:none">
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="LblMembStatus" runat="server" CssClass="bluecontentbold"></asp:Label> &nbsp; <asp:Button ID="BtnEnable" runat="server"   CssClass="formbutton" OnClientClick="ShowPopup();" /> 
 </contenttemplate>
 <Triggers>
 <asp:AsyncPostBackTrigger ControlID="BtnActiveYes" />
 </Triggers>
 </asp:UpdatePanel>
 </td>
 </tr>
  <tr class="contentBack" style="display:none">

 <td class="contentField">
 Preauth Asked Amount (Total Preauth Asked Amount)
 </td>
 <td>
 <asp:Label ID="LblPreauthAskedamt" runat="server" CssClass="bluecontentbold"></asp:Label>
 </td>
   <td class="contentField">
 Claimed Amount (Total Claimed Amount)</td>
 <td> <asp:Label ID="LblClaimedAmt" runat="server" CssClass="bluecontentbold"></asp:Label> </td>
 </tr>
 <tr style="display:none">
 <td class="contentField">
 #PreAuth (#Open)<asp:Label ID="LblTotalPreauth" runat="server" >/Total Preauth(#Open)</asp:Label> 
 </td>
 <td>
 <asp:Label ID="LblnoPreauth" runat="server" CssClass="bluecontentbold"></asp:Label>&nbsp;
      <asp:Button ID="BtnPreauth" runat="server" Text="New Preauth" CssClass="formbutton" Width="120px" OnClick="BtnPreauth_Click" Visible="false"/>
   </td>
 <td class="contentField">
 #Claims (#Open)<asp:Label ID="LblTotalClaim" runat="server" >/Total Claims (#Open)</asp:Label> </td>
 <td><asp:Label ID="LblnoClaim" runat="server" CssClass="bluecontentbold"></asp:Label>
 </td>
 </tr>
 
 <tr class="contentBack" id="Tr_Reimburseent" runat="server" style="display:none">
 <td class="contentField">
 #Re-Imbursement (#Open)</td>
 <td colspan="3">
 <asp:Label ID="LblnoReimbclaim" runat="server" CssClass="bluecontentbold"></asp:Label>&nbsp;
     <asp:Button ID="BtnIPClaim" runat="server" Text="New IP Claim" CssClass="formbutton" Width="120px" OnClick="BtnIPClaim_Click" Visible="false"/>&nbsp; 
     <asp:Button ID="BtnOpClaim" runat="server" Text="New OP Claim" CssClass="formbutton" Width="120px" OnClick="BtnOPClaim_Click" Visible="false"/> &nbsp; 
     <asp:Button ID="BtnSpecial" runat="server" Text="Special Claim" CssClass="formbutton" Width="120px" OnClick="BtnSpecial_Click" Visible="false"/>

  </td>
 
 </tr>
  </table>
  <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
 </td>
 </tr>
 <tr>
 <td >
 <div id="countrydivcontainer" style="width:100%;border-bottom: 1px solid #7e9fff; height:auto;margin-top:5px;" > 
 </div> 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Panel ID="PanelCancel" runat="server" Style="display:none;" BackColor="GhostWhite" CssClass="modalPopup" BorderWidth="1px">
 <div class="content">
  <asp:Panel ID="Panel4" runat="server"  CssClass="headerContent"> Are You Sure to <label id="LblCusName" runat="server" ></label> ?   
  <input type="hidden" runat ="server" id="HidTarget" /> 
  </asp:Panel><br /> 
  Please Enter Remarks: &nbsp;<asp:TextBox ID="TxtCancelremarks" runat="server" Width="300" MaxLength="500"></asp:TextBox>
  </div>
 <br /> 
  <div style="text-align: center;">  
  <asp:Button ID="BtnActiveYes" runat="server" CssClass="formbutton" OnClick="BtnActiveYes_Click" OnClientClick="return Remarksalert();" Text="OK" Width="80" />&nbsp;&nbsp;
  <asp:Button ID="BtnActiveNo" runat="server" Width="80" Text="Cancel" CssClass="formbutton"/> 
  </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground"  
  TargetControlID="HidTarget" BehaviorID="MPE1" 
  PopupControlID="PanelCancel"  
  CancelControlID="BtnActiveNo"  PopupDragHandleControlID="Panel4" X="300" Y="120" />  
  </contenttemplate>
 </asp:UpdatePanel>
 </td> 
 </tr>
 
 <script type="text/javascript">
var countries=new ddajaxtabs("ddtabs2", "countrydivcontainer")
countries.setpersist(false)
countries.setselectedClassTarget("link") 
countries.init()

</script>
 </table>
 </form>
</body>
</html>
