<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PayerNewPolicy.aspx.cs" Inherits="Payer_PayerNewPolicy"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title> Payer Policy Product Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>
<script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1");
</script>
<script language="javascript" type="text/javascript">

function validateRange(control1,control2)
{
if(document.getElementById(control1)&& document.getElementById(control2))
{
if(document.getElementById(control1).value.length>0&& document.getElementById(control2).value.length>0)
{
    var range1=parseInt(document.getElementById(control1).value,10);
    var range2=parseInt(document.getElementById(control2).value,10);
    if(range2<range1)
    {
    alert("Range To should be >= From value !!");
    document.getElementById(control2).focus();
    return false;    
    }
    else
    {return true;  
    }
    
}
else if(document.getElementById(control1).value.length<1&& document.getElementById(control2).value.length>0)
{
alert("Please enter the Range From Value !!");
document.getElementById(control1).focus();
return false;
}else {return true; }
}else {return true; }
}

function date1()
{
if(document.getElementById('<%=txtToDate.ClientID%>').value)
{ 
var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
var date2=document.getElementById('<%=txtToDate.ClientID%>').value;

if(compareDate(date1,date2)==false)
{
document.getElementById('<%=txtToDate.ClientID%>').value="";
return false;
}
else
{
return maxdate(36600); 
}
}
}
function maxdate(maxval)
{
if(document.getElementById('<%=txtToDate.ClientID%>').value)
{ 
var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
var date2=document.getElementById('<%=txtToDate.ClientID%>').value;
var array1=date1.split("/");
var array2=date2.split("/");
var month1=array1[1];
var day1=array1[0];
var year1=array1[2];
var month2=array2[1];
var day2=array2[0];
var year2=array2[2];
var from =new Date(parseInt(year1,10),parseInt(month1,10),parseInt(day1,10));
var to =new Date(parseInt(year2,10),parseInt(month2,10),parseInt(day2,10));
var difference = to.getTime() - from.getTime();
var daysDifference = Math.floor(difference/1000/60/60/24);
difference -= daysDifference*1000*60*60*24;
if(daysDifference >= parseInt(maxval,10))
{
alert("Difference between From Date and To Date should be  less than "+maxval+" Days ");
document.getElementById('<%=txtToDate.ClientID%>').value="";
return false;
}
else
{
return true;
}
}
} 
</script> 
<script type="text/javascript" language="javascript">

function FormFieldValidate()
{
 var freqency = document.getElementById('<%=DdlPremFreq.ClientID%>').value;
  
 if(document.getElementById('<%=TxtPolName.ClientID%>').value.length<3)
 {
     alert('Please Enter Policy Name !!');
     document.getElementById("<%=TxtPolName.ClientID%>").focus();
     return false;
 }
 if(document.getElementById('<%=TxtIRDANo.ClientID%>').value.length<3)
 {
     alert('Please Enter IRDA Product Reg. No. !!');
     document.getElementById("<%=TxtIRDANo.ClientID%>").focus();
     return false;
 }
if(document.getElementById('<%=DdlInscomp.ClientID%>'))
 {
 if(document.getElementById('<%=DdlInscomp.ClientID%>').value=="0")
 {
     alert('Please Select Ins. Company !!');
     document.getElementById("<%=DdlInscomp.ClientID%>").focus();
     return false;
 }
 } 
 
 if(validateRange('<%=TxtAgeGrpFr.ClientID%>','<%=TxtAgeGrpTo.ClientID%>')==false)
 {
 return false;
 }
 if(validateRange('<%=TxtSumFrom.ClientID%>','<%=TxtSumTo.ClientID%>')==false)
 {
 return false;
 }
 if(freqency=="Monthly" && document.getElementById('<%=TxtMonth.ClientID%>').value.length<1)
 {
     alert('Please Enter Monthly Premium Amount !!');
     document.getElementById('<%=TxtMonth.ClientID%>').focus();
     return false;
 }
 if(validateRange('<%=TxtMonth.ClientID%>','<%=TxtMonth1.ClientID%>')==false)
 {
 return false;
 }
 
 
 if(freqency=="Quarterly" && document.getElementById('<%=TxtQuarter.ClientID%>').value.length<1)
 {
     alert('Please Enter Quarterly Premium Amount !!');
     document.getElementById('<%=TxtQuarter.ClientID%>').focus();
     return false;
 } 
 
 if(validateRange('<%=TxtQuarter.ClientID%>','<%=TxtQuarter1.ClientID%>')==false)
 {
 return false;
 }
 
 
 if(freqency=="Half Yearly" && document.getElementById('<%=TxtHalfYear.ClientID%>').value.length<1)
 {
     alert('Please Enter Half Yearly Premium Amount !!');
     document.getElementById('<%=TxtHalfYear.ClientID%>').focus();
     return false;
 } 
 if(validateRange('<%=TxtHalfYear.ClientID%>','<%=TxtHalfYear1.ClientID%>')==false)
 {
 return false;
 }
 if(freqency=="Yearly" && document.getElementById('<%=TxtYear.ClientID%>').value.length<1)
 {
     alert('Please Enter Yearly Premium Amount !!');
     document.getElementById('<%=TxtYear.ClientID%>').focus();
     return false;
 } 
 if(validateRange('<%=TxtYear.ClientID%>','<%=TxtYear1.ClientID%>')==false)
 {
 return false;
 }
 if(freqency=="One Time" && document.getElementById('<%=TxtOneTime.ClientID%>').value.length<1)
 {
     alert('Please Enter One Time Premium Amount !!');
     document.getElementById('<%=TxtOneTime.ClientID%>').focus();
     return false;                     
 }
 if(validateRange('<%=TxtOneTime.ClientID%>','<%=TxtOneTime1.ClientID%>')==false)
 {
 return false;
 }
 
 var fromdt=document.getElementById('<%=txtFromDate.ClientID %>');
 if (fromdt.value.length<1)
 {
     alert('Please Select Policy Start Date !!');
     fromdt.focus();
     return false;
 }
 if (isDate1(fromdt.value)==false)
 {
    fromdt.focus();
    return false;
 }
 var todt=document.getElementById('<%=txtToDate.ClientID %>');
 if (todt.value.length<1)
 {
    alert('Please Select Policy End Date !!');
    todt.focus();
    return false;
 }
 if (isDate1(todt.value)==false)  
 {
    todt.focus();
    return false;
 }
 if(date1()==false)
 {
    return false;
 }
 
 if (document.getElementById('<%=TxtDesName.ClientID%>').value.length<3)
 {
     alert('Please Enter Policy Designer Name !!');
     document.getElementById('<%=TxtDesName.ClientID%>').focus();
     return false;
 }
 if (document.getElementById('<%=TxtDesEmail.ClientID%>').value.length>0)
 {
    if(EmailValidCheck()==false)
    {
        return false;
    }
 } 
 
 if (document.getElementById('<%=TxtDesc.ClientID%>').value.length<3)
 {
     alert('Please Enter Policy Description !!');
     document.getElementById('<%=TxtDesc.ClientID%>').focus();
     return false;
 }
 if (document.getElementById('<%=TxtLineRisks.ClientID%>').value.length<3)
 {
     alert('Please Enter Policy Line and Risks !!');
     document.getElementById('<%=TxtLineRisks.ClientID%>').focus();
     return false;
 }
 if (document.getElementById('<%=TxtInsuredObj.ClientID%>').value.length<3)
 {
     alert('Please Enter Policy Insured Objects !!');
     document.getElementById('<%=TxtInsuredObj.ClientID%>').focus();
     return false;
 }
 if (document.getElementById('<%=TxtTerms.ClientID%>').value.length<3)
 {
     alert('Please Enter Policy Special Terms and Clauses !!');
     document.getElementById('<%=TxtTerms.ClientID%>').focus();
     return false;
 }
      
 if (document.getElementById('<%=TxtNoClaimBonus.ClientID%>').value.length<1)
 {
     alert('Please Enter No Claim Bonus(%) !!');
     document.getElementById('<%=TxtNoClaimBonus.ClientID%>').focus();
     return false;
 }
 if (document.getElementById('<%=TxtWPeriod1.ClientID%>').value.length<1)
 {
     alert('Please Enter Waiting Period at Inception !!');
     document.getElementById('<%=TxtWPeriod1.ClientID%>').focus();
     return false;
 }
 if (document.getElementById('<%=TxtWPeriod2.ClientID%>').value.length<1)
 {
     alert('Please Enter Waiting Period !!');
     document.getElementById('<%=TxtWPeriod2.ClientID%>').focus();
     return false;
 }
 
 if(validateRange('<%=TxtFloaterFamily.ClientID%>','<%=TxtFloaterFamily1.ClientID%>')==false)
 {
 return false;
 }
 else if(validateRange('<%=TxtFloaterMember.ClientID%>','<%=TxtFloaterMember1.ClientID%>')==false)
 {
 return false;
 }
 else if(validateRange('<%=TxtFloaterPolicy.ClientID%>','<%=TxtFloaterPolicy1.ClientID%>')==false)
 {
 return false;
 } 
 else if(validateRange('<%=TxtBufferFamily.ClientID%>','<%=TxtBufferFamily1.ClientID%>')==false)
 {
 return false;
 }
  else if(validateRange('<%=TxtBufferMember.ClientID%>','<%=TxtBufferMember1.ClientID%>')==false)
 {
 return false;
 }
 else if(validateRange('<%=TxtBufferPolicy.ClientID%>','<%=TxtBufferPolicy1.ClientID%>')==false)
 {
 return false;
 }
 
 
 document.getElementById('<%=BtnSaveEdit.ClientID%>').style.visibility='hidden';
}  

function EmailValidCheck()
{
 if(document.getElementById("<%=TxtDesEmail.ClientID%>").value.length>0)
 {
 var emailfilter=/^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i;
 var email = document.getElementById("<%=TxtDesEmail.ClientID%>").value;
 var returnval=emailfilter.test(email);
 
 if (returnval==false)
 {
 alert("Please Enter Valid Designer Email ID !!")
 document.getElementById("<%=TxtDesEmail.ClientID%>").focus();
 return false;
 }
 } 
}    

function FloatValidate(eventRef)
{
if(DigitValidate(eventRef)==false)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
if(keyCode == 46)
{ return true; }else{ return false; }
}else{ return true; }}
 
  
function validateRuleFields()
{
 if (document.getElementById('<%=DdlRule.ClientID%>').value=="0")
 {
     alert('Please Select the Rule  !!');
     document.getElementById('<%=DdlRule.ClientID%>').focus();
     return false;
 } 

var rdo=document.getElementsByName('<%=RBCoverage.ClientID%>');
//if(rdo[0].value=="Y")
//{
if ((document.getElementById('<%=TxtPercValue.ClientID%>').value.length<1) && (document.getElementById('<%=TxtAbsValue.ClientID%>').value.length<1))
 {
     alert('Please Enter Either % or Absolute Value !!');
     document.getElementById('<%=TxtPercValue.ClientID%>').focus();
     return false;
 } 

//}
document.getElementById('<%=BTNUpdate.ClientID%>').style.visibility='hidden';
}
  
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>     
 <div style="width:100%;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">  
 <div style="width:100%; text-align:center" class="headerContent"> 
     <asp:Label ID="LblNewProduct" runat="server" >Add/Update Policy Product Information</asp:Label></div>
   <table style="width:100%" class="content">
 <tr class="contentBack">
 <td class="contentField" style="width:25%">Policy Name<sup>*</sup></td>
 <td style="width:25%">
     <asp:TextBox ID="TxtPolName" runat="server" MaxLength="60" Width="98%"></asp:TextBox>  
 </td>
 <td class="contentField" style="width:25%"><asp:Label ID="lblInscomp" runat="server" Visible="false" >Insurance<sup>*</sup></asp:Label></td>
 <td style="width:25%">
<asp:DropDownList ID="DdlInscomp" runat="server" Width="98%" CssClass="content" Visible="false" AutoPostBack="true" OnSelectedIndexChanged="DdlInscomp_SelectedIndexChanged">
 </asp:DropDownList>
 </td>

 </tr>
 
 <tr class="contentBack">
 <td class="contentField" >IRDA's Product Reg. No.<sup>*</sup></td>
 <td >
     <asp:TextBox ID="TxtIRDANo" runat="server" MaxLength="50" Width="98%"></asp:TextBox>  
 </td>
  <td class="contentField" >Related Policies 
 <asp:Button ID="BtnRulesCopy" Visible="false" runat="server" Width="120px" Text="Copy Benefit-Rules" CssClass="formbutton" OnClick="BtnRulesCopy_Click"  />
 </td>
 <td >
 <asp:UpdatePanel id="UpdatePanel6" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
     <asp:ListBox ID="LboxPolicy" SelectionMode="Multiple" runat="server" Rows="5" Width="98%"></asp:ListBox> 
     </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="DdlInscomp" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 <tr>
 <td class="contentField">Payer Zone<sup>*</sup></td>
 <td><asp:DropDownList ID="DDLtpaZone" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList>
 </td>
 <td class="contentField"></td>
 <td></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">Member Type<sup>*</sup></td>
 <td><asp:RadioButtonList ID="RblMemType" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem Selected="True" Value="0">Retail</asp:ListItem>
<%-- <asp:ListItem Value="1">Corporate</asp:ListItem>--%>
 <asp:ListItem Value="2">Government</asp:ListItem>
  <asp:ListItem Value="3">All</asp:ListItem>
 </asp:RadioButtonList></td>
 <td class="contentField">Member Gender<sup>*</sup></td>
 <td>
     <asp:RadioButtonList ID="RblGender" runat="server" RepeatDirection="Horizontal">
     <asp:ListItem Selected="True">All</asp:ListItem>
     <asp:ListItem>Male</asp:ListItem>
     <asp:ListItem>Female</asp:ListItem>
     </asp:RadioButtonList></td>
 </tr>
 <tr>
 <td class="contentField">
     Member Age Group</td>
 <td>
From <asp:TextBox ID="TxtAgeGrpFr" runat="server" Width="50px" MaxLength="3"></asp:TextBox>Years
     -&nbsp;
To <asp:TextBox ID="TxtAgeGrpTo" runat="server" Width="50px" MaxLength="3"></asp:TextBox>Years</td>
<td class="contentField">Sum Assured</td>
 <td>
 From <asp:TextBox ID="TxtSumFrom" runat="server" Width="50px" MaxLength="10"></asp:TextBox>
     -&nbsp;
 To <asp:TextBox ID="TxtSumTo" runat="server" Width="50px" MaxLength="10"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
     Premium (Yearly) (INR)</td>
 <td><asp:TextBox ID="TxtYear" runat="server" Width="44%" MaxLength="10"></asp:TextBox>
 -&nbsp;
 <asp:TextBox ID="TxtYear1" runat="server" Width="44%" MaxLength="10"></asp:TextBox>
 </td>
 <td class="contentField">
     Premium ( Half Yearly)</td>
 <td><asp:TextBox ID="TxtHalfYear" runat="server" Width="44%" MaxLength="10"></asp:TextBox>
  -&nbsp;
 <asp:TextBox ID="TxtHalfYear1" runat="server" Width="44%" MaxLength="10"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentField">
     Premium (Quarterly)</td>
 <td><asp:TextBox ID="TxtQuarter" runat="server" Width="44%" MaxLength="10"></asp:TextBox>
  -&nbsp;
 <asp:TextBox ID="TxtQuarter1" runat="server" Width="44%" MaxLength="10"></asp:TextBox></td>
 <td class="contentField">
     Premium (Monthly)</td>
 <td><asp:TextBox ID="TxtMonth" runat="server" Width="44%" MaxLength="10"></asp:TextBox>
  -&nbsp;
 <asp:TextBox ID="TxtMonth1" runat="server" Width="44%" MaxLength="10"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
     Premium (One Time)</td>
 <td><asp:TextBox ID="TxtOneTime" runat="server" Width="44%" MaxLength="10"></asp:TextBox>
  -&nbsp;
 <asp:TextBox ID="TxtOneTime1" runat="server" Width="44%" MaxLength="10"></asp:TextBox>
 </td>
  <td class="contentField">
 Premium Frequency<sup>*</sup></td>
 <td>
     <asp:DropDownList ID="DdlPremFreq" runat="server">
     <asp:ListItem>Monthly</asp:ListItem>
     <asp:ListItem>Quarterly</asp:ListItem>
     <asp:ListItem>Half Yearly</asp:ListItem>
     <asp:ListItem>Yearly</asp:ListItem>
     <asp:ListItem>One Time</asp:ListItem>
     </asp:DropDownList>
 </td>
 </tr>
 <tr>
 <td class="contentField">
     Policy Start Date<sup>*</sup></td>
 <td><input id="txtFromDate" runat="server" style="width: 121px" maxlength="10" type="text" enableviewstate="true"/>
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate="date1()"></div> </td>
 <td class="contentField">
     Policy End Date<sup>*</sup></td>
 <td><input id="txtToDate" runat="server" style="width: 121px" maxlength="10" type="text" enableviewstate="true"/>
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
     Policy Designer Name<sup>*</sup></td>
 <td><asp:TextBox ID="TxtDesName" runat="server" Width="98%" MaxLength="50"></asp:TextBox></td>
 <td class="contentField">
     Policy Designer Mobile</td>
 <td><asp:TextBox ID="TxtDesMob" runat="server" Width="98%" MaxLength="15"></asp:TextBox></td>
 </tr>
 <tr>
 <td class="contentField">
     Policy Designer Email</td>
 <td><asp:TextBox ID="TxtDesEmail" runat="server" Width="98%" MaxLength="50"></asp:TextBox></td>
 <td class="contentField">
     Policy Designer Telephone</td>
 <td><asp:TextBox ID="TxtDesPhone" runat="server" Width="98%" MaxLength="15"></asp:TextBox></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
     Policy Description<sup>*</sup></td>
 <td colspan="3"> <asp:TextBox ID="TxtDesc" runat="server" MaxLength="4000" Width="98%" TextMode="MultiLine" Rows="6"></asp:TextBox></td>
 
 </tr>
 
 <tr>
 <td class="contentField">
     Policy Line and Risks<sup>*</sup></td>
  <td colspan="3"> <asp:TextBox ID="TxtLineRisks" runat="server" MaxLength="4000" Width="98%" TextMode="MultiLine" Rows="6"></asp:TextBox></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
     Insured Objects<sup>*</sup></td>
 <td colspan="3"> <asp:TextBox ID="TxtInsuredObj" runat="server" MaxLength="4000" Width="98%" TextMode="MultiLine" Rows="6"></asp:TextBox></td>
 
 </tr>
 <tr>
 <td class="contentField">
    Special Terms and Clauses<sup>*</sup></td>
  <td colspan="3"> <asp:TextBox ID="TxtTerms" runat="server" MaxLength="4000" Width="98%" TextMode="MultiLine" Rows="6"></asp:TextBox></td>
 
 </tr>
 <tr  class="headerContent2">
 <td>
 No Claim Bonus(%)<sup>*</sup>
 </td>
 <td>Waiting Period at Inception<sup>*</sup></td>
 <td>Waiting Period<sup>*</sup>
  </td>
 <td >Remarks</td>
 </tr>
 <tr>
 <td >
  <asp:TextBox ID="TxtNoClaimBonus" runat="server" MaxLength="4" Width="90px"></asp:TextBox>% 
 </td>
 <td >
  <asp:TextBox ID="TxtWPeriod1" runat="server" MaxLength="4" Width="90px"></asp:TextBox>Days
 </td>
 <td >
  <asp:TextBox ID="TxtWPeriod2" runat="server" MaxLength="4" Width="90px"></asp:TextBox>Days
 </td>
 <td  >
  <asp:TextBox ID="TxtWPeriodRem" runat="server" MaxLength="300" Width="98%"></asp:TextBox>  
 </td>
 </tr>
 <tr  class="headerContent2">
 <td>
 Floater Coverage/Family 
 </td>
 <td>Floater Coverage/Family Member</td>
 <td>Floater Coverage/ Corporate Policy 
  </td>
 <td >Remarks</td>
 </tr>
 <tr>
 <td >
  <asp:TextBox ID="TxtFloaterFamily" runat="server" MaxLength="10" Width="90px"></asp:TextBox> -
  <asp:TextBox ID="TxtFloaterFamily1" runat="server" MaxLength="10" Width="90px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TxtFloaterMember" runat="server" MaxLength="10" Width="90px"></asp:TextBox> -
   <asp:TextBox ID="TxtFloaterMember1" runat="server" MaxLength="10" Width="90px"></asp:TextBox> 
 </td>
 <td >
  <asp:TextBox ID="TxtFloaterPolicy" runat="server" MaxLength="10" Width="90px"></asp:TextBox> -
   <asp:TextBox ID="TxtFloaterPolicy1" runat="server" MaxLength="10" Width="90px"></asp:TextBox> 
 </td>
 <td  >
  <asp:TextBox ID="TxtFloaterRemarks" runat="server" MaxLength="300" Width="98%"></asp:TextBox> 
 </td>
 </tr>
 <tr  class="headerContent2">
 <td>
 Buffer Coverage/Family 
 </td>
 <td>Buffer Coverage/Family Member</td>
 <td>Buffer Coverage/ Corporate Policy 
  </td>
 <td >Remarks</td>
 </tr>
 <tr>
 <td >
  <asp:TextBox ID="TxtBufferFamily" runat="server" MaxLength="10" Width="90px"></asp:TextBox> -
   <asp:TextBox ID="TxtBufferFamily1" runat="server" MaxLength="10" Width="90px"></asp:TextBox> 
 </td>
 <td >
  <asp:TextBox ID="TxtBufferMember" runat="server" MaxLength="10" Width="90px"></asp:TextBox> -
   <asp:TextBox ID="TxtBufferMember1" runat="server" MaxLength="10" Width="90px"></asp:TextBox> 
 </td>
 <td >
  <asp:TextBox ID="TxtBufferPolicy" runat="server" MaxLength="10" Width="90px"></asp:TextBox> -
   <asp:TextBox ID="TxtBufferPolicy1" runat="server" MaxLength="10" Width="90px"></asp:TextBox> 
 </td>
 <td  >
  <asp:TextBox ID="TxtBufferRemarks" runat="server" MaxLength="300" Width="98%"></asp:TextBox>  
 </td>
 </tr>
 <tr >
 <td colspan="4" > 
 <div  class="gridheader">Benefit-Rules Management</div>
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>
 <table style="width:100%; "  class="content" id="TR_RuleUpdate" runat="server" visible="false"> 
 <tr class="headerContent2">
 <td>
 Benefit Rule <sup>*</sup></td> <td> Member Premium Zone</td> <td> Member Provider Zone</td>
 <td>Co-Pay % (Network Provider)</td>
  <td>Co-Pay % (Non-Network Provider)</td>
 </tr>
 <tr>
 <td>
      <asp:DropDownList ID="DdlRule" runat="server" CssClass="content">
</asp:DropDownList>
 </td>
 <td><asp:DropDownList ID="DdlMemPrmZone" runat="server" CssClass="content">
</asp:DropDownList></td>
<td><asp:DropDownList ID="DdlMemProvZone" runat="server" CssClass="content">
</asp:DropDownList></td>
<td >
  <asp:TextBox ID="TxtCoPay1" runat="server" MaxLength="4" Width="90px"></asp:TextBox>% 
 </td>
 <td >
  <asp:TextBox ID="TxtCoPay2" runat="server" MaxLength="4" Width="90px"></asp:TextBox>% 
 </td>
 </tr>
 <tr visible="false" runat="server">
 <td class="contentbold">
 Rule Description<sup>*</sup></td>
 <td  colspan="4">
  <asp:Label ID="TxtRuleDesc" runat="server"></asp:Label>
 </td>
 </tr>
 <tr  class="headerContent2">
 <td>Coverage</td>
 <td>Compare Rule
  </td>
 <td>Base Value (Prem. / Sum Assured)</td>
 <td>% <sup>*</sup></td>
 <td>Absolute Value <sup>*</sup></td>
 </tr>
 <tr>
 <td>
     <asp:RadioButtonList ID="RBCoverage" runat="server" CssClass="content" RepeatDirection="Horizontal">
     <asp:ListItem Selected="True" Value="Y">Yes</asp:ListItem>
     <asp:ListItem Value="N">No</asp:ListItem>
     </asp:RadioButtonList>
 </td>
 <td>
  <asp:DropDownList ID="DdlCompareRule" runat="server" CssClass="content" >
  <asp:ListItem Value="0"><</asp:ListItem>
  <asp:ListItem Value="1"><=</asp:ListItem>
  <asp:ListItem Value="2">></asp:ListItem>
  <asp:ListItem Value="3">>=</asp:ListItem>
  <asp:ListItem Value="4">==</asp:ListItem>
   <asp:ListItem Value="5"><></asp:ListItem>
</asp:DropDownList>
 </td>
 <td >
<asp:RadioButtonList ID="RBBaseValue" runat="server"  RepeatDirection="Horizontal">
     <asp:ListItem Selected="True" Value="S">Sum Assured</asp:ListItem>
     <asp:ListItem Value="P">Premium</asp:ListItem>
     </asp:RadioButtonList>  
 </td>
 <td >
  <asp:TextBox ID="TxtPercValue" runat="server" MaxLength="4" Width="90px"></asp:TextBox>% 
 </td>
 <td >
  <asp:TextBox ID="TxtAbsValue" runat="server" MaxLength="10" Width="90px"></asp:TextBox>  
 </td>
 
 </tr>
 <tr  class="headerContent2">
 <td>Waiting Period at Inception</td>
 <td>Waiting Period
  </td>
  
 <td colspan="3">Remarks</td>
 </tr>
 <tr>
 <td >
  <asp:TextBox ID="TxtRWperiod1" runat="server" MaxLength="4" Width="90px"></asp:TextBox>Days
 </td>
 <td >
  <asp:TextBox ID="TxtRWperiod2" runat="server" MaxLength="4" Width="90px"></asp:TextBox>Days
 </td>
 <td colspan="3"><asp:DropDownList ID="DdlSection" runat="server" CssClass="content" Visible="false" > 
 </asp:DropDownList>
  <asp:TextBox ID="TxtRWperiodRem" runat="server" MaxLength="300" Width="95%"></asp:TextBox>  
 </td>
 </tr>
  </table> 
  <asp:Button ID="BTNUpdate" Visible="false" runat="server" Width="100px" Text="Save Rules" CssClass="formbutton" OnClientClick="return validateRuleFields();" OnClick="BTNUpdate_Click" />
 </contenttemplate> 
<Triggers> 
<asp:AsyncPostBackTrigger ControlID="GVRules"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="BtnSaveEdit"></asp:AsyncPostBackTrigger>
</Triggers> 
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td colspan="4">
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Label1" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:GridView CssClass="content" ID="GVRules" runat="server" Width="100%" AutoGenerateColumns="False" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left"
 OnSelectedIndexChanged="GVRules_SelectedIndexChanged" DataKeyNames="POLICYID,SECTIONID,RULEID" >
 <Columns>
  <asp:BoundField DataField="RULEID" HeaderText="Rule ID" Visible="false" />
 <asp:BoundField DataField="RULENAME" HeaderText="Benefit Rule" />
 <asp:BoundField DataField="MEMB_PREM_ZONE"  HeaderText="Premium Zone" />
 <asp:BoundField DataField="MEMB_PROVIDER_ZONE" HeaderText="Provider Zone" />
 <asp:BoundField DataField="COPAY_NETWORK" HeaderText="Co-Pay % (Network)" />
 <asp:BoundField DataField="COPAY_NON_NETWORK" HeaderText="Co-Pay % (Non Network)" />
 <asp:BoundField DataField="ISCOVERAGE"  HeaderText="Coverage" />
 <asp:BoundField DataField="COMPARERULE" HeaderText="Compare Rule" />
 <asp:BoundField DataField="BASEVALUE" HeaderText="Base Value" />
 <asp:BoundField DataField="BVPERCENT" HeaderText=" % " />
  <asp:BoundField DataField="BVABS"  HeaderText="Absolute Value" />
  <asp:BoundField DataField="WPRINCEPTION" HeaderText="Wait Period Inception (Days)" />
 <asp:BoundField DataField="WPR" HeaderText="Wait Period (Days)" />
  <asp:BoundField DataField="SECTIONCODE" HeaderText="Policy Section" Visible="false" /> 
  <asp:BoundField DataField="RULE_REMARKS"  HeaderText="Remarks" />
 <asp:CommandField ShowSelectButton="True"  SelectText="Update" />
 </Columns> 
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
 <asp:AsyncPostBackTrigger ControlID="BtnRulesCopy" />
 </Triggers>
 </asp:UpdatePanel> 
 
 </td>
 </tr>
 

 <tr>
  <td class="contentField">
     Policy Status</td>
 <td>
     <asp:Label ID="LblPolicyStatus" CssClass="bluecontentbold" runat="server"></asp:Label></td>
     <td>
     </td>
     <td></td>
 </tr>
</table>
 <br />  
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Button ID="BtnSaveEdit" runat="server" Text="Save" CssClass="formbutton" OnClick="BtnSaveEdit_OnClick" Width="110px" /> &nbsp;
 <asp:Button ID="BtnActivate" runat="server" Text="Enable" CssClass="formbutton" OnClick="BtnActivate_OnClick" Width="110px" Visible="false" /> 
 <asp:Label ID="Lblmsg" CssClass="bluecontentbold" runat="server"></asp:Label>
  </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BtnSaveEdit" /> 
 </Triggers>
 </asp:UpdatePanel>
 </div>
 <br /> 
 <br />   
</form>
</body>
</html>
