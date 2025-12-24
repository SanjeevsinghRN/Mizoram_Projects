<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimReRequest.aspx.cs" Inherits="CGHS_ClaimReRequest" ValidateRequest="false" EnableEventValidation="false"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Payer Claims Penalty Management Platform </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
 <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>

<script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
<script type="text/javascript" language="JavaScript">
document.write(getCalendarStyles());
</script>

<script type="text/javascript" language="JavaScript" id="jscal1x">
var cal1x = new CalendarPopup("testdiv1");
 </script>
 <script type="text/javascript" language="javascript">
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
    $find('MPsave').hide(); 
}
function date1()
{
if(document.getElementById('<%=txtToDate.ClientID%>').value)
 { 
 var date1=document.getElementById('<%=txtFromDate.ClientID%>').value;
 var date2=document.getElementById('<%=txtToDate.ClientID%>').value;
 if(compareDate(date1,date2)==false)
{
 document.getElementById('<%=txtToDate.ClientID%>').value="";
 return false;
}
else
{
if(!maxdate(366))
{
return false;
}
else
{
return true;
}
}
}
}

function maxdate(maxval)
{
if(document.getElementById('<%=txtToDate.ClientID%>').value)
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
 else
 {
 return true;
 }
}

}

function ShowSubmit1Button() 
{
    document.getElementById("<%=BTNsubmit.ClientID %>").style.display='';
}
     function clearTreatmentType()
     {
         var RB1 = document.getElementById("<%=optTreatmentType.ClientID%>");
    var radio = RB1.getElementsByTagName("input");
   
    if(radio[0].checked == true)
    {
        document.getElementById('<%=txtSurgeryDate.ClientID %>').value="";

            document.getElementById("<%=ddlSurgeryHour.ClientID%>").selectedIndex =0;
            document.getElementById('<%=TxtSurgeryMin.ClientID %>').value="0";
            document.getElementById("<%=ddlSurgeryAmPm.ClientID%>").selectedIndex =0;
        }
   
    }
function validate()
{   
    var dt=document.getElementById('<%=txtFromDate.ClientID %>'); 
    if(dt.value.length<3)
    {
        alert("Enter Admission Date and Time ");
        document.getElementById("<%=txtFromDate.ClientID%>").focus();
        return false;
    }
    
    var dt1=document.getElementById('<%=txtToDate.ClientID %>'); 
    if(dt1.value.length<3)
    {
        alert("Enter Discharge Date and Time ");
        document.getElementById("<%=txtToDate.ClientID%>").focus();
        return false;
    }

     if (document.getElementById('<%=TxtDocName1.ClientID %>').value.length < 3)
 {
         alert("Please Enter Treating Doctor Name1");
 document.getElementById('<%=TxtDocName1.ClientID %>').focus();
         return false;
     }
     if (document.getElementById('<%=TxtDocName1.ClientID%>').value.length > 0) {
         if( !chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocName1.ClientID%>").value, "Treating Doctor Name1"))
            {
                return false;
            }
     } 
     if ( document.getElementById('<%=ddlDocDesign1.ClientID %>').value == "Select")
 {
 alert("Please Select Doctor Designation1");
 document.getElementById('<%=ddlDocDesign1.ClientID %>').focus();
         return false;
 } 
     if (document.getElementById('<%=txtdphone1.ClientID%>').value.length > 0) {
         if( !chkSpecialCharsByCntrl(document.getElementById("<%=txtdphone1.ClientID%>").value, "Doctor's Phone No1"))
            {
                return false;
            }
     }
if(document.getElementById('<%=txtregno1.ClientID %>').value.length<3)
 {
 alert("Please Enter the Doctor Registration No1");
 document.getElementById('<%=txtregno1.ClientID %>').focus(); 
        return false;
 } 
 if (document.getElementById('<%=txtregno1.ClientID%>').value.length > 0) {
         if( !chkSpecialCharsByCntrl(document.getElementById("<%=txtregno1.ClientID%>").value, "Doctor Registration No"))
            {
                return false;
            } 
} 
 if ((document.getElementById('<%=TxtDocName2.ClientID%>').value.length > 0 || document.getElementById('<%=ddlDocDesign2.ClientID %>').value != "Select" || document.getElementById('<%=txtregno2.ClientID%>').value.length > 0) )
 {

if (document.getElementById('<%=TxtDocName2.ClientID %>').value.length < 3)
 {
         alert("Please Enter Treating Doctor Name 2");
 document.getElementById('<%=TxtDocName2.ClientID %>').focus();
         return false;
     }
     if (document.getElementById('<%=TxtDocName2.ClientID%>').value.length > 0) {
         if(!chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocName2.ClientID%>").value, "Treating Doctor Name 2"))
            {
                return false;
            } 
     } 
     if (document.getElementById('<%=ddlDocDesign2.ClientID %>').value == "Select")
 {
 alert("Please Select Doctor Designation2");
 document.getElementById('<%=ddlDocDesign2.ClientID %>').focus();
         return false;
 }

if(document.getElementById('<%=txtregno2.ClientID %>').value.length<3)
 {
 alert("Please Enter the Doctor Registration No 2");
 document.getElementById('<%=txtregno2.ClientID %>').focus(); 
     return false;
 } 
     if (document.getElementById('<%=txtregno2.ClientID%>').value.length > 0) {
         if(!chkSpecialCharsByCntrl(document.getElementById("<%=txtregno2.ClientID%>").value, "Doctor Registration No 2"))
            {
                return false;
            } 
 } 
}
if (document.getElementById('<%=txtdphone2.ClientID%>').value.length > 0) {
         if(!chkSpecialCharsByCntrl(document.getElementById("<%=txtdphone2.ClientID%>").value, "Doctor's Phone No 2"))
            {
                return false;
            } 
     }

if ((document.getElementById('<%=TxtDocName3.ClientID%>').value.length > 0 || document.getElementById('<%=ddlDocDesign3.ClientID %>').value != "Select" || document.getElementById('<%=txtregno3.ClientID%>').value.length > 0) )
 {

if (document.getElementById('<%=TxtDocName3.ClientID %>').value.length < 3)
 {
         alert("Please Enter Treating Doctor Name 3");
 document.getElementById('<%=TxtDocName3.ClientID %>').focus();
         return false;
     }
     if (document.getElementById('<%=TxtDocName3.ClientID%>').value.length > 0) {
         if(!chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocName3.ClientID%>").value, "Treating Doctor Name 3"))
            {
                return false;
            } 
     } 
     if (document.getElementById('<%=ddlDocDesign3.ClientID %>').value == "Select")
 {
 alert("Please Select Doctor Designation3");
 document.getElementById('<%=ddlDocDesign3.ClientID %>').focus();
         return false;
 }

if(document.getElementById('<%=txtregno3.ClientID %>').value.length<3)
 {
 alert("Please Enter the Doctor Registration No 3");
 document.getElementById('<%=txtregno3.ClientID %>').focus(); 
     return false;
 } 
     if (document.getElementById('<%=txtregno3.ClientID%>').value.length > 0) {
         if(!chkSpecialCharsByCntrl(document.getElementById("<%=txtregno3.ClientID%>").value, "Doctor Registration No 3"))
            {
                return false;
            }
 } 
}
if (document.getElementById('<%=txtdphone3.ClientID%>').value.length > 0) {
         if(!chkSpecialCharsByCntrl(document.getElementById("<%=txtdphone3.ClientID%>").value, "Doctor's Phone No 3"))
            {
                return false;
            }
     }
    
//     if(dt.value.length>0)
//     {
//         if (isDate1(dt.value)==false)
//         {
//             alert("Please enter valid Admission date and time ");
//	         dt.focus();
//	         return false;
//         }
//     }

//     if(dt1.value.length>0)
//     {
//         if (isDate1(dt1.value)==false)
//         {
//             alert("Please enter valid Discharge date and time ");
//	         dt1.focus();
//	         return false;
//         }
//     }
   
    //SurgeryDate Validation - 14/06/2016
    var RB1 = document.getElementById("<%=optTreatmentType.ClientID%>");
    var radio = RB1.getElementsByTagName("input");
    var label = RB1.getElementsByTagName("label");
   
    if(radio[0].checked == false && radio[1].checked == false)
    {
        alert("Please select Treatement Type ");
        radio[0].focus();
        return false;
    }
   
    if(radio[1].checked == true)
    {
        var Sdt=document.getElementById('<%=txtSurgeryDate.ClientID %>'); 
        if(Sdt.value.length<3)
        {
            alert("Enter Surgery Date and Time ");
            document.getElementById("<%=txtSurgeryDate.ClientID%>").focus();
            return false;
        }
    }

    if(document.getElementById("<%=TextPolicyno.ClientID%>").value.length<3)
    {
        alert("Enter Policy Number");
        document.getElementById("<%=TextPolicyno.ClientID%>").focus();
        return false;
    }
     
    if(document.getElementById("<%=TextFinalDiag.ClientID%>").value.length<3)
    {
        alert("Enter Final Diagnosis");
        document.getElementById("<%=TextFinalDiag.ClientID%>").focus();
        return false;
    }
    
    if(document.getElementById("<%=ddlDischargetype.ClientID%>").value=="0")
    {
    alert("Please Select Discharge Type ");
    document.getElementById("<%=ddlDischargetype.ClientID%>").focus();
    return false;
    }

   //implants used validation - added by Nithya on 18/3/2014
   var RB1 = document.getElementById("<%=optImplantsUsed.ClientID%>");
   var radio = RB1.getElementsByTagName("input");
   var label = RB1.getElementsByTagName("label");
   
   if(radio[0].checked == false && radio[1].checked == false)
   {
        alert("Please select Implants Used ");
        radio[0].focus();
        return false;
   }
   
   if(radio[0].checked == true)
   {
        //alert("SelectedText = " + label[0].innerHTML);
        //alert("SelectedValue = " + radio[0].value);           
        

        var implantOption = document.getElementById("<%=ddlImplantsOption.ClientID%>");
        if (implantOption.selectedIndex == 0) {
            alert("Please select Implants option ");
            implantOption.focus();
            return false;
        }

        if (implantOption[implantOption.selectedIndex].text.toLowerCase() == "stent") {
            var implantCount = document.getElementById("<%=ddlImplantsCount.ClientID%>");
            if (implantCount.selectedIndex == 0) {
                alert("Please select No of Stend Used ");
                implantCount.focus();
                return false;
            }            
            }

            var ImplantFileCnt = 1;
       if (implantOption[implantOption.selectedIndex].text.toLowerCase() == "stent") {
           ImplantFileCnt = document.getElementById("<%=ddlImplantsCount.ClientID%>").selectedIndex;
       }
       var imptype = new Array("<%=ddlImplantsType.ClientID%>", "<%=ddlImplantsType2.ClientID%>", "<%=ddlImplantsType3.ClientID%>", "<%=ddlImplantsType4.ClientID%>", "<%=ddlImplantsType5.ClientID%>");
       var impname = new Array("<%=txtImplantsName.ClientID%>", "<%=txtImplantsName2.ClientID%>", "<%=txtImplantsName3.ClientID%>", "<%=txtImplantsName4.ClientID%>", "<%=txtImplantsName5.ClientID%>");
       var impbarcode = new Array("<%=txtImplantsBarCodeNo.ClientID%>", "<%=txtImplantsBarCodeNo2.ClientID%>", "<%=txtImplantsBarCodeNo3.ClientID%>", "<%=txtImplantsBarCodeNo4.ClientID%>", "<%=txtImplantsBarCodeNo5.ClientID%>");
       var impexpdate = new Array("<%=txtImplantsExpiryDate.ClientID%>", "<%=txtImplantsExpiryDate2.ClientID%>", "<%=txtImplantsExpiryDate3.ClientID%>", "<%=txtImplantsExpiryDate4.ClientID%>", "<%=txtImplantsExpiryDate5.ClientID%>");
       var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
       var upld_control = new Array("<%=UploadFileImplants.ClientID%>", "<%=UploadFileImplants2.ClientID%>", "<%=UploadFileImplants3.ClientID%>", "<%=UploadFileImplants4.ClientID%>", "<%=UploadFileImplants5.ClientID%>");
       var upload_size = '<%=ViewState["upload_size"]%>';
       var upload_size_mb = Math.floor(upload_size / 1024);
       upload_size_mb = Math.floor(upload_size_mb / 1024);

       if (implantOption[implantOption.selectedIndex].text.toLowerCase() == "other implant") {
           for (xq = 0; xq < 5; xq++) {
               if (document.getElementById(imptype[xq]).selectedIndex != 0 ||  document.getElementById(impname[xq]).value.length != 0 || document.getElementById(impbarcode[xq]).value.length != 0 || document.getElementById(impexpdate[xq]).value.length != 0 || document.getElementById(upld_control[xq]).value.length > 3)
               {
                   if(xq > 0)
                   {
                       ImplantFileCnt = ImplantFileCnt +1;
                   }
               }
           }
       }

       for (var i = 0; i < ImplantFileCnt; i++) {
           if (document.getElementById(imptype[i]).selectedIndex == 0) {
               alert("Please select implants type  " + (i + 1) );
               document.getElementById(imptype[i]).focus();
               return false;
           }
           if (document.getElementById(impname[i]).value.length == 0) {
               alert("Please enter Name/Brand Name/Model " + (i + 1) );
               document.getElementById(impname[i]).focus();
               return false;
           }

           if (document.getElementById(impname[i]).value.length > 0) {
               if (!chkSpecialCharsByCntrl(document.getElementById(impname[i]).value, "Name/Brand Name/Model " + (i + 1))) {
                   return false;
               }
           }

           if (document.getElementById(impbarcode[i]).value.length == 0) {
               alert("Please enter Bar Code Number" + (i + 1) );
               document.getElementById(impbarcode[i]).focus();
               return false;
           }

           if (document.getElementById(impbarcode[i]).value.length > 0) {
               if (!chkSpecialCharsByCntrl(document.getElementById(impbarcode[i]).value, "Bar Code Number " + (i + 1))) {
                   return false;
               }
           }

           if (document.getElementById(impexpdate[i]).value.length == 0) {
               alert("Please enter Expiry Date" + (i + 1) );
               document.getElementById(impexpdate[i]).focus();
               return false;
           }


           if (document.getElementById(upld_control[i]) && document.getElementById(upld_control[i]).value.length > 3) {
               var upload_filelength = '<%=ViewState["upload_filelength"]%>';
			   if (parseInt(document.getElementById(upld_control[i]).value.length) > upload_filelength) {
                   alert('The fileName ' + document.getElementById(upld_control[i]).value + ' length should be less than or equal to ' + upload_filelength +'. Please rename and upload... ');
                   return false;
               }
               if (document.getElementById(upld_control[i]).value.search(regexpr) == -1) {
                   alert("Only PDF,GIF,JPEG and JPG File Format is Allowed ");
                   return false;
               }
               if (parseInt(document.getElementById(upld_control[i]).files[0].size) > upload_size) {
                   alert('Uploaded Bar Code Image or Sticker With Size Less Than or Equal to ' + upload_size_mb + ' MB ');
                   return false;
               }
           }
           //else {
           //    alert("Please Upload Bar Code Image or Sticker ");
           //    return false;
           //}
           for (y = 0; y < ImplantFileCnt; y++) {
               if (document.getElementById(upld_control[i]).value.length > 3 && document.getElementById(upld_control[y]).value.length > 3) {
                   if (i != y) {
                       if (document.getElementById(upld_control[i]).value.toLowerCase() == document.getElementById(upld_control[y]).value.toLowerCase()) {
                           alert("Uploaded Bar Code Image or Sticker Name " + document.getElementById(upld_control[y]).value + " is duplicated ");
                           return false;
                       }
                   }
               }
           }


       }


        }


    var spChar = new Array("<%=TextPholder.ClientID%>", "<%=TextPolicyno.ClientID%>", "<%=TextFinalDiag.ClientID%>", "<%=TextProcedureDesc.ClientID%>", "<%=txtDischargeRemarks.ClientID%>");
    var spCharText =new Array("Employee/ Primary Insured/ Main Member Name", "Policy No./Family Card No", "Final Diagnosis", "Procedure description", "Discharge Summary Remarks" );
    for (var i = 0; i < 5; i++) {
        if (document.getElementById(spChar[i]).value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById(spChar[i]).value, spCharText[i])) {
                return false;
            }
        }
    }

    if (document.getElementById("<%=TxtClaimBillAmt.ClientID%>").value.length > 0) {
        if (!isDouble(document.getElementById("<%=TxtClaimBillAmt.ClientID%>"), "Total Claimed Bill")) {
            return false;
        }
    }
    

    var spRemarks = new Array("<%=txtremark1.ClientID%>", "<%=txtremark2.ClientID%>", "<%=txtremark3.ClientID%>", "<%=txtremark4.ClientID%>", "<%=txtremark5.ClientID%>", "<%=txtremark6.ClientID%>", "<%=txtremark7.ClientID%>", "<%=txtremark8.ClientID%>", "<%=txtremark9.ClientID%>", "<%=txtremark10.ClientID%>", "<%=txtremark11.ClientID%>", "<%=txtremark12.ClientID%>", "<%=txtremark13.ClientID%>", "<%=txtremark14.ClientID%>", "<%=txtremark15.ClientID%>", "<%=txtremark16.ClientID%>", "<%=txtremark17.ClientID%>", "<%=txtremark18.ClientID%>", "<%=txtremark19.ClientID%>", "<%=txtremark20.ClientID%>", "<%=txtVideoRemarks1.ClientID%>", "<%=txtVideoRemarks2.ClientID%>", "<%=txtVideoRemarks3.ClientID%>", "<%=txtVideoRemarks4.ClientID%>", "<%=txtVideoRemarks5.ClientID%>");
    var spRemarksText = new Array( "Upload Claim Reports 1", "Upload Claim Reports 2", "Upload Claim Reports 3", "Upload Claim Reports 4", "Upload Claim Reports 5", "Upload Investigation Reports 1", "Upload Investigation Reports 2", "Upload Investigation Reports 3", "Upload Investigation Reports 4", "Upload Investigation Reports 5", "Upload Bills & Prescriptions 1", "Upload Bills & Prescriptions 2", "Upload Bills & Prescriptions 3", "Upload Bills & Prescriptions 4", "Upload Bills & Prescriptions 5", "More Information 1", "More Information 2", "More Information 3", "More Information 4", "More Information 5", "Upload Video Files 1", "Upload Video Files 2", "Upload Video Files 3", "Upload Video Files 4", "Upload Video Files 5" );
    for (var i = 0; i < 25; i++) {
        if (document.getElementById(spRemarks[i]) !=null && document.getElementById(spRemarks[i]).value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById(spRemarks[i]).value, spRemarksText[i])) {
                return false;
            }
        }
    }
  //END

    if(ValidateFileExtAndUpload() == false)
    {
        return false;
    }
    if(ValidateDuplicateFileUpload() == false)
    {
        return false;
    }
    
    if(ValidateVideoFileExtAndUpload() == false)
    {
    return false;
    }
    if(ValidateDuplicateVideoFileUpload() == false)
    {
    return false;
    }  
    
    var regexpr=/(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
    var control=new Array("<%=ftpUploadFiles1.ClientID%>");
    var flag=true; 
    // added by karthi 28/04/2014
    var upload_size = '<%=ViewState["upload_size"]%>';
    var upload_size_mb = Math.floor(upload_size/1024);
    upload_size_mb = Math.floor(upload_size_mb/1024);

    for(var i=0;i<1;i++)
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
                    //alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed ... ');
                    alert('Upload Discharge File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                    return false;
                }
                var upload_filelength = '<%=ViewState["upload_filelength"]%>';
                if (parseInt(document.getElementById(control[i]).value.length) > upload_filelength) {
                    alert('The Discharge fileName ' + document.getElementById(control[i]).value + ' length should be less than or equal to ' + upload_filelength +'. Please rename and upload... ');
                    return false;
                }
            }
        }
    }

    if(!flag)
    {
        alert("Only PDF,JPEG and JPG File Format is Allowed ");
        return false;
    }
    if(Confirmation('confirm') == false)
    {
        return false;
    }  
    
    
    document.getElementById("<%=BTNsubmit.ClientID %>").style.display='none'; 
    setTimeout("ShowSubmit1Button();",30000); 
    return true;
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
    function ValidateDuplicateFileUpload()
    {
        var control=new Array("<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>","<%=File4.ClientID%>","<%=File5.ClientID%>","<%=File6.ClientID%>","<%=File7.ClientID%>","<%=File8.ClientID%>","<%=File9.ClientID%>","<%=File10.ClientID%>","<%=File11.ClientID%>","<%=File12.ClientID%>","<%=File13.ClientID%>","<%=File14.ClientID%>","<%=File15.ClientID%>","<%=File16.ClientID%>","<%=File17.ClientID%>","<%=File18.ClientID%>","<%=File19.ClientID%>","<%=File20.ClientID%>");
        var x=0;
        var y=0;
    for(x=0;x<20;x++)
     { 
    for(y=0;y<20;y++)
     {
        if(document.getElementById(control[x]).value.length >3 && document.getElementById(control[y]).value.length >3)
        {
        if (x!=y)
        {
            if(document.getElementById(control[x]).value.toLowerCase()== document.getElementById(control[y]).value.toLowerCase())
         { 
         //y++;
         alert("Uploaded File Name " + document.getElementById(control[y]).value + " is Duplicated, Please check the File "); 
         return false;
         }
         }
         }
     }
     }

}

   function ValidateDuplicateVideoFileUpload()
    {
    var control=new Array("<%=FileVideo1.ClientID%>","<%=FileVideo2.ClientID%>","<%=FileVideo3.ClientID%>","<%=FileVideo4.ClientID%>","<%=FileVideo5.ClientID%>");
        var x=0;
        var y=0;
        
    for(x=0;x<5;x++)
     { 
    for(y=0;y<5;y++)
     {
        if(document.getElementById(control[x]).value.length >3 && document.getElementById(control[y]).value.length >3)
        {
        if (x!=y)
        {
            if(document.getElementById(control[x]).value.toLowerCase()== document.getElementById(control[y]).value.toLowerCase())
         {
             //y += 6;
             alert("Uploaded Video File Name " + document.getElementById(control[y]).value + " is Duplicated,, Please check the File "); 
         return false;
         }
         }
         }
     }
     }

}

function ValidateFileExtAndUpload()
{
    var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
    var flag=true;
    var control=new Array("<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>","<%=File4.ClientID%>","<%=File5.ClientID%>","<%=File6.ClientID%>","<%=File7.ClientID%>","<%=File8.ClientID%>","<%=File9.ClientID%>","<%=File10.ClientID%>","<%=File11.ClientID%>","<%=File12.ClientID%>","<%=File13.ClientID%>","<%=File14.ClientID%>","<%=File15.ClientID%>","<%=File16.ClientID%>","<%=File17.ClientID%>","<%=File18.ClientID%>","<%=File19.ClientID%>","<%=File20.ClientID%>");
    var isupload=false;
    // added by karthi 28/04/2014 
    var upload_size = '<%=ViewState["upload_size"]%>';
    var upload_size_mb = Math.floor(upload_size/1024);
    upload_size_mb = Math.floor(upload_size_mb/1024);
   
   for(i=0;i<20;i++)
     {
       if (document.getElementById(control[i]).value.length > 3) {
           // added by karthi 28/04/2014 
           if (parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
               //alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed ... ');
               alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
               return false;
           }

           var upload_filelength = '<%=ViewState["upload_filelength"]%>';
           if (parseInt(document.getElementById(control[i]).value.length) > upload_filelength) {
               alert('The fileName ' + document.getElementById(control[i]).value + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload... ');
               return false;
           }
       }
     }
    
     for(i=0;i<20;i++)
     { 
         if(document.getElementById(control[i]).value.length>3)
         {     
             if(document.getElementById(control[i]).value.search(regexpr)==-1)  
             {
                 flag=false;
                 break;
             }
             else
             {
                 isupload=true;
             }
         }
     } 
     var j=0;
    
     for(i=0;i<20;i++)
     { 
         
         if(document.getElementById(control[i]).disabled == true)
         {
         j++; 
         }
     }
     if(j==20)
     {
     return true;
     }
     if(!flag)
     { 
         alert("Only pdf, jpg and jpeg File Format is Allowed ");
         return false;
     } 
     else if(!isupload)
     {
         if(document.getElementById('<%=hidUpload.ClientID %>').value=='0')
         {
             document.getElementById('<%=hidUpload.ClientID %>').value= 1;
             alert("File is not uploaded it's optional if needed please upload. ");
             return false;
         }         
     } 
}


function ValidateVideoFileExtAndUpload()
{
    var regexpr = /(.AVI|.FLV|.3GP|.MP4|.WMV|.MKV|.MPG|.avi|.flv|.3gp|.mp4|.wmv|.mkv|.mpg)$/;
    var flag=true;
   var control=new Array("<%=FileVideo1.ClientID%>","<%=FileVideo2.ClientID%>","<%=FileVideo3.ClientID%>","<%=FileVideo4.ClientID%>","<%=FileVideo5.ClientID%>");
    var isupload=false;
    
    // added by karthi 28/04/2014 
    var upload_size = '<%=ViewState["vid_upload_size"]%>';
    var upload_size_mb = Math.floor(upload_size/1024);
    upload_size_mb = Math.floor(upload_size_mb/1024);
   
    for (i = 0; i < 5; i++) {
        if (document.getElementById(control[i]).value.length > 3) {
            // added by karthi 28/04/2014 
            if (parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                //alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed ... ');
                alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                return false;
            }

            var upload_filelength = '<%=ViewState["upload_filelength"]%>';
            if (parseInt(document.getElementById(control[i]).value.length) > upload_filelength) {
                alert('The fileName ' + document.getElementById(control[i]).value + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload... ');
                return false;
            }
        }
    }
    
     for(i=0;i<5;i++)
     { 
         if(document.getElementById(control[i]).value.length>3)
         {     
             if(document.getElementById(control[i]).value.search(regexpr)==-1)  
             {
                 flag=false;
                 break;
             }
             else
             {
                 isupload=true;
             }
         }
     } 
     var j=0;
    
     for(i=0;i<5;i++)
     { 
         
         if(document.getElementById(control[i]).disabled == true)
         {
         j++; 
         }
     }
     if(j==5)
     {
     return true;
     }
     if(!flag)
     { 
         alert("Only avi, flv, wmv, mp4, mkv, mpg and 3gp File Format is Allowed ");
         return false;
     } 
    
}

function isNumberKey(evt)
{
var charCode = (evt.which) ? evt.which : event.keyCode
if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57))
 return false;

return true;
}
 </script> 

</head>
<body ondragstart="return false" draggable="false" onload="if(top.location!=document.location){parent.resizeCaller();}">
 <form id="form1" runat="server" autocomplete="off">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<div style="width:100%;" class="headerContent"> Claim Ref ID: <asp:Label ID="LBLRefId" runat="server"></asp:Label> </div>
 <table style="width:100%;" class="content">
 <tr>
 <td class="gridheader" colspan="4">
 Patient Information
 </td>
 </tr>
 <tr>
 <td class="contentField" style="width:25%" >
 Patient Name</td>
 <td style="width:25%">
 <asp:Label ID="lblpname" runat="server" ></asp:Label></td>
 <td class="contentField" style="width:25%">
 Age</td>
 <td style="width:293px">
 <asp:Label ID="lblage" runat="server" ></asp:Label>
 
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 <asp:Label ID="Lblcorporatelabel" runat="server" >Employer/Cooperative Society</asp:Label></td>
 <td >
 <asp:Label ID="lblcorporate" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Sex</td>
 <td >
 <asp:Label ID="lblsex" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Employee ID</td>
 <td >
 <asp:Label ID="lblcid" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Employee/Main Member Name</td>
 <td >
 <asp:Label ID="lblempname" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
TPA/Payer</td>
 <td>
 <asp:Label ID="lbltpa" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Relation</td>
 <td >
 <asp:Label ID="lblrelation" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Policy/Family Card No.</td>
 <td >
 <asp:Label ID="lblpolno" runat="server" ></asp:Label></td>
 <td class="contentField" >
 URN Number</td>
 <td >
 <asp:Label ID="lbltpaid" runat="server" ></asp:Label></td>
 </tr>
 
<tr>
    <td class="contentField">Enrolled Type</td>
    <td class="content" ><asp:Label ID="lblEnrolmentTypeDesc" runat="server" /> 
    <asp:HiddenField ID="hidEnrolmentType" runat="server" />
    </td>
    <%--Karthick Aadhar Card No on 19/01/2015--%>

    <td class="contentField"><asp:Label id="lblAadharText" runat="server" style="width: 85%;" Visible="false"></asp:Label></td>
    <td class="content"> <asp:Label id="LblAadharCardNo" runat="server" style="width: 85%;" Visible="false"></asp:Label></td>
</tr>
 
 <tr>
 <td class="contentField" >
 Patient IP No.</td>
 <td >
 <asp:Label ID="LBLIPNo" runat="server"></asp:Label></td>
 <td class="contentField" >
 Preauth Ref No.</td>
 <td >
 <asp:Label ID="lblpreqno" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField">
 Address</td>
 <td >
 <asp:Label ID="lbladdr" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Policy/Card Type</td>
 <td >
 <asp:Label ID="lblpoltype" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 E-Mail ID</td>
 <td >
 <asp:Label ID="lblmail" runat="server" ></asp:Label></td>
 <td class="contentField" >
 Phone No.</td>
 <td >
 <asp:Label ID="lblmobile" runat="server" ></asp:Label></td>
 </tr>

 <tr style="display:none">
    <td colspan="4">
         <table style="width:100%">
            <tr>                
                <td style="width: 25%;" class="contentField">Date of Birth of the Member</td>
                <td style="width: 25%;" ><asp:Label ID="lblDateOfBirth" runat="server"></asp:Label>
                    <asp:HiddenField ID="hidTotalClaimAmount" runat="server" Value="0"></asp:HiddenField>
                    <asp:HiddenField id="hidpreauthamt" runat="server" />
                </td>
                <td style="width: 25%;" class="contentField">Payer Zone</td>
                <td style="width: 25%;" > <asp:Label ID="LblPayerZone" runat="server" ></asp:Label></td>
            </tr>
  
            <tr id="TR_Village" runat="server">
                <td class="contentField">Village</td>
                <td><asp:Label ID="LblVillage" runat="server"></asp:Label>
                </td>
                <td class="contentField">District</td>
                <td><asp:Label ID="LblDistrict" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td class="contentField">City/ Taluk</td>
                <td><asp:Label ID="LblCity" runat="server"></asp:Label></td>
                <td class="contentField">Pincode</td>
                <td><asp:Label ID="LblPostalCode" runat="server"></asp:Label></td>
            </tr>            
             
         </table>
    </td>
</tr>

 <tr>
 <td colspan="4">
 <asp:GridView ID="GridViewShowUploadedFiles1" runat="server" AutoGenerateColumns="False" CssClass="content"
 Width="100%">
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="Uploaded File Information " >
 <HeaderStyle Width="50%" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" />
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 </td>
 </tr>
 <tr>
 <td colspan="4">
 <asp:GridView ID="GVUploadedVideoFiles" runat="server" AutoGenerateColumns="False" CssClass="content"
 Width="100%">
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="Uploaded Video File Information " >
 <HeaderStyle Width="50%" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" />
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 </td>
 </tr>
 
 <tr class="contentBack"> 
 <td class="contentField">
 <asp:Label ID="LblEmployee" runat="server">Employee/ Primary Insured/ Main Member Name
</asp:Label></td>
 <td><asp:TextBox ID="TextPholder" runat="server" Width="98%" MaxLength="50"></asp:TextBox></td>
 <td class="contentField">
  <asp:Label ID="LblTpaid_H" runat="server">Policy No./Family Card No.</asp:Label></td>
 <td ><asp:TextBox ID="TextPolicyno" runat="server" Width="98%" MaxLength="50"></asp:TextBox></td>
 </tr>
<tr>
<td class="contentField">
 Admission Date/Time<sup>*</sup>
</td>
<td>
<input id="txtFromDate" runat="server" style="width:70px" type="text" enableviewstate="true"  readonly="readonly" maxlength="10"/>
<%--<a id="anchor1x" visible="false"  onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;">
<img alt="Calendar" src="../images/calendar.jpg" visible="false" /></a>--%>
<div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()' visible="false"></div>
 <asp:DropDownList id="ddlhour" runat="server" CssClass="content" Enabled="false">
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
 </asp:DropDownList><asp:TextBox ID="TxtMin" MaxLength="2" Text="0" Width="10" runat="server" onkeypress="return isNumberKey(event)" CssClass="content" Enabled="false" ></asp:TextBox>
 <asp:DropDownList id="ddlampm" runat="server" CssClass="content" Enabled="false">
 <asp:ListItem>AM</asp:ListItem>
 <asp:ListItem>PM</asp:ListItem>
 </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NUD1" runat="server" Step="1" TargetControlID="TxtMin" Minimum="0" Maximum="59" Width="39" Tag="1" Enabled="false" /> 
 </td>
<td class="contentField">
Discharge Date Time<sup>*</sup>
</td>
<td  >
<input id="txtToDate" runat="server" style="width: 70px" type="text" onchange='date1()' enableviewstate="true" maxlength="10" readonly="readOnly" />
<a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
<asp:DropDownList id="ddlhour2" runat="server" CssClass="content" >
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
 </asp:DropDownList><asp:TextBox ID="Txtmin2" MaxLength="2" Text="0" runat="server" CssClass="content" >
 </asp:TextBox><asp:DropDownList id="ddlampm2" runat="server" CssClass="content">
 <asp:ListItem>AM</asp:ListItem>
 <asp:ListItem>PM</asp:ListItem>
 </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NumericUpDownExtender1" runat="server" Step="1" TargetControlID="Txtmin2" Minimum="0" Maximum="59" Width="39" Tag="1" /> 
 

</td>
</tr>
<tr class="contentBack">
    <td class="contentField">FollowUp Date</td>
    <td>
    <input id="txtFollowUpDate" runat="server" style="width: 121px" readonly="readonly" type="text" onchange='date1()' enableviewstate="true" maxlength="10" />
    <a id="anchorFollowup" onclick="cal1x.select(document.getElementById('<%=txtFollowUpDate.ClientID%>'),'anchorFollowup','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
    </td>
    <td class="contentField" >First Submission Time</td>
    <td><asp:Label ID="lblFirstSubmitTime" runat="server"></asp:Label></td>
</tr>
       
<tr id="Tr_doctordetails" class="contentBack" runat="server">
<td colspan="4">
<%--<asp:UpdatePanel id="UpdatePanel_implants" runat="server" UpdateMode="Conditional" >
 <contenttemplate>--%>
    <table style="width:100%">
    <tr id="tr_doctordesc" runat="server" >
         <td style="width:2%;" class="contentField">No.</td>
         <td style="width:23%;" class="contentField">Treating Doctor (Dr.)<sup>*</sup></td>
         <td style="width:25%;" class="contentField">Doctors Specialization<sup>*</sup></td>
         <td style="width:25%;" class="contentField">Doctor Registration No.<sup>*</sup></td>
         <td style="width:25%;" class="contentField">Doctor&#39;s Phone No.</td>
    </tr>
    <tr id="tr_doctor1" runat="server"  >
         <td style="width:3%;" class="contentField">1.</td>
         <td style="width:25%;">
 <asp:TextBox ID="TxtDocName1" runat="server" Width="98%" MaxLength="30"></asp:TextBox></td>
         <td style="width:25%;"><asp:DropDownList ID="ddlDocDesign1" runat="server" Width="98%"></asp:DropDownList>
         </td>
         <td style="width:25%;">
 <input id="txtregno1" type="text" runat="server" style="width:98%" maxlength="20" /></td>
         <td style="width:25%;">
             <input id="txtdphone1" type="text" runat="server" style="width:98%" maxlength="15" /></td>
    </tr>
    <tr id="tr_doctor2" runat="server"  >
         <td style="width:3%;" class="contentField">2.</td>
         <td style="width:25%;"><asp:TextBox ID="TxtDocName2" runat="server" Width="98%" MaxLength="30"></asp:TextBox></td>
         <td style="width:25%;"><asp:DropDownList ID="ddlDocDesign2" runat="server" Width="98%"></asp:DropDownList></td>
         <td style="width:25%;"><input id="txtregno2" type="text" runat="server" style="width:98%" maxlength="20" /></td>
         <td style="width:25%;">
             <input id="txtdphone2" type="text" runat="server" style="width:98%" maxlength="15" /></asp:TextBox>
         </td>
    </tr>
     <tr id="tr_doctor3" runat="server"  >
         <td style="width:3%;" class="contentField">3.</td>
         <td style="width:25%;"><asp:TextBox ID="TxtDocName3" runat="server" Width="98%" MaxLength="200"></asp:TextBox></td>
         <td style="width:25%;"><asp:DropDownList ID="ddlDocDesign3" runat="server" Width="98%"></asp:DropDownList></td>
         <td style="width:25%;"><input id="txtregno3" type="text" runat="server" style="width:98%" maxlength="20" /></asp:TextBox></td>
         <td style="width:25%;">
             <input id="txtdphone3" type="text" runat="server" style="width:98%" maxlength="15" /></asp:TextBox>
         </td>
    </tr>
    </table>
<%-- </contenttemplate>
 <Triggers>
     <asp:asyncPostBackTrigger ControlID="optImplantsUsed" /> 
     <asp:asyncPostBackTrigger ControlID="ddlImplantsOption" /> 
     <asp:asyncPostBackTrigger ControlID="ddlImplantsCount" /> 
     <asp:PostBackTrigger ControlID="BtnSaveYes" /> 
 </Triggers>
 </asp:UpdatePanel>--%>
</td>
</tr>
<tr>
 <td class="contentField">Treatment Type<sup>*</sup></td>
 <td>
 <asp:RadioButtonList ID="optTreatmentType" runat="server" RepeatDirection="Horizontal" onclick="clearTreatmentType()"> 
 <asp:ListItem Value="M">Medical Management</asp:ListItem>
 <asp:ListItem Value="S">Surgical Management</asp:ListItem>
 </asp:RadioButtonList>
</td>
 <td class="contentField">Surgery Date and Time<sup>*</sup></td>
<td><input id="txtSurgeryDate" runat="server" style="width: 100px" type="text" enableviewstate="true" maxlength="10" readonly="readOnly" />
<a id="anchor2s" onclick="cal1x.select(document.getElementById('<%=txtSurgeryDate.ClientID%>'),'anchor2s','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
<div id="DivSurgery" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff;" ></div><asp:DropDownList id="ddlSurgeryHour" runat="server" CssClass="content" >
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
 </asp:DropDownList><asp:TextBox ID="TxtSurgeryMin" MaxLength="2" Text="0" runat="server" onkeypress="return isNumberKey(event)" CssClass="content" ></asp:TextBox><asp:DropDownList id="ddlSurgeryAmPm" runat="server" CssClass="content">
 <asp:ListItem>AM</asp:ListItem>
 <asp:ListItem>PM</asp:ListItem>
 </asp:DropDownList>
 <ajaxToolkit:NumericUpDownExtender ID="NUD_Surgery" runat="server" Step="1" TargetControlID="TxtSurgeryMin" Minimum="0" Maximum="59" Width="39" Tag="1" />
</td>
</tr>

<tr class="contentBack">
 <td class="contentField">
 Final Diagnosis<sup>*</sup></td>
 <td colspan="3">
 <asp:TextBox ID="TextFinalDiag" runat="server" Width="98%" TextMode="MultiLine" MaxLength="2000" Rows="3"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentField">Procedure description</td>
 <td colspan="3">
 <asp:TextBox ID="TextProcedureDesc" runat="server" Width="98%" MaxLength="1000"></asp:TextBox>
 </td> 
 </tr>
 <tr class="contentBack">
 <td class="contentField">Discharge Type<sup>*</sup></td>
 <td><asp:DropDownList ID="ddlDischargetype" runat="server" />
 </td>
 <td class="contentField">Total Claimed Bill Amount</td>
 <td ><asp:TextBox ID="TxtClaimBillAmt" runat="server" MaxLength="14"></asp:TextBox></td>
 </tr>
 
 
<tr>
 <td class="contentField">Implants used<sup>*</sup></td>
 <td>
    <asp:RadioButtonList ID="optImplantsUsed" runat="server" RepeatDirection="Horizontal" AutoPostBack="true"   OnPreRender="optImplantsUsed_PreRender" OnSelectedIndexChanged="optImplantsUsed_SelectedIndexChanged">
     <asp:ListItem Value="Y">Yes</asp:ListItem>
     <asp:ListItem Value="N">No</asp:ListItem>
     </asp:RadioButtonList> 
</td>
<td colspan="2">
<asp:UpdatePanel id="UpdatePanel_implantsType" runat="server" UpdateMode="Conditional" >
 <contenttemplate>
    <table style="width:100%" id="tbl_ImplantsOption" runat="server" visible="false">
        <tr>
             <td style="width:25%;" class="contentField">Implants Option<sup>*</sup></td>
             <td style="width:25%;"><asp:DropDownList ID="ddlImplantsOption" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlImplantsOption_SelectedIndexChanged"></asp:DropDownList></td>
             <td style="width:50%;">
                 <table style="width:100%" id="tbl_ImplantsStent" runat="server" visible="false">
                    <tr>
                         <td class="contentField">No of Stend Used<sup>*</sup></td>
                         <td><asp:DropDownList ID="ddlImplantsCount" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlImplantsCount_SelectedIndexChanged">
                                        <asp:ListItem Value="0">Select</asp:ListItem>
                                        <asp:ListItem Value="1">1</asp:ListItem>
                                        <asp:ListItem Value="2">2</asp:ListItem>
                                        <asp:ListItem Value="3">3</asp:ListItem>
                                        <asp:ListItem Value="4">4</asp:ListItem>
                                        <asp:ListItem Value="5">5</asp:ListItem>
                             </asp:DropDownList>
                        </td>
                    </tr>
                 </table>
             </td>
            
        </tr>
    </table>
</contenttemplate>
 <Triggers>
    <asp:asyncPostBackTrigger ControlID="optImplantsUsed" />     
 </Triggers>
 </asp:UpdatePanel>
 </td>
</tr>

<tr id="Tr6" class="contentBack" runat="server">
<td colspan="4">
<asp:UpdatePanel id="UpdatePanel_implants" runat="server" UpdateMode="Conditional" >
 <contenttemplate>
    <table style="width:100%">
    <tr id="tr_implants" runat="server" visible="false">
         <td style="width:15%;" class="contentField">Implants Type<sup>*</sup></td>
         <td style="width:20%;" class="contentField">Name/Brand Name/Model<sup>*</sup></td>
         <td style="width:20%;" class="contentField">Bar Code Number<sup>*</sup></td>
         <td style="width:15%;" class="contentField">Expiry Date<sup>*</sup></td>
         <td style="width:30%;" class="contentField">Upload Bar Code Image or Sticker (pdf/jpeg)<sup>*</sup></td>
    </tr>
    <tr id="tr_implants1" runat="server" visible="false">
         <td style="width:20%;"><asp:DropDownList ID="ddlImplantsType" runat="server"></asp:DropDownList></td>
         <td style="width:20%;"><asp:TextBox ID="txtImplantsName" runat="server" Width="98%" MaxLength="200"></asp:TextBox></td>
         <td style="width:20%;"><asp:TextBox ID="txtImplantsBarCodeNo" runat="server" Width="98%" MaxLength="100"></asp:TextBox></td>
         <td style="width:20%;"><asp:TextBox id="txtImplantsExpiryDate" runat="server" MaxLength="10" onkeypress="return false" />
            <a id="anchorImplant" onclick="cal1x.select(document.getElementById('<%=txtImplantsExpiryDate.ClientID%>'),'anchorImplant','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
         </td>
         <td style="width:20%;"><asp:FileUpload ID="UploadFileImplants" runat="server" />
         <asp:LinkButton ID="lnkUploadFileImplants" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants"></asp:LinkButton>
         </td>
    </tr>
    <tr id="tr_implants2" runat="server" visible="false">
         <td style="width:20%;"><asp:DropDownList ID="ddlImplantsType2" runat="server"></asp:DropDownList></td>
         <td style="width:20%;"><asp:TextBox ID="txtImplantsName2" runat="server" Width="98%" MaxLength="200"></asp:TextBox></td>
         <td style="width:20%;"><asp:TextBox ID="txtImplantsBarCodeNo2" runat="server" Width="98%" MaxLength="100"></asp:TextBox></td>
         <td style="width:20%;"><asp:TextBox id="txtImplantsExpiryDate2" runat="server" MaxLength="10" onkeypress="return false" />
            <a id="anchorImplant2" onclick="cal1x.select(document.getElementById('<%=txtImplantsExpiryDate2.ClientID%>'),'anchorImplant2','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
         </td>
         <td style="width:20%;"><asp:FileUpload ID="UploadFileImplants2" runat="server" /> 
         <asp:LinkButton ID="lnkUploadFileImplants2" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants2"></asp:LinkButton>
         </td>
    </tr>
    <tr id="tr_implants3" runat="server" visible="false">
         <td style="width:20%;"><asp:DropDownList ID="ddlImplantsType3" runat="server"></asp:DropDownList></td>
         <td style="width:20%;"><asp:TextBox ID="txtImplantsName3" runat="server" Width="98%" MaxLength="200"></asp:TextBox></td>
         <td style="width:20%;"><asp:TextBox ID="txtImplantsBarCodeNo3" runat="server" Width="98%" MaxLength="100"></asp:TextBox></td>
         <td style="width:20%;"><asp:TextBox id="txtImplantsExpiryDate3" runat="server" MaxLength="10" onkeypress="return false"  />
            <a id="anchorImplant3" onclick="cal1x.select(document.getElementById('<%=txtImplantsExpiryDate3.ClientID%>'),'anchorImplant3','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
         </td>
         <td style="width:20%;"><asp:FileUpload ID="UploadFileImplants3" runat="server" />
         <asp:LinkButton ID="lnkUploadFileImplants3" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants3"></asp:LinkButton>
         </td>
    </tr>
    <tr id="tr_implants4" runat="server" visible="false">
         <td style="width:20%;"><asp:DropDownList ID="ddlImplantsType4" runat="server"></asp:DropDownList></td>
         <td style="width:20%;"><asp:TextBox ID="txtImplantsName4" runat="server" Width="98%" MaxLength="200"></asp:TextBox></td>
         <td style="width:20%;"><asp:TextBox ID="txtImplantsBarCodeNo4" runat="server" Width="98%" MaxLength="100"></asp:TextBox></td>
         <td style="width:20%;"><asp:TextBox id="txtImplantsExpiryDate4" runat="server" MaxLength="10" onkeypress="return false"  />
            <a id="anchorImplant4" onclick="cal1x.select(document.getElementById('<%=txtImplantsExpiryDate4.ClientID%>'),'anchorImplant4','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
         </td>
         <td style="width:20%;"><asp:FileUpload ID="UploadFileImplants4" runat="server" />
         <asp:LinkButton ID="lnkUploadFileImplants4" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants4"></asp:LinkButton>
         </td>
    </tr>
      <tr id="tr_implants5" runat="server" visible="false">
         <td style="width:20%;"><asp:DropDownList ID="ddlImplantsType5" runat="server"></asp:DropDownList></td>
         <td style="width:20%;"><asp:TextBox ID="txtImplantsName5" runat="server" Width="98%" MaxLength="200"></asp:TextBox></td>
         <td style="width:20%;"><asp:TextBox ID="txtImplantsBarCodeNo5" runat="server" Width="98%" MaxLength="100"></asp:TextBox></td>
         <td style="width:20%;"><asp:TextBox id="txtImplantsExpiryDate5" runat="server" MaxLength="10" onkeypress="return false" />
            <a id="anchorImplant5" onclick="cal1x.select(document.getElementById('<%=txtImplantsExpiryDate5.ClientID%>'),'anchorImplant5','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
         </td>
         <td style="width:20%;"><asp:FileUpload ID="UploadFileImplants5" runat="server" />
         <asp:LinkButton ID="lnkUploadFileImplants5" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants5"></asp:LinkButton>
         </td>
    </tr>
    </table>
 </contenttemplate>
 <Triggers>
     <asp:asyncPostBackTrigger ControlID="optImplantsUsed" />
     <asp:asyncPostBackTrigger ControlID="ddlImplantsOption" /> 
     <asp:asyncPostBackTrigger ControlID="ddlImplantsCount" /> 
     <asp:PostBackTrigger ControlID="BtnSaveYes" />
     <asp:PostBackTrigger ControlID="lnkUploadFileImplants" />
     <asp:PostBackTrigger ControlID="lnkUploadFileImplants2" />
     <asp:PostBackTrigger ControlID="lnkUploadFileImplants3" />
     <asp:PostBackTrigger ControlID="lnkUploadFileImplants4" />
     <asp:PostBackTrigger ControlID="lnkUploadFileImplants5" />
 </Triggers>
 </asp:UpdatePanel>
</td>
</tr>

 <tr>
    <td class="contentField">Highend Drug</td>
    <td><asp:RadioButtonList ID="optHighendDrug" runat="server" RepeatDirection="Horizontal">
         <asp:ListItem Value="Yes">Yes</asp:ListItem>
         <asp:ListItem Value="No">No</asp:ListItem>
         </asp:RadioButtonList> </td>
    <td class="contentField">Investigation</td>
    <td><asp:RadioButtonList ID="OptInvestigation" runat="server" RepeatDirection="Horizontal">
         <asp:ListItem Value="Yes">Yes</asp:ListItem>
         <asp:ListItem Value="No">No</asp:ListItem>
    </asp:RadioButtonList></td>
</tr>

     <tr class="gridheader">
 <td colspan="2" >
 Upload Discharge Summary Reports ( 
     
     <asp:Label ID="lblDischarge" runat="server"></asp:Label>
     )</td>
 <td colspan="2" >
 Remarks</td>
 </tr>
 <tr id="tr10" runat="server">
 <td colspan="2" >
 1. 
  
     <asp:FileUpload ID="ftpUploadFiles1" runat="server" />  
 
 &nbsp;<asp:LinkButton ID="lblDischargeFile" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2" >
  
 <asp:TextBox ID="txtDischargeRemarks" runat="server" MaxLength="150" Width="98%" ></asp:TextBox>
  
     </td>
 </tr>
     <tr class="gridheader">
 <td colspan="2" >
 Upload Claim Reports ( 
     <asp:Label ID="lblupl_2" runat="server"></asp:Label>
     )</td>
 <td colspan="2" >
 Remarks</td>
 </tr>
 <tr id="tr7" runat="server">
 <td colspan="2" >
 1. 
 <asp:FileUpload id="File1" runat="server"  />
     <asp:LinkButton ID="lbFile1" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
     <asp:HiddenField ID="hidUpload" runat="server" Value="0"/>
 </td>
 <td colspan="2" >
 <input id="txtremark1" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
 <tr>
 <td colspan="2">
 2. 
 <asp:FileUpload id="File2" runat="server"  />
     <asp:LinkButton ID="lbFile2" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark2" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
 <tr>
 <td colspan="2">
 3. 
 <asp:FileUpload id="File3" runat="server"  />
     <asp:LinkButton ID="lbFile3" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark3" runat="server" type="text" maxlength="150" style="width:98%"/></td>
 </tr>
 <tr>
 <td colspan="2">
 4. 
 <asp:FileUpload id="File4" runat="server"  />
     <asp:LinkButton ID="lbFile4" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark4" runat="server" type="text" maxlength="150" style="width:98%"/></td>
 </tr>
 <tr>
 <td colspan="2">
 5. 
 <asp:FileUpload id="File5" runat="server" 
  />
     <asp:LinkButton ID="lbFile5" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark5" runat="server" type="text" maxlength="150" style="width:98%"/></td>
 </tr>

     <tr class="gridheader">
 <td colspan="2" >
 Upload Investigation Reports ( <asp:Label ID="lblupl_3" runat="server"></asp:Label>
     )</td>
 <td colspan="2" >
 Remarks</td>
 </tr>
 <tr id="tr8" runat="server">
 <td colspan="2" >
     6. 
 <asp:FileUpload id="File6" runat="server"  />
     <asp:LinkButton ID="lbFile6" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2" >
 <input id="txtremark6" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
 <tr>
 <td colspan="2">
     7. 
 <asp:FileUpload id="File7" runat="server"  />
     <asp:LinkButton ID="lbFile7" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark7" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
 <tr>
 <td colspan="2">
     8. 
 <asp:FileUpload id="File8" runat="server"  />
     <asp:LinkButton ID="lbFile8" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark8" runat="server" type="text" maxlength="150" style="width:98%"/></td>
 </tr>
 <tr>
 <td colspan="2">
     9. 
 <asp:FileUpload id="File9" runat="server"  />
     <asp:LinkButton ID="lbFile9" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark9" runat="server" type="text" maxlength="150" style="width:98%"/></td>
 </tr>
 <tr>
 <td colspan="2">
     10. 
 <asp:FileUpload id="File10" runat="server" 
  />
     <asp:LinkButton ID="lbFile10" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark10" runat="server" type="text" maxlength="150" style="width:98%"/></td>
 </tr>

     <tr class="gridheader">
 <td colspan="2" >
 Upload Bills &amp; Prescriptions ( <asp:Label ID="lblupl_4" runat="server"></asp:Label>
     )</td>
 <td colspan="2" >
 Remarks</td>
 </tr>
 <tr id="tr9" runat="server">
 <td colspan="2" >
     11. 
 <asp:FileUpload id="File11" runat="server"  />
     <asp:LinkButton ID="lbFile11" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2" >
 <input id="txtremark11" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
 <tr>
 <td colspan="2">
     12. 
 <asp:FileUpload id="File12" runat="server"  />
     <asp:LinkButton ID="lbFile12" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark12" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
 <tr>
 <td colspan="2">
     13. 
 <asp:FileUpload id="File13" runat="server"  />
     <asp:LinkButton ID="lbFile13" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark13" runat="server" type="text" maxlength="150" style="width:98%"/></td>
 </tr>
 <tr>
 <td colspan="2">
     14. 
 <asp:FileUpload id="File14" runat="server"  />
     <asp:LinkButton ID="lbFile14" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark14" runat="server" type="text" maxlength="150" style="width:98%"/></td>
 </tr>
 <tr>
 <td colspan="2">
     15. 
 <asp:FileUpload id="File15" runat="server" 
  />
     <asp:LinkButton ID="lbFile15" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark15" runat="server" type="text" maxlength="150" style="width:98%"/></td>
 </tr>

 <tr class="gridheader">
 <td colspan="2" >
 More Information Files<sup>*</sup> <asp:Label ID="lblupl_1" runat="server"></asp:Label> </td>
 <td colspan="2" >
 Remarks</td>
 </tr>
 <tr id="tr_file1" runat="server">
 <td colspan="2" >
 16. 
 <asp:FileUpload id="File16" runat="server"  />
     <asp:LinkButton ID="lbFile16" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2" >
 <input id="txtremark16" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
 <tr>
 <td colspan="2">
     17. 
 <asp:FileUpload id="File17" runat="server"  />
     <asp:LinkButton ID="lbFile17" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark17" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
 <tr>
 <td colspan="2">
     18. 
 <asp:FileUpload id="File18" runat="server"  />
     <asp:LinkButton ID="lbFile18" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark18" runat="server" type="text" maxlength="150" style="width:98%"/></td>
 </tr>
 <tr>
 <td colspan="2">
     19. 
 <asp:FileUpload id="File19" runat="server"  />
     <asp:LinkButton ID="lbFile19" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark19" runat="server" type="text" maxlength="150" style="width:98%"/></td>
 </tr>
 <tr>
 <td colspan="2">
     20. 
 <asp:FileUpload id="File20" runat="server" 
  />
     <asp:LinkButton ID="lbFile20" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2">
 <input id="txtremark20" runat="server" type="text" maxlength="150" style="width:98%"/></td>
 </tr>
 <tr class="gridheader">
 <td colspan="2" >
 Video Files <asp:Label ID="lblvidupl_1" runat="server"></asp:Label> </td>
 <td colspan="2" >
 Remarks</td>
 </tr>
 <tr id="tr1" runat="server">
 <td colspan="2" >
     21. 
 <asp:FileUpload id="FileVideo1" runat="server"  />
     <asp:LinkButton ID="lbvidFile1" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2" >
 <input id="txtVideoRemarks1" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
  <tr id="tr2" runat="server">
 <td colspan="2" >
     22. 
 <asp:FileUpload id="FileVideo2" runat="server" />
     <asp:LinkButton ID="lbvidFile2" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2" >
 <input id="txtVideoRemarks2" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
   <tr id="tr3" runat="server">
 <td colspan="2" >
     23. 
 <asp:FileUpload id="FileVideo3" runat="server" />
     <asp:LinkButton ID="lbvidFile3" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2" >
 <input id="txtVideoRemarks3" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
<tr id="tr4" runat="server">
 <td colspan="2" >
     24. 
 <asp:FileUpload id="FileVideo4" runat="server" />
     <asp:LinkButton ID="lbvidFile4" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>
 </td>
 <td colspan="2" >
 <input id="txtVideoRemarks4" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
 <tr id="tr5" runat="server">
 <td colspan="2" >
     25. 
 <asp:FileUpload id="FileVideo5" runat="server" />
     <asp:LinkButton ID="lbvidFile5" runat="server" OnClick="lbldownloads_Click"></asp:LinkButton>    
 </td>
 <td colspan="2" >
 <input id="txtVideoRemarks5" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
 </table>
  <asp:Label ID="Lblmsg" runat="server" CssClass="bluecontentbold" ></asp:Label>
  <asp:Button ID="BTNsubmit" runat="server" Text="Submit" CssClass="formbutton" Width="100px" OnClientClick="return validate();" OnClick="BtnSaveYes_Click"/>
 <div style="height:50px">
 
 </div>
    <asp:Panel ID="pnlEnrolmentSave" runat="server" Style="display: none;width: 300px;" CssClass="modalPopup">
    <div class="headerContent1">
        Enrolment Type
    </div>
    <br />
    <span class="contentField">Enrolment Type is not available. Do you want to save?</span>        
    <div style="text-align: center;">
        <asp:Button Text="Yes" runat="server" ID="btnSaveYes" CssClass="formbutton" OnClientClick="return FinalValidate('Submit');" OnClick="BtnSaveYes_Click" />
        &nbsp;
        <asp:Button Text="No" runat="server" ID="btnSaveNo" CssClass="formbutton" OnClientClick="return FinalValidate('Submit');" OnClick="BtnSaveNo_Click"/>  
        <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel" CssClass="formbutton" style="display:none" />             
		<input  type="hidden" id="hidenrolled" runat="server" />
    </div>
    </asp:Panel>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave" runat="server" BackgroundCssClass="modalBackground"
    TargetControlID="hidenrolled" BehaviorID="MPsave" RepositionMode="None"
    PopupControlID="pnlEnrolmentSave" CancelControlID="btnSaveCancel" PopupDragHandleControlID="pnlEnrolmentSave" />
 </form>
</body>
</html>
