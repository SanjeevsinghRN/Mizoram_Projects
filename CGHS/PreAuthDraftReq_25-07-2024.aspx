<%--<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PreAuthDraftReq.aspx.cs" Inherits="CGHS_PreAuthDraftReq"  ValidateRequest="false"%>--%>
<%@ Page Language="C#" MasterPageFile="~/PPN/MasterPages/TPA/HS_TPA_User.master" AutoEventWireup="true" CodeFile="PreAuthDraftReq.aspx.cs" Inherits="CGHS_PreAuthDraftReq" EnableEventValidation="false" viewStateEncryptionMode ="Never" enableViewStateMac="false"  ValidateRequest="false" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     
    <meta name="viewport" content="width=device-width, initial-scale=1">

<title> Remedinet: PreAuth Request</title>
   <link type="text/css" href="../Content/bootstrap.css" rel="stylesheet" />
    <link type="text/css" href="../Content/Custom.css?v1.1" rel="stylesheet" />

    <script type="text/javascript" src="../Scripts/bootstrap.bundle.min.js"></script>
<%--<link rel="stylesheet" href="../Style.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />--%>
<script type="text/javascript" src="../jquery-1.2.6.js"></script>
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 <script src="../jquery-1.8.2.js"></script>
    <script src="../mfs100.js"></script>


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

function onUpdating(){ 
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = ''; 
var x=400;
var y=document.body.scrollHeight-100;

Sys.UI.DomElement.setLocation(pnlPopup, x, y); 
}
function onUpdated() { 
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


        var quality = 60; //(1 to 100) (recommanded minimum 55)
        var timeout = 10; // seconds (minimum=10(recommanded), maximum=60, unlimited=0 )

       function Capture() {
            try {
                document.getElementById('txtStatus').value = "";
                document.getElementById('imgFinger').src = "data:image/bmp;base64,";
                document.getElementById('txtIsoTemplate').value = "";

                var res = CaptureFinger(quality, timeout);
                if (res.httpStaus) {

                    document.getElementById('txtStatus').value = "ErrorCode: " + res.data.ErrorCode + " ErrorDescription: " + res.data.ErrorDescription;

                    if (res.data.ErrorCode == "0") {
                        document.getElementById('imgFinger').src = "data:image/bmp;base64," + res.data.BitmapData;
                        document.getElementById('txtIsoTemplate').value = res.data.IsoTemplate;

                    }
                }
                else {
                    alert(res.err);
                }
            }
            catch (e) {
                alert(e);
            }
            return false;
        }


    </script>
<script language="javascript" type="text/javascript">
    function allownumbers(e) {
        var a = e.charCode;
        if (a == 0) { return; }
        return ((a >= 48 && a <= 57));
    }


function popupcal(i)
{
var ca = new CalendarPopup("testdiv1");
ca.select(txt,a,'dd/MM/yyyy');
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
function FinalValidation(btntype)
{ 
    var IsValid = true;
$find('MPsave').hide(); 
var now=new Date(); 
now.setDate(now.getDate() + 1);
var date2=now.format("dd/MM/yyyy");
var dt=document.getElementById('<%=txtDateOfBirth.ClientID %>');
var txtage=parseInt(document.getElementById('<%=txtage.ClientID %>').value);
var ddlage=document.getElementById('<%=DDlage.ClientID %>').value;
 
    if (IsValid &&  document.getElementById('<%=TxtTPAID.ClientID %>').value.length != 22) {
        alert("Please Enter URN (22 digit)");
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=TxtTPAID.ClientID %>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=TxtTPAID.ClientID%>").value, "URN");
    }
    if (IsValid && document.getElementById('<%=txtFamilyCardNo.ClientID %>').value.length < 3) 
    {
        alert("Please Enter Family Card No(min 3 chr.)");
        document.getElementById('<%=txtFamilyCardNo.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtFamilyCardNo.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtFamilyCardNo.ClientID%>").value, "Ration Card No./Family Card No");
    }
    if (IsValid && document.getElementById('<%=DdlProvider.ClientID %>').value == "0")
    {
        alert("Please Select Tpa/Payer");
        document.getElementById('<%=DdlProvider.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=txtAadharCardNo.ClientID%>").value, "Aadhar CardNo");
       if (IsValid && document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length != 12) {
           alert("Please Enter 12 digit Aadhar CardNo");
           document.getElementById("<%=txtAadharCardNo.ClientID%>").focus();
            IsValid = false;
        }
    }
    if (IsValid && document.getElementById('<%=ddlFamilyCardType.ClientID %>').value == "0") {
        alert("Please Select Card Type");
        document.getElementById('<%=ddlFamilyCardType.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtEnrolmentTypeDesc.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtEnrolmentTypeDesc.ClientID%>").value, "Enrolled Type ");
    }
    
    if (IsValid && document.getElementById('<%=DDLtpaZone.ClientID %>').value == "0")
    {
        alert("Please Select Zone");
        document.getElementById('<%=DDLtpaZone.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtFamilyHeadName.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtFamilyHeadName.ClientID%>").value, "Family Head Name");
    }
    if (IsValid && document.getElementById('<%=txtPatientName.ClientID %>').value.length < 3) {
        alert("Please Enter Patient Name");
        document.getElementById('<%=txtPatientName.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtPatientName.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPatientName.ClientID%>").value, "Patient Name");
    }
    if (IsValid && document.getElementById('<%=ddlmastercast.ClientID %>').value == "0") {
        alert("Please Select Member Caste/Category");
        document.getElementById('<%=ddlmastercast.ClientID %>').focus();
        IsValid = false;
    }
 
 

    if (IsValid && document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length < 10 && document.getElementById('<%=txtage.ClientID %>').value.length < 1) {
        alert("Please Enter Date Of Birth(DD/MM/YYYY) Or Age(in number)");
        document.getElementById('<%=txtDateOfBirth.ClientID %>').focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length > 0 && isDate1(dt.value) == false) {
        dt.focus();
        IsValid = false;
    }
    if (IsValid && isNaN(parseInt(document.getElementById('<%=txtage.ClientID%>').value)) && document.getElementById('<%=txtage.ClientID %>').value.length > 0) {
        alert("Please Enter Age in Numbers");
        document.getElementById("<%=txtage.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtage.ClientID %>').value.length > 0) {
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
        if ((input.indexOf(str) >= 0) || (input.indexOf(str1) >= 0) || (input.indexOf(str2) >= 0) || (input.indexOf(str3) >= 0)) {
            alert("Invalid Input in Village");
            IsValid = false;
        }
    }
     if (IsValid && document.getElementById('<%=TxtCityTB.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCityTB.ClientID%>").value, "City");
    }
    if (IsValid && document.getElementById('<%=TxtDistrict.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtDistrict.ClientID%>").value, "District");
    }
    if (IsValid && document.getElementById('<%=TxtPostalCodeTB.ClientID%>').value.length != 6) {
        alert("Please Enter 6 digit Postal Code");
        document.getElementById("<%=TxtPostalCodeTB.ClientID%>").focus();
             IsValid = false;
         }
    if (IsValid && document.getElementById('<%=TxtPostalCodeTB.ClientID%>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=TxtPostalCodeTB.ClientID%>").value, "Postal Code");         
    }
    if (IsValid && document.getElementById('<%=TxtState.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtState.ClientID%>").value, "State");
    }
     if (IsValid && document.getElementById('<%=TxtCountryTB.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCountryTB.ClientID%>").value, "Country");
    }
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
        alert("Please Enter 10 digit Mobile No");
        document.getElementById("<%=txtMobileNo.ClientID%>").focus();
            IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtMobileNo.ClientID%>').value.length > 0) {
        IsValid = isNumeric(document.getElementById("<%=txtMobileNo.ClientID%>").value, "Mobile No");
    }
    if (IsValid && document.getElementById('<%=txtMail.ClientID%>').value.length > 0) {
        IsValid = echeck(document.getElementById('<%=txtMail.ClientID%>').value);
    }

    if ((document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length > 0) && (isDate1(document.getElementById('<%=txtCardIssueDate.ClientID%>').value) == false)) {
        document.getElementById("<%=txtCardIssueDate.ClientID%>").focus();
        return false;
    }
    if ((document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length > 0) && (isDate1(document.getElementById('<%=txtDateReportingNWH.ClientID%>').value) == false)) {
        document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
    return false;
}
    if (IsValid && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtDateReportingNWH.ClientID%>').value, date2)) {
        alert("Reporting Date to Hospital Be Less than or equal to Today Date");
        document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
        IsValid = false;
}
    if (IsValid && (document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0) && (isDate1(document.getElementById('<%=txtreferaldate.ClientID%>').value) == false)) {
        document.getElementById("<%=txtreferaldate.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtreferaldate.ClientID%>').value, date2)) {
        alert("Referal Date Should Be Less than or equal to Today Date");
        document.getElementById("<%=txtreferaldate.ClientID%>").focus();
        IsValid = false;
}
    if (IsValid && document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length > 0 && document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtCardIssueDate.ClientID%>').value, document.getElementById('<%=txtreferaldate.ClientID%>').value)) {
        alert("Referal Date should be greater than or equal to Card Issue Date");
        document.getElementById("<%=txtreferaldate.ClientID%>").focus();
        IsValid = false;
}
    if (IsValid && document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length > 0 && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtCardIssueDate.ClientID%>').value, document.getElementById('<%=txtDateReportingNWH.ClientID%>').value)) {
        alert("Reporting Date to Hospital should be greater than or equal to Card Issue Date");
        document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
        IsValid = false;
    }
    if (IsValid && document.getElementById('<%=txtInsurComp.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtInsurComp.ClientID%>").value, "Insurance Company");
    }
    if (IsValid && document.getElementById('<%=txtDateOfBirth.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtDateOfBirth.ClientID%>').value, date2)) {
        alert("Date Of Birth Should Be Less than or equal to Today Date");
        document.getElementById("<%=txtDateOfBirth.ClientID%>").focus();
        IsValid = false;
}
    if (IsValid && document.getElementById('<%=txtreferaldate.ClientID%>').value.length > 0 && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length > 0 && !compareDate(document.getElementById('<%=txtreferaldate.ClientID%>').value, document.getElementById('<%=txtDateReportingNWH.ClientID%>').value)) {
        alert("Reporting Date to Hospital should be greater than or equal to Referal Date");
        document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
        IsValid = false;
    }

    if (IsValid && document.getElementById('<%=txtPatientIPNo.ClientID %>').value.length < 3) {
        alert("Please Enter Patient IP No");
        document.getElementById('<%=txtPatientIPNo.ClientID %>').focus();
        IsValid = false;
}
    if (IsValid && document.getElementById('<%=txtPatientIPNo.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPatientIPNo.ClientID%>").value, "Patient IP No");
    }
    //if (IsValid && document.getElementById('<%=ddlReferrer.ClientID %>').value == "Select Referrer Type")
    //{
    //    alert("Please Select Referrer Type");
    //    document.getElementById('<%=ddlReferrer.ClientID %>').focus();
    //    IsValid = false;
    //}
    if (IsValid && document.getElementById('<%=TxtReferalId.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtReferalId.ClientID%>").value, "Referal ID");
     }
    if (IsValid && document.getElementById('<%=txtAttendeeName.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtAttendeeName.ClientID%>").value, "Attendee Name");
 }
    if (IsValid && document.getElementById('<%=txtReferredHospital.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtReferredHospital.ClientID%>").value, "Referred Hospital");
    }
    if (IsValid && document.getElementById('<%=txtPatinetHCvillage.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPatinetHCvillage.ClientID%>").value, "Patient village");
    }
    if (IsValid && document.getElementById('<%=txtReferrerRemarks.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtReferrerRemarks.ClientID%>").value, "Referal Remarks");
    }
    if (IsValid && document.getElementById('<%=txtUploadFilesRemarks1.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtUploadFilesRemarks1.ClientID%>").value, "Upload Remarks 1");
    }
    if (IsValid && document.getElementById('<%=txtUploadFilesRemarks2.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtUploadFilesRemarks2.ClientID%>").value, "Upload Remarks 2");
    }
// added by karthi 25/06/2015
var uplcnt = 0;
if (document.getElementById('<%=LBFile1.ClientID%>')) {
    uplcnt = parseInt(uplcnt) + 1;
}
if (document.getElementById('<%=LBFile2.ClientID%>')) {
    uplcnt = parseInt(uplcnt) + 1;
}
    if (IsValid && parseInt(uplcnt) == 0 && document.getElementById('<%=fupUploadFiles1.ClientID%>').value.length < 3 && document.getElementById('<%=fupUploadFiles2.ClientID%>').value.length < 3) {
    alert('Please Upload File(s)');
    return false;
}
//Commented by Nithya on 22-04-2014 - Health Camp Checkbox
//if(document.getElementById('<%=ddlReferrer.ClientID %>').value=="Select Referrer Type")
//{
//alert("Please Select Referrer Type");
//document.getElementById('<%=ddlReferrer.ClientID %>').focus();
//return false;
//}
var regexpr=/(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
var control=new Array("<%=fupUploadFiles1.ClientID%>","<%=fupUploadFiles2.ClientID%>");
var flag=true; 
// added by karthi 28/04/2014
var upload_size = '<%=ViewState["upload_size"]%>';
var upload_size_mb = Math.floor(upload_size/1024);
upload_size_mb = Math.floor(upload_size_mb/1024);

for(var i=0;i<2;i++)
{ 
    if (IsValid && document.getElementById(control[i]))
{
    if (IsValid && document.getElementById(control[i]).value.length > 3)
{
if (document.getElementById(control[i]).value.search(regexpr)==-1) 
{
flag=false;
break;
}
// added by karthi 28/04/2014 
if(parseInt(document.getElementById(control[i]).files[0].size )>upload_size)
{
 //alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed ... ');
 alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
 return false;
}
var upload_filelength = '<%=ViewState["upload_filelength"]%>';
        if (parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
            alert('The fileName ' + document.getElementById(control[i]).files[0].name + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload...');
return false;
}
}
}
} 
if(!flag)
{
alert("Only PDF,JPEG and JPG File Format is Allowed");
return false;
}
if(!Remove())
{
return false;
} 
if (!IsValid) {
    return false;
}

if(btntype=="Submit")
{
document.getElementById("<%=btnSubmit.ClientID%>").style.visibility='hidden';
setTimeout("document.getElementById('<%=btnSubmit.ClientID%>').style.visibility='visible'",10000)
}
}
function Remove() 
{
var control=new Array("<%=fupUploadFiles1.ClientID%>","<%=fupUploadFiles2.ClientID%>");
if(document.getElementById(control[0]).value.length>3 && document.getElementById(control[1]).value.length>3)
{
    if (document.getElementById(control[0]).value.toLowerCase() == document.getElementById(control[1]).value.toLowerCase())
{
alert("Uploaded Files Should be With Different Name");
return false;
}
else    
{
return true;
}
}	
else
{
return true;
}

}
function FinalValidationPreviousClaims()
{
if((document.getElementById('<%=txtFamilyCardNo.ClientID %>').value.length<3) || (document.getElementById('<%=TxtTPAID.ClientID %>').value.length != 22))
{
alert("Please Enter URN No (22 chr.) or Family Card No (min 3 chr.)");
document.getElementById('<%=txtFamilyCardNo.ClientID %>').focus();
return false;
}
if(document.getElementById('<%=DdlProvider.ClientID %>').value=="0")
{
alert("Please Select Tpa/Payer");
document.getElementById('<%=DdlProvider.ClientID %>').focus();
return false;
}
}
</script>
<script type="text/javascript" language="javascript">

    function showEnrolmentPopup() {
        $find('MPsave_AadhaarSeeding').hide();

        var etype = document.getElementById('<%=hidEnrolmentType.ClientID %>').value;  
        if (etype == "0" || etype == "6") {
            $find('MPsave').show();
            return false;
        }
        return true;
    }

function Confirmation(btn_name)
{
    var retvalue = true;
    var etype = document.getElementById('<%=hidEnrolmentType.ClientID %>').value;   
    var aaSeeding = document.getElementById('<%=hidAadhaarSeeding.ClientID %>').value;  
    
    if (btn_name == "confirm") {
        retvalue = FinalValidation();
        if (retvalue == false) {
            return false;
        }
    }
    if (btn_name == "confirm" && (aaSeeding == "N")) {
        $find('MPsave_AadhaarSeeding').show();
        return false;
    }

    if(btn_name=="confirm" && (etype == "0" || etype == "6"))
    { 
        $find('MPsave').show(); 
        return false;
    }
    return true;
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
function SetMasterContextKey()
{ 
a=document.getElementById('<%=DdlProvider.ClientID %>').value; 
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
function ShowFieldVisit()
{ 
$find('MPE2').show(); 
return false; 
}

function ValidateAadhaar()
{
if(document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length<3)
{
 alert('Please Enter Patient Aadhaar No');
 document.getElementById("<%=txtAadharCardNo.ClientID%>").focus();
 return false;
}
return true;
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

    </asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPB" Runat="Server">
    

<table width="100%" style="text-align:left;" class="content">
<tr style="width:100%">
<td class="form-header" >
Patient/Member Information </td>
<td class="form-header">
<a runat="server" visible="true" id="a_membsearch" class="btn btn-success btn-sm" href="../Payer/PayerMemberPolicyInfoDetails.aspx" >Member Search</a>&nbsp;
<asp:Button ID="BtnPrev" runat="server" Text="Previous Claims" OnClick="BtnPrev_Click" CssClass="btn btn-success btn-sm" Width="120px" OnClientClick="return FinalValidationPreviousClaims()" />  
&nbsp;
</td>
<td class="form-header" >
<a runat="server" visible="false" id="a_SmartCard" class="btn btn-success btn-sm" href="http://115.249.172.177:8084/TANHINSAPPLET" >Smart Card PreAuth</a>
&nbsp;
</td>
<td class="form-header" >
<asp:HiddenField ID="hidHospCode" runat="server"></asp:HiddenField> 
<asp:CheckBox ID="ckbHC" Checked="false" runat="server" Text="Referred By Health Camp" Enabled="false"/>
&nbsp;
</td>
</tr>
    
<tr id="TR_RefNo" runat="server" visible="false">
<td  colspan="4" class="gridheader">
Ref ID: <asp:Label ID="LBLRefId" runat="server"></asp:Label> 
&nbsp; <asp:Label ID="LblLockedBy" runat="server" Width="48%" ForeColor="red"></asp:Label> 
</td>
</tr> 
    <tr>
        <td class="form-label " style="width: 25%" >URN No<sup>*</sup></td>
        <td class="form-label " style="width: 25%">Ration Card No./Family Card No.<sup>*</sup></td>
        <td class="form-label " style="width: 25%">TPA/Payer<sup>*</sup></td>
        <td class="form-label ">Aadhar Card No ( <font color="red">Optional </font>)</td>
    </tr>
    <tr>
        <td style="width: 25%">
<asp:TextBox id="TxtTPAID" CssClass="form-control" runat="server" style="width: 85%;" maxlength="22" AutoPostBack="true" OnKeyPress="javascript:return allownumbers(event);" OnTextChanged="TxtTPAID_TextChanged"/>
<asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/clicky-hover.gif" ImageAlign ="Bottom" OnClick="btnSrchCardNo_Click"/>
        </td>
         <td  style="width: 25%">
<asp:TextBox id="txtFamilyCardNo" CssClass="form-control"  runat="server" style="width: 85%;" maxlength="50" AutoPostBack="true" OnTextChanged="txtFamilyCardNo_TextChanged"/>
<asp:ImageButton ID="btnSrchCardNo" runat="server" ImageUrl="~/images/clicky-hover.gif" ImageAlign ="Bottom" OnClick="btnSrchCardNo_Click1" />
        </td>
         <td  style="width: 25%">
<asp:UpdatePanel ID="UpdatePanelprovider" UpdateMode="Conditional" runat="server">
<ContentTemplate>
<asp:DropDownList ID="DdlProvider" CssClass="form-control"  runat="server" Width="98%" OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged" AutoPostBack="true">
</asp:DropDownList>
</ContentTemplate>
</asp:UpdatePanel>
        </td  >
         <td  style="width: 25%">
<asp:TextBox ID="txtAadharCardNo" CssClass="form-control"  OnKeyPress="javascript:return allownumbers(event);" runat="server" MaxLength="12" style="width: 98%;" TextMode="Password" readonly onfocus="this.removeAttribute('readonly');"></asp:TextBox> 
        </td>
    </tr>
    <tr>
        <td style="width:25%" class="form-label "><asp:Label ID="Label1" runat="server">Card Type<sup>*</sup></asp:Label></td>
        <td style="width:25%" class="form-label " id="TR_family" runat="server"><asp:Label ID="lblFamilyType" runat="server">Family Type</asp:Label></td>
        <td class="form-label ">Aadhaar Seeding</td>
        <td class="form-label ">PMJAY Flag</td>
    </tr>
    <tr>
        <td id="TR_card" runat="server">
        <asp:UpdatePanel ID="updatepanel_family" runat="server" UpdateMode="Conditional">
<ContentTemplate>
    <asp:DropDownList ID="ddlFamilyCardType" CssClass="form-control"  runat="server" Width="98%" ></asp:DropDownList>
    </ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="DdlProvider" />
</Triggers>
</asp:UpdatePanel>
            </td>
        <td style="width:25%" class="form-label "><asp:DropDownList ID="ddlFamilyType" CssClass="form-control" runat="server" Width="98%" ></asp:DropDownList></td>
        <td class="content" ><asp:Label ID="lblAadhaarSeeding" runat="server" /> 
<input id="hidAadhaarSeeding" type="hidden" runat="server" value="N" />
</td>
        <td class="content"><asp:Label ID="lblPmjayFlag" runat="server" /> 
<input id="hidPmjayFlag" type="hidden" runat="server" value="0" /></td>
    </tr>

    <tr>
<td colspan="2">
<table width="100%" class="content">
<tr>

<td class="form-label ">Enrolled Type
</td>
     <td class="form-label ">Patient IP No.<sup>*</sup></td>
</tr>
    <tr>

<td>
<input id="txtEnrolmentTypeDesc" class="form-control"  type="text" runat="server" maxlength="100" 
        readonly=true />
<input id="hidEnrolmentType" type="hidden" runat="server" value="0" />
</td>
    <td>
<input id="txtPatientIPNo" class="form-control"  style="width: 88%;" type="text" runat="server" maxlength="30" />
    <asp:ImageButton ID="imgipnosearch" runat="server" Visible="false" ImageUrl="~/images/clicky-hover.gif" ImageAlign ="Bottom" OnClick="imgipnosearch_Click" />
</td>
</tr>
</table>
</td>
<td colspan="2" rowspan="3">
 <table>
 <tr>
 <td><asp:Label ID="lblFinger" runat="server" Text = "Select Finger" CssClass="form-label "></asp:Label>
 <asp:DropDownList ID="ddlFingure" runat="server" CssClass="content">
 <asp:ListItem Value="0">UNKNOWN</asp:ListItem>
<asp:ListItem Value="1">LEFT_INDEX</asp:ListItem>
<asp:ListItem Value="2">LEFT_LITTLE</asp:ListItem>
<asp:ListItem Value="3">LEFT_MIDDLE</asp:ListItem>
<asp:ListItem Value="4">LEFT_RING</asp:ListItem>
<asp:ListItem Value="5">LEFT_THUMB</asp:ListItem>
<asp:ListItem Value="6">RIGHT_INDEX</asp:ListItem>
<asp:ListItem Value="7">RIGHT_LITTLE</asp:ListItem>
<asp:ListItem Value="8">RIGHT_MIDDLE</asp:ListItem>
<asp:ListItem Value="9">RIGHT_RING</asp:ListItem>
<asp:ListItem Value="10">RIGHT_THUMB</asp:ListItem>
</asp:DropDownList></td>
 <td><img id="imgFinger" width="100px" height="80px" alt="" /></td>
 <td> <input id="btnCapture" type="submit" value="Capture Biometric"  onclick="return Capture()" class="btn btn-success btn-sm"/> <br /><br />
 <asp:Button ID="BtnValidateAadhaar" runat="server" OnClick="BtnValidateAadhaar_Click" OnClientClick= "return ValidateAadhaar()" Text="Validate Aadhaar" CssClass="btn btn-success btn-sm" style="width:120px"/>
 <%--<input type="TEXT" runat="server" id="txtIsoTemplate" />--%>
 <input runat="server" id="txtIsoTemplate"  type="hidden" />
 <input id="txtStatus" type="hidden" runat="server" style="width: 100%" />
 <input id="hidIsAadhaarValidated" type="hidden" runat="server" value="2" />
 </td>
 </tr></table>
</td>
</tr>
    <tr>
        <td style="width:25%" class="form-label ">Payer Zone / Patient District<sup>*</sup></td>
        <td class="form-label ">Family Head Name</td>
        
    </tr>
    <tr>
        <td style="width:25%">
<asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
<ContentTemplate>
<asp:DropDownList ID="DDLtpaZone" class="form-control"  runat="server" Width="98%"></asp:DropDownList>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="DdlProvider" />
</Triggers>
</asp:UpdatePanel>
</td>
        <td>
<input id="txtFamilyHeadName" class="form-control"  style="width: 95%;" type="text" runat="server" maxlength="100" /></td>
        
    </tr>
<tr>
<td class="form-label ">Relationship with Family Head</td>
        <td class="form-label ">Patient Name<sup>*</sup></td>
    <td class="form-label "> Member Caste/Category<sup>*</sup></td>
    <td class="form-label ">Date of Birth<sup>*</sup> or</td>
</tr>
<tr>
    <td><asp:DropDownList ID="ddlRelationWithHead" class="form-control"  runat="server" Width="95%" /></td>
        <td>
<%--<input id="txtPatientName" style="width: 95%;" type="text" runat="server" maxlength="100" />--%>
<asp:TextBox id="txtPatientName" style="width: 95%;"  class="form-control" runat="server" maxlength="100" AutoPostBack="true" OnTextChanged="txtPatientName_TextChanged"/>
<asp:DropDownList id="ddlDependents" style="width: 95%;" runat="server" Font-Names="LT-ET-Ramya" Font-Size="Large" Visible="false" AutoPostBack="true" OnSelectedIndexChanged="ddlDependents_SelectedIndexChanged"></asp:DropDownList>
<asp:Label ID="lblTamilName" runat="server" Font-Names="LT-ET-Ramya" Font-Size="larger" Visible="false"></asp:Label> 
</td>
    <td><asp:DropDownList ID="ddlmastercast" class="form-control"  runat="server"></asp:DropDownList></td>
    <td> 
    <input id="txtDateOfBirth" runat="server" class="datepicker" maxlength="10" readonly="readonly" style="width:121px" type="text" /></td>
</tr>
<tr>
    <td class="form-label ">Age<sup>*</sup></td>
    <td class="form-label ">Gender<sup>*</sup></td>
    <td class="form-label ">Marital Status</td>
    <td class="form-label ">If Patient Has Child </td>
</tr>
<tr>
<td ><input id="txtage" class="form-control"  type="text" runat="server" maxlength="2" style="width: 31px" />
<asp:DropDownList ID="DDlage" class="form-control"  runat="server" Width="65px">
<asp:ListItem Value="0">Select</asp:ListItem>
<asp:ListItem Value="01">Years</asp:ListItem>
<asp:ListItem Value="02">Months</asp:ListItem>
<asp:ListItem Value="03">Days</asp:ListItem>
</asp:DropDownList></td>
<td>  <asp:DropDownList ID="ddlGender" class="form-control"  runat="server" Width="100px">
<asp:ListItem Value="0">Select</asp:ListItem>
<asp:ListItem Value="M">Male</asp:ListItem>
<asp:ListItem Value="F">Female</asp:ListItem>
<asp:ListItem Value="T">Transgender</asp:ListItem>
</asp:DropDownList>
</td>
    <td><asp:DropDownList ID="ddlMaritalStatus" class="form-control"  runat="server"></asp:DropDownList></td>
    <td><asp:DropDownList ID="ddlIsChild" class="form-control" runat="server" Width="59px">
<asp:ListItem Text="No" Value="0" Selected="True" ></asp:ListItem>
<asp:ListItem Text="Yes" Value="1"></asp:ListItem>
</asp:DropDownList></td>
</tr>
<tr>
<td id="TR_Village_lable" runat="server" visible="false" class="form-label " style="width:25%">Patient Village</td>
    <td class="form-label " style="width:25%">Patient City/Taluk</td>
    <td class="form-label ">Patient District</td>
    <td class="form-label ">Postal Code<sup>*</sup></td>

</tr>
<tr>

<asp:UpdatePanel ID="UpdatePanel15" UpdateMode="Conditional" runat="server">
<ContentTemplate>
</td>

<td style="width:25%"> <asp:TextBox ID="TxtVillage" CssClass="form-control" runat="server" Width="98%" MaxLength="50"></asp:TextBox> 
<ajaxToolkit:AutoCompleteExtender ID="ACEVillage" BehaviorID="ACBVillage" runat="server" MinimumPrefixLength="3"  ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx" TargetControlID="TxtVillage" OnClientItemSelected ="VillageAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBEVillage" runat="server"  TargetControlID="TxtVillage" WatermarkText="Enter Village Name" WatermarkCssClass="watermarked" />
<asp:Label ID="lblVillageLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
</td>

<td style="width:25%"><asp:TextBox ID="TxtCityTB" CssClass="form-control small"  runat="server" Width="98%" MaxLength="20"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACBTaluk" BehaviorID="ACBTaluk" UseContextKey="true" runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx" TargetControlID="TxtCityTB" OnClientItemSelected ="TalukAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk" runat="server" TargetControlID="TxtCityTB" WatermarkText="Enter Taluk Name" WatermarkCssClass="watermarked" />
<asp:Label id="lblTalukLocal" runat="server" Font-Names="LT-ET-Ramya" ></asp:Label>
</td>

</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="DdlProvider" />
</Triggers>
</asp:UpdatePanel>

    <td><asp:TextBox ID="TxtDistrict" CssClass="form-control" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACEDistrict" BehaviorID="ACBDistrict" runat="server" UseContextKey="true" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx" TargetControlID="TxtDistrict" OnClientItemSelected ="DistrictAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict" runat="server" TargetControlID="TxtDistrict" WatermarkText="Enter Patient District" WatermarkCssClass="watermarked" />
<asp:Label id="lblDistrictLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
</td>
    <td><asp:TextBox ID="TxtPostalCodeTB" CssClass="form-control"  runat="server" Width="98%" MaxLength="6"></asp:TextBox></td>
</tr>
<tr>
<td class="form-label ">State</td>
    <td class="form-label ">Country</td>
    <td class="form-label "><asp:Label ID="lblAddress" runat="server" >Address<sup>*</sup></asp:Label></td>

    <td class="form-label ">Mobile No.<sup>*</sup></td>
   
</tr>
<tr>

<td><asp:TextBox ID="TxtState" CssClass="form-control"  runat="server" Width="98%" MaxLength="50"></asp:TextBox></td>

<td><asp:TextBox ID="TxtCountryTB" CssClass="form-control"  runat="server" Width="98%" MaxLength="20"></asp:TextBox></td>
    <td><textarea id="txtAddress" class="form-control"  runat="server"  rows="2" style="width: 98%;" cols="2"></textarea>
        <asp:Label ID="lblAddressLocal" runat="server" CssClass="form-label " Visible="false">Address(Local)</asp:Label>
        <textarea id="txtAddressLocal" runat="server"  rows="2" cols="2" style="font-family:LT-ET-Ramya;width: 98%;"  visible="false"></textarea>
    </td>
    <td><input id="txtMobileNo" class="form-control"  type="text" runat="server" style="width: 98%;" maxlength="10" /></td>
</tr>
<tr>
<td class="form-label ">E-Mail</td>
    <td class="form-label ">Card Issue Date</td>
    <td class="form-label ">Insurance Company</td>
    <td class="form-label ">Reporting Date to Hospital</td>
</tr>
<tr>   

<td><input id="txtMail" runat="server"  class="form-control"  type="text" style="width: 98%;" maxlength="100" /></td>
    <td>

<input id="txtCardIssueDate" runat="server"  style="width: 121px" type="text" enableviewstate="true" readonly="readonly" maxlength="10" />
<a id="anchor1x" onclick="cal2x.select(document.getElementById('<%=txtCardIssueDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
<div id="testdiv2" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()' />

</td>
    <td><asp:TextBox ID="txtInsurComp" CssClass="form-control"  runat="server" style="width: 98%;"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACEInsurComp" BehaviorID="ACBInsurComp" runat="server" MinimumPrefixLength="3" ServiceMethod="GetInsurance" ServicePath="../hComm/InsuranceAffAuto.asmx" TargetControlID="txtInsurComp" OnClientItemSelected ="InsurCompAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACEInsurComp" runat="server"  TargetControlID="txtInsurComp" WatermarkText="Enter Insurance Company" WatermarkCssClass="watermarked" />
<input type="hidden" runat="server" id="HidInsCode" /></td>
    <td><input id="txtDateReportingNWH"  class="form-control" runat="server" style="width: 121px" type="text" enableviewstate="true" readonly="readonly" maxlength="10" />
<a id="a1" onclick="cal2x.select(document.getElementById('<%=txtDateReportingNWH.ClientID%>'),'a1','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
<div id="Div1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()' />
</td>

</tr>
<tr>
<td colspan="4" class="form-header" >Referrer Details</td>
</tr>
    <tr>
        <td class="form-label ">Referrer Type<sup>*</sup></td>
        <td class="form-label ">Referal ID</td>
        <td class="form-label ">Attendee Name</td>
        <td class="form-label ">Date of Referal</td>
    </tr>
<tr>
<td>
<asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
<ContentTemplate><asp:DropDownList ID="ddlReferrer"  CssClass="form-control" runat="server" Width="98%" ></asp:DropDownList>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="DdlProvider" />
</Triggers>
</asp:UpdatePanel></td>

<td><asp:TextBox ID="TxtReferalId"  CssClass="form-control" runat="server" Width="98%" MaxLength="30"></asp:TextBox></td>
    <td><asp:TextBox ID="txtAttendeeName" CssClass="form-control"  runat="server" Width="98%" MaxLength="30" ></asp:TextBox></td>
    <td><input id="txtreferaldate" class="form-control"  runat="server" style="width: 121px" type="text" readonly="readonly" enableviewstate="true" maxlength="10" />
<a id="a3" onclick="cal2x.select(document.getElementById('<%=txtreferaldate.ClientID%>'),'a3','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
<div id="Div3" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff"  /></td>
</tr>
<tr>
<td class="form-label ">Referred Hospital</td>

<td class="form-label ">Patient village</td>
<td class="form-label ">Referal Remarks</td>
</tr>
<tr>
<td><asp:TextBox ID="txtReferredHospital" CssClass="form-control"  runat="server" Width="98%" MaxLength="30"></asp:TextBox></td>

<td><asp:TextBox ID="txtPatinetHCvillage"  CssClass="form-control small"  runat="server" Width="98%" MaxLength="30" ></asp:TextBox></td>
    <td colspan="3"><asp:TextBox ID="txtReferrerRemarks" CssClass="form-control"  runat="server" Width="98%" MaxLength="500" TextMode="MultiLine"></asp:TextBox></td>
</tr>
<tr>


</tr>

<tr>
<td colspan="2" class="form-header" >Upload Files/Reports/ID/Scanned details 
    <asp:Label ID="lblupl_1" runat="server"></asp:Label></td>
<td colspan="2" class="form-header" >Remarks</td>
</tr>
<tr>
<td colspan="2"> <asp:FileUpload ID="fupUploadFiles1" runat="server" CssClass="form-control small" /><asp:LinkButton ID="LBFile1" runat="server"  Visible="false" OnClick="LBFile1_Click" ></asp:LinkButton></td>
<td colspan="2"><asp:TextBox ID="txtUploadFilesRemarks1" CssClass="form-control"  runat="server" Width="98%" MaxLength="500" TextMode="MultiLine"></asp:TextBox></td>
</tr>
<tr>
<td colspan="2"> <asp:FileUpload ID="fupUploadFiles2" CssClass="form-control small" runat="server" /> <asp:LinkButton ID="LBFile2" runat="server" Visible="false" OnClick="LBFile2_Click" ></asp:LinkButton></td>
<td colspan="2"><asp:TextBox ID="txtUploadFilesRemarks2" CssClass="form-control"  runat="server" Width="98%" MaxLength="500" TextMode="MultiLine"></asp:TextBox></td>
</tr>

<tr>
<td colspan="4" align="center">   
<asp:HiddenField ID="hdnCardNo" runat="server" />
<asp:HiddenField ID="HidTpaid" runat="server" />
<asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClientClick="return Confirmation('confirm');" CssClass="btn btn-success btn-sm" Width="120px" OnClick="BtnSaveYes_Click" />  
&nbsp;
<asp:Button runat="server" ID="BtnUnlock" Text="Unlock" CssClass="btn btn-success btn-sm" Visible="false" OnClick="BtnUnlock_Click" /> 
</td>
</tr>
</table>

<%-- Added by Nithya: Health Camp Popup On 22-04-2014--%>
 <asp:Panel ID="PanelHCReferral" runat="server" Style="display:none; width:700px;" CssClass="modalPopup"> 
 <div class="headerContent"> 
 Health Camp Referral Details
 </div> 
 <br />
 <asp:GridView ID="GV_HCdetails" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center"
 AutoGenerateColumns="False"  DataKeyNames="HEALTHCAMP_REFFERDATTENDI_SLNO" OnRowCommand="GV_HCdetails_RowCommand">
 <HeaderStyle CssClass="gridheader1" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns>
 <asp:TemplateField HeaderText="Select" HeaderStyle-Width="10%"> 
 <ItemTemplate >
 <asp:LinkButton ID="lnkDownload" runat="server" CommandName="Select" CommandArgument='<%# Eval("HEALTHCAMP_REFFERDATTENDI_SLNO")%>' Text="Select" ></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField> 
 <asp:BoundField DataField="HealthcampID" HeaderText="Health camp Ref ID" />
 <asp:BoundField DataField="CARD_NO" HeaderText="Card No" />
 <asp:BoundField DataField="TPA_ID" HeaderText="URN" />
 <asp:BoundField DataField="ATTENDENAME" HeaderText="Attendee Name" />
 <asp:BoundField DataField="HEALTH_CAMP_TYPE" HeaderText="Referral Type" /> 
 <asp:BoundField DataField="HEALTHCAMPREFERRALDATE" HeaderText="Date of Referral" /> 
 <asp:BoundField DataField="REFERRED_HOSP" HeaderText="Referred Hospital" />
 <asp:BoundField DataField="VILLAGE" HeaderText="Patient village" /> 
 </Columns>
 </asp:GridView>
  <br/>
 <input type="hidden" id="Hidden2" runat="server" />
 <div style="text-align: center;"> 
 <asp:Button Text="Cancel" runat="server" ID="BtnCancel1" CssClass="btn btn-success btn-sm" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="Hidden2" BehaviorID="MPE3"  RepositionMode="None" 
 PopupControlID="PanelHCReferral" CancelControlID="BtnCancel1" PopupDragHandleControlID="PanelHCReferral" /> 
 <%--  End--%>

     <asp:Panel ID="pnlEnrolment" runat="server" Style="display: none;width: 300px;" CssClass="modalPopup">
        <div class="headerContent1">
            Enrolment Type
        </div>
        <br />
        <span class="form-label ">Enrolment Type is not available. Do you want to proceed?</span>        
        <div style="text-align: center;">
            <asp:Button Text="Yes" runat="server" ID="btnEnrolmentYes" CssClass="btn btn-success btn-sm" OnClick="BtnEnrolmentYes_Click" />
            &nbsp;
            <asp:Button Text="No" runat="server" ID="btnEnrolmentNo" CssClass="btn btn-success btn-sm" OnClick="BtnEnrolmentNo_Click"/>
            <asp:Button Text="Cancel" runat="server" ID="btnEnrolmentCancel" CssClass="btn btn-success btn-sm" style="display:none" />             
            <input type="hidden" id="Hidden1" runat="server" />            
        </div>
    </asp:Panel>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupEnrolmentType" runat="server" BackgroundCssClass="modalBackground"
        TargetControlID="Hidden1" BehaviorID="MPE4" RepositionMode="None"
        PopupControlID="pnlEnrolment" CancelControlID="btnEnrolmentCancel" PopupDragHandleControlID="pnlEnrolment" />

    <asp:Panel ID="pnlEnrolmentSave" runat="server" Style="display: none;width: 300px;" CssClass="modalPopup">
        <div class="headerContent1">
            Enrolment Type
        </div>
        <br />
        <span class="form-label ">Enrolment Type is not available. Do you want to save?</span>        
        <div style="text-align: center;">
            <asp:Button Text="Yes" runat="server" ID="btnSaveYes" CssClass="btn btn-success btn-sm"   OnClick="BtnSaveYes_Click" />
            &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo" CssClass="btn btn-success btn-sm" OnClick="BtnSaveNo_Click"/>  
            <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel" CssClass="btn btn-success btn-sm" style="display:none" />             
            <input type="hidden" id="Hidden3" runat="server" />
        </div>
    </asp:Panel>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave" runat="server" BackgroundCssClass="modalBackground"
        TargetControlID="Hidden3" BehaviorID="MPsave" RepositionMode="None"
        PopupControlID="pnlEnrolmentSave" CancelControlID="btnSaveCancel" PopupDragHandleControlID="pnlEnrolmentSave" />

     <asp:Panel ID="pnlAadhaarSeeding" runat="server" Style="display: none;width: 300px;" CssClass="modalPopup">
        <div class="headerContent1">
            Aadhaar Seeding
        </div>
        <br />
        <span class="form-label ">Aadhaar Seeding is not available. Do you want to proceed?</span>        
        <div style="text-align: center;">
            <asp:Button Text="Yes" runat="server" ID="btnAadhaarSeedingYes" CssClass="btn btn-success btn-sm" OnClick="btnAadhaarSeedingYes_Click" />
            &nbsp;
            <asp:Button Text="No" runat="server" ID="btnAadhaarSeedingNo" CssClass="btn btn-success btn-sm" OnClick="btnAadhaarSeedingNo_Click"/>
            <asp:Button Text="Cancel" runat="server" ID="btnAadhaarSeedingCancel" CssClass="btn btn-success btn-sm" style="display:none" />             
            <input type="hidden" id="Hidden4" runat="server" />            
        </div>
    </asp:Panel>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupAadhaarSeeding" runat="server" BackgroundCssClass="modalBackground"
        TargetControlID="Hidden4" BehaviorID="MPE5" RepositionMode="None"
        PopupControlID="pnlAadhaarSeeding" CancelControlID="btnAadhaarSeedingCancel" PopupDragHandleControlID="pnlAadhaarSeeding" />

    <asp:Panel ID="pnlAadhaarSeedingSave" runat="server" Style="display: none;width: 300px;" CssClass="modalPopup">
        <div class="headerContent1">
            Aadhaar Seeding
        </div>
        <br />
        <span class="form-label ">Aadhaar Seeding is not available. Do you want to save?</span>        
        <div style="text-align: center;">
            <asp:Button Text="Yes" runat="server" ID="btnSaveYes_AadhaarSeeding" CssClass="btn btn-success btn-sm" OnClientClick="return showEnrolmentPopup()" OnClick="btnSaveYes_AadhaarSeeding_Click" />
            &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo_AadhaarSeeding" CssClass="btn btn-success btn-sm" OnClick="btnSaveNo_AadhaarSeeding_Click"/>  
            <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel_AadhaarSeeding" CssClass="btn btn-success btn-sm" style="display:none" />             
            <input type="hidden" id="Hidden5" runat="server" />
        </div>
    </asp:Panel>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave_AadhaarSeeding" runat="server" BackgroundCssClass="modalBackground"
        TargetControlID="Hidden5" BehaviorID="MPsave_AadhaarSeeding" RepositionMode="None"
        PopupControlID="pnlAadhaarSeedingSave" CancelControlID="btnSaveCancel_AadhaarSeeding" PopupDragHandleControlID="pnlAadhaarSeedingSave" />

<asp:UpdatePanel id="UpdatePanel5" runat="server" UpdateMode="Conditional">
<contenttemplate> 
<asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
<br />
<br />
<asp:HiddenField ID="hidRefno" runat="server" />
</contenttemplate>
<Triggers>
<asp:asyncPostBackTrigger ControlID="DdlProvider" /> 
<asp:PostBackTrigger ControlID="btnSubmit" />
<asp:PostBackTrigger ControlID="BtnValidateAadhaar" />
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

 </asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="CPF" Runat="Server">
</asp:Content>
