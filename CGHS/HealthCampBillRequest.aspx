<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampBillRequest.aspx.cs" Inherits="CGHS_HealthCampBillRequest" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title>Health Camp Bill Request</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../ClaimTPA.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript">
function onUpdating()
{ 
var pnlPopup = $get('<%= this.pnlPopup.ClientID%>'); 
pnlPopup.style.display = '';	 
var x=450;
var y=100; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}
function onUpdated() 
{ 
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

function Approverstatus()
{
 var status= document.getElementById('<%=DdlStatus.ClientID %>').selectedIndex; 
 if(status == "0")
   {
     alert("Please Select Status !!");
     return false;
   }
if(document.getElementById('<%=txtappamount.ClientID%>').value.length<1)
 {
 alert("Please Enter Bill Amount!!");
 document.getElementById("<%=txtappamount.ClientID%>").focus();
 return false;
 }
 if(isNaN(parseInt(document.getElementById('<%=txtappamount.ClientID%>').value)))
 {
 alert("Please Enter Bill Amount in Numbers !!");
 document.getElementById("<%=txtappamount.ClientID%>").focus();
 return false;
 }
 else
 {
   return true;
 }
}
</script>
<script type="text/javascript" language="javascript">				
function GetFooterTotal(txtBillAmount)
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
 var inputs = gridView.rows[i].getElementsByTagName('input')[1];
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
 billamt_tot=billamt_tot+billamt;
 }
 document.getElementById("<%=txtappamount.ClientID%>").value = billamt_tot;
 convert(document.getElementById("<%=txtappamount.ClientID%>").value);
}

 function validate(thisObject) 
 {
 var input = thisObject.value;
 
 if (input.length == 0) 
 {
  alert ("Please Enter Approved amount(In Number)");
  document.getElementById('<%=txtappinwords.ClientID%>').value ="";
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
 
 function ValidateLabEquipmentFields()
 {
     if(document.getElementById('<%=ddlItemName.ClientID %>').value =="0")
     {
        alert("Select Lab Equipment Item Name...");
        document.getElementById('<%=ddlItemName.ClientID %>').focus;
        return false;
     }
     else if(document.getElementById('<%=ddlPurpose.ClientID %>').value =="0")
     {
        alert("Select Lab Equipment Purpose...");
        document.getElementById('<%=ddlPurpose.ClientID %>').focus;
        return false;
     }
     else if(document.getElementById('<%=txtNos.ClientID %>').value.length=="0")
     {
        alert("Enter Lab Equipment Quantity value...");
        document.getElementById('<%=txtNos.ClientID %>').focus;
        return false;
     }
 }
 function validateDrugListFields()
 {
    if(document.getElementById('<%=ddlBrandName.ClientID %>').value =="0")
    {
        alert("Select Generic Name...");
        document.getElementById('<%=ddlBrandName.ClientID %>').focus;
        return false;
    }
    else if(document.getElementById('<%=txtStrength.ClientID %>').value.length =="0")
    {
        alert("Enter Drug List Strength value...");
        document.getElementById('<%=txtStrength.ClientID %>').focus;
        return false;
    }
    else if(document.getElementById('<%=txtQuantity.ClientID %>').value.length =="0")
    {
        alert("Enter Drug List Quantity value...");
        document.getElementById('<%=txtQuantity.ClientID %>').focus;
        return false;
    }
 }
 
 function validatePromotionalMaterialsField()
 {
     if(document.getElementById('<%=ddlName.ClientID %>').value =="0")
    {
        alert("Select Promotional Materials Name...");
        document.getElementById('<%=ddlName.ClientID %>').focus;
        return false;
    }
    else if(document.getElementById('<%=ddlPurposePromotional.ClientID %>').value =="0")
    {
        alert("Select Promotional Materials Purpose...");
        document.getElementById('<%=ddlPurposePromotional.ClientID %>').focus;
        return false;
    }
    else if(document.getElementById('<%=txtNosPromotional.ClientID %>').value.length =="0")
    {
        alert("Enter Promotional Materials Quantity...");
        document.getElementById('<%=txtNosPromotional.ClientID %>').focus;
        return false;
    }
 }
 
 function validateGeneralAdminFields()
 {
    if(document.getElementById('<%=ddlNameAdministrativeMaterials.ClientID %>').value =="0")
    {
        alert("Select General and Administrative Materials Name...");
        document.getElementById('<%=ddlNameAdministrativeMaterials.ClientID %>').focus;
        return false;
    }
    if(document.getElementById('<%=ddlPurposeAdministrativeMaterials.ClientID %>').value =="0")
    {
        alert("Select General and Administrative Materials Purpose...");
        document.getElementById('<%=ddlPurposeAdministrativeMaterials.ClientID %>').focus;
        return false;
    }
    else if(document.getElementById('<%=txtPurposeAdministrativeMaterials.ClientID %>').value.length =="0")
    {
        alert("Enter General And Administrative Materials Quantity...");
        document.getElementById('<%=txtPurposeAdministrativeMaterials.ClientID %>').focus;
        return false;
    }
 }
 
</script>

</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
<div style="width:100%" class="headerContent"> Health Camp Bill Ref ID :<asp:Label ID="LBLRefNo" runat="server" ></asp:Label>
</div>
<table style="width:100%" class="content" onmouseover="if(top.location!=document.location){parent.resizeCaller();}">
<tr>
<td colspan="4" style="width:100%">
<asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:Label ID="LblLockedBy" runat="server" ForeColor="red"></asp:Label> 
</td>
</tr>
<tr class="headerContent">
<td colspan="4">Camp Details</td>
</tr>
<tr>
<td class="contentbold" style="width:30%;">Health Camp Scheme</td>
<td style="width:25%;"><asp:Label ID="LblScheme" runat="server" ></asp:Label></td>
<td class="contentbold" style="width:30%;">Health Camp Type/ Purpose</td>
<td style="width:25%;"><asp:Label ID="LblHcType" runat="server" ></asp:Label></td>
</tr>
<tr>
<td class="contentbold">Health Camp Zone</td>
<td><asp:Label ID="Lblhczone" runat="server" ></asp:Label></td>
<td class="contentbold">Hospital Name</td>
<td><asp:Label ID="LblHospName" runat="server" ></asp:Label></td>
</tr>
<tr>
<td class="contentbold" style="width:20%;">Health Camp District</td>
<td style="width:25%;"><asp:Label ID="LblDistrict" runat="server" ></asp:Label></td>
<td class="contentbold">Health Camp Taluk</td>
<td><asp:Label ID="LblTaluk" runat="server" ></asp:Label></td>
</tr>
<tr>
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
<tr>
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
<tr class="headerContent">
<td colspan="4">Health Camp Functionary Details</td>
</tr>
<tr>
<td colspan="4">
<asp:GridView CssClass="content" ID="GV_Functionary" runat="server" Width="100%" AutoGenerateColumns="False" DataKeyNames="PROVIDER_FUNCTIONARIES_ID" HorizontalAlign="Left" AlternatingRowStyle-BackColor="GhostWhite" CaptionAlign="Left" OnRowDataBound="GV_Functionary_RowDataBound">
<Columns>
<asp:TemplateField>
<ItemTemplate>
<asp:CheckBox ID="chkSelect" runat="server" Width="2%" ToolTip='<%# Eval("FUNCTIONARY_DETAILS_ID") %>'/>
</ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="MASTER_TYPE_DATA" HeaderText="Functionary Type" HeaderStyle-Width="28%"></asp:BoundField>
<asp:BoundField DataField="FUNCTIONARY" HeaderText="Functionary" HeaderStyle-Width="30%"></asp:BoundField>
<asp:BoundField DataField="MOBILE" HeaderText="Mobile" HeaderStyle-Width="10%"></asp:BoundField>
<asp:BoundField DataField="FAX" HeaderText="Fax" HeaderStyle-Width="10%"></asp:BoundField>
<asp:BoundField DataField="EMAIL" HeaderText="Email" HeaderStyle-Width="20%"></asp:BoundField>
</Columns>
<HeaderStyle CssClass="headerContent" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite"/>
</asp:GridView>
<asp:UpdatePanel ID="FunctionaryUpdatePanel" runat="server">
<ContentTemplate>
<asp:Label ID="LblFunctionarymsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
</ContentTemplate>
</asp:UpdatePanel>
</td>
</tr>
<tr class="headerContent">
<td colspan="4">Specialities</td>
</tr>
<tr>
<td colspan="4"> 
 <asp:GridView CssClass="content" ID="gvSpecialities" runat="server" Width="100%" GridLines="None" ShowHeader="false"
 AutoGenerateColumns="False" AllowSorting="False" HorizontalAlign="Left" CaptionAlign="Left" OnRowDataBound="gvSpecialities_RowDataBound">
 <Columns>
 <asp:TemplateField>
 <ItemTemplate>
 <asp:CheckBox ID="chkSpeciality1" runat="server" ToolTip='<%#Eval("SPECIALITYID1") %>' Enabled="false"/> 
 </ItemTemplate>
</asp:TemplateField>
 <asp:BoundField DataField="SPECIALITY1" HeaderStyle-Width="25%"></asp:BoundField>

<asp:TemplateField>
 <ItemTemplate>
 <asp:CheckBox ID="chkSpeciality2" runat="server" ToolTip='<%#Eval("SPECIALITYID2") %>' Enabled="false"/>
 </ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="SPECIALITY2" HeaderStyle-Width="25%"> </asp:BoundField>
<asp:TemplateField>
 <ItemTemplate>
 <asp:CheckBox ID="chkSpeciality3" runat="server" ToolTip='<%#Eval("SPECIALITYID3") %>' Enabled="false"/>
 </ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="SPECIALITY3" HeaderStyle-Width="25%"> </asp:BoundField>
<asp:TemplateField>
 <ItemTemplate>
 <asp:CheckBox ID="chkSpeciality4" runat="server" ToolTip='<%#Eval("SPECIALITYID4") %>' Enabled="false"/>
 </ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="SPECIALITY4" HeaderStyle-Width="25%"> </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </td>
</tr>
<tr class="headerContent">
<td colspan="4">
Specialists Details<sup>*</sup></td>
</tr>
<tr>
<td colspan="4">
<asp:GridView CssClass="content" ID="gvSpecialist" runat="server" Width="100%" AutoGenerateColumns="False" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="SPECIALIST_ID" OnRowDataBound="gvSpecialist_RowDataBound">
<Columns>
<asp:TemplateField>
<ItemTemplate >
<asp:CheckBox ID="chkSelect" runat="server" Width="2%" ToolTip='<%# Eval("SPECIALISTS_DETAILS_ID") %>'/>
</ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="SPECIALIST_NAME" HeaderText="Specialist" HeaderStyle-Width="15%"></asp:BoundField>
<asp:BoundField DataField="SPECIALITYNAME" HeaderText="Speciality" HeaderStyle-Width="13%"></asp:BoundField>
<asp:BoundField DataField="QUALIFICATION" HeaderText="Qualification" HeaderStyle-Width="10%"></asp:BoundField>
<asp:BoundField DataField="REGISTRATION_NO" HeaderText="Registration Number" HeaderStyle-Width="10%"></asp:BoundField>
<asp:BoundField DataField="EXPERIENCE" HeaderText="Experience Years" HeaderStyle-Width="10%"></asp:BoundField>
<asp:BoundField DataField="MOBILE_NO" HeaderText="Mobile" HeaderStyle-Width="10%"></asp:BoundField>
<asp:BoundField DataField="NO_CASES_HANDLED" HeaderText="#Cases Handled" HeaderStyle-Width="10%"></asp:BoundField>
<asp:BoundField DataField="CONTRACT_TYPE" HeaderText="Contract Type" HeaderStyle-Width="20%"></asp:BoundField>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left"/>
<AlternatingRowStyle BackColor="GhostWhite"/>
</asp:GridView>
</td>
</tr>
<tr class="headerContent">
<td colspan="4">Other Staff Details</td>
</tr>
<tr>
<td colspan="4">
<asp:GridView CssClass="content" ID="gvOtherStaffDetails" runat="server" Width="100%" AutoGenerateColumns="False" HorizontalAlign="Left" CaptionAlign="Left" DataKeyNames="STAFFID" OnRowDataBound="gvOtherStaffDetails_RowDataBound">
<Columns>
<asp:TemplateField>
<ItemTemplate>
<asp:CheckBox ID="chkSelect" runat="server" Width="2%" ToolTip='<%# Eval("OTHER_STAFF_DETAILS_ID") %>'/>
</ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="STAFF_NAME" HeaderText="Staff Name" HeaderStyle-Width="15%"></asp:BoundField>
<asp:BoundField DataField="DEPARTMENTID" HeaderText="Department" HeaderStyle-Width="13%"></asp:BoundField>
<asp:BoundField DataField="JOB_ROLE" HeaderText="Job Role" HeaderStyle-Width="10%"></asp:BoundField>
<asp:BoundField DataField="QUALIFICATION" HeaderText="Qualification" HeaderStyle-Width="10%"></asp:BoundField>
<asp:BoundField DataField="EXPERIENCE" HeaderText="Experience Years" HeaderStyle-Width="10%"></asp:BoundField>
<asp:BoundField DataField="MOBILE_NO" HeaderText="Mobile" HeaderStyle-Width="10%"></asp:BoundField>
<asp:BoundField DataField="CONTRACT_TYPE" HeaderText="Contract Type" HeaderStyle-Width="10%"></asp:BoundField>
<asp:BoundField DataField="REMARKS" HeaderText="Remarks" HeaderStyle-Width="20%"></asp:BoundField>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</td>
</tr>
<tr class="headerContent">
<td colspan="4" class="headerContent">Inventory List</td>
</tr>
<tr class="headerContent2">
<td colspan="4">Lab Equipment</td>
</tr>
<tr>
<td colspan="4">
<asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<table style="width:100%" class="content">
<tr>
<td colspan="4" style="width:100%">
<asp:Label ID="lblLabEquipment" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:GridView CssClass="content" ID="gvLabEquipment" runat="server" Width="100%" AutoGenerateColumns="False" HorizontalAlign="Left" CaptionAlign="Left" OnRowDeleting="gvLabEquipment_RowDeleting" OnRowUpdating="gvLabEquipment_RowUpdating">
<Columns>
<asp:BoundField DataField="ITEM_NAME" HeaderText="Item Name" HeaderStyle-Width="30%"></asp:BoundField>
<asp:BoundField DataField="PURPOSE" HeaderText="Purpose" HeaderStyle-Width="30%"></asp:BoundField>
<asp:BoundField DataField="NOS" HeaderText="Nos." HeaderStyle-Width="26%"></asp:BoundField>
<asp:ButtonField CommandName="Delete" Text="Delete" ButtonType="Link" HeaderStyle-Width="7%"/>
 <asp:ButtonField CommandName="Update" Text="Update" ButtonType="Link" HeaderStyle-Width="7%"/>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite"/>
</asp:GridView>
</td>
</tr>
<tr class="headerContent2">
<td style="width:30%">Item Name</td>
<td style="width:30%">Purpose</td>
<td colspan="2" style="width:40%">Nos./Quantity</td>
</tr>
<tr>
<td>
<asp:DropDownList ID="ddlItemName" runat="server" Width="98%"></asp:DropDownList></td>
<td><asp:DropDownList ID="ddlPurpose" runat="server" Width="98%"></asp:DropDownList></td>
<td colspan="2"><asp:TextBox ID="txtNos" runat="server" MaxLength="4" Width="99%"></asp:TextBox></td>
</tr>
<tr> 
<td colspan="4">
<asp:Button ID="btnSaveLabEquipment" runat="server" CssClass="formbutton" OnClientClick="return ValidateLabEquipmentFields();" Text="Add" OnClick="btnSaveLabEquipment_Click" Width="8%"/>
</td>
</tr>
</table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnSaveLabEquipment" />
<asp:AsyncPostBackTrigger ControlID="gvLabEquipment" />
</Triggers>
</asp:UpdatePanel>
</td>
</tr>
<tr class="headerContent2">
<td colspan="4">Drug List</td>
</tr>
<tr>
<td colspan="4" style="width: 100%">
<asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<table style="width:100%; border:0" class="content">
<tr>
<td colspan="5">
<asp:GridView CssClass="content" ID="gvDrugList" runat="server" Width="100%" AutoGenerateColumns="False" DataKeyNames="DRUG_LIST_ID" HorizontalAlign="Left" CaptionAlign="Left" OnRowDeleting="gvDrugList_RowDeleting" OnRowUpdating="gvDrugList_RowUpdating">
<Columns>
<asp:BoundField DataField="BRAND_NAME" HeaderText="Brand Name" HeaderStyle-Width="15%"></asp:BoundField>
<asp:BoundField DataField="GENERIC_NAME" HeaderText="Generic Name" HeaderStyle-Width="30%"></asp:BoundField>
<asp:BoundField DataField="CLASSNAME" HeaderText="Class" HeaderStyle-Width="15%"></asp:BoundField>
<asp:BoundField DataField="STRENGTH" HeaderText="Strength" HeaderStyle-Width="13%"></asp:BoundField>
<asp:BoundField DataField="QUANTITY" HeaderText="Quantity" HeaderStyle-Width="13%"></asp:BoundField>
<asp:ButtonField CommandName="Delete" Text="Delete" ButtonType="Link" HeaderStyle-Width="7%"/>
<asp:ButtonField CommandName="Update" Text="Update" ButtonType="Link" HeaderStyle-Width="7%"/>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</td>
</tr>
<tr class="headerContent2">
<td style="width:30%">Brand Name</td>
<td style="width:15%">Generic Name</td>
<td style="width:15%">Class</td>
<td style="width:15%">Strength</td>
<td style="width:25%">Quantity</td>
</tr>
<tr>
<td><asp:DropDownList ID="ddlBrandName" runat="server" Width="98%" AutoPostBack="True" OnSelectedIndexChanged="ddlBrandName_SelectedIndexChanged"></asp:DropDownList> </td>
<td><asp:DropDownList ID="ddlGenericName" runat="server" Width="98%" Enabled="false"></asp:DropDownList></td>
<td><asp:DropDownList ID="ddlClass" runat="server" Width="98%" Enabled="false"></asp:DropDownList> </td>
<td><asp:TextBox ID="txtStrength" runat="server" MaxLength="30" Width="98%"></asp:TextBox></td>
<td><asp:TextBox ID="txtQuantity" runat="server" MaxLength="30" Width="99%"  ></asp:TextBox> </td>
</tr>
    <tr>
<td colspan="5">
<asp:Button ID="btnDrugList" runat="server" CssClass="formbutton" OnClick="btnDrugList_Click" Text="Add" Width="8%" OnClientClick="return validateDrugListFields();"/>
<asp:Label ID="lblDrugList" runat="server" CssClass="bluecontentbold"></asp:Label></td>
    </tr>
</table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnDrugList" />
<asp:AsyncPostBackTrigger ControlID="gvDrugList" />
</Triggers>
</asp:UpdatePanel>
</td>
</tr>
<tr>
<td colspan="4">
<asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<table style="width:100%" class="content">
<tr class="headerContent2">
<td colspan="4">Promotional Materials</td>
</tr>
<tr>
<td colspan="4">
<asp:GridView CssClass="content" ID="gvPromotionalMaterials" runat="server" Width="100%" AutoGenerateColumns="False" HorizontalAlign="Left" CaptionAlign="Left" OnRowDeleting="gvPromotionalMaterials_RowDeleting" OnRowUpdating="gvPromotionalMaterials_RowUpdating">
<Columns>
<asp:BoundField DataField="NAME" HeaderText="Name" HeaderStyle-Width="30%"></asp:BoundField>
<asp:BoundField DataField="PURPOSE" HeaderText="Purpose" HeaderStyle-Width="30%"></asp:BoundField>
<asp:BoundField DataField="Quantity" HeaderText="Nos." HeaderStyle-Width="26%"></asp:BoundField>
<asp:ButtonField CommandName="Delete" Text="Delete" ButtonType="Link" HeaderStyle-Width="7%"/>
<asp:ButtonField CommandName="Update" Text="Update" ButtonType="Link" HeaderStyle-Width="7%"/>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</td>
</tr>
<tr class="headerContent2">
<td style="width:30%">Name</td>
<td style="width:30%">Purpose</td>
<td style="width:40%" colspan="2">Nos./Quantity</td>
</tr>
<tr>
<td><asp:DropDownList ID="ddlName" runat="server" Width="98%"></asp:DropDownList></td>
<td><asp:DropDownList ID="ddlPurposePromotional" runat="server" Width="98%"></asp:DropDownList></td>
<td colspan="2"><asp:TextBox ID="txtNosPromotional" runat="server" MaxLength="4" Width="99%"></asp:TextBox></td>
</tr>
<tr>
<td colspan="4">
<asp:Button ID="btnPromotionalMaterials" runat="server" CssClass="formbutton" OnClick="btnPromotionalMaterials_Click" Text="Add" Width="8%" OnClientClick="return validatePromotionalMaterialsField();"/>
<asp:Label ID="lblPromotionalMaterials" runat="server" CssClass="bluecontentbold"/>
</td>
</tr>
</table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnPromotionalMaterials" />
<asp:AsyncPostBackTrigger ControlID="gvPromotionalMaterials" />
</Triggers>
</asp:UpdatePanel>
</td>
</tr>
<tr class="headerContent2">
<td colspan="4">General and Administrative Materials</td>
</tr>
<tr>
<td colspan="4">
<asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<table style="width:100%" class="content">
<tr>
<td colspan="4">
<asp:GridView CssClass="content" ID="gvGeneralAndAdministrativeMaterials" runat="server" Width="100%" AutoGenerateColumns="False" HorizontalAlign="Left" CaptionAlign="Left" OnRowDeleting="gvGeneralAndAdministrativeMaterials_RowDeleting" OnRowUpdating="gvGeneralAndAdministrativeMaterials_RowUpdating">
<Columns>
<asp:BoundField DataField="NAME" HeaderText="Name" HeaderStyle-Width="30%" ></asp:BoundField>
<asp:BoundField DataField="PURPOSE" HeaderText="Purpose" HeaderStyle-Width="30%"></asp:BoundField>
<asp:BoundField DataField="Quantity" HeaderText="Nos." HeaderStyle-Width="26%"></asp:BoundField>
<asp:ButtonField CommandName="Delete" Text="Delete" ButtonType="Link" HeaderStyle-Width="7%"/>
<asp:ButtonField CommandName="Update" Text="Update" ButtonType="Link" HeaderStyle-Width="7%"/>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left"/>
<AlternatingRowStyle BackColor="GhostWhite"/>
</asp:GridView>
</td>
</tr>
<tr class="headerContent2">
<td style="width:30%">Name</td>
<td style="width:30%">Purpose</td>
<td style="width:40%" colspan="2">Nos./Quantity</td>
</tr>
<tr>
<td><asp:dropdownlist ID="ddlNameAdministrativeMaterials" runat="server" Width="98%"></asp:dropdownlist></td>
<td><asp:DropDownList ID="ddlPurposeAdministrativeMaterials" runat="server" Width="98%"></asp:DropDownList></td>
<td colspan="2"><asp:TextBox ID="txtPurposeAdministrativeMaterials" runat="server" MaxLength="4" Width="99%"></asp:TextBox></td>
</tr>
<tr>
<td colspan="4">
<asp:Button ID="btnAdministrativeMaterials" runat="server" CssClass="formbutton" OnClick="btnAdministrativeMaterials_Click" Text="Add" Width="8%" OnClientClick="return validateGeneralAdminFields();" />
<asp:Label ID="lblGeneralAndAdminMaterials" runat="server" CssClass="bluecontentbold"></asp:Label>
</td>
</tr>
</table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnAdministrativeMaterials" />
<asp:AsyncPostBackTrigger ControlID="gvGeneralAndAdministrativeMaterials" />
</Triggers>
</asp:UpdatePanel>
</td>
</tr>
<tr class="headerContent">
<td colspan="4">Provider Remarks</td>
</tr>
<tr>
<td colspan="4"><asp:TextBox ID="txtProviderRemarks" runat="server" MaxLength="1000" TextMode="MultiLine" Width="99%"></asp:TextBox></td>
</tr>
<tr class="headerContent">
<td colspan="4">Health Camp Billing Details</td>
</tr>
<tr>
<td colspan="4">
<asp:Label ID="lblHealthCampBillingDetails" runat="server" CssClass="bluecontentbold"></asp:Label>
<asp:GridView CssClass="content" ID="gvHealthCampBillingDetails" runat="server" Width="100%" AutoGenerateColumns="False" HorizontalAlign="Left" CaptionAlign="Left" OnRowDataBound="gvHealthCampBillingDetails_OnRowDataBound" DataKeyNames="CHARGE_TYPE_ID">
<Columns>
<asp:BoundField DataField="BILL_CHARGE_TYPE" HeaderText="Service" HeaderStyle-Width="30%" ></asp:BoundField>
<asp:TemplateField HeaderText="Details" HeaderStyle-Width="30%"> 
<ItemTemplate> 
<asp:TextBox ID="txtDetails" runat="server" Text='<%# Eval("DETAILS") %>' Width="98%" MaxLength="100" />
</ItemTemplate> 
</asp:TemplateField>
<asp:TemplateField HeaderText="Bill Amount" HeaderStyle-Width="20%"> 
<ItemTemplate> 
<asp:TextBox ID="txtBillAmount" runat="server" Text='<%# Eval("BILL_AMOUNT") %>' Width="98%" MaxLength="15" onkeypress="return NumValidate(event);" />
</ItemTemplate> 
</asp:TemplateField>
<asp:TemplateField HeaderText="Is a part of package?" HeaderStyle-Width="20%" > 
<ItemTemplate> 
<asp:RadioButtonList ID="rb24X7" runat="server" RepeatDirection="Horizontal" ToolTip='<%# Eval("IS_PART_OF_PACKAGE") %>'>
<asp:ListItem Value="Y">Yes</asp:ListItem>
<asp:ListItem Selected="True" Value="N">No</asp:ListItem>
</asp:RadioButtonList>
</ItemTemplate>
</asp:TemplateField>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</td>
</tr>
<tr class ="headerContent2">
<td style="width:25%">Bill Amount<sup>*</sup></td>
<td style="width:15%"><asp:TextBox ID="txtappamount" onkeypress="return NumValidate(event);" onkeyup="return validate(this)" runat="server" BackColor="GhostWhite" Width="98%" MaxLength="12"></asp:TextBox></td>
<td style="width:5%">In Words</td>
<td style="width:50%"><input id="txtappinwords" runat="server" type="text" readonly="readonly" style="width: 99%;" maxlength="500" /></td>
</tr>
<tr>
<td  class="contentbold">Status<sup>*</sup></td>
<td colspan="4">
<asp:UpdatePanel id="UpdatePanel6" runat="server"  UpdateMode="Conditional">
 <contenttemplate>
<asp:DropDownList ID="DdlStatus" runat="server" CssClass="content">
</asp:DropDownList></td>
<%--<input type="hidden" runat="server" id="hidStatusPayer" />--%>

</td>
</tr>
<tr>
<td colspan="4"><asp:Label ID="lblAdministrativeMaterials" runat="server" CssClass="bluecontentbold"></asp:Label></td>
</contenttemplate> 
<Triggers>

</Triggers> 
</asp:UpdatePanel></td>
</tr>
<tr class="headerContent">
<td colspan="4">Upload Documents </td>
</tr>
 <tr>
 <td colspan="4">
 <asp:UpdatePanel ID="UpdatePanel7" runat="server" UpdateMode="Conditional">
<ContentTemplate>
 <asp:GridView CssClass="content" ID="gvUploadDocuments" runat="server" Width="100%" AutoGenerateColumns="False" DataKeyNames="UPLOAD_DOC_ID,CHARGE_TYPE_ID" HorizontalAlign="Left" CaptionAlign="Left">
 <Columns>
 <asp:BoundField DataField="BILL_CHARGE_TYPE" HeaderText="Service" HeaderStyle-Width="30%" ></asp:BoundField>
<asp:TemplateField HeaderText="Upload File" HeaderStyle-Width="30%" >  
  <ItemTemplate>   
  <asp:FileUpload ID="flpUploadDoc"  runat="server" />
  <asp:Label ID="lblupload" runat="server" Text='<%# Eval("UPLOAD_DOC") %>'></asp:Label>
 </ItemTemplate> 
</asp:TemplateField>
<asp:TemplateField HeaderText="Remark" HeaderStyle-Width="40%" >   
  <ItemTemplate>   
  <asp:TextBox ID="txtRemarks"  runat="server" Text='<%# Eval("REMARKS") %>' MaxLength="500" Width="99%"  />
 </ItemTemplate> 
</asp:TemplateField >
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle  BackColor="GhostWhite" />
 </asp:GridView>
 </ContentTemplate>
<Triggers>
 <asp:PostBackTrigger ControlID="btnSubmitHealthCampClaims" />
</Triggers>
</asp:UpdatePanel>
 </td>
 </tr>
<tr>
<td colspan="4">
<asp:Button ID="btnSubmitHealthCampClaims" runat="server" Text="Submit Health Camp Claims/Bills" CssClass="formbutton" OnClientClick="return Approverstatus();" OnClick="btnSubmitHealthCampClaims_Click"/> 
&nbsp; <asp:Button runat="server" ID="BtnUnlock" Text="Unlock" CssClass="formbutton" OnClick="BtnUnlock_Click" /> 
<asp:UpdatePanel ID="UpdatePanel8" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"/>
</ContentTemplate>
<Triggers>
</Triggers>
</asp:UpdatePanel>
</td> 
</tr>
</table>

<asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
<ContentTemplate>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="ddlGenericName" />
<asp:AsyncPostBackTrigger ControlID="btnDrugList" />
<asp:AsyncPostBackTrigger ControlID="btnSaveLabEquipment" />
<asp:AsyncPostBackTrigger ControlID="btnPromotionalMaterials" />
<asp:AsyncPostBackTrigger ControlID="gvPromotionalMaterials" />
<asp:AsyncPostBackTrigger ControlID="gvLabEquipment" />
<asp:AsyncPostBackTrigger ControlID="gvDrugList" />
<asp:AsyncPostBackTrigger ControlID="gvPromotionalMaterials" />
<asp:AsyncPostBackTrigger ControlID="btnAdministrativeMaterials" />
<asp:AsyncPostBackTrigger ControlID="gvGeneralAndAdministrativeMaterials" />
<asp:AsyncPostBackTrigger ControlID="ddlBrandName" />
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
<ScriptAction Script="onUpdated();"/> 
</Parallel> 
</OnUpdated>
</Animations>
</ajaxToolkit:UpdatePanelAnimationExtender> 
<asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
<div class="container">
<div class="header">Checking...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt=""/>
</div>
</div>
</asp:Panel>
</form>
</body>
</html>
