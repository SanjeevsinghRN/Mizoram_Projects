<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MemberOnlineAccess.aspx.cs" Inherits="Payer_MemberOnlineAccess" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Payer Add/Update Member Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<link rel="stylesheet" type="text/css" href="../hConnect/ajaxtabs/tabcontent.css" />
<script type="text/javascript" src="../hConnect/ajaxtabs/tabcontent.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>
<script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1");
 cal1x.showNavigationDropdowns();
 </script>

<script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=100; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
</script>

 <script language="javascript" type="text/javascript">
 function ValidateDate()
 {
	var dt=document.getElementById('<%=txtdob.ClientID %>');    
    if(dt.value.length>0)
    {
    if (isDate1(dt.value)==false)
    {
	    dt.focus();
	    return false;
    }   
    }
    return true
 }
 
 function ValidateOtherReport()
{
 if(document.getElementById('<%=TxtApptId.ClientID%>').value.length<5)
 {
 alert("Please Enter a Valid Member ID !!");
 document.getElementById('<%=TxtApptId.ClientID%>').focus();
 return false;
 }
 else if(document.getElementById('<%=DdlTpa.ClientID%>').value.length<3)
 {
 alert("Please Select Payer/TPA !!");
 document.getElementById('<%=DdlTpa.ClientID%>').focus();
 return false;
 }
 else if(document.getElementById('<%=TxtPolicyNo.ClientID%>').value.length<3)
 {
 alert("Please Enter Policy No. !!");
 document.getElementById('<%=TxtPolicyNo.ClientID%>').focus();
 return false;
 }

 var dobdt=document.getElementById('<%=txtdob.ClientID %>');
if(dobdt.value.length<10)
{
 alert('Please Select Proper Member Date Of Birth !!');
 dobdt.focus();
 return false;
}
else
{
if (isDate1(dobdt.value)==false)
{
dobdt.focus();
return false;
}
}
 document.getElementById('<%=BtnShow.ClientID%>').style.display='none';
 setTimeout("document.getElementById('<%=BtnShow.ClientID%>').style.display=''",20000);
}
 </script>
</head>

<body ondragstart="return false" draggable="false"  onload="if(top.location!=document.location){parent.resizeCaller();}">

<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table style="width:100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr>
<td>
<table style="width:100%;">
<tr class="headerContent2">
<td style="width:20%">
Payer/TPA<sup>*</sup> 
</td>
 <td style="width:20%">
 Payer/TPA Member Id<sup>*</sup>
 </td>
 <td style="width:20%">
 Member Name</td>
 <td style="width:20%">
 Policy No.<sup>*</sup>
 </td>
 <td style="width:20%">
 Member Date of Birth<sup>*</sup>
 </td>
 
 </tr>
 <tr>
 <td>
 <asp:DropDownList ID="DdlTpa" runat="server" CssClass="content">
 </asp:DropDownList>
 </td>
 <td>
 <asp:TextBox ID="TxtApptId" runat="server" Width="96%" MaxLength="30"></asp:TextBox> 
 </td>
 
 <td>
 <asp:TextBox ID="Txtcustomer" runat="server" Width="96%" MaxLength="50"></asp:TextBox>
 </td>
 <td>
 <asp:TextBox ID="TxtPolicyNo" runat="server" Width="96%" MaxLength="50"></asp:TextBox>
 </td>
 <td>
 <input id="txtdob" runat="server" enableviewstate="true" maxlength="10" style="width: 100px" type="text" />
 <a id="anchor4x" onclick="cal1x.select(document.getElementById('<%=txtdob.ClientID%>'),'anchor4x','dd/MM/yyyy'); return false;"><img src="../images/calendar.jpg" id="IMG1" alt=""/></a>
  <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"></div> 
 </td>
 </tr>
 <tr>
 <td colspan="4" >
 <asp:Button ID="BtnShow" runat="server" Text="Find & Show Member Data" CssClass="formbutton"  Width="200px" OnClick="BtnShow_Click" OnClientClick="return ValidateOtherReport();"/>
 
 <br />

<br />
 </td>
 </tr>
</table>
</td>
</tr>

<tr>
<td style="height:400px; vertical-align:top;">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="Lblmsg2" runat="server" CssClass="bluecontentbold" ></asp:Label>
<table  id="Tab_MemberData" runat="server" visible="false" style="width:100%;" >
<tr>
 <td>
 <div style="width:100%; text-align:center" class="headerContent">Member Information</div><br />
 <table style="width: 100%;" class="contents">
 <tr >
<td class="contentField">Member Name </td>
 <td> <asp:Label ID="LblMembName" runat="server"></asp:Label> 
 </td>
 <td class="contentField">Member Mobile </td>
 <td><asp:Label ID="LblMembMob" runat="server"></asp:Label></td>
</tr>
 <tr class="contentBack">
 <td class="contentField" style="width:25%">Branch Zone </td>
 <td style="width:25%"><asp:Label ID="LblZone" runat="server"></asp:Label> </td>
 <td class="contentField" style="width:25%"> Branch Name </td>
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
 <tr>
 <td class="contentField">
 Policy No./Family Card No. </td>
 <td>
 <asp:Label ID="LblPolNo" runat="server"></asp:Label>
</td>
 <td class="contentField">
 Policy Premium </td>
 <td><asp:Label ID="LblPolPremium" runat="server"></asp:Label>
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
 <tr class="contentBack">
 <td class="contentField">
 Policy Type </td>
 <td><asp:Label ID="LblPolType" runat="server"></asp:Label>
 </td>
 <td class="contentField">
 Policy Sum Assured (Remaining Amount) </td>
 <td><asp:Label ID="LblPolSumAssured" runat="server" CssClass="bluecontentbold"></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField">
 Member Type</td>
 <td><asp:Label ID="LblmembType" runat="server"></asp:Label>
 </td>
 <td class="contentField">
 Claimed Amount (Total Claimed Amount)</td>
 <td> <asp:Label ID="LblClaimedAmt" runat="server" CssClass="bluecontentbold"></asp:Label> </td>
 </tr>
 <tr class="contentBack" id="TR_cardprint" runat="server" visible="false">
 <td class="contentField">
 Print Card Status</td>
 <td><asp:Label ID="lblprint" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </td>
 <td class="contentField">
 eCard Status </td>
 <td> <asp:Label ID="lblecard" runat="server" CssClass="bluecontentbold"></asp:Label> </td>
 </tr>
  <tr class="contentBack">
 <td class="contentField">
 Member Status </td>
 <td><asp:Label ID="LblMembStatus" runat="server" CssClass="bluecontentbold"></asp:Label>
 </td>
 <td class="contentField">
 Preauth Asked Amount (Total Preauth Asked Amount)
 </td>
 <td>
 <asp:Label ID="LblPreauthAskedamt" runat="server" CssClass="bluecontentbold"></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField">
 #PreAuth (#Open)<asp:Label ID="LblTotalPreauth" runat="server" >/Total Preauth(#Open)</asp:Label> 
 </td>
 <td>
 <asp:Label ID="LblnoPreauth" runat="server" CssClass="bluecontentbold"></asp:Label>
    </td>
 <td class="contentField">
 #Claims (#Open)<asp:Label ID="LblTotalClaim" runat="server" >/Total Claims (#Open)</asp:Label> </td>
 <td><asp:Label ID="LblnoClaim" runat="server" CssClass="bluecontentbold"></asp:Label>
 </td>
 </tr>
 
 <tr>
 <td class="contentField">
 #Re-Imbursement (#Open)</td>
 <td colspan="3">
 <asp:Label ID="LblnoReimbclaim" runat="server" CssClass="bluecontentbold"></asp:Label>&nbsp;
    
  </td>
 
 </tr>
  </table>
  <asp:Label ID="LblMsg1" runat="server" CssClass="bluecontentbold"></asp:Label>
 </td>
 </tr>
<tr style="height:300px; vertical-align:top" id="TR_PolicyInfo" runat="server">
<td>
<div style="width:100%; text-align:center" class="headerContent">Policy/Family Members and Claims Information</div><br />
 
 <ul id="searchtab" class="shadetabs" style="text-align:center; font-size:10px; ">
<li><a href="#"  rel="searchtab1">Policy Members</a></li><li><a href="#" rel="searchtab2">Preauth</a></li><li><a href="#" rel="searchtab3">Claims</a></li><li><a href="#" rel="searchtab4">Re-Imbursement</a></li><li><a href="#" rel="searchtab5">Premium</a></li></ul>

<div style="border:1px solid gray; width:99%; margin-bottom: 1em; padding: 5px; " class="contents">
 <table style="width:100%" > <tr><td>  
 <div id="searchtab1" class="tabcontent" >

 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>  
 <asp:GridView CssClass="content" ID="GVPolicyMember" runat="server" Width="100%" AutoGenerateColumns="False" DataKeyNames="MEMBERID"
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" OnRowCommand="GVPolicyMember_OnRowCommand" OnRowDataBound="GVPolicyMember_RowDataBound">
 <Columns>
 <asp:BoundField DataField="MEMBERID" HeaderText="Member Id" />
 <asp:BoundField DataField="MEMBERNAME" HeaderText="Member" />
 <asp:BoundField DataField="MEMB_MOB" HeaderText="Mobile"  />
 <asp:BoundField DataField="BRANCHZONE" HeaderText="Zone"/>
 <asp:BoundField DataField="BRANCHNAME" HeaderText="Payer Branch"  />
 <asp:BoundField DataField="CLAIMAMT" HeaderText="Claimed Amt." />
 <asp:BoundField DataField="STATUS" HeaderText="Status">
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:ButtonField  CommandName="Print" Text="Print Card" HeaderText="Print Card"  ButtonType="Link"/>
 <asp:ButtonField  CommandName="SMS" Text="SMS Card" HeaderText="SMS Card"  ButtonType=" Link" /> 
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
  
 </div>
 
 <div id="searchtab2" class="tabcontent" >
 <asp:Label ID="Label1" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="GVPreAuth" runat="server" Width="100%" AutoGenerateColumns="False" 
 AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" >
 <Columns>
  <asp:BoundField DataField="REFNO" HeaderText="Ref Id" />
 <asp:BoundField DataField="PR_NAME" HeaderText="Patient" />
 <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" />
 <asp:BoundField DataField="TPAZONE" HeaderText="Zone" />
 <asp:BoundField DataField="PR_TPAID" HeaderText="Patient Payer Id" />
 <asp:BoundField DataField="TREATMENTCOST" HeaderText="Bill Amt." />
 <asp:BoundField DataField="TOTALAPPAMOUNT" HeaderText="App. Amt." />
 <asp:BoundField DataField="PREAUTHSTATUS" HeaderText="Status" >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField DataField="DATETIME" HeaderText="Submit Time" />
 <asp:BoundField DataField="AUTHORIZEDTIME" HeaderText="Process Time" />
 <asp:BoundField DataField="APPROVEDBY" HeaderText="Processed By"  Visible="false"/>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>   
 </div>
 
 <div id="searchtab3" class="tabcontent" > 
 <asp:Label ID="Label2" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="GVClaim" runat="server" Width="100%" DataKeyNames="REFNO"  
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 <asp:BoundField DataField="REFNO" HeaderText="Ref Id" />
 <asp:BoundField DataField="PR_NAME" HeaderText="Patient" />
 <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" />
 <asp:BoundField DataField="TPAZONE" HeaderText="Zone" />
 <asp:BoundField DataField="PR_TPAID" HeaderText="Patient Payer Id" />
 <asp:BoundField DataField="BILLTOT" HeaderText="Bill Amt." />
 <asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="App. Amt." />
 <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Status" >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField> 
 <asp:BoundField DataField="CLAIMSUBTIME" HeaderText="Submit Time" />
 <asp:BoundField DataField="CLAIMPROTIME" HeaderText="Process Time" />
 <asp:BoundField DataField="CLAIMAPPROVER" HeaderText="Processed By" Visible="false" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>   
 </div>
 
 <div id="searchtab4" class="tabcontent" >
 
 <asp:Label ID="Label3" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 <asp:GridView CssClass="content" ID="GVReimburse" runat="server" Width="100%" AutoGenerateColumns="False" 
 AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 <asp:BoundField DataField="REFNO" HeaderText="Ref Id" />
 <asp:BoundField DataField="PR_NAME" HeaderText="Patient" />
 <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" />
 <asp:BoundField DataField="TPAZONE" HeaderText="Zone" />
 <asp:BoundField DataField="PR_TPAID" HeaderText="Patient Payer Id" />
 <asp:BoundField DataField="TREATMENTCOST" HeaderText="Bill Amt." />
 <asp:BoundField DataField="APPAMOUNT" HeaderText="App. Amt." />
  <asp:BoundField DataField="APPAMOUNT" HeaderText="Paid Amt." />
 <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Status" >
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField> 
 <asp:BoundField DataField="CLAIMSUBTIME" HeaderText="Submit Time" />
 <asp:BoundField DataField="CLAIMPROTIME" HeaderText="Process Time" />
 <asp:BoundField DataField="APPROVEDBY" HeaderText="Processed By" Visible="false" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>   
 </div> 
 <div id="searchtab5" class="tabcontent" >
 <table style="width:100%">
 <tr>
 <td>
 <asp:Label ID="LBLMessage" runat="server" CssClass="bluecontentbold" ></asp:Label> 
 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:GridView CssClass="content" ID="GVPremium" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="false" OnRowCommand="GVPremium_OnRowCommand">
 <Columns>
 <asp:BoundField DataField="PREM_AMT" HeaderText="Premium Amt."  />
 <asp:BoundField DataField="PREM_DATE" HeaderText="Payment Date"  />
 <asp:BoundField DataField="PAY_METHOD" HeaderText="Payment Method"  />
 <asp:BoundField DataField="CHEQUENO" HeaderText="Cheque/EFT No./ Card No."  />
 <asp:BoundField DataField="MICR" HeaderText="Cheque MICR/ Bank IFSC Code" />
 <asp:BoundField DataField="CARDEXPIRY" HeaderText="Card Expiry Date"  />
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Bank Name"  />
 <asp:TemplateField HeaderText="Receipt"> 
 <ItemTemplate> 
 <asp:LinkButton ID="LBReceipt" runat="server" Text="Receipt" CommandName="Receipt" CommandArgument='<%# Eval("TRANSACTIONID")%>'></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView> 
 </contenttemplate>  
 </asp:UpdatePanel> 
 </td>
 </tr>
 </table>

 </div>
  </td></tr> </table>
 
 </div>
 
 
 </td>
</tr>
</table>


 
 <asp:Panel ID="Panel1" runat="server" Style="display: none" CssClass="modalPopup"  Width="40%" >
 <div class="contents">
 <asp:Panel ID="Panel2" runat="server"  CssClass="headerContent">
 
 </asp:Panel> 
 <table style="width:100%; text-align:left" class="content">
 <tr class="headerContent">
 <td style="width:30%">Printer Type</td>
 <td style="width:30%">Print Mode</td>
 </tr>
  <tr>
 <td style="width:30%">
  <asp:RadioButtonList ID="rbtPrinter" runat="server" TextAlign="right" RepeatDirection="Horizontal">
    <asp:ListItem Selected="True" Value="D" Text="Duplex"></asp:ListItem>
    <asp:ListItem Value="O" Text="Other"></asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td style="width:30%">
  <asp:RadioButtonList ID="rbtMode" runat="server"  TextAlign="right" RepeatDirection="Horizontal">
    <asp:ListItem Selected="True" Value="F" Text="Front Side"></asp:ListItem>
    <asp:ListItem Value="B" Text="Back Side"></asp:ListItem>
    <asp:ListItem Value="BO" Text="Both"></asp:ListItem>
 </asp:RadioButtonList>
 </td>
 </tr>
  <tr>
 <td colspan="2">
 <asp:Button ID="btnPrintCard" runat="server" Text="Print" Width="120px" CssClass="formbutton"  OnClick="btnPrintCard_Click" />
 <asp:Button ID="btnPrintCancel" runat="server" Width="120px" Text="Cancel" CssClass="formbutton"/> 

 </td>
 </tr>
  </table>
 </div>
  <input type="hidden" id="Hidden1" runat="server" /> 
 </asp:Panel>
  <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="Hidden1" BehaviorID="MyMPE"  PopupControlID="Panel1"  X="100" Y="100" CancelControlID="btnPrintCancel"
 PopupDragHandleControlID="Panel2" />
 
</td>
</tr>
</table>
</contenttemplate> 
 <Triggers>
 <asp:PostBackTrigger ControlID="BtnShow" />
 <asp:PostBackTrigger ControlID="GVPolicyMember" />
 <asp:PostBackTrigger ControlID="btnPrintCard" />
 <asp:PostBackTrigger ControlID="btnPrintCancel" />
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
 <div class="header">Searching...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
 
<script type="text/javascript">

var myprofile=new ddtabcontent("searchtab")
myprofile.setpersist(false)
myprofile.setselectedClassTarget("link") 
myprofile.init()

</script>
</form>
</body>
</html>
