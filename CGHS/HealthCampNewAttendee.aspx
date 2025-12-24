<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampNewAttendee.aspx.cs" Inherits="CGHS_HealthCampNewAttendee" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
 <title> HealthCamp Add/Update Attendee Management </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<link rel="StyleSheet" href="../calendar.css" type="text/css" />
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="javascript" src="../ClaimTPA.js"></script>
<script type="text/javascript" language="javascript">
function ICDSelected(source, eventArgs ) 
 {
 var txtid=source.get_element().id;
 document.getElementById(txtid).value=""; 
 var icdcode=eventArgs.get_value();
 if(icdcode.length>3)
 { 
 document.getElementById(txtid).value=icdcode; 
 }
}

function FinalICDSelected(source, eventArgs)
{
var txtid = source.get_element().id;
document.getElementById(txtid).value="";
var finalicdcode=eventArgs.get_value();
if(finalicdcode.length>3)
{
 document.getElementById(txtid).value=finalicdcode;
}
}

function ChiefComplaintSelected(source, eventArgs)
{
document.getElementById("hidChiefComplaint").value="";
 var ChiefComplaintID=eventArgs.get_value();
 if(ChiefComplaintID.length>3)
 { 
 document.getElementById("hidChiefComplaint").value=ChiefComplaintID; 
 }
}

function SignSymptomsSelected(source, eventArgs)
{
document.getElementById("hidSignsAndSymptoms").value="";
 var SignsAndSymptomsID=eventArgs.get_value();
 if(SignsAndSymptomsID.length>3)
 { 
 document.getElementById("hidSignsAndSymptoms").value=SignsAndSymptomsID; 
 }
}

function TestsInvestigationsSelected(source, eventArgs)
{
document.getElementById("hidTestsAndInvestigations").value="";
 var TestsInvestigationsID=eventArgs.get_value();
 if(TestsInvestigationsID.length>3)
 { 
 document.getElementById("hidTestsAndInvestigations").value=TestsInvestigationsID; 
 }
}
function SpecialistSelected(source, eventArgs)
{
document.getElementById("hidSpecialist").value="";
 var SpecialistID=eventArgs.get_value();
 if(SpecialistID.length>3)
 { 
 document.getElementById("hidSpecialist").value=SpecialistID; 
 }
}

function  FormFieldValidate()
{
    if(document.getElementById('<%=txtAttendeeName.ClientID%>').value=="")
    {
         alert('Please Enter Attendee Name!!');
         document.getElementById('<%=txtAttendeeName.ClientID %>').focus();
         return false;
    }
    if(document.getElementById('<%=ddlCardType.ClientID%>').value=="0")
    {
         alert('Please Select Card Type!!');         
         return false;
    }
    if(document.getElementById('<%=txtCardNo.ClientID%>').value=="")
    {
         alert('Please Enter Card Number!!');      
         document.getElementById('<%=txtCardNo.ClientID %>').focus();   
         return false;
    }
    if(document.getElementById('<%=txtFamilyHeadName.ClientID%>').value=="")
    {
         alert('Please Enter Family Head Name!!');      
         document.getElementById('<%=txtFamilyHeadName.ClientID %>').focus();   
         return false;
    }    
    var dtxt=document.getElementById('<%=txtVisitDate .ClientID %>').value;
    if(dtxt.length<10)
    {
         alert('Please Enter Patient Visit Date!!');      
         document.getElementById('<%=txtVisitDate.ClientID %>').focus();   
         return false;
    }
    if(dtxt.length>0)
    {
     if (isDate1(dtxt)==false)
      {
       document.getElementById('<%=txtVisitDate.ClientID %>').focus()
       return false;
      }
    }  
    dtxt=document.getElementById('<%=txtDOB .ClientID %>').value;
    if(dtxt.length<10)
    {
         alert('Please Enter Date Of Birth!!');      
         document.getElementById('<%=txtDOB.ClientID %>').focus();   
         return false;
    }
    if(dtxt.length>0)
    {
     if (isDate1(dtxt)==false)
      {
       document.getElementById('<%=txtDOB.ClientID %>').focus();
       return false;
      }
    }
    if(document.getElementById('<%=hidChiefComplaint.ClientID%>').value=="")
    {        
         alert('Please Enter Chief Complaint!!');      
         document.getElementById('<%=txtChiefComplaint.ClientID %>').focus();   
         return false;
    }    
    if(document.getElementById('<%=hidSignsAndSymptoms.ClientID%>').value=="")
    {        
         alert('Please Enter Signs And Symptoms!!');      
         document.getElementById('<%=txtSignsAndSymptoms.ClientID %>').focus();   
         return false;
    }        
    var gdProv  =document.getElementById('<%=gdProvisionalDiagnosis.ClientID%>');
    if(gdProv==null || gdProv.rows.length<1)
    {
         alert('Please Enter Provisional Diagnosis!!');      
         document.getElementById('<%=txtProvisionalDiagnosis.ClientID %>').focus();   
         return false;    
    }
//    if(document.getElementById('<%=ddlScreeningDoctor.ClientID%>').value=="0")
//    {
//         alert('Please Select Screening Doctor!!');         
//         return false;
//    }
    return true;
}


function ValidateTestsAndInvestigations()
{
if(document.getElementById('<%=txtTestsAndInvestigations.ClientID%>').value=="" ||document.getElementById('<%=txtTestsAndInvestigations.ClientID%>').value=="Enter Tests/Investigations")
{
alert('Please Select Tests And Investigations!!');   
return false;
}
var txt = document.getElementById('<%=txtTestsAndInvestigations.ClientID%>').value

var grid=document.getElementById ("<%=gdTestsAndInvestigations.ClientID %>");
for(var i=1;i<grid.rows.length;i++)
{
var celltext1 ="";
if(isFireFox())
{
celltext1=(grid.rows[i].cells[1].textContent);
}
else
{
celltext1=(grid.rows[i].cells[1].innerText);
}
if(txt== celltext1)
{
document.getElementById ('<%= Lblmsg.ClientID %>').innerHTML="";
alert("The Test/Investigation Already Exists !!");
return false;
}
}
}

function ValidateDrug()
{
if(document.getElementById('<%=ddlGenericName.ClientID%>').value=="0")
{
alert('Please Select Generic Name!!');   
return false;
}
if(document.getElementById('<%=ddlBrandName.ClientID%>').value=="0")
{
alert('Please Select Brand Name!!');   
return false;
}
if(document.getElementById('<%=ddlClass.ClientID%>').value=="0")
{
alert('Please Select Class!!');   
return false;
}
if(document.getElementById('<%=txtStrenght.ClientID%>').value=="")
{
alert('Please Select Strength!!');   
return false;
}
if(document.getElementById('<%=txtQty.ClientID%>').value=="")
{
alert('Please Select Quantity!!');   
return false;
}
var genname = document.getElementById('<%=ddlGenericName.ClientID%>');
gentext = genname.options[genname.selectedIndex].text;
var brandname =document.getElementById('<%=ddlBrandName.ClientID%>');
brannametext =brandname.options[brandname.selectedIndex].text;
var classname = document.getElementById('<%=ddlClass.ClientID%>');
classnametext =classname.options[classname.selectedIndex].text;

var grid=document.getElementById ("<%=gdDrugPrescribed.ClientID %>");
for(var i=1;i<grid.rows.length;i++)
{
var celltext1 ="";
var celltext2 ="";
var celltext3 ="";
if(isFireFox())
{
celltext1=(grid.rows[i].cells[1].textContent);
celltext2=(grid.rows[i].cells[2].textContent);
celltext3=(grid.rows[i].cells[3].textContent);
}
else
{
celltext1=(grid.rows[i].cells[1].innerText);
celltext2=(grid.rows[i].cells[2].innerText);
celltext3=(grid.rows[i].cells[3].innerText);
}
if(brannametext== celltext1 && gentext ==celltext2 && classnametext ==celltext3)
{
document.getElementById ('<%= Lblmsg.ClientID %>').innerHTML="";
alert("The Generic Name, Brand Name and Class Name Already Exists !!");
return false;
}
}
}

function ValidateProvisionalDiagnosis()
{
if(document.getElementById('<%=txtProvisionalDiagnosis.ClientID%>').value=="" ||document.getElementById('<%=txtProvisionalDiagnosis.ClientID%>').value=="Enter ICD Code")
{
alert('Please Select Provisional Diagnosis!!');   
return false;
}
var txt = document.getElementById('<%=txtProvisionalDiagnosis.ClientID%>').value

var grid=document.getElementById ("<%=gdProvisionalDiagnosis.ClientID %>");
for(var i=1;i<grid.rows.length;i++)
{
var celltext1 ="";
if(isFireFox())
{
celltext1=(grid.rows[i].cells[0].textContent);
}
else
{
celltext1=(grid.rows[i].cells[0].innerText);
}
if(txt== celltext1)
{
document.getElementById ('<%= Lblmsg.ClientID %>').innerHTML="";
alert("The Provisional Diagnosis Already Exists !!");
return false;
}
}
}
function isFireFox()
{
return navigator.appName == "Netscape";
}

function chkSpecialChars(cntrl)
{
var input=document.getElementById(cntrl).value;
var iChars = "!@#$%^&*()+=[]\\\',.{}|\":<>?;--\/";
for (var i = 0; i < input.length; i++)
{
if (iChars.indexOf(input.charAt(i)) != -1)
{
alert ("Please Remove Special characters And Try Again.!!");
document.getElementById(cntrl).value="";
document.getElementById(cntrl).focus();
return false;
}
}
return true;
}

</script>
<script type="text/javascript" language="javascript" id="jscal1x">
document.write(getCalendarStyles());
 var calx = new CalendarPopup("Div2"); 
 </script> 
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server" ></ajaxToolkit:ToolkitScriptManager>
 <div style="width:100%; text-align:center" class="headerContent"><asp:Label ID="lblHeaderAttendee" runat="server" Text="Add Attendee Information"></asp:Label></div>
<table style="width:100%" class="content">
<tr>
<td>
<asp:UpdatePanel ID="UP" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<table style="width:100%" class="content">
 <tr>
 <td colspan="4" class="gridheader">Health Camp Information</td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentField" style="width:25%">Camp Id</td>
 <td class="contentField" style="height: 11px" >Coordinator's Name</td>
 <td class="contentField" style="width:25%">Participation Hospital Name</td>
 <td class="contentField" >Hospital Address</td>
 </tr>
 <tr>
 <td ><asp:Label ID="lblCampId" runat="server"></asp:Label></td> 
 <td><asp:Label ID="lblCoordinatorName" runat="server"></asp:Label></td>
 <td ><asp:Label ID="lblParticipatingHospital" runat="server"></asp:Label>
 <input id="hidParticipatingHospCode" type="hidden" runat="server" />
 <td ><asp:Label ID="lblHospAddress" runat="server"></asp:Label></td> 
 </td> 
 
 </tr>
 <tr class="contentBack"> 
 
 <td class="contentField" >HealthCamp Purpose/Type</td>
 <td class="contentField" >HealthCamp Address</td>
 <td class="contentField" style="width:25%">HealthCamp Date From</td>
 <td class="contentField" style="width:25%">HealthCamp Date To</td>
 
 
 </tr>
 <tr>
 
 <td ><asp:Label ID="lblCampType" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblCampAddress" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblDateFrom" runat="server"></asp:Label></td> 
 <td ><asp:Label ID="lblDateTo" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack"> 
 
 <td class="contentField" style="height: 11px" >HealthCamp Doctor</td>
 <td class="contentField" >Contact No.</td>
 <td class="contentField" style="height: 11px" >Specialities Covered</td>
 <td class="contentField" style="height: 11px" ></td>
 </tr>
 <tr>
 <td ><asp:Label ID="lblCampDoctorName" runat="server"></asp:Label></td> 
  <td ><asp:Label ID="lblContactNo" runat="server"></asp:Label></td>
 <td ><asp:Label ID="lblSpecialitiesCovered" runat="server"></asp:Label></td> 
 <td ></td>
 </tr>
 <tr class="gridheader">
 <td colspan="4">Attendee Details</td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentField" >Attendee Name<sup>*</sup></td>
 <td class="contentField" >Card Type<sup>*</sup></td>
 <td class="contentField" >Card No.<sup>*</sup></td>
 <td class="contentField" >Family Head Name<sup>*</sup></td>
 </tr>
 <tr>
 <td ><asp:TextBox ID="txtAttendeeName" runat="server" MaxLength="100" Width="98%" onblur=" return chkSpecialChars('txtAttendeeName');"></asp:TextBox></td> 
 <td > <asp:DropDownList ID="ddlCardType" runat="server"></asp:DropDownList></td> 
 <td ><asp:TextBox ID="txtCardNo" runat="server" MaxLength="50" Width="98%" onblur=" return chkSpecialChars('txtCardNo');"></asp:TextBox></td> 
 <td ><asp:TextBox ID="txtFamilyHeadName" runat="server" MaxLength="100" Width="98%" onblur=" return chkSpecialChars('txtFamilyHeadName');"></asp:TextBox></td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentField" >Caste</td>
 <td class="contentField" >Relationship with main member</td>
 <td class="contentField" >Occupation</td>
 <td class="contentField" >Patient visit date<sup>*</sup></td>
 </tr>
 <tr>
 <td ><asp:DropDownList ID="ddlCaste" runat="server" CssClass="content"></asp:DropDownList></td> 
 <td ><asp:DropDownList ID="ddlRelationship" runat="server" CssClass="content"></asp:DropDownList></td> 
 <td ><asp:TextBox ID="txtOccupation" runat="server" MaxLength="50" Width="98%" onblur=" return chkSpecialChars('txtOccupation');"></asp:TextBox></td> 
 <td ><input id="txtVisitDate" runat="server" enableviewstate="true" maxlength="10" style="width: 121px" type="text" /> 
 <a id="anchor1x" onclick="calx.select(document.getElementById('<%=txtVisitDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img src="../images/calendar.jpg" id="IMG1" alt=""/></a> 
 </td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentField" >Address</td>
 <td class="contentField" >Smart Card No.</td>
 <td class="contentField" >Village</td>
 <td class="contentField" >Contact No.</td>
 </tr>
 <tr>
 <td ><asp:TextBox ID="txtAttendeeAddress" runat="server" MaxLength="200" Width="98%"></asp:TextBox></td> 
 <td ><asp:TextBox ID="txtSmartCardNo" runat="server" MaxLength="50" Width="98%" onblur=" return chkSpecialChars('txtSmartCardNo');"></asp:TextBox></td> 
 <td ><asp:DropDownList ID="ddlVillage" runat="server" Width="98%" CssClass="content"></asp:DropDownList></td> 
 <td><asp:TextBox ID="txtContact" runat="server" MaxLength="15" Width="98%" onblur=" return chkSpecialChars('txtContact');"></asp:TextBox></td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentField" >Date Of Birth<sup>*</sup></td>
 <td class="contentField" >Sex</td>
 <td class="contentField" >Taluk</td>
 <td class="contentField" >District</td>
 </tr>
 <tr>
 <td ><input id="txtDOB" runat="server" enableviewstate="true" maxlength="10" style="width: 121px" type="text" /> 
 <a id="anchor2x" onclick="calx.select(document.getElementById('<%=txtDOB.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img src="../images/calendar.jpg" id="IMG2" alt=""/></a> 
 </td>
 <td><asp:RadioButtonList ID="rbSex" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem Selected="True">Male</asp:ListItem>
 <asp:ListItem>Female</asp:ListItem> 
 </asp:RadioButtonList>
 </td>
 <td><asp:DropDownList ID="ddlTaluk" runat="server" CssClass="content"></asp:DropDownList></td>
 <td><asp:DropDownList ID="ddlDistrict" runat="server" CssClass="content"></asp:DropDownList></td>
 </tr> 
 <tr>
 <td colspan="4" class="gridheader">Medical Details</td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentField">Chief Complaint<sup>*</sup></td>
 <td class="contentField">Tests/Investigations</td>
 <td class="contentField">Signs and Symptoms<sup>*</sup></td>
 <td class="contentField">Patient Type</td>
 </tr>
 <tr style="vertical-align:top">
 <td><asp:TextBox ID="txtChiefComplaint" runat="server" Width="98%"></asp:TextBox>
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="AutoCompleteBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCC" ServicePath="~/CGHS/GetChiefComplaints.asmx" TargetControlID="txtChiefComplaint" OnClientItemSelected ="ChiefComplaintSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtChiefComplaint" WatermarkText="Enter Cheif Complaint" WatermarkCssClass="watermarked" />
 <input id="hidChiefComplaint" type="hidden" runat="server" />
 </td>
 <td>
 <asp:UpdatePanel id="UpdatePane3" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:TextBox ID="txtTestsAndInvestigations" runat="server" Width="78%"></asp:TextBox> <asp:Button ID="btnAddTests" runat="server" Text="Add" OnClick="btnAddTests_OnClick" OnClientClick="return ValidateTestsAndInvestigations();" CssClass="formbutton" Width="17%"/><br />
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetTI" ServicePath="~/CGHS/GetTestsInvestigations.asmx" TargetControlID="txtTestsAndInvestigations" OnClientItemSelected ="TestsInvestigationsSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txtTestsAndInvestigations" WatermarkText="Enter Tests/Investigations" WatermarkCssClass="watermarked" /> 
 <input id="hidTestsAndInvestigations" type="hidden" runat="server" />
 <asp:GridView ID="gdTestsAndInvestigations" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="False" HorizontalAlign="Left" 
 CaptionAlign="Left" DataKeyNames="TEST_ID" OnRowDataBound="gdTestsAndInvestigations_OnRowDataBound" OnRowDeleting="gdTestsAndInvestigations_OnRowDeleting">
 <Columns>
 <asp:TemplateField>
 <ItemTemplate>
 <asp:HiddenField id="hidTestId" runat="server" value='<%# Eval("TEST_ID") %>'/>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:BoundField DataField="TEST_NAME" HeaderText="TEST NAME" /> 
 <asp:TemplateField HeaderText="Delete"> 
 <ItemTemplate>
 <asp:LinkButton ID="LinkButton1" CommandArgument='<%# Eval("TEST_ID") %>' CommandName="Delete" runat="server">Delete</asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField> 
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="gdTestsAndInvestigations" /> 
 <asp:AsyncPostBackTrigger ControlID="btnAddTests" />
 </Triggers>
 </asp:UpdatePanel>
 </td>
 <td><asp:TextBox ID="txtSignsAndSymptoms" runat="server" Width="98%"></asp:TextBox>
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender3" BehaviorID="AutoCompleteBehavior3" runat="server" MinimumPrefixLength="3" ServiceMethod="GetSS" ServicePath="~/CGHS/GetSignsSymptoms.asmx" TargetControlID="txtSignsAndSymptoms" OnClientItemSelected="SignSymptomsSelected"></ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtSignsAndSymptoms" WatermarkText="Enter Sign And Symptom" WatermarkCssClass="watermarked" /> 
 <input id="hidSignsAndSymptoms" runat="server" type="hidden" />
 </td>
 <td><asp:RadioButtonList ID="rbPT" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>InPatient</asp:ListItem>
 <asp:ListItem>OutPatient</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 </tr> 
 <tr class="contentBack"> 
 <td class="contentField" colspan="3">Drugs Prescribed</td> 
 <td class="contentField" >Provisional Diagnosis<sup>*</sup></td> 
 </tr> 
 <tr style="vertical-align:top">
 <td colspan="3" style="height: 66px">
 <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <table style="width:100%" class="content">
 <tr class="contentBack">
 <td class="contentField" style="width:20%">Brand Name</td>
 <td class="contentField" style="width:20%">Generic Name</td>
 <td class="contentField" style="width:20%">Class</td>
 <td class="contentField" style="width:5%">Strength</td>
 <td class="contentField" style="width:5%">Quantity</td>
 <td class="contentField" style="width:10%"></td>
 </tr>
 <tr>
 <td><asp:DropDownList ID="ddlBrandName" CssClass="content" runat="server" OnSelectedIndexChanged="ddlBrandName_OnSelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
 </td>
  <td><asp:DropDownList ID="ddlGenericName" runat="server" OnSelectedIndexChanged="ddlGenericName_OnSelectedIndexChanged" AutoPostBack="true" CssClass="content" Enabled="false"></asp:DropDownList>
 </td>
 <td><asp:DropDownList ID="ddlClass" CssClass="content" runat="server" Enabled="false"></asp:DropDownList>
 </td>
 <td><asp:TextBox ID="txtStrenght" runat="server" MaxLength="50" onblur=" return chkSpecialChars('txtStrenght');"></asp:TextBox></td>
 <td><asp:TextBox ID="txtQty" runat="server" MaxLength="2" onblur=" return chkSpecialChars('txtQty');"></asp:TextBox></td>
 <td><asp:Button ID="btnAddDP" runat="server" Text="Add" CssClass="formbutton" OnClientClick="return ValidateDrug();" OnClick="btnAddDP_OnClick"/></td>
 </tr> 
 </table> 
 <asp:GridView CssClass="content" ID="gdDrugPrescribed" runat="server" Width="100%" 
 AutoGenerateColumns="False" AllowSorting="False" HorizontalAlign="Left" CaptionAlign="Left" 
 DataKeyNames="DRUG_LIST_ID" OnRowDataBound="gdDrugPrescribed_OnRowDataBound" OnRowDeleting="gdDrugPrescribed_OnRowDeleting">
 <Columns>
 <asp:TemplateField>
 <ItemTemplate>
 <asp:HiddenField ID="hidDrugId" runat="server" Value='<%# Eval("DRUG_LIST_ID") %>'/>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:BoundField DataField="BRAND_NAME" HeaderText="Brand Name" />
 <asp:BoundField DataField="GENERIC_NAME" HeaderText="Generic Name" />
 <asp:BoundField DataField="CLASS" HeaderText="Class" />
 <asp:BoundField DataField="STRENGTH" HeaderText="Strenght" />
 <asp:BoundField DataField="QTY" HeaderText="Qty" />
 <asp:TemplateField HeaderText="Delete"> 
 <ItemTemplate>
 <asp:LinkButton ID="LinkButton2" 
 CommandArgument='<%# Eval("DRUG_LIST_ID") %>' CommandName="Delete" runat="server">Delete</asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="gdDrugPrescribed" /> 
 <asp:AsyncPostBackTrigger ControlID="btnAddDP" />
 </Triggers>
 </asp:UpdatePanel> 
 </td>
 <td><asp:UpdatePanel id="UpdatePane4" runat="server" UpdateMode="Conditional">
 <contenttemplate>
 <asp:TextBox ID="txtProvisionalDiagnosis" runat="server" Width="78%"></asp:TextBox>&nbsp<asp:Button ID="btnAddPD" runat="server" Text="Add" Width="17%" CssClass="formbutton" OnClientClick="return ValidateProvisionalDiagnosis();" OnClick="btnAddPD_OnClick"/><br /> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender4" BehaviorID="AutoCompleteBehavior4" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="txtProvisionalDiagnosis" OnClientItemSelected ="ICDSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txtProvisionalDiagnosis" WatermarkText="Enter ICD Code" WatermarkCssClass="watermarked" /> 
 <input id="hidProvisionalDiagnosis" type="hidden" runat="server" />
 <asp:GridView ID="gdProvisionalDiagnosis" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="False" HorizontalAlign="Left" 
 CaptionAlign="Left" DataKeyNames="ICD_CODE" OnRowDataBound="gdProvisionalDiagnosis_OnRowDataBound" OnRowDeleting="gdProvisionalDiagnosis_OnRowDeleting">
 <Columns>
 <asp:BoundField DataField="ICD_CODE" HeaderText="ICD CODE"/>
 <asp:TemplateField HeaderText="Delete"> 
 <ItemTemplate>
 <asp:LinkButton ID="LinkButton3" CommandArgument='<%# Eval("ICD_CODE") %>' CommandName="Delete" runat="server">Delete</asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField> 
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </contenttemplate>
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="gdProvisionalDiagnosis" /> 
 <asp:AsyncPostBackTrigger ControlID="btnAddPD" />
 </Triggers>
 </asp:UpdatePanel>
 </td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentField" >Name of Op. Procedure</td>
 <td class="contentField" >Final Diagnosis</td>
 <td class="contentField" ></td>
 <td class="contentField" ></td> 
 </tr>
 <tr>
 <td><asp:DropDownList ID="ddlOpProcedure" runat="server" CssClass="content" ></asp:DropDownList></td>
 <td><asp:TextBox ID="txtFinalDiagnosis" runat="server" Width="98%"></asp:TextBox>
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender5" BehaviorID="AutoCompleteBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="txtFinalDiagnosis" OnClientItemSelected ="FinalICDSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txtFinalDiagnosis" WatermarkText="Enter ICD Code" WatermarkCssClass="watermarked" />
 <input id="hidFinalDiagnosis" type="hidden" runat="server" />
 </td>
 <td>
 <%--<asp:TextBox ID="txtScreeningDoctor" runat="server"></asp:TextBox>--%>
 <asp:DropDownList ID="ddlScreeningDoctor" runat="server" CssClass="content" Visible="false"></asp:DropDownList></td>

 </tr>
 <tr class="gridheader">
 <td colspan="4" style="height: 29px">Hospital Refferal</td>
 </tr>
 <tr>
 <td colspan="4">
 <asp:UpdatePanel ID="UpdatePanel7" runat="server" UpdateMode="conditional">
 <ContentTemplate>
 <table width="100%" class="content">
 <tr class="contentBack" style="width:25%"> 
 <td class="contentField" style="width:25%">Reffered Hospital Name</td>
 <td class="contentField" style="width:25%">Reporting Date & Time</td>
 <td class="contentField" style="width:25%">Address</td>
 <td class="contentField" style="width:25%">Speciality/Department</td> 
 </tr>
 <tr>
  <td><asp:DropDownList ID="ddlRefHospName" runat="server" CssClass="content" AutoPostBack="true" OnSelectedIndexChanged="ddlRefHospName_OnSelectedIndexChanged"></asp:DropDownList> 
 <input id="hidRefHospCode" type="hidden" runat="server" />
 </td>
 <td ><input id="txtReportingDate" runat="server" enableviewstate="true" maxlength="10" style="width: 121px" type="text" /> <a id="anchor3x" onclick="calx.select(document.getElementById('<%=txtReportingDate.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;"><img src="../images/calendar.jpg" id="IMG3" alt=""/></a>
 <div id="Div2" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" onmouseup="CP_stop(event);"></div><asp:DropDownList id="ddlhour" runat="server" CssClass="content" >
 <asp:ListItem>1</asp:ListItem>
 <asp:ListItem>2</asp:ListItem>
 <asp:ListItem>3</asp:ListItem>
 <asp:ListItem>4</asp:ListItem>
 <asp:ListItem>5</asp:ListItem>
 <asp:ListItem>6</asp:ListItem>
 <asp:ListItem>7</asp:ListItem>
 <asp:ListItem>8</asp:ListItem>
 <asp:ListItem>9</asp:ListItem>
 <asp:ListItem>10</asp:ListItem>
 <asp:ListItem>11</asp:ListItem>
 <asp:ListItem>12</asp:ListItem>
 </asp:DropDownList><asp:TextBox ID="TxtMin" MaxLength="2" Text="0" runat="server" CssClass="content" Width="50px" ></asp:TextBox><asp:DropDownList id="ddlampm" runat="server" CssClass="content">
 <asp:ListItem>AM</asp:ListItem>
 <asp:ListItem>PM</asp:ListItem>
 </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NUD1" runat="server" Step="1" TargetControlID="TxtMin" Minimum="0" Maximum="59" Width="39" Tag="1" /> 
 </td>
 <td><asp:TextBox ID="txtRefHospAddress" runat="server" Width="98%" MaxLength="200"></asp:TextBox></td>
 <td><asp:DropDownList ID="ddlSpeciality" runat="server" CssClass="content" ></asp:DropDownList></td>
 </tr>
 </table>
 </ContentTemplate> 
 <Triggers> 
 <asp:AsyncPostBackTrigger ControlID="ddlRefHospName" />
 </Triggers>
 </asp:UpdatePanel>
 </td>
 </tr>
 <tr class="contentBack"> 
 <td class="contentField" >Contact</td>
 <td class="contentField" >Name Of Specialist</td>
 <td class="contentField" ></td>
 <td class="contentField" ></td> 
 </tr>
 <tr>
 <td><asp:TextBox ID="txtRefHospContact" runat="server" Width="98%" MaxLength="15" onblur=" return chkSpecialChars('txtRefHospContact');"></asp:TextBox></td>
 <td><asp:TextBox ID="txtSpecialist" runat="server"></asp:TextBox>
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender6" BehaviorID="AutoCompleteBehavior6" runat="server" MinimumPrefixLength="3" ServiceMethod="GetSpecialist" ServicePath="~/CGHS/GetSpecialistAuto.asmx" TargetControlID="txtSpecialist" OnClientItemSelected ="SpecialistSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtSpecialist" WatermarkText="Enter Specialist" WatermarkCssClass="watermarked" />
 <input id="hidSpecialist" type="hidden" runat="server" /></td>
 </tr>
 </table>
 <asp:Label ID="Lblmsg" CssClass="bluecontentbold" runat="server"></asp:Label>
 </ContentTemplate>
 </asp:UpdatePanel>
</td>
</tr>
</table>
<asp:Button ID="BtnSave" runat="server" Text="Save" CssClass="formbutton" Width="110px" OnClientClick="return FormFieldValidate();" OnClick="BtnSave_OnClick"/> 
<asp:Button ID="BtnPrint" runat="server" Text="Print" CssClass="formbutton" Width="110px" Visible="false" OnClick="BtnPrint_OnClick"/> 
 </form>
</body>
</html>
