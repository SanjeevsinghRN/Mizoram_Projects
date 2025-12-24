<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FM_AdvancePayment.aspx.cs" Inherits="Payer_FM_AdvancePayment" EnableSessionState="ReadOnly" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Online Advance Payment Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <link rel="stylesheet" href="../dhtmlwindow/dhtmlwindow.css" type="text/css" />

<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
 <script type="text/javascript" language="JavaScript" src="../dhtmlwindow/dhtmlwindow.js" ></script>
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
function LoadHistory(val)
{

dhtmlwindow.open('googlebox', 'iframe', 'FM_MultiplePaymentHistory.aspx?type=ADVANCE&refno='+val+'', 'Cashless Claims Advance Payment History', 'width=800px,height=400px,resize=1,scrolling=1,center=1');


return false;
}

function NumValidate(eventRef)
{
 alert(eventRef);
 var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;

 var returnValue = false;
 if((keyCode >= 48 && keyCode <= 57)||(keyCode == 8))
 returnValue = true;
 if ( navigator.appName.indexOf('Microsoft') != -1 )
 window.event.returnValue = returnValue;
 return returnValue;
} 

function SelectAllCheckboxes(spanChk){ 
 var oItem = spanChk.children;
 var theBox= (spanChk.type=="checkbox") ? 
 spanChk : spanChk.children.item[0];
 xState=theBox.checked;
 elm=theBox.form.elements;

 for(i=0;i<elm.length;i++)
 if(elm[i].type=="checkbox" && 
 elm[i].id!=theBox.id)
 { 
 if(elm[i].checked!=xState)
 elm[i].click(); 
 }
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
var rowindex=0;

function Confirmation(btn_name)
{
 if(EFTFileSelectedOrNot())
 {
 var gridViewId = '<%=GridEFTFile.ClientID%>';
 var gridViewCtl = document.getElementById(gridViewId);
 var eftfile =gridViewCtl.rows[rowindex].cells[2].innerHTML;
 var sched_status=gridViewCtl.rows[rowindex].cells[5].innerHTML;
 document.getElementById('<%=LblEftfile.ClientID%>').innerHTML=eftfile;
 document.getElementById('<%=LblEftFile1.ClientID%>').innerHTML=eftfile;
 
 
 if(sched_status=="CANCELLED")
 {
 alert("This Payment is Already Canceled!!");
 return false;
 }  
 switch(btn_name)
 {
 case "confirm":
 if(sched_status=="PAID")
 {
 alert("This Payment is Already PAID!!");
 return false;
 }  
 break; 
 case "cancel":
 if(sched_status=="PAID")
 {
 alert("This EFT File Payment status is PAID... You Cannot Cancel!!");
 return false;
 }  
 break; 
 }
 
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

function EFTAmountValidate()
{
 var gridViewCtl = document.getElementById('<%=GridCreateEFT.ClientID%>');
 alltextbox=gridViewCtl.getElementsByTagName("input");
 for(i=0;i<alltextbox.length;i++)
 {
 if(alltextbox[i].type=="text")
 { 
    if(alltextbox[i].value.length<1)
    {
    alert("Please Enter Pay Amt. !!");
    alltextbox[i].focus();
    return false;
    } 
    if(parseInt(alltextbox[i].value,10)<1)
    {
    alert("Pay Amt. Shoul be greater than 0 !!");
    alltextbox[i].focus();
    return false;
    }
 }
 } 
 
  document.getElementById('<%=BtnCreateEFTAdvance.ClientID%>').style.visibility='hidden'; 
}


function SendEmailAlert(val)
{
if(val=='Y')
{
document.getElementById('<%=BtnEmailNo.ClientID%>').style.visibility='hidden'; 
document.getElementById('<%=BtnEmailYes.ClientID%>').value="Please Wait...";
}
else
{
document.getElementById('<%=BtnEmailYes.ClientID%>').style.visibility='hidden'; 
document.getElementById('<%=BtnEmailNo.ClientID%>').value="Please Wait...";
}
 return true;
}
function EFTFileSelectedOrNot()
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
 alert("Please Select an EFT File !");
 return false;
 }
 
}

function EFTSelectedOrNot()
{
 var timeoutid;
 all=document.getElementsByTagName("input");
 flag=false;
 count=0;
 for(i=0;i<all.length;i++)
 {
 if(all[i].type=="checkbox")
 { 
 count++;
    if(count!=1)
    { 
     if(all[i].checked==true)
     { 
     flag=true;
     break;
     }
    }
 }
 } 
 if(flag)
 { 
 document.getElementById('<%=BtnEFT.ClientID%>').style.visibility='hidden'; 
 //timeoutid=setTimeout("document.getElementById('<%=BtnEFT.ClientID%>').style.visibility='visible';",20000);
 
 return true;
 }
 else
 {
 alert("Please Select the Claims to Create EFT File !");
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
ShowHideButtons('onload');
if(top.location!=document.location)
{
parent.resizeCaller();
}
}

function validateConfirmPayment()
{
 if(document.getElementById('<%=TxtEFTID.ClientID%>').value.length<3)
 {
 alert("Please Enter Bank EFT Ref Id !!");
 document.getElementById('<%=TxtEFTID.ClientID%>').focus();
 return false;
 }
 if(document.getElementById('<%=txtFromDate.ClientID%>').value.length!=10)
 {
 alert("Please Enter Online EFT Date Time !!");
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
 alert("Please Enter Confirmation Remarks !!");
 document.getElementById('<%=TxtConfRem.ClientID%>').focus();
 return false;
 }
document.getElementById('<%=BtnConfYes.ClientID%>').style.visibility='hidden'; 
 setTimeout("document.getElementById('<%=BtnConfYes.ClientID%>').style.visibility='visible';",10000);
 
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
<body ondragstart="return false" draggable="false" onload="PageLoad();">
 <form id="form1" runat="server">
  <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="300"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <table style="width:100%;">
  <tr>
  <td style="height:600px; vertical-align:top;"> 
 <input type="hidden" id="pid_hidden" runat="server" />
 <div style="width:100%" class="headerContent"> Cashless Claims Advance Payment Management </div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" />
 <br />
 <br />
 <asp:DropDownList ID="DdlProvider" runat="server" AutoPostBack="true" CssClass="content" Width="180px" OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged"  >
 </asp:DropDownList> &nbsp;
 <asp:Button ID="BtnShowEFTFile" runat="server" Text="Show EFT Files" CssClass="formbutton" Width="130px" OnClick="BtnShowEFTFile_Click"   />&nbsp;
 <asp:Button ID="BtnEFT" runat="server" Text="Create EFT File" CssClass="formbutton" Width="110px" OnClientClick="return EFTSelectedOrNot();" OnClick="BtnEFT_Click"  />
 <asp:Button ID="BtnConfirmPay" runat="server" Text="Confirm Payment" CssClass="formbutton" Width="110px"  OnClientClick="return Confirmation('confirm');" />&nbsp; 
 <asp:Button ID="BtnCancel" runat="server" Text="Cancel Payment" CssClass="formbutton" Width="110px" OnClientClick="return Confirmation('cancel');" />&nbsp; 
 <asp:Button ID="BtnCancelled" runat="server" Text="Cancelled" CssClass="formbutton" Width="100px" OnClick="BtnCancelled_Click"  />&nbsp;
 <asp:Button ID="BtnPaid" runat="server" Text="Paid" CssClass="formbutton" Width="100px" OnClick="BtnPaid_Click"  />&nbsp;
 <asp:Button ID="BtnUnPaid" runat="server" Text="UnPaid" CssClass="formbutton" Width="100px" OnClick="BtnUnPaid_Click"  />
 <br />
 <br />

 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 
 <div  style="width:100%"  id="DivEFTAdvance" runat="server" visible="false">
<asp:GridView CssClass="content" ID="GridCreateEFT" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" 
 CaptionAlign="Left" >
 <Columns> 
 <asp:BoundField DataField="refno" HeaderText="Ref Id" />
 <asp:BoundField DataField="pr_name" HeaderText="Patient"  />
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Provider" />
 <asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="App. Amt."  />
 <asp:BoundField DataField="NETPAYBLE" HeaderText="Total Adv. Amt." />
  <asp:TemplateField HeaderText="Adv. Amt.">  
  <ItemTemplate>   
  <asp:TextBox ID="Txtcost" runat="server" Width="100px" MaxLength="10" OnLoad="TxtPayAmt_OnLoad" /> 
 </ItemTemplate> 
</asp:TemplateField>
<asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="Service Tax" Visible="false" />
 <asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="TDS" Visible="false" />
 <asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="Net Payable" Visible="false" />
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Center" Font-Size="10px"/>
 </asp:GridView>
 <br />
 <asp:Button ID="BtnCreateEFTAdvance" runat="server" Text="Create EFT File" CssClass="formbutton" Width="110px" OnClientClick="return EFTAmountValidate();" OnClick="BtnCreateEFTAdvance_Click"  />

</div>

 <div style="width:100%"> 
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
<asp:GridView CssClass="content" ID="GridEFTData" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" DataKeyNames="CHKBOX"
 CaptionAlign="Left" AllowPaging="true" PageSize="50" OnRowDataBound="GridEFTData_OnRowDataBound" OnPageIndexChanging="GridEFTData_PageIndexChanging" >
 <Columns>
 <asp:TemplateField HeaderText="Select">
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect" runat="server" />
 </ItemTemplate>
<HeaderTemplate>
 <input id="chkAll" runat="server" enableviewstate="true" onclick="javascript:SelectAllCheckboxes(this);"
 type="checkbox" />
 </HeaderTemplate>
 </asp:TemplateField>
 <asp:BoundField DataField="refno" HeaderText="Ref Id" SortExpression="refno" />
 <asp:BoundField DataField="HISTORYID" HeaderText="History Id" SortExpression="refno" />
 <asp:BoundField DataField="pr_name" HeaderText="Patient" SortExpression="pr_name" />
 <asp:BoundField DataField="ENTITYNAME" HeaderText="Provider" SortExpression="ENTITYNAME" />
 <asp:BoundField DataField="PR_TPAID" HeaderText="Member Id" SortExpression="PR_TPAID"/>
 <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Claim Status" SortExpression="CLAIMSTATUS" />
  <asp:BoundField DataField="CLAIMPROTIME1" HeaderText="Process Time" SortExpression="CLAIMPROTIME" Visible="false" />
 <asp:BoundField DataField="BILLTOT" HeaderText="Bill Amt." SortExpression="BILLTOT"/>
 <asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="App Amt." SortExpression="CLAIMAPPAMOUNT" />
  
  <asp:HyperLinkField DataNavigateUrlFields="refno" DataTextField="TOTALPAID" HeaderText="Total Advance" SortExpression="TOTALPAID" /> 
  <asp:BoundField DataField="ST" HeaderText="Total ST" SortExpression="ST"/>
 <asp:BoundField DataField="TDS" HeaderText="Total TDS" SortExpression="TDS" />
  <asp:BoundField DataField="NETPAYBLE" HeaderText="Total Payable" SortExpression="NETPAYBLE" />
 <asp:BoundField DataField="STATUS" HeaderText="Payment Status" SortExpression="STATUS">
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:HyperLinkField DataNavigateUrlFields="EFTFILEID" DataTextField="EFTFILEID" HeaderText="EFT File Id" DataNavigateUrlFormatString="FM_EFT_Data.aspx?EFTFILEID={0}" Target="_blank" SortExpression="EFTFILEID" /> 
<asp:BoundField DataField="EFTREFID" HeaderText="Bank EFT Id" SortExpression="EFTREFID"/>
 <asp:BoundField DataField="CREATIONTIME1" HeaderText="Excel Creation Time" SortExpression="CREATIONTIME"/>
 <asp:BoundField DataField="CREATEDBY" HeaderText="Created By"  />
 <asp:BoundField DataField="CONFIRMTIME1" HeaderText="Confirmation Time" SortExpression="CONFIRMTIME" />
 <asp:BoundField DataField="CONFIRMBY" HeaderText="Confirmed By"  />
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center" Font-Size="10px" />
 </asp:GridView>
</div>

 <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" />
 <asp:GridView CssClass="content" ID="GridEFTFile" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="25" DataKeyNames="EFTFILE" OnRowDataBound="GridEFTFile_OnRowDataBound" OnSelectedIndexChanged="GridEFTFile_SelectedIndexChanged" >
 <Columns>
 <asp:TemplateField HeaderText="Select">
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect" runat="server" OnLoad="CheckBox_Load" />
 </ItemTemplate>
 <HeaderTemplate>
 </HeaderTemplate>
 <ItemStyle HorizontalAlign="Center" />
 <HeaderStyle Width="25px" />
 </asp:TemplateField>
 <asp:HyperLinkField DataNavigateUrlFields="EFTFILEID" DataTextField="EFTFILEID" HeaderText="EFT File Id" DataNavigateUrlFormatString="FM_EFT_Data.aspx?EFTFILEID={0}" Target="_blank" SortExpression="EFTFILEID" />   
 <asp:TemplateField>
 <HeaderTemplate> EFT Excel File</HeaderTemplate>
 <ItemTemplate>
   <asp:LinkButton CommandName="Select" ID="PostBackButton" runat="Server" Text="Download" OnDataBinding="PostBackBind_DataBinding" >
  </asp:LinkButton>
</ItemTemplate>
 </asp:TemplateField>
 
<asp:BoundField DataField="EFTREFID" HeaderText="Bank EFT Ref Id" SortExpression="EFTREFID"/>
 <asp:BoundField DataField="TOTALAMT" HeaderText="Required Amt." SortExpression="TOTALAMT" />
 <asp:BoundField DataField="STATUS" HeaderText="Payment Status" SortExpression="STATUS">
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField DataField="CREATIONTIME1" HeaderText="Excel Creation Time" SortExpression="CREATIONTIME"/>
 <asp:BoundField DataField="CREATEDBY" HeaderText="Created By" />
 <asp:BoundField DataField="CONFIRMTIME1" HeaderText="Confirmation Time" SortExpression="CONFIRMTIME"/>
 <asp:BoundField DataField="CONFIRMBY" HeaderText="Confirmed By" /> 
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center"  Font-Size="10px"/>
 </asp:GridView>
 </contenttemplate>
 <Triggers>
 <asp:asyncPostBackTrigger ControlID="Btnsearch" />  
 <asp:asyncPostBackTrigger ControlID="BtnPaid" />
 <asp:asyncPostBackTrigger ControlID="BtnUnPaid" />
 <asp:asyncPostBackTrigger ControlID="BtnEFT" /> 
 <asp:asyncPostBackTrigger ControlID="BtnShowEFTFile" />
 <asp:asyncPostBackTrigger ControlID="BtnCancelled" />
 <asp:asyncPostBackTrigger ControlID="DdlProvider" />
 <asp:asyncPostBackTrigger ControlID="BtnEmailYes" />
 <asp:asyncPostBackTrigger ControlID="BtnEmailNo" />  
 
 <asp:asyncPostBackTrigger ControlID="BtnConfYes" />
 <asp:asyncPostBackTrigger ControlID="BtnCancelYes" />  
 </Triggers>
 </asp:UpdatePanel>  
  <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
 <contenttemplate>  
 <asp:Panel ID="PanelEmailConfirm" runat="server" Style="display: none" CssClass="modalPopup">
 <div class="contents" style="text-align: center;">
 <asp:Panel ID="Panel3" runat="server" CssClass="gridheader">
 Do you want to send the EFT file to the Bank Manager ? 
 </asp:Panel>  
 <br /> 
 <asp:Button ID="BtnEmailYes" runat="server" Text="Yes" Width="100" CssClass="formbutton" OnClientClick ="return SendEmailAlert('Y');" OnClick="BtnEmailYes_Click"  />&nbsp;
 <asp:Button ID="BtnEmailNo" runat="server" Width="100" Text="No" CssClass="formbutton" OnClientClick ="return SendEmailAlert('N');" OnClick="BtnEmailNo_Click"/>&nbsp; 
  <input type="hidden" id="Hidden1" runat="server" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="Hidden1" BehaviorID="MPE3" 
 PopupControlID="PanelEmailConfirm"  X="300" Y="200"
 PopupDragHandleControlID="PanelEmailConfirm" /> 
 </contenttemplate>
 </asp:UpdatePanel> 
 
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Panel ID="PanelCancel" runat="server" Style="display: none; width:500px" CssClass="modalPopup">
 <div class="contents">
 <asp:Panel ID="Panel4" runat="server" CssClass="headerContent">
 Are You Sure to Cancel <asp:Label id="LblEftFile1" runat="server"></asp:Label> 's Claim Payment? 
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
 PopupControlID="PanelCancel" 
 CancelControlID="BtnCancelNo" PopupDragHandleControlID="Panel4" /> 
 </contenttemplate>
 </asp:UpdatePanel> 
 
 <asp:UpdatePanel id="UpdatePanel4" runat="server" UpdateMode="Conditional">
 <contenttemplate>  
 <asp:Panel ID="PanelConfirm" runat="server" Style="display:none; width:800px" CssClass="modalPopup">
 <div class="contents">
 <asp:Panel ID="Panel2" runat="server" CssClass="headerContent">
 Are You Sure to Confirm EFT File <asp:Label id="LblEftfile" runat="server"></asp:Label> 's Claim Payment? 
 </asp:Panel> 
 <table style="width:100%" class="content">
 <tr class="headerContent2"> 
 <td style="width:20%"> Bank EFT Ref Id<sup>*</sup></td>
 <td style="width:35%"> Online EFT Date Time<sup>*</sup></td>
 <td style="width:40%"> Confirmation Remarks<sup>*</sup></td>
 </tr>
 <tr>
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
 <td><asp:TextBox ID="TxtConfRem" runat="server" Width="98%" MaxLength="500"></asp:TextBox></td>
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
 TargetControlID="HidEftId" BehaviorID="MPE1" Y="120"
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
