<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HealthCampScheduleNew.aspx.cs" Inherits="CGHS_HealthCampScheduleNew" EnableViewState="true" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title>HealthCamp New Schedule</title>
<link rel="stylesheet" href="../stylesync.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" /> 
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>

 <script type="text/javascript" language="javascript">
 document.write(getCalendarStyles());
 </script>

<script type="text/javascript" language="javascript" id="jscal1x">
 var cal1x = new CalendarPopup("testdiv1"); 
 </script>
 
<script type="text/javascript" language="javascript">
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
 
<script type="text/javascript" language="javascript">
 function date1()
{

if(document.getElementById('<%=txtToDate.ClientID%>').value.length>9)
{ 
var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
var date2=document.getElementById('<%=txtToDate.ClientID%>').value;
 
if(compareDate(date1,date2)==false)
{
document.getElementById('<%=txtToDate.ClientID%>').value="";
document.getElementById('<%=txtToDate.ClientID%>').focus();
document.getElementById('<%=lblDuration.ClientID%>').value="";
return false;
}
else
{

DateDiff(date1,date2);
return maxdate(36600); 
}
}
}

function maxdate(maxval)
{
if(document.getElementById('<%=txtToDate.ClientID%>').value.length>9)
{ 
 var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
 var date2=document.getElementById('<%=txtToDate.ClientID%>').value;
 var array1=date1.split("/");
 var array2=date2.split("/");
 var month1=array1[1];
 var day1=array1[0];
 var year1=array1[2];
 var month2=array2[1];
 var day2=array2[0];
 var year2=array2[2];
 var from =new Date(parseInt(year1,10),parseInt(month1,10),parseInt(day1,10));
 var to =new Date(parseInt(year2,10),parseInt(month2,10),parseInt(day2,10));
 var difference = to.getTime() - from.getTime();
 var daysDifference = Math.floor(difference/1000/60/60/24);
 difference -= daysDifference*1000*60*60*24;
 if(daysDifference >= parseInt(maxval,10))
 {
 alert("Difference between From Date and To Date should be less than "+maxval+" Days ");
 document.getElementById('<%=txtToDate.ClientID%>').value="";
 return false;
 }
}
} 
 </script>
 
 <script type="text/javascript" language="javascript">

function SetContextKey2(flag)
{ 
 var a=document.getElementById('<%=hdnFieldDoc.ClientID %>').value;
 if($find('AutoCompleteBehavior3'))
 {
 $find('AutoCompleteBehavior3').set_contextKey(a); 
 
 }
 if(flag=='onchange')
 {
 document.getElementById('<%=TxtDocName.ClientID %>').value="";
 }
 }
var isvalid=false;
function ValidatePackageAval2()
{
 if(document.getElementById('<%=TxtDocName.ClientID %>').value.length<1)
 {
 isvalid=false;
 }
}
function PackageSelected2(source, eventArgs ) 
{
 var rates=eventArgs.get_value();
 var arr =rates.split(',');
 if(arr.length>=1)
 {
 document.getElementById('<%=HidDocCode.ClientID %>').value=arr[1]; 
 document.getElementById('<%=txtContactNo.ClientID%>').value=arr[2];
 if(arr[0].length>3)
 {
 isvalid=true;
 }
 else
 {
 document.getElementById('<%=TxtDocName.ClientID %>').value="";
 }
 }
}

function ValidatePackagename2()
{
if(document.getElementById('<%=TxtDocName.ClientID %>').value.length>0)
{
if(!isvalid)
{
alert('Please Enter valid Doctor Name');
document.getElementById('<%=TxtDocName.ClientID %>').value="";
document.getElementById('<%=HidDocCode.ClientID %>').value="";
return false;
}
if(document.getElementById('<%=HidDocCode.ClientID%>').value.length<3)
{
alert('Invalid Doctor Name');
document.getElementById('<%=TxtDocName.ClientID %>').value="";
return false;
}
}
}
</script>
 
 
<script type="text/javascript" language="javascript">

function SetContextKey(flag)
{ 
 var a=document.getElementById('<%=hdnSPec.ClientID %>').value;

 if($find('AutoCompleteBehavior1'))
 {
 $find('AutoCompleteBehavior1').set_contextKey(a); 
 }
 if(flag=='onchange')
 {
 document.getElementById('<%=txtHCPackage.ClientID %>').value="";
 }
 }
var isvalid=false;
function ValidatePackageAval()
{
 if(document.getElementById('<%=txtHCPackage.ClientID %>').value.length<1)
 {
 isvalid=false;
 }
}
function PackageSelected(source, eventArgs ) 
{
 var rates=eventArgs.get_value();
 var arr =rates.split(',');
 if(arr.length>=1)
 {
 document.getElementById('<%=hdnpkg.ClientID %>').value=arr[1];
 if(arr[0].length>3)
 {
 isvalid=true;
 }
 else
 {
 document.getElementById('<%=txtHCPackage.ClientID %>').value="";
 }
 }
}

function ValidatePackagename()
{
if(document.getElementById('<%=txtHCPackage.ClientID %>').value.length>0)
{
if(!isvalid)
{
alert('Please Enter valid Package Name');
document.getElementById('<%=txtHCPackage.ClientID %>').value="";
document.getElementById('<%=hdnpkg.ClientID %>').value="";
return false;
}
if(document.getElementById('<%=txtHCPackage.ClientID%>').value.length<3)
{
alert('Invalid Package Name');
document.getElementById('<%=txtHCPackage.ClientID %>').value="";
return false;
}
}
}
</script>

<script type="text/javascript" language="javascript">

function SetContextKey1(flag)
{ 
 var a=document.getElementById('<%=hospcodetxt.ClientID %>').value;

 if($find('AutoCompleteBehavior2'))
 {
 $find('AutoCompleteBehavior2').set_contextKey(a); 
 }
 if(flag=='onchange')
 {
 document.getElementById('<%=TxtHospital.ClientID %>').value="";
 }
 }
var isvalid=false;
function ValidatePackageAval1()
{
 if(document.getElementById('<%=TxtHospital.ClientID %>').value.length<1)
 {
 isvalid=false;
 }
}
function PackageSelected1(source, eventArgs ) 
{
 var rates=eventArgs.get_value();
 
 if(rates.length>=1)
 {
 document.getElementById('<%=HidHospcode.ClientID %>').value=rates; 
 if(rates.length>3)
 {
 isvalid=true;
 }
 else
 {
 document.getElementById('<%=TxtHospital.ClientID %>').value="";
 }
 }
}

function ValidatePackagename1()
{
if(document.getElementById('<%=TxtHospital.ClientID %>').value.length>0)
{
if(!isvalid)
{
alert('Please Enter valid Hospital Name');
document.getElementById('<%=TxtHospital.ClientID %>').value="";
document.getElementById('<%=HidHospcode.ClientID %>').value="";
return false;
}
if(document.getElementById('<%=TxtHospital.ClientID%>').value.length<3)
{
alert('Invalid Hospital Name');
document.getElementById('<%=TxtHospital.ClientID %>').value="";
return false;
}
}
}
</script>

<script type="text/javascript" language="javascript">
function FormFieldValidate()
{
 if(document.getElementById('<%=DdlPolicy.ClientID%>').value=="0")
 {
 alert('Please Select HealthCamp Scheme');
 return false;
 }
 if(document.getElementById('<%=ddlHealthCampType.ClientID %>').value=="0")
 {
 alert('Please Select HealthCamp Type/Purpose');
 return false;
 }

    if (document.getElementById('<%=txtDM_MALE_SCREENED.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txtDM_MALE_SCREENED.ClientID%>").value, "Diabetes mellitus Male (SCREENED)")) {
            return false;
        }
    }
    if (document.getElementById('<%=txtDM_FEMALE_SCREENED.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txtDM_FEMALE_SCREENED.ClientID%>").value, "Diabetes mellitus Female (SCREENED)")) {
            return false;
        }
    }

    if (document.getElementById('<%=txtDM_MALE_POSITIVE.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txtDM_MALE_POSITIVE.ClientID%>").value, "Diabetes mellitus Male (POSITIVE)")) {
            return false;
        }
    }
    if (document.getElementById('<%=txtDM_FEMALE_POSITIVE.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txtDM_FEMALE_POSITIVE.ClientID%>").value, "Diabetes mellitus Female (POSITIVE)")) {
            return false;
        }
    }

    if (document.getElementById('<%=txtHT_MALE_SCREENED.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txtHT_MALE_SCREENED.ClientID%>").value, "Hypertension Male (SCREENED)")) {
            return false;
        }
    }
    if (document.getElementById('<%=txtHT_FEMALE_SCREENED.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txtHT_FEMALE_SCREENED.ClientID%>").value, "Hypertension Female (SCREENED)")) {
            return false;
        }
    }

    if (document.getElementById('<%=txtHT_MALE_POSITIVE.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txtHT_MALE_POSITIVE.ClientID%>").value, "Hypertension Male (POSITIVE)")) {
            return false;
        }
    }
    if (document.getElementById('<%=txtHT_FEMALE_POSITIVE.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txtHT_FEMALE_POSITIVE.ClientID%>").value, "Hypertension Female (POSITIVE)")) {
            return false;
        }
    }

 // Karthick NCD Update 14/02/2015
if (parseInt(document.getElementById('txtDM_MALE_POSITIVE').value) > parseInt(document.getElementById('txtDM_MALE_SCREENED').value)) {
    alert('DM Male Positive count shoule be less than or equal to Screened count');
    return false;
}

if (parseInt(document.getElementById('txtDM_FEMALE_POSITIVE').value) > parseInt(document.getElementById('txtDM_FEMALE_SCREENED').value)) {
    alert('DM Female Positive count shoule be less than or equal to Screened count');
    return false;
}


if (parseInt(document.getElementById('txtHT_MALE_POSITIVE').value) > parseInt(document.getElementById('txtHT_MALE_SCREENED').value)) {
    alert('HT Male Positive count shoule be less than or equal to Screened count');
    return false;
}

if (parseInt(document.getElementById('txtHT_FEMALE_POSITIVE').value) > parseInt(document.getElementById('txtHT_FEMALE_SCREENED').value)) {
    alert('HT Female Positive count shoule be less than or equal to Screened count');
    return false;
}

 if(document.getElementById('<%=ddlHospitalZone.ClientID%>').value=="0")
 {
 alert('Please Select Zone');
 return false;
 }
 if(document.getElementById('<%=TxtHospital.ClientID %>').value.length<1 || document.getElementById('<%=TxtHospital.ClientID %>').value=="Enter Hospital Name")
 {
 alert('Please Select Hospital');
 return false; 
 }
    if (document.getElementById('<%=TxtHospital.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtHospital.ClientID%>").value, "Hospital")) {
            return false;
        }
    }

    if (document.getElementById('<%=TxtDistrict.ClientID %>').value == "Enter HealthCamp District" || document.getElementById('<%=TxtDistrict.ClientID %>').value.length < 3)
 {
 alert('Please Select HealthCamp District');
 return false;
 }
    if (document.getElementById('<%=TxtDistrict.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtDistrict.ClientID%>").value, "HealthCamp District")) {
            return false;
        }
    }

    if (document.getElementById('<%=TxtCityTB.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtCityTB.ClientID%>").value, "HealthCamp Taluk")) {
            return false;
        }
    }
    if (document.getElementById('<%=TxtVillage.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtVillage.ClientID%>").value, "HealthCamp Village")) {
            return false;
        }
    }

// if(document.getElementById('<%=TxtCityTB.ClientID %>').value=="Enter HealthCamp Taluk")
// {
// alert('Please Select HealthCamp Taluk');
// return false;
// }
// if(document.getElementById('<%=TxtVillage.ClientID %>').value=="Enter HealthCamp Village")
// {
// alert('Please Select HealthCamp Village');
// return false;
// }
 if(document.getElementById('<%=txtHCAddress.ClientID %>').value.length<3)
 {
 alert('Please Enter HealthCamp Address');
 return false;
 }
    if (document.getElementById('<%=txtHCAddress.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtHCAddress.ClientID%>").value, "HealthCamp Address")) {
            return false;
        }
    }

    if (document.getElementById('<%=TxtDocName.ClientID %>').value == "Enter Camp Doctor" || document.getElementById('<%=TxtDocName.ClientID %>').value.length < 3)
 {
 alert('Please Select HealthCamp Doctor');
 return false;
 }
    if (document.getElementById('<%=TxtDocName.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocName.ClientID%>").value, "HealthCamp Doctor")) {
            return false;
        }
    }

var dtxt=document.getElementById('<%=txtFromDate.ClientID %>').value;
 if(dtxt.length<10)
 {
 alert('Please Enter HealthCamp From Date');
 document.getElementById('<%=txtFromDate.ClientID %>').value="";
 document.getElementById('<%=txtFromDate.ClientID %>').focus();
 return false;
 } 

 
 var dtxt=document.getElementById('<%=txtToDate .ClientID %>').value;
 if(dtxt.length<10)
 {
 alert('Please Enter HealthCamp To Date');
 document.getElementById('<%=txtToDate.ClientID %>').value="";
 document.getElementById('<%=txtToDate.ClientID %>').focus();
 return false;
 }
 
 var dtxt=document.getElementById('<%=txtContactNo.ClientID %>').value;
 if(dtxt.length<10)
 {
 alert('Please Enter HealthCamp Doctor Phone No');
  document.getElementById('<%=txtContactNo.ClientID %>').focus();
 return false;
 }
    if (document.getElementById('<%=txtContactNo.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txtContactNo.ClientID%>").value, "HealthCamp Doctor Phone No")) {
            return false;
        }
    }

 if(document.getElementById('hdnSpeciality').value=="0")
 {
 alert('Atleast one Specialities Required for HealthCamp');
 return false;
 }
     if(document.getElementById('<%=ddlStatus.ClientID %>').value=="0")
     {
     alert('Please Select Status');
     return false;
     }
     
    var spRemarks = new Array("<%=txtScheduleUploadPlan1Remarks.ClientID%>", "<%=txtScheduleUploadPlan2Remarks.ClientID%>", "<%=txtRemarks.ClientID%>");
    var spRemarksText = new Array("Upload Remarks1", "Upload Remarks2", "Payer Remarks");
    for (var i = 0; i < 3; i++) {
        if (document.getElementById(spRemarks[i])) {
            if (document.getElementById(spRemarks[i]) && document.getElementById(spRemarks[i]).value.length > 0) {
                if (!chkSpecialCharsByCntrl(document.getElementById(spRemarks[i]).value, spRemarksText[i])) {
                    return false;
                }
            }
        }
    }

     if(document.getElementById('<%=hdnMandatory.ClientID %>').value=="0")
     { 
        var control=new Array("<%=filScheduleUploadPlan1.ClientID%>","<%=filScheduleUploadPlan2.ClientID%>");
	     if(document.getElementById(control[0]).value.length<3 && document.getElementById(control[1]).value.length<3)
          {
             if(document.getElementById('<%=txtRemarks.ClientID %>').value.length<1)
             {
                 alert('Please Enter Atleast Packages/Upload Files/Payer Remarks');
                 return false;
             }
         }
     }
    var control=new Array("<%=filScheduleUploadPlan1.ClientID%>","<%=filScheduleUploadPlan2.ClientID%>");
	 if(document.getElementById(control[0]).value.length>3 && document.getElementById(control[1]).value.length>3)
      {
			if(document.getElementById(control[0]).value == document.getElementById(control[1]).value)
			{
		       alert("Files with the same name can't be upload");
		       return false;
			}
			else    
	        {
	          return true;
	        }
	  }	 
 var regexpr=/(.JPG|.JPEG|.PDF|.DOC|.jpeg|.jpg|.pdf|.doc|.xls|.XLS)$/;
 var control=new Array("<%=filScheduleUploadPlan1.ClientID%>","<%=filScheduleUploadPlan2.ClientID%>");
 var flag=true; 
   for(i=0;i<2;i++)
   { 
     if(document.getElementById(control[i]))
      {
        if(document.getElementById(control[i]).value.length>3)
         {
          if (document.getElementById(control[i]).value.search(regexpr)==-1) 
           {
             flag=false;
             break;
           }
         }
      } 
    } 
     if(!flag)
     {
         alert("Only PDF,DOC,XLS and JPG  File Format is Allowed");
         return false;
     }

    document.getElementById("<%=btnSubmit.ClientID%>").style.visibility='hidden';
   setTimeout("document.getElementById('<%=btnSubmit.ClientID%>').style.visibility='visible'",10000) 
 }
</script>

<script type="text/javascript" language="javascript">
 function DisableDates()
 {
 var now=new Date();
 var toDate=now.format("dd/MM/yyyy");
 var fromDate = document.getElementById('<%=txtFromDate.ClientID %>').value; 

 var array1=fromDate.split("/");
 var array2=toDate.split("/");
 
 var month1=array1[1];
 var day1=array1[0];
 var year1=array1[2];
 var month2=array2[1];
 var day2=array2[0];
 var year2=array2[2];
 var flag=false;

 if(parseInt(year1,10)<parseInt(year2,10))
 {
 return false;
 }
else if(parseInt(year1,10)==parseInt(year2,10))
 {
    if(parseInt(month1,10)<parseInt(month2,10))
    {
        return true;
    }
    else if(parseInt(month1,10)==parseInt(month2,10))
    {
        if(parseInt(day1,10)<=parseInt(day2,10))
        {
            return true;
        }
        else
        {
            flag=true;
        }
    }
    else
    {
          flag=true;
    }
}

if(!flag)
{
 alert("Camp Date Should be greater than Today"); 
 document.getElementById('<%=txtFromDate.ClientID %>').value="";
 return false;
}
}
 </script>
<script type="text/javascript" language="javascript">
function DateDiff(date1,date2)
{

 var DMY =date1.split('/'); //splits the date string by '/' and stores in a array.
 var DMY1 =date2.split('/');
 
 var day= DMY[0];
 var month=DMY[1];
 var year=DMY[2];

 var day1= DMY1[0];
 var month1=DMY1[1];
 var year1=DMY1[2];
 
 var dateTemp1=new Date(parseInt(year), (parseInt(month)),day); 
 var dateTemp2=new Date(parseInt(year1), (parseInt(month1)),day1); 
 var Days= Math.ceil(((dateTemp2.getTime()-dateTemp1.getTime())/(1000*60*60*24))); 
    if(month=="04" || month=="06" || month=="09" || month=="11")
    {
    if(day=="30")
    {
      var totaldays=(Days+1) -1;
      }
      else
      {
      var totaldays=(Days+1);
      }
    }
    else if(month=="02" && day=="29")
    {  
      var totaldays=(Days+1)-2;
    }
    else if(month=="02" && day=="28")
    {  
      var totaldays=(Days+1)-2;
    }
    else 
    {
     var totaldays=Days+1;
    }
 var lbl=document.getElementById('<%=lblDuration.ClientID %>');
 var txt=document.getElementById('<%=txtFromDate.ClientID %>').value;
 var txt1=document.getElementById('<%=txtToDate.ClientID %>').value;
  var hdnDuration=document.getElementById('<%=hdnDays.ClientID %>');
   if(txt1.length>0)
   {
   hdnDuration.value=totaldays;
   lbl.innerHTML =hdnDuration.value;
   }
 } 
 
  function ValidatePkgSearch()
{
    var HCPackage=document.getElementById("<%=txtHCPackage.ClientID%>");
    if(HCPackage.value=="Enter HealthCamp Package Name")
    {
    alert("Please Enter Atleast 3 Characters to Start Search");
    //txtSearch.focus();
    return false;
    }
}
 
</script>

<script type="text/javascript" language="javascript">
 function SetMasterContextKey()
 { 
 a=document.getElementById('<%=hospcodetxt.ClientID %>').value; 
 if($find('ACBVillage'))
 {
 $find('ACBVillage').set_contextKey(a); 
 }
 if($find('ACBTaluk'))
 {
 $find('ACBTaluk').set_contextKey(a); 
 }
 if($find('ACBDistrict'))
 {
 $find('ACBDistrict').set_contextKey(a); 
 }  
 }
function VillageAutoSelected(source, eventArgs ) 
 {
 var txtid=source.get_element().id;
 var villagename=eventArgs.get_value();
 if(villagename.length>3)
 { 
 document.getElementById(txtid).value=villagename; 
 }
 else
 { 
 document.getElementById(txtid).value=villagename;
 }
}

function TalukAutoSelected(source, eventArgs ) 
 {
 var txtid=source.get_element().id;
 var talukname=eventArgs.get_value();
 if(talukname.length>3)
 { 
 document.getElementById(txtid).value=talukname; 
 }
 else
 { 
 document.getElementById(txtid).value=talukname;
 }
}

function DistrictAutoSelected(source, eventArgs ) 
 {
 var txtid=source.get_element().id;
 var districtname=eventArgs.get_value();
 if(districtname.length>3)
 { 
 document.getElementById(txtid).value=districtname; 
 }
 else
 { 
 document.getElementById(txtid).value=districtname;
 }
}

function ConsultantSelected(source, eventArgs ) 
 {
 var txtid=source.get_element().id;
 var districtname=eventArgs.get_value();
 if(districtname.length>3)
 { 
 document.getElementById(txtid).value=districtname; 
 }
 else
 { 
 document.getElementById(txtid).value=districtname;
 }
}

function allownumbers(e) {
    var a = e.charCode;
    if (a == 0) { return; }
    return ((a >= 48 && a <= 57));
}

</script>

    <style type="text/css">
        .style1
        {
            width: 158px;
        }
    </style>

</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server" autocomplete="off">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
<input type="hidden" id="hospcodetxt" runat="server" />
<div style="width:100%;text-align:center" class="gridheader"> Health Camp New Schedule </div>
<asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<table style="width:100%">
<tr class="headerContent">
<td colspan="4"> Health Camp Information </td>
</tr>
<tr class="headerContent2">
 <td style="width: 25%" >Health Camp Scheme<sup>*</sup></td>
 <td style="width: 25%">Health Camp Type/Purpose<sup>*</sup> </td>
 <td style="width: 25%" >Hospital Zone<sup>*</sup></td>
 <td style="width: 25%" >Hospital<sup>*</sup> </td>
 </tr>
<tr>
 <td ><asp:DropDownList ID="DdlPolicy" runat="server" CssClass="content" Width="98%"></asp:DropDownList></td>
 <td><asp:DropDownList ID="ddlHealthCampType" runat="server" CssClass="content"></asp:DropDownList> </td>
 
 <td >
 <asp:DropDownList ID="ddlHospitalZone" runat="server" CssClass="content" Width="98%" ></asp:DropDownList>
 </td>
 <td ><asp:TextBox ID="TxtHospital" runat="server" OnTextChanged="TxtHospital_TextChanged" AutoPostBack="true" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="TxtHospital" WatermarkText="Enter Hospital Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior2" runat="server" MinimumPrefixLength="3" UseContextKey="true" ServiceMethod="GetAffiliatedHospital" ServicePath="../hConnect/HospAff.asmx" OnClientItemSelected ="PackageSelected1" TargetControlID="TxtHospital"> </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="HidHospcode" />
<input type="hidden" runat="server" id="hdnSPec" />
<input type="hidden" runat="server" id="hidTpacode" />
 </td>
 
 </tr>
<tr class="headerContent2">
 <td >Health Camp District<sup>*</sup></td>
 <td >Health Camp Taluk</td>
 <td >Health Camp Village</td>
 <td >Health Camp Address<sup>*</sup></td>
 
 </tr>
<tr>
<td ><%--<asp:DropDownList ID="ddlHCDistrict" runat="server" CssClass="content" Width="98%"></asp:DropDownList>--%> 
<asp:TextBox ID="TxtDistrict" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACEDistrict" BehaviorID="ACBDistrict" runat="server" UseContextKey="true" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx" TargetControlID="TxtDistrict" OnClientItemSelected ="DistrictAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict" runat="server" TargetControlID="TxtDistrict" WatermarkText="Enter HealthCamp District" WatermarkCssClass="watermarked" />
</td>
 <td ><%--<asp:DropDownList ID="ddlHCTaluk" runat="server" CssClass="content" Width="98%"/>--%>
 <asp:TextBox ID="TxtCityTB" runat="server" Width="98%" MaxLength="20"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACBTaluk" BehaviorID="ACBTaluk" UseContextKey="true" runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx" TargetControlID="TxtCityTB" OnClientItemSelected ="TalukAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk" runat="server" TargetControlID="TxtCityTB" WatermarkText="Enter HealthCamp Taluk" WatermarkCssClass="watermarked" /> 
 </td>
 <td ><%--<asp:DropDownList ID="ddlHCVillage" runat="server" CssClass="content" Width="98%"/>--%>
  <asp:TextBox ID="TxtVillage" runat="server" Width="98%" MaxLength="50"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="ACEVillage" BehaviorID="ACBVillage" runat="server" MinimumPrefixLength="3"  ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx" TargetControlID="TxtVillage" OnClientItemSelected ="VillageAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBEVillage" runat="server"  TargetControlID="TxtVillage" WatermarkText="Enter HealthCamp Village" WatermarkCssClass="watermarked" />  
 </td>
 <td ><asp:TextBox ID="txtHCAddress" runat="server" MaxLength="100" Width="98%" TextMode="MultiLine"></asp:TextBox></td>
</tr>
<%-- Karthick NCD Update 14/02/2015--%>
<tr  runat="server" visible="false"  class="headerContent2"> 

 <td >&nbsp;</td>
 <td >&nbsp;</td>
 <td >
     <asp:DropDownList ID="ddlhour" runat="server" CssClass="content" 
         Visible="false">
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
     </asp:DropDownList>
     <asp:DropDownList ID="ddlmin" runat="server" CssClass="content" Visible="false">
         <asp:ListItem>00</asp:ListItem>
         <asp:ListItem>15</asp:ListItem>
         <asp:ListItem>30</asp:ListItem>
         <asp:ListItem>45</asp:ListItem>
     </asp:DropDownList>
     <asp:DropDownList ID="ddlampm" runat="server" CssClass="content" 
         Visible="false">
         <asp:ListItem>AM</asp:ListItem>
         <asp:ListItem>PM</asp:ListItem>
     </asp:DropDownList>
    </td>
 
 <td >
     <asp:DropDownList ID="ddlhour1" runat="server" CssClass="content" 
         Visible="false">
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
     </asp:DropDownList>
     <asp:DropDownList ID="ddlmin1" runat="server" CssClass="content" 
         Visible="false">
         <asp:ListItem>00</asp:ListItem>
         <asp:ListItem>15</asp:ListItem>
         <asp:ListItem>30</asp:ListItem>
         <asp:ListItem>45</asp:ListItem>
     </asp:DropDownList>
     <asp:DropDownList ID="ddlampm1" runat="server" CssClass="content" 
         Visible="false">
         <asp:ListItem>AM</asp:ListItem>
         <asp:ListItem>PM</asp:ListItem>
     </asp:DropDownList>
    </td>

 </tr>
<tr class="headerContent2"> 

 <td >Health Camp From Date <sup>*</sup></td>
 <td >To Date<sup>*</sup></td>
<%-- Karthick NCD Update 14/02/2015--%>
 <td colspan="2" rowspan="4" > 
  <table class="headerContent">
                            <tr class="headerContent2">
                                <td>
                                </td>
                                <td colspan="2" align="center">
                                    Screened Numbers
                                </td>
                                <td colspan="2" align="center">
                                    Positive Numbers
                                </td>
                            </tr>
                            <tr class="headerContent2">
                                <td>
                                    Disease
                                </td>
                                <td>
                                    Male
                                </td>
                                <td>
                                    Female
                                </td>
                                <td>
                                    Male
                                </td>
                                <td class="style1">
                                    Female
                                </td>
                            </tr>
                            <tr>
                                <td class="headerContent" width="20%">
                                    Diabetes mellitus&nbsp;</td>
                                <td>
                                    <asp:TextBox ID="txtDM_MALE_SCREENED" runat="server" Width="98%" value="0" OnKeyPress="javascript:return allownumbers(event);" onpaste="javascript:return false;"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtDM_FEMALE_SCREENED" runat="server" Width="98%" value="0" OnKeyPress="javascript:return allownumbers(event);" onpaste="javascript:return false;"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtDM_MALE_POSITIVE" runat="server" Width="98%" value="0" OnKeyPress="javascript:return allownumbers(event);" onpaste="javascript:return false;"></asp:TextBox>
                                </td>
                                <td class="style1">
                                    <asp:TextBox ID="txtDM_FEMALE_POSITIVE" runat="server" Width="98%" value="0" OnKeyPress="javascript:return allownumbers(event);" onpaste="javascript:return false;"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="headerContent">
                                    Hypertension</td>
                                <td>
                                    <asp:TextBox ID="txtHT_MALE_SCREENED" runat="server" Width="98%" value="0" OnKeyPress="javascript:return allownumbers(event);" onpaste="javascript:return false;"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtHT_FEMALE_SCREENED" runat="server" Width="98%" value="0" OnKeyPress="javascript:return allownumbers(event);" onpaste="javascript:return false;"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtHT_MALE_POSITIVE" runat="server" Width="98%" value="0" OnKeyPress="javascript:return allownumbers(event);" onpaste="javascript:return false;"></asp:TextBox>
                                </td>
                                <td class="style1">
                                    <asp:TextBox ID="txtHT_FEMALE_POSITIVE" runat="server" Width="98%" value="0" OnKeyPress="javascript:return allownumbers(event);" onpaste="javascript:return false;"></asp:TextBox>
                                </td>
                            </tr>
                            
                        </table></td>

 </tr>
<tr>
 <td>
 <input id="txtFromDate" runat="server" style="width: 140px" type="text" enableviewstate="true" maxlength="10"/>
 <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"  onmouseout='date1()'/>
 </td>
 <td >
<input id="txtToDate" runat="server" style="width: 140px" type="text" enableviewstate="false" maxlength="10" />
 <a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a> 
(<asp:Label ID="lblDuration" runat="server"></asp:Label> Days)
<input type="hidden" id="hdnDays" runat="server" />
</td>
 </tr>
<tr class="headerContent2">
 <td >Camp Doctor/Supervisor<sup>*</sup></td>
 <td >Contact No<sup>*</sup></td>
 </tr>
 <tr>
  <td ><%--<asp:DropDownList ID="ddlCampDrName" runat="server" CssClass="content" Width="98%"></asp:DropDownList>--%>
  <asp:TextBox ID="TxtDocName" runat="server" Width="98%" MaxLength="30" Enabled="false" OnTextChanged="TxtDocName_TextChanged" AutoPostBack="true"></asp:TextBox> 
    <input type="hidden" id="HidDocCode" runat="server" />
    <ajaxToolkit:AutoCompleteExtender ID="ACEConsultant" BehaviorID="AutoCompleteBehavior3" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCampDoctor" ServicePath="~/CGHS/ConsultantAuto.asmx" TargetControlID="TxtDocName" OnClientItemSelected="PackageSelected2" UseContextKey="true"> </ajaxToolkit:AutoCompleteExtender>
    <ajaxToolkit:TextBoxWatermarkExtender ID="TWEDocName" runat="server"  TargetControlID="TxtDocName" WatermarkText="Enter Camp Doctor Name" WatermarkCssClass="watermarked" />  
  
  </td>
 <td >
<%-- <asp:Label ID="txtContactNo" runat="server"></asp:Label>--%>
 <asp:TextBox ID="txtContactNo" runat="server" MaxLength="15" Width="98%"/>
</td>
 </tr>
<tr class="headerContent" id="trSpec">
<td colspan="4">Health Camp Specialities Covered<sup>*</sup></td>
</tr>
<tr>
 <td colspan="4"> 
 <asp:GridView CssClass="content" ID="gvSpecialities" runat="server" Width="100%" GridLines="None"
 AutoGenerateColumns="False" AllowSorting="False" HorizontalAlign="Left" CaptionAlign="Left" OnRowDataBound="gvSpecialities_RowDataBound">
 <Columns>
 <asp:TemplateField>
 <ItemTemplate>
 <asp:CheckBox ID="chkSpeciality1" runat="server" ToolTip='<%#Eval("SPECIALITYID1") %>' /> 
 </ItemTemplate>
</asp:TemplateField>
 <asp:BoundField DataField="SPECIALITY1" HeaderStyle-Width="25%"></asp:BoundField>

<asp:TemplateField>
 <ItemTemplate>
 <asp:CheckBox ID="chkSpeciality2" runat="server" ToolTip='<%#Eval("SPECIALITYID2") %>' />
 </ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="SPECIALITY2" HeaderStyle-Width="25%"> </asp:BoundField>
<asp:TemplateField>
 <ItemTemplate>
 <asp:CheckBox ID="chkSpeciality3" runat="server" ToolTip='<%#Eval("SPECIALITYID3") %>'/>
 </ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="SPECIALITY3" HeaderStyle-Width="25%"> </asp:BoundField>
<asp:TemplateField>
 <ItemTemplate>
 <asp:CheckBox ID="chkSpeciality4" runat="server" ToolTip='<%#Eval("SPECIALITYID4") %>'/>
 </ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="SPECIALITY4" HeaderStyle-Width="25%"> </asp:BoundField>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </td>
 </tr>
<%-- <tr class="headerContent" >
<td colspan="4" visible="false"> Health Camp Packages </td>
</tr>--%>

 <tr >
 <td colspan="3"><asp:TextBox ID="txtHCPackage" runat="server" MaxLength="30" Width="98%" Enabled="false" Visible="false"></asp:TextBox> 
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtHCPackage" WatermarkText="Enter HealthCamp Package Name" WatermarkCssClass="watermarked" /> 
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="AutoCompleteBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetHCPackage" ServicePath="HealthCampPackage.asmx" TargetControlID="txtHCPackage" OnClientItemSelected ="PackageSelected" > </ajaxToolkit:AutoCompleteExtender>
<asp:HiddenField ID="hdnpkg" runat="server" />
 </td>
 <td ><asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="formbutton"  OnClientClick=" return ValidatePkgSearch();" Visible="false"/></td>
 </tr>
 <tr>
 <td colspan="4">
 <asp:Label ID="lblPackage" runat="server" CssClass="bluecontentbold" Visible="false"></asp:Label>
 <asp:GridView CssClass="content" ID="GvPackage" runat="server" Width="100%" Visible="false"
 AutoGenerateColumns="False" AllowSorting="False" HorizontalAlign="Left" CaptionAlign="Left" 
 DataKeyNames="PACKAGE_ID" OnRowCommand="GvPackage_RowCommand" OnRowDataBound="GvPackage_RowDataBound" 
 OnRowDeleting="GvPackage_RowDeleting" >
 <Columns>
 <asp:BoundField DataField="PACKAGE_NAME" HeaderText="Package Name" HeaderStyle-Width="24%"/> 
 <asp:TemplateField HeaderText="Package Items" HeaderStyle-Width="60%">
 <ItemTemplate >
 <%--<asp:ImageButton ID="ImgSpl" runat="server" ImageAlign="Middle" CommandName="ShowSpl" ImageUrl="~/images/plus.gif" />--%>
 <asp:GridView ID="GvPkgItems" runat="server" AutoGenerateColumns="False" HorizontalAlign="Left" Width="100%"
 AlternatingRowStyle-BackColor="GhostWhite" BorderStyle="None"
 CaptionAlign="Left" RowStyle-HorizontalAlign="Left" >
 <Columns>
 <asp:TemplateField >
 <ItemTemplate >
 <asp:HiddenField ID="hdnpkgid" runat="server" Value='<%#Eval("PACKAGE_ID") %>' Visible="false"/>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField >
 <ItemTemplate >
 <asp:HiddenField ID="hdnpkgItemsid" runat="server" Value='<%#Eval("PACKAGE_ITEM_ID") %>' Visible="false"/>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:BoundField DataField="PACKAGE_ITEM" HeaderText="Package Item"  HeaderStyle-Width="40%"/>
 <asp:BoundField DataField="ITEM_CHARGES" HeaderText="Amount"  HeaderStyle-Width="10%"/>
<asp:TemplateField HeaderText="Quantity" HeaderStyle-Width="12%"> 
 <ItemTemplate >
 <asp:TextBox ID="txtQty" runat="server" MaxLength="12" Width="98%" Visible="false"></asp:TextBox>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField HeaderText="Bill" HeaderStyle-Width="12%"> 
 <ItemTemplate>
 <asp:TextBox ID="txtBill" runat="server"  MaxLength="12" Width="98%" Visible="false"></asp:TextBox>
 </ItemTemplate>
 </asp:TemplateField>
 <asp:TemplateField HeaderText="Remarks" HeaderStyle-Width="25%"> 
 <ItemTemplate>
 <asp:TextBox ID="txtRemarks" runat="server" Width="98%" Visible="false"></asp:TextBox>
 </ItemTemplate>
 </asp:TemplateField>
  <asp:TemplateField >
 <ItemTemplate >
 <asp:HiddenField ID="hdnpkgAffilid" runat="server"  Visible="false"/>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 </asp:GridView>
</ItemTemplate>
</asp:TemplateField>
<asp:BoundField DataField="TOTAL_PACKAGE_CHARGES" HeaderText="Total Package Rate" HeaderStyle-Width="10%"/> 
 <asp:TemplateField HeaderText="Delete" HeaderStyle-Width="12%"> 
 <ItemTemplate>
 <asp:LinkButton ID="LinkButton1" CommandArgument='<%# Eval("PACKAGE_ID") %>' CommandName="Delete" runat="server"> Delete</asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>

 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
<%--<asp:LinkButton ID="btnManualIndenation"  runat="server" OnClick="btnManualIndentation_Click"  CssClass="bluecontentbold" Text="Manual HealthCamp Bill Indentation" Visible="false"></asp:LinkButton>--%>
 
 </td>
 </tr>
<tr class="headerContent">
<td colspan="2"> 
Health Camp File Uploads (Doc/Xls/PDF/JPG) </td>
<td colspan="2">Remarks</td>
</tr>
 <tr> <td colspan="2"> 
 <asp:FileUpload ID="filScheduleUploadPlan1" runat="server" /></td>

 <td colspan="2"><asp:TextBox ID="txtScheduleUploadPlan1Remarks" runat="server" MaxLength="1000" 
 Width="98%"></asp:TextBox> &nbsp;<asp:Button ID="btnAddFiles" runat="server" Text="Add" CssClass="formbutton"  OnClientClick="return FileFormats();" Visible="false"/>
 </td> 
 </tr>
 <tr> <td colspan="2"> 
 <asp:FileUpload ID="filScheduleUploadPlan2" runat="server" /></td>
 
 <td colspan="2"><asp:TextBox ID="txtScheduleUploadPlan2Remarks" runat="server" MaxLength="1000" 
 Width="98%"></asp:TextBox> 
 </td> 
 </tr>
 <tr>
 <td colspan="4">
 <asp:GridView CssClass="content" ID="GV_Accreditation" runat="server" Width="100%" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" 
 CaptionAlign="Left" >
 <Columns>
 <asp:BoundField DataField="UPLOADEDFILES" HeaderText="File Name" HeaderStyle-Width="40%" />
 <asp:BoundField DataField="REMARKS" HeaderText="Remarks" />
<asp:TemplateField HeaderText="Download" Visible="false"> 
 <ItemTemplate>
 <asp:LinkButton ID="lnkDownload" runat="server" CommandName="Download" CommandArgument='<%# Eval("UPLOADEDFILES")%>' Text="Download" ></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 </asp:GridView>
 </td>
 </tr>
 <tr>
 <td class="contentbold">Status<sup>*</sup></td>
 <td colspan="3"><asp:DropDownList ID="ddlStatus" runat="server" CssClass="content"></asp:DropDownList>
 <asp:Label ID="lblStatus" runat="server" Visible="false" CssClass="bluecontentbold"></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentbold"> Payer Remarks</td>
 <td colspan="3"><asp:TextBox ID="txtRemarks" runat="server" TextMode="MultiLine" MaxLength="2000" Width="98%"></asp:TextBox> </td>
 </tr> 
</table>
<asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="formbutton" OnClick="btnSubmit_Click" OnClientClick="return FormFieldValidate();" />&nbsp;&nbsp;
<asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label> 
 <asp:HiddenField ID="hdnSpeciality" runat="server" />
 <asp:HiddenField ID="hdnMandatory" runat="server" />
  <asp:HiddenField ID="hdnFieldDoc" runat="server" />
  <br /> 
  
</ContentTemplate> 
<Triggers>
<asp:PostBackTrigger ControlID="btnSubmit" /> 
<asp:AsyncPostBackTrigger ControlID="btnAdd" /> 
<%--<asp:PostBackTrigger ControlID="filScheduleUploadPlan1" /> 
<asp:PostBackTrigger ControlID="filScheduleUploadPlan2" /> --%>
</Triggers> 
</asp:UpdatePanel>
 <br />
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
 <div class="header">Checking...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel>
</form>
</body>
</html>