<%@ Page Title="" Language="C#" MasterPageFile="~/AAT/HS_Wellness_User.master" AutoEventWireup="true" CodeFile="ClinicalMIS.aspx.cs" Inherits="AAT_ClinicalMIS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <link rel="stylesheet" href="../Stylehcon.css" type="text/css"/>
<link type="text/css" href="../Progress.css" rel="stylesheet"/>
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript">
document.write(getCalendarStyles());
</script>
<script type="text/javascript" language="javascript" id="Script1">
    var cal1x = new CalendarPopup("testdiv1");
    var cal2x = new CalendarPopup("testdiv2");
    cal2x.showNavigationDropdowns();
</script>
<script language="javascript" type="text/javascript">

function ValidateDate()
{
var dt=document.getElementById('<%=txtFromDate.ClientID%>');
var dt1=document.getElementById('<%=txtToDate.ClientID%>');
if(dt.value.length>0)
{
if(isDate1(dt.value)==false)
{
dt.focus();
return false;
}
if(isDate1(dt1.value)==false)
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
if(!maxdate(93))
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
function onUpdating(){
var pnlPopup =$get('<%=this.pnlPopup.ClientID%>');
pnlPopup.style.display ='';	
var x=400;
var y=140;
Sys.UI.DomElement.setLocation(pnlPopup,x,y);
}
function onUpdated(){
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
pnlPopup.style.display ='none';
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
var to=new Date(parseInt(year2,10),parseInt(month2,10),parseInt(day2,10));
var difference = to.getTime()-from.getTime();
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

function HIDEBTN(btntype)
{
var timeout=10000;
if(btntype=='btnexp')
{
document.getElementById("<%=Expandmis.ClientID%>").style.visibility='hidden';
setTimeout("document.getElementById('<%=Expandmis.ClientID%>').style.visibility='visible'",10000)
}
}
</script>
 
<table class="content" width="100%" onmouseover="parent.resizeCaller();">
<tr class="contentBack" runat="server"  ID="tpaHeader" >
<td class="contentField" style="width:24%">Hospital Name</td>
<td style="width:26%">
                                    <asp:DropDownList ID="ddltpa" runat="server"  CssClass="content" ></asp:DropDownList>
</td >
<td class="contentField" style="width:23%">District</td>
<td style="width:27%">
 <asp:DropDownList ID="ddlDistrict" runat="server"    CssClass="content"   >
                                    </asp:DropDownList>
</td>
</tr>
<tr >
<td style="width:25%" class="contentbold">
                                    Status</td>
                                <td style="width:25%">
<asp:DropDownList ID="DdlStatus" runat="server" CssClass="content" >
                                        <asp:ListItem Value="">Select Status</asp:ListItem>
    <asp:ListItem Value="PRE-SUBMITTED">PRE-SUBMITTED</asp:ListItem>
    <asp:ListItem Value="SUBMITTED">SUBMITTED</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
<td class="contentField" style="width:23%">PIN</td>
<td style="width:27%">
    <asp:TextBox ID="txtRefno" MaxLength="30"  runat="server"></asp:TextBox></td>
</tr>
<tr >
<td style="width:25%" class="contentbold">
                                    Report Ref No</td>
                                <td style="width:25%">
                                    <asp:TextBox ID="txtReportRefno" MaxLength="30"  runat="server"></asp:TextBox>
                                </td>
<td class="contentField" style="width:23%">Mobile No </td>
<td style="width:27%">
    <asp:TextBox ID="txtMobile" runat="server" MaxLength="10"></asp:TextBox></td>
</tr>
<tr >
<td style="width:25%" class="contentbold">
                                    Patient Name</td>
                                <td style="width:25%">
                                    <asp:TextBox ID="txtPatientName" MaxLength="150"  runat="server"></asp:TextBox>
                                </td>
<td class="contentField" style="width:23%">&nbsp;</td>
<td style="width:27%">
    &nbsp;</td>
</tr>
<tr class="contentBack">
<td class="contentbold" > Duration: From</td>
<td>
 

    <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" readonly="readonly" maxlength="10" />
<a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
<div id="testdiv2" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()' />

</td>
<td class="contentbold" >To</td>
<td ><input id="txtToDate" runat="server" style="width: 121px" type="text" enableviewstate="true" readonly="readonly" maxlength="10"/><a id="anchor2x" onclick="cal2x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> </td>
 </tr>
 
<tr><td colspan="4" style="width:100%; height:200px; vertical-align:top;">
<asp:Button ID="BTNGenerateMIS" runat="server" Text="Generate MIS" CssClass="formbutton" Width="125px"  OnClick="BTNGenerateMIS_Click" /> 
<asp:Button id="Expandmis" runat="server" CssClass="formbutton" Width="125px"   Text="Expanded MIS" OnClick="Expandmis_Click"></asp:Button> 
<br />
    <asp:ObjectDataSource id="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
                                
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional" >
<contenttemplate>
<asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label> 
    <asp:GridView ID="dgrdsearch" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" CaptionAlign="Left" CssClass="content" DataKeyNames="REFNO" DataSourceID="ObjectDataSource1" HorizontalAlign="Left" OnPageIndexChanging="dgrdsearch_PageIndexChanging"   PageSize="10" Width="100%">
                                     <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                Sr No.
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:HyperLinkField DataTextField="REFNO" HeaderText="PIN" SortExpression="REFNO" />
                                        <asp:HyperLinkField  DataTextField="REPORTREFNO" HeaderText="Report Refno" SortExpression="REPORTREFNO" />
                                        
                                        <asp:BoundField DataField="PATIENT_NAME" HeaderText="Patient Name" SortExpression="PATIENT_NAME" />
                                         <asp:BoundField DataField="MOBILE" HeaderText="Mobile No" SortExpression="MOBILE" />
                                         <asp:BoundField DataField="PATIENT_DISTRICT" HeaderText="Patient District" SortExpression="PATIENT_DISTRICT" />
                                        <asp:BoundField DataField="HEIGHTS" HeaderText="Heights" SortExpression="HEIGHTS" />
                                        <asp:BoundField DataField="WEIGHTS" HeaderText="Weights" SortExpression="WEIGHTS" />
                                        <asp:BoundField DataField="BMI" HeaderText="BMI" SortExpression="BMI" />
                                        <asp:BoundField DataField="BPS" HeaderText="BP" SortExpression="BPS" />
                                        <asp:BoundField DataField="PR" HeaderText="PR" SortExpression="PR" />
                                        <asp:BoundField DataField="SUBMIT_STATUS" HeaderText="SUBMIT_STATUS" SortExpression="SUBMIT_STATUS" />
                                        <asp:BoundField DataField="SUBMIT_BY" HeaderText="SUBMIT_BY" SortExpression="SUBMIT_BY" />
                                        <asp:BoundField DataField="SUBMIT_DATE" HeaderText="SUBMIT_DATE" SortExpression="SUBMIT_DATE" />
                                    </Columns>
                                    <HeaderStyle CssClass="gridheader1" HorizontalAlign="Left" />
                                    <AlternatingRowStyle BackColor="GhostWhite" />
                                </asp:GridView>
 </contenttemplate>
 <Triggers>
<asp:AsyncPostBackTrigger ControlID="BTNGenerateMIS" />
 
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
 <div class="header">Loading...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 </td></tr>
 </table>
</asp:Content>

