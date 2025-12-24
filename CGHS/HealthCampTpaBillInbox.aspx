<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampTpaBillInbox.aspx.cs" Inherits="CGHS_HealthCampTpaBillInbox" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>HealthCamps Bill Inbox</title>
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
function Validatesearch()
{
 if(!ValidateDate())
 {
 return false;
 }
 return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
}

function ValidateDate()
 {
 var dt=document.getElementById('<%=txtFromDate.ClientID %>');
 var dt1=document.getElementById('<%=txtToDate.ClientID %>');

 if(dt.value=="" && dt1.value.length>0 )
 {
 alert("Please Enter From Date Also");
 return false;
 }
 if(dt.value.length>0 && dt1.value=="" )
 {
 alert("Please Enter To Date Also");
  return false;
 }
 if(dt.value.length>0 ||dt1.value.length>0 )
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
 if(!date1())
 {
 return false;
 }
 else
 {
 return true;
 }
 }
 else
 {
 return true;
 }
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
 if(!maxdate(36600))
{
return false;
}
else
{
return true;
}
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

function HospcodeSelected(source, eventArgs ) 
 {
 var hospcode=eventArgs.get_value();
 if(hospcode.length>3)
 { 
 document.getElementById("HidHospcode").value=hospcode; 
 } 
}
function ClearHospcode() 
{ 
var a=document.getElementById('<%=hidTpacode.ClientID %>').value; 
 if($find('ACBHosp'))
 {
 $find('ACBHosp').set_contextKey(a); 
 }
 document.getElementById("HidHospcode").value=""; 
}

 function expmisValidate()
 { 
 if(!ValidateDate())
 {
 return false;
 }
 HIDEBTN('btnexp');
 }
 
 function excelValidate()
 { 
 if(!ValidateDate())
 {
 return false;
 }
 HIDEBTN('btnexcel');
 } 
 
 function RTAValidate()
 { 
 if(!ValidateDate())
 {
 return false;
 }
HIDEBTN('btnrta');
 } 
 
function OnlineValidate()
 { 
 if(!ValidateDate())
 {
 return false;
 }
HIDEBTN('btnonexp');
 } 
 
function HIDEBTN(btntype)
{ 

}
 
function SetMasterContextKey()
 { 
var a=document.getElementById('<%=hidTpacode.ClientID %>').value; 
 if($find('ACBHosp'))
 {
 $find('ACBHosp').set_contextKey(a); 
 }
 }

function SpecialChar(input1) 
{

var input= document.getElementById(input1).value;

var str="<";
var str1="/>";
var str2="--";
var str3=";";
if((input.indexOf(str)>=0)||(input.indexOf(str1)>=0)||(input.indexOf(str2)>=0)||(input.indexOf(str3)>=0))
{
alert('Special Characters are not Allowed !!');
document.getElementById(input1).value="";
return false;
}
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table class="content" width="100%">
<tr>
<td style="text-align:center" class="headerContent">Health Camps Management</td>
</tr>
<tr>
<td style="text-align:center">
<asp:DropDownList ID="DdlScheme" runat="server" CssClass="content" ></asp:DropDownList>
<asp:DropDownList ID="DdlZone" runat="server" CssClass="content" > </asp:DropDownList>
<asp:TextBox ID="TxtHospital" runat="server" ></asp:TextBox>
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="TxtHospital" WatermarkText="Enter Hospital Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="ACBHosp" runat="server" MinimumPrefixLength="3" UseContextKey="true" ServiceMethod="GetAffiliatedHospital" ServicePath="../hConnect/HospAff.asmx" OnClientItemSelected ="HospcodeSelected" TargetControlID="TxtHospital"> </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="HidHospcode" />
<input type="hidden" runat="server" id="hidTpacode" />
<asp:DropDownList ID="DdlStatus" runat="server" CssClass="content" ></asp:DropDownList>
</td>
</tr>
<tr>
<td style="vertical-align:top; text-align:center">
<span class="contentbold"> Duration:From </span>
<input id="txtFromDate" runat="server" maxlength="10" type="text" enableviewstate="true"/>
<a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div> 
<span class="contentbold"> &nbsp;&nbsp; To </span> 
<input id="txtToDate" runat="server" type="text" enableviewstate="true" maxlength="10" />
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> 
</td>
</tr>
<tr>
<td style="vertical-align:top; text-align:center">
<asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClick="Btnsearch_Click" OnClientClick="return Validatesearch();" />
</td>
</tr>
<tr>
<td style="vertical-align:top; text-align:center">
<asp:Button ID="BtnUnProcessed" runat="server" Text="UnProcessed" CssClass="formbutton" OnClick="BtnUnProcessed_Click" OnClientClick="return ValidateDate();" />
<asp:Button ID="BtnProcessed" runat="server" Text=" Processed " CssClass="formbutton" OnClick="BtnProcessed_Click" OnClientClick="return ValidateDate();" />
<asp:Button ID="BtnAll" runat="server" Text="All Transactions" CssClass="formbutton" OnClick="BtnAll_Click" OnClientClick="return ValidateDate();" /><br />
</td>
</tr>
<tr>
<td>
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
<asp:GridView CssClass="content" ID="GridEntity" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" AllowPaging="true" PageSize="10" RowStyle-HorizontalAlign="Left" OnRowDataBound="GridEntity_RowDataBound" OnRowCommand="GridEntity_OnRowCommand" DataKeyNames="refno">
 <Columns>
 <asp:TemplateField HeaderText="Lock" >
 <ItemTemplate>
 <asp:ImageButton runat="server" ID="ImgLock"/>
 <asp:HyperLink NavigateUrl="" ID="HlinkBlock" runat="server" ForeColor="red" Visible="false" Target="_blank" ></asp:HyperLink>
 <asp:Button id="lnkUnLock" text="UnLock" runat="server" Visible="false" CommandName="UnLock" CssClass="formbutton" Width="55px"></asp:Button> 
 </ItemTemplate>
 <HeaderStyle HorizontalAlign="Center" />
 </asp:TemplateField>
 <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno"
 DataNavigateUrlFormatString="HealthCampBillDataHistory.aspx?refno={0}" SortExpression="refno" />
 <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital Name" SortExpression="HOSPNAME"/>
 <asp:BoundField DataField="HEALTHSCHEME" HeaderText="Scheme Name" SortExpression="HEALTHSCHEME"/>
 <asp:BoundField DataField="HOSPITAL_ZONE" HeaderText="Zone" SortExpression="HOSPITAL_ZONE"/>
 <asp:BoundField DataField="HC_TALUK" HeaderText="Taluk" SortExpression="HC_TALUK"/>
 <asp:BoundField DataField="HC_VILLAGE" HeaderText="Village" SortExpression="HC_VILLAGE"/>
 <asp:BoundField HeaderText="Date From" DataField="HC_DATE_FROM1" SortExpression="HC_DATE_FROM"/>
 <asp:BoundField HeaderText="Date To" DataField="HC_DATE_TO1" SortExpression="HC_DATE_TO"/>
 <asp:BoundField HeaderText="Duration Days" DataField="DURATION" SortExpression="DURATION"/>
 <asp:BoundField HeaderText="Scheduled By" DataField="APPROVE_BY" SortExpression=""/>
 <asp:BoundField HeaderText="HCC Name/ID" DataField="SUBMIT_BY" SortExpression=""/> 
 <asp:BoundField HeaderText="Submit Time" DataField="SUBMIT_TIME1" SortExpression="SUBMIT_TIME"/>
 <asp:BoundField HeaderText="Response Time" DataField="APPROVE_TIME1" SortExpression="APPROVE_TIME"/>
 <asp:BoundField HeaderText="TAT" DataField="TAT" SortExpression=""/>
 <asp:BoundField HeaderText="Bill Status" DataField="CURRENT_STATUS" SortExpression="CURRENT_STATUS"/>
 <asp:BoundField HeaderText="Bill Amt." DataField="TOTAL_BILL_AMOUNT" SortExpression="TOTAL_BILL_AMOUNT"/>
 <asp:BoundField HeaderText="Approved Amt." DataField="APPROVED_AMOUNT" SortExpression="APPROVED_AMOUNT"/>
 <asp:HyperLinkField Text="HC attendees" HeaderText="HC attendees" DataNavigateUrlFields="refno"
 DataNavigateUrlFormatString="HealthCampAttendee.aspx?refno={0}" SortExpression="" />
<%-- <asp:TemplateField Visible="false">
 <ItemTemplate>
 <asp:Label ID="lblentity" runat="server" Text='<%# Eval("PROVIDER_TYPE") %>' ></asp:Label>
 </ItemTemplate>
 </asp:TemplateField>--%>
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
<asp:asyncPostBackTrigger ControlID="Btnsearch" /> 
<asp:asyncPostBackTrigger ControlID="BtnUnProcessed" /> 
<asp:asyncPostBackTrigger ControlID="BtnProcessed" /> 
<asp:asyncPostBackTrigger ControlID="BtnAll" /> 
 </Triggers>
 </asp:UpdatePanel> 
 
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel3">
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
</td></tr>
</table>
</form>
</body>
</html>
