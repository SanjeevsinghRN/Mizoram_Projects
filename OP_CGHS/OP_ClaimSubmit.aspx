<%@ Page Language="C#" AutoEventWireup="true" CodeFile="OP_ClaimSubmit.aspx.cs" Inherits="OP_CGHS_OP_ClaimSubmit" 
EnableEventValidation="false"%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title>MSHCS : PreAuth Request</title>
<link rel="stylesheet" href="../Style.css" type="text/css" />
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" src="../jquery-1.2.6.js"></script>
<script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../ClaimTPA.js"></script>
<script type="text/javascript" language="javascript">
function onUpdating()
{ 
var pnlPopup = $get('<%= this.pnlPopup.ClientID %>'); 
pnlPopup.style.display = ''; 
var x=400;
var y=document.body.scrollHeight-100;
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

function Confirmation(btn_name)
{    
    var etype=document.getElementById('<%=hidEnrolmentType.ClientID %>').value;     
    if(btn_name=="confirm" && (etype == "0" || etype == "6"))
    { 
        $find('MPsave').show(); 
        return false;
    }
    //return true;
}
function FinalValidate(btntype)
{
    //$find('MPsave').hide(); 
    
    if (document.getElementById("<%=txtFamilyCardNo.ClientID%>").value.length < 1) {
        alert("Please Enter Family Card No");
        document.getElementById("<%=txtFamilyCardNo.ClientID%>").focus();
        return false;
    }
    if (document.getElementById('<%=DdlProvider.ClientID %>').value == "0") {
        alert("Please Select Tpa/Payer");
        document.getElementById('<%=DdlProvider.ClientID %>').focus();
        return false;
    }
    if (document.getElementById('<%=DDLtpaZone.ClientID %>').value == "0") {
        alert("Please Select Payer Zone");
        document.getElementById('<%=DDLtpaZone.ClientID %>').focus();
        return false;
    }
    if (document.getElementById("<%=txtPatientName.ClientID%>").value.length < 1) {
        alert("Please Enter Patient Name");
        document.getElementById("<%=txtPatientName.ClientID%>").focus();
        return false;
    }
    if (document.getElementById('<%=txtPatientName.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtPatientName.ClientID%>").value, "Patient Name")) {
            return false;
        }
    }
    if (document.getElementById("<%=txtDateOfBirth.ClientID%>").value.length < 10 && document.getElementById("<%=txtage.ClientID%>").value.length < 1) {
        alert("Please Enter Date Of Birth(DD/MM/YYYY) or Age(in num)");
        document.getElementById("<%=txtDateOfBirth.ClientID%>").focus();
        return false;
    }
    if (document.getElementById('<%=txtage.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txtage.ClientID%>").value, "Patient Age")) {
            return false;
        }
    }
    if (document.getElementById("<%=TxtPostalCodeTB.ClientID%>").value.length < 6) {
        alert("Please Enter Postal Code(6 digit)");
        document.getElementById("<%=TxtPostalCodeTB.ClientID%>").focus();
        return false;
    }
    if (document.getElementById('<%=TxtPostalCodeTB.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=TxtPostalCodeTB.ClientID%>").value, "Postal Code(6 digit)")) {
             return false;
         }
    }
    if (document.getElementById("<%=txtAddress.ClientID%>").value.length < 1) {
        alert("Please Enter tAddress");
        document.getElementById("<%=txtAddress.ClientID%>").focus();
        return false;
    }
    if (document.getElementById('<%=txtAddress.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtAddress.ClientID%>").value, "Address")) {
            return false;
        }
    }
    if (document.getElementById("<%=txtMobileNo.ClientID%>").value.length < 10) {
        alert("Please Enter MobileNo");
        document.getElementById("<%=txtMobileNo.ClientID%>").focus();
        return false;
    }
    if (document.getElementById('<%=txtMobileNo.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txtMobileNo.ClientID%>").value, "MobileNo")) {
            return false;
        }
    }
    if (document.getElementById("<%=txtPatientIPNo.ClientID%>").value.length < 3) {
        alert("Please Enter Patient IP No");
        document.getElementById("<%=txtPatientIPNo.ClientID%>").focus();
        return false;
    }
    if (document.getElementById('<%=ddlReferrer.ClientID %>').value == "Select Referrer Type") {
        alert("Please Select Referrer Type");
        document.getElementById('<%=ddlReferrer.ClientID %>').focus();
        return false;
    }
    if (document.getElementById("<%=txtCCWD.ClientID%>").value.length < 3) {
        alert("Please Enter Complaints with Duration");
        document.getElementById("<%=txtCCWD.ClientID%>").focus();
        return false;
    }
    if (document.getElementById("<%=txtPHOPA.ClientID%>").value.length < 3) {
        alert("Please Enter Past History of Present Ailment");
        document.getElementById("<%=txtPHOPA.ClientID%>").focus();
        return false;
    }
    if (document.getElementById("<%=txtRevFiendings.ClientID%>").value.length < 3) {
        alert("Please Enter Relevant Findings");
        document.getElementById("<%=txtRevFiendings.ClientID%>").focus();
        return false;
    }
    if (document.getElementById("<%=txtdiagnosis.ClientID%>").value.length < 3) {
        alert("Please Enter Diagnosis");
        document.getElementById("<%=txtdiagnosis.ClientID%>").focus();
        return false;
    }
    if (document.getElementById("<%=txtTreatmentCost.ClientID%>").value.length < 1) {
        alert("Please Enter Claim Request Amount/Bill Amount in Numbers");
        document.getElementById("<%=txtTreatmentCost.ClientID%>").focus();
        return false;
    }
    if (document.getElementById('<%=txtTreatmentCost.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txtTreatmentCost.ClientID%>").value, "Claim Request Amount/Bill Amount in Numbers")) {
             return false;
         }
     }
    if (document.getElementById("<%=TxtPackage.ClientID%>").value != 'Enter at least 3 Character of Package Name') {
        if (document.getElementById("<%=TxtPackage.ClientID%>").value.length < 4) {
            alert("Please Enter Alleast One Package");
            document.getElementById("<%=TxtPackage.ClientID%>").focus();
            return false;
        }
    }
    if (document.getElementById("<%=txttcost.ClientID%>").value.length < 1) {
        alert("Please Enter Treatment Cost");
        document.getElementById("<%=txttcost.ClientID%>").focus();
        return false;
    }
    if (document.getElementById('<%=txttcost.ClientID%>').value.length > 0) {
        if (!isNumeric(document.getElementById("<%=txttcost.ClientID%>").value, "Treatment Cost")) {
            return false;
        }
    }

    //show popup
    if (Confirmation('confirm') == false) {
        return false;
    }

    return true;
}
    </script>

    <script type="text/javascript" language="javascript">
document.write(getCalendarStyles());
    </script>

    <script type="text/javascript" language="javascript" id="Script1">
var cal1x = new CalendarPopup("testdiv1");
    </script>

    <script language="javascript" type="text/javascript">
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
alert("Please Enter Valid Email ID !!")
document.getElementById(emailtxt).focus();
return false;
}
} 
}
function FinalValidation(btntype)
{
 var now=new Date(); 
 now.setDate(now.getDate() + 1);
 var date2=now.format("dd/MM/yyyy");
 var dt=document.getElementById('<%=txtDateOfBirth.ClientID %>');
 var txtage=parseInt(document.getElementById('<%=txtage.ClientID %>').value);
 var ddlage=document.getElementById('<%=DDlage.ClientID %>').value;
 
 if(document.getElementById('<%=TxtTPAID.ClientID %>').value.length<3)
 {
 alert("Please Enter URN(min 3 chr.) !!");
 document.getElementById('<%=TxtTPAID.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=txtFamilyCardNo.ClientID %>').value.length<3)
 {
 alert("Please Enter Family Card No(min 3 chr.) !!");
 document.getElementById('<%=txtFamilyCardNo.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=DdlProvider.ClientID %>').value=="0")
 {
 alert("Please Select Tpa/Payer !!");
 document.getElementById('<%=DdlProvider.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=DDLtpaZone.ClientID %>').value=="0")
 {
 alert("Please Select Zone !!");
 document.getElementById('<%=DDLtpaZone.ClientID %>').focus();
 return false;
 }
     // Karthick Aadhar Card No on 09/04/2015
    if(document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length>0)
    { 
        if(isNaN(parseInt(document.getElementById('<%=txtAadharCardNo.ClientID%>').value)))
        {
            alert("Please Enter Aadhar CardNo in Numbers !!");
            document.getElementById("<%=txtAadharCardNo.ClientID%>").focus();
            return false;
        }
        else if(parseInt(document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length) != 12)
        {
            alert("Please Enter 12 digit Aadhar CardNo !!");
            document.getElementById("<%=txtAadharCardNo.ClientID%>").focus();
            return false;
        }
    }
 if(document.getElementById('<%=ddlFamilyCardType.ClientID %>').value=="0")
 {
 alert("Please Select Card Type !!");
 document.getElementById('<%=ddlFamilyCardType.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=txtPatientName.ClientID %>').value.length<3)
 {
 alert("Please Enter Patient Name !!");
 document.getElementById('<%=txtPatientName.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=ddlmastercast.ClientID %>').value=="0")
 {
 alert("Please Select Member Caste/Category !!");
 document.getElementById('<%=ddlmastercast.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length<10 && document.getElementById('<%=txtage.ClientID %>').value.length <1)
 {
 alert("Please Enter Date Of Birth(DD/MM/YYYY) Or Age(in number)!!");
 document.getElementById('<%=txtDateOfBirth.ClientID %>').focus();
 return false;
 }
 if (document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length >0 && isDate1(dt.value)==false)
 {
	 dt.focus();
	 return false;
 }
 if(isNaN(parseInt(document.getElementById('<%=txtage.ClientID%>').value)) && document.getElementById('<%=txtage.ClientID %>').value.length>0)
 {
 alert("Please Enter Age in Numbers !!");
 document.getElementById("<%=txtage.ClientID%>").focus();
 return false;
 }
 
 if(document.getElementById('<%=TxtPostalCodeTB.ClientID %>').value.length !=6)
 {
 alert("Please Enter Postal Code(6 digit)!!");
 document.getElementById('<%=TxtPostalCodeTB.ClientID %>').focus();
 return false;
 } 
 if(isNaN(parseInt(document.getElementById('<%=TxtPostalCodeTB.ClientID%>').value)))
 {
 alert("Please Enter Postal Code in Numbers !!");
 document.getElementById("<%=TxtPostalCodeTB.ClientID%>").focus();
 return false;
 }
 if(document.getElementById('<%=txtAddress.ClientID %>').value.length<3)
 {
 alert("Please Enter Address !!");
 document.getElementById('<%=txtAddress.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=txtMobileNo.ClientID %>').value.length<10)
 {
 alert("Please Enter moblie No(10 digit)!!");
 document.getElementById('<%=txtMobileNo.ClientID %>').focus();
 return false;
 } 
 if(isNaN(parseInt(document.getElementById('<%=txtMobileNo.ClientID%>').value)))
 {
 alert("Please Enter Mobile No. in Numbers !!");
 document.getElementById("<%=txtMobileNo.ClientID%>").focus();
 return false;
 }
 if(document.getElementById('<%=txtMobileNo.ClientID %>').value.length<10)
 {
 alert("Please Enter moblie No(10 digit)!!");
 document.getElementById('<%=txtMobileNo.ClientID %>').focus();
 return false;
 } 
 if(isNaN(parseInt(document.getElementById('<%=txtMobileNo.ClientID%>').value)))
 {
 alert("Please Enter Mobile No. in Numbers !!");
 document.getElementById("<%=txtMobileNo.ClientID%>").focus();
 return false;
 }
 if((document.getElementById('<%=txtMail.ClientID%>').value.length>0)&&(EmailValidCheck('txtMail')==false))
 {
  return false;
 }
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
 if(document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length>0 && !compareDate(document.getElementById('<%=txtDateReportingNWH.ClientID%>').value,date2)) 
  {
   alert("Reporting Date to Hospital Be Less than or equal to Today Date !!"); 
   document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
    return false;
  }
 if((document.getElementById('<%=txtreferaldate.ClientID%>').value.length>0)&&(isDate1(document.getElementById('<%=txtreferaldate.ClientID%>').value)==false))
 {
  document.getElementById("<%=txtreferaldate.ClientID%>").focus();
  return false;
 }
 if(document.getElementById('<%=txtreferaldate.ClientID%>').value.length>0 && !compareDate(document.getElementById('<%=txtreferaldate.ClientID%>').value,date2)) 
  {
   alert("Referal Date Should Be Less than or equal to Today Date !!"); 
   document.getElementById("<%=txtreferaldate.ClientID%>").focus();
    return false;
  }
if(document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length>0 && document.getElementById('<%=txtreferaldate.ClientID%>').value.length>0 && !compareDate(document.getElementById('<%=txtCardIssueDate.ClientID%>').value,document.getElementById('<%=txtreferaldate.ClientID%>').value) )
{
   alert("Referal Date should be greater than or equal to Card Issue Date"); 
   document.getElementById("<%=txtreferaldate.ClientID%>").focus();
    return false;
}
if(document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length>0 && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length>0 && !compareDate(document.getElementById('<%=txtCardIssueDate.ClientID%>').value,document.getElementById('<%=txtDateReportingNWH.ClientID%>').value))
{
   alert("Reporting Date to Hospital should be greater than or equal to Card Issue Date"); 
   document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
    return false;
}
 if(document.getElementById('<%=txtDateOfBirth.ClientID%>').value.length>0 && !compareDate(document.getElementById('<%=txtDateOfBirth.ClientID%>').value,date2)) 
  {
  alert("Date Of Birth Should Be Less than or equal to Today Date !!"); 
  document.getElementById("<%=txtDateOfBirth.ClientID%>").focus();
  return false;
  }
if(document.getElementById('<%=txtreferaldate.ClientID%>').value.length>0 && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length>0 && !compareDate(document.getElementById('<%=txtreferaldate.ClientID%>').value,document.getElementById('<%=txtDateReportingNWH.ClientID%>').value))
{
   alert("Reporting Date to Hospital should be greater than or equal to Referal Date"); 
   document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
    return false;
}
 if(document.getElementById('<%=txtPatientIPNo.ClientID %>').value.length<3)
 {
 alert("Please Enter Patient IP No !!");
 document.getElementById('<%=txtPatientIPNo.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=ddlReferrer.ClientID %>').value=="Select Referrer Type")
 {
 alert("Please Select Referrer Type !!");
 document.getElementById('<%=ddlReferrer.ClientID %>').focus();
 return false;
 }
 //var regexpr=/(.JPG|.JPEG|.PDF|.DOC|.jpeg|.jpg|.pdf|.doc)$/;
 var regexpr=/(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
 var control=new Array("<%=fupUploadFiles1.ClientID%>","<%=fupUploadFiles2.ClientID%>");
 var flag=true; 
 // added by karthi 28/04/2014
var upload_size = '<%=ViewState["upload_size"]%>';
var upload_size_mb = Math.floor(upload_size/1024);
upload_size_mb = Math.floor(upload_size_mb/1024);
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
       // added by karthi 28/04/2014 
            if(parseInt(document.getElementById(control[i]).files[0].size )>upload_size)
            {
             alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
             return false;
             break;
            }
			var upload_filelength = '<%=ViewState["upload_filelength"]%>';
			if (parseInt(document.getElementById(control[i]).value.length) > upload_filelength) {
            	alert('The fileName ' + document.getElementById(control[i]).value + ' length should be less than or equal to ' + upload_filelength +'. Please rename and upload... !!');
            	return false;
           	}
    } 
     if(!flag)
     {
         alert("Only PDF, JPEG and JPG File Format is Allowed !!");
         return false;
     }
      if(!Remove())
     {
      return false;
     } 
     
     
     //ADED BY KARRTHI 28/04/2014
 var regexpr=/(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
// var flag=true; 
 var control=new Array("<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>","<%=File5.ClientID%>","<%=File6.ClientID%>","<%=File7.ClientID%>","<%=File8.ClientID%>");
// added by karthi 28/04/2014
var upload_size = '<%=ViewState["upload_size"]%>';
var upload_size_mb = Math.floor(upload_size/1024);
upload_size_mb = Math.floor(upload_size_mb/1024);

 for(i=0;i<7;i++)
 { 
 if(document.getElementById(control[i]))
 {
 if(document.getElementById(control[i]).value.length>3)
 {
 if (document.getElementById(control[i]).value.search(regexpr)==-1) 
 {
     alert("Only pdf, jpg and jpeg File Format is Allowed !!");
return false;
 }
  // added by karthi 28/04/2014 
            if(parseInt(document.getElementById(control[i]).files[0].size )>upload_size)
            {
             alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
             return false;
             break;
            }
 }
var upload_filelength = '<%=ViewState["upload_filelength"]%>';
if (parseInt(document.getElementById(control[i]).value.length) > upload_filelength) {
	alert('The fileName ' + document.getElementById(control[i]).value + ' length should be less than or equal to ' + upload_filelength +'. Please rename and upload... !!');
	return false;
 }
 } 
 } 
 
  //ADED BY KARRTHI 28/04/2014
    var regexpr1 = /(.AVI|.FLV|.3GP|.MP4|.WMV|.MKV|.MPG|.avi|.flv|.3gp|.mp4|.wmv|.mkv|.mpg)$/;
// var flag=true; 
 var control1=new Array("<%=File4.ClientID%>");

    // added by karthi 28/04/2014
var vid_upload_size = '<%=ViewState["vid_upload_size"]%>';
var vid_upload_size_mb = Math.floor(vid_upload_size/1024);
vid_upload_size_mb = Math.floor(vid_upload_size_mb/1024);

 for(i=0;i<1;i++)
 { 
 if(document.getElementById(control1[i]))
 {
 if(document.getElementById(control1[i]).value.length>3)
 {
 if (document.getElementById(control1[i]).value.search(regexpr1)==-1) 
 {
     alert("Only avi, flv, wmv, mp4, mkv, mpg and 3gp File Format is Allowed ");
return false;
 break;
 }
  // added by karthi 28/04/2014 
            if(parseInt(document.getElementById(control1[i]).files[0].size )>vid_upload_size)
            {
             alert('Upload File With Size More Than ' + vid_upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control1[i]).value + ' ');
             return false;
             break;
            }
 }
var upload_filelength = '<%=ViewState["upload_filelength"]%>';
if (parseInt(document.getElementById(control1[i]).value.length) > upload_filelength) {
	alert('The fileName ' + document.getElementById(control1[i]).value + ' length should be less than or equal to ' + upload_filelength +'. Please rename and upload... !!');
	return false;
 }
 } 
 } 
 
 
     
     
 if(btntype=="Submit")
 {
 document.getElementById("<%=btnSubmit.ClientID%>").style.visibility='hidden';
 setTimeout("document.getElementById('<%=btnSubmit.ClientID%>').style.visibility='visible'",10000)
 }
 }
 function Remove() 
 {
//added by Karthick on 25-06-2015 - file upload validation same file name
     var control = new Array("<%=fupUploadFiles1.ClientID%>", "<%=fupUploadFiles2.ClientID%>", "<%=File1.ClientID%>", "<%=File2.ClientID%>", "<%=File3.ClientID%>", "<%=File5.ClientID%>", "<%=File6.ClientID%>", "<%=File7.ClientID%>", "<%=File8.ClientID%>");
	 var x = 0;
     var y = 0;
    for (x = 0; x < 9; x++) {
    for (y = 0; y < 9; y++) {
        if (document.getElementById(control[x]).value.length > 3 && document.getElementById(control[y]).value.length > 3) {
            if (x != y) {
                if (document.getElementById(control[x]).value.toLowerCase() == document.getElementById(control[y]).value.toLowerCase()) {
                    alert("Uploaded Filename  " + document.getElementById(control[x]).value + " is Duplicated,, Please check the File !!");
                    return false;
                }
            }
        }
    }}
	return true;
 }
 function compareDatewithEqual(fromDate,toDate)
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
        if(parseInt(day1,10)<parseInt(day2,10))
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
    </script>

    <script type="text/javascript" language="javascript">
function PreauthFinalValidation()
{
var now=new Date(); 
 now.setDate(now.getDate());
 var date2=now.format("dd/MM/yyyy");
 var dt=document.getElementById('<%=txtDateOfBirth.ClientID %>');
 var txtage=parseInt(document.getElementById('<%=txtage.ClientID %>').value);
 var ddlage=document.getElementById('<%=DDlage.ClientID %>').value;
 
 if(document.getElementById('<%=txtFamilyCardNo.ClientID %>').value.length<3)
 {
 alert("Please Enter Family Card No(min 3 chr.) !!");
 document.getElementById('<%=txtFamilyCardNo.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=DdlProvider.ClientID %>').value=="0")
 {
 alert("Please Select Tpa/Payer !!");
 document.getElementById('<%=DdlProvider.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=DDLtpaZone.ClientID %>').value=="0")
 {
 alert("Please Select Zone !!");
 document.getElementById('<%=DDLtpaZone.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=txtPatientName.ClientID %>').value.length<3)
 {
 alert("Please Enter Patient Name !!");
 document.getElementById('<%=txtPatientName.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length<10 && document.getElementById('<%=txtage.ClientID %>').value.length <1)
 {
 alert("Please Enter Date Of Birth(DD/MM/YYYY) Or Age(in number)!!");
 document.getElementById('<%=txtDateOfBirth.ClientID %>').focus();
 return false;
 }
 if (document.getElementById('<%=txtDateOfBirth.ClientID %>').value.length >0 && isDate1(dt.value)==false)
 {
	 dt.focus();
	 return false;
 }
 if(isNaN(parseInt(document.getElementById('<%=txtage.ClientID%>').value)) && document.getElementById('<%=txtage.ClientID %>').value.length>0)
 {
 alert("Please Enter Age in Numbers !!");
 document.getElementById("<%=txtage.ClientID%>").focus();
 return false;
 }
if (document.getElementById('<%=txtage.ClientID %>').value.length>0 && document.getElementById('<%=DDlage.ClientID %>').value == "00") {
        alert("Please Select Age (years/months/days)");
        document.getElementById('<%=DDlage.ClientID %>').focus();
        return false;
}
if (document.getElementById('<%=ddlGender.ClientID %>').value == "0") {
        alert("Please Select Gender");
        document.getElementById('<%=ddlGender.ClientID %>').focus();
        return false;
}
 if(document.getElementById('<%=TxtPostalCodeTB.ClientID %>').value.length !=6)
 {
 alert("Please Enter Postal Code(6 digit)!!");
 document.getElementById('<%=TxtPostalCodeTB.ClientID %>').focus();
 return false;
 } 
 if(isNaN(parseInt(document.getElementById('<%=TxtPostalCodeTB.ClientID%>').value)))
 {
 alert("Please Enter Postal Code in Numbers !!");
 document.getElementById("<%=TxtPostalCodeTB.ClientID%>").focus();
 return false;
 }
 if(document.getElementById('<%=txtAddress.ClientID %>').value.length<3)
 {
 alert("Please Enter Address !!");
 document.getElementById('<%=txtAddress.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=txtMobileNo.ClientID %>').value.length<10)
 {
 alert("Please Enter moblie No(10 digit)!!");
 document.getElementById('<%=txtMobileNo.ClientID %>').focus();
 return false;
 } 
 if(isNaN(parseInt(document.getElementById('<%=txtMobileNo.ClientID%>').value)))
 {
 alert("Please Enter Mobile No. in Numbers !!");
 document.getElementById("<%=txtMobileNo.ClientID%>").focus();
 return false;
 }
 if(document.getElementById('<%=txtMobileNo.ClientID %>').value.length<10)
 {
 alert("Please Enter moblie No(10 digit)!!");
 document.getElementById('<%=txtMobileNo.ClientID %>').focus();
 return false;
 } 
 if(isNaN(parseInt(document.getElementById('<%=txtMobileNo.ClientID%>').value)))
 {
 alert("Please Enter Mobile No. in Numbers !!");
 document.getElementById("<%=txtMobileNo.ClientID%>").focus();
 return false;
 }
 if((document.getElementById('<%=txtMail.ClientID%>').value.length>0)&&(EmailValidCheck('txtMail')==false))
 {
  return false;
 }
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
 if(document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length>0 && !compareDate(document.getElementById('<%=txtDateReportingNWH.ClientID%>').value,date2)) 
  {
   alert("Reporting Date to Hospital Be Less than or equal to Today Date !!"); 
   document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
    return false;
  }
 if((document.getElementById('<%=txtreferaldate.ClientID%>').value.length>0)&&(isDate1(document.getElementById('<%=txtreferaldate.ClientID%>').value)==false))
 {
  document.getElementById("<%=txtreferaldate.ClientID%>").focus();
  return false;
 }
 if(document.getElementById('<%=txtreferaldate.ClientID%>').value.length>0 && !compareDate(document.getElementById('<%=txtreferaldate.ClientID%>').value,date2)) 
  {
   alert("Referal Date Should Be Less than or equal to Today Date !!"); 
   document.getElementById("<%=txtreferaldate.ClientID%>").focus();
    return false;
  }
if(document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length>0 && document.getElementById('<%=txtreferaldate.ClientID%>').value.length>0 && !compareDate(document.getElementById('<%=txtCardIssueDate.ClientID%>').value,document.getElementById('<%=txtreferaldate.ClientID%>').value) )
{
   alert("Referal Date should be greater than or equal to Card Issue Date"); 
   document.getElementById("<%=txtreferaldate.ClientID%>").focus();
    return false;
}
if(document.getElementById('<%=txtCardIssueDate.ClientID%>').value.length>0 && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length>0 && !compareDate(document.getElementById('<%=txtCardIssueDate.ClientID%>').value,document.getElementById('<%=txtDateReportingNWH.ClientID%>').value))
{
   alert("Reporting Date to Hospital should be greater than or equal to Card Issue Date"); 
   document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
    return false;
}


    
 if(document.getElementById('<%=txtDateOfBirth.ClientID%>').value.length>0 && !compareDate(document.getElementById('<%=txtDateOfBirth.ClientID%>').value,date2)) 
  {
  alert("Date Of Birth Should Be Less than or equal to Today Date !!"); 
  document.getElementById("<%=txtDateOfBirth.ClientID%>").focus();
  return false;
  }
if(document.getElementById('<%=txtreferaldate.ClientID%>').value.length>0 && document.getElementById('<%=txtDateReportingNWH.ClientID%>').value.length>0 && !compareDate(document.getElementById('<%=txtreferaldate.ClientID%>').value,document.getElementById('<%=txtDateReportingNWH.ClientID%>').value))
{
   alert("Reporting Date to Hospital should be greater than or equal to Referal Date"); 
   document.getElementById("<%=txtDateReportingNWH.ClientID%>").focus();
    return false;
}
 if(document.getElementById('<%=txtPatientIPNo.ClientID %>').value.length<3)
 {
 alert("Please Enter Patient IP No !!");
 document.getElementById('<%=txtPatientIPNo.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=ddlReferrer.ClientID %>').value=="Select Referrer Type")
 {
 alert("Please Select Referrer Type !!");
 document.getElementById('<%=ddlReferrer.ClientID %>').focus();
 return false;
 }
if(document.getElementById('<%=txtCCWD.ClientID %>').value.length<3)
{
alert("Please Enter Chief Complaints with Duration !!");
document.getElementById('<%=txtCCWD.ClientID %>').focus();
return false;
}
    if (document.getElementById('<%=txtCCWD.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtCCWD.ClientID%>").value, "Chief Complaints with Duration")) {
            return false;
        }
    }

if(document.getElementById('<%=txtPHOPA.ClientID %>').value.length<3)
{
alert("Please Enter Past History of Present Ailment !!");
document.getElementById('<%=txtPHOPA.ClientID %>').focus();
return false;
}

    if (document.getElementById('<%=txtPHOPA.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtPHOPA.ClientID%>").value, "Present Ailment")) {
            return false;
        }
    }

if(document.getElementById('<%=txtRevFiendings.ClientID %>').value.length<3)
{
alert("Please Enter Relevant Findings !!");
document.getElementById('<%=txtRevFiendings.ClientID %>').focus();
return false;
}

    if (document.getElementById('<%=txtRevFiendings.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtRevFiendings.ClientID%>").value, "Relevant Findings")) {
            return false;
        }
    }

if(document.getElementById('<%=txtdiagnosis.ClientID %>').value.length<3)
{
alert("Please Enter Diagnosis !!");
document.getElementById('<%=txtdiagnosis.ClientID %>').focus();
return false;
}
    if (document.getElementById('<%=txtdiagnosis.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtdiagnosis.ClientID%>").value, "Diagnosis")) {
            return false;
        }
    }

if(document.getElementById('<%=txtFromDate.ClientID %>').value.length<10 )
{
alert("Please Enter Admission Date in DD/MM/YYYY format!!");
document.getElementById('<%=txtFromDate.ClientID %>').focus();
return false;
}
if (document.getElementById('<%=txtFromDate.ClientID %>').value.length >0 && isDate1(document.getElementById('<%=txtFromDate.ClientID %>').value)==false)
{
document.getElementById('<%=txtFromDate.ClientID %>').focus();
return false;
}
if(document.getElementById('<%=txtFromDate.ClientID%>').value.length>0 && !compareDate(document.getElementById('<%=txtFromDate.ClientID%>').value,date2)) 
  {
  alert("Admission Date Should Be Less than or equal to Today Date !!"); 
  document.getElementById("<%=txtFromDate.ClientID%>").focus();
  return false;
  }
 if(compareDatewithEqual(document.getElementById('<%=txtFromDate.ClientID%>').value,document.getElementById('<%=txtDateReportingNWH.ClientID%>').value))
 {
    alert("Admission Date Should Be Grater than or Equal To Reporting Date to Hospital !!"); 
    document.getElementById("<%=txtFromDate.ClientID%>").focus();
    return false;
 }
 if(compareDatewithEqual(document.getElementById('<%=txtFromDate.ClientID%>').value,document.getElementById('<%=txtCardIssueDate.ClientID%>').value))
 {
    alert("Admission Date Should Be Grater than or Equal To Card Issue Date !!"); 
    document.getElementById("<%=txtFromDate.ClientID%>").focus();
    return false;
 }
 if(document.getElementById('<%=TxtDocName.ClientID %>').value.length<3)
 {
 alert("Please Enter Doctor Name !!");
 document.getElementById('<%=TxtDocName.ClientID %>').focus();
 return false;
 }
    if (document.getElementById('<%=TxtDocName.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocName.ClientID%>").value, "Doctor Name")) {
            return false;
        }
    }

var TxtPackageCtrlRate=new Array("<%=TxtPackage.ClientID %>","<%=TxtPackage1.ClientID %>","<%=TxtPackage2.ClientID %>","<%=TxtPackage3.ClientID %>","<%=TxtPackage4.ClientID %>");
if(document.getElementById('<%=TxtPackage.ClientID %>').value.length<3 || document.getElementById('<%=TxtPackage.ClientID %>').value =='Enter at least 3 Character of Package Name')
{
alert("Please Enter Package !!");
document.getElementById('<%=TxtPackage.ClientID %>').focus();
return false;
}
 var pacakegename=document.getElementById('<%=TxtPackage.ClientID %>').value;
 if((pacakegename.length<3)||(pacakegename=="Enter at least 3 Character of Package Name"))
 { 
 if(document.getElementById('<%=TxtHisMandatory.ClientID %>').value=="Y")
 { 
 alert("Please Select atleast One Treatment/Procedure Package !!");
 document.getElementById('<%=TxtPackage.ClientID %>').focus();
 return false;
 }
 }
 else
 {
 if(document.getElementById('<%=DdlPackageRate.ClientID %>').value=="Select")
 {
 alert("Please Select Package Rate !!");
 document.getElementById('<%=DdlPackageRate.ClientID %>').focus();
 return false;
 } 
 
var TxtPackageCtrl=new Array("<%=TxtPackage.ClientID %>","<%=TxtPackage1.ClientID %>","<%=TxtPackage2.ClientID %>","<%=TxtPackage3.ClientID %>","<%=TxtPackage4.ClientID %>") 
var HidPackageCtrl=new Array("<%=TxtHidRebind.ClientID %>","<%=TxtHidRebind1.ClientID %>","<%=TxtHidRebind2.ClientID %>","<%=TxtHidRebind3.ClientID %>","<%=TxtHidRebind4.ClientID %>")
var DdlPackageCtrl=new Array("<%=DdlPackageRate.ClientID %>","<%=DdlPackageRat1.ClientID %>","<%=DdlPackageRat2.ClientID %>","<%=DdlPackageRat3.ClientID %>","<%=DdlPackageRat4.ClientID %>")

for(i=0;i<TxtPackageCtrl.length;i++)
{
if(document.getElementById(TxtPackageCtrl[i]))
{
 var pacakegename1=document.getElementById(TxtPackageCtrl[i]).value;
 if((pacakegename1.length>2)&&(pacakegename1!="Enter at least 3 Character of Package Name"))
 { 
   if(document.getElementById(HidPackageCtrl[i]).value.length<3)
   {
   document.getElementById(TxtPackageCtrl[i]).value="";
   document.getElementById(DdlPackageCtrl[i]).value="Select";   
   CalculateTrCost();
   return false;
   }
   else
   {
   if(document.getElementById(DdlPackageCtrl[i]).value=="Select")
   {
    alert("Please Select Package Rate !!");
    document.getElementById(DdlPackageCtrl[i]).focus();
    return false;
   }
   }   
 }
 }
}
}

 if(document.getElementById('<%=txttcost.ClientID %>').value.length<3)
 {
 alert("Please Enter Treatment Cost !!");
 document.getElementById('<%=txttcost.ClientID %>').focus();
 return false;
 } 
  if(isNaN(document.getElementById('<%=txttcost.ClientID %>').value))
  {
 alert("Please Enter Valid Treatment Cost !!");
 document.getElementById('<%=txttcost.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=txtTreatmentCost.ClientID %>').value.length<1)
  {
 alert("Please Enter Claim Request Amount/Bill Amount !!");
 document.getElementById('<%=txtTreatmentCost.ClientID %>').focus();
 return false;
 }
    if (document.getElementById('<%=txtTreatmentCost.ClientID %>').value.length > 0) {
        if (!isNumeric(document.getElementById('<%=txtTreatmentCost.ClientID %>').value, "Claim Request Amount/Bill Amount")) {
         return false;
     }
    }

    if (document.getElementById('<%=txtProviderRemarks.ClientID%>').value.length > 0) {
        if (!chkSpecialCharsByCntrl(document.getElementById("<%=txtProviderRemarks.ClientID%>").value, "Provider Remarks")) {
            return false;
        }
    }

var regexpr=/(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
 var flag=true; 
var control=new Array("<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>");
// added by karthi 28/04/2014
var upload_size = '<%=ViewState["upload_size"]%>';
var upload_size_mb = Math.floor(upload_size/1024);
upload_size_mb = Math.floor(upload_size_mb/1024);

for(i=0;i<3;i++)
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
// added by karthi 28/04/2014 
            if(parseInt(document.getElementById(control[i]).files[0].size )>upload_size)
            {
             alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
             return false;
             break;
            } 
}
} 

} 
if(!flag)
{
    alert("Only pdf, jpeg  and jpg File Format is Allowed ");
return false;
}

var regexpr1 = /(.AVI|.FLV|.3GP|.MP4|.WMV|.MKV|.MPG|.avi|.flv|.3gp|.mp4|.wmv|.mkv|.mpg)$/;
 var flag1=true; 
// added by karthi 28/04/2014
upload_size = '<%=ViewState["vid_upload_size"]%>';
upload_size_mb = Math.floor(upload_size/1024);
upload_size_mb = Math.floor(upload_size_mb/1024);
var control1=new Array("<%=File4.ClientID%>");

for(i=0;i<1;i++)
{ 
    if(document.getElementById(control1[i]))
    {
        if(document.getElementById(control1[i]).value.length>3)
        {
            if (document.getElementById(control1[i]).value.search(regexpr1)==-1) 
            {
                flag1=false;
                break;
            }
            // added by karthi 28/04/2014 
            if(parseInt(document.getElementById(control1[i]).files[0].size )>upload_size)
            {
             alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control1[i]).value + ' ');
             return false;
             break;
            }
        }
    } 

} 
if(!flag1)
{
    alert("Only avi, flv, wmv, mp4, mkv, mpg and 3gp File Format is Allowed !!");
return false;
}

var file1 = document.getElementById('<%=File1.ClientID%>').value;
var file2 = document.getElementById('<%=File2.ClientID%>').value;
var file3 = document.getElementById('<%=File3.ClientID%>').value;
var file4 = document.getElementById('<%=File4.ClientID%>').value;
 if((file1.length<3))
 {
  alert("Please Upload Files !!");
  return false;
 }
 

 var spRemarks = new Array("<%=txtremark1.ClientID%>", "<%=txtremark2.ClientID%>", "<%=txtremark3.ClientID%>", "<%=txtremark4.ClientID%>");
 var spRemarksText = new Array("Upload Remarks 1", "Upload Remarks 2", "Upload Remarks 3", "Upload Video Remarks");
 for (var i = 0; i < 4; i++) {
     if (document.getElementById(spRemarks[i])) {
         if (document.getElementById(spRemarks[i]) && document.getElementById(spRemarks[i]).value.length > 0) {
             if (!chkSpecialCharsByCntrl(document.getElementById(spRemarks[i]).value, spRemarksText[i])) {
                 return false;
             }
         }
     }
 }

//show popup
 if (Confirmation('confirm') == false) {
     return false;
 }

document.getElementById('<%=btnpreauthsubmit.ClientID%>').style.display='none';
setTimeout("document.getElementById('<%=btnpreauthsubmit.ClientID%>').style.display=''",10000);
}
    </script>

    <script type="text/javascript" language="javascript">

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
if($find('ACBHospName'))
{
$find('ACBHospName').set_contextKey(a); 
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
function RefferedHospAutoSelected(source, eventArgs ) 
{
document.getElementById('<%=TxtHospCode1.ClientID%>').value=eventArgs.get_value();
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
if(daysDifference<90)
{
age = daysDifference;
ageIn = "03";
}
document.getElementById('<%=txtage.ClientID%>').value=age;
document.getElementById('<%=DDlage.ClientID %>').value=ageIn;
}
else
{
alert("DoB Should Be Less than or equal to To day Date !!"); 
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
    </script>

    <script type="text/javascript" language="javascript">
function showpre(eId, state)
{
//alert(eId);
if (e = document.getElementById(eId)) {
if (state == null) {
e.style.display = (state ? 'none' : '');
state = e.style.display == 'none';
}
}
}

function hidecell()
{
var pkgArray = new Array("<%=TxtPackage1.ClientID%>","<%=TxtPackage2.ClientID%>","<%=TxtPackage3.ClientID%>","<%=TxtPackage4.ClientID%>");
var msgtext="Enter at least 3 Character of Package Name";

if(document.getElementById('TR_Package2'))
{ 
if((document.getElementById(pkgArray[0]).value.length<3)||document.getElementById(pkgArray[0]).value==msgtext)
{ 
document.getElementById('TR_Package2').style.display = 'none';
}
}
if(document.getElementById('TR_Package3'))
{
if((document.getElementById(pkgArray[1]).value.length<3)||document.getElementById(pkgArray[1]).value==msgtext)
{ 
document.getElementById('TR_Package3').style.display = 'none';
}
}
if(document.getElementById('TR_Package4'))
{
if((document.getElementById(pkgArray[2]).value.length<3)||document.getElementById(pkgArray[2]).value==msgtext)
{ 
document.getElementById('TR_Package4').style.display = 'none';
}
}
if(document.getElementById('TR_Package5'))
{
if((document.getElementById(pkgArray[3]).value.length<3)||document.getElementById(pkgArray[3]).value==msgtext)
{ 
document.getElementById('TR_Package5').style.display = 'none';
}
}
} 

    </script>

    <script type="text/javascript" language="javascript">
var isvalid=false;
function SetContextKey(flag)
{ 
a=document.getElementById('<%=DdlProvider.ClientID %>').value;   
a='D|'+a;
if($find('PackageBehavior1'))
{
$find('PackageBehavior1').set_contextKey(a); 
}
if($find('PackageBehavior2'))
{
$find('PackageBehavior2').set_contextKey(a); 
}
if($find('PackageBehavior3'))
{
$find('PackageBehavior3').set_contextKey(a); 
}
if($find('PackageBehavior4'))
{
$find('PackageBehavior4').set_contextKey(a); 
}
if($find('PackageBehavior5'))
{
$find('PackageBehavior5').set_contextKey(a); 
}
if(flag=='onchange')
{
document.getElementById('<%=TxtPackage.ClientID %>').value="";
document.getElementById('<%=DdlPackageRate.ClientID %>').value="";
document.getElementById('<%=DdlPackageRate.ClientID %>').disabled=true;
}
}
    </script>

    <script type="text/javascript" language="javascript">
function ValidatePackageAval(control,hidcontrol,eventRef)
{
if(document.getElementById('<%=DdlProvider.ClientID %>').value=="Select Provider")
{
alert("Please Select Provider !!");
control.value="";
document.getElementById('<%=DdlProvider.ClientID %>').focus();
return false;
}
else
{ 
var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
if(keyCode != 13)
{
hidcontrol.value="";
isvalid=false;
} 
} 
}

function PackageSelected(source, eventArgs ) 
{
var rates=eventArgs.get_value();
var txtid=source.get_element().id;

var TxtControl=new Array("TxtPackage","TxtPackage1","TxtPackage2","TxtPackage3","TxtPackage4") 
var HidControl=new Array("<%=TxtHidRebind.ClientID %>","<%=TxtHidRebind1.ClientID %>","<%=TxtHidRebind2.ClientID %>","<%=TxtHidRebind3.ClientID %>","<%=TxtHidRebind4.ClientID %>")
var DdlControl=new Array("<%=DdlPackageRate.ClientID %>","<%=DdlPackageRat1.ClientID %>","<%=DdlPackageRat2.ClientID %>","<%=DdlPackageRat3.ClientID %>","<%=DdlPackageRat4.ClientID %>")

for(i=0;i<TxtControl.length;i++)
{
if(txtid==TxtControl[i])
{
document.getElementById(HidControl[i]).value=rates;
if(rates.length>3)
{
isvalid=true;
document.getElementById(DdlControl[i]).disabled=false; 
var pkgRate = rates.split("|");
var ddl = document.getElementById(DdlControl[i]);
var theOption = new Option;
theOption.text = "Select";
theOption.value = "Select";
ddl.options[0] = theOption;
for(j=0;j<pkgRate.length;j++)
{
if(pkgRate[j].length>0)
{
theOption = new Option;
theOption.text = pkgRate[j];
theOption.value = pkgRate[j];
ddl.options[j+1] = theOption; 
}
}
}
else
{
document.getElementById(txtid).value="";
}
}
}

}

function ValidatePackagename(control,ddlcontrol)
{ 
if(control.value.length>0)
{
if(!isvalid)
{
alert('Please Enter Valid Packagename !!');
control.value=""; 
var theOption1 = new Option;
theOption1.text = "Select";
theOption1.value = "Select";
ddlcontrol.options[0] = theOption1;
ddlcontrol.options[1] = theOption1;
isvalid=true; 
CalculateTrCost();
return false;
}
}
else
{
ddlcontrol.value="Select";
ddlcontrol.disabled=true;
if(!isvalid)
{
isvalid=true; 
CalculateTrCost();
}
} 

}
function GetSelRate(ddlcontrol,hidcontrol)
{
hidcontrol.value=ddlcontrol.value; 
CalculateTrCost();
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

function CalculateTrCost()
{
var DdlControl=new Array("<%=DdlPackageRate.ClientID %>","<%=DdlPackageRat1.ClientID %>","<%=DdlPackageRat2.ClientID %>","<%=DdlPackageRat3.ClientID %>","<%=DdlPackageRat4.ClientID %>")
var trcost=0;
for(i=0;i<DdlControl.length;i++)
{
if(document.getElementById(DdlControl[i]))
{
var pkgrate=document.getElementById(DdlControl[i]).value;
if((pkgrate.length>1)&&(pkgrate!="Select"))
{
trcost+=parseFloat(pkgrate);
}
}
} 
trcost=Math.round(trcost);
document.getElementById("txttcost").value=trcost; 
var costwords=convert1(document.getElementById("txttcost").value)+ " Rupees Only";	  
document.getElementById('<%=Txttcostwords.ClientID%>').value=costwords;
document.getElementById('<%=HidCostWords.ClientID%>').value=costwords;
}

function validateRelatedRenNo()
{
var RelatedRefNo=document.getElementById('<%=txtRelatedRefNo.ClientID%>').value;
if(RelatedRefNo.length==0)
{
alert('Please Enter Earlier Related Preauth Ref. No. ');
document.getElementById('<%=txtRelatedRefNo.ClientID%>').focus();
return false;
}
if(RelatedRefNo.length <5 || RelatedRefNo.length > 30)
{
alert('Please Enter Valid Earlier Related Preauth Ref. No. ');
document.getElementById('<%=txtRelatedRefNo.ClientID%>').focus();
return false;
}
}

function ConfirmSave()
{       
var Ok = confirm('Are You Sure To Delete This Item?');
if(Ok)
{
document.getElementById('<%=txtRelatedRefNo.ClientID%>').value="";
document.getElementById('<%=txtRelatedRefNo.ClientID%>').focus();
return true; 
}
else
{
return false;
}
}
function ICDSelected(source, eventArgs ) 
{
var txtid=source.get_element().id;
var icdcode=eventArgs.get_value();
if(icdcode.length>3)
{ 
document.getElementById(txtid).value=icdcode; 
}
else
{ 
document.getElementById(txtid).value=icdcode;
}
}
function validate(thisObject)
 {
	 var input = thisObject.value;	 
	 if(input.length > 0) 
	 {		 
	 convert(input);	 
	 }
	 else
	 {
	 document.getElementById('<%=Txttcostwords.ClientID%>').value ="";
	 document.getElementById('<%=HidCostWords.ClientID%>').value="";
	 }
 }

 function d1(x) 
 { 
 switch(x) 
 {
	 case '0': n= ""; break;
	 case '1': n= " One "; break;
	 case '2': n= " Two "; break;
	 case '3': n= " Three "; break;
	 case '4': n= " Four "; break;
	 case '5': n= " Five "; break;
	 case '6': n= " Six "; break;
	 case '7': n= " Seven "; break;
	 case '8': n= " Eight "; break;
	 case '9': n= " Nine "; break;
	 default: n = "Not a Number";
 }
	 return n;
 }

 function d2(x) 
 { 
	 switch(x) 
	 {
		 case '0': n= ""; break;
		 case '1': n= ""; break;
		 case '2': n= " Twenty "; break;
		 case '3': n= " Thirty "; break;
		 case '4': n= " Forty "; break;
		 case '5': n= " Fifty "; break;
		 case '6': n= " Sixty "; break;
		 case '7': n= " Seventy "; break;
		 case '8': n= " Eighty "; break;
		 case '9': n= " Ninety "; break;
		 default: n = "Not a Number";
	 }
	 return n;
 }

 function d3(x) 
 {
	 switch(x) 
	 {
		 case '0': n= " Ten "; break;
		 case '1': n= " Eleven "; break;
		 case '2': n= " Twelve "; break;
		 case '3': n= " Thirteen "; break;
		 case '4': n= " Fourteen "; break;
		 case '5': n= " Fifteen "; break;
		 case '6': n= " Sixteen "; break;
		 case '7': n= " Seventeen "; break;
		 case '8': n= " Eighteen "; break;
		 case '9': n= " Nineteen "; break;
		 default: n= "Not a Number";
	 }
	 return n;
 }

 function convert(input) 
 {
	 var inputlength = input.length; 
	
	 var x = 0;
	 var teen1 = "";
	 var teen2 = "";
	 var teen3 = "";
 	
	 var invalidNum = "";
	 var a1 = ""; 
	 var a2 = "";
	 var a3 = "";
	 var a4 = "";
	 var a5 = "";
	 digit = new Array(inputlength);
 	
	 for (i = 0; i < inputlength; i++) 
	 {	
		 digit[inputlength - i] = input.charAt(i)
	 };
 	
	 store = new Array(9); 
 	
	 for (i = 0; i < inputlength; i++) 
	 {
		 x= inputlength - i;
		 switch (x) 
		 { 
			 case x=9: d1(digit[x]); store[x] = n; break;
			 case x=8: if (digit[x] == "1") {teen3 = "yes"}
					 else {teen3 = ""}; d2(digit[x]); store[x] = n; break;
			 case x=7: if (teen3 == "yes") {teen3 = ""; d3(digit[x])}
					 else {d1(digit[x])}; store[x] = n; break;
			 case x=6: d1(digit[x]); store[x] = n; break;
			 case x=5: if (digit[x] == "1") {teen2 = "yes"}
					 else {teen2 = ""}; d2(digit[x]); store[x] = n; break;
			 case x=4: if (teen2 == "yes") {teen2 = ""; d3(digit[x])} 
					 else {d1(digit[x])}; store[x] = n; break;
			 case x=3: d1(digit[x]); store[x] = n; break;
			 case x=2: if (digit[x] == "1") {teen1 = "yes"}
					 else {teen1 = ""}; d2(digit[x]); store[x] = n; break;
			 case x=1: if (teen1 == "yes") {teen1 = "";d3(digit[x])} 
					 else {d1(digit[x])}; store[x] = n; break;
		 }
 		
		 if (store[x] == "Not a Number"){invalidNum = "yes"};
 		
		 switch (inputlength)
		 {
			 case 1: store[2] = "";
			 case 2: store[3] = "";
			 case 3: store[4] = "";
			 case 4: store[5] = "";
			 case 5: store[6] = "";
			 case 6: store[7] = "";
			 case 7: store[8] = "";
			 case 8: store[9] = "";
		 }
 		
		 if (store[9] != "") { a1 =" Hundred, "} else {a1 = ""};
		 if ((store[9] != "")||(store[8] != "")||(store[7] != ""))
		 { a2 =" Million, "} else {a2 = ""};
		 if (store[6] != "") { a3 =" Hundred "} else {a3 = ""};
		 if ((store[6] != "")||(store[5] != "")||(store[4] != ""))
		 { a4 =" Thousand, "} else {a4 = ""};
		 if (store[3] != "") { a5 =" Hundred "} else {a5 = ""};
	 }

	 if (invalidNum == "yes"){numName = "Invalid Input"}
	 else 
	 {
		 numName = store[9] + a1 + store[8] + store[7] 
		 + a2 + store[6] + a3 + store[5] + store[4] 
		 + a4 + store[3] + a5 + store[2] + store[1];
	 }
 	
	 store[1] = ""; store[2] = ""; store[3] = ""; 
	 store[4] = ""; store[5] = ""; store[6] = "";
	 store[7] = ""; store[8] = ""; store[9] = "";
	 if (numName == ""){numName = "Zero"};
 
 document.getElementById('<%=Txttcostwords.ClientID%>').value = numName + " Only";
 document.getElementById('<%=HidCostWords.ClientID%>').value=numName + " Only";
	 return true;
 }
 function isNumberKey(evt)
{
var charCode = (evt.which) ? evt.which : event.keyCode
if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57))
 return false;

return true;
}
function Amtinwords1(thisObject) 
 {
  var input = thisObject.value; 
     if(input.length > 0) 
     { 
      convert2(input); 
     }
     else
     {
     

document.getElementById('<%=txtTreatmentcostinwords.ClientID%>').value 

="";
     }
 }

function convert2(input) 
 {
 var inputlength = input.length;
 
 //alert(inputlength + ',' + input);
 var x = 0;
 var teen1 = "";
 var teen2 = "";
 var teen3 = "";
 
 var invalidNum = "";
 var a1 = ""; 
 var a2 = "";
 var a3 = "";
 var a4 = "";
 var a5 = "";
 digit = new Array(inputlength);
 
 for (i = 0; i < inputlength; i++) 
 { 
 digit[inputlength - i] = input.charAt(i)
 };
 
 store = new Array(9); // store output
 
 for (i = 0; i < inputlength; i++) 
 {
 x= inputlength - i;
 switch (x) 
 { 
 case x=9: d1(digit[x]); store[x] = n; break;
 case x=8: if (digit[x] == "1") {teen3 = "yes"}
 else {teen3 = ""}; d2(digit[x]); store[x] = n; break;
 case x=7: if (teen3 == "yes") {teen3 = ""; d3(digit[x])}
 else {d1(digit[x])}; store[x] = n; break;
 case x=6: d1(digit[x]); store[x] = n; break;
 case x=5: if (digit[x] == "1") {teen2 = "yes"}
 else {teen2 = ""}; d2(digit[x]); store[x] = n; break;
 case x=4: if (teen2 == "yes") {teen2 = ""; d3(digit[x])} 
 else {d1(digit[x])}; store[x] = n; break;
 case x=3: d1(digit[x]); store[x] = n; break;
 case x=2: if (digit[x] == "1") {teen1 = "yes"}
 else {teen1 = ""}; d2(digit[x]); store[x] = n; break;
 case x=1: if (teen1 == "yes") {teen1 = "";d3(digit[x])} 
 else {d1(digit[x])}; store[x] = n; break;
 }
 
 if (store[x] == "Not a Number"){invalidNum = "yes"};
 
 switch (inputlength)
 {
 case 1: store[2] = "";
 case 2: store[3] = "";
 case 3: store[4] = "";
 case 4: store[5] = "";
 case 5: store[6] = "";
 case 6: store[7] = "";
 case 7: store[8] = "";
 case 8: store[9] = "";
 }
 
 if (store[9] != "") { a1 =" Hundred, "} else {a1 = ""};
 if ((store[9] != "")||(store[8] != "")||(store[7] != ""))
 { a2 =" Million, "} else {a2 = ""};
 if (store[6] != "") { a3 =" Hundred "} else {a3 = ""};
 if ((store[6] != "")||(store[5] != "")||(store[4] != ""))
 { a4 =" Thousand, "} else {a4 = ""};
 if (store[3] != "") { a5 =" Hundred "} else {a5 = ""};
 }

 if (invalidNum == "yes"){numName = "Invalid Input"}
 else 
 {
 numName = store[9] + a1 + store[8] + store[7] 
 + a2 + store[6] + a3 + store[5] + store[4] 
 + a4 + store[3] + a5 + store[2] + store[1];
 }
 
 store[1] = ""; store[2] = ""; store[3] = ""; 
 store[4] = ""; store[5] = ""; store[6] = "";
 store[7] = ""; store[8] = ""; store[9] = "";
 if (numName == ""){numName = "Zero"};
 

document.getElementById('<%=txtTreatmentcostinwords.ClientID%>').value 

= numName + " Only";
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

</head>
<body ondragstart="return false" draggable="false" onload="hidecell();if(top.location!=document.location){parent.resizeCaller();}" oncontextmenu="return false">
    <form id="form1" runat="server" autocomplete="off">
        <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server">
        </ajaxToolkit:ToolkitScriptManager>
        <table width="100%" class="content">
            <tr style="width: 100%">
                <td colspan="4" class="headerContent">
                    Patient/Member Information</td>
            </tr>
            <tr id="TR_RefNo" runat="server" visible="false">
                <td colspan="4" class="headerContent">
                    Ref ID:
                    <asp:Label ID="LBLRefId" runat="server"></asp:Label>
                    &nbsp;<asp:Label ID="LblLockedBy" runat="server" Width="48%" ForeColor="red"></asp:Label>
                </td>
            </tr>
            <tr class="contentBack">
                <td class="contentField" style="width: 25%">
                    URN No<sup>*</sup></td>
                <td style="width: 25%">
                    <input id="TxtTPAID" runat="server" type="text" style="width: 85%;" maxlength="30" />
                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/clicky-hover.gif"
                        ImageAlign="Bottom" OnClick="btnSrchCardNo_Click" /></td>
                <td class="contentField" style="width: 25%">
                    Ration Card No./Family Card No.<sup>*</sup></td>
                <td style="width: 25%">
                    <input id="txtFamilyCardNo" runat="server" type="text" style="width: 85%;" maxlength="50" />
                    <asp:ImageButton ID="btnSrchCardNo" runat="server" ImageUrl="~/images/clicky-hover.gif"
                        ImageAlign="Bottom" OnClick="btnSrchCardNo_Click1" />
                </td>
            </tr>
            <tr>
                <td style="width: 25%" class="contentField">
                    TPA/Payer<sup>*</sup></td>
                <td style="width: 25%">
                    <asp:DropDownList ID="DdlProvider" runat="server" Width="98%" AutoPostBack="true"
                        OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
                <td style="width: 25%" class="contentField">
                    Payer Zone / Patient District<sup>*</sup></td>
                <td style="width: 25%">
                    <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="DDLtpaZone" runat="server" Width="98%">
                            </asp:DropDownList>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr class="contentBack">
                <td class="contentField" id="TR_card" runat="server" colspan="4">
                    <asp:UpdatePanel ID="updatepanel_family" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table width="100%" class="content">
                                <tr>
                                    <td style="width: 25%" class="contentField">
                                        <asp:Label ID="lblcarctype" runat="server">Card Type<sup>*</sup></asp:Label></td>
                                    <td style="width: 25%" class="contentField">
                                        <asp:DropDownList ID="ddlFamilyCardType" runat="server" Width="98%">
                                        </asp:DropDownList></td>
                                    <td style="width: 25%" class="contentField" id="TR_family" runat="server">
                                        <asp:Label ID="lblFamilyType" runat="server">Family Type</asp:Label></td>
                                    <td style="width: 25%" class="contentField">
                                        <asp:DropDownList ID="ddlFamilyType" runat="server" Width="98%">
                                        </asp:DropDownList></td>
                                </tr>
                            </table>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
            
            <tr>
                <td class="contentField">Enrolled Type
                </td>
                <td>
                <input id="txtEnrolmentTypeDesc" type="text" runat="server" maxlength="100" readonly=true value="None" disabled=true />
                <input id="hidEnrolmentType" type="hidden" runat="server" value="0" />
                </td>
                <%--Karthick Aadhar Card No on 19/01/2015--%>
                <td class="contentField">Aadhar Card No</td>
                <td style="width: 315px"> <asp:TextBox ID="txtAadharCardNo" runat="server" MaxLength="12" style="width: 98%;" TextMode="Password" readonly onfocus="this.removeAttribute('readonly');"></asp:TextBox> </td>
            </tr>
            
             <tr>
                <td class="contentField">PMJAY Flag</td>
                <td class="content">
                    <asp:Label ID="lblPmjayFlag" runat="server" /> 
                    <input id="hidPmjayFlag" type="hidden" runat="server" value="0" />
                </td>
                <td class="contentField"></td>
                <td class="content"></td>
            </tr>

            <tr>
                <td class="contentField">
                    Family Head Name</td>
                <td>
                    <input id="txtFamilyHeadName" style="width: 95%;" type="text" runat="server" maxlength="100" /></td>
                <td class="contentField">
                    Relationship with Family Head</td>
                <td>
                    <asp:DropDownList ID="ddlRelationWithHead" runat="server" Width="98%" /></td>
            </tr>
            <tr class="contentBack">
                <td class="contentField">
                    Patient Name<sup>*</sup></td>
                <td>
                    <input id="txtPatientName" style="width: 95%;" type="text" runat="server" maxlength="100" />
                    <asp:DropDownList ID="ddlDependents" Style="width: 95%;" runat="server" Font-Names="LT-ET-Ramya"
                        Visible="false" AutoPostBack="true" OnSelectedIndexChanged="ddlDependents_SelectedIndexChanged">
                    </asp:DropDownList>
                    <asp:Label ID="lblTamilName" runat="server" Font-Names="LT-ET-Ramya" Visible="false"></asp:Label>
                </td>
                <td class="contentField">
                    Member Caste/Category<sup>*</sup></td>
                <td>
                    <asp:DropDownList ID="ddlmastercast" runat="server">
                    </asp:DropDownList></td>
            </tr>
            <tr>
                <td class="contentField">
                    Date of Birth<sup>*</sup> or</td>
                <td>
                    <input id="txtDateOfBirth" runat="server" style="width: 121px" type="text" enableviewstate="true"
                        maxlength="10" />
                    <a id="a2" onclick="cal1x.select(document.getElementById('<%=txtDateOfBirth.ClientID%>'),'a2','dd/MM/yyyy'); return false;">
                        <img alt="" src="../images/calendar.jpg" /></a>
                    <div id="Div2" style="visibility: hidden; position: absolute; background-color: #f8f8ff" />
                </td>
                <td class="contentField">
                    Age<sup>*</sup></td>
                <td class="contentField">
                    <input id="txtage" type="text" runat="server" maxlength="2" style="width: 31px" />
                    <asp:DropDownList ID="DDlage" runat="server" Width="65px">
                        <asp:ListItem Value="00">Select</asp:ListItem>
                        <asp:ListItem Value="01">Years</asp:ListItem>
                        <asp:ListItem Value="02">Months</asp:ListItem>
                        <asp:ListItem Value="03">Days</asp:ListItem>
                    </asp:DropDownList>
                    &nbsp; Gender
                    <asp:DropDownList ID="ddlGender" runat="server" Width="69px">
                        <asp:ListItem Value="0">Select</asp:ListItem>
                        <asp:ListItem Value="M">Male</asp:ListItem>
                        <asp:ListItem Value="F">Female</asp:ListItem>
                        <asp:ListItem Value="T">Transgender</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr class="contentBack">
                <td class="contentField">
                    Marital Status</td>
                <td>
                    <asp:DropDownList ID="ddlMaritalStatus" runat="server">
                    </asp:DropDownList></td>
                <td class="contentField">
                    If Patient Has Child
                </td>
                <td>
                    <asp:DropDownList ID="ddlIsChild" runat="server" Width="59px">
                        <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                    </asp:DropDownList></td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:UpdatePanel ID="UpdatePanel15" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <table style="width: 100%">
                                <tr id="TR_Village_lable" runat="server" visible="false" style="width: 100%">
                                    <td class="contentField" style="width: 25%;">
                                        Patient Village</td>
                                    <td style="width: 25%;">
                                        <asp:TextBox ID="TxtVillage" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
                                        <ajaxToolkit:AutoCompleteExtender ID="ACEVillage" BehaviorID="ACBVillage" runat="server"
                                            MinimumPrefixLength="3" ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx"
                                            TargetControlID="TxtVillage" OnClientItemSelected="VillageAutoSelected">
                                        </ajaxToolkit:AutoCompleteExtender>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TBEVillage" runat="server" TargetControlID="TxtVillage"
                                            WatermarkText="Enter Village Name" WatermarkCssClass="watermarked" />
                                        <asp:Label ID="lblVillageLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                                    </td>
                                    <td class="contentField" style="width: 25%;">
                                        Patient City/Taluk</td>
                                    <td style="width: 25%;">
                                        <asp:TextBox ID="TxtCityTB" runat="server" Width="98%" MaxLength="20"></asp:TextBox>
                                        <ajaxToolkit:AutoCompleteExtender ID="ACBTaluk" BehaviorID="ACBTaluk" UseContextKey="true"
                                            runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx"
                                            TargetControlID="TxtCityTB" OnClientItemSelected="TalukAutoSelected">
                                        </ajaxToolkit:AutoCompleteExtender>
                                        <ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk" runat="server" TargetControlID="TxtCityTB"
                                            WatermarkText="Enter Taluk Name" WatermarkCssClass="watermarked" />
                                        <asp:Label ID="lblTalukLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr class="contentBack">
                <td class="contentField">
                    Patient District</td>
                <td>
                    <asp:TextBox ID="TxtDistrict" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
                    <ajaxToolkit:AutoCompleteExtender ID="ACEDistrict" BehaviorID="ACBDistrict" runat="server"
                        UseContextKey="true" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx"
                        TargetControlID="TxtDistrict" OnClientItemSelected="DistrictAutoSelected">
                    </ajaxToolkit:AutoCompleteExtender>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict" runat="server" TargetControlID="TxtDistrict"
                        WatermarkText="Enter Patient District" WatermarkCssClass="watermarked" />
                    <asp:Label ID="lblDistrictLocal" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                </td>
                <td class="contentField">
                    Postal Code<sup>*</sup></td>
                <td>
                    <asp:TextBox ID="TxtPostalCodeTB" runat="server" Width="98%" onkeypress="return isNumberKey(event)"
                        MaxLength="10"></asp:TextBox></td>
            </tr>
            <tr>
                <td class="contentField">
                    State</td>
                <td>
                    <asp:TextBox ID="TxtState" runat="server" Width="98%" MaxLength="50"></asp:TextBox></td>
                <td class="contentField">
                    Country</td>
                <td>
                    <asp:TextBox ID="TxtCountryTB" runat="server" Width="98%" MaxLength="20"></asp:TextBox></td>
            </tr>
            <tr class="contentBack">
                <td class="contentField">
                    <asp:Label ID="lblAddress" runat="server">Address<sup>*</sup></asp:Label></td>
                <td>
                    <textarea id="txtAddress" runat="server" rows="2" style="width: 98%;" cols="3"></textarea></td>
                <td>
                    <asp:Label ID="lblAddressLocal" runat="server" CssClass="contentField" Visible="false">Address(Local)</asp:Label></td>
                <td>
                    <textarea id="txtAddressLocal" runat="server" rows="2" cols="2" style="font-family: LT-ET-Ramya;
                        width: 98%;" visible="false"></textarea></td>
            </tr>
            <tr>
                <td class="contentField">
                    Mobile No.<sup>*</sup></td>
                <td>
                    <input id="txtMobileNo" type="text" runat="server" style="width: 98%;" onkeypress="return isNumberKey(event)"
                        maxlength="15" /></td>
                <td class="contentField">
                    E-Mail</td>
                <td>
                    <input id="txtMail" runat="server" type="text" style="width: 98%;" maxlength="100" /></td>
            </tr>
            <tr class="contentBack">
                <td class="contentField">
                    Card Issue Date</td>
                <td>
                    <input id="txtCardIssueDate" runat="server" style="width: 121px" type="text" enableviewstate="true"
                        maxlength="10" />
                    <a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtCardIssueDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
                        <img alt="" src="../images/calendar.jpg" /></a>
                    <div id="testdiv1" style="visibility: hidden; position: absolute; background-color: #f8f8ff"
                        ondeactivate='date1()' />
                </td>
                <td class="contentField">
                    Insurance Company</td>
                <td>
                    <asp:TextBox ID="txtInsurComp" runat="server" Style="width: 98%;"></asp:TextBox>
                    <ajaxToolkit:AutoCompleteExtender ID="ACEInsurComp" BehaviorID="ACBInsurComp" runat="server"
                        MinimumPrefixLength="3" ServiceMethod="GetInsurance" ServicePath="../hComm/InsuranceAffAuto.asmx"
                        TargetControlID="txtInsurComp" OnClientItemSelected="InsurCompAutoSelected">
                    </ajaxToolkit:AutoCompleteExtender>
                    <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACEInsurComp" runat="server" TargetControlID="txtInsurComp"
                        WatermarkText="Enter Insurance Company" WatermarkCssClass="watermarked" />
                    <input type="hidden" runat="server" id="HidInsCode" /></td>
            </tr>
            <tr>
                <td class="contentField">
                    Reporting Date to Hospital</td>
                <td>
                    <input id="txtDateReportingNWH" runat="server" style="width: 121px" type="text" enableviewstate="true"
                        maxlength="10" />
                    <a id="a1" onclick="cal1x.select(document.getElementById('<%=txtDateReportingNWH.ClientID%>'),'a1','dd/MM/yyyy'); return false;">
                        <img alt="" src="../images/calendar.jpg" /></a>
                    <div id="Div1" style="visibility: hidden; position: absolute; background-color: #f8f8ff"
                        ondeactivate='date1()' />
                </td>
                <td class="contentField">
                    Patient DC No.<sup>*</sup></td>
                <td>
                    <input id="txtPatientIPNo" style="width: 98%;" type="text" runat="server" maxlength="30" /></td>
            </tr>
            <tr class="headerContent" >
                <td colspan="4">
                    Referrer Details</td>
            </tr>
            <tr class="contentBack">
                <td class="contentField">
                    Referrer Type<sup>*</sup></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlReferrer" runat="server" Width="98%">
                            </asp:DropDownList>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td class="contentField">
                    Date of Referal</td>
                <td>
                    <input id="txtreferaldate" runat="server" style="width: 121px" type="text" enableviewstate="true"
                        maxlength="10" />
                    <a id="a3" onclick="cal1x.select(document.getElementById('<%=txtreferaldate.ClientID%>'),'a3','dd/MM/yyyy'); return false;">
                        <img alt="" src="../images/calendar.jpg" /></a>
                    <div id="Div3" style="visibility: hidden; position: absolute; background-color: #f8f8ff" />
                </td>
            </tr>
            <tr>
                <td class="contentField">
                    Referred Hospital</td>
                <td>
                    <asp:TextBox ID="txtempdiagnocenter" runat="server" Width="98%" MaxLength="200" AutoPostBack="true"
                        OnTextChanged="txtempdiagnocenter_TextChanged"></asp:TextBox></td>
                <ajaxToolkit:AutoCompleteExtender ID="ACEHospName" BehaviorID="ACBHospName" runat="server"
                    UseContextKey="true" MinimumPrefixLength="3" ServiceMethod="GetReferredHospital"
                    ServicePath="OPReferredHospitalAuto.asmx" TargetControlID="txtempdiagnocenter"
                    OnClientItemSelected="RefferedHospAutoSelected">
                </ajaxToolkit:AutoCompleteExtender>
                <ajaxToolkit:TextBoxWatermarkExtender ID="TWEHospName" runat="server" TargetControlID="txtempdiagnocenter"
                    WatermarkText="Enter Referred Hospital" WatermarkCssClass="watermarked" />
                <input type="hidden" runat="server" id="TxtHospCode1" />
                <asp:Label ID="Label1" runat="server" Font-Names="LT-ET-Ramya"></asp:Label>
                <td class="contentField">
                    Location</td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <input id="txtlocation" runat="server" style="width: 94%;" type="text" maxlength="200" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="txtempdiagnocenter" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr class="contentBack">
                <td class="contentField">
                    Hospital Address</td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel6" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <input id="txtdoagnocenteradd" runat="server" style="width: 98%;" type="text" maxlength="200" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="txtempdiagnocenter" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
                <td class="contentField">
                    Contact No.</td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel7" UpdateMode="Conditional" runat="server">
                        <ContentTemplate>
                            <input id="txtcontactno" runat="server" style="width: 94%;" type="text" maxlength="200" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="txtempdiagnocenter" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="contentField" style="width: 25%;">
                    Referred Doctor</td>
                <td style="width: 25%; ">
                    <input id="txtrefdoctor" runat="server" style="width: 98%;" type="text" maxlength="200" /></td>
                <td class="contentField" style="width: 25%;">
                    Doctor's Registration Number</td>
                <td style="width: 25%;">
                    <input id="txtrefdoctorname" runat="server" style="width: 94%;" type="text" maxlength="200" /></td>
            </tr>
            <tr class="contentBack">
                <td class="contentField">
                    Referal ID</td>
                <td>
                    <asp:TextBox ID="TxtReferalId" runat="server" Width="98%" MaxLength="30"></asp:TextBox></td>
                <td class="contentField">
                    Referal Remarks</td>
                <td>
                    <asp:TextBox ID="txtReferrerRemarks" runat="server" Width="98%" MaxLength="500" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
            <tr class="headerContent" id="TR_PayercordFileHd" runat="server">
                <td colspan="2">
                    Upload Files/Reports/ID Details (
                    <asp:Label ID="lblupl_3" runat="server"></asp:Label>
                    )</td>
                <td colspan="2">
                    Remarks</td>
            </tr>
            <tr id="TR_PayercordFile1" runat="server" class="contentBack">
                <td colspan="2">
                    <asp:FileUpload ID="fupUploadFiles1" runat="server" /><asp:LinkButton ID="LBFile1"
                        runat="server" Visible="false" OnClick="LBFile1_Click"></asp:LinkButton></td>
                <td colspan="2">
                    <asp:TextBox ID="txtUploadFilesRemarks1" runat="server" Width="98%" MaxLength="500"
                        TextMode="MultiLine"></asp:TextBox><asp:Label ID="lblUploadFilesRemarks1" runat="server"
                            Visible="false"></asp:Label></td>
            </tr>
            <tr id="TR_PayercordFile2" runat="server">
                <td colspan="2">
                    <asp:FileUpload ID="fupUploadFiles2" runat="server" />
                    <asp:LinkButton ID="LBFile2" runat="server" Visible="false" OnClick="LBFile2_Click"></asp:LinkButton></td>
                <td colspan="2">
                    <asp:TextBox ID="txtUploadFilesRemarks2" runat="server" Width="98%" MaxLength="500"
                        TextMode="MultiLine"></asp:TextBox><asp:Label ID="lblUploadFilesRemarks2" runat="server"
                            Visible="false"></asp:Label></td>
            </tr>
            <tr>
                <td colspan="4">
                    <table style="width: 100%" id="tbl_preauth" runat="server" visible="false">
                        <tr>
                            <td class="headerContent" colspan="4">
                                Patient Medical Details</td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField" style="width: 25%">
                                Chief Complaints with Duration <sup>*</sup></td>
                            <td colspan="3" style="width: 75%">
                                <input id="txtCCWD" runat="server" style="width: 98%;" type="text" maxlength="200" /></td>
                        </tr>
                        <tr >
                            <td class="contentField">
                                Past History of Present Ailment<sup>*</sup></td>
                            <td colspan="3">
                                <input id="txtPHOPA" runat="server" style="width: 98%;" type="text" maxlength="200" /></td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField">
                                Relevant Findings<sup>*</sup></td>
                            <td colspan="3">
                                <input id="txtRevFiendings" runat="server" style="width: 98%;" type="text" maxlength="200" /></td>
                        </tr>
                        <tr class="headerContent">
                            <td colspan="3">
                                Diagnosis<sup>*</sup>
                            </td>
                            <td>
                                <asp:Label runat="server" ID="LblIcd_H">ICD Code</asp:Label></td>
                        </tr>
                        <tr class="contentBack">
                            <td colspan="3">
                                <asp:TextBox ID="txtdiagnosis" runat="server" Rows="3" TextMode="MultiLine" Width="98%"
                                    MaxLength="200"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="TxtICD4" runat="server" Width="95%"></asp:TextBox>
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender6" BehaviorID="AutoCompleteBehavior4"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx"
                                    TargetControlID="TxtICD4" OnClientItemSelected="ICDSelected">
                                </ajaxToolkit:AutoCompleteExtender>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server"
                                    TargetControlID="TxtICD4" WatermarkText="Enter ICD code" WatermarkCssClass="watermarked" />
                            </td>
                        </tr>
                        <tr>
                            <td class="headerContent" colspan="4">
                                Diagnostic Service Details</td>
                        </tr>
                        <tr class="contentBack" id="TR_Requesttype" runat="server" visible="true">
                            <td class="contentField">
                                Admission Date<sup>*</sup>
                            </td>
                            <td>
                                <input id="txtFromDate" runat="server" style="width: 121px" type="text" enableviewstate="true"
                                    maxlength="10" />
                                <a id="a4" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'a4','dd/MM/yyyy'); return false;">
                                    <img alt="Calendar" src="../images/calendar.jpg" />
                                </a>
                                <div id="Div4" style="visibility: hidden; position: absolute; background-color: #f8f8ff">
                                </div>
                            </td>
                            <td class="contentField">
                                Request Type <sup>*</sup>
                            </td>
                            <td>
                                <asp:DropDownList ID="RadioButtonList1" runat="server" Width="98%" CssClass="content">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr >
                            <td class="contentField">
                                Treating Doctor (Dr.)<sup>*</sup></td>
                            <td>
                                <asp:TextBox ID="TxtDocName" runat="server" Width="98%" MaxLength="30"></asp:TextBox>
                            </td>
                            <td class="contentField">
                                Treating Doctor Registration No.</td>
                            <td>
                                <input id="txtregno" type="text" runat="server" style="width: 98%" maxlength="20" />
                            </td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField">
                                <asp:Label runat="server" ID="LblPackageH1">Diagnostic Procedure Code & Package 1<sup>*</sup></asp:Label></td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtPackage" runat="server" Style="width: 75%"></asp:TextBox>
                                <asp:DropDownList ID="DdlPackageRate" runat="server" Width="18%" EnableViewState="true" />
                                <asp:LinkButton ID="Lb1" runat="server" OnClientClick="showpre('TR_Package2'); return false;"
                                    Text="Add"></asp:LinkButton>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server"
                                    TargetControlID="TxtPackage" WatermarkText="Enter at least 3 Character of Package Name"
                                    WatermarkCssClass="watermarked" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="OPPackagerateAuto.asmx"
                                    OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true"
                                    EnableCaching="false">
                                </ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="TxtSelrate" />
                                <input type="hidden" runat="server" id="TxtHidRebind" />
                                <input type="hidden" runat="server" id="TxtHisMandatory" />
                            </td>
                        </tr>
                        <tr class="contentBack" id="TR_Package2">
                            <td class="contentField">
                                Diagnostic Procedure Code & Package 2<sup>*</sup></td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtPackage1" runat="server" Style="width: 75%"></asp:TextBox>
                                <asp:DropDownList ID="DdlPackageRat1" runat="server" Width="18%" EnableViewState="true" />
                                <asp:LinkButton ID="LinkButton2" runat="server" OnClientClick="showpre('TR_Package3'); return false;"
                                    Text="Add"></asp:LinkButton>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server"
                                    TargetControlID="TxtPackage1" WatermarkText="Enter at least 3 Character of Package Name"
                                    WatermarkCssClass="watermarked" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender4" BehaviorID="PackageBehavior2"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="OPPackagerateAuto.asmx"
                                    OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage1" UseContextKey="true"
                                    EnableCaching="false">
                                </ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="TxtSelrate1" />
                                <input type="hidden" runat="server" id="TxtHidRebind1" />
                            </td>
                        </tr>
                        <tr class="contentBack" id="TR_Package3">
                            <td class="contentField">
                                Diagnostic Procedure Code & Package 3<sup>*</sup></td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtPackage2" runat="server" Style="width: 75%"></asp:TextBox>
                                <asp:DropDownList ID="DdlPackageRat2" runat="server" Width="18%" EnableViewState="true" />
                                <asp:LinkButton ID="LinkButton3" runat="server" OnClientClick="showpre('TR_Package4'); return false;"
                                    Text="Add"></asp:LinkButton>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender20" runat="server"
                                    TargetControlID="TxtPackage2" WatermarkText="Enter at least 3 Character of Package Name"
                                    WatermarkCssClass="watermarked" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender10" BehaviorID="PackageBehavior3"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="OPPackagerateAuto.asmx"
                                    OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage2" UseContextKey="true"
                                    EnableCaching="false">
                                </ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="TxtSelrate2" />
                                <input type="hidden" runat="server" id="TxtHidRebind2" />
                            </td>
                        </tr>
                        <tr class="contentBack" id="TR_Package4">
                            <td class="contentField">
                                Diagnostic Procedure Code & Package 4<sup>*</sup></td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtPackage3" runat="server" Style="width: 75%"></asp:TextBox>
                                <asp:DropDownList ID="DdlPackageRat3" runat="server" Width="18%" EnableViewState="true" />
                                <asp:LinkButton ID="LinkButton4" runat="server" OnClientClick="showpre('TR_Package5'); return false;"
                                    Text="Add"></asp:LinkButton>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender21" runat="server"
                                    TargetControlID="TxtPackage3" WatermarkText="Enter at least 3 Character of Package Name"
                                    WatermarkCssClass="watermarked" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender11" BehaviorID="PackageBehavior4"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="OPPackagerateAuto.asmx"
                                    OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage3" UseContextKey="true"
                                    EnableCaching="false">
                                </ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="TxtSelrate3" />
                                <input type="hidden" runat="server" id="TxtHidRebind3" />
                            </td>
                        </tr>
                        <tr class="contentBack" id="TR_Package5">
                            <td class="contentField">
                                Diagnostic Procedure Code & Package 5<sup>*</sup></td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtPackage4" runat="server" Style="width: 75%"></asp:TextBox>
                                <asp:DropDownList ID="DdlPackageRat4" runat="server" Width="18%" EnableViewState="true" />
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender22" runat="server"
                                    TargetControlID="TxtPackage4" WatermarkText="Enter at least 3 Character of Package Name"
                                    WatermarkCssClass="watermarked" />
                                <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender12" BehaviorID="PackageBehavior5"
                                    runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="OPPackagerateAuto.asmx"
                                    OnClientItemSelected="PackageSelected" TargetControlID="TxtPackage4" UseContextKey="true"
                                    EnableCaching="false">
                                </ajaxToolkit:AutoCompleteExtender>
                                <input type="hidden" runat="server" id="TxtSelrate4" />
                                <input type="hidden" runat="server" id="TxtHidRebind4" />
                            </td>
                        </tr>
                        <tr valign="top">
                            <td class="contentField">
                                Treatment Cost<span style="color: red">*<asp:RegularExpressionValidator ID="revrrent"
                                    runat="server" ControlToValidate="txttcost" ErrorMessage="Enter Rent In Numbers"
                                    Font-Size="XX-Small" ValidationExpression="^[0-9]*$">Enter Numbers
                                </asp:RegularExpressionValidator></span></td>
                            <td>
                                <input id="txttcost" onkeyup="return validate(this)" onblur="return validate(this)"
                                    type="text" runat="server" style="width: 98%" maxlength="15"  /></td>
                            <td class="contentField">
                                Cost (In Words)</td>
                            <td>
                                <asp:TextBox ID="Txttcostwords" runat="server" Width="98%" EnableViewState="true"
                                    MaxLength="200" ReadOnly="true"></asp:TextBox>
                                <input type="hidden" runat="server" id="HidCostWords" />
                            </td>
                        </tr>
                        <tr class="contentBack">
                            <td class="contentField"  style="width:16.5%">Claim Request Amount/Bill Amount<sup>*</sup></td>
                            <td style="width:25%"><asp:TextBox ID="txtTreatmentCost" runat="server"  Width="98%" onkeyup="return Amtinwords1(this);"></asp:TextBox> </td>
                            <td class="contentField"  style="width:25%" id="Td_TcinWrds" runat="server" visible="false">Treatment cost (in words)</td>
                            <td style="width:25%"><input id="txtTreatmentcostinwords" runat="server" type="text" style="width: 98%; background-color: #f8f8ff" maxlength="200" visible="false"/></td>
                        </tr>
                        <tr >
                            <td class="contentField">
                                Provider Remarks</td>
                            <td colspan="3">
                                <input id="txtProviderRemarks" runat="server" style="width: 98%;" type="text" maxlength="200" /></td>
                        </tr>
                        <tr id="Tr_earlierrefno" runat="server" visible="false">
                            <td class="contentField">
                                Earlier Related Preauth Ref. No.</td>
                            <td colspan="2">
                                <asp:TextBox ID="txtRelatedRefNo" runat="server" MaxLength="30" Width="98%"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Button ID="btnRelRefAdd" runat="server" Text="Add" CssClass="formbutton" Width="100px"
                                    OnClientClick="return validateRelatedRenNo();" OnClick="btnRelRefAdd_Click" />
                            </td>
                        </tr>
                        <tr class="contentBack">
                            <td>
                            </td>
                            <td colspan="2">
                                <asp:UpdatePanel ID="UpdatePanel13" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView RowStyle-CssClass="content" ID="GV_RelRefNo" runat="server" Width="100%"
                                            HeaderStyle-CssClass="gridheader" AutoGenerateColumns="False" AllowSorting="True"
                                            HorizontalAlign="Left" CaptionAlign="Left" Visible="false" OnRowCommand="GV_RelRefNo_RowCommand"
                                            OnRowDataBound="GV_RelRefNo_RowDataBound" OnRowDeleting="GV_RelRefNo_RowDeleting">
                                            <Columns>
                                                <asp:BoundField DataField="REFNO" HeaderText="Ref. No." Visible="false"></asp:BoundField>
                                                <asp:BoundField DataField="REL_REFNO" HeaderText="Related Ref. No."></asp:BoundField>
                                                <asp:ButtonField CommandName="Delete" Text="Delete" HeaderText="Delete" ButtonType="Link" />
                                            </Columns>
                                            <HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
                                            <AlternatingRowStyle BackColor="GhostWhite" />
                                        </asp:GridView>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btnRelRefAdd" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                            <td>
                            </td>
                        </tr>
                        <tr class="headerContent">
                            <td colspan="2">
                                Upload Files / Reports / ID Details (
                                <asp:Label ID="lblupl_1" runat="server"></asp:Label>
                                )<sup>*</sup></td>
                            <td colspan="2">
                                Remarks</td>
                        </tr>
                        <tr id="Tr_File1" runat="server" visible="true" class="contentBack">
                            <td colspan="2">
                                1.&nbsp;
                                <asp:FileUpload ID="File1" runat="server" /><asp:LinkButton ID="LnkBtn1" OnClick="LnkBtn1_Click"
                                    runat="server" Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark1" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                        <tr id="Tr_File2" runat="server" visible="true">
                            <td colspan="2">
                                2.&nbsp;
                                <asp:FileUpload ID="File2" runat="server" /><asp:LinkButton ID="LnkBtn2" OnClick="LnkBtn2_Click"
                                    runat="server" Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark2" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                        <tr id="Tr_File3" runat="server" visible="true" class="contentBack">
                            <td colspan="2">
                                3.&nbsp;
                                <asp:FileUpload ID="File3" runat="server" /><asp:LinkButton ID="LnkBtn3" runat="server"
                                    Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark3" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                        <tr class="headerContent">
                            <td colspan="2">
                                Upload Video Files(
                                <asp:Label ID="lblvidupl_1" runat="server"></asp:Label>
                                )</td>
                            <td colspan="2">
                                Remarks</td>
                        </tr>
                        <tr id="Tr_File4" runat="server" visible="true">
                            <td colspan="2">
                                4.&nbsp;
                                <asp:FileUpload ID="File4" runat="server" /><asp:LinkButton ID="LnkBtn4" runat="server"
                                    Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark4" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                        <tr class="headerContent" id="Tr_header3" runat="server" visible="false">
                            <td colspan="2">
                                Need More Info Files (
                                <asp:Label ID="lblupl_2" runat="server"></asp:Label>
                                )</td>
                            <td colspan="2">
                                Remarks</td>
                        </tr>
                        <tr id="Tr_File5" runat="server" visible="false">
                            <td colspan="2">
                                5.&nbsp;
                                <asp:FileUpload ID="File5" runat="server" /><asp:LinkButton ID="LnkBtn5" runat="server"
                                    Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark5" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                        <tr id="Tr_File6" runat="server" visible="false">
                            <td colspan="2">
                                6.&nbsp;
                                <asp:FileUpload ID="File6" runat="server" /><asp:LinkButton ID="LnkBtn6" runat="server"
                                    Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark6" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                        <tr id="Tr_File7" runat="server" visible="false">
                            <td colspan="2">
                                7.&nbsp;
                                <asp:FileUpload ID="File7" runat="server" /><asp:LinkButton ID="LnkBtn7" runat="server"
                                    Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark7" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                        <tr id="Tr_File8" runat="server" visible="false">
                            <td colspan="2">
                                8.&nbsp;
                                <asp:FileUpload ID="File8" runat="server" /><asp:LinkButton ID="LnkBtn8" runat="server"
                                    Visible="false"></asp:LinkButton></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtremark8" runat="server" MaxLength="150" Width="98%"></asp:TextBox></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <asp:HiddenField ID="hdnCardNo" runat="server" />
                    <asp:HiddenField ID="HidTpaid" runat="server" />
                    <asp:Button ID="btnSubmit" runat="server" Text="Draft Submit" OnClientClick="return FinalValidate('Submit');"
                        CssClass="formbutton" Width="120px" Visible="false" OnClick="BtnSaveYes_Click" />
                    &nbsp;
                    <asp:Button ID="btnpreauthsubmit" runat="server" Text="Claim Submit" CssClass="formbutton"
                        Width="120px" Visible="false" OnClick="BtnSaveYes_Click" OnClientClick="return PreauthFinalValidation();"/>
                    &nbsp;
                    <asp:Button runat="server" ID="BtnUnlock" Text="Unlock" CssClass="formbutton" Visible="false"
                        OnClick="BtnUnlock_Click" />
                    &nbsp;
                    <input id="Reset1" type="reset" value="Reset" style="width: 120px" class="formbutton"
                        visible="false" runat="server" onclick="Reset1_Click" />
                </td>
            </tr>
        </table>
        <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Label ID="lblMessage" runat="server" CssClass="bluecontentbold"></asp:Label>
                <br />
                <br />
                <asp:HiddenField ID="hidRefno" runat="server" />
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="DdlProvider" />
                <asp:PostBackTrigger ControlID="btnSubmit" />
                <asp:AsyncPostBackTrigger ControlID="btnRelRefAdd" />
                <asp:AsyncPostBackTrigger ControlID="txtempdiagnocenter" />
                <asp:AsyncPostBackTrigger ControlID="GV_RelRefNo" />
            </Triggers>
        </asp:UpdatePanel>
        
        <asp:Panel ID="pnlEnrolmentSave" runat="server" Style="display: none;width: 300px;" CssClass="modalPopup">
        <div class="headerContent1">
            Enrolment Type
        </div>
        <br />
        <span class="contentField">Enrolment Type is not available. Do you want to save?</span>        
        <div style="text-align: center;">
            <asp:Button Text="Yes" runat="server" ID="btnSaveYes" CssClass="formbutton" OnClick="BtnSaveYes_Click" />
            &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo" CssClass="formbutton" OnClick="BtnSaveNo_Click"/>  
            <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel" CssClass="formbutton" style="display:none" />             
        	<input type="hidden" id="Hidden1" runat="server" />
        </div>
    </asp:Panel>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave" runat="server" BackgroundCssClass="modalBackground"
        TargetControlID="Hidden1" BehaviorID="MPsave" RepositionMode="None"
        PopupControlID="pnlEnrolmentSave" CancelControlID="btnSaveCancel" PopupDragHandleControlID="pnlEnrolmentSave" />

        
        <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server"
            TargetControlID="UpdatePanel5">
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
        <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" Style="display: none;">
            <div class="container">
                <div class="header">
                    Saving...</div>
                <div class="body">
                    <img src="../imagesNew/activity.gif" alt="" />
                </div>
            </div>
        </asp:Panel>
    </form>
</body>
</html>
