<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsValidationScoreCard.aspx.cs" Inherits="LabSync_ClaimsValidationScoreCard" EnableSessionState="ReadOnly" EnableViewState="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title>remedinet.com: Claims Validation Rules </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
  <link type="text/css" href="../Progress.css" rel="stylesheet" />
  <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
   <script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
 <style type="text/css">   
.orangecontent
{	font-family: verdana;
	font-size: 11px;
	color:#FF8040;	
	line-height:15px;
}
   </style>
   
<script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=150; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 }
 
 function validateFields() 
{
 document.getElementById('<%=BTNUpdate.ClientID%>').style.display='none';
setTimeout('ShowButton()',150000);
}
function ShowButton() 
{
document.getElementById('<%=BTNUpdate.ClientID%>').style.display='';
}

 </script>
 
</head>
<body ondragstart="return false" draggable="false" >
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
 <div style="width:100%;" class="headerContent">
  Auto-Validation Rule Engine ScoreCard 
   <asp:Label ID="LblPreAuthClaim" runat="server"></asp:Label>
 </div>
   <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <table style="width:100%;" class="contents" >
 <tr class="gridheader1">
 <td  colspan="4">
Membership and Policy Condition Validation
 </td>
 </tr>
 <tr class="headerContent2">
 <td style="width:25%;">
     Valid Member &amp; Policy</td>
 <td style="width:25%;">
     Remaining Sum Assured-Asked Amount</td>
 <td style="width:25%;">
     Open PreAuth</td>
 <td style="width:25%;">
     Open Claims</td>
 </tr>
 <tr>
 <td><asp:Label ID="LblMember_PolicyValid" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblRemainingSum" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblPreAuth" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblClaim" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td colspan="4">
 <asp:GridView CssClass="content" ID="GVRules" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" AllowPaging="false" >
 <Columns>
 
 <asp:BoundField DataField="RULEID" HeaderText="Rule ID" Visible="false" />
 <asp:BoundField DataField="RULENAME" HeaderText="Benefit-Rule" />
 <asp:BoundField DataField="ISCOVERAGE"  HeaderText="Premium Zone" />
 <asp:BoundField DataField="COMPARERULE" HeaderText="Provider Zone" />
 <asp:BoundField DataField="BASEVALUE" HeaderText="Co-Pay % (Network)" />
 <asp:BoundField DataField="BVPERCENT" HeaderText="Co-Pay % (Non Network)" />
 <asp:BoundField DataField="ISCOVERAGE"  HeaderText="Coverage" />
 <asp:BoundField DataField="COMPARERULE" HeaderText="Compare Rule" />
 <asp:BoundField DataField="BASEVALUE" HeaderText="Base Value" />
 <asp:BoundField DataField="BVPERCENT" HeaderText=" % " />
  <asp:BoundField DataField="BVABS"  HeaderText="Absolute Value" />
  <asp:BoundField DataField="WPRINCEPTION" HeaderText="Wait Period Inception (Days)" />
 <asp:BoundField DataField="WPR" HeaderText="Wait Period (Days)" />
  <asp:BoundField DataField="ASSESMENTREM"  HeaderText="Assessment Remarks" />
 </Columns> 
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left"/>
 </asp:GridView>
 </td>
 </tr>
<tr  class="gridheader1">
<td  colspan="4">
Treatment Billing Package Validation
 </td>
 </tr>
 <tr class="headerContent2">
 <td>
     Stay Duration (Days)</td>
 <td> Package Bill Difference</td>
 <td>Room Rent Charges/Day</td>
 <td>
     <asp:Label ID="lblICUCharges" runat="server" >ICU Charges/Day</asp:Label></td>
 </tr>
 <tr>
 <td><asp:Label ID="Lblstaydays" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblBillDiff" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblRoomRent" runat="server" ></asp:Label></td>
 <td><asp:Label ID="lblICUCharges1" runat="server" ></asp:Label></td>
 </tr>
 
 <tr class="headerContent2">
 <td><asp:Label ID="LblSurgeonFees" runat="server" >Surgeon Fees</asp:Label></td>
 <td><asp:Label ID="LblDocFees" runat="server" >Doctor Fees</asp:Label></td>
 <td><asp:Label ID="LblNursingCharges" runat="server" >Nursing Charges/Day</asp:Label></td>
 <td><asp:Label ID="LblPharmacy" runat="server" >Pharmacy Charges</asp:Label></td>
 </tr>
 <tr>
 <td><asp:Label ID="LblSurgeonFees1" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblDocFees1" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblNursingCharges1" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblPharmacy1" runat="server" ></asp:Label></td>
 </tr>
 <tr class="headerContent2">
 <td><asp:Label ID="LblInvestigation" runat="server" >Investigation/Lab Charges</asp:Label></td>
 <td><asp:Label ID="LblImplant" runat="server" >Implant Charges</asp:Label></td>
 <td><asp:Label ID="LblOT" runat="server" >OT Charges</asp:Label></td>
 <td><asp:Label ID="LblDialysis" runat="server" >Dialysis Charges</asp:Label></td>
 </tr>
 <tr>
 <td><asp:Label ID="LblInvestigation1" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblImplant1" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblOT1" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblDialysis1" runat="server" ></asp:Label></td>
 </tr>
 <tr  class="gridheader1">
<td  colspan="4">
Medical Condition Validation: Diagnosis and Treatment Relvance Validation
 </td>
 </tr>
 <tr>
 <td colspan="4">     <asp:Label ID="LblMedicalValidation" runat="server" ></asp:Label></td>
 </tr>
 <tr class="headerContent2">
 <td><asp:Label ID="LblHyper" runat="server" >PED - Hypertension</asp:Label></td>
 <td><asp:Label ID="LblDia" runat="server" >PED - Diabetic</asp:Label></td>
 <td><asp:Label ID="LblHeart" runat="server" >PED - Heart</asp:Label></td>
 <td><asp:Label ID="LblCOPD" runat="server" >PED - COPD</asp:Label></td>
 </tr>
 <tr>
 <td><asp:Label ID="LblHyper1" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblDia1" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblHeart1" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblCOPD1" runat="server" ></asp:Label></td>
 </tr>
 <tr class="headerContent2">
 <td><asp:Label ID="LblSTD" runat="server" >PED - S.T.D.</asp:Label></td>
 <td><asp:Label ID="LblAsthama" runat="server" >PED - Bronchail Asthama</asp:Label></td>
  <td><asp:Label ID="LblOtherPED" runat="server" >PED - Others</asp:Label></td>
 <td><asp:Label ID="LblAlcohol" runat="server" >Alcohol/Drugs History</asp:Label></td>

 </tr>
 <tr>
 <td><asp:Label ID="LblSTD1" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblAsthama1" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblOtherPED1" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblAlcohol1" runat="server" ></asp:Label></td>
 </tr>
 <tr   class="gridheader1">
 <td>Over All Assessment Score
 </td>
 <td colspan="3"> 
 Assessment Remarks
 </td>
 </tr>
 <tr>
 <td>
 <asp:Label ID="LblTotalScore" runat="server" ></asp:Label>
 </td>
 <td colspan="3"> 
 <asp:Label ID="LblAssessmentRemarks" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td colspan="4" >

 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>

 </td>
 </tr>
 </table>
  </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" />
 </Triggers>
 </asp:UpdatePanel> 
 <asp:Button ID="BTNUpdate" runat="server" Width="150px" Text="Recreate ScoreCard" CssClass="formbutton" OnClientClick="return validateFields();" OnClick="BTNUpdate_Click" />

<br />
<br />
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
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
    </form>
</body>
</html>
