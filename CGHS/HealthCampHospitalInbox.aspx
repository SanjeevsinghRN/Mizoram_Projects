<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampHospitalInbox.aspx.cs" Inherits="CGHS_HealthCampHospitalInbox" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>HealthCamps Inbox</title>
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

</script>
<script language="javascript" type="text/javascript">
function Validatesearch()
{

var search=document.getElementById('<%=Textsearch.ClientID %>').value;
 var payerid=document.getElementById('<%=HidPayerId.ClientID %>').value;
 var txtPayer=document.getElementById('<%=TxtPayer.ClientID %>');
    if(txtPayer.value.length<3 || txtPayer.value=="Enter Payer/TPA")
    {
    alert('Please Enter Payer/TPA !!');
    txtPayer.focus();
    return false;
    }
    if(payerid.length<1)
    {
    alert('Please Enter Valid Payer/TPA !!');
    txtPayer.focus();
    return false;
    }
     if(search.length<3)
    {
     alert('Please Enter atleast 3 characters to search !!');
      return false;
    }     
    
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
 }
 else
 {
 return true;
 }
 }


function FormValidate()
{
 var payerid=document.getElementById('<%=HidPayerId.ClientID %>').value;
 var txtPayer=document.getElementById('<%=TxtPayer.ClientID %>');
    if(txtPayer.value.length<3 || txtPayer.value=="Enter Payer/TPA")
    {
    alert('Please Enter Payer/TPA !!');
    txtPayer.focus();
    return false;
    }
    if(payerid.length<1)
    {
    alert('Please Enter Valid Payer/TPA !!');
    txtPayer.focus();
    return false;
    }
}

function PayerAutoSelected(source, eventArgs) 
{
var txtid=source.get_element().id;
var payer=eventArgs.get_value();
var payerArray=payer.split('|');
if(payerArray.length>1)
{ 
document.getElementById(txtid).value=payerArray[0];
document.getElementById('<%=HidPayerId.ClientID %>').value=payerArray[1];
}
else
{ 
document.getElementById(txtid).value='';
document.getElementById('<%=HidPayerId.ClientID %>').value='';
}
}

function SetMasterContextKey()
 { 
  
     if($find('BIdPkg'))
     {
        $find('BIdPkg').set_contextKey(document.getElementById("HidPayerId").value); 
     }

 }

</script>

 </head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional"><ContentTemplate>
<table onmouseover="if(top.location!=document.location){parent.resizeCaller();}" class="content" width="100%"><tr><td style="vertical-align: top; height: 500px; text-align: center"><div style="WIDTH: 100%" class="headerContent">Health Camps Management </div><br />
<span><%--<asp:DropDownList id="DdlPayer" runat="server" AutoPostBack="true" OnSelectedIndexChanged="DdlPayer_SelectedIndexChanged" CssClass="content"></asp:DropDownList>--%> 
 <asp:TextBox ID="TxtPayer"  runat="server"  style="width: 15%;" OnTextChanged="TxtPayer_TextChanged" AutoPostBack="true" />
 <input type="hidden" id="HidPayerId" runat="server" />
 <ajaxToolkit:AutoCompleteExtender ID="ACETPA" BehaviorID="BIdTPA" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPayer" ServicePath="../hComm/PayerAffAuto.asmx" TargetControlID="TxtPayer" OnClientItemSelected="PayerAutoSelected"></ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETPA" runat="server" TargetControlID="TxtPayer" WatermarkText="Enter Payer/TPA" WatermarkCssClass="watermarked" /></span>

<span class="contentbold"><asp:DropDownList id="DdlPolicy" runat="server" CssClass="content" > </asp:DropDownList> </span>
<span class="contentbold"><asp:DropDownList id="ddlHospitalZone" runat="server" CssClass="content"> </asp:DropDownList> </span>
<span class="contentbold"><asp:DropDownList id="ddlStatus" runat="server" CssClass="content" ></asp:DropDownList> </span><br /><br />
<span class="contentbold">HealthCamp Start Date </span><input style="WIDTH: 100px" id="txtFromDate" type="text" maxLength="10" runat="server" enableviewstate="true" />
<a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg" /></A> <div style="VISIBILITY: hidden; POSITION: absolute; BACKGROUND-COLOR: #f8f8ff" id="testdiv1" ondeactivate="date1()"></div>
<span class="contentbold"> &nbsp;&nbsp; To </span> 
 <input id="txtToDate" runat="server" style="width: 100px" type="text" enableviewstate="true" maxlength="10"/><a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> 

 <br /><br /><asp:TextBox id="Textsearch" runat="server" MaxLength="50" Width="300px"></asp:TextBox> 
 <asp:Button id="Btnsearch" onclick="Btnsearch_Click" runat="server" CssClass="formbutton" OnClientClick="return Validatesearch();" Text="Search"></asp:Button>
 <br /><br /><asp:Button id="BtnUnProcessed" runat="server" CssClass="formbutton" Text="UnProcessed" OnClick="BtnUnProcessed_Click" OnClientClick="return FormValidate();" Visible="false"></asp:Button>&nbsp;
 <asp:Button id="BtnProcessed" runat="server" CssClass="formbutton" Text=" Processed " OnClick="BtnProcessed_Click" OnClientClick="return FormValidate();" Visible="false"></asp:Button>&nbsp; 
 <asp:Button id="BtnAll" runat="server" CssClass="formbutton" Text="All Transactions" OnClick="BtnAll_Click" OnClientClick="return FormValidate();" Visible="false" ></asp:Button>&nbsp;  
  <asp:Button ID="btnApprovedSchedules" runat="server" Text=" Approved Schedules " CssClass="formbutton" OnClick="btnApprovedSchedules_Click" OnClientClick="return FormValidate();"/>&nbsp;
  <asp:Button ID="btnWeeklySchedules" runat="server" Text=" Weekly Schedules " CssClass="formbutton"  OnClick="btnWeeklySchedules_Click" OnClientClick="return FormValidate();"/>
  <asp:Button id="btnCancelled" runat="server" CssClass="formbutton" Text=" Cancelled " OnClick="btnCancelled_Click" OnClientClick="return FormValidate();" ></asp:Button>&nbsp; 
  <br /><br />
 <asp:ObjectDataSource id="ObjectDataSource1" runat="server"></asp:ObjectDataSource>
 <asp:Label id="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>
 
 <asp:GridView id="GridEntity" runat="server" CssClass="content" Width="100%" RowStyle-HorizontalAlign="Left" PageSize="10" AllowPaging="true" 
 CaptionAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" HorizontalAlign="Left" AllowSorting="True" AutoGenerateColumns="False" OnRowDataBound="GridEntity_RowDataBound" 
 OnRowCommand="GridEntity_OnRowCommand" DataKeyNames="REFNO">
 <Columns>
 <asp:TemplateField HeaderText="Mail" Visible="false">
 <ItemTemplate>
 <asp:ImageButton runat="server" ID="ImageButton1" ImageUrl="" CommandName="" CommandArgument=""/>
 </ItemTemplate>
 <HeaderStyle HorizontalAlign="Center" />
 <ItemStyle HorizontalAlign="Center" />
 </asp:TemplateField>
 <asp:TemplateField HeaderText="Lock"  Visible="false">
 <ItemTemplate>
 <asp:ImageButton runat="server" ID="ImgLock"/>
 <asp:HyperLink NavigateUrl="" id="HlinkBlock" runat="server" ForeColor="red" Visible="false" Target="_blank" ></asp:HyperLink>
 <asp:Button id="lnkUnLock" text="UnLock" runat="server" Visible="false" CommandName="UnLock" CssClass="formbutton" Width="55px"></asp:Button> 
 </ItemTemplate>
 <HeaderStyle HorizontalAlign="Center" />
 </asp:TemplateField> 
 <asp:HyperLinkField DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno,HID" 
 DataNavigateUrlFormatString="HealthCampScheduleHistory.aspx?REFNO={0}&HID={1}" SortExpression="refno" />
<%-- <asp:HyperLinkField Text="Bill" DataNavigateUrlFields="refno" DataNavigateUrlFormatString="HealthCampBillDataHistory.aspx?REFNO={0}" HeaderText="Bill" />--%>
 <asp:BoundField DataField="TPANAME" HeaderText="Payer Name" SortExpression="TPANAME"/>
 <asp:BoundField DataField="POLICYNAME" HeaderText="Scheme" SortExpression="POLICYNAME"/> 
 <asp:BoundField HeaderText="Zone" DataField="HOSPITAL_ZONE" SortExpression="HOSPITAL_ZONE"/>
 <asp:BoundField HeaderText="District" DataField="HC_DISTRICT" SortExpression="HC_DISTRICT"/>
 <asp:BoundField HeaderText="Taluk" DataField="HC_TALUK" SortExpression="HC_TALUK"/>
 <asp:BoundField HeaderText="Village" DataField="HC_VILLAGE" SortExpression="HC_VILLAGE"/>
 <asp:BoundField HeaderText="From Date" DataField="HC_DATE_FROM" SortExpression="HC_DATE_FROM"/>
 <asp:BoundField HeaderText="To Date" DataField="HC_DATE_TO" SortExpression="HC_DATE_TO"/>
 <asp:BoundField HeaderText="Duration" DataField="DURATION" SortExpression="DURATION"/>
 <asp:BoundField HeaderText="Co-Ordinator" DataField="SUBMIT_BY" SortExpression="SUBMIT_BY"/> 
 <asp:BoundField DataField="SUBMIT_TIME" HeaderText="Submit Time" SortExpression="SUBMIT_TIME" />
 <asp:BoundField DataField="APPROVE_TIME" HeaderText="Response Time" SortExpression="APPROVE_TIME" Visible="false"/>
 <asp:BoundField HeaderText="Status" DataField="CURRENT_STATUS" SortExpression="CURRENT_STATUS"/> 
 <asp:BoundField HeaderText="TAT" DataField="TAT" SortExpression="TAT" Visible="false"/> 
 <asp:HyperLinkField DataTextField="refno" HeaderText="Attendee" DataNavigateUrlFields="refno" 
 DataNavigateUrlFormatString="TNAttendeeUpload.aspx?refno={0}" SortExpression="refno" />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView> </td></tr></table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="Btnsearch"></asp:AsyncPostBackTrigger>
<%--<asp:AsyncPostBackTrigger ControlID="DdlPayer"></asp:AsyncPostBackTrigger>--%>
<asp:AsyncPostBackTrigger ControlID="GridEntity"></asp:AsyncPostBackTrigger>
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
 </form>
</body>
</html>
