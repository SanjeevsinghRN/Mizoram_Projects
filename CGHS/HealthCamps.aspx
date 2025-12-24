<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCamps.aspx.cs" Inherits="CGHS_HealthCamps" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>HealthCamps Inbox</title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
  <link rel="stylesheet" href="../../../dhtmlwindow/dhtmlwindow.css" type="text/css" />
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<link rel="stylesheet" href="../dhtmlwindow/dhtmlwindow.css" type="text/css" />
<script type="text/javascript" src="../dhtmlwindow/dhtmlwindow.js"></script>
 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>


<script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1");
 </script>
<script language="javascript" type="text/javascript">

function SetMasterContextKey()
 { 
var a=document.getElementById('<%=hidTpacode.ClientID %>').value; 
 if($find('ACBHosp'))
 {
 $find('ACBHosp').set_contextKey(a); 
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


function ValidateDate()
 {
  var dt=document.getElementById('<%=txtFromDate.ClientID %>');
  var dt1=document.getElementById('<%=txtToDate.ClientID %>');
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
if(!maxdate(181))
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
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=200; 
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
 
 function excelValidate()
 { 
 if(!ValidateDate())
 {
 return false;
 }
 HIDEBTN('btnexcel');
 }  

function HIDEBTN(btntype)
{
var timeout=10000;
if(btntype=='btnexcel')
{
 document.getElementById("<%=BtnExcel.ClientID%>").style.visibility='hidden';
 setTimeout("document.getElementById('<%=BtnExcel.ClientID%>').style.visibility='visible'",10000) 
} 
}

    function Validatesearch() {
        if (document.getElementById('<%=Textsearch.ClientID %>').value.length < 3) {
            alert("Please Enter Search Input of atleast 3 Character");
            document.getElementById('<%=Textsearch.ClientID %>').focus();
            return false;
        }

        if (document.getElementById('<%=Textsearch.ClientID%>').value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById("<%=Textsearch.ClientID%>").value, "Search Text")) {
                return false;
            }
        }
    }

function ShowPopup()
 {
     $find('MPE2').show(); 
     return false;
 } 


function TpaSelected( source, eventArgs ) 
  {
  
  }
function ClearTPACode(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
if(keyCode != 13)
{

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
alert('Special Characters are not Allowed');
document.getElementById(input1).value="";
return false;
}
}
function Confirmation(btn_name)
{ 
    if(AppmtSelectedOrNot())
     {
      return true;
     }
      return false;
}

function AppmtSelectedOrNot()
{
 all=document.getElementsByTagName("input");
 flag=false;
 var rowindex=0;
 count=0;
 for(i=0;i<all.length;i++)
 {
     if(all[i].type=="checkbox")
     { 
           count++;
         if(all[i].checked==true)
         { 
             flag=true;
             break;
         }
     }
 } 
     if(flag)
     {
         rowindex=count;
         return true; 
     }
     else
     {
           alert("Please Select The Hospital");
            return false;
     } 
}
function clospopup()
{
$find('MPE2').hide();
}


</script>
 </head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" autocomplete="off">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <table class="content" width="100%" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <tr>
 <td style="vertical-align:top; text-align:center"> 
 <div style="width:100%;" class="headerContent">
 Health Camps Management 
 </div>
 <br />
  <asp:TextBox ID="TxtHospital" runat="server" ></asp:TextBox>
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="TxtHospital" WatermarkText="Enter Hospital Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="ACBHosp" runat="server" MinimumPrefixLength="3" UseContextKey="true" ServiceMethod="GetAffiliatedHospital" ServicePath="../hConnect/HospAff.asmx" OnClientItemSelected ="HospcodeSelected" TargetControlID="TxtHospital"> </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="HidHospcode" />
<input type="hidden" runat="server" id="hidTpacode" />
 <asp:DropDownList ID="DdlZone" runat="server" CssClass="content" >
 </asp:DropDownList>
 <asp:DropDownList ID="DdlDistrict" runat="server" CssClass="content" >
 </asp:DropDownList> 
 <asp:DropDownList ID="DdlSpeciality" runat="server" CssClass="content" >
 </asp:DropDownList> 
 <asp:DropDownList ID="DdlStatus" runat="server" CssClass="content" Visible="false">
 </asp:DropDownList>
 <br />
 <br />

<input Visible="false" id="txtFromDate" runat="server" style="width: 100px" type="text" enableviewstate="true" maxlength="10" /><a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"></a> 
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div> 

 <span class="contentbold"> &nbsp;&nbsp; </span> 
 <input id="txtToDate" runat="server" Visible="false" style="width: 100px" type="text" enableviewstate="true" maxlength="10"/><a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"></a> 
 
 <asp:TextBox ID="Textsearch" runat="server" Width="300px" MaxLength="50"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click"/>
 <br />
 <br />
 
 <asp:Button ID="BtnUnProcessed" runat="server" Text="UnProcessed" CssClass="formbutton" OnClick="BtnUnProcessed_Click" OnClientClick="return ValidateDate();" Visible="false"/>
  <asp:Button ID="BtnProcessed" runat="server" Text=" Processed " CssClass="formbutton" OnClick="BtnProcessed_Click" OnClientClick="return ValidateDate();" Visible="false"/>
  <asp:Button ID="BtnAll" runat="server" Text="All Transactions" CssClass="formbutton" OnClick="BtnAll_Click" OnClientClick="return ValidateDate();" Visible="false"/>
  <asp:Button ID="BtnUnSubmitted" runat="server" Text="UnSubmitted Bills" CssClass="formbutton" OnClick="BtnUnSubmitted_Click" OnClientClick="return ValidateDate();" Visible="false"/>
 <asp:Button ID="BtnRemind" runat="server" Text=" Reminders " CssClass="formbutton" OnClick="BtnRemind_Click" OnClientClick="Confirmation(this);" Visible="false"/>
 <asp:Button ID="btnManualIndentation" runat="server" Text=" Manual Bill Indent " CssClass="formbutton" OnClick="btnManualIndentation_Click" Visible="false" />  
 <asp:Button ID="btnApprovedSchedules" runat="server" Text=" Approved Schedules " CssClass="formbutton"  OnClick="btnApprovedSchedules_Click"/>
  <asp:Button ID="btnWeeklySchedules" runat="server" Text=" Weekly Schedules " CssClass="formbutton" OnClick="btnWeeklySchedules_Click" />
  <asp:Button ID="btnCancelled" runat="server" Text="Cancelled " CssClass="formbutton" OnClick="btnCancelled_Click"  />
 <asp:Button id="BtnExcel" runat="server" CssClass="formbutton" Text=" EXCEL MIS " OnClientClick="HIDEBTN('btnexcel');" OnClick="BtnExcel_OnClick"  ></asp:Button>
 <br />
 <br />
 
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
<asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <asp:GridView CssClass="content" ID="GridEntity" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="10" RowStyle-HorizontalAlign="Left" OnPageIndexChanging="GridEntity_PageIndexChanging"
 OnRowDataBound="GridEntity_RowDataBound" OnRowCommand="GridEntity_OnRowCommand" OnSorting="GridEntity_Sorting"  DataKeyNames="refno,HID">
 <Columns>
 <%-- <asp:TemplateField HeaderText="Select"  Visible="false">
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect" runat="server"  Visible="false"/>
 </ItemTemplate>
 </asp:TemplateField>--%>
 <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno,HID" 
 DataNavigateUrlFormatString="HealthCampScheduleHistory.aspx?refno={0}&HID={1}" SortExpression="refno" />
  <asp:HyperLinkField Text="Bill" DataNavigateUrlFields="refno" DataNavigateUrlFormatString="HealthCampBillDataHistory.aspx?refno={0}" HeaderText="Bill" Visible="false"/>
 <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital Name" SortExpression="HOSPNAME"/>
 <asp:TemplateField HeaderText="Specialities">
<ItemTemplate>
<asp:LinkButton runat="server" ID="lnkSpecialities" Text="Specialities" CommandArgument='<%# Eval("refno") %>' CommandName="Speciality" />
</ItemTemplate>
</asp:TemplateField>
<asp:BoundField HeaderText="Zone" DataField="ZONE" SortExpression="ZONE"/>
<asp:BoundField HeaderText="District" DataField="DISTRICT" SortExpression="DISTRICT"/>
<asp:BoundField HeaderText="Taluk" DataField="TALUK" SortExpression="TALUK"/>
<asp:BoundField HeaderText="Village" DataField="VILLAGE" SortExpression="VILLAGE"/>
<asp:BoundField HeaderText="Camp Doctor" DataField="CAMPDOCTOR" SortExpression="CAMPDOCTOR"/>
<asp:BoundField HeaderText="Mobile No." DataField="PHONE1" SortExpression="PHONE1"/>
<asp:BoundField HeaderText="Camp Purpose" DataField="CAMPTYPE" SortExpression="CAMPTYPE"/> 
<asp:BoundField HeaderText="Camp: From Date" DataField="FROMDATE" SortExpression="FROMDATE"/>
<asp:BoundField HeaderText="Camp: To Date" DataField="TODATE" SortExpression="TODATE"/>
<asp:BoundField HeaderText="Status" DataField="CURRENTSTATUS" SortExpression="CURRENTSTATUS"/>
<asp:BoundField HeaderText="Payer User" DataField="PAYERUSER" SortExpression="PAYERUSER"/>
<asp:BoundField HeaderText="Provider User" DataField="PROVIDERUSER" SortExpression="PROVIDERUSER" Visible="false"/>
<asp:BoundField HeaderText="Reminded By" DataField="REMINDEDBY" SortExpression="REMINDEDBY" Visible="false"/>
<asp:BoundField HeaderText="Reminded Time" DataField="REMINDEDTIME" SortExpression="REMINDEDTIME" Visible="false"/>
<asp:HyperLinkField DataTextField="refno" HeaderText="Attendees" DataNavigateUrlFields="refno" 
DataNavigateUrlFormatString="TNAttendeeUpload.aspx?refno={0}" SortExpression="refno" />
</Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView>
 
  <asp:Panel ID="divPopUp" runat="server" CssClass="modalPopup" Style="display:none;">
<asp:Panel runat="Server" ID="panelDragHandle" CssClass="headerContent">
<asp:Label runat="server" ID="lblText" Text="Specialities For the RefNo : "></asp:Label><asp:Label ID="lblrefno" runat="server"></asp:Label>
</asp:Panel>
<asp:GridView ID="GvSpec" runat="server" AutoGenerateColumns="false" Width="100%" >
<Columns>
<asp:BoundField DataField="SPECIALITY"  />
</Columns>
</asp:GridView>  
<input type="button" value="Close" onclick='clospopup();' />
</asp:Panel>
<asp:Button runat="server" ID="btnShowModalPopup" style="display:none" />
<ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" X="300" Y="300" 
TargetControlID="btnShowModalPopup" BehaviorID="MPE2" PopupControlID="divPopUp"  PopupDragHandleControlID="panelDragHandle" />
 
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" /> 
 <asp:asyncPostBackTrigger ControlID="BtnUnProcessed" /> 
 <asp:asyncPostBackTrigger ControlID="BtnProcessed" /> 
  <asp:asyncPostBackTrigger ControlID="BtnRemind" /> 
    <asp:asyncPostBackTrigger ControlID="btnManualIndentation" />   
 <asp:asyncPostBackTrigger ControlID="BtnAll" /> 
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 </tr>
 </table>   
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
  </form>
</body>
</html>
