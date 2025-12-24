<%@ Page Language="C#" AutoEventWireup="true" CodeFile="FM_ClaimPayment.aspx.cs" Inherits="Payer_FM_ClaimPayment" EnableSessionState="ReadOnly" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>Online Claims Management Platform </title>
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
  pnlPopup.style.position = 'fixed';
 var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
 var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup); 
 var x=gridViewBounds.x;
 var y=gridViewBounds.y+50; 
 Sys.UI.DomElement.setLocation(pnlPopup, 400, 100); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
 pnlPopup.style.display = 'none';
 } 
 </script>
 
 <script language="javascript" type="text/javascript">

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
 timeoutid=setTimeout("document.getElementById('<%=BtnEFT.ClientID%>').style.visibility='visible';",20000);
 
 return true;
 }
 else
 {
 alert("Please Select the Claims to Create EFT File !");
 return false;
 }
 
}

function RecalculateTDS()
{
 document.getElementById('<%=BtnTDSCalc.ClientID%>').style.visibility='hidden'; 
 timeoutid=setTimeout("document.getElementById('<%=BtnTDSCalc.ClientID%>').style.visibility='visible';",20000); 
 return true;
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
  <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="180"></ajaxToolkit:ToolkitScriptManager> 
 <div style="width:100%; text-align:center;" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
 <table style="width:100%;">
  <tr>
  <td style="height:500px; vertical-align:top;"> 
 <input type="hidden" id="pid_hidden" runat="server" />
 <div style="width:100%" class="headerContent"> Billing Payment Management </div>
 <br />
 <asp:TextBox ID="Textsearch" runat="server" Width="300px"></asp:TextBox> 
 <asp:Button ID="Btnsearch" runat="server" Text="Search" CssClass="formbutton" OnClientClick="return Validatesearch();" OnClick="Btnsearch_Click" />
 &nbsp; &nbsp;<asp:Button ID="BtnTDSCalc" runat="server" Text="Re-Calculate Tax" CssClass="formbutton" OnClientClick="return RecalculateTDS();" OnClick="BtnTDSCalc_Click" />
 <br />
 <br />
 <asp:DropDownList ID="DdlProvider" runat="server" AutoPostBack="true" CssClass="content" Width="180px" OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged"  >
 </asp:DropDownList> &nbsp;
 <asp:Button ID="BtnShowEFTFile" runat="server" Text="Show EFT Files" CssClass="formbutton" Width="130px"  OnClick="BtnShowEFTFile_Click"  />&nbsp;
 <asp:Button ID="BtnEFT" runat="server" Text="Create EFT File" CssClass="formbutton" Width="110px" OnClientClick="return EFTSelectedOrNot();" OnClick="BtnEFT_Click"  />
 <asp:Button ID="BtnConfirmPay" runat="server" Text="Confirm Payment" CssClass="formbutton" Width="110px"  OnClientClick="return Confirmation('confirm');"/>&nbsp; 
 <asp:Button ID="BtnCancel" runat="server" Text="Cancel Payment" CssClass="formbutton" Width="110px" OnClientClick="return Confirmation('cancel');"/>&nbsp; 
 <asp:Button ID="BtnCancelled" runat="server" Text="Cancelled" CssClass="formbutton" Width="100px" OnClick="BtnCancelled_Click" />&nbsp;
 <asp:Button ID="BtnPaid" runat="server" Text="Paid" CssClass="formbutton" Width="100px" OnClick="BtnPaid_Click" />&nbsp;
 <asp:Button ID="BtnUnPaid" runat="server" Text="UnPaid" CssClass="formbutton" Width="100px" OnClick="BtnUnPaid_Click"  />
 <br />
 <br />

 <asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional">
 <contenttemplate> 
 <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
 <div style="width:100%"> 
 <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" />
 <asp:GridView CssClass="content" ID="GridEFTData" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" DataKeyNames="CHKBOX"
 CaptionAlign="Left" AllowPaging="true" PageSize="10" OnRowDataBound="GridEFTData_OnRowDataBound" OnPageIndexChanging="GridEFTData_PageIndexChanging" >
 <Columns>
 <asp:TemplateField HeaderText="Select">
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect" runat="server" />
 </ItemTemplate>
<HeaderTemplate>
 <input id="chkAll" runat="server" enableviewstate="true" onclick="javascript:SelectAllCheckboxes(this);"
 type="checkbox" />
 </HeaderTemplate>
 <ItemStyle HorizontalAlign="Center" />
 <HeaderStyle Width="25px" />
 </asp:TemplateField>
 <asp:BoundField DataField="refno" HeaderText="Ref Id" SortExpression="refno" />
 <asp:BoundField DataField="HOSPNAME" HeaderText="Hospital" SortExpression="HOSPNAME" />
 <asp:BoundField DataField="APPROVE_STATUS" HeaderText="Billing Status" Visible="false" />
  <asp:BoundField DataField="CLAIMPROTIME1" HeaderText="Bill Process Time" SortExpression="APPROVE_TIME">
<HeaderStyle Width="200px" />
   </asp:BoundField>
 <asp:BoundField DataField="BILLTOT" HeaderText="Bill Amt." SortExpression="BILLTOT"/>
 <asp:BoundField DataField="APPROVED_AMOUNT" HeaderText="App Amt." SortExpression="APPROVED_AMOUNT" />
<asp:BoundField DataField="ADVANCEAMT" HeaderText="Adv. Amt." SortExpression="ADVANCEAMT" />
 <asp:BoundField DataField="ST" HeaderText="ST" SortExpression="ST" />
 <asp:BoundField DataField="TDS" HeaderText="TDS" SortExpression="TDS" />
 <asp:BoundField DataField="CLAIMPROCESSFEE" HeaderText="Claim Process Fee" SortExpression="CLAIMPROCESSFEE" />
 <asp:BoundField DataField="NETPAYBLE" HeaderText="Net Payable" SortExpression="NETPAYBLE" />
 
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
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/>
 </asp:GridView>
</div>

 <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" />
 <asp:GridView CssClass="content" ID="GridEFTFile" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="true" PageSize="25" OnRowDataBound="GridEFTFile_OnRowDataBound" OnSelectedIndexChanged="GridEFTFile_SelectedIndexChanged" DataKeyNames="EFTFILE" >
 <Columns>
 <asp:TemplateField HeaderText="Select">
 <ItemTemplate>
 <asp:CheckBox ID="chkSelect" runat="server"  OnLoad="CheckBox_Load"/>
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
   <asp:LinkButton CommandName="Select" ID="PostBackButton" runat="Server" Text="Download"  OnDataBinding="PostBackBind_DataBinding">
  </asp:LinkButton>
</ItemTemplate>
 </asp:TemplateField>
 
<asp:BoundField DataField="EFTREFID" HeaderText="Bank EFT Ref Id" SortExpression="EFTREFID"/>
 <asp:BoundField DataField="TOTALAMT1" HeaderText="Required Amt." SortExpression="TOTALAMT1" />
 <asp:BoundField DataField="STATUS" HeaderText="Payment Status" SortExpression="STATUS">
 <ItemStyle ForeColor="RoyalBlue" />
 </asp:BoundField>
 <asp:BoundField DataField="CREATIONTIME1" HeaderText="Excel Creation Time" SortExpression="CREATIONTIME"/>
 <asp:BoundField DataField="CREATEDBY" HeaderText="Created By" />
 <asp:BoundField DataField="CONFIRMTIME1" HeaderText="Confirmation Time" SortExpression="CONFIRMTIME"/>
 <asp:BoundField DataField="CONFIRMBY" HeaderText="Confirmed By" /> 
 </Columns>
 <HeaderStyle CssClass="headerContent" HorizontalAlign="Center"/>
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
 <asp:asyncPostBackTrigger ControlID="BtnTDSCalc" /> 
 
  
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
 <asp:Button ID="BtnEmailYes" runat="server" Text="Yes" Width="80" CssClass="formbutton" OnClick="BtnEmailYes_Click"  />&nbsp;
 <asp:Button ID="BtnEmailNo" runat="server" Width="80" Text="No" CssClass="formbutton" OnClick="BtnEmailNo_Click"/>&nbsp; 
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
 TargetControlID="HidEftId" BehaviorID="MPE1"  Y="80"
 PopupControlID="PanelConfirm" 
 CancelControlID="BtnConfNo" PopupDragHandleControlID="Panel2" /> 
 </contenttemplate>
 </asp:UpdatePanel>  
 
 
 <asp:Panel ID="PanelTDSOK" runat="server" Style="display:none; width:350px" CssClass="modalPopup">
 <div class="contents">
 <asp:Panel ID="Panel5" runat="server" CssClass="headerContent">
 <asp:Label id="LblTDS" runat="server"></asp:Label> 
 </asp:Panel> 
 
  </div>
 <br /> 
 <div style="text-align: center;"> 
 <asp:Button ID="BtnTDSOK" runat="server" Text="Ok" Width="100" CssClass="formbutton" OnClick="BtnTDSOK_Click" />&nbsp;&nbsp;
 <input type="hidden" id="HidTdsOK" runat="server" />
 </div> 
 </asp:Panel>
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender4" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="HidTdsOK" BehaviorID="MPETDS" 
 PopupControlID="PanelTDSOK" 
 PopupDragHandleControlID="PanelTDSOK" />
 
 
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
