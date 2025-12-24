<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MemberPolicy.aspx.cs" Inherits="Payer_MemberPolicy" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title> Payer Add/Update Member Management </title>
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
<script type="text/javascript" language="javascript">
 function onUpdating(){
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=140; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }

 function onUpdated() {
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 
</script>
<script type="text/javascript" language="javascript">
 function ValidateDate()
 {
	var dt=document.getElementById('<%=txtFromDate.ClientID %>');
 var	dt1=document.getElementById('<%=txtToDate.ClientID %>');
 if(dt.value.length>0)
 {
 if (isDate1(dt.value)==false)
 {
	 dt.focus();
	 return false;
 }
 if (isDate1(dt1.value)==false)
 
 {
 dt1.focus();
 return false;
 }
 return date1();
 }

 return true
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
 alert("Difference between From Date and To Date should be less than "+maxval+" Days ");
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
function DatePassedCheck(date1)
{
var now=new Date();
var date2=now.format("dd/MM/yyyy");
var array1=date1.split("/");
var array2=date2.split("/");

var month1=array1[1];
var day1=array1[0];
var year1=array1[2];
var month2=array2[1];
var day2=array2[0];
var year2=array2[2];
var flag=false;

if(parseInt(year1,10)<parseInt(year2,10))
{
   return true;
}
else if(parseInt(year1,10)==parseInt(year2,10))
{
    if(parseInt(month1,10)<parseInt(month2,10))
    {
        return true;
    }
    else if(parseInt(month1,10)==parseInt(month2,10))
    {
        if(parseInt(day1,10)<=parseInt(day2,10))
        {
            return true;
        }
        else
        {
            flag=true;
        }
    }
    else
    {
          flag=true;
    }
}
else
{
    flag=true;
}
if(flag)
{
    alert("First Premium Paid Date Should be less than or equal to Today !!"); 
    return false;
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
</script>
<script type="text/javascript" language="javascript">
function date1()
{
if(document.getElementById('<%=txtToDate.ClientID%>').value.length>9)
{ 
var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
var date2=document.getElementById('<%=txtToDate.ClientID%>').value;
 
if(compareDate(date1,date2)==false)
{
document.getElementById('<%=txtToDate.ClientID%>').value="";
document.getElementById('<%=txtToDate.ClientID%>').focus();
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
if(document.getElementById('<%=txtToDate.ClientID%>').value.length>9)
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
 alert("Difference between From Date and To Date should be less than "+maxval+" Days ");
 document.getElementById('<%=txtToDate.ClientID%>').value="";
 return false;
 }
}
} 
 </script>    
<script type="text/javascript" language="javascript">
function FormFieldValidate()
{
if(document.getElementById('<%=TxtAppno.ClientID%>').value.length<1)
{
 alert('Please Enter Application No. !!');
 document.getElementById("<%=TxtAppno.ClientID%>").focus();
 return false;
}
var appdt=document.getElementById('<%=TxtAppDate.ClientID %>');
if(appdt.value.length<1)
{
 alert('Please Select Application Date !!');
 appdt.focus();
 return false;
}
if(appdt.value.length>0)
{
if (isDate1(appdt.value)==false)
{
appdt.focus();
return false;
}
}
if(document.getElementById('<%=Txtpolno.ClientID%>').value.length<1)               
{
 alert('Please Enter Policy No. !!');
 document.getElementById("<%=Txtpolno.ClientID%>").focus();
 return false;
}
if(document.getElementById('<%=Txtpolprem.ClientID%>').value.length<1)
{
 alert('Please Enter Policy Premium !!');
 document.getElementById("<%=Txtpolprem.ClientID%>").focus();
 return false;
}
if(document.getElementById('<%=ddlpolicytype.ClientID%>').value=="0")
{
 alert('Please Enter Policy Type !!');
 document.getElementById("<%=ddlpolicytype.ClientID%>").focus();
 return false;
}
if(document.getElementById('<%=Txtpolsum.ClientID%>').value.length<1)
{
 alert('Please Enter Policy Sum Assured !!');
 document.getElementById("<%=Txtpolsum.ClientID%>").focus();
 return false;
} 

var rdomembtype=document.getElementsByName("<%=RadMembType.ClientID%>"); 
if(rdomembtype.length==3)
{
 if(rdomembtype[1].checked)
 {
    if(document.getElementById("<%=ddlcorporate.ClientID%>").value=="0")
    {
    alert("Please Select Corporate !!");
    document.getElementById("<%=ddlcorporate.ClientID%>").focus();
    return false;
    }
    if(document.getElementById("<%=TxtEmpNo.ClientID%>").value.length<1)
    {
    alert("Please Enter Employee No. !!");
    document.getElementById("<%=TxtEmpNo.ClientID%>").focus();
    return false;
    }
 }
} 

if(document.getElementById('<%=DdlRelationEmp.ClientID%>').value=="0")
{
 alert('Please Select Relation With Policy Holder/Employee* !!');
 document.getElementById("<%=DdlRelationEmp.ClientID%>").focus();
 return false;
}


var fromdt=document.getElementById('<%=txtFromDate.ClientID %>');
if(fromdt.value.length<1)
{
 alert('Please Enter Policy Start Date !!');
 fromdt.focus();
 return false;
}
if(fromdt.value.length>0)
{
if (isDate1(fromdt.value)==false)
{
fromdt.focus();
return false;
}
}

var todt=document.getElementById('<%=txtToDate.ClientID %>');
if(todt.value.length<1)
{
 alert('Please Enter Policy Closure Date !!');
 todt.focus();
 return false;
}
if(todt.value.length>0)
{
if (isDate1(todt.value)==false)
{
todt.focus();
return false;
}
}

if(date1()==false)
{
return false;
}

var expired=document.getElementById('<%=txtexpired.ClientID %>').value;
 var todt=document.getElementById('<%=txtToDate.ClientID %>').value;
 var array1=expired.split("/");
 var array2=todt.split("/");
 var month1=array1[1];
 var day1=array1[0];
 var year1=array1[2];
 var month2=array2[1];
 var day2=array2[0];
 var year2=array2[2];
 var end =new Date(parseInt(year1,10),parseInt(month1,10),parseInt(day1,10));
 var to =new Date(parseInt(year2,10),parseInt(month2,10),parseInt(day2,10));

 if(to > end)
 {
 var r=confirm("Policy EndDate Exceeding Policy Product End Date. Do You Want to Continue?");
 if (r==true)
  {
   alert("Please Also Change the Dependent Policy Date!!");
   return true;
  }
else
  {
   return false;
  }
 }

var paiddt=document.getElementById('<%=TxtFirstPremDate.ClientID %>');
if(paiddt.value.length<1)
{
 alert('Please Enter First Premium Paid Date !!');
 paiddt.focus();
 return false;
}
if(paiddt.value.length>0)
{
if (isDate1(paiddt.value)==false)
{
paiddt.focus();
return false;
}
}

if(DatePassedCheck(paiddt.value)==false)
{
paiddt.value="";
paiddt.focus();
return false;
}

return true;
}         
</script>

</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" >
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%; text-align:center" class="headerContent">Member Policy Specific Information</div>
<table style="width:100%" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr class="contentBack">
 <td class="contentField" style="width:25%">
 Application No.<sup>*</sup></td>
 <td style="width:25%"><asp:TextBox ID="TxtAppno" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td>
 <td class="contentField" style="width:25%">
 Application Date<sup>*</sup></td>
 <td style="width:25%"><input id="TxtAppDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/>
 <a id="anchor3x" onclick="cal1x.select(document.getElementById('<%=TxtAppDate.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> 
</td>
 </tr>
 <tr>
 <td class="contentField">
 Policy No./URN No.<sup>*</sup></td>
 <td><asp:TextBox ID="Txtpolno" runat="server" MaxLength="50" Width="98%"></asp:TextBox></td>
 <td class="contentField" style="display:none">
 Policy Premium<sup>*</sup></td>
 <td  style="display:none"><asp:TextBox ID="Txtpolprem" runat="server" MaxLength="10" Width="98%"></asp:TextBox></td>
 </tr>
 <tr class="contentBack"  style="display:none">
 <td class="contentField">
 Policy Type<sup>*</sup></td>
 <td><asp:DropDownList ID="ddlpolicytype" runat="server" Width="98%" CssClass="content" >
 </asp:DropDownList> 
  <input type="hidden" id="txtexpired" runat="server" />
 </td>
 <td class="contentField">
 Policy Sum Assured<sup>*</sup></td>
 <td><asp:TextBox ID="Txtpolsum" runat="server" MaxLength="10" Width="98%"></asp:TextBox></td>
 </tr>
 <tr  style="display:none">
 <td class="contentField">
 Member Type<sup>*</sup></td>
 <td>
 <asp:RadioButtonList ID="RadMembType" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem Selected="True" Value="0">Retail</asp:ListItem>
 <%--<asp:ListItem Value="1">Corporate</asp:ListItem>--%>
 <asp:ListItem Value="2">Government</asp:ListItem>
 </asp:RadioButtonList></td>
 <td  class="contentField" >
  <asp:Label ID="LblCorporate" runat="server" Visible="false">Corporate</asp:Label></td>
 <td> <asp:DropDownList ID="ddlcorporate" runat="server" Width="98%" CssClass="content" Visible="false">
 </asp:DropDownList> </td>
 </tr>
 <tr>
 <td class="contentField">
 Relation With Policy Holder/Employee<sup>*</sup></td>
 <td>
 <asp:DropDownList ID="DdlRelationEmp" runat="server" CssClass="content" Width="98%" ></asp:DropDownList>
 </td>
 <td class="contentField"  style="display:none">
 Employee No.</td>
 <td  style="display:none">
 <asp:TextBox ID="TxtEmpNo" runat="server" MaxLength="10" Width="98%"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack"  style="display:none">
 <td class="contentField">
 Policy Start Date<sup>*</sup></td>
 <td><input id="txtFromDate" runat="server" style="width: 121px" maxlength="10" type="text" enableviewstate="true"/>
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"  ondeactivate='date1()'></div> 
</td>
 <td class="contentField">
 Policy Closure Date<sup>*</sup></td>
 <td><input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10"/>
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> 
 </td>
 </tr>
 <tr  style="display:none">
 <td class="contentField">
 First Premium Paid Date<sup>*</sup></td>
 <td><input id="TxtFirstPremDate" runat="server" style="width: 121px" maxlength="10" type="text" enableviewstate="true"/>
 <a id="anchor5x" onclick="cal1x.select(document.getElementById('<%=TxtFirstPremDate.ClientID%>'),'anchor5x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 
</td>
 <td class="contentField">
 Premium Frequency</td>
 <td>
     <asp:DropDownList ID="Ddlfrequency" runat="server">
     <asp:ListItem>Monthly</asp:ListItem>
     <asp:ListItem>Quarterly</asp:ListItem>
     <asp:ListItem>Half Yearly</asp:ListItem>
     <asp:ListItem>Yearly</asp:ListItem>
     <asp:ListItem>One Time</asp:ListItem>
     </asp:DropDownList>
 </td>
 </tr>
 <tr class="contentBack" style="display:none">
 <td class="contentField">
Policy Remarks</td>
 <td colspan="3"><asp:TextBox ID="TxtPolRem" runat="server" MaxLength="4000" Width="98%" TextMode="MultiLine" Rows="5"></asp:TextBox></td>
 </tr>
 <tr style="display:none">
 <td class="contentField"  >
Policy Special Terms & Clauses</td>
 <td colspan="3" >
 <asp:TextBox ID="TxtSpTerms" runat="server" MaxLength="4000" Width="98%" TextMode="MultiLine" Rows="5"></asp:TextBox></td>
 </tr>
 <tr  class="headerContent2"  style="display:none">
 <td>No Claim Bonus (%)</td>
 <td>Total Accrued Bonus
  </td>
 <td colspan="2">Last Update Time</td>
 </tr>
 <tr  style="display:none">
 <td> <asp:Label ID="LblBonus" runat="server"></asp:Label> 
 </td>
 <td>
 <asp:TextBox ID="TxtTotalBonus" runat="server" MaxLength="10" Width="98%"></asp:TextBox>
 </td>
 <td  colspan="2">
  <asp:Label ID="LblUpdateTime" runat="server"></asp:Label> 
 </td>
 </tr>
 <tr  class="headerContent2"  style="display:none">
 <td>Waiting Period at Inception</td>
 <td>Waiting Period
  </td>
 <td colspan="2">Remarks</td>
 </tr>
 <tr  style="display:none">
 <td>
     <asp:Label ID="LblWaitInception" runat="server"></asp:Label> Days
 </td>
 <td>
  <asp:Label ID="LblWaitPeriod" runat="server"></asp:Label> Days
 </td>
 <td>
  <asp:Label ID="LblRemarks" runat="server"></asp:Label>
 </td>
 </tr>
 <tr  class="headerContent2"  style="display:none">
 <td>
 Floater Coverage/Family 
 </td>
 <td>Floater Coverage/Family Member</td>
 <td>Floater Coverage/ Corporate Policy 
  </td>
 <td >Remarks</td>
 </tr>
 <tr  style="display:none">
 <td>
  <asp:TextBox ID="TxtFloaterFamily" runat="server" MaxLength="10" Width="90px" ></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TxtFloaterMember" runat="server" MaxLength="10" Width="90px"></asp:TextBox> 
 </td>
 <td >
  <asp:TextBox ID="TxtFloaterPolicy" runat="server" MaxLength="10" Width="90px"></asp:TextBox> 
 </td>
 <td  >
  <asp:TextBox ID="TxtFloaterRemarks" runat="server"  Width="98%"></asp:TextBox>  
 </td>
 </tr>
 <tr  class="headerContent2"  style="display:none">
 <td>
 Buffer Coverage/Family 
 </td>
 <td>Buffer Coverage/Family Member</td>
 <td>Buffer Coverage/ Corporate Policy 
  </td>
 <td >Remarks</td>
 </tr>
 <tr  style="display:none">
 <td >
  <asp:TextBox ID="TxtBufferFamily" runat="server" MaxLength="10" Width="90px"></asp:TextBox>
 </td>
 <td >
  <asp:TextBox ID="TxtBufferMember" runat="server" MaxLength="10" Width="90px"></asp:TextBox> 
 </td>
 <td >
  <asp:TextBox ID="TxtBufferPolicy" runat="server" MaxLength="10" Width="90px"></asp:TextBox> 
 </td>
 <td  >
  <asp:TextBox ID="TxtBufferRemarks" runat="server" Width="98%"></asp:TextBox>  
 </td>
 </tr>
 <tr  style="display:none">
 <td colspan="4" > 
 <div  class="gridheader">Benefit-Rules Management</div>
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
<contenttemplate>
 <table style="width:100%; "  class="content" id="TR_RuleUpdate" runat="server" visible="false"> 
 <tr class="headerContent2">
 <td>
 Benefit Rule <sup>*</sup></td> <td> Member Premium Zone</td> <td> Member Provider Zone</td>
 <td>Co-Pay % (Network Provider)</td>
  <td>Co-Pay % (Non-Network Provider)</td>
 </tr>
 <tr  style="display:none">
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
 <tr id="Tr1" visible="false" runat="server"  style="display:none">
 <td class="contentbold">
 Rule Description<sup>*</sup></td>
 <td  colspan="4">
  <asp:Label ID="TxtRuleDesc" runat="server"></asp:Label>
 </td>
 </tr>
 <tr  class="headerContent2"  style="display:none">
 <td>Coverage</td>
 <td>Compare Rule
  </td>
 <td>Base Value (Prem. / Sum Assured)</td>
 <td>% <sup>*</sup></td>
 <td>Absolute Value <sup>*</sup></td>
 </tr>
 <tr  style="display:none">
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
 <tr  class="headerContent2"  style="display:none">
 <td>Waiting Period at Inception</td>
 <td>Waiting Period
 </td>
  
 <td colspan="3">Remarks</td>
 </tr>
 <tr  style="display:none">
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
<asp:AsyncPostBackTrigger ControlID="BtnPolicy"></asp:AsyncPostBackTrigger>
</Triggers> 
</asp:UpdatePanel>
 
</td>
</tr>
 <tr  style="display:none">
 <td colspan="4">
  <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Label1" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GVRules" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" 
 HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" OnSelectedIndexChanged="GVRules_SelectedIndexChanged" DataKeyNames="POLICYID,SECTIONID,RULEID,POLICYNO">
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
  <asp:BoundField DataField="SECTIONCODE" HeaderText="Policy Section" /> 
  <asp:BoundField DataField="RULE_REMARKS"  HeaderText="Remarks" />
   <asp:CommandField ShowSelectButton="True"  SelectText="Update" />
 </Columns> 
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BTNUpdate" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>


</table>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:Label ID="LBLMessage" runat="server" CssClass="bluecontentbold" ></asp:Label>
 </contenttemplate> 
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="BtnPolicy"></asp:AsyncPostBackTrigger>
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
 <div class="header">Updating...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
<asp:Button ID="BtnPolicy" runat="server" Text="Update" CssClass="formbuttonb" Width="120px" OnClick="BtnPolicy_OnClick" Visible="false"/>
<div style="height:50px">

</div>
</form>
</body>
</html>
