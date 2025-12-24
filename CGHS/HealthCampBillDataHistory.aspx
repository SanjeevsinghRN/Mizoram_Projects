<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampBillDataHistory.aspx.cs" Inherits="CGHS_HealthCampBillData" ValidateRequest="false" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title>Health Camp Bill Data History</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../ClaimTPA.js"></script>

<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<link rel="stylesheet" href="../dhtmlwindow/dhtmlwindow.css" type="text/css" />
<script type="text/javascript" src="../dhtmlwindow/dhtmlwindow.js"></script>
<script type="text/javascript" language="javascript">
 function ShowPopup()
 {
 $find('MPE2').show(); 
 return false;
 }
 function ShowFieldVisit()
 { 
 if(AppmtSelectedOrNot())
 {
 $find('MPE2').show(); 
 }
 return false; 
 }
 function onUpdating(){ 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = '';	 
 var x=400;
 var y=100; 
 Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
 }
 function onUpdated() { 
 var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
 pnlPopup.style.display = 'none';
 } 


function txtvalidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 		
if(keyCode >= 97 && keyCode <= 122)
{
return true;
}
else if(keyCode >= 48 && keyCode <= 57)
{
return true;
}
else if(keyCode >= 65 && keyCode <= 90)
{
return true;
} 
else if((keyCode ==95)||(keyCode ==-1)||(keyCode ==8) ||(keyCode ==47) ||(keyCode ==45))
{
return true;
} 	
else
{
	return false;
}
}


function FloatValidate(eventRef)
{
if(DigitValidate(eventRef)==false)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1; 
if(keyCode == 46)
{ return true; }
else
{ return false; }
}
else
{ return true; }
}

 function validate(thisObject) 
 {
 var input = thisObject.value;
 
 if (input.length == 0) 
 {
 alert ("Please Enter Approved amount(In Number)");
 document.getElementById('<%=txtappinwords.ClientID%>').value ="";
 //document.myform.textver.value = "";
 return true;
 }
 else
 {
 convert(input); 
 }
 }
 
 function convert(input) 
 {
 document.getElementById('<%=txtappinwords.ClientID%>').value = convert1(input) + " Only";
 return true;
 }
 
</script>
<script type="text/javascript" language="javascript">

function ValidateBillgrid()
{
 var status=document.getElementById('<%=DdlStatus.ClientID %>');
 var billamt="";
 var gridView = document.getElementById('<%=gvHealthCampBillingDetails.ClientID %>');
 if(status.value =="APPROVED")
 {
 for (var i = 1; i < gridView.rows.length; i++) 
 {
  var inputs = gridView.rows[i].getElementsByTagName('input')[0];
  if (inputs != null) 
  {
   billamt=inputs.value;
  }
  if(billamt.length > 0)
  {
   var inputs1 = gridView.rows[i].getElementsByTagName('input')[3];
   if (inputs1 != null) 
   {
    if (inputs1.value.length<1) 
    {
     alert("Enter Payable Amount For Service !!");
     return false;
    }
   }
  var inputs2 = gridView.rows[i].getElementsByTagName('input')[4];
  if (inputs2 != null) 
  {
   if (inputs2.value.length<1) 
   {
    alert("Enter Non Payable Amount For Service!!");
    return false;
   }
  }
 } 
}
}
 GetFooterTotal();
 document.getElementById("<%=BtnProcess.ClientID%>").style.visibility='hidden';
 setTimeout("document.getElementById('<%=BtnProcess.ClientID%>').style.visibility='visible'",10000)
}
					
function GetFooterTotal()
{
var billamt=0;
var admissibleamt=0;
var nonadmissibleamt=0;
var billamt_tot=0;
var admissibleamt_tot=0;
var nonadmissibleamt_tot=0;

var gridView = document.getElementById('<%=gvHealthCampBillingDetails.ClientID %>');
 for (var i = 1; i < gridView.rows.length; i++) 
 {
 var inputs = gridView.rows[i].getElementsByTagName('input')[0];
 if (inputs != null) 
 {
 if (inputs.value.length<1) 
 {
 billamt =0;
 }
 else
 {
 billamt =parseFloat(inputs.value);
 }
 }
 var inputs1 = gridView.rows[i].getElementsByTagName('input')[3];
 if (inputs1 != null) 
 {
 if (inputs1.value.length<1) 
 {
 admissibleamt=0;
 }
 else
 {
 admissibleamt =parseFloat(inputs1.value);
 }
 }
 billamt_tot=billamt_tot+billamt;
 admissibleamt_tot=admissibleamt_tot+admissibleamt; 
 }
 document.getElementById("<%=txtTotalBillAmount.ClientID%>").value = billamt_tot;
 document.getElementById("<%=txtTotalAmountPayable.ClientID%>").value = admissibleamt_tot; 
}

function GetTotal(txtBillAmount_id,txtAmountPayable_id,txtAmountNotPayable_id)
{
 var billamt1 = 0;
 var admissibleamt1 = 0;
 var billamt = document.getElementById(txtBillAmount_id).value;
 var admissibleamt = document.getElementById(txtAmountPayable_id).value;
 if(admissibleamt.length < 1)
 admissibleamt=0;
 if(isNaN(parseFloat(admissibleamt)) && admissibleamt.length>0)
 {
  alert("Please Enter Amount Payable in Numbers !!");
  document.getElementById(txtAmountPayable_id).value ="";
  document.getElementById(txtAmountPayable_id).focus();
  return false;
 }
 if (billamt.length > 0 ) 
 {
 if(parseFloat(admissibleamt)>parseFloat(billamt))
 {
 alert("Please Enter payble Amt. Less Then Or Equal To Bill Amt.");
 document.getElementById(txtAmountPayable_id).value ="";
 document.getElementById(txtAmountNotPayable_id).value ="";
 document.getElementById("<%=txtTotalAmountPayable.ClientID%>").value = ""; 
 return false ;
 }
 else
 {
 document.getElementById(txtAmountNotPayable_id).value = parseFloat(billamt) - parseFloat(admissibleamt);
 }
 }
 GetFooterTotal(); 
}

function GetPkgBillAmount()
{
var gridView = document.getElementById('<%=GVPackageDetail.ClientID %>');
var billamt=0;
var pkfaount=0;
var packegid=null;
var packegid1=null;
 for (var i = 1; i < gridView.rows.length; i++) 
 {
    if(document.all)
    {
    packegid = gridView.rows[i].cells[0].innerText;
    }
    else
    {
    packegid = gridView.rows[i].cells[0].textContent;
    }
    var inputs = gridView.rows[i].getElementsByTagName('input')[0];
    var inputs2 = gridView.rows[i].getElementsByTagName('input')[1];
  if (inputs2.checked)
  {
   billamt =parseFloat(inputs.value);
   pkfaount=pkfaount+billamt;
   if(packegid1!=null)
   {
   packegid1=packegid1+','+packegid;
   }
   else
   {
    packegid1=packegid;
   }
  }
 }
document.getElementById("<%=hid_pkgds.ClientID%>").value = packegid1;
document.getElementById("<%=txtPackagerate.ClientID%>").value = pkfaount;
}
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
<%--<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<ContentTemplate>--%>
<div style="width:100%" class="headerContent"> Health Camp Bill Ref ID :<asp:Label ID="LBLRefNo" runat="server" ></asp:Label>&nbsp;
 &nbsp;&nbsp;&nbsp;History Id:<asp:Label ID="LBLHistoryId" runat="server"></asp:Label><asp:Label ID="LblLockedBy" runat="server" ForeColor="red"></asp:Label> 
</div>
<asp:GridView ID="BilHistoryGridView" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center" AutoGenerateColumns="False" OnRowCommand="BilHistoryGridView_RowCommand">
<HeaderStyle CssClass="gridheader1" />
<AlternatingRowStyle BackColor="GhostWhite" />
<Columns>
<asp:HyperLinkField DataTextField="HID" DataNavigateUrlFields="HID,REFNO" DataNavigateUrlFormatString="HealthCampBillDataHistory.aspx?REFNO={1}&amp;HID={0}" HeaderText="History Id" />
<asp:BoundField DataField="HOSPNAME" HeaderText="Hospital Name" />
<asp:BoundField DataField="SUBMIT_STATUS" HeaderText="Hospital Bill Status" />
<asp:BoundField DataField="APPROVE_STATUS" HeaderText="Approver Bill Status" />
<%--<asp:BoundField DataField="CURRENT_STATUS" HeaderText="Finance Manager Status" />--%>
<asp:BoundField DataField="SUBMIT_BY" HeaderText="Submitted By" />
<asp:BoundField DataField="APPROVE_BY" HeaderText="Processed By" />
<asp:BoundField DataField="SUBMIT_TIME" HeaderText="Submit Time" />
<asp:BoundField DataField="APPROVE_TIME" HeaderText="Processed Time" />
<asp:TemplateField HeaderText="Bill Settlement Letter"> 
<ItemTemplate>
<asp:LinkButton ID="LBIndentLetter" runat="server" CommandName="Download1" CommandArgument='' Text="View" ></asp:LinkButton>
</ItemTemplate>
</asp:TemplateField>
</Columns>
</asp:GridView>
<table style="width:100%;border:0" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr class="headerContent">
<td colspan="4">Camp Details</td>
</tr>
<tr>
<td class="contentbold" style="width:30%;">Health Camp Scheme</td>
<td ><asp:Label ID="LblScheme" runat="server" ></asp:Label></td>
<td class="contentbold" style="width:30%;">Health Camp Type/ Purpose</td>
<td ><asp:Label ID="LblHcType" runat="server" ></asp:Label></td>
</tr>
<tr class="contentBack">
<td class="contentbold">Health Camp Zone</td>
<td><asp:Label ID="Lblhczone" runat="server" ></asp:Label></td>
<td class="contentbold">Hospital Name</td>
<td><asp:Label ID="LblHospName" runat="server" ></asp:Label></td>
</tr>
<tr>
<td class="contentbold" >Health Camp District</td>
<td ><asp:Label ID="LblDistrict" runat="server" ></asp:Label></td>
<td class="contentbold">Health Camp Taluk</td>
<td><asp:Label ID="LblTaluk" runat="server" ></asp:Label></td>
</tr>
<tr class="contentBack">
<td class="contentbold">Health Camp Village</td>
<td ><asp:Label ID="Lblvillage" runat="server" ></asp:Label></td>
<td class="contentbold">Health Camp. Address</td>
<td ><asp:Label ID="LblHCAddress" runat="server" ></asp:Label></td>
</tr>
<tr>
<td class="contentbold">Health Camp Start From</td>
<td><asp:Label ID="LblFrom" runat="server" ></asp:Label></td>
<td class="contentbold">To(Duration in Dyas)</td>
<td><asp:Label ID="LblTo" runat="server" ></asp:Label>(<asp:Label ID="LblDuration" runat="server" ></asp:Label>)</td>
</tr>
<tr class="contentBack">
<td class="contentbold">Start Time</td>
<td><asp:Label ID="LblTime" runat="server" ></asp:Label></td>
<td class="contentbold">End Time</td>
<td><asp:Label ID="LblTime2" runat="server" ></asp:Label></td>
</tr>
<tr>
<td class="contentbold">Health Camp Dr.</td>
<td><asp:Label ID="LblHealthCampDr" runat="server" ></asp:Label></td>
<td class="contentbold">Contact</td>
<td><asp:Label ID="LblContact" runat="server" ></asp:Label></td>
</tr>
<tr>
<td colspan="4" class="headerContent"> Health Camp. Functionaries/Users Details</td>
</tr>
<tr>
<td colspan="4">
<asp:GridView CssClass="content" ID="GV_Functionary" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite"
 CaptionAlign="Left" AllowPaging="false" >
<Columns> 
<asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Functionary Type" HeaderStyle-Width="25%" />
<asp:BoundField DataField="FUNCTIONARY" HeaderText="Functionary" HeaderStyle-Width="25%" />
<asp:BoundField DataField="MOBILE" HeaderText="Mobile" HeaderStyle-Width="12%" />
<asp:BoundField DataField="FAX" HeaderText="Fax"  HeaderStyle-Width="13%"/>
<asp:BoundField DataField="EMAIL" HeaderText="Email"  HeaderStyle-Width="25%"/>
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left"/>
</asp:GridView>
<asp:UpdatePanel ID="FunctionaryUpdatePanel1" runat="server">
<ContentTemplate>
<asp:Label ID="LblFunctionaryUsers" runat="server" CssClass="bluecontentbold" ></asp:Label>
</ContentTemplate>
</asp:UpdatePanel>
</td>
</tr>
<tr class="headerContent">
<td colspan="4">Specialities</td>
</tr>
<tr>
<td colspan="4">
<asp:GridView CssClass="content" ID="GV_Specialities"  runat="server" Width="100%" AlternatingRowStyle-BackColor="GhostWhite" AutoGenerateColumns="False" AllowSorting="False" HorizontalAlign="Left" CaptionAlign="Left" ShowHeader="false">
<Columns>
<asp:BoundField DataField="SPECIALITY1" ItemStyle-Width="25%"> </asp:BoundField>
<asp:BoundField DataField="SPECIALITY2" ItemStyle-Width="25%"> </asp:BoundField>
<asp:BoundField DataField="SPECIALITY3" ItemStyle-Width="25%"> </asp:BoundField>
<asp:BoundField DataField="SPECIALITY4" ItemStyle-Width="25%"> </asp:BoundField>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</td>
</tr>
<tr class="headerContent">
<td colspan="4">Specialists Details</td>
</tr>
<tr>
<td colspan="4">
<asp:GridView CssClass="content" ID="GV_MedicalStaff" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left">
<Columns>
<asp:BoundField DataField="SPECIALIST_NAME" HeaderText="Specialist" HeaderStyle-Width="13%"></asp:BoundField>
<asp:BoundField DataField="SPECIALITYNAME" HeaderText="Speciality" HeaderStyle-Width="12%"></asp:BoundField>
<asp:BoundField DataField="QUALIFICATION" HeaderText="Qualification" HeaderStyle-Width="13%"></asp:BoundField>
<asp:BoundField DataField="REGISTRATION_NO" HeaderText="Registration Number" HeaderStyle-Width="12%"></asp:BoundField>
<asp:BoundField DataField="EXPERIENCE" HeaderText="Experience Years" HeaderStyle-Width="13%"></asp:BoundField>
<asp:BoundField DataField="CONTRACT_TYPE" HeaderText="Contract Type" HeaderStyle-Width="12%"></asp:BoundField>
<asp:BoundField DataField="NO_CASES_HANDLED" HeaderText="#Cases Handled" HeaderStyle-Width="13%"></asp:BoundField>
<asp:BoundField DataField="MOBILE_NO" HeaderText="Mobile" HeaderStyle-Width="12%"></asp:BoundField>
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</td>
</tr>
<tr class="headerContent">
<td colspan="4">Other Staff Details</td>
</tr>
<tr >
<td colspan="4">
<asp:GridView CssClass="content" ID="GV_NonMedicalStaff" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left">
<Columns>
<asp:BoundField DataField="STAFF_NAME" HeaderText="Staff Name" HeaderStyle-Width="13%" ></asp:BoundField>
<asp:BoundField DataField="DEPARTMENTID" HeaderText="Department" HeaderStyle-Width="12%"></asp:BoundField>
<asp:BoundField DataField="JOB_ROLE" HeaderText="Job Role" HeaderStyle-Width="13%"></asp:BoundField>
<asp:BoundField DataField="QUALIFICATION" HeaderText="Qualification" HeaderStyle-Width="12%">
</asp:BoundField>
<asp:BoundField DataField="EXPERIENCE" HeaderText="Experience Years" HeaderStyle-Width="13%">
</asp:BoundField>
<asp:BoundField DataField="CONTRACT_TYPE" HeaderText="Contract Type" HeaderStyle-Width="12%">
</asp:BoundField>
<asp:BoundField DataField="MOBILE_NO" HeaderText="Mobile" HeaderStyle-Width="13%">
</asp:BoundField>
<asp:BoundField DataField="REMARKS" HeaderText="Remarks" HeaderStyle-Width="12%">
</asp:BoundField>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</td>
</tr>
<tr class="headerContent">
<td colspan="4">Inventory List</td>
</tr>
<tr class="headerContent2">
<td colspan="4">Lab Equipment</td>
</tr>
<tr>
<td colspan="4">
<asp:GridView CssClass="content" ID="GV_LabEquipment" runat="server" Width="100%" AutoGenerateColumns="False" DataKeyNames="LAB_EQUIPMENT_ID" HorizontalAlign="Left" CaptionAlign="Left">
<Columns>
<asp:BoundField DataField="ITEM_NAME" HeaderText="Item Name" HeaderStyle-Width="25%"> </asp:BoundField>
<asp:BoundField DataField="NOS" HeaderText="Quantity " HeaderStyle-Width="25%"> </asp:BoundField>
<asp:BoundField DataField="PURPOSE" HeaderText="Purpose" HeaderStyle-Width="50%"> </asp:BoundField>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</td>
</tr>
<tr class="headerContent2">
<td colspan="4">Drug List</td>
</tr>
<tr>
<td colspan="4">
<asp:GridView CssClass="content" ID="GV_DrugList" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left">
<Columns>
<asp:BoundField DataField="GENERIC_NAME" HeaderText="Generic Name" HeaderStyle-Width="25%"> </asp:BoundField>
<asp:BoundField DataField="BRAND_NAME" HeaderText="Brand Name" HeaderStyle-Width="25%"> </asp:BoundField>
<asp:BoundField DataField="CLASS" HeaderText="Category" HeaderStyle-Width="25%"> </asp:BoundField>
<asp:BoundField DataField="STRENGTH" HeaderText="Stength" HeaderStyle-Width="12%"> </asp:BoundField>
<asp:BoundField DataField="QUANTITY" HeaderText="Quantity" HeaderStyle-Width="13%"> </asp:BoundField>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</td>
</tr>
<tr class="headerContent2">
<td colspan="4">Promotional Materials</td>
</tr>
<tr>
<td colspan="4">
<asp:GridView CssClass="content" ID="GV_Promotionalmaterials" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left">
<Columns>
<asp:BoundField DataField="ITEM_NAME" HeaderText="Particulars" HeaderStyle-Width="25%"> </asp:BoundField>
<asp:BoundField DataField="NOS" HeaderText="Quantity " HeaderStyle-Width="25%"> </asp:BoundField>
<asp:BoundField DataField="PURPOSE" HeaderText="Purpose" HeaderStyle-Width="50%"> </asp:BoundField>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</td>
</tr>
<tr class="headerContent2">
<td colspan="4">General and Administrative Materials</td>
</tr>
<tr>
<td colspan="4">
<asp:GridView CssClass="content" ID="GV_AdministrativeMaterials" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left">
<Columns>
<asp:BoundField DataField="ITEM_NAME" HeaderText="Particulars" HeaderStyle-Width="25%"> </asp:BoundField>
<asp:BoundField DataField="NOS" HeaderText="Quantity " HeaderStyle-Width="25%"> </asp:BoundField>
<asp:BoundField DataField="PURPOSE" HeaderText="Purpose" HeaderStyle-Width="50%"> </asp:BoundField>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</td>
</tr>
<tr class="headerContent">
<td colspan="3">Attach Documents </td>
<td>
<asp:UpdatePanel id="UpdatePanel3" runat="server" UpdateMode="Conditional" >
 <contenttemplate><asp:Button ID="LbDownloadAll" Text="Download Consolidated Files" runat="server" CssClass="formbutton" Width="280px" OnClick="LbDownloadAll_OnClick"></asp:Button>
 </contenttemplate> 
 </asp:UpdatePanel></td>
</tr>
<tr>
<td colspan="4">
<asp:UpdatePanel id="UpdatePanel4" runat="server" UpdateMode="Conditional" >
 <contenttemplate>
<asp:GridView CssClass="content" ID="GV_AttachDocuments" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowCommand="GV_AttachDocuments_RowCommand">
<Columns>
<asp:BoundField DataField="UPLOAD_DOC" HeaderText="File Name" HeaderStyle-Width="25%" />
<asp:BoundField DataField="REMARKS" HeaderText="Remarks" HeaderStyle-Width="25%" />
<asp:TemplateField HeaderText="Download" HeaderStyle-Width="50%"> 
<ItemTemplate>
<asp:LinkButton ID="LBApprovalLetter" runat="server" CommandName="Download" CommandArgument='<%# Eval("UPLOAD_DOC")%>' Text="Download" ></asp:LinkButton>
</ItemTemplate>
</asp:TemplateField>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
  </contenttemplate>
  <Triggers>
  <asp:PostBackTrigger ControlID="GV_AttachDocuments" />
 <asp:PostBackTrigger ControlID="LbDownloadAll" />
  </Triggers> 
 </asp:UpdatePanel>
</td>
</tr>
<tr class="headerContent">
<td colspan="4">Health Camp Bill Details</td>
</tr>
<tr>
<td colspan="4">
<asp:GridView CssClass="content" ID="gvHealthCampBillingDetails" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="CHARGE_TYPE_ID" OnRowDataBound="gvHealthCampBillingDetails_RowDataBound">
<Columns>
<asp:BoundField DataField="BILL_CHARGE_TYPE" HeaderText="Service" HeaderStyle-Width="26%"></asp:BoundField>
<asp:BoundField DataField="DETAILS" HeaderText="Details" HeaderStyle-Width="26%"></asp:BoundField>
<asp:TemplateField HeaderText="Bill Amount" HeaderStyle-Width="13%" ControlStyle-Width="90%"> 
<ItemTemplate> 
<asp:TextBox ID="txtBillAmount" runat="server" Text='<%# Eval("BILL_AMOUNT") %>' Width="99%" MaxLength="15" Enabled="false" />
</ItemTemplate> 
</asp:TemplateField>
<asp:BoundField DataField="IS_PART_OF_PACKAGE" HeaderText="Is a part of package?" HeaderStyle-Width="5%"></asp:BoundField>
<asp:TemplateField HeaderText="Confirm Package" HeaderStyle-Width="5%"> 
<ItemTemplate> 
<table style="border:0">
<tr>
<td><asp:Label ID="lblRbConfirm" runat="server"  ></asp:Label></td>
<td><asp:RadioButtonList ID="RbConfirm" runat="server" RepeatDirection="Horizontal" ToolTip='<%# Eval("CONFIRM_PACKAGE")%>'>
 <asp:ListItem Text='1' Value='1' >Yes</asp:ListItem>
 <asp:ListItem Text='0' Value='0' Selected="True">No</asp:ListItem>
 </asp:RadioButtonList>
 </td>
</tr>
</table>
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Amount Payable" HeaderStyle-Width="13%">
<ItemTemplate>
<asp:TextBox ID="txtAmountPayable" runat="server" Text='<%# Eval("AMOUNT_PAYABLE") %>' Width="97%" MaxLength="12" />
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Amount Not Payable" HeaderStyle-Width="14%">
<ItemTemplate>
<asp:TextBox ID="txtAmountNotPayable" runat="server" Text='<%# Eval("AMOUNT_NOT_PAYABLE") %>' Width="97%" MaxLength="12"/>
</ItemTemplate>
</asp:TemplateField>
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
<FooterStyle CssClass="headerContent2" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</td>
</tr>
<tr>
<td class="contentbold" style="width:30%">Total Bill Amount</td>
<td style="width:25%"><asp:TextBox ID="txtTotalBillAmount" runat="server" MaxLength="12" Width="96%"></asp:TextBox></td>
<td class="contentbold" style="width:30%" >Total Amount Payable</td>
<td style="width:25%"><asp:TextBox ID="txtTotalAmountPayable" Enabled="false" runat="server" Width="98%" MaxLength="12" /></td>
</tr>
<tr>
<td class="contentbold">Provider Remarks</td>
<td colspan="3"><asp:Label ID="LblProviderRemarks" runat="server" ></asp:Label></td>
</tr>
<tr class="headerContent">
<td colspan="4">Health Camp Package Detail</td>
</tr>
<tr>
<td colspan="4">
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<asp:Label ID="LblPackageDetail" runat="server"></asp:Label>
<asp:GridView CssClass="content" ID="GVPackageDetail" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" CaptionAlign="Left" OnRowDataBound="GVPackageDetail_OnRowDataBound" DataKeyNames="isenable">
<Columns>
<asp:TemplateField HeaderText="PackageID"  HeaderStyle-Width="25%" >
<ItemTemplate>
<asp:LinkButton runat="server" ID="lnkCustDetails" Text='<%# Eval("PACKAGE_ID") %>' OnClick="lnkPackageDetails_Click"/>
</ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="PACKAGE_NAME" HeaderText="Package Name"  HeaderStyle-Width="25%" />
<asp:TemplateField HeaderText="Package Amount"  HeaderStyle-Width="26%">
<ItemTemplate>
<asp:TextBox ID="txtackageAmount" runat="server" Text='<%# Eval("AMOUNT") %>' MaxLength="12" Enabled="false"  Width="98%"/>
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Packege Enable"  HeaderStyle-Width="25%">
<ItemTemplate>
<asp:CheckBox ID="chkpackege" runat="server"/> 
</ItemTemplate>
</asp:TemplateField>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
 <asp:Panel ID="divPopUp" runat="server" CssClass="modalPopup"> 
<asp:Panel runat="Server" ID="panelDragHandle" CssClass="headerContent">
<asp:Label runat="server" ID="lblText" Text="Package ID : "></asp:Label><asp:Label ID="lblCustValue" runat="server"></asp:Label>
</asp:Panel>
<asp:GridView ID="GVpackageItemDetail" runat="server" AutoGenerateColumns="false" Width="100%" >
<Columns>
<asp:BoundField DataField="PACKAGE_ITEM_ID" HeaderText="PackageItemID" />
<asp:BoundField DataField="PACKAGE_ITEM" HeaderText="Item Name" />
<asp:BoundField DataField="ITEM_CHARGES" HeaderText="Item Charge" />
<asp:BoundField DataField="DESCRIPTION" HeaderText="Discription" />
</Columns>
</asp:GridView>  
<asp:Button ID="btnClose" runat="server" Text="Close" />
</asp:Panel>
<asp:Button runat="server" ID="btnShowModalPopup" style="display:none"/>
<ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" TargetControlID="btnShowModalPopup" BehaviorID="MPE2" PopupControlID="divPopUp" BackgroundCssClass="popUpStyle" PopupDragHandleControlID="panelDragHandle" X="300" Y="1250" />
 
</ContentTemplate>
<Triggers>
<asp:PostBackTrigger ControlID="gvHealthCampBillingDetails" />
</Triggers>
</asp:UpdatePanel>
</td>
</tr>
<tr class="headerContent">
<td colspan="4">Remarks</td>
</tr>
<tr>
<td colspan="4">
<table style="width:100%; border:0" class="content">
<tr>
<td class="contentbold" style="width:25%">Total Package rate Applicable</td>
<td style="width:25%"><asp:TextBox ID="txtPackagerate" runat="server" Width="98%" MaxLength="12" Enabled="false"/></td>
<td class="contentbold" style="width:25%" ></td>
<td style="width:25%"></td>
</tr>
<tr>
<td class="contentbold" >Approved Amount</td>
<td ><asp:TextBox ID="txtappamount" onkeypress="return NumValidate(event);" onkeyup="return validate(this)" runat="server" BackColor="GhostWhite" Width="98%" MaxLength="12"></asp:TextBox></td>
<td class="contentbold" >In Words</td>
<td align="left"><input id="txtappinwords" runat="server" type="text" readonly="readonly" style="width: 99%;" maxlength="500" /></td>
</tr>
<tr>
<td class="contentbold" >Status</td>
<td class="contentField" colspan="3">
<asp:Label ID="LblStatusPayer" runat="server" ></asp:Label>
<asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>
<asp:DropDownList ID="DdlStatus" runat="server">
<asp:ListItem Text='Select Status' /> 
<asp:ListItem Text='NEED MORE INFO'/>
<asp:ListItem Text='APPROVED' />
<asp:ListItem Text='DENIED' />
</asp:DropDownList></td>
<input type="hidden" runat="server" id="hidStatusPayer" />
</contenttemplate> 
<Triggers>
<asp:asyncPostBackTrigger ControlID="BtnProcess" /> 
</Triggers> 
</asp:UpdatePanel> 
</tr>
<tr>
<td class="contentbold">Payer Remarks</td>
<td class="contentbold" colspan="3"><asp:TextBox ID="txtPayerRemarks" runat="server" TextMode="MultiLine" Width="100%" MaxLength="2000"></asp:TextBox></td>
</tr>
</table>
</td>
</tr>
</table><br/><asp:HiddenField ID="hid_pkgds" runat="server" />
<asp:Button id="BtnProcess" runat="server" CssClass="formbutton" Text="Process" Width="120px" OnClick="BtnProcess_Click" OnClientClick="return ValidateBillgrid();"></asp:Button>
&nbsp; <asp:Button runat="server" ID="BtnReRequest" Text="Re Request" CssClass="formbutton" OnClick="BtnReRequest_Click" Visible="false" />
&nbsp; <asp:Button runat="server" ID="BtnUnlock" Text="Unlock" CssClass="formbutton" OnClick="BtnUnlock_Click" />
<asp:UpdatePanel id="UpdatePanel5" runat="server" UpdateMode="Conditional" >
 <contenttemplate>
<asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
</contenttemplate> 
<Triggers>
<asp:AsyncPostBackTrigger ControlID="BtnProcess" />
</Triggers>
 </asp:UpdatePanel>
<%--<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1">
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
--%><asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
<div class="container">
<div class="header">Checking...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>
</form>
</body>
</html>
