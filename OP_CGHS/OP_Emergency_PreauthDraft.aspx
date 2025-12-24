<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_Emergency_PreauthDraft.aspx.cs" Inherits="OP_CGHS_OP_Emergency_PreauthDraft" ValidateRequest="false"%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
<title> MSHCS : Emergency PreAuth Request</title>
<link rel="stylesheet" href="../Style.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" src="../jquery-1.2.6.js"></script>
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../hConnectValidate.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
    
    <%--Date start--%>
    <link rel="stylesheet" href="../Js/jquery-ui.css" />	 
	<script type="text/javascript" language="JavaScript" src="../Js/jquery-1.12.4.js"   ></script>
	<script type="text/javascript" language="JavaScript" src="../Js/jquery-ui.js"></script>
	<script type="text/javascript" language="JavaScript">
	    $(function () {
	        $(".datepicker").datepicker({
	            onSelect: function (selectedDate) {
	                //alert(selectedDate);
	                Getdateofbirth();
	            },
	            changeMonth: true,
	            changeYear: true,
	            yearRange: "-100:+0",
	            dateFormat: 'dd/mm/yy'
	        });
	    });

	   
	   
	    function allownumbers(e) {
	        var a = e.charCode;
	        if (a == 0) { return; }
	        return ((a >= 48 && a <= 57));
	    }

	</script> 
    <%--Date end--%>
<script type="text/javascript" language="javascript">
function onUpdating()
{
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = '';	 
var x=400;
var y=130; 
Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}
function onUpdated() 
{ 
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');  
pnlPopup.style.display = 'none';
}
function ShowPopup()
{
$find('MPE1').show(); 
return false;
}

</script>
<script type="text/javascript" language="javascript">
document.write(getCalendarStyles());
</script>
<script type="text/javascript" language="javascript" id="Script1">
    var cal1x = new CalendarPopup("testdiv1");
    var cal2x = new CalendarPopup("testdiv2");
    cal2x.showNavigationDropdowns();
</script>
<script language="javascript" type="text/javascript">
function popupcal(i)
{
var ca = new CalendarPopup("testdiv1");
ca.select(txt,a,'dd/MM/yyyy');
}
</script>
<script type="text/javascript" language="javascript">

function compareDate(fromDate,toDate)
{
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
return true;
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
else
{
flag=true;
}
if(flag)
{
return false;
}

}

function Getdateofbirth()
{ 
var age="";
var ageIn="";
var dt=document.getElementById('<%=txtDateOfBirth.ClientID %>');
if(dt.value.length>9 && isDate1(dt.value)==true)
{
var now=new Date(); 
now.setDate(now.getDate() + 1);
var date2=now.format("dd/MM/yyyy");
var date1=document.getElementById('<%=txtDateOfBirth.ClientID%>').value;
if(compareDate(date1,date2)) 
{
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
var days= Math.floor(daysDifference/ 365.25);
if (daysDifference >= 365)
{
if (daysDifference == 365)
{
age = 1;
}
else
{
age = Math.floor(daysDifference/ 365.25);
}
ageIn = "01";
}
if (daysDifference < 365 && daysDifference > 90)
{
age = Math.floor(daysDifference / 30);
if (age > 11)
{
age = 11;
}
ageIn = "02";
}
if(daysDifference<=90)
{
age = daysDifference;
ageIn = "03";
}
document.getElementById('<%=txtage.ClientID%>').value=age;
document.getElementById('<%=DDlage.ClientID %>').value=ageIn;
}
else
{
alert("DoB Should Be Less than or equal to To day Date");
document.getElementById('<%=txtDateOfBirth.ClientID %>').value = "";
document.getElementById("<%=txtDateOfBirth.ClientID%>").focus();
return false;
}
}
else
{
dt.focus();
return false;
}

} 

</script>
<script type="text/javascript" language="javascript">
function HospSelected1(source, eventArgs ) 
{
document.getElementById('<%=TxtHospCode1.ClientID%>').value=eventArgs.get_value();
}
function ClearHospCode1(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
if(keyCode != 13)
{
document.getElementById('<%=TxtHospCode1.ClientID%>').value="";
}
}
    function SetMasterContextKey() {
        var a = document.getElementById('<%=Hidentitycode.ClientID %>').value;
        var b = document.getElementById('<%=HidEntitytype.ClientID %>').value;

        var c = a + '-' + b;
        if ($find('ACBHospName')) {
            $find('ACBHospName').set_contextKey(c);
        }
    }

    function SetMasterContextKeyRefHosp() {
        var a = document.getElementById('<%=Hidentitycode.ClientID %>').value;
         var b = document.getElementById('<%=HidEntitytype.ClientID %>').value;

         var c = a;
         if ($find('ACBHospNameRef')) {
             $find('ACBHospNameRef').set_contextKey(c);
             document.getElementById('<%=txtReferredHospCode.ClientID %>').value = "";
         }
     }

function SetContextkey1()
{
var a = document.getElementById('<%=Hidentitycode.ClientID %>').value; 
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
if($find('ACBInsurComp'))
{
$find('ACBInsurComp').set_contextKey('test'); 
}
}
function HospAutoSelected(source, eventArgs ) 
{
document.getElementById('<%=TxtHospCode1.ClientID%>').value=eventArgs.get_value();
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

function EmailValidCheck(emailtxt)
{
var email1=document.getElementById(emailtxt).value;
var emailfilter=/^\w+[\+\.\w-]*@([\w-]+\.)*\w+[\w-]*\.([a-z]{2,4}|\d+)$/i;
if(email1.length>0)
{
var returnval=emailfilter.test(email1); 
if (returnval==false)
{
alert("Please Enter Valid Email ID")
document.getElementById(emailtxt).focus();
return false;
}
} 
}

function NumValidate(eventRef)
{
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
var returnValue = false;
if((keyCode >= 48 && keyCode <= 57)||(keyCode == 8))
returnValue = true;
if ( navigator.appName.indexOf('Microsoft') != -1 )
window.event.returnValue = returnValue;
return returnValue;
}

function isNumberKey(evt)
{
var charCode = (evt.which) ? evt.which : event.keyCode
if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57))
 return false;

return true;
}

function ValidateMinute()
{
     var Min = document.getElementById("<%=TxtMin.ClientID%>").value; 
     if(parseInt(Min)>59)
     {  
         document.getElementById("<%=TxtMin.ClientID%>").value="59";
     }   
}

function InsurCompAutoSelected(source, eventArgs ) 
{
document.getElementById("HidInsCode").value="";
var InsurID=eventArgs.get_value();
if(InsurID.length>2)
{ 
var InsurCode = InsurID.split("|");
if(InsurCode[0] ==  document.getElementById("txtInsurComp").value)
document.getElementById("HidInsCode").value=InsurCode[1];
}
}

function FinalValidation(btntype)
{
    var IsValid = true;
    var now=new Date(); 
    now.setDate(now.getDate());
    var date2=now.format("dd/MM/yyyy");
    var dt=document.getElementById('<%=txtDateOfBirth.ClientID %>');
    var txtage=parseInt(document.getElementById('<%=txtage.ClientID %>').value);
    var ddlage = document.getElementById('<%=DDlage.ClientID %>').value;

    if (IsValid && document.getElementById('<%=TxtTPAID.ClientID %>').value.length > 0 && document.getElementById('<%=TxtTPAID.ClientID %>').value.length != 22) {
        alert("Please Enter URN (22 digit)");
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=TxtTPAID.ClientID %>').value.length > 0) {
        //document.getElementById("<%=TxtTPAID.ClientID%>").focus();
        IsValid = isNumeric(document.getElementById("<%=TxtTPAID.ClientID%>").value, "URN");
        }

    if (IsValid && document.getElementById('<%=txtFamilyCardNo.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtFamilyCardNo.ClientID%>").value, "Ration Card No./Family Card No");
    }
    // Karthick Aadhar Card No on 09/04/2015
    if (IsValid && document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length > 0) {         
        IsValid = isNumeric(document.getElementById("<%=txtAadharCardNo.ClientID%>").value, "Aadhar CardNo");
        if (IsValid && document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length != 12) {
            alert("Please Enter 12 digit Aadhar CardNo");
            document.getElementById("<%=txtAadharCardNo.ClientID%>").focus();
            IsValid = false;
        }
}

    if (IsValid && document.getElementById('<%=TxtHospCode1.ClientID%>').value.length < 3) {
        alert("Please Select Hospital");
        document.getElementById('<%=txtempdiagnocenter.ClientID %>').focus();
        IsValid = false;
    }

    if (IsValid && (document.getElementById('<%=txtempdiagnocenter.ClientID %>').value == 'Enter Hospital' || document.getElementById('<%=txtempdiagnocenter.ClientID%>').value.length<3))
    {
        alert("Please Enter Hospital");
        document.getElementById('<%=txtempdiagnocenter.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtempdiagnocenter.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtempdiagnocenter.ClientID%>").value, "Hospital");
    }
    if (IsValid && document.getElementById('<%=txtFamilyHeadName.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtFamilyHeadName.ClientID%>").value, "Family Head Name");
    }
    if (IsValid && document.getElementById('<%=txtPatientName.ClientID %>').value.length < 3)
    {
        alert("Please Enter Patient Name");
        document.getElementById('<%=txtPatientName.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtPatientName.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPatientName.ClientID%>").value, "Patient Name");
    }
    if (IsValid && document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length < 10 && document.getElementById('<%=txtage.ClientID %>').value.length < 1)
    {
        alert("Please Enter Date Of Birth(DD/MM/YYYY) Or Age(in number)");
        document.getElementById('<%=txtDateOfBirth.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length > 0 && isDate1(dt.value) == false)
    {
        dt.focus();
        IsValid = false;
    }
    if (IsValid && isNaN(parseInt(document.getElementById('<%=txtage.ClientID%>').value)) && document.getElementById('<%=txtage.ClientID %>').value.length > 0)
    {
        alert("Please Enter Age in Numbers");
        document.getElementById("<%=txtage.ClientID%>").focus();
        IsValid = false;
    }
    if (document.getElementById('<%=txtage.ClientID %>').value.length > 0) {
        if (document.getElementById('<%=DDlage.ClientID %>').value == "0") {
            alert("Please Select Age (years/months/days)");
             document.getElementById("<%=DDlage.ClientID%>").focus();
            IsValid = false;
            }
        }
    
    if (IsValid && document.getElementById('<%=ddlGender.ClientID %>').value == "0") {
        alert("Please Select Gender");
        document.getElementById('<%=ddlGender.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=TxtVillage.ClientID%>').value.length > 0) {
        //IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtVillage.ClientID%>").value, "Village");
        var str = "<";
        var str1 = "/>";
        var str2 = "--";
        var str3 = ";";
        //var str4 = "__";
		var input = document.getElementById('<%=TxtVillage.ClientID%>').value;
        if ((input.indexOf(str) >= 0) || (input.indexOf(str1) >= 0) || (input.indexOf(str2) >= 0) || (input.indexOf(str3) >= 0) ) {
            alert("Invalid Input in Village" );
            IsValid = false;
        }
     }
    if (IsValid && document.getElementById('<%=TxtCityTB.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCityTB.ClientID%>").value, "City");
    }
    if (IsValid && document.getElementById('<%=TxtDistrict.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtDistrict.ClientID%>").value, "District");
    }
    if (IsValid && document.getElementById('<%=TxtPostalCodeTB.ClientID%>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=TxtPostalCodeTB.ClientID%>").value, "Postal Code");
        if (IsValid && document.getElementById('<%=TxtPostalCodeTB.ClientID%>').value.length != 6) {
            alert("Please Enter 6 digit Postal Code");
            document.getElementById("<%=TxtPostalCodeTB.ClientID%>").focus();
                IsValid = false;
            }
        }
    

    //if(document.getElementById('<%=TxtPostalCodeTB.ClientID%>').value.length>3)
    //{
       // if(isNaN(parseInt(document.getElementById('<%=TxtPostalCodeTB.ClientID%>').value)))
       // {
        //    alert("Please Enter Postal Code in Numbers");
        //    document.getElementById("<%=TxtPostalCodeTB.ClientID%>").focus();
        //    return false;
        //}
    //}

    if (IsValid && document.getElementById('<%=TxtState.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtState.ClientID%>").value, "State");
     }
    if (IsValid && document.getElementById('<%=TxtCountryTB.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCountryTB.ClientID%>").value, "Country");
    }
    //alert('ss');
    //alert("IHL " + document.getElementById('<%=txtAddress.ClientID%>').innerHTML.length);
    //alert("IH " + document.getElementById('<%=txtAddress.ClientID%>').innerHTML);
    //alert("VL " + document.getElementById('<%=txtAddress.ClientID%>').value.length);
    //alert("V " + document.getElementById('<%=txtAddress.ClientID%>').value);

    if (IsValid && document.getElementById('<%=txtAddress.ClientID %>').value.length < 3) {
        alert("Please Enter the Address");
        document.getElementById('<%=txtAddress.ClientID %>').focus();
        IsValid = false;
    }

    if (IsValid && document.getElementById('<%=txtAddress.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtAddress.ClientID%>").value, "Address");
    }
    if (IsValid && document.getElementById('<%=txtAddressLocal.ClientID%>')) {
        if (IsValid && document.getElementById('<%=txtAddressLocal.ClientID%>').value.length > 0) {
            IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtAddressLocal.ClientID%>").value, "Local Address");
        }
    }

    if (IsValid && document.getElementById('<%=txtMobileNo.ClientID%>').value.length != 10) {
        alert("Please Enter 10 digit Mobile  No");
        document.getElementById("<%=txtMobileNo.ClientID%>").focus();
        IsValid = false;
    }

    if (IsValid && document.getElementById('<%=txtMobileNo.ClientID%>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=txtMobileNo.ClientID%>").value, "Mobile No");
        if (IsValid && document.getElementById('<%=txtMobileNo.ClientID%>').value.length != 10) {
            alert("Please Enter 10 digit Mobile No");
            document.getElementById("<%=txtMobileNo.ClientID%>").focus();
            IsValid = false;
        }
    }
     
     
    if (document.getElementById('<%=txtMail.ClientID%>').value.length > 0) {
        IsValid = echeck(document.getElementById('<%=txtMail.ClientID%>').value);
    }
    //if((document.getElementById('<%=txtMail.ClientID%>').value.length>0)&&(EmailValidCheck('txtMail')==false))
    //{
    //    return false;
    //}
    if((document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length>0)&&(isDate1(document.getElementById('<%=txtCardIssueDate.ClientID%>').value)==false))
    {
        document.getElementById("<%=txtCardIssueDate.ClientID%>").focus();
        return false;
    }
    if((document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length>0)&&(isDate1(document.getElementById('<%=txtDateReportingNWH.ClientID%>').value)==false))
    {
        document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
        return false;
    }
    if (IsValid && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtDateReportingNWH.ClientID%>').value, date2)) 
    {
        alert("Reporting Date to Hospital Be Less than or equal to Today Date"); 
        document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
        IsValid = false;
    }
    if((document.getElementById('<%=txtreferaldate.ClientID%>').value.length>0)&&(isDate1(document.getElementById('<%=txtreferaldate.ClientID%>').value)==false))
    {
        document.getElementById("<%=txtreferaldate.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtreferaldate.ClientID%>').value, date2)) 
    {
        alert("Referal Date Should Be Less than or equal to Today Date"); 
        document.getElementById("<%=txtreferaldate.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length > 0 && document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtCardIssueDate.ClientID%>').value, document.getElementById('<%=txtreferaldate.ClientID%>').value))
    {
        alert("Referal Date should be greater than or equal to Card Issue Date"); 
        document.getElementById("<%=txtreferaldate.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length > 0 && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtCardIssueDate.ClientID%>').value, document.getElementById('<%=txtDateReportingNWH.ClientID%>').value))
    {
        alert("Reporting Date to Hospital should be greater than or equal to Card Issue Date"); 
        document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtInsurComp.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtInsurComp.ClientID%>").value, "Insurance Company");
     }
    if (IsValid && document.getElementById('<%=txtDateOfBirth.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtDateOfBirth.ClientID%>').value, date2)) 
    {
        alert("Date Of Birth Should Be Less than or equal to Today Date"); 
        document.getElementById("<%=txtDateOfBirth.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0 && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtreferaldate.ClientID%>').value, document.getElementById('<%=txtDateReportingNWH.ClientID%>').value))
    {
        alert("Reporting Date to Hospital should be greater than or equal to Referal Date"); 
        document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
        IsValid = false;
    }
    <%--if (IsValid && document.getElementById('<%=txtFromDate.ClientID %>').value.length < 3)
    {
        alert("Please Enter Admission Date in DD/MM/YYYY format");
        document.getElementById('<%=txtFromDate.ClientID %>').focus();
        IsValid = false;
    }--%>
    if (IsValid && document.getElementById('<%=txtFromDate.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtFromDate.ClientID%>').value, date2)) 
    {
        alert("Admission Date Should Be Less than or equal to Today Date"); 
        document.getElementById("<%=txtFromDate.ClientID%>").focus();
        IsValid = false;
    }

    if (IsValid && document.getElementById('<%=txtPatientIPNo.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPatientIPNo.ClientID%>").value, "Patient DC No");
    }  
    
    <%--if (IsValid && document.getElementById('<%=txtCallerPhoneNo.ClientID%>').value.length != 10) {
        alert("Please Enter 10 digit Caller Contact / Mobile  No");
        document.getElementById("<%=txtCallerPhoneNo.ClientID%>").focus();
            IsValid = false;
    }--%>
     if (IsValid && document.getElementById('<%=txtCallerPhoneNo.ClientID%>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=txtCallerPhoneNo.ClientID%>").value, "Caller Contact / Mobile  No");
        if (IsValid && document.getElementById('<%=txtCallerPhoneNo.ClientID%>').value.length != 10) {
            alert("Please Enter 10 digit Caller Contact / Mobile  No");
            document.getElementById("<%=txtCallerPhoneNo.ClientID%>").focus();
            IsValid = false;
        }
    }
    if (IsValid && document.getElementById('<%=ddlReferrer.ClientID %>').value == "Select Referrer Type")
    {
        alert("Please Select Referrer Type");
        document.getElementById('<%=ddlReferrer.ClientID %>').focus();
        IsValid = false;
    }
    var dt1=document.getElementById('<%=txtreferaldate.ClientID %>');
    <%--if (IsValid && document.getElementById('<%=txtreferaldate.ClientID %>').value.length < 10) {
        alert("Please Enter Date of Referal");
        document.getElementById('<%=txtreferaldate.ClientID %>').focus();
        IsValid = false;
    }--%>
    if (IsValid && document.getElementById('<%=txtreferaldate.ClientID %>').value.length > 0 && isDate1(dt1.value) == false) {
        dt1.focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtReferredHospital.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtReferredHospital.ClientID%>").value, "Referred Hospital");
    }
    if (IsValid && document.getElementById('<%=txtlocation.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtlocation.ClientID%>").value, "Location");
    }
    if (IsValid && document.getElementById('<%=txtdoagnocenteradd.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtdoagnocenteradd.ClientID%>").value, "Hospital Address");
    }
    if (IsValid && document.getElementById('<%=txtcontactno.ClientID%>').value.length != 10) {
        alert("Please Enter 10 digit Referrer Contact / Mobile  No");
        document.getElementById("<%=txtcontactno.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtcontactno.ClientID%>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=txtcontactno.ClientID%>").value, "Caller Contact / Mobile  No");
         if (IsValid && document.getElementById('<%=txtcontactno.ClientID%>').value.length != 10) {
             alert("Please Enter 10 digit Referrer Contact / Mobile  No");
             document.getElementById("<%=txtcontactno.ClientID%>").focus();
             IsValid = false;
         }
     }
    <%--if (IsValid && document.getElementById('<%=txtcontactno.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtcontactno.ClientID%>").value, "Contact No");
    }--%>
    if (IsValid && document.getElementById('<%=txtrefdoctor.ClientID %>').value.length < 3) {
        alert("Please Enter Referred Doctor");
        document.getElementById('<%=txtrefdoctor.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtrefdoctor.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtrefdoctor.ClientID%>").value, "Referred Doctor");
    }
    <%--if (IsValid && document.getElementById('<%=txtrefdoctorname.ClientID %>').value.length < 3) {
        alert("Please Enter Referred Doctor's Registration Number");
        document.getElementById('<%=txtrefdoctorname.ClientID %>').focus();
        IsValid = false;
    }--%>
    if (IsValid && document.getElementById('<%=txtrefdoctorname.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtrefdoctorname.ClientID%>").value, "Referred Doctor's Registration Number");
    }
    if (IsValid && document.getElementById('<%=TxtReferalId.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtReferalId.ClientID%>").value, "Referal ID");
    }
    <%--if (IsValid && document.getElementById('<%=txtReferrerRemarks.ClientID%>').value.length == 0) {
        alert("Please Enter the Referal Remarks");
        document.getElementById("<%=txtReferrerRemarks.ClientID%>").focus();
        IsValid = false;
    }--%>
    if (IsValid && document.getElementById('<%=txtReferrerRemarks.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtReferrerRemarks.ClientID%>").value, "Referal Remarks");
    }
    <%--if (IsValid && document.getElementById('<%=txtpdiagnosis1.ClientID %>').value.length < 3) {
        alert("Please Enter Diagnosis");
        document.getElementById('<%=txtpdiagnosis1.ClientID %>').focus();
        IsValid = false;
    }--%>
    if (IsValid && document.getElementById('<%=txtpdiagnosis1.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtpdiagnosis1.ClientID%>").value, "Diagnosis");
    }
    if (!IsValid) {
        return false;
    }
 
    if(btntype=="Submit")
    {
        document.getElementById("<%=btnSubmit.ClientID%>").style.visibility='hidden';
        setTimeout("document.getElementById('<%=btnSubmit.ClientID%>').style.visibility='visible'",10000)
    }

    return IsValid;
    }

    function RefferedHospAutoSelected(source, eventArgs) {
        document.getElementById('<%=txtReferredHospCode.ClientID%>').value = eventArgs.get_value();
    }
    function ClearRefferedHosp(eventRef) {
        var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
        if (keyCode != 13) {
            document.getElementById('<%=txtReferredHospCode.ClientID%>').value = "";
        }
    }
</script>
    <script type="text/javascript">
        if (document.layers) {
            //Capture the MouseDown event.
            document.captureEvents(Event.MOUSEDOWN);

            //Disable the OnMouseDown event handler.
            document.onmousedown = function () {
                return false;
            };
        }
        else {
            //Disable the OnMouseUp event handler.
            document.onmouseup = function (e) {
                if (e != null && e.type == "mouseup") {
                    //Check the Mouse Button which is clicked.
                    if (e.which == 2 || e.which == 3) {
                        //If the Button is middle or right then disable.
                        return false;
                    }
                }
            };
        }

        //Disable the Context Menu event.
        document.oncontextmenu = function () {
            return false;
        };
</script>
</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
<form id="form1" runat="server"  autocomplete="off" oncontextmenu="return false">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table width="100%" style="text-align:left;" class="content">
<tr style="width:100%">
<td colspan="4" class="gridheader" >
Patient/Member Information </td>
</tr>
<tr id="TR_RefNo" runat="server" visible="false">
<td  colspan="4" class="gridheader">
Ref ID: <asp:Label ID="LBLRefId" runat="server"></asp:Label> 
&nbsp; <asp:Label ID="LblLockedBy" runat="server" Width="48%" ForeColor="red"></asp:Label> 
</td>
</tr> 
<tr>
<td class="contentField" style="width: 25%">URN No</td>
<td style="width: 25%">
<input id="TxtTPAID" runat="server" type="text" style="width: 85%;" maxlength="22" />
<asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/clicky-hover.gif" ImageAlign ="Bottom" OnClick="btnSrchCardNo_Click"/>
</td>
<td class="contentField" style="width: 25%">Ration Card No./Family Card No.</td>
<td style="width: 25%">
<input id="txtFamilyCardNo" runat="server" type="text" style="width: 85%;" maxlength="50" />
<asp:ImageButton ID="btnSrchCardNo" runat="server" ImageUrl="~/images/clicky-hover.gif" ImageAlign ="Bottom" OnClick="btnSrchCardNo_Click1"/>
</td>
</tr>
<tr class="contentBack">
<td style="width:25%" class="contentField">&nbsp;</td>
<td style="width:25%">
    &nbsp;</td>

<td class="contentField">Aadhar Card No ( <font color="red">Optional </font>)</td>
<td style="width: 315px"> <asp:TextBox ID="txtAadharCardNo" MaxLength="12"  runat="server" style="width: 98%;" TextMode="Password" readonly onfocus="this.removeAttribute('readonly');"></asp:TextBox> </td>
</tr>
<tr class="contentBack">
<td style="width:25%" class="contentField">Provider/Hospital <sup>*</sup></td>
<td style="width:25%">
<asp:TextBox ID="txtempdiagnocenter" runat="server" Width="98%" MaxLength="200" ></asp:TextBox></td>
<ajaxToolkit:AutoCompleteExtender ID="ACEHospName" BehaviorID="ACBHospName" runat="server" UseContextKey="true" MinimumPrefixLength="3" ServiceMethod="GetTpaAffHospitallist" ServicePath="HospitalAuto_DC.asmx" TargetControlID="txtempdiagnocenter"  OnClientItemSelected="HospAutoSelected"></ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TWEHospName" runat="server" TargetControlID="txtempdiagnocenter" WatermarkText="Enter Hospital" WatermarkCssClass="watermarked" />
<input type="hidden" runat="server" id="TxtHospCode1" />
<input type="hidden" runat="server" id="Hidentitycode"/>
<input type="hidden" runat="server" id="HidEntitytype"/>

<td style="width:25%" class="contentField">Payer Zone / Patient District</td>
<td style="width:25%">
<asp:DropDownList ID="DDLtpaZone" runat="server" Width="98%"></asp:DropDownList>
</td>
</tr>
<tr >
<td class="contentField" id="TR_card" runat="server" colspan="4" style="width:100%">
<table width="100%" class="content">
<tr>
<td style="width:25%" class="contentField"><asp:Label ID="Label1" runat="server">Card Type</asp:Label></td>
<td style="width:25%" class="contentField"><asp:DropDownList ID="ddlFamilyCardType" runat="server" Width="98%" ></asp:DropDownList></td>
<td style="width:25%" class="contentField" id="TR_family" runat="server"><asp:Label ID="lblFamilyType" runat="server">Family Type</asp:Label></td>
<td style="width:25%" class="contentField"><asp:DropDownList ID="ddlFamilyType" runat="server" Width="98%" ></asp:DropDownList></td>
</tr>
</table>
</td>
</tr>

<tr class="contentBack">
<td class="contentField">Family Head Name
</td>
<td>
<input id="txtFamilyHeadName" style="width: 95%;" type="text" runat="server" maxlength="100" />
</td>
<td class="contentField">Relationship with Family Head</td>
<td><asp:DropDownList ID="ddlRelationWithHead" runat="server" Width="95%" /></td>
</tr>
<tr>
<td class="contentField">Patient Name<sup>*</sup>
</td>
<td><input id="txtPatientName" style="width: 95%;" type="text" runat="server" maxlength="100" />
<asp:DropDownList id="ddlDependents" style="width: 95%;" runat="server" Font-Names="LT-ET-Ramya" Font-Size="Large" Visible="false"></asp:DropDownList>
<asp:Label ID="lblTamilName" runat="server" Font-Names="LT-ET-Ramya" Font-Size="Large" Visible="false"></asp:Label> 
</td>
<td class="contentField"> Member Caste/Category</td>
<td><asp:DropDownList ID="ddlmastercast" runat="server"></asp:DropDownList></td>
</tr>
<tr class="contentBack">
<td class="contentField">Date of Birth<sup>*</sup> or</td>
<td><input id="txtDateOfBirth" runat="server" class="datepicker" maxlength="10" readonly="readonly" style="width:121px" type="text" /></td>
<td class="contentField">Age<sup>*</sup></td>
<td ><input id="txtage" type="text" runat="server" maxlength="2" style="width: 31px" />
<asp:DropDownList ID="DDlage" runat="server" Width="65px">
<asp:ListItem Value="0">Select</asp:ListItem>
<asp:ListItem Value="01">Years</asp:ListItem>
<asp:ListItem Value="02">Months</asp:ListItem>
<asp:ListItem Value="03">Days</asp:ListItem>
</asp:DropDownList>
&nbsp; Gender <asp:DropDownList ID="ddlGender" runat="server" Width="100px">
<asp:ListItem Value="0">Select</asp:ListItem>
<asp:ListItem Value="M">Male</asp:ListItem>
<asp:ListItem Value="F">Female</asp:ListItem>
<asp:ListItem Value="T">Transgender</asp:ListItem>
</asp:DropDownList>
</td>
</tr>
<tr>
<td class="contentField">Marital Status</td>
<td><asp:DropDownList ID="ddlMaritalStatus" runat="server"></asp:DropDownList></td>
<td class="contentField">If Patient Has Child </td>
<td><asp:DropDownList ID="ddlIsChild" runat="server" Width="59px">
<asp:ListItem Text="No" Value="0" Selected="True" ></asp:ListItem>
<asp:ListItem Text="Yes" Value="1"></asp:ListItem>
</asp:DropDownList></td>
</tr>
<tr class="contentBack">
<td colspan="4">
<table style="width:100%"><tr  id="TR_Village_lable" runat="server"  style="width:100%">
<td class="contentField" style="width:25%">Patient Village</td>
<td style="width:25%"> <asp:TextBox ID="TxtVillage" runat="server" Width="98%" MaxLength="50"></asp:TextBox> 
<ajaxToolkit:AutoCompleteExtender ID="ACEVillage" BehaviorID="ACBVillage" runat="server" MinimumPrefixLength="3"  ServiceMethod="GetVillage" ServicePath="villageAuto.asmx" TargetControlID="TxtVillage" OnClientItemSelected ="VillageAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBEVillage" runat="server"  TargetControlID="TxtVillage" WatermarkText="Enter Village Name" WatermarkCssClass="watermarked" />
<asp:Label ID="lblVillageLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
</td>
<td class="contentField" style="width:25%">Patient City/Taluk</td>
<td style="width:25%"><asp:TextBox ID="TxtCityTB" runat="server" Width="98%" MaxLength="20"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACBTaluk" BehaviorID="ACBTaluk" UseContextKey="true" runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="talukAuto.asmx" TargetControlID="TxtCityTB" OnClientItemSelected ="TalukAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk" runat="server" TargetControlID="TxtCityTB" WatermarkText="Enter Taluk Name" WatermarkCssClass="watermarked" />
<asp:Label id="lblTalukLocal" runat="server" Font-Names="LT-ET-Ramya" ></asp:Label>
</td>
</tr>
</table>
</td>
</tr>
<tr>
<td class="contentField">Patient District</td>
<td><asp:TextBox ID="TxtDistrict" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACEDistrict" BehaviorID="ACBDistrict" runat="server" UseContextKey="true" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx" TargetControlID="TxtDistrict" OnClientItemSelected ="DistrictAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict" runat="server" TargetControlID="TxtDistrict" WatermarkText="Enter Patient District" WatermarkCssClass="watermarked" />
<asp:Label id="lblDistrictLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
</td>
<td class="contentField">Postal Code</td>
<td><asp:TextBox ID="TxtPostalCodeTB" runat="server" Width="98%" MaxLength="6"></asp:TextBox></td>
</tr>
<tr class="contentBack">
<td class="contentField">State</td>
<td><asp:TextBox ID="TxtState" runat="server" Width="98%" MaxLength="50"></asp:TextBox></td>
<td class="contentField">Country</td>
<td><asp:TextBox ID="TxtCountryTB" runat="server" Width="98%" MaxLength="20"></asp:TextBox></td>
</tr>
<tr>
<td class="contentField"><asp:Label ID="lblAddress" runat="server" >Address</asp:Label><sup>*</sup></td>
<td><textarea id="txtAddress" runat="server"  rows="2" style="width: 98%;" cols="2"></textarea></td>
<td><asp:Label ID="lblAddressLocal" runat="server" CssClass="contentField" Visible="false">Address(Local)</asp:Label></td>
<td><textarea id="txtAddressLocal" runat="server"  rows="2" cols="2" style="font-family:LT-ET-Ramya;width: 98%;"  visible="false"></textarea></td>
</tr>
<tr class="contentBack">
<td class="contentField">Mobile No.<sup>*</sup></td>
<td><input id="txtMobileNo" type="text" runat="server" style="width: 98%;" maxlength="10" /></td>
<td class="contentField">E-Mail</td>
<td><input id="txtMail" runat="server" type="text" style="width: 98%;" maxlength="100" /></td>
</tr>
<tr>
<td class="contentField">Card Issue Date</td>
<td>

<input id="txtCardIssueDate"  readonly="readonly"  runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
<a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=txtCardIssueDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
<div id="testdiv2" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()' />

</td>
<td class="contentField">Insurance Company</td>
<td><asp:TextBox ID="txtInsurComp" runat="server" style="width: 98%;"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACEInsurComp" BehaviorID="ACBInsurComp" runat="server" MinimumPrefixLength="3" ServiceMethod="GetInsurance" ServicePath="../hComm/InsuranceAffAuto.asmx" TargetControlID="txtInsurComp" OnClientItemSelected ="InsurCompAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACEInsurComp" runat="server"  TargetControlID="txtInsurComp" WatermarkText="Enter Insurance Company" WatermarkCssClass="watermarked" />
<input type="hidden" runat="server" id="HidInsCode" /></td>
</tr>
<tr class="contentBack">
<td class="contentField">Reporting Date to Hospital</td>
<td><input id="txtDateReportingNWH" runat="server" style="width: 121px" type="text"  readonly="readonly"  enableviewstate="true" maxlength="10" />
<a id="a1" onclick="cal2x.select(document.getElementById('<%=txtDateReportingNWH.ClientID%>'),'a1','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
<div id="Div1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()' />
</td>
<td class="contentField">Patient DC No.</td>
<td>
<input id="txtPatientIPNo" style="width: 98%;" type="text" runat="server" maxlength="30" />
</td>
</tr>
<tr  >
<td class="contentField">Caller Contact / Mobile No.</td>
<td><asp:TextBox id="txtCallerPhoneNo" runat="server" style="width: 98%;" maxlength="10" ></asp:TextBox></td>
<td class="contentField">&nbsp;</td>
<td>
    &nbsp;</td>
</tr>
<tr>
<td colspan="4" class="gridheader" >Referrer Details</td>
</tr>
<tr>
<td class="contentField">Referrer Type<sup>*</sup></td>
<td>
<asp:DropDownList ID="ddlReferrer" runat="server" Width="98%" ></asp:DropDownList>
</td>
<td class="contentField">Date of Referal</td>
<td><input id="txtreferaldate" runat="server" style="width: 121px" type="text" readonly="readonly"  enableviewstate="true" maxlength="10" />
<a id="a3" onclick="cal2x.select(document.getElementById('<%=txtreferaldate.ClientID%>'),'a3','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
<div id="Div3" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"  /></td>
</tr>

       <tr>
                <td class="contentField">Referred Hospital<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="txtReferredHospital" runat="server" Width="98%" MaxLength="200" AutoPostBack="true"
                        OnTextChanged="txtReferredHospital_TextChanged"></asp:TextBox></td>
                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="ACBHospNameRef" runat="server"
                    UseContextKey="true" MinimumPrefixLength="3" ServiceMethod="GetReferredHospital"
                    ServicePath="OPReferredHospitalAuto.asmx" TargetControlID="txtReferredHospital"
                    OnClientItemSelected="RefferedHospAutoSelected">
                </ajaxToolkit:AutoCompleteExtender>
                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtReferredHospital"
                    WatermarkText="Enter Referred Hospital" WatermarkCssClass="watermarked" />
                <input type="hidden" runat="server" id="txtReferredHospCode" />
                <asp:Label ID="Label2" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                <td class="contentField">Location</td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <input id="txtlocation" runat="server" style="width: 94%;" type="text" maxlength="200" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="txtReferredHospital" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr class="contentBack">
                <td class="contentField">Hospital Address</td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel6" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <input id="txtdoagnocenteradd" runat="server" style="width: 98%;" type="text" maxlength="200" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="txtReferredHospital" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td class="contentField">Contact No.<sup>*</sup></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel7" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <input id="txtcontactno" runat="server" style="width: 94%;" type="text" maxlength="10" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="txtReferredHospital" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="contentField" style="width: 25%;">Referred Doctor<sup>*</sup></td>
                <td style="width: 25%;">
                    <input id="txtrefdoctor" runat="server" style="width: 98%;" type="text" maxlength="200" /></td>
                <td class="contentField" style="width: 25%;">Doctor's Registration Number</td>
                <td style="width: 25%;">
                    <input id="txtrefdoctorname" runat="server" style="width: 94%;" type="text" maxlength="200" /></td>
            </tr>

<tr class="contentBack">
<td class="contentField">Referal ID</td>
<td><asp:TextBox ID="TxtReferalId" runat="server" Width="98%" MaxLength="30"></asp:TextBox></td>
<td class="contentField">Referal Remarks</td>
<td><asp:TextBox ID="txtReferrerRemarks" runat="server" Width="98%" MaxLength="500" TextMode="MultiLine"></asp:TextBox></td>
</tr>
<tr style="display:none">
 <td class="gridheader" colspan="4" >
 Patient Medical Details 
 </td>
</tr>
<tr style="display:none">
<td class="contentField">
 Admission Date/Time<sup>*</sup>
</td>
<td>
<input id="txtFromDate" runat="server" style="width:70px" readonly="readonly" type="text" enableviewstate="true" maxlength="10"/><a id="a4" onclick="cal2x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a><div id="Div4" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div> <asp:DropDownList id="ddlhour" runat="server" CssClass="content" >
 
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
 </asp:DropDownList><asp:TextBox ID="TxtMin" MaxLength="2" Text="0" runat="server" onkeypress="return isNumberKey(event)" CssClass="content" width="10%"></asp:TextBox><asp:DropDownList id="ddlampm" runat="server" CssClass="content">
 <asp:ListItem>AM</asp:ListItem>
 <asp:ListItem>PM</asp:ListItem>
 </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NUD1" runat="server" Step="1" TargetControlID="TxtMin" Minimum="0" Maximum="59" Width="39" Tag="1" /> 
 </td>
 <td></td>
 <td></td>
</tr>
<tr class="contentBack" style="display:none">
 <td class="contentField" >
 Diagnosis<sup>*</sup>
 </td>
<td colspan="3" >
 <asp:TextBox ID="txtpdiagnosis1" runat="server" Rows="3" TextMode="MultiLine" Width="98%" MaxLength="200"></asp:TextBox>
</td>
</tr>
<tr>
<td colspan="4" align="center">   
<asp:HiddenField ID="hdnCardNo" runat="server" />
<asp:HiddenField ID="HidTpaid" runat="server" />
<asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="formbutton" Width="120px" OnClick="btnSubmit_Click" OnClientClick="return FinalValidation('Submit');"/>  
&nbsp;
<asp:Button runat="server" ID="BtnUnlock" Text="Unlock" CssClass="formbutton" Visible="false" /> 
</td>
</tr>
</table>
<asp:UpdatePanel id="UpdatePanel5" runat="server" UpdateMode="Conditional">
<contenttemplate> 
<asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
<br />
<br />
<asp:HiddenField ID="hidRefno" runat="server" />
</contenttemplate>
<Triggers>
<asp:PostBackTrigger ControlID="btnSubmit" />
<asp:AsyncPostBackTrigger ControlID="txtReferredHospital" />
</Triggers>
</asp:UpdatePanel>
<ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel5">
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
<div class="header">Saving...</div>
<div class="body">
<img src="../imagesNew/activity.gif" alt="" />
</div>
</div>
</asp:Panel>
</form>
</body>
</html>
