<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FM_PaymentFailure.aspx.cs" Inherits="Payer_FM_PaymentFailure" EnableSessionState="ReadOnly" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Online Payment Failure Management Platform </title>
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
 var gridView = $get('<%= this.GridEFTData.ClientID %>'); 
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
var rowindex=0;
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
var gridViewId = '<%=GridEFTData.ClientID%>';
var gridViewCtl = document.getElementById(gridViewId);
var eftfile =gridViewCtl.rows[rowindex].cells[1].innerHTML;
document.getElementById('<%=LblEftfile.ClientID%>').innerHTML=eftfile;
if(btn_name=="confirm")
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
alert("Please Select the Ref No. Create Claims Payment Failure Details !");
return false;
}
}

function Validatesearch()
{
return validateSearchinput(document.getElementById("<%=Textsearch.ClientID%>"));
}


function validateConfirmPayment()
{
if(document.getElementById('<%=TxtEFTID.ClientID%>').value.length<3)
{
alert("Please Enter Informed By !!");
document.getElementById('<%=TxtEFTID.ClientID%>').focus();
return false;
}
if(document.getElementById('<%=txtFromDate.ClientID%>').value.length!=10)
{
alert("Please Enter Information Date Time !!");
document.getElementById('<%=txtFromDate.ClientID%>').focus();
return false;
}
if (isDate1(document.getElementById('<%=txtFromDate.ClientID%>').value)==false)  
{
document.getElementById('<%=txtFromDate.ClientID%>').focus();
return false;
}
if(document.getElementById('<%=TxtConfRem.ClientID%>').value.length<3)
{
alert("Please Enter Payment Failure Reason !!");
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
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
  <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <table style="width:100%;" >
  <tr>
  <td style="height:300px; vertical-align:top;"> 
 <input type="hidden" id="pid_hidden" runat="server" />
 <div style="width:100%" class="headerContent">Payment Failure Details Management </div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" />
 <br />
 <br />
 <asp:DropDownList ID="DdlProvider" runat="server" AutoPostBack="true" CssClass="content" Width="200px" OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged"  >
 </asp:DropDownList> &nbsp;
 <asp:Button ID="BtnEFT" runat="server" Text="Add/Edit Payment Failure" CssClass="formbutton" Width="170px" OnClientClick="return Confirmation('confirm');"   />
  <asp:Button ID="BtnCancelled" runat="server" Text="Cancel Failure Data" CssClass="formbutton" Width="140px" OnClientClick="return Confirmation('cancel');"  />&nbsp;
 <asp:Button ID="BtnFailedPayment" runat="server" Text="Failed Payments" CssClass="formbutton" Width="140px" OnClick="BtnCancelled_Click" />&nbsp;
 <asp:Button ID="BtnExcel" runat="server" Text="Excel MIS" CssClass="formbutton" Width="130px" OnClick="BtnExcel_Click"  />
 <br />
 <br />

 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 
 <div style="width:100%"> 
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:GridView CssClass="content" ID="GridEFTData" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" DataKeyNames="HOSPITAL_CODE"
 CaptionAlign="Left" AllowPaging="true" PageSize="20"   >
 <Columns>
 <asp:TemplateField>
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect" runat="server" OnLoad="CheckBox_Load" />
 </ItemTemplate>
 </asp:TemplateField>
 <asp:BoundField DataField="refno" HeaderText="Ref No" SortExpression="refno" />
  <asp:BoundField DataField="HISTORYID" HeaderText="History Id" SortExpression="HISTORYID"  />
  <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital Name" SortExpression="HOSPNAME"/>
 <asp:BoundField DataField="APPROVED_AMOUNT" HeaderText="App Amt." SortExpression="APPROVED_AMOUNT" />
 <asp:HyperLinkField DataNavigateUrlFields="EFTFILEID" DataTextField="EFTFILEID" HeaderText="EFT File Id" DataNavigateUrlFormatString="FM_EFT_Data.aspx?EFTFILEID={0}" Target="_blank" SortExpression="EFTFILEID" /> 
<asp:BoundField DataField="BILLTOT" HeaderText="Payable Amt" SortExpression="BILLTOT"/>
<asp:BoundField DataField="INFORMBY" HeaderText="Informed By" SortExpression="INFORMBY" />
 <asp:BoundField DataField="INFORMTIME" HeaderText="Information Time" SortExpression="INFORMTIME1" />
 <asp:BoundField DataField="FAILURE_REASON" HeaderText="Payment Failure Reason" />
 <asp:BoundField DataField="FAILURECANCELREM" HeaderText="Failure Cancellation Reason" />
 <asp:BoundField DataField="FAILURE_ENTRYBY" HeaderText="Entered By" SortExpression="FAILURE_ENTRYBY" />
 <asp:BoundField DataField="FAILURE_ENTRYBYTIME" HeaderText="Entry Time" SortExpression="FAILURE_ENTRYBYTIME1" />
 <asp:BoundField DataField="FAILURESTATUS" HeaderText="Status" SortExpression="FAILURESTATUS">
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>

 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center" Font-Size="10px" />
 </asp:GridView>
</div>

 
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" />  
 <asp:asyncPostBackTrigger ControlID="BtnEFT" /> 
 <asp:asyncPostBackTrigger ControlID="BtnCancelled" />
  <asp:asyncPostBackTrigger ControlID="BtnFailedPayment" />
 <asp:asyncPostBackTrigger ControlID="DdlProvider" />
 <asp:asyncPostBackTrigger ControlID="BtnConfYes" />
 <asp:asyncPostBackTrigger ControlID="BtnCancelYes" />  
 </Triggers>
 </asp:UpdatePanel>  
   
 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Panel ID="PanelCancel" runat="server" Style="display: none; width:500px" CssClass="modalPopup">
 <div class="contents" style="width:100%">
 <asp:Panel ID="Panel4" runat="server" CssClass="headerContent">
 Are You Sure to Cancel Payment Failure Data for <asp:Label id="LblEftFile1" runat="server"></asp:Label> ? 
 </asp:Panel> 
 Please Enter Cancellation Remarks:<sup>*</sup> <br />
 <asp:TextBox ID="TxtCancelremarks" runat="server" Width="95%" MaxLength="500"></asp:TextBox>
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
 PopupControlID="PanelCancel" 
 CancelControlID="BtnCancelNo" PopupDragHandleControlID="Panel4" /> 
 </contenttemplate>
 </asp:UpdatePanel> 
 
<asp:UpdatePanel id="UpdatePanel4" runat="server" UpdateMode="Conditional">
 <contenttemplate>  
 <asp:Panel ID="PanelConfirm" runat="server" Style="display:none; width:900px" CssClass="modalPopup">
 <div class="contents">
 <asp:Panel ID="Panel2" runat="server" CssClass="headerContent">
 Are You Sure to Confirm Ref ID <asp:Label id="LblEftfile" runat="server"></asp:Label> 's Claim Payment Failure? 
 </asp:Panel> 
 <table style="width:100%" class="content">
 <tr class="headerContent2"> 
  <td style="width:23%">Informed By<sup>*</sup></td>
 <td style="width:27%">Information Date Time<sup>*</sup></td>
 <td style="width:50%">Payment Failure Reason<sup>*</sup></td>
 </tr>
 <tr>
 <td><asp:TextBox ID="TxtEFTID" runat="server" Width="98%" MaxLength="50"></asp:TextBox></td>
 <td>
 <input id="txtFromDate" runat="server" style="width: 70px" type="text" enableviewstate="true" maxlength="10" />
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
 <asp:TextBox ID="TxtConfRem" runat="server" Width="98%" MaxLength="500"></asp:TextBox>
 </td>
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
 PopupControlID="PanelConfirm" 
 CancelControlID="BtnConfNo" PopupDragHandleControlID="Panel2" /> 
 </contenttemplate>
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
 </td>
 </tr>
 </table>
 </div>
 
 </form>
</body>
</html>
