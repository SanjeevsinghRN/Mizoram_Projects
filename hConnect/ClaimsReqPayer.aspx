<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimsReqPayer.aspx.cs" Inherits="CGHS_CGHS_AuthorizationReq" EnableEventValidation="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title> MSHCS : Claims Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link rel="StyleSheet" href="../calendar.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../HISClientValidate1.js"></script>
 <script type="text/javascript" language="javascript" src="../ClaimReImbVal.js"></script>
<script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = ''; 
 var x=400;
 var y=document.body.scrollHeight-100;
 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 

function FinalValidation()
{ 
                                                                                                                                                                                                                                                                            
var capdetails=new Array("<%=txtroomrent.ClientID %>","<%=TxtICUCap.ClientID %>","<%=Text2.ClientID %>","<%=Text3.ClientID %>","<%=TxtSurgeonChargesCAP.ClientID %>","<%=TxtAnesthesiaCAP.ClientID %>","<%=txtexpenCAP.ClientID %>","<%=txtdocfee.ClientID %>","<%=TxtOthercaps.ClientID %>","<%=TxtDurationCAP.ClientID %>","<%=TxtOTPackageCAP.ClientID %>","<%=TxtAsstSurgeonCAP.ClientID %>" );  
for(var i=0;i<capdetails.length;i=i+1)
{
if(document.getElementById(capdetails[i]))
{
if(document.getElementById(capdetails[i]).value.length>1)
{
if(!parseInt(document.getElementById(capdetails[i]).value,10))
{
alert("Please Enter Payer/TPA CAP Details value in Number !! ");
document.getElementById(capdetails[i]).focus();    
return false;
}
}
}
}

if(document.getElementById('<%=ddlstatus.ClientID %>'))
{
var status=document.getElementById('<%=ddlstatus.ClientID %>').value;
if(status=="Select Status")
{
alert("Please Select Status !!");
document.getElementById('<%=ddlstatus.ClientID %>').focus();
return false;
} 
if(document.getElementById('<%=txtappamount.ClientID %>'))
{
if (status == "APPROVED")
{ 
var appamt=document.getElementById('<%=txtappamount.ClientID %>').value;
if(appamt.length<1)
{
alert('Please enter approved amount !!'); 
document.getElementById('<%=txtappamount.ClientID %>').focus(); 
return false; 
}
else
{
if(parseInt(appamt)<1)
{
alert('Approved/Enhanced Amount should be greater than 0 !!'); 
document.getElementById('<%=txtappamount.ClientID %>').focus(); 
return false;
} 
}
}
} 

if(document.getElementById("<%=txtappamount.ClientID %>"))
{
if(document.getElementById("<%=txtappamount.ClientID %>").value.length>1)
{
if(!parseInt(document.getElementById("<%=txtappamount.ClientID %>").value,10))
{
alert("Please Enter Approved Amount value in Number !! ");
document.getElementById("<%=txtappamount.ClientID %>").focus();    
return false;
}
}

var trtcost=document.getElementById('<%=txttcost.ClientID%>').innerHTML;
if(parseInt(appamt)>parseInt(trtcost))
{
alert("Approved Amount Cannot Exceed The Requested Amount !");
document.getElementById('<%=txtappamount.ClientID%>').focus();
return false;
}

if(document.getElementById('<%=HidClaimType.ClientID %>').value!="SP")
{
if(document.getElementById('<%=TR_BalanceSumAssured.ClientID %>'))
 {
    var rem_amount= document.getElementById('<%=TxtHidRemAmt.ClientID %>').value;
    
    rem_amount=parseInt(rem_amount,10)+parseInt(trtcost,10);
    if(parseInt(appamt,10)>parseInt(rem_amount,10))
    {
     alert("Approved Amount Cannot Exceed The Remaining Sum Assured !!");
     document.getElementById('<%=txtappamount.ClientID%>').focus();
     return false;
    } 
     var Member_PolicyValid=document.getElementById('<%=LblMember_PolicyValid.ClientID%>').innerHTML;
    if(Member_PolicyValid.search("No")>=0||Member_PolicyValid.search("Expired")>=0)
    {
     alert("You Cannot Approve This Case as Member is Invalid or Policy Expired !!");
     document.getElementById('<%=ddlstatus.ClientID%>').focus();
     return false;
    }
 }
 }
 
}
}
else if(document.getElementById('<%=DropDownList1.ClientID %>')) // ED
{

var status=document.getElementById('<%=DropDownList1.ClientID %>').value;
if(status=="Select Status")
{
alert("Please Select Status !!");
document.getElementById('<%=DropDownList1.ClientID %>').focus();
return false;
} 
if(document.getElementById('<%=TextBox2.ClientID %>'))
{
if (status == "APPROVED")
{ 
appamt=document.getElementById('<%=TextBox2.ClientID %>').value;
if(appamt.length<1)
{
alert('Please enter approved amount !!'); 
document.getElementById('<%=TextBox2.ClientID %>').focus(); 
return false; 
}
else
{
if(parseInt(appamt)<1)
{
alert('Approved/Enhanced Amount should be greater than 0 !!'); 
document.getElementById('<%=TextBox2.ClientID %>').focus(); 
return false;
} 
}

var trtcost=document.getElementById('<%=txttcost.ClientID%>').innerHTML;
if(parseInt(appamt)>parseInt(trtcost))
{
alert("Approved Amount Cannot Exceed The Requested Amount !");
document.getElementById('<%=TextBox2.ClientID%>').focus();
return false;
}

if(document.getElementById('<%=HidClaimType.ClientID %>').value!="SP")
{
if(document.getElementById('<%=TR_BalanceSumAssured.ClientID %>'))
 {
    var rem_amount= document.getElementById('<%=TxtHidRemAmt.ClientID %>').value;
    var apvr_appamt=document.getElementById('<%=txtappamount.ClientID %>').value;
    rem_amount=parseInt(rem_amount,10)+parseInt(apvr_appamt,10);
    if(parseInt(appamt,10)>parseInt(rem_amount,10))
    {
     alert("Approved Amount Cannot Exceed The Remaining Sum Assured !!");
     document.getElementById('<%=TextBox2.ClientID%>').focus();
     return false;
    } 
     var Member_PolicyValid=document.getElementById('<%=LblMember_PolicyValid.ClientID%>').innerHTML;
    if(Member_PolicyValid.search("No")>=0||Member_PolicyValid.search("Expired")>=0)
    {
     alert("You Cannot Approve This Case as Member is Invalid or Policy Expired !!");
     document.getElementById('<%=DropDownList1.ClientID%>').focus();
     return false;
    }
 }
 }


}
} 

}

document.getElementById('<%=BtnSubmit.ClientID%>').style.display='none';
onUpdating(); 
} 

function validate(thisObject) 
{
var input = thisObject.value;	 
if(input.length > 0) 
{
document.getElementById('<%=txtappinwords.ClientID%>').value=convert(input);	 
}
else
{
document.getElementById('<%=txtappinwords.ClientID%>').value ="";
}
}

function validate1(thisObject1) 
{
var input1 = thisObject1.value;	 
if(input1.length > 0) 
{
document.getElementById('<%=Text1.ClientID%>').value=convert(input1);	 
}
else
{
document.getElementById('<%=Text1.ClientID%>').value ="";
}
}


function ValidateAuthAmnt()
{
if(document.getElementById('<%=txtappamount.ClientID %>'))
{
var trtcost=document.getElementById('<%=txttcost.ClientID%>').innerHTML;
var authamnt=document.getElementById('<%=txtappamount.ClientID%>').value;
if(parseInt(authamnt)>parseInt(trtcost))
{
alert("Approved Amount Cannot Exceed The Requested Amount !");
document.getElementById('<%=txtappamount.ClientID%>').focus();
return false;
}
else
{
return true;
}
} 
}

function enablebutton()
{
CounterStart--; 
if(CounterStart <= 0) 
{	
document.getElementById('<%=BtnSubmit.ClientID%>').style.display='';
}
else 
{setTimeout('enablebutton()',1000);}
} 

function validateRemarks()
{
if(document.getElementById('<%=TxtValidation.ClientID %>').value.length<5)
{
alert("Please Enter Claims Validation Remarks !!");
document.getElementById('<%=TxtValidation.ClientID %>').focus(); 
return false;
} 
}
 </script>
</head>

<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<center>
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table width="100%" style="text-align:left" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr align="right" >
 <td colspan="2"> <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label>
 <input type="hidden" runat="server" id="HidClaimType" /> 
 </td>
 <td colspan="2" >
 <a id="a_ViewClaims" runat="server" target="_blank" class="headerContent" visible="false">Previous Claims</a>

 </td>
 </tr>
 <tr >
 <td colspan="4" align="center">
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Please Wait...Your Response is Submitting...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
  <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
<contenttemplate>
 <asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center" OnRowDataBound="HistoryGridView_RowDataBound"
 AutoGenerateColumns="False">
 <HeaderStyle CssClass="headerContent" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns> 
 <asp:HyperLinkField DataTextField="HID" DataNavigateUrlFields="HID,refno,claimtype"
 DataNavigateUrlFormatString="ClaimsHistory.aspx?ctype={2}&refno={1}&HID={0}"
 HeaderText="History Id" />
 <asp:BoundField DataField="CUS_REQUEST" HeaderText="Request" />
 <asp:BoundField DataField="TPARESPONSE" HeaderText="Payer Response" />
 <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Claim Status" />
 <asp:BoundField DataField="DATETIME" HeaderText="Submission Time" />
 <asp:BoundField DataField="AUTHORIZEDTIME" HeaderText="Process Time" />
 <asp:BoundField DataField="TOTALAPPAMOUNT" HeaderText="App. Amt." />
 <asp:BoundField DataField="approvedby" HeaderText="Processed By" />
  <asp:TemplateField HeaderText="Letter"> 
 <ItemTemplate>
 <asp:LinkButton ID="LBApprovalLetter" runat="server" Text="View" OnClick="LBApprovalLetter_Click"></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 </asp:GridView> 
  </contenttemplate>
 </asp:UpdatePanel>
 </td>
 </tr>
<tr>
<td colspan="4" class="headerContent" >
Patient/Member Information
</td>
</tr>
<tr class="contentBack">
<td class="contentField" style="width:25%" >
Patient Name</td>
<td style="width:25%">
 <asp:Label ID="txtpname" runat="server" ></asp:Label></td>
<td class="contentField" style="width:25%">
 Employer/Corporate 
</td>
<td style="width:25%">
<asp:Label ID="txtcorporate" runat="server" ></asp:Label>
</td>
</tr>
<tr>
<td class="contentField" >
Age</td>
<td ><asp:Label ID="txtage" runat="server" ></asp:Label>
&nbsp; &nbsp;&nbsp; 
<span class="contentField">Sex</span>&nbsp;&nbsp;<asp:Label ID="ddlsex" runat="server" ></asp:Label>
</td>
<td class="contentField" >
Employee/ Primary Policy Holder
</td>
<td ><asp:Label ID="txtEmpName" runat="server" ></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentField" >
 Payer/TPA/CGHS/ECHS</td>
<td ><asp:Label ID="LblProvider" runat="server" ></asp:Label>

</td>
<td class="contentField">
 Payer/TPA/ECHS/CGHS Zone</td>
<td ><asp:Label ID="DDLtpaZone" runat="server" ></asp:Label> 
</td>
</tr>
<tr>
<td class="contentField">
 Payer/TPA/CGHS/ECHS Id 
</td>
<td><asp:Label ID="txttpaid" runat="server" ></asp:Label>
</td>
<td class="contentField" >
 Policy No./ Family Card No. </td>
<td ><asp:Label ID="txtpolno" runat="server" ></asp:Label>
</td>

</tr>
<tr class="contentBack">
<td class="contentField"><asp:Label ID="LblTokenVal" runat="server"></asp:Label> Card Validity
 </td>
<td ><asp:Label ID="TxtCGHSCardValidity" runat="server" ></asp:Label>
</td>
<td class="contentField" >
Employee ID
</td>
<td >
<asp:Label ID="txtEmpID" runat="server" ></asp:Label></td>
</tr>
<tr>
<td class="contentField" >
Mobile No.</td>
<td ><asp:Label ID="txtmobile" runat="server" ></asp:Label>
</td>
<td class="contentField">
Relation with Primary Member
</td>
<td ><asp:Label ID="txtrelation" runat="server" ></asp:Label>
</td>
</tr>
<tr>
<td class="contentField" >
LandLine Phone No.</td>
<td><asp:Label ID="TxtPhone" runat="server" ></asp:Label></td>
<td class="contentField" >
 Policy Product/Card Type 
</td>
<td ><asp:Label ID="txtcardtype" runat="server" ></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentField" >
 Patient IP No.</td>
 <td ><asp:Label ID="TXTIPNum" runat="server" ></asp:Label>
 </td>
<td></td>
<td></td>
</tr>

<tr id="TR_familyType" runat="server"  >
  <td class="contentField">
 Family Type</td>
  <td>
  <asp:Label ID="DdlFamilyType" runat="server"></asp:Label>
  </td>
  <td class="contentField">
 Family Card Type</td>
  <td>
  <asp:Label ID="DdlFamilyCardType" runat="server"></asp:Label>
  </td>
 </tr>
 <tr  id="TR_Village" runat="server">
  <td class="contentField">
 Village</td>
  <td>
  <asp:Label ID="DdlVillage" runat="server"></asp:Label>
  </td>
  <td class="contentField">
  </td>
  <td>
  </td>
 </tr>
<tr>
<td class="contentField">
Address</td>
<td><asp:Label ID="txtaddr" runat="server" ></asp:Label>
</td>
<td class="contentField" >
E-Mail</td>
<td ><asp:Label ID="txtmail" runat="server" ></asp:Label>
</td>
</tr>

<tr class="contentBack">
<td class="contentField" >
City</td>
<td ><asp:Label ID="CityTB" runat="server" ></asp:Label>
</td>
<td class="contentField" >
Postal Code</td>
<td ><asp:Label ID="PostalCodeTB" runat="server" ></asp:Label>
</td>
</tr>
<tr>
<td class="contentField" >
Country</td>
<td ><asp:Label ID="CountryTB" runat="server" ></asp:Label>
</td>
<td class="contentField" >
 Insurance Company </td>
 <td ><asp:Label ID="lblInsComp" runat="server" ></asp:Label>
 </td> 
</tr>
<tr class="contentBack">
 <td class="contentField">
 Hospital/Lab/Clinic Name</td>
 <td><asp:Label ID="TxtHospName" runat="server" ></asp:Label>
 </td>
 <td class="contentField">
 Hospital/Lab/Clinic Phone No.
 </td>
 <td><asp:Label ID="TxtProviderPhone" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
<td class="contentField" >
 Hospital/Lab/Clinic Address</td>
<td ><asp:Label ID="txthospadd" runat="server" ></asp:Label>
</td>
<td class="contentField" >
 Hospital/Lab/Clinic City </td>
 <td > <asp:Label ID="txthospcity" runat="server" ></asp:Label>
 </td> 
</tr>

<tr class="contentBack">
<td class="contentField" >
 Hospital/Lab/Clinic Reg. No.</td>
<td >
<asp:Label ID="LblHospRegno" runat="server" /></td>
<td class="contentField" >
 Hospital/Lab/Clinic Size (No. of Beds)</td>
 <td ><asp:Label ID="LblHospSize" runat="server" />
 </td> 
</tr>
<tr >
<td class="contentField" >
 Customer's Bank Name</td>
<td ><asp:Label ID="txtbankname" runat="server" ></asp:Label></td>
<td class="contentField" >
 Bank IFSC Code </td>
 <td > <asp:Label ID="txtbankmicr" runat="server" ></asp:Label>
 </td> 
</tr>
<tr class="contentBack">
 <td class="contentField">
 Customer Bank A/C No.</td>
 <td><asp:Label ID="txtbankac" runat="server" ></asp:Label>
 </td>
 <td class="contentField">
 Bank Branch City 
 </td>
 <td><asp:Label ID="txtbankcity" runat="server" ></asp:Label>
 </td>
 </tr>
<tr>
 <td class="headerContent" colspan="4" >
 Patient Medical Details 
 </td>
</tr>
<tr class="contentBack">
<td class="contentField">
 Chief Complaints/ Admission Ailment
</td>
<td colspan="3"><asp:Label ID="txtailment" runat="server" ></asp:Label>
</td>
</tr>
<tr  id="TRVisitType" runat="server" visible="false">
<td class="contentField">
 Visit Type
</td>
<td colspan="3"><asp:Label ID="LblVisitType" runat="server" ></asp:Label> 
</td>
</tr>
<tr>
 <td class="headerContent" colspan="4" >
 Patient Medical History
 </td>
</tr>
<tr class="contentBack">
<td class="contentField">
Duration of Present Ailment
</td>
<td colspan="3"><asp:Label ID="txtdofpail" runat="server" ></asp:Label>
</td>
</tr>
<tr>
<td class="contentField">
Earlier History of Present Ailment
</td>
<td colspan="3"><asp:Label ID="txtehistory" runat="server" ></asp:Label>
</td>
</tr>
<tr class="contentBack">
<td class="contentField">
Relevant Clinical Findings
</td>
<td colspan="3"><asp:Label ID="txtcfinding" runat="server" ></asp:Label>
</td>
</tr>
<tr>
 <td class="contentField">
 Whether Present Ailment is a Complication of any Chronic/
 Pre-Existing Disease/
 Operation
 </td>
 <td colspan="3"><asp:Label ID="TxtComplication" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR_dueAlcohol" runat="server">
<td class="contentField">
Whether present illness is due to 
</td>
<td colspan="3" >
  <asp:CheckBoxList ID="CBLIllnessReasons" runat="server" RepeatDirection="Horizontal" Enabled="false">
  </asp:CheckBoxList>
</td>
</tr>
<tr class="headerContent" id="TR_provdiag" runat="server">
 <td colspan="3" >
 Provisional Diagnosis
 </td>
 <td>ICD Code</td>
</tr>
<tr id="TR_provdiag1" runat="server">
<td colspan="3" ><asp:Label ID="txtpdiagnosis1" runat="server" ></asp:Label>
</td>
<td><asp:Label ID="TxtICD1" runat="server" ></asp:Label></td>
</tr>
<tr class="headerContent" id="TR_provdiag2" runat="server">
 <td colspan="3" >
 Differential/Final  Diagnosis
 </td>
 <td>ICD Code</td>
</tr>
<tr id="TR_provdiag3" runat="server">
<td colspan="3"><asp:Label ID="txtpdiagnosis2" runat="server" ></asp:Label>
</td>
<td><asp:Label ID="TxtICD2" runat="server" ></asp:Label>
</td>
</tr>

<tr class="headerContent" id="TR_TreatmentLine" runat="server">
 <td colspan="3" >
Line of Treatment
 </td>
 <td>ICD 10 PCS Code</td>
</tr>
<tr class="contentBack" id="TR_TreatmentLine1" runat="server">
<td class="contentField">
 Investigations
</td>
<td colspan="2"><asp:Label ID="txtinvest" runat="server" ></asp:Label>
</td>
<td><asp:Label ID="TxtCPT1" runat="server" ></asp:Label>
</td>
</tr>
<tr id="TR_TreatmentLine2" runat="server">
<td class="contentField">
 Intensive Care
</td>
<td colspan="2"><asp:Label ID="txtintensive" runat="server" ></asp:Label>
</td>
<td><asp:Label ID="TxtCPT2" runat="server" ></asp:Label></td>
</tr>
<tr class="contentBack" id="TR_TreatmentLine3" runat="server">
<td class="contentField">
 Medical Management
</td>
<td colspan="2"><asp:Label ID="txtmedical" runat="server" ></asp:Label>
</td>
<td><asp:Label ID="TxtCPT3" runat="server" ></asp:Label></td>
</tr>
<tr id="TR_TreatmentLine4" runat="server">
<td class="contentField">
 Surgical Management
</td>
<td colspan="2"><asp:Label ID="txtsmanage" runat="server" ></asp:Label>
</td>
<td><asp:Label ID="TxtCPT4" runat="server" ></asp:Label></td>
</tr>
<tr class="contentBack" id="TR_TreatmentLine5" runat="server">
<td class="contentField">
 Other Treatments
</td>
<td colspan="2"><asp:Label ID="txtprothers" runat="server" ></asp:Label>
</td>
<td><asp:Label ID="TxtCPT5" runat="server" ></asp:Label></td>
</tr>
<tr id="Tr_typeAnesthesia" runat="server">
<td class="contentField">If surgery, type of Anesthesia
</td>
<td colspan="3"> 
    <asp:CheckBoxList ID="CBLAnesthesiaType" runat="server" RepeatDirection="Horizontal" Enabled="false">
    </asp:CheckBoxList>
</td>
</tr>
<tr id="TR_ClinicalFind" runat="server">
 <td class="headerContent" colspan="4" >
 Clinical Findings</td>
 </tr>
 <tr class="contentBack" id="TR_BP" runat="server">
 <td class="contentField" >
 B.P.: <asp:Label ID="txtBP" runat="server" ></asp:Label> </td>
 <td class="contentField" style="width: 200px" >
 C.V.S.: <asp:Label ID="txtCVS" runat="server" ></asp:Label></td>
 <td class="contentField" >
 P.A.: <asp:Label ID="txtPA" runat="server" ></asp:Label></td>
 <td class="contentField" >
 R.S.: <asp:Label ID="txtRS" runat="server" ></asp:Label></td>
 </tr>
 <tr id="TR_Pulse" runat="server">
 <td class="contentField">
 Pulse</td>
 <td >
 <asp:Label ID="LblPulse" runat="server"></asp:Label></td> 
 <td class="contentField">CNS </td>
 <td >
 <asp:Label ID="LblCNS" runat="server"></asp:Label></td>
 </tr>
 <tr class="headerContent" id="TR_Pre" runat="server">
 <td>
 Pre-Existing Diseases</td>
 <td colspan="3"> Since When & Remarks</td>
 </tr>
 <tr class="contentBack" id="TR_Pre1" runat="server">
 <td class="contentField" >
 Hyper Tension</td>
 <td colspan="3" > <asp:Label ID="txtHT" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR_Pre2" runat="server">
 <td class="contentField" >
 Diabetic</td>
 
 <td colspan="3" ><asp:Label ID="txtDiabetic" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack" id="TR_Pre3" runat="server">
 <td class="contentField" >
 Heart</td>
 
 <td colspan="3"><asp:Label ID="txtHeart" runat="server" ></asp:Label></td>
 </tr>
 <tr id="TR_Pre4" runat="server">
 <td class="contentField" >
 COPD</td>
 
 <td colspan="3"><asp:Label ID="txtcopd" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack" id="TR_Pre5" runat="server">
 <td class="contentField" >
 S.T.D./HIV</td>
 <td colspan="3"><asp:Label ID="txtstd" runat="server" ></asp:Label></td>
 </tr>
 <tr id="TR_Pre6" runat="server">
 <td class="contentField" >
 Bronchail Asthama</td>
 
 <td colspan="3" ><asp:Label ID="txtAsthama" runat="server" ></asp:Label></td>
 </tr>
 <tr id="TR_Pre8" runat="server">
 <td class="contentField" >
  Epilepsy</td>
 
 <td colspan="3" >
  <asp:Label ID="lblEpilepsy" runat="server" ></asp:Label>

 </td>
 </tr>
 <tr class="contentBack" id="TR_Pre9" runat="server">
 <td class="contentField" >
  Cancer</td>
 
 <td colspan="3">
  <asp:Label ID="LblCancer" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR_Pre10" runat="server">
 <td class="contentField" >
  Arthritis</td>
  <td colspan="3" >
 <asp:Label ID="lblarthiritis" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR_Pre11" runat="server">
 <td class="contentField">
 Congenital Disease
 </td>
 <td><asp:Label ID="LblCongDisease" runat="server"></asp:Label></td>
 <td class="contentField" >
  Consanguineous Marriage
 </td>
 <td><asp:Label ID="LblConsagMarriage" runat="server"></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" id="TR_Pre7" runat="server">
 <td class="contentField" >
 Other Diseases</td>
 
 <td colspan="3" ><asp:Label ID="txtDiseases" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td colspan="4" class="headerContent">&nbsp;</td>
 </tr>
 <tr>
 <td class="contentField" >
 Alcohol/Drugs Intoxication
 </td>
 
 <td colspan="3" ><asp:Label ID="txtAlcoholDrug" runat="server" ></asp:Label> </td>
 </tr>
 <tr>
<td  class="contentField">Smoking History</td>
<td colspan="3">
<asp:Label ID="lblsmoking" runat="server"></asp:Label>
</td>
</tr>
 <tr id="TRMAT0" runat="server">
 <td class="headerContent" colspan="4">
 Maternity Details</td>
 </tr> 
 <tr class="contentBack" id="TRMAT1" runat="server">
 <td class="contentField">
G: <asp:Label ID="txtg" runat="server" ></asp:Label>
 </td>
 <td class="contentField" >
 P: <asp:Label ID="txtp" runat="server" ></asp:Label></td>
 <td class="contentField" >
 L: <asp:Label ID="txtl" runat="server" ></asp:Label></td>
 <td class="contentField" >
 A: <asp:Label ID="txta" runat="server" ></asp:Label></td>
 </tr>
 <tr id="TRMAT2" runat="server">
 <td class="contentField" >
LMP</td>
 <td ><asp:Label ID="txtlmp" runat="server" ></asp:Label></td>
 <td class="contentField" >
EDD</td>
 <td ><asp:Label ID="txtedd" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack" id="TRMAT3" runat="server">
 <td class="contentField" >
Expected</td>
 <td ><asp:Label ID="ddlexpected" runat="server" ></asp:Label>
 </td>
 <td >
 </td>
 <td >
 </td>
 </tr>
 <tr>
 <td class="headerContent" colspan="4" >
 In case of Accident</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Cause of Injury</td>
 <td ><asp:Label ID="txtinjuri" runat="server" ></asp:Label>
 </td>
 <td class="contentField" >
 Date of Accident 
 </td>
 <td ><asp:Label ID="txtinjurydate" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 F.I.R/M.L.C/ Doc Certificate </td>
 <td ><asp:Label ID="rbDocCer" runat="server" ></asp:Label>
 </td>
 <td></td>
 <td></td>
 </tr>
<tr>
 <td class="headerContent" colspan="4" >
 Hospital/Lab/Clinic Details
 </td>
</tr>
<tr class="contentBack">
<td class="contentField">
 Admission/Visit Date/Time
</td>
<td><asp:Label ID="txtFromDate" runat="server" ></asp:Label>
</td>
<td class="contentField">
Discharge Date
</td>
<td><asp:Label ID="txtToDate" runat="server" ></asp:Label>
</td>
</tr>
<tr id="TR_Roomtype" runat="server">
<td class="contentField">
Room/Ward Type
</td>
<td><asp:Label ID="TxtRoomType" runat="server" ></asp:Label> 
</td>
<td class="contentField">
Room No./Bed No.
</td>
<td><asp:Label ID="TxtRoomNo" runat="server" ></asp:Label></td>
</tr>

<tr class="contentBack">
 <td class="contentField">
 Treating Doctor (Dr.)</td>
 <td ><asp:Label ID="TxtDocName" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Doctor Registration No.</td>
 <td ><asp:Label ID="txtregno" runat="server" ></asp:Label>
 </td>
 
 </tr>
 <tr >
 <td class="contentField" >
 Consultation Charges</td>
 <td ><asp:Label ID="txtdfee" runat="server" ></asp:Label>
 </td>
 <td class="contentField" >
 Doctor's Phone No.</td>
 <td > <asp:Label ID="txtdphone" runat="server" ></asp:Label></td>
 </tr>
 <tr id="TR_SurgeonFee" runat="server" class="contentBack">
 <td class="contentField" >
  Duty Doctor Charges</td>
 <td >
 <asp:Label ID="lbldutydoctor" runat="server" ></asp:Label>
 </td>
 <td class="contentField" >
  Nursing Charges</td>
 <td >
 <asp:Label ID="LblNurseCharge" runat="server" ></asp:Label></td>
 </tr>

 <tr id="TR_Roomrent" runat="server">
 <td class="contentField" >
 Room Charges/Day
 </td>
 <td ><asp:Label ID="txtrrent" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Duration of Stay (in Days)</td>
 <td ><asp:Label ID="txtdurstay" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack" id="TR_ICUCharge" runat="server">
   <td class="contentField" >
 ICU Charges/Day</td>
 <td >
 <asp:Label ID="LblICUCharge" runat="server" ></asp:Label></td>
 <td></td>
 <td></td>
 </tr>
 <tr>
 <td class="contentField" >
 Medicine Charges</td>
 <td ><asp:Label ID="txtmedicine" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Investigation Charges</td>
 <td ><asp:Label ID="txticharge" runat="server" ></asp:Label>
 </td>
 </tr>
 
 <tr class="contentBack" id="TR_SurgeonFee1" runat="server">
 <td class="contentField" >
 Surgeon Charges</td>
 <td >
 <asp:Label ID="LblSurgeonfees" runat="server" ></asp:Label>
</td>
 <td class="contentField" >
 Assistant Surgeon Charges</td>
 <td >
 <asp:Label ID="txtexpen" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr id="TR_OTCharge" runat="server">
 <td class="contentField" >
Anesthesia Charges</td>
 <td >
 <asp:Label ID="LblAnesthesia" runat="server" ></asp:Label>
 </td>
 <td class="contentField" >
 OT Charges</td>
 <td >
 <asp:Label ID="LblOTCharges" runat="server" ></asp:Label></td>
 </tr>
 <tr id="TR_Implant" runat="server" class="contentBack">
 <td class="contentField" >
 Implant Name</td>
 <td ><asp:Label ID="TxtImplantName" runat="server" ></asp:Label></td>
 <td class="contentField" >Implant Charges
 </td>
 <td><asp:Label ID="LblImplantCharge" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr >
 <td class="contentField" >
 Consumables Charges</td>
 <td >
 <asp:Label ID="LblConsumables" runat="server" ></asp:Label>
 
 </td>
 <td class="contentField" >
 Diet Charges</td>
 <td >
 <asp:Label ID="lblDiet" runat="server" ></asp:Label>
 </td>
 
 </tr>
 <tr class="contentBack">
  <td class="contentField" >
 BedSide Procedure Charges</td>
 <td >
 <asp:Label ID="LblBedsidecharges" runat="server" ></asp:Label>
 </td>

 <td class="contentField" >
 Other Charges</td>
 <td >
 <asp:Label ID="txtothers" runat="server" ></asp:Label></td>
 </tr>
 
<tr id="TR_Packagerate" runat="server" visible="false">
<td class="contentField" >
 Package and Rate</td>
<td colspan="3" ><asp:Label ID="TxtPackage" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr class="contentBack" valign="top" >
 <td class="contentField" >
 Treatment Cost</td>
 <td ><asp:Label ID="txttcost" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Cost (In Words)</td>
 <td ><asp:Label ID="Txttcostwords" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Case Sheet/Remarks</td>
 <td colspan="3"><asp:Label ID="txtcasheet" runat="server" ></asp:Label></td>
 </tr>

<tr >
<td colspan="4">
 <br />
 <asp:LinkButton ID="LbDownloadAll" Visible="false" Text="Download Consolidated Claims File" runat="server" OnClick="LbDownloadAll_OnClick" CssClass="contentbold"></asp:LinkButton> <br /> 

 <asp:GridView ID="GVUploadedFiles" runat="server" AutoGenerateColumns="False" CssClass="content" 
 Width="100%" OnSelectedIndexChanged="GridViewFiles_SelectedIndexChanged">
 <AlternatingRowStyle BackColor="GhostWhite" HorizontalAlign="Left" />
 <Columns>
 <asp:BoundField DataField="FILENAME" HeaderText="Uploaded Reports/Files" />
 <asp:BoundField DataField="remarks" HeaderText="Remarks" />
 <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 </asp:GridView>
 
 </td>
 </tr>
 
 <tr>
 <td colspan="4" >
 <div style="width:100%"  class="headerContent">Enclosed Documents</div> 
  <asp:Label ID="LblEnloseddoc" runat="server" ></asp:Label>
 </td> 
</tr>
 <tr runat="server" id="TR_CAP0">
 <td colspan="4" class="gridheader" >
 Payer/TPA CAP Details</td>
 </tr>
 <tr valign="top" class="contentBack" runat="server" id="TR_CAP1">
 <td class="contentField" >
 Room Charges/Day CAP</td>
 <td >
 <input id="txtroomrent" runat="server" type="text" maxlength="10" style="width:98%" /></td>
 <td class="contentField" >
 ICU Charges/Day CAP</td>
 <td >
 <input id="TxtICUCap" runat="server" type="text" maxlength="10" style="width:98%" /></td>
 </tr>
 <tr >
 <td class="contentField" >
 Medicine Charges CAP</td>
 <td >
 <input id="Text2" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 <td class="contentField" >
 Investigation Charges CAP</td>
 <td >
 <input id="Text3" type="text" runat="server" style="width:98%" maxlength="10" />
 </td>
 </tr>
 <tr class="contentBack" runat="server" id="TR_SurgeonCap">
 <td class="contentField" >
 Surgeon Charges CAP</td>
 <td >
 <input id="TxtSurgeonChargesCAP" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 <td class="contentField" >
 Assistant Surgeon Charges CAP</td>
 <td >
 <input id="TxtAsstSurgeonCAP" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 </tr>
 <tr runat="server" id="TR_AnesthesiaCap">
 <td class="contentField" >
Anesthesia Charges CAP</td>
 <td >
 <input id="TxtAnesthesiaCAP" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 <td class="contentField" >
 OT Charges CAP</td>
 <td >
 <input id="txtexpenCAP" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 
 </tr>
 <tr class="contentBack" runat="server" id="TR_CAP3">
 <td class="contentField" >
 Consultant Charges CAP</td>
 <td >
 <input id="txtdocfee" runat="server" type="text" maxlength="10" style="width:98%"  /></td>
 <td class="contentField">
 Other CAP</td>
 <td >
 <input id="TxtOthercaps" runat="server" style="width: 98%;" type="text" maxlength="10" /></td>
 </tr>
 <tr id="TR_Stay_OT" runat="server">
 <td class="contentField" >
Duration of Stay(Days) CAP</td>
 <td >
 <input id="TxtDurationCAP" type="text" runat="server" style="width:98%" maxlength="3" /></td>
 <td class="contentField" >
 OT Package CAP</td>
 <td >
 <input id="TxtOTPackageCAP" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 
 </tr>
 <tr id="TR_Special_Process" runat="server" visible="false">
 <td class="contentField">
 Special Claim Type CAP<sup>*</sup>
 </td>
 <td colspan="3">
    <asp:GridView ID="GridSpecialClaim" runat="server" AutoGenerateColumns="False" CssClass="content" 
 Width="100%" >
 <AlternatingRowStyle BackColor="GhostWhite" HorizontalAlign="Left" />
 <Columns>
 <asp:BoundField DataField="SP_CLAIMTYPE" HeaderText="Special Claim Type" />
<asp:TemplateField HeaderText="CAP">  
  <ItemTemplate>   
  <asp:TextBox ID="TxtSpecialCap" runat="server" Text='<%# Eval("SP_CLAIMTYPECAP") %>' Width="100px" MaxLength="10" OnLoad="TxtSpecialCap_OnLoad" /> 
 </ItemTemplate> 
</asp:TemplateField>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
 </asp:GridView>
 </td>
 </tr>
 <tr>
 <td class="headerContent" colspan="4" >
     Payer/TPA Approved Details</td>
 </tr>
 
 <tr class="contentBack">
 <td class="contentField">
 Claim No. </td>
 <td>
 <asp:TextBox ID="LBLauthNo" runat="server" MaxLength="25" Width="98%"></asp:TextBox></td>
 <td >
 </td>
 <td >
 </td>
 </tr>
 <tr class="headerContent" runat="server" id="TR_BalanceSumAssured" visible="false">
 <td >Valid Member & Policy</td>
 <td >Remaining Sum Assured</td>
 <td>Open PreAuth</td>
 <td>Open Claims</td>
 </tr>
 <tr runat="server" id="TR_BalanceSumAssured1" visible="false" class="bluecontentbold">
 <td><asp:Label ID="LblMember_PolicyValid" runat="server" ></asp:Label></td>
 <td><asp:Label ID="lblRemAmt" runat="server" ></asp:Label>
   <input type="hidden" id="TxtHidRemAmt" runat="server" />
 </td>
 <td><asp:Label ID="LblPreAuth" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblClaim" runat="server" ></asp:Label></td>
 </tr>
 <tr valign="top">
 <td class="contentField" >
 Approved Amount (INR)<sup>*</sup>
 </td>
 <td >
 <asp:TextBox ID="txtappamount" onkeyup="return validate(this)" runat="server" Width="98%" MaxLength="10"></asp:TextBox> 
 </td>
 <td class="contentField" >
 Approved Amount ( in words )</td>
 <td >
 <input id="txtappinwords" runat="server" type="text" style="width: 98%;" maxlength="200" /></td>
 </tr>

 <tr class="contentBack">
 <td class="contentField">
 Status<sup>*</sup></td>
 <td >
 <asp:DropDownList ID="ddlstatus" runat="server" Width="155px">
 </asp:DropDownList> <asp:Label ID="LblStatus" runat="server" Visible="False" CssClass="bluecontentbold"></asp:Label></td>
 <td class="contentField" >
 Approved By</td>
 <td >
 <asp:Label ID="lblappname" runat="server"></asp:Label></td>
 </tr> 
 <tr><td colspan="4"><asp:Label ID="LblCancelRem" runat="server" CssClass="bluecontentbold"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField"> Remarks </td>
 <td colspan="3" >
 <textarea id="txtaremarks" runat="server" rows="5" cols="4" style="width: 99%;"></textarea></td>
 </tr>
 
 <tr id="TR_EDC" runat="server" visible="false">
 <td colspan="4">
 <table style="width:100%">
 <tr>
 <td class="headerContent" colspan="4" >
     Executive Director/Claims Head Approved Details</td>
 </tr>
 <tr valign="top">
 <td class="contentField" style="width:25%" >
 Approved Amount (INR)<sup>*</sup>
 </td>
 <td style="width:25%">
 <asp:TextBox ID="TextBox2" onkeyup="return validate1(this)" runat="server" Width="98%" MaxLength="10"></asp:TextBox> 
 </td>
 <td class="contentField" style="width:25%" >
 Approved Amount ( in words )</td>
 <td style="width:25%">
 <input id="Text1" runat="server" type="text" style="width: 98%;" maxlength="200" /></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Status<sup>*</sup></td>
 <td >
 <asp:DropDownList ID="DropDownList1" runat="server" Width="155px">
 </asp:DropDownList> <asp:Label ID="Label1" runat="server" Visible="False" CssClass="bluecontentbold"></asp:Label></td>
 <td class="contentField" >
 Approved By</td>
 <td >
 <asp:Label ID="Label2" runat="server"></asp:Label></td>
 </tr> 
 <tr><td colspan="4"><asp:Label ID="Label3" runat="server" CssClass="bluecontentbold"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField"> Remarks </td>
 <td colspan="3" > 
<asp:TextBox id="TextBox1" runat="server" TextMode="MultiLine" Width="99%" Rows="5" MaxLength="4000" ReadOnly="true"></asp:TextBox></td>
 </tr> 
 </table>
 
 </td>
 
 </tr>
 
 <tr id="TR_CGHS_ECHS" runat="server">
 <td class="contentField">
 Claims Validation Remarks <a id="aValidation" href="#" runat="server" target="_blank">Extended Audit Form</a>
 </td>
 <td colspan="3">
 <asp:TextBox id="TxtValidation" runat="server" TextMode="MultiLine" Width="99%" Rows="7" MaxLength="1000" ReadOnly="true"></asp:TextBox>
 <asp:Label ID="LblValidatorTime" runat="server" CssClass="bluecontentbold"></asp:Label> 
 </td>
 </tr>
 <tr>
 <td align="center" colspan="4" >
 <asp:Button ID="BtnClaimRem" runat="server" Text="Update Validation Remarks" CssClass="formbutton" Visible="false" OnClientClick="return validateRemarks();" OnClick="BtnClaimRem_Click"/>
 <asp:Button ID="BtnSubmit" runat="server" Text="Submit !!" CssClass="formbutton" Width="120px" OnClick="BtnSubmit_Click" />
</td>
 </tr>
 
</table>
 </form>
 </center>
</body>
</html>
