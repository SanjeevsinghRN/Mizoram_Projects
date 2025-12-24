<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampMasters.aspx.cs" Inherits="CGHS_HealthCampMasters" EnableSessionState="ReadOnly" EnableViewState="false"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title>Health Camp Masters Management Platform remedinet.com </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link rel="stylesheet" type="text/css" href="../ddtabmenufiles/glowtabs.css" />
<script type="text/javascript" src="../hConnect/ajaxtabs/ajaxtabs.js"></script>
<script type="text/javascript">

var iframeids=["_ddajaxtabsiframe-countrydivcontainer"]
var iframehide="yes"

function resizeCaller() 
{
var dyniframe=new Array()
for (i=0; i<iframeids.length; i++)
{
if (document.getElementById)
resizeIframe(iframeids[i])

if ((document.all || document.getElementById) && iframehide=="no")
{
var tempobj=document.all? document.all[iframeids[i]] : document.getElementById(iframeids[i])
tempobj.style.display="block"
}
}
}

function resizeIframe(frameid)
{
var FFextraHeight="1";  
var currentfr=document.getElementById(frameid)

if (currentfr && !window.opera)
{ 
currentfr.style.display="block" 

if (currentfr.contentDocument && currentfr.contentDocument.body.offsetHeight) //ns6 syntax
{
currentfr.height = currentfr.contentDocument.body.offsetHeight+FFextraHeight;  
} 
else if (currentfr.Document && currentfr.Document.body.scrollHeight)
{
currentfr.height = currentfr.Document.body.scrollHeight; 
}

}
else
{
var ffheight=document.getElementsByTagName("iframe").item(0).contentDocument.body.offsetHeight;
ffheight=ffheight+'px';
document.getElementsByTagName("iframe").item(0).style.height=ffheight; 
}
}

function readjustIframe(loadevt) 
{
var crossevt=(window.event)? event : loadevt
var iframeroot=(crossevt.currentTarget)? crossevt.currentTarget : crossevt.srcElement
if (iframeroot)
resizeIframe(iframeroot.id);
}

function loadintoIframe(iframeid, url)
{
if (document.getElementById)
document.getElementById(iframeid).src=url
}

if (window.addEventListener)
{
window.addEventListener("load", resizeCaller, false) 
}

else if (window.attachEvent)
{
window.attachEvent("onload", resizeCaller) 
}
else
{
window.onload=resizeCaller 
}
</script>

</head>
<body ondragstart="return false" draggable="false">
 <table style="width: 100%; text-align: left" class="contents" cellpadding="0" cellspacing="0">
 <tr>
 <td align="right">
 Welcome &nbsp;<asp:Label ID="LblUserName" runat="server" CssClass="bluecontent"></asp:Label>
 &nbsp; &nbsp; <a href="../UserManagement/Logout.aspx">Log-Out</a> 
 </td>
 </tr>
 <tr style="background-color: #f8f8ff; font-size: 9px">
 <td class="glowingtabs">
 <ul id="ddtabs2">
<li><a href="../Payer/FieldDoctorManage.aspx" id="a_camp_doc" runat="server"  rel="#iframe" ><span>Camp Doctors/Supervisor</span></a></li>
<li><a href="../LabSync/EmpanelmentAuthType.aspx?MasterType=CT" id="a_camptype" runat="server"  rel="#iframe" ><span>Camp Purpose/ Types</span></a></li>
<li><a href="HealthCampPackageMaster.aspx" id="a_camppackage" runat="server"  rel="#iframe"  visible="false"><span>Camp Packages</span></a></li>
<li><a href="HealthCampPackageItemMaster.aspx" id="a_camppackage_item" runat="server"  rel="#iframe" visible="false"><span>Package Item Master</span></a></li>
<li><a href="HealthCampIndentBillLimit.aspx" id="a_camp_indent_limit" runat="server"  rel="#iframe" visible="false"><span>Camp Indent/Bill Limit</span></a></li>
<li><a href="HealthCampSchedule_ReminderTimeGap.aspx" id="a_schedule_timegap" runat="server"  rel="#iframe" visible="false"><span>Camp Schedule & Reminder Date Gap</span></a></li>
<li><a href="HealthCampBillCategory.aspx" id="a_bill_cat" runat="server"  rel="#iframe" visible="false"><span>Bill Category</span></a></li>
<li><a href="HealthCampChargeType.aspx" id="a_charge_type" runat="server"  rel="#iframe" visible="false"><span>Camp Charge Type</span></a></li>
<li><a href="HealthCampBillCategory.aspx?Type=BDC" id="a1_bill_Category" runat="server"  rel="#iframe" visible="false"><span>Bill Document Category</span></a></li>
<li><a href="HealthCampBillDocument.aspx" id="a_bill_doc" runat="server"  rel="#iframe" visible="false"><span>Bill Document Type</span></a></li>
<%--<li><a href="../hConnect/PhUpdateProduct.aspx" id="a_pharma" runat="server"  rel="#iframe" ><span>Pharmacy Master</span></a></li>--%>
<li><a href="HealthCampItemNameInventoryMaster.aspx" id="a_item_name_inventory" runat="server"  rel="#iframe" visible="false"><span>Item Name Inventory Master</span></a></li>
<li><a href="HealthCampItemPurposeInventoryMaster.aspx" id="a_item_purpose" runat="server"  rel="#iframe" visible="false"><span>Item Purpose Inventory Master</span></a></li>
<li><a href="HealthCampDrugGenericNameMaster.aspx" runat="server" id="a_drug_generic"  visible="false"  rel="#iframe"><span>Drug Generic Name Master</span></a></li>
<li><a href="HealthCampDrugClassMaster.aspx" runat="server" id="a_drug_class"  visible="false"  rel="#iframe"><span>Drug Class Master</span></a></li>
<li><a href="HealthCampDrugListMaster.aspx" id="a_Drug_List_Master" runat="server" visible="false" rel="#iframe" ><span>Drug List Master</span></a></li>
<li><a href="HCChiefComplaintMaster.aspx" id="a_chief_complaint" runat="server" visible="false" rel="#iframe" ><span>Chief Complaint Master</span></a></li>
<li><a href="HCSignsSymptomsMaster.aspx" id="a_signs_symptoms" runat="server" visible="false" rel="#iframe" ><span>Signs And Symptoms</span></a></li>
<li><a href="HCOprationProcedureMaster.aspx" runat="server" id="a_OpProcedure" rel="#iframe" visible="false"><span>Opration Procedure Master</span></a></li>
<li><a href="../hConnect/ADDDiagnosticTest.aspx" runat="server" id="a_newtest"  visible="false"  rel="#iframe"><span>Diagnostic Tests</span></a></li>
<li><a href="../hConnect/ProfilehCon.aspx" rel="#iframe" id="a_profile" runat="server" visible="false"><span>Profile</span></a></li>
<li><a id="a_ppnhome" href="HealthCampInbox.aspx" runat="server"  ><span> < Back </span></a></li>
 </ul>
 </td>
 </tr>
 <tr>
 <td>
 <div id="countrydivcontainer" style="width: 100%; border-bottom: 1px solid #7e9fff; height: auto; margin-top: 5px;">
 </div>
 </td>
 </tr>

<script type="text/javascript">
var countries=new ddajaxtabs("ddtabs2", "countrydivcontainer")
countries.setpersist(false)
countries.setselectedClassTarget("link") 
countries.init()
</script>

</table>
</body>
</html>
