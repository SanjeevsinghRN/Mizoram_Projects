<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FM_Refund.aspx.cs" Inherits="Payer_FM_Refund" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Online Refund Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
  <link rel="stylesheet" href="../dhtmlwindow/dhtmlwindow.css" type="text/css" />
 <script type="text/javascript" language="JavaScript" src="../dhtmlwindow/dhtmlwindow.js" ></script>
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles()); 
 </script>
<script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1");
cal1x.offsetX=-300;
cal1x.offsetY=-100;
var today = new Date();
var thisYear =today.getFullYear();
var thisMonth = today.getMonth();
var thisDay = today.getDate(); 
var disablemonth = new Date(thisYear, thisMonth, thisDay-7);
cal1x.addDisabledDates(null,formatDate(disablemonth,"MM/dd/yyyy")); 
 </script> 

 <script type="text/javascript" language="javascript">
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 var gridView = $get('<%= this.GVRefundData.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
 var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup); 
 var x=gridViewBounds.x;
 var y=gridViewBounds.y+50; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 } 
 </script>
 
 <script language="javascript" type="text/javascript">
function LoadHistory(val)
{
dhtmlwindow.open('googlebox', 'iframe', 'FM_RefundHistory.aspx?refno='+val+'', 'Cashless Claims Refund Payment History', 'width=800px,height=400px,resize=1,scrolling=1,center=1');
return false;
}

function validate_checkbox(rdo)
{
 all=document.getElementsByTagName("input");
 count=0;
 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 {
 if(all[i].checked==true)
 {
 count++;
 }
 }
 }
 
 if(count>1)
 {
 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 {
 all[i].checked=false; 
 } 
 }
 }
 if(count!=0)
 {
 rdo.checked=true;
 }
}

function Confirmation(btn_name)
{
if(EFTSelectedOrNot())
{
var gridViewId = '<%=GVRefundData.ClientID%>';
var gridViewCtl = document.getElementById(gridViewId);
var eftfile =gridViewCtl.rows[rowindex].cells[1].innerHTML;
document.getElementById('<%=Label1.ClientID%>').innerHTML=eftfile;
document.getElementById('<%=LblEftfile.ClientID%>').innerHTML=eftfile;
if(btn_name=="newrefund")
{ 
$find('MPE3').show(); 
return false;
}
else if(btn_name=="confirm")
{ 
$find('MPE1').show(); 
return false;
}
else if(btn_name=="cancel")
{  
$find('MPE2').show(); 
return false;
}  
} //if EFT selected
else
{ 
return false;
}
}

function EFTSelectedOrNot()
{
 all=document.getElementsByTagName("input");
 flag=false;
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
 alert("Please Select a Claims Refund !");
 return false;
 }
}

function ShowHideButtons(type)
{
var elem = document.getElementById("<%=BtnEFT.ClientID%>"); 
var elem1 = document.getElementById("<%=BtnConfirmPay.ClientID%>"); 
var elem2 = document.getElementById("<%=BtnCancel.ClientID%>"); 
var elem3 = document.getElementById("<%=DdlProvider.ClientID%>"); 
if(type=="onload")
{
  elem1.style.display = 'none';
  elem1.style.visibility = 'hidden'; 
  elem2.style.display = 'none';
  elem2.style.visibility = 'hidden';
  
}
else
{
  elem.style.display = 'none';
  elem.style.visibility = 'hidden'; 
  elem3.style.display = 'none';
  elem3.style.visibility = 'hidden'; 
  
  elem1.style.display = '';
  elem1.style.visibility = 'visible'; 
  elem2.style.display = '';
  elem2.style.visibility = 'visible';
} 
}

function Validatesearch()
{
return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
}

function PageLoad(type)
{
//ShowHideButtons('onload');
if(top.location!=document.location)
{
parent.resizeCaller();
}
}

function validateReqRefund()
{
if(document.getElementById('<%=TxtRefundReason.ClientID%>').value.length<3)
 {
 alert("Please Enter Refund Request Reason !!!");
 document.getElementById('<%=TxtRefundReason.ClientID%>').focus();
 return false;
 }
}
function validateConfirmPayment()
{
if(document.getElementById('<%=DdlBank.ClientID%>').value=="0")
 {
 alert("Please Select Bank !!!");
 document.getElementById('<%=DdlBank.ClientID%>').focus();
 return false;
 }
 if(document.getElementById('<%=TxtEFTID.ClientID%>').value.length<3)
 {
 alert("Please Enter Bank EFT Ref Id/Cheque No.!!!");
 document.getElementById('<%=TxtEFTID.ClientID%>').focus();
 return false;
 }
 if(document.getElementById('<%=txtFromDate.ClientID%>').value.length!=10)
 {
 alert("Please Enter Online EFT/Cheque Date Time!!");
 document.getElementById('<%=txtFromDate.ClientID%>').focus();
 return false;
 }
 if (isDate1(document.getElementById('<%=txtFromDate.ClientID%>').value)==false)  
 {
   document.getElementById('<%=txtFromDate.ClientID%>').focus();
    return false;
 }
 if(document.getElementById('<%=TxtNetRefund.ClientID%>').value.length<3)
 {
 alert("Please Enter Confirmation Refunded Amt. !!!");
 document.getElementById('<%=TxtNetRefund.ClientID%>').focus();
 return false;
 }
 if(document.getElementById('<%=TxtConfRem.ClientID%>').value.length<3)
 {
 alert("Please Enter Confirmation Remarks !!");
 document.getElementById('<%=TxtConfRem.ClientID%>').focus();
 return false;
 }
}

function validateCancelPayment()
{
 if(document.getElementById('<%=TxtCancelremarks.ClientID%>').value.length<3)
 {
 alert("Please Enter Cancellation Remarks !!");
 document.getElementById('<%=TxtCancelremarks.ClientID%>').focus();
 return false;
 }
}
function ValidateMinute()
{
 var Min = document.getElementById('<%=TxtMin.ClientID%>').value; 
 if(parseInt(Min)>59)
 { 
 document.getElementById('<%=TxtMin.ClientID%>').value="59";
 } 
}

 </script>
 
 <script language="javascript" type="text/javascript" >
function txtvalidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 		
if(keyCode >= 48 && keyCode <= 57)
{
return true;
}
else if((keyCode ==8))
{
return true;
} 	
else
{
	return false;
}
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="PageLoad();">
 <form id="form1" runat="server">
  <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <table style="width:100%;">
  <tr>
  <td style="height:600px; vertical-align:top;"> 
 <input type="hidden" id="pid_hidden" runat="server" />
 <div style="width:100%" class="headerContent">Claims Refund Payment Management </div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" />
 <br />
 <br />
 <asp:DropDownList ID="DdlProvider" runat="server" AutoPostBack="true" CssClass="content" Width="200px" OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged"  >
 </asp:DropDownList> &nbsp;
 <asp:Button ID="BtnEFT" runat="server" Text="New Refund" CssClass="formbutton" Width="120px" OnClientClick="return Confirmation('newrefund');" OnClick="BtnEFT_Click"  />
 <asp:Button ID="BtnConfirmPay" runat="server" Text="Confirm Refund" CssClass="formbutton" Width="110px"  OnClientClick="return Confirmation('confirm');" OnClick="BtnConfirmPay_Click"/>&nbsp; 
 <asp:Button ID="BtnCancel" runat="server" Text="Cancel Refund" CssClass="formbutton" Width="110px" OnClientClick="return Confirmation('cancel');" OnClick="BtnCancel_Click"/>&nbsp; 
 <asp:Button ID="BtnCancelled" runat="server" Text="Cancelled" CssClass="formbutton" Width="100px" OnClick="BtnCancelled_Click" />&nbsp;
 <asp:Button ID="BtnPaid" runat="server" Text="Paid Refund" CssClass="formbutton" Width="100px" OnClick="BtnPaid_Click" />&nbsp;
 <asp:Button ID="BtnUnPaid" runat="server" Text="UnPaid Refund" CssClass="formbutton" Width="100px" OnClick="BtnUnPaid_Click"  />
 <br />
 <br />

 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 
 <div style="width:100%"> 
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:GridView CssClass="content" ID="GVRefundData" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" DataKeyNames="netpayble"
 CaptionAlign="Left" AllowPaging="true" PageSize="50" OnRowDataBound="GVRefundData_OnRowDataBound" OnPageIndexChanging="GVRefundData_PageIndexChanging" >
 <Columns>
 <asp:TemplateField>
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect" runat="server"  OnLoad="CheckBox_Load" />
 </ItemTemplate>

 </asp:TemplateField>
 <asp:BoundField DataField="refno" HeaderText="Ref Id" SortExpression="refno" />
 <asp:HyperLinkField DataNavigateUrlFields="refno" DataTextField="hid" HeaderText="History Id" /> 
 <asp:BoundField DataField="pr_name" HeaderText="Patient" SortExpression="pr_name" />
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Provider" SortExpression="ENTITYNAME" />
 <asp:BoundField DataField="PR_TPAID" HeaderText="Member Id" SortExpression="PR_TPAID"/>
 <asp:BoundField DataField="BILLTOT" HeaderText="Bill Amt." SortExpression="BILLTOT"/>
 <asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="App Amt." SortExpression="CLAIMAPPAMOUNT" />
 <asp:BoundField DataField="netpayble" HeaderText="Net Paid Amt." SortExpression="netpayble" />
   <asp:BoundField DataField="refundreqamt" HeaderText="Req. Refund Amt" SortExpression="refundreqamt"/>
 <asp:BoundField DataField="reqremarks" HeaderText="Refund Reason" />
 <asp:BoundField DataField="reqby" HeaderText="Requested By"  />
 <asp:BoundField DataField="reqtime1" HeaderText="Request Time"  />
  <asp:BoundField DataField="refundedamt" HeaderText="Refunded Amt" SortExpression="refundedamt" />
  <asp:BoundField DataField="refundedst" HeaderText="Refunded ST" SortExpression="refundedst"/>
 <asp:BoundField DataField="refundconfrem" HeaderText="Confirmation Remarks" />
 <asp:BoundField DataField="refundconfby" HeaderText="Confirmed By" />
  <asp:BoundField DataField="REFUNDCONFTIME1" HeaderText="Confirmation Time"  />
 <asp:BoundField DataField="STATUS" HeaderText="Refund Status" SortExpression="STATUS">
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>

 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center" Font-Size="10px" />
 </asp:GridView>
</div>

 
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" />  
 <asp:asyncPostBackTrigger ControlID="BtnPaid" />
 <asp:asyncPostBackTrigger ControlID="BtnUnPaid" />
 <asp:asyncPostBackTrigger ControlID="BtnEFT" /> 
 <asp:asyncPostBackTrigger ControlID="BtnCancelled" />
 <asp:asyncPostBackTrigger ControlID="DdlProvider" />

 </Triggers>
 </asp:UpdatePanel>  
   

 <asp:Panel ID="PanelCancel" runat="server" Style="display: none; width:800px" CssClass="modalPopup">
 <div class="contents">
 <asp:Panel ID="Panel4" runat="server" CssClass="headerContent">
 Are You Sure to Cancel <asp:Label id="LblEftFile1" runat="server"></asp:Label> 's Claim Refund? 
 </asp:Panel> 
 Please Enter Cancellation Remarks:<sup>*</sup> <br /><asp:TextBox ID="TxtCancelremarks" runat="server" Width="90%" MaxLength="100"></asp:TextBox>
 </div>
 <br /> 
 <div style="text-align: center;"> 
 <asp:Button ID="BtnCancelYes" runat="server" Text="OK" Width="80" CssClass="formbutton" OnClientClick="return validateCancelPayment();" OnClick="BtnCancelYes_Click" />&nbsp;&nbsp;
 <asp:Button ID="BtnCancelNo" runat="server" Width="80" Text="Cancel" CssClass="formbutton"/> 
 <input type="hidden" id="HidTarget" runat="server" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="HidTarget" BehaviorID="MPE2" 
 PopupControlID="PanelCancel" X="60" Y="120"
 CancelControlID="BtnCancelNo" PopupDragHandleControlID="Panel4" /> 
 
 <asp:Panel ID="PanelConfirm" runat="server" Style="display:none; width:90%" CssClass="modalPopup">
 <div class="contents">
 <asp:Panel ID="Panel2" runat="server" CssClass="headerContent">
 Are You Sure to Confirm Ref ID <asp:Label id="LblEftfile" runat="server"></asp:Label> 's Claim Refund? 
 </asp:Panel> 
 <table style="width:100%" class="content">
 <tr class="headerContent2"> 
 <td style="width:25%"> Bank Name<sup>*</sup></td>
 <td style="width:23%"> Bank EFT Ref Id/Cheque No.<sup>*</sup></td>
 <td style="width:35%"> Online EFT/Cheque Date Time<sup>*</sup></td>
 <td style="width:17%"> Refunded Amt.<sup>*</sup></td>
 </tr>
 <tr>
 <td>
  <asp:DropDownList ID="DdlBank" runat="server" CssClass="content" Width="98%">
   </asp:DropDownList>
 </td>
 <td><asp:TextBox ID="TxtEFTID" runat="server" Width="98%" MaxLength="30"></asp:TextBox></td>
 <td>
 <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION:absolute; background-color:#f8f8ff" ></div> 
 <asp:DropDownList id="ddlhour" runat="server" CssClass="content" >
 <asp:ListItem>01</asp:ListItem>
 <asp:ListItem>02</asp:ListItem>
 <asp:ListItem>03</asp:ListItem>
 <asp:ListItem>04</asp:ListItem>
 <asp:ListItem>05</asp:ListItem>
 <asp:ListItem>06</asp:ListItem>
 <asp:ListItem>07</asp:ListItem>
 <asp:ListItem>08</asp:ListItem>
 <asp:ListItem>09</asp:ListItem>
 <asp:ListItem>10</asp:ListItem>
 <asp:ListItem>11</asp:ListItem>
 <asp:ListItem>12</asp:ListItem>
 </asp:DropDownList><asp:TextBox ID="TxtMin" MaxLength="2" Text="0" runat="server" CssClass="content" ></asp:TextBox><asp:DropDownList id="ddlampm" runat="server" CssClass="content">
 <asp:ListItem>AM</asp:ListItem>
 <asp:ListItem>PM</asp:ListItem>
 </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NUD1" runat="server" Step="1" TargetControlID="TxtMin" Minimum="0" Maximum="59" Width="39" Tag="1" /> 

 </td>
 <td>
 <asp:TextBox ID="TxtNetRefund" runat="server" Width="98%" MaxLength="10"></asp:TextBox> 
 </td>
 </tr>
 <tr class="headerContent2"> 
 <td>Refunded Service Tax Amt.</td>
 <td colspan="3" > Confirmation Remarks<sup>*</sup></td>
 </tr>
 <tr>
 <td><asp:TextBox ID="TxtRefundST" runat="server" Width="98%" MaxLength="10"></asp:TextBox></td>
 <td colspan="3"><asp:TextBox ID="TxtConfRem" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
 </tr>
 </table>
  </div>
 <br /> 
 <div style="text-align: center;"> 
 <asp:Button ID="BtnConfYes" runat="server" Text="Confirm" Width="100" CssClass="formbutton" OnClientClick="return validateConfirmPayment();" OnClick="BtnConfYes_Click" />&nbsp;&nbsp;
 <asp:Button ID="BtnConfNo" runat="server" Width="100" Text="Cancel" CssClass="formbutton"/> 
 <input type="hidden" id="HidEftId" runat="server" />
 </div> 
 </asp:Panel>
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="HidEftId" BehaviorID="MPE1" 
 PopupControlID="PanelConfirm" X="60" Y="120"
 CancelControlID="BtnConfNo" PopupDragHandleControlID="Panel2" /> 

 
 
 <asp:Panel ID="Panel1" runat="server" Style="display:none; width:800px" CssClass="modalPopup">
 <div class="contents">
 <asp:Panel ID="Panel3" runat="server" CssClass="headerContent">
 Are You Sure to Request Refund for Claims Ref ID <asp:Label id="Label1" runat="server"></asp:Label>? 
 </asp:Panel> 
 <table style="width:100%" class="content">
 
 <tr class="headerContent2"> 
 <td style="width:25%">Requested Refund Amt.</td>
 <td colspan="3" style="width:75%"> Refund Request Reason<sup>*</sup></td>
 </tr>
 <tr>
 <td><asp:TextBox ID="TxtReqRefund" runat="server" Width="98%" MaxLength="10"></asp:TextBox></td>
 <td colspan="3"><asp:TextBox ID="TxtRefundReason" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
 </tr>
 </table>
  </div>
 <br /> 
 <div style="text-align: center;"> 
 <asp:Button ID="BtnConfirmRefundReq" runat="server" Text="Confirm" Width="100" CssClass="formbutton" OnClientClick="return validateReqRefund();"  OnClick="BtnConfirmRefundReq_Click"  />&nbsp;&nbsp;
 <asp:Button ID="BtnCancelRefundReq" runat="server" Width="100" Text="Cancel" CssClass="formbutton"/> 
 <input type="hidden" id="Hidden1" runat="server" />
 </div> 
 </asp:Panel>
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="Hidden1" BehaviorID="MPE3" 
 PopupControlID="Panel1" X="120" Y="120"
 CancelControlID="BtnCancelRefundReq" PopupDragHandleControlID="Panel3" /> 


 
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
 </td>
 </tr>
 </table>
 </div>
 
 </form>
</body>
</html>
