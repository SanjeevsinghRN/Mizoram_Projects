<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampHospBillInbox.aspx.cs" Inherits="CGHS_HealthCampHospBillInbox" ValidateRequest="false" EnableEventValidation="false"  %>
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
 return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>")); 
}
function FormValidate()
{
var txtPayer=document.getElementById('<%=TxtPayer.ClientID %>');
var payerid=document.getElementById('<%=HidPayerId.ClientID %>').value;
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
<asp:ObjectDataSource id="ObjectDataSource1" runat="server"></asp:ObjectDataSource> 
<asp:ObjectDataSource id="ObjectDataSource2" runat="server"></asp:ObjectDataSource>
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <ContentTemplate>
<table onmouseover="if(top.location!=document.location){parent.resizeCaller();}" class="content" width="100%">
<tr><td style="vertical-align: top; height: 500px; text-align: center">
<div style="WIDTH: 100%" class="headerContent">Health Camps Bill Management </div><br />
<sup>*</sup>
 <asp:TextBox ID="TxtPayer"  runat="server"  style="width: 15%;" OnTextChanged="TxtPayer_TextChanged" AutoPostBack="true" />
 <input type="hidden" id="HidPayerId" runat="server" />
 <ajaxToolkit:AutoCompleteExtender ID="ACETPA" BehaviorID="BIdTPA" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPayer" ServicePath="../hComm/PayerAffAuto.asmx" TargetControlID="TxtPayer" OnClientItemSelected="PayerAutoSelected"></ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETPA" runat="server" TargetControlID="TxtPayer" WatermarkText="Enter Payer/TPA" WatermarkCssClass="watermarked" />
<asp:DropDownList id="DdlPolicy" runat="server"  CssClass="content"> </asp:DropDownList> 
<asp:DropDownList id="ddlHospitalZone" runat="server" CssClass="content"> </asp:DropDownList> 
<asp:DropDownList id="ddlStatus" runat="server" CssClass="content"></asp:DropDownList><br /><br />
<span class="contentbold">Camp Bill Submit Date </span><input style="WIDTH: 100px" id="txtFromDate" type="text" maxlength="10" runat="server" enableviewstate="true" />
<a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg" /></A> <div style="VISIBILITY: hidden; POSITION: absolute; BACKGROUND-COLOR: #f8f8ff" id="testdiv1" ondeactivate="date1()"></div>
<br /><br />
<asp:TextBox id="Textsearch" runat="server" MaxLength="50" Width="30%" />&nbsp; 
<asp:Button id="Btnsearch" runat="server" CssClass="formbutton" OnClientClick="return Validatesearch();" Text="Search" OnClick="Btnsearch_Click"></asp:Button>
<br /><br /><asp:Button id="BtnUnsubmitted" runat="server" CssClass="formbutton" Text="Unsubmitted" OnClick="BtnUnsubmitted_Click" OnClientClick="return FormValidate();"></asp:Button>&nbsp;
<asp:Button id="BtnUnProcessed" runat="server" CssClass="formbutton" Text="UnProcessed" OnClick="BtnUnProcessed_Click" OnClientClick="return FormValidate();"></asp:Button>&nbsp;
<asp:Button id="BtnProcessed" runat="server" CssClass="formbutton" Text=" Processed " OnClick="BtnProcessed_Click" OnClientClick="return FormValidate();"></asp:Button>&nbsp; 
<asp:Button id="BtnAll" runat="server" CssClass="formbutton" Text="All Transactions" OnClick="BtnAll_Click" OnClientClick="return FormValidate();"></asp:Button>&nbsp; <br /><br />

<asp:Label id="Lblmsg" runat="server" CssClass="bluecontentbold"></asp:Label>   
 <asp:GridView id="GridEntity" runat="server" CssClass="content" Width="100%" RowStyle-HorizontalAlign="Left" PageSize="10" AllowPaging="true" DataKeyNames="REFNO" 
 CaptionAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" HorizontalAlign="Left" AllowSorting="True" AutoGenerateColumns="False" OnRowCommand="GridEntity_OnRowCommand" OnRowDataBound="GridEntity_RowDataBound" Visible="false">
 <Columns>
 <asp:TemplateField HeaderText="Lock" >
 <ItemTemplate>
 <asp:ImageButton runat="server" ID="ImgLock"/>
 <asp:HyperLink NavigateUrl="" ID="HlinkBlock" runat="server" ForeColor="red" Visible="false" Target="_blank" ></asp:HyperLink>
 <asp:Button id="lnkUnLock" text="UnLock" runat="server" Visible="false" CommandName="UnLock" CssClass="formbutton" Width="55px"></asp:Button> 
 </ItemTemplate>
 <HeaderStyle HorizontalAlign="Center" />
 </asp:TemplateField>
  <asp:HyperLinkField  DataTextField="REFNO" HeaderText="Ref ID" DataNavigateUrlFields="refno" 
  DataNavigateUrlFormatString="HealthCampBillDataHistory.aspx?REFNO={0}" SortExpression="refno" />
<%-- <asp:HyperLinkField Text="Bill" DataNavigateUrlFields="refno" DataNavigateUrlFormatString="HealthCampBillDataHistory.aspx?REFNO={0}" HeaderText="Bill"  />--%>
 <asp:BoundField DataField="TPANAME" HeaderText="Payer Name" SortExpression="TPANAME"/>
 <asp:BoundField DataField="HEALTHSCHEME" HeaderText="Scheme" SortExpression="PAYER_SCHEME"/> 
 <asp:BoundField HeaderText="Zone" DataField="HOSPITAL_ZONE" SortExpression="HOSPITAL_ZONE"/>
 <asp:BoundField HeaderText="District" DataField="HC_DISTRICT" SortExpression="HC_DISTRICT"/>
 <asp:BoundField HeaderText="Taluk" DataField="HC_TALUK" SortExpression="HC_TALUK"/>
 <asp:BoundField HeaderText="Village" DataField="HC_VILLAGE" SortExpression="HC_VILLAGE"/>
 <asp:BoundField HeaderText="From Date" DataField="HC_DATE_FROM1" SortExpression="HC_DATE_FROM"/>
 <asp:BoundField HeaderText="To Date" DataField="HC_DATE_TO1" SortExpression="HC_DATE_TO"/>
 <asp:BoundField HeaderText="Duration" DataField="DURATION" SortExpression="DURATION"/>
 <asp:BoundField HeaderText="Co-Ordinator" DataField="APPROVE_BY" SortExpression="APPROVE_BY"/> 
 <asp:BoundField DataField="SUBMIT_TIME1" HeaderText="Submit Time" SortExpression="SUBMIT_TIME" />
 <asp:BoundField DataField="APPROVE_TIME1" HeaderText="Approved Time" SortExpression="APPROVE_TIME" />
 <asp:BoundField DataField="TOTAL_BILL_AMOUNT" HeaderText="Bill Amt." SortExpression="TOTAL_BILL_AMOUNT" />
 <asp:BoundField DataField="APPROVED_AMOUNT" HeaderText="Approve Amt." SortExpression="APPROVED_AMOUNT" />
 <asp:BoundField HeaderText="Status" DataField="CURRENT_STATUS" SortExpression="CURRENT_STATUS"/>   
 <asp:BoundField HeaderText="TAT" DataField="TAT" SortExpression="TAT" />  
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView><br/>
 <asp:GridView id="GVUnsumbtted" runat="server" CssClass="content" Width="100%" RowStyle-HorizontalAlign="Left" PageSize="10" AllowPaging="true" DataKeyNames="refno,IS_INDENT"
  CaptionAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" HorizontalAlign="Left" AllowSorting="True" AutoGenerateColumns="False" OnRowCommand="GVUnsumbtted_OnRowCommand" OnRowDataBound="GVUnsumbtted_RowDataBound" OnSelectedIndexChanged="GVUnsumbtted_SelectedIndexChanged" Visible="false"  >
 <Columns>
 <asp:TemplateField HeaderText="Lock" >
 <ItemTemplate>
 <asp:ImageButton runat="server" ID="ImgLock"/>
 <asp:HyperLink NavigateUrl="" ID="HlinkBlock" runat="server" ForeColor="red"  Visible="false" Target="_blank"></asp:HyperLink>
 <asp:Button id="lnkUnLock" text="UnLock" runat="server" Visible="false" CommandName="UnLock"  CssClass="formbutton" Width="55px"></asp:Button> 
 </ItemTemplate>
 <HeaderStyle HorizontalAlign="Center" />
 </asp:TemplateField>
 <asp:TemplateField HeaderText="RefNo">
 <ItemTemplate>
  <asp:LinkButton ID="LBreffno" runat="server" Text='<%# Eval("refno")%>' CommandName="cmdname"></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
<%--  <asp:HyperLinkField  DataTextField="refno" HeaderText="Ref ID" DataNavigateUrlFields="refno,IS_INDENT" 
  DataNavigateUrlFormatString="HealthCampBillRequest.aspx?REFNO={0}&IS_INDENT={1}" SortExpression="refno"/>--%>
 <asp:BoundField DataField="TPANAME" HeaderText="Payer Name" SortExpression="TPANAME"/>
 <asp:BoundField DataField="HEALTHSCHEME" HeaderText="Scheme" SortExpression="HEALTHSCHEME"/> 
 <asp:BoundField HeaderText="Zone" DataField="HOSPITAL_ZONE" SortExpression="HOSPITAL_ZONE"/>
 <asp:BoundField HeaderText="District" DataField="HC_DISTRICT" SortExpression="HC_DISTRICT"/>
 <asp:BoundField HeaderText="Taluk" DataField="HC_TALUK" SortExpression="HC_TALUK"/>
 <asp:BoundField HeaderText="Village" DataField="HC_VILLAGE" SortExpression="HC_VILLAGE"/>
 <asp:BoundField HeaderText="From Date" DataField="HC_DATE_FROM1" SortExpression="HC_DATE_FROM"/>
 <asp:BoundField HeaderText="To Date" DataField="HC_DATE_TO1" SortExpression="HC_DATE_TO"/>
 <asp:BoundField HeaderText="Duration" DataField="DURATION" SortExpression="DURATION"/>
 <asp:BoundField HeaderText="Co-Ordinator" DataField="SUBMIT_BY" SortExpression="SUBMIT_BY"/> 
 <asp:BoundField DataField="SUBMIT_TIME" HeaderText="Schedule Time" SortExpression="SUBMIT_TIME" />
 <asp:BoundField DataField="APPROVE_TIME" HeaderText="Response Time" SortExpression="APPROVE_TIME" /> 
 <asp:BoundField HeaderText="TAT" DataField="TAT" SortExpression="TAT" /> 
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
 </asp:GridView> </td></tr></table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="Btnsearch"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="BtnProcessed"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="BtnAll"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="BtnUnsubmitted"></asp:AsyncPostBackTrigger>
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

 </form>
</body>
</html>
