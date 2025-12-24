<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PreAuthPayer.aspx.cs" Inherits="Payer_PreAuthPayer" EnableEventValidation="false" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title> MSHCS : CGHS Authorization Request</title>
 <link rel="stylesheet" href="../Style.css" type="text/css" />
 <link rel="StyleSheet" href="../calendar.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
 <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
<script type="text/javascript" language="javascript" src="../ClaimTPA.js"></script>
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
 
 </script>
<script type="text/javascript" language="javascript" id="jscal1x">
 document.write(getCalendarStyles());
 var cal1x = new CalendarPopup("testdiv1");
 </script>
<script language="javascript" type="text/javascript">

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
return true;
}
}
}

function ValidateMinute()
{
var Min = document.getElementById("<%=TxtMin.ClientID%>").value;    
if(parseInt(Min)>59)
{        
    document.getElementById("<%=TxtMin.ClientID%>").value="59";
}   
}

function ValidateDate()
{
 var dt=document.getElementById('<%=txtFromDate.ClientID %>');
 var dt1=document.getElementById('<%=txtToDate.ClientID %>');
 if(dt.value.length>0)
 {
 if (isDate1(dt.value)==false)
 {
  dt.focus();
  return false;
 }
 if (isDate1(dt1.value)==false) 
 {
 dt1.focus();
 return false;
 }
 return date1();
 }
 return true
}
</script> 
<script type="text/javascript" language="javascript">

function SetMasterContextKey()
 { 
 a=document.getElementById('<%=hidTpacode.ClientID %>').value; 
 if($find('ACBCorporate'))
 {
 $find('ACBCorporate').set_contextKey(a); 
 }
 if($find('ACBVillage'))
 {
 $find('ACBVillage').set_contextKey(a); 
 }
 if($find('ACBVillage1'))
 {
 $find('ACBVillage1').set_contextKey(a); 
 }
 if($find('ACBTaluk'))
 {
 $find('ACBTaluk').set_contextKey(a); 
 }
 if($find('ACBTaluk1'))
 {
 $find('ACBTaluk1').set_contextKey(a); 
 }
 if($find('ACBDistrict'))
 {
 $find('ACBDistrict').set_contextKey(a); 
 }
 if($find('ACBDistrict1'))
 {
 $find('ACBDistrict1').set_contextKey(a); 
 }
 if($find('ACBHospital'))
 {
 $find('ACBHospital').set_contextKey(a); 
 }
 }

 var isvalid=false;
 function SetContextKey(flag)
 { 
 a=document.getElementById('<%=HidHospcode.ClientID %>').value; 
 a='T|'+a;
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
 ShowHideMaternity();
 }
 
function ValidatePackageAval(control,hidcontrol,eventRef)
{
if(document.getElementById('<%=HidHospcode.ClientID %>').value.length<3)
 {
 alert("Please Select Provider !!");
 document.getElementById('<%=TxtHospName.ClientID %>').focus();
 control.value=""; 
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
</script>
<script type="text/javascript" language="javascript">
function ShowHideMaternity()
{
 var sex=document.getElementById('<%=ddlsex.ClientID %>').value;

if(sex=="Female")
{
 document.getElementById('TRMAT0').style.display = '';
 document.getElementById('TRMAT1').style.display = '';
 document.getElementById('TRMAT2').style.display = ''; 
 document.getElementById('TRMAT3').style.display = ''; 
}
else
{
 document.getElementById('TRMAT0').style.display = 'none';
 document.getElementById('TRMAT1').style.display = 'none';
 document.getElementById('TRMAT2').style.display = 'none'; 
 document.getElementById('TRMAT3').style.display = 'none'; 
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

 function FinalValidation()
 { 
 if(document.getElementById('<%=txtpname.ClientID %>').value.length<3)
 {
 alert("Please Enter Patient Name !!");
 document.getElementById('<%=txtpname.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=txtage.ClientID %>').value.length<1)
 {
 alert("Please Enter Age !!");
 document.getElementById('<%=txtage.ClientID %>').focus();
 return false;
 } 
if((document.getElementById('<%=TxtHospName.ClientID %>').value=="Enter Hospital Name")||(document.getElementById('<%=TxtHospName.ClientID %>').value.length<3))
 {
 alert("Please Enter Hospital Name !!");
 document.getElementById('<%=TxtHospName.ClientID %>').focus();
 return false;
 } 

var IsYeshswini=document.getElementById('<%=TxtHisMandatory.ClientID %>').value;
 
if(IsYeshswini=="Y")
{
if(document.getElementById('<%=txtcorporate.ClientID %>').value.length<3||document.getElementById('<%=txtcorporate.ClientID %>').value=="Enter Cooperative Society Name")
{
alert("Please Enter Cooperative Society Name !!");
document.getElementById('<%=txtcorporate.ClientID %>').focus();
return false;
}

if(document.getElementById('<%=txtpolno.ClientID %>').value.length<1)
{  
alert("Please Enter Family Card No./Membership ID# !!"); 
document.getElementById('<%=txtpolno.ClientID %>').focus();
return false;
}
}
 
var isempid=false; 
 if(document.getElementById('<%=txttpaid.ClientID %>').value.length<1)
 { 
 if(document.getElementById('<%=txtpolno.ClientID %>').value.length<1)
  {   
      if(document.getElementById('<%=txtEmpID.ClientID %>'))
      {
       if(document.getElementById('<%=txtEmpID.ClientID %>').value.length<1)
       {  
      alert("Please Enter Payer Id Or Employee ID or Policy No. !!"); 
      return false;
       }   
      else
      {  
      isempid=true;  
      } 
     }
  }
 }
  
  
 if(isempid)
 {
 if(document.getElementById('<%=txtcorporate.ClientID %>').value.length<3||document.getElementById('<%=txtcorporate.ClientID %>').value=="Enter Employer/Corporate") 
  {
  alert("Please Enter Corporate !!");
  document.getElementById('<%=txtcorporate.ClientID %>').focus();
  return false;
  } 
  if(document.getElementById('<%=txtEmpName.ClientID %>').value.length<1)
  {
  alert("Please Enter Employee Name !!");
  document.getElementById('<%=txtEmpName.ClientID %>').focus();
  return false;
  }   
  if(document.getElementById('<%=DdlRelation.ClientID %>').value=="0")
  {
  alert("Please Select Relation !!");
  document.getElementById('<%=DdlRelation.ClientID %>').focus();
  return false;
  } 
 }
 
 if(document.getElementById('<%=txtailment.ClientID %>').value.length<3)
 {
 alert("Please Enter Admission Ailment !!");
 document.getElementById('<%=txtailment.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=txtpdiagnosis1.ClientID %>').value.length<3)
 {
 alert("Please Enter Provisional Diagnosis !!");
 document.getElementById('<%=txtpdiagnosis1.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=txtinvest.ClientID %>'))
 {
 if(document.getElementById('<%=txtinvest.ClientID %>').value.length<3)
 {
 if(document.getElementById('<%=txtintensive.ClientID %>').value.length<3)
 {
 if(document.getElementById('<%=txtmedical.ClientID %>').value.length<3)
 {
 if(document.getElementById('<%=txtsmanage.ClientID %>').value.length<3)
 {
 if(document.getElementById('<%=txtprothers.ClientID %>').value.length<3)
 {
 alert("Please Enter Atleast One Proposed Line of Treatment !!");
document.getElementById('<%=txtinvest.ClientID %>').focus();
 
 
 return false;
 }
 }
 } 
 }
 }
 }
 if(document.getElementById('<%=txtFromDate.ClientID %>').value.length<3)
 {
 alert("Please Enter Admission Date !!");
 document.getElementById('<%=txtFromDate.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=txtToDate.ClientID %>').value.length<3)
 {
 alert("Please Enter Exp. Discharge Date !!");
 document.getElementById('<%=txtToDate.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=TxtRoomType.ClientID %>').value.length<1)
 {
 alert("Please Enter Room Type !!");
 document.getElementById('<%=TxtRoomType.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=TxtDocName.ClientID %>').value.length<3)
 {
 alert("Please Enter Doctor Name !!");
 document.getElementById('<%=TxtDocName.ClientID %>').focus();
 return false;
 }
 
 if(IsYeshswini!="Y")
{
 if(document.getElementById('<%=txtrrent.ClientID %>').value.length<3)
 {
 alert("Please Enter Room Rent !!");
 document.getElementById('<%=txtrrent.ClientID %>').focus();
 return false;
 }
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
 
 
 

 var regexpr=/(.JPG|.JPEG|.GIF|.PDF|.jpeg|.jpg|.gif|.pdf)$/;
 var flag=true; 
 var control=new Array("<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>","<%=File4.ClientID%>","<%=File5.ClientID%>","<%=File6.ClientID%>","<%=File7.ClientID%>","<%=File8.ClientID%>","<%=File9.ClientID%>","<%=File10.ClientID%>","<%=File11.ClientID%>","<%=File12.ClientID%>","<%=File13.ClientID%>","<%=File14.ClientID%>","<%=File15.ClientID%>","<%=File16.ClientID%>","<%=File17.ClientID%>","<%=File18.ClientID%>","<%=File19.ClientID%>","<%=File20.ClientID%>");

 for(i=0;i<20;i++)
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
 alert("Only pdf, jpg and gif File Format is Allowed !!");
 return false;
 }
 if(!ValidateDate())
 { 
 return false;
 }
 
 document.getElementById('<%=BtnSubmit.ClientID%>').style.display='none';
 onUpdating();  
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
 
  return true;
 }
 
 function showpre(eId, state)
 {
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
<script language="javascript" type="text/javascript">
 

function RadioBtnCheck(radio,newValue)
{
for (var j = 0; j < radio.length; j++)
{
if(newValue==radio[j].value)
{
radio[j].checked=true;
}
}
}

function HospcodeSelected(source, eventArgs ) 
 {
 var hospcode=eventArgs.get_value();
 if(hospcode.length>3)
 { 
 document.getElementById("HidHospcode").value=hospcode; 
 } 
 SetContextKey('onchange');
}
function ClearHospcode() 
{ 
 document.getElementById("HidHospcode").value=""; 
}


function CorporateAutoSelected(source, eventArgs ) 
 {
 var txtid=source.get_element().id;
 var corporatename=eventArgs.get_value();
 if(corporatename.length>3)
 { 
 document.getElementById(txtid).value=corporatename; 
 }
 else
 { 
 document.getElementById(txtid).value=corporatename;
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
 
 <script language="javascript"  type="text/javascript">
 
 
   function GetData()
    {
     var entitycode=document.getElementById('<%=hidTpacode.ClientID%>').value;
     var memid=document.getElementById('<%=txttpaid.ClientID%>').value.trim();
     Sys.Net.WebServiceProxy.invoke("GetMemberData.asmx","GetMemberDetail", true,{"param1":memid,"param2":entitycode}, OnSucceeded,OnFailed,"user",1000000);
    }

  function OnSucceeded(result, eventArgs)
   {
    if(result[38] != "0")
     {
       document.getElementById('<%=txttpaid.ClientID%>').value=result[38];
       document.getElementById('<%=txtpname.ClientID%>').value=result[0];
       document.getElementById('<%=txtEmpName.ClientID%>').value=result[1];
       var age = result[3].split(' ');
       if (age.length == 2)
         {
           document.getElementById('<%=txtage.ClientID%>').value=age[0];
           if(age[1]=="Months")
             {
              document.getElementById('<%=DDlage.ClientID%>').value="03"; 
             }
           else if(age[1]=="Days")
             {
              document.getElementById('<%=DDlage.ClientID%>').value="02"; 
             }
           else
             {
              document.getElementById('<%=DDlage.ClientID%>').value="01";
             }
         }
        else if (age.length == 1)
         {
          document.getElementById('<%=txtage.ClientID%>').value=age[0].trim();
         }
        document.getElementById('<%=ddlsex.ClientID%>').value=result[4];
        document.getElementById('<%=TxtVillage.ClientID%>').value=result[5];
        document.getElementById('<%=TxtDistrict.ClientID%>').value=result[6];
        
        if(result[7] != "")
        AssignDropdown('<%=DDLtpaZone.ClientID%>',result[7]);
        else
        document.getElementById('<%=DDLtpaZone.ClientID%>').selectedIndex =0;
       
        if(result[8] != "")
        AssignDropdown('<%=DdlRelation.ClientID%>',result[8]);
        else
        document.getElementById('<%=DdlRelation.ClientID%>').selectedIndex =0;
        
        var e = document.getElementById("DdlFamilyCardType");
        e.options[e.selectedIndex].text ="Select Card Type";
        if(result[9] != "")
        {
        e.options[e.selectedIndex].text =result[9];
        }

        var e = document.getElementById("DdlFamilyType");   
        e.options[e.selectedIndex].text ="Select Family Type";    
        if(result[10] != "")
        {
        e.options[e.selectedIndex].text =result[10];
        }

        if(result[11] != "")
        AssignDropdown('<%=DdlInsComp.ClientID%>',result[11]);
        else
        document.getElementById('<%=DdlInsComp.ClientID%>').selectedIndex =0;
        
        document.getElementById('<%=txtmobile.ClientID%>').value=result[12];
        document.getElementById('<%=txtcardtype.ClientID%>').value=result[13];
        document.getElementById('<%=txtpolno.ClientID%>').value=result[14];
        document.getElementById('<%=txtaddr.ClientID%>').value=result[15];
        document.getElementById('<%=txtmail.ClientID%>').value=result[16];
        document.getElementById('<%=CityTB.ClientID%>').value=result[17];
        document.getElementById('<%=CountryTB.ClientID%>').value=result[18];
        document.getElementById('<%=PostalCodeTB.ClientID%>').value=result[19];       
        document.getElementById('<%=TxtCGHSCardValidity.ClientID%>').value=result[20];
        document.getElementById('<%=txtEmpID.ClientID%>').value=result[21];
        document.getElementById('<%=TxtState.ClientID%>').value=result[22];  
        var tempArr = new Array();
           
          if(result[23] != "" )
          {
        tempArr = result[23].split('-');
        if (tempArr.length > 1)
         {
          var radio =  document.getElementsByName('<%=rbHT.ClientID%>'); 
          RadioBtnCheck(radio,tempArr[0]);
          document.getElementById('<%=txtHT.ClientID%>').value=tempArr[1];
          if (tempArr.length > 2)
            {
             document.getElementById('<%=txtHT.ClientID%>').value += " " + tempArr[2];
            }
         }
         else
          {
           document.getElementById('<%=txtHT.ClientID%>').value = result[23];
          }
          }
          else
          {
          radio = document.getElementsByName('<%=rbHT.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender11").set_Text("");
          }
          
         if(result[24] != "")
          {
         tempArr = result[24].split('-');
         if (tempArr.length > 1)
          {
           var radio =  document.getElementsByName('<%=rbDiabetic.ClientID%>'); 
           RadioBtnCheck(radio,tempArr[0]);
           document.getElementById('<%=txtDiabetic.ClientID%>').value=tempArr[1];
           if (tempArr.length > 2)
            {
             document.getElementById('<%=txtDiabetic.ClientID%>').value += " " + tempArr[2];
            }
           }
          else
           {
            document.getElementById('<%=txtDiabetic.ClientID%>').value = result[24];
           }
           }
           else
          {
          radio = document.getElementsByName('<%=rbDiabetic.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender12").set_Text("");
          }
           
            if(result[25] != "")
            {
            tempArr = result[25].split('-');
            if (tempArr.length > 1)
            {
         
             var radio =  document.getElementsByName('<%=rbHeart.ClientID%>'); 
            RadioBtnCheck(radio,tempArr[0]); 
            document.getElementById('<%=txtHeart.ClientID%>').value=tempArr[1];
                if (tempArr.length > 2)
                {
                   document.getElementById('<%=txtHeart.ClientID%>').value += " " + tempArr[2];
                }
                
            }
            else
            {
             document.getElementById('<%=txtHeart.ClientID%>').value = result[25];
            }
            }
             else
          {
          var radio = document.getElementsByName('<%=rbHeart.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender13").set_Text("");
          }
          
            if(result[26] != "")
            {
            tempArr = result[26].split('-');
            if (tempArr.length > 1)
            {
            var radio =  document.getElementsByName('<%=rbCOPD.ClientID%>'); 
            RadioBtnCheck(radio,tempArr[0]);  
            document.getElementById('<%=txtcopd.ClientID%>').value=tempArr[1];
                if (tempArr.length > 2)
                {
                   document.getElementById('<%=txtcopd.ClientID%>').value += " " + tempArr[2];
                }
               
            }
            else
            {
            document.getElementById('<%=txtcopd.ClientID%>').value = result[26];
            }
            }
             else
          {
          var radio = document.getElementsByName('<%=rbCOPD.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender16").set_Text("");
          }
            
            if(result[27] != "")
            {
            tempArr = result[27].split('-');
            if (tempArr.length > 1)
            {
            var radio =  document.getElementsByName('<%=rbSTD.ClientID%>'); 
            RadioBtnCheck(radio,tempArr[0]);  
            document.getElementById('<%=txtstd.ClientID%>').value=tempArr[1];
                if (tempArr.length > 2)
                {
                   document.getElementById('<%=txtstd.ClientID%>').value += " " + tempArr[2];
                }
                
            }
            else
            {
            document.getElementById('<%=txtstd.ClientID%>').value = result[27];
            }
            }
             else
          {
          var radio = document.getElementsByName('<%=rbSTD.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender17").set_Text("");
          }
            
            if(result[28] != "")
            {
            tempArr = result[28].split('-');
            if (tempArr.length > 1)
            {
            var radio =  document.getElementsByName('<%=rbAsthama.ClientID%>'); 
            RadioBtnCheck(radio,tempArr[0]);  
            document.getElementById('<%=txtAsthama.ClientID%>').value=tempArr[1];
                if (tempArr.length > 2)
                {
                   document.getElementById('<%=txtAsthama.ClientID%>').value += " " + tempArr[2];
                }
             }
            else
            {
            document.getElementById('<%=txtAsthama.ClientID%>').value = result[28];
            }
            }
             else
          {
          var radio = document.getElementsByName('<%=rbAsthama.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender14").set_Text("");
          }
            
            if(result[29] != "")
            {
            tempArr = result[29].split('-');
            if (tempArr.length > 1)
            {
            var radio =  document.getElementsByName('<%=rbDiseases.ClientID%>'); 
            RadioBtnCheck(radio,tempArr[0]); 
            document.getElementById('<%=txtDiseases.ClientID%>').value=tempArr[1];
                if (tempArr.length > 2)
                {
                   document.getElementById('<%=txtDiseases.ClientID%>').value += " " + tempArr[2];
                }
                
            }
            else
            {
            document.getElementById('<%=txtDiseases.ClientID%>').value = result[29];
            }
            }
             else
          {
          var radio = document.getElementsByName('<%=rbDiseases.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender15").set_Text("");
          }
            
            if(result[30] != "")
            {
            tempArr = result[30].split('-');
            if (tempArr.length > 1)
            {
             var radio =  document.getElementsByName('<%=rbDrugsIntox.ClientID%>'); 
            RadioBtnCheck(radio,tempArr[0]); 
            document.getElementById('<%=txtAlcoholDrug.ClientID%>').value=tempArr[1];
                if (tempArr.length > 2)
                {
                   document.getElementById('<%=txtAlcoholDrug.ClientID%>').value += " " + tempArr[2];
                }
                
            }
            else
            {
             document.getElementById('<%=txtAlcoholDrug.ClientID%>').value = result[30];
            }
            }
            else
          {
          var radio = document.getElementsByName('<%=rbDrugsIntox.ClientID%>');
          RadioBtnCheck(radio,"No");
          $find("TextBoxWatermarkExtender3").set_Text("");
          }
            if(result[31] != "")
            {
            tempArr = result[31].split('-');
            if (tempArr.length > 1)
            {
            var radio =  document.getElementsByName('<%=RadEpilepsy.ClientID%>'); 
            RadioBtnCheck(radio,tempArr[0]); 
            document.getElementById('<%=TxtEpilepsy.ClientID%>').value=tempArr[1];
                if (tempArr.length > 2)
                {
                   document.getElementById('<%=TxtEpilepsy.ClientID%>').value += " " + tempArr[2];
                }
                
            }
            else
            {
            document.getElementById('<%=TxtEpilepsy.ClientID%>').value = result[31];
            }
            }
            else
          {
          var radio = document.getElementsByName('<%=RadEpilepsy.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender25").set_Text("");
          }
            
            if(result[32] != "")
            {
            tempArr = result[32].split('-');
            if (tempArr.length > 1)
            {
            var radio =  document.getElementsByName('<%=RadCancer.ClientID%>'); 
            RadioBtnCheck(radio,tempArr[0]); 
            document.getElementById('<%=TxtCancer.ClientID%>').value=tempArr[1];
                if (tempArr.length > 2)
                {
                   document.getElementById('<%=TxtCancer.ClientID%>').value += " " + tempArr[2];
                }
               }
            else
            {
            document.getElementById('<%=TxtCancer.ClientID%>').value = result[32];
            }
            }
            else
          {
          var radio = document.getElementsByName('<%=RadCancer.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender23").set_Text("");
          }
            
            if(result[33] != "")
            {
            tempArr = result[33].split('-');
            if (tempArr.length > 1)
            {
            var radio =  document.getElementsByName('<%=RadArthritis.ClientID%>'); 
            RadioBtnCheck(radio,tempArr[0]); 
            document.getElementById('<%=TxtArthritis.ClientID%>').value=tempArr[1];
                if (tempArr.length > 2)
                {
                   document.getElementById('<%=TxtArthritis.ClientID%>').value += " " + tempArr[2];
                }
                
            }
            else
            {
            document.getElementById('<%=TxtArthritis.ClientID%>').value = result[33];
            }
            }
            else
          {
          var radio = document.getElementsByName('<%=RadArthritis.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender24").set_Text("");
          }
            
            if(result[34] != "")
            {
            tempArr = result[34].split('-');
            if (tempArr.length >= 1)
            {
             var radio =  document.getElementsByName('<%=RadCongDis.ClientID%>'); 
            RadioBtnCheck(radio,tempArr[0]); 
         
            }
            }
            else
            {
            var radio =  document.getElementsByName('<%=RadCongDis.ClientID%>'); 
            RadioBtnCheck(radio,"No"); 
            }
           
            if(result[35] != "")
            {
            tempArr = result[35].split('-');
            if (tempArr.length >= 1)
            {
             var radio =  document.getElementsByName('<%=RadConsangMarriage.ClientID%>'); 
            RadioBtnCheck(radio,tempArr[0]); 
            }
            }
            else
            {
            var radio =  document.getElementsByName('<%=RadConsangMarriage.ClientID%>'); 
            RadioBtnCheck(radio,"No"); 
            }
            
            if(result[36] != "")
            {
            tempArr = result[36].split('-');
            if (tempArr.length > 1)
            {
              var radio =  document.getElementsByName('<%=RdoSmoking.ClientID%>'); 
            RadioBtnCheck(radio,tempArr[0]); 
            document.getElementById('<%=TxtSmoking.ClientID%>').value=tempArr[1];
                if (tempArr.length > 2)
                {
                   document.getElementById('<%=TxtSmoking.ClientID%>').value += " " + tempArr[2];
                }
                }
            else
            {
            document.getElementById('<%=TxtSmoking.ClientID%>').value = result[36];
            }
            }
             else
          {
          var radio = document.getElementsByName('<%=RdoSmoking.ClientID%>');
          RadioBtnCheck(radio,"No");
          $find("TextBoxWatermarkExtender18").set_Text("");
          }
            if(result[37] != "")
            $find("TBWEACECorporate").set_Text(result[37]);
            else
            $find("TBWEACECorporate").set_Text("");
     }
     else
      {
       alert("Invalid Member ID !!");
      }
  
  }

  function OnFailed(error)
  {
   alert("There seems to be an Exception !!");
  }

  function AssignDropdown(controlid,value) 
  {
   var mySelect = document.getElementById(controlid);
   for (var index = 0, roof = mySelect.options.length; index < roof; index++) {
   if (value == mySelect.options[index].value) {
      mySelect.options[index].selected = true;
      break;
    }
   }
  }
 
 </script>
 
</head>
<body ondragstart="return false" draggable="false" onload="SetContextKey('onload');hidecell();">

 <form id="form1" runat="server">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server" ></ajaxToolkit:ToolkitScriptManager> 
<table width="100%" style="text-align:left" class="content">
<tr >
 <td colspan="4" align="center"> <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label> 
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Please Wait...Your Request is Submitting...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 </td>
 </tr>
<tr>
<td colspan="4" class="gridheader" >
Patient/Member Information
</td>
</tr>

<tr class="contentBack">
<td class="contentField">
 Payer/TPA/CGHS Member Id
</td>
<td>
<input id="txttpaid" style="width:65%;" type="text" runat="server" maxlength="30" /> 
<input id="BtnMemberSearch" type="button" runat="server" class="formbutton"  value="Search" onclick="GetData();" style="width:30%;" />
 </td>
 <td class="contentField">
 <asp:Label ID="LblTpaid_H" runat="server">Policy No./ Family Card No. </asp:Label>
 </td>
<td >
<input id="txtpolno" runat="server" type="text" style="width: 98%;" maxlength="50" /></td>

</tr>

<tr>
<td class="contentField" style="width:25%" >
Patient Name<sup>*</sup></td>
<td style="width:25%">  
<asp:TextBox ID="txtpname" runat="server" Width="98%" maxlength="100"></asp:TextBox>
<%--<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender4" BehaviorID="AutoCompleteBehavior4" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPayerMember" ServicePath="PayerMemberAuto.asmx" TargetControlID="txtpname"  OnClientItemSelected ="MemberSelected" > </ajaxToolkit:AutoCompleteExtender>
--%>
</td>
<td class="contentField" style="width:25%;display:none">
 <asp:Label ID="LblEmployer" runat="server">Employer/Corporate
    </asp:Label> 
</td>
<td style="width:25%;display:none">
<asp:TextBox ID="txtcorporate"  runat="server" maxlength="50" style="width: 98%;" />
<ajaxToolkit:AutoCompleteExtender ID="ACECorporate" BehaviorID="ACBCorporate" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCorporate" ServicePath="~/CGHS/CorporateAuto.asmx" TargetControlID="txtcorporate" OnClientItemSelected ="CorporateAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACECorporate" runat="server"  TargetControlID="txtcorporate" WatermarkText="Enter Employer/Corporate" WatermarkCssClass="watermarked" />

</td>
</tr>
<tr class="contentBack">
<td class="contentField" >
Age<sup>*</sup></td>
<td >
<input id="txtage" type="text" runat="server" maxlength="3" style="width: 31px" />
&nbsp;&nbsp;<asp:DropDownList ID="DDlage" runat="server" Width="59px">
<asp:ListItem Value="01">Years</asp:ListItem>
<asp:ListItem Value="02">Months</asp:ListItem>
<asp:ListItem Value="03">Days</asp:ListItem>
</asp:DropDownList>&nbsp; &nbsp;&nbsp; <span class="contentField">Sex</span><sup>*</sup>&nbsp;<asp:DropDownList ID="ddlsex" runat="server"
Width="69px">
<asp:ListItem Value="Male">Male</asp:ListItem>
<asp:ListItem Value="Female">Female</asp:ListItem>
</asp:DropDownList></td>
<td class="contentField">
<asp:Label ID="LblEmployee" runat="server">Employee/ Primary Insured/ Main Member Name
</asp:Label>
</td>
<td>
<input id="txtEmpName" style="width: 98%;" type="text" runat="server" maxlength="30" /></td>
</tr>
<tr>

<td class="contentField"><asp:Label ID="LblTokenVal" runat="server">Card Validity/ Membership Date [dd/mm/yyyy]</asp:Label> 
 </td>
<td >
 <asp:TextBox ID="TxtCGHSCardValidity" runat="server" style="width: 98%;" maxlength="50"></asp:TextBox>
</td>
<td class="contentField">
Relation  with Employee/Main Member
</td>
<td >
<asp:DropDownList ID="DdlRelation" runat="server" Width="98%" ></asp:DropDownList>
</td>
</tr>
<tr class="contentBack">
<td class="contentField" >
Mobile No./ Phone No.</td>
<td >
<input id="txtmobile" type="text" runat="server" style="width: 98%;" maxlength="15" /></td>

<td class="contentField">
 <asp:Label ID="Lblpayerzone_H" runat="server"> Payer Zone</asp:Label>
</td>
<td>
    <asp:Label ID="Lblpayerzone" runat="server" CssClass="bluecontentbold"></asp:Label>
    <asp:DropDownList ID="DDLtpaZone" runat="server" Width="98%" Visible="false" >
</asp:DropDownList>
</td>
</tr>


<tr id="Tr_Occupation" visible="false" runat="server" >
<td class="contentField">
  <asp:Label ID="LblPatient" runat="server"  Text="Patient Occupation"></asp:Label>   
</td>
<td >
<input id="TxtPatOccupation" type="text"  runat="server" maxlength="50" style="width: 98%;" /></td>
<td class="contentField">
  <asp:Label ID="LblOccupation" runat="server"  Text="Employee/Primary Insured Occupation"></asp:Label>   
</td>
<td >
<input id="TxtEmpOccupation" type="text"  runat="server" maxlength="50" style="width: 98%;" /></td>
</tr>

<tr class="contentBack" runat="server" id="TR_PolicyProduct">
<td class="contentField" >
Card/Policy Product Type 
</td>
<td >
 <asp:TextBox ID="txtcardtype" runat="server" Width="98%" maxlength="60"></asp:TextBox></td>
 <td class="contentField" >
Employee ID
</td>
<td >
<input id="txtEmpID" runat="server" type="text" style="width: 98%;" maxlength="20" /></td>
</tr> 
 
 <tr id="TR_familyType" runat="server"  >
  <td class="contentField">
  <asp:Label ID="LblFamilyType" runat="server">Family Type </asp:Label>
</td>
  <td>
  <asp:DropDownList ID="DdlFamilyType" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList>
  </td>
  <td class="contentField">
   Family Card Type</td>
  <td>
  <asp:DropDownList ID="DdlFamilyCardType" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList>
  </td>
 </tr>
<tr>
<td class="contentField" >
Address</td>
<td>
<textarea id="txtaddr" runat="server" rows="2" cols="2" style="width: 98%;"></textarea></td>
<td class="contentField" >
E-Mail <asp:RegularExpressionValidator ID="revmailtor1" runat="server" ControlToValidate="txtmail"
ErrorMessage="Enter Correct Mail Format" Font-Size="XX-Small" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
 >Enter Correct Mail Format</asp:RegularExpressionValidator></td>
<td >
<input id="txtmail" runat="server" type="text" style="width: 98%;" maxlength="45" /></td>
</tr>
 <tr  id="TR_Village" runat="server">
  <td class="contentField">
  Patient Village</td>
  <td> 
 <asp:TextBox ID="TxtVillage" runat="server" Width="98%" MaxLength="50"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="ACEVillage" BehaviorID="ACBVillage" runat="server" MinimumPrefixLength="3" ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx" TargetControlID="TxtVillage" OnClientItemSelected ="VillageAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBEVillage" runat="server"  TargetControlID="TxtVillage" WatermarkText="Enter Village Name" WatermarkCssClass="watermarked" />

  </td>
  <td class="contentField">
  </td>
  <td>
  </td>
 </tr>
<tr class="contentBack">
<td class="contentField" >
City/Taluk</td>
<td >
<asp:TextBox ID="CityTB" runat="server" Width="98%" MaxLength="20"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACETaluk" BehaviorID="ACBTaluk" runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx" TargetControlID="CityTB" OnClientItemSelected ="TalukAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk" runat="server"  TargetControlID="CityTB" WatermarkText="Enter Taluk Name" WatermarkCssClass="watermarked" />

</td>
<td class="contentField" >
Postal Code</td>
<td >
<asp:TextBox ID="PostalCodeTB" runat="server" Width="98%" MaxLength="10"></asp:TextBox></td>
</tr>
<tr>
<td class="contentField" >
District</td>
<td >
<asp:TextBox ID="TxtDistrict" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACEDistrict" BehaviorID="ACBDistrict" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx" TargetControlID="TxtDistrict" OnClientItemSelected ="DistrictAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict" runat="server"  TargetControlID="TxtDistrict" WatermarkText="Enter Patient District" WatermarkCssClass="watermarked" />

</td>
<td class="contentField" >
 State </td>
 <td >
<asp:TextBox ID="TxtState" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
 </td> 
</tr>
<tr class="contentBack">
<td class="contentField" >
Country</td>
<td ><asp:TextBox ID="CountryTB" runat="server" Width="98%" MaxLength="20"></asp:TextBox></td>
<td class="contentField" >
 Insurance Company </td>
 <td >
 <asp:DropDownList ID="DdlInsComp" runat="server" Width="98%">
 </asp:DropDownList>
 </td> 
</tr>
<tr class="contentBack" id="TR_EmployerVillage" visible="false" runat="server">
<td class="contentField" >
    <asp:Label ID="LblEmployerVillage" runat="server" >Employer/Cooperative Society Village
    </asp:Label>
</td>
<td >
<asp:TextBox ID="TxtEmployerVillage" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACEVillage1" BehaviorID="ACBVillage1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx" TargetControlID="TxtEmployerVillage" OnClientItemSelected ="VillageAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender26" runat="server"  TargetControlID="TxtEmployerVillage" WatermarkText="Enter Cooperative Society Village" WatermarkCssClass="watermarked" />
</td>
<td class="contentField" >
<asp:Label ID="LblEmployerTaluk" runat="server"  >Employer/Cooperative Society Taluk
    </asp:Label></td>
<td>
<asp:TextBox ID="TxtEmployerTaluk" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACETaluk1" BehaviorID="ACBTaluk1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx" TargetControlID="TxtEmployerTaluk" OnClientItemSelected ="TalukAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk1" runat="server"  TargetControlID="TxtEmployerTaluk" WatermarkText="Enter Cooperative Society Taluk" WatermarkCssClass="watermarked" />
</td>
</tr>
<tr>
<td class="contentField" >
<asp:Label ID="LblEmployerDistrict" runat="server"  Visible="false">Employer/Cooperative Society District
</asp:Label></td>
<td>
<asp:TextBox ID="TxtEmployerDistrict" runat="server" Width="98%" MaxLength="50" Visible="false"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACEDistrict1" BehaviorID="ACBDistrict1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx" TargetControlID="TxtEmployerDistrict" OnClientItemSelected ="DistrictAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict1" runat="server"  TargetControlID="TxtEmployerDistrict" WatermarkText="Enter Cooperative Society District" WatermarkCssClass="watermarked" />
</td>
<td>
</td>
<td>
</td>
</tr>




<tr class="contentBack">
<td class="contentField" style="width:25%">
    Provider<sup>*</sup></td>
<td style="width:25%">
<asp:TextBox ID="TxtHospName" runat="server" style="width:95%;" MaxLength="50"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="TxtHospName" WatermarkText="Enter Hospital Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender14" BehaviorID="ACBHospital" runat="server" MinimumPrefixLength="3" ServiceMethod="GetAffiliatedHospital" ServicePath="../hConnect/HospAff.asmx" TargetControlID="TxtHospName" OnClientItemSelected ="HospcodeSelected"> </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="HidHospcode" />
<input type="hidden" runat="server" id="hidTpacode" />

</td>
<td class="contentField" style="width:25%">
 Patient IP No.</td>
 <td style="width:25%">
 <input id="TXTIPNum" style="width: 98%;" type="text" runat="server" maxlength="25" /></td>

</tr>
<tr>
 <td class="gridheader" colspan="4" >
 Patient Medical Details 
 </td>
</tr>
<tr class="contentBack">
<td class="contentField">
Chief Complaints/ Admission Ailment<sup>*</sup>
</td>
<td colspan="3">
<input id="txtailment" runat="server" style="width: 96%;" type="text" maxlength="200" />
</td>
</tr>
<tr>
 <td class="gridheader" colspan="4" >
 Patient Medical History
 </td>
</tr>
<tr class="contentBack">
<td class="contentField">
Duration of Present Ailment
</td>
<td colspan="3">
 <input id="txtdofpail" runat="server" type="text" style="width: 96%" maxlength="200" />
</td>
</tr>
<tr>
<td class="contentField">
Earlier History of Present Ailment
</td>
<td colspan="3">
 <input id="txtehistory" runat="server" type="text" style="width: 96%" maxlength="200" />
</td>
</tr>
<tr class="contentBack" id="TR_RelevantClinical" runat="server">
<td class="contentField">
Relevant Clinical Findings
</td>
<td colspan="3">
 <input id="txtcfinding" runat="server" type="text" style="width: 96%" maxlength="200" />
</td>
</tr>
<tr  id="TR_PEDComplication" runat="server">
 <td class="contentField">
 Whether Present Ailment is a Complication of any Chronic/
 Pre-Existing Disease/
 Operation
 </td>
 <td colspan="3">
 <asp:RadioButtonList ID="rbPredis" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem >No</asp:ListItem>
 <asp:ListItem Selected="True" >Not Mentioned</asp:ListItem>
 </asp:RadioButtonList> 
 <asp:TextBox ID="TxtComplication" runat="server" MaxLength="185" Width="60%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server"
 TargetControlID="TxtComplication"
 WatermarkText="If Yes, Since When & Remarks"
 WatermarkCssClass="watermarked" />
 </td>
 </tr>
<tr id="TR_Causes" runat="server">
<td class="contentField">
Whether present illness is due to 
</td>
<td colspan="3" >
    <asp:CheckBoxList ID="CBLIllnessReasons" runat="server" RepeatDirection="Horizontal">    
    </asp:CheckBoxList>
</td>
</tr>
<tr class="gridheader">
 <td colspan="3" >
 Provisional Diagnosis<sup>*</sup>
 </td>
 <td>ICD Code</td>
</tr>
<tr>
<td colspan="3" >
 <asp:TextBox ID="txtpdiagnosis1" runat="server" Rows="3" TextMode="MultiLine" Width="98%" MaxLength="200"></asp:TextBox>
</td>
<td><asp:TextBox ID="TxtICD1" runat="server" Width="95%" MaxLength="15" ></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="TxtICD1" OnClientItemSelected ="ICDSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server"
 TargetControlID="TxtICD1" WatermarkText="Enter ICD code" WatermarkCssClass="watermarked" /> </td>
</tr>
<tr class="gridheader">
 <td colspan="3" >
 Differential Diagnosis
 </td>
 <td>ICD 10 Code</td>
</tr>
<tr>
<td colspan="3">
<asp:TextBox ID="txtpdiagnosis2" runat="server" Rows="3" TextMode="MultiLine" Width="98%" MaxLength="200"></asp:TextBox>
</td>
<td><asp:TextBox ID="TxtICD2" runat="server" Width="95%" MaxLength="15"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender3" BehaviorID="AutoCompleteBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="TxtICD2" OnClientItemSelected ="ICDSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server"
 TargetControlID="TxtICD2" WatermarkText="Enter ICD code" WatermarkCssClass="watermarked" /> </td>
</tr>

<tr class="gridheader">
 <td colspan="3" >
 Proposed Line of Treatment<sup>*</sup>
 </td>
 <td>ICD 10 PCS Code</td>
</tr>
<tr class="contentBack">
<td class="contentField">
 Investigations
</td>
<td colspan="2">
<input id="txtinvest" runat="server" style="width: 96%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT1" runat="server" Width="95%" MaxLength="15"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender5" BehaviorID="AutoCompleteBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT1" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server"
 TargetControlID="TxtCPT1" WatermarkText="Enter CPT Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr >
<td class="contentField">
 Intensive Care
</td>
<td colspan="2">
<input id="txtintensive" runat="server" style="width: 96%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT2" runat="server" Width="95%" MaxLength="15"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender6" BehaviorID="AutoCompleteBehavior6" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT2" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server"
 TargetControlID="TxtCPT2" WatermarkText="Enter CPT Description " WatermarkCssClass="watermarked" /> </td>
</tr>
<tr class="contentBack">
<td class="contentField">
 Medical Management
</td>
<td colspan="2">
<input id="txtmedical" runat="server" style="width: 96%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT3" runat="server" Width="95%" MaxLength="15"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender7" BehaviorID="AutoCompleteBehavior7" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT3" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server"
 TargetControlID="TxtCPT3" WatermarkText="Enter CPT Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr>
<td class="contentField">
 Surgical Management
</td>
<td colspan="2">
<input id="txtsmanage" runat="server" style="width: 96%;" type="text" maxlength="200" />
</td>
<td> <asp:TextBox ID="TxtCPT4" runat="server" Width="95%" MaxLength="15"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender8" BehaviorID="AutoCompleteBehavior8" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT4" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server"
 TargetControlID="TxtCPT4" WatermarkText="Enter CPT Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr class="contentBack">
<td class="contentField">
 Other Treatments
</td>
<td colspan="2">
<input id="txtprothers" runat="server" style="width: 96%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT5" runat="server" Width="95%" MaxLength="15"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender9" BehaviorID="AutoCompleteBehavior9" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT5" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server"
 TargetControlID="TxtCPT5" WatermarkText="Enter CPT Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr runat="server" id="TR_TypeOfAnesthesia">
<td class="contentField">If surgery, type of Anesthesia
</td>
<td colspan="3"> 
    <asp:CheckBoxList ID="CBLAnesthesiaType" runat="server" RepeatDirection="Horizontal">
    </asp:CheckBoxList>
</td>
</tr>
 <tr runat="server" id="TR_ClinicalFindings">
<td colspan="4" >
 <div class="gridheader">Clinical Findings </div>
 <table style="width:100%">
 <tr class="contentField">
 <td> B.P. </td>
 <td>Pulse </td>
  <td>C.V.S.</td>
  <td> P.A.</td>
   <td> R.S.</td>
   <td>CNS</td>
 </tr>
 <tr >
 <td style="width:16%" >
 <asp:TextBox ID="txtBP" runat="server" MaxLength="15" Width="98%"  ></asp:TextBox> </td>
 <td style="width:16%" class="contentField"> 
 
 <asp:TextBox ID="Txtpulse" runat="server" MaxLength="15" Width="98%" ></asp:TextBox></td>
 <td style="width:16%" >
 <asp:TextBox ID="txtCVS" runat="server" MaxLength="15" Width="98%" ></asp:TextBox></td>
 <td style="width:16%" >
<asp:TextBox ID="txtPA" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td>
 <td style="width:16%" >
 <asp:TextBox ID="txtRS" runat="server" MaxLength="15" Width="98%"></asp:TextBox></td>
 <td style="width:20%" >
 <asp:TextBox ID="TxtCNS" runat="server" MaxLength="100" Width="98%"></asp:TextBox></td>
 </tr> 
 </table>
 </td>
 </tr>
 
 <tr runat="server" id="TR_PEDTable">
<td colspan="4" >
<table style=" width:100%">
 <tr class="gridheader" >
 <td colspan="2" >
 Pre-Existing Diseases</td>
 <td colspan="2"> Since When & Remarks</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Hyper Tension</td>
 <td >
 <asp:RadioButtonList ID="rbHT" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtHT" runat="server" MaxLength="185" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server"
 TargetControlID="txtHT"
 WatermarkText="If Yes, Since When & Remarks"
 WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Diabetic</td>
 <td >
 <asp:RadioButtonList ID="rbDiabetic" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtDiabetic" runat="server" MaxLength="185" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="txtDiabetic" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Heart</td>
 <td >
 <asp:RadioButtonList ID="rbHeart" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2">
 <asp:TextBox ID="txtHeart" runat="server" MaxLength="185" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="txtHeart" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 COPD</td>
 <td >
 <asp:RadioButtonList ID="rbCOPD" runat="server" CssClass="content" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem >No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td colspan="2">
 <asp:TextBox ID="txtcopd" runat="server" MaxLength="185" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender16" runat="server" TargetControlID="txtcopd" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 S.T.D./HIV</td>
 <td >
 <asp:RadioButtonList ID="rbSTD" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2">
 <asp:TextBox ID="txtstd" runat="server" MaxLength="185" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server" TargetControlID="txtstd" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Bronchail Asthama</td>
 <td >
 <asp:RadioButtonList ID="rbAsthama" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtAsthama" runat="server" MaxLength="185" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="txtAsthama" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr>
 <td class="contentField" >
  Epilepsy</td>
 <td >
 <asp:RadioButtonList ID="RadEpilepsy" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2" >
 <asp:TextBox ID="TxtEpilepsy" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender25" runat="server" TargetControlID="TxtEpilepsy" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
  Cancer</td>
 <td >
 <asp:RadioButtonList ID="RadCancer" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2">
 <asp:TextBox ID="TxtCancer" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender23" runat="server" TargetControlID="TxtCancer" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr>
 <td class="contentField" >
  Arthritis</td>
 <td >
 <asp:RadioButtonList ID="RadArthritis" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2" >
 <asp:TextBox ID="TxtArthritis" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender24" runat="server" TargetControlID="TxtArthritis" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" style=" width:25%">
 Congenital Disease</td>
 <td style=" width:25%">
 <asp:RadioButtonList ID="RadCongDis" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td class="contentField" style=" width:25%">
  Consanguineous Marriage
 </td>
 <td style=" width:25%">
 <asp:RadioButtonList ID="RadConsangMarriage" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Other Diseases</td>
 <td >
 <asp:RadioButtonList ID="rbDiseases" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtDiseases" runat="server" MaxLength="85" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server" TargetControlID="txtDiseases" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr>
 <td colspan="4" class="gridheader">&nbsp;</td>
 </tr>
 <tr>
 <td class="contentField" >
 Alcohol/Drugs Intoxication
 </td>
 <td >
 <asp:RadioButtonList ID="rbDrugsIntox" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td colspan="2" >
 <asp:TextBox ID="txtAlcoholDrug" runat="server" MaxLength="195" Width="96%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtAlcoholDrug" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Smoking History
 </td>
 <td >
 <asp:RadioButtonList ID="RdoSmoking" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td colspan="2" >
 <asp:TextBox ID="TxtSmoking" runat="server" MaxLength="195" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="TxtSmoking" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 </table>
 </td>
 </tr>
 
 <tr id="TRMAT0">
 <td class="gridheader" colspan="4">
 Maternity Details</td>
 </tr> 
 <tr class="contentBack" id="TRMAT1">
 <td class="contentField">
G&nbsp;
 <input id="txtg" runat="server" maxlength="10" style="width: 69px" type="text" />
 </td>
 <td class="contentField" >
 P
 <input id="txtp" runat="server" maxlength="10" style="width: 69px" type="text" /></td>
 <td class="contentField" >
 L
 <input id="txtl" runat="server" maxlength="10" style="width: 69px" type="text" /></td>
 <td class="contentField" >
 A
 <input id="txta" runat="server" maxlength="10" style="width: 69px" type="text" /></td>
 </tr>
 <tr id="TRMAT2">
 <td class="contentField" >
 &nbsp;LMP</td>
 <td >
 <input id="txtlmp" runat="server" maxlength="50" type="text" /></td>
 <td class="contentField" >
 &nbsp;EDD</td>
 <td >
 <input id="txtedd" runat="server" maxlength="50" type="text" /></td>
 </tr>
 <tr class="contentBack" id="TRMAT3">
 <td class="contentField" >
 &nbsp;Expected</td>
 <td >
 <asp:DropDownList ID="ddlexpected" runat="server" EnableViewState="true" >
 <asp:ListItem></asp:ListItem>
 <asp:ListItem Value="02">Normal</asp:ListItem>
 <asp:ListItem Value="01">LCS</asp:ListItem>
 </asp:DropDownList></td>
 <td >
 </td>
 <td >
 </td>
 </tr>
 <tr>
 <td class="gridheader" colspan="4" >
 In case of Accident</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Cause of Injury</td>
<td>
<textarea id="txtinjuri" runat="server" rows="4" cols="2" style="width: 98%"></textarea></td>
 <td class="contentField" >
 Date of Accident 
 </td>
 <td >
 <asp:TextBox ID="txtinjurydate" MaxLength="10" runat="server"></asp:TextBox>
 <a id="anchor3x" onclick="cal1x.select(document.getElementById('<%=txtinjurydate.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar5.jpg"/></a>
  </td>
 </tr>
 <tr>
 <td class="contentField" >
 F.I.R/M.L.C/ Doc Certificate </td>
 <td >
<asp:RadioButtonList ID="rbDocCer" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td></td>
 <td></td>
 </tr>
<tr>
 <td class="gridheader" colspan="4" >
 Hospital Details
 </td>
</tr>
<tr class="contentBack">
<td class="contentField">
 Admission Date/Time<sup>*</sup>
</td>
<td>
<input id="txtFromDate" runat="server" style="width:70px" type="text" enableviewstate="true" maxlength="10"/><a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar5.jpg"/></a><DIV id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></DIV> <asp:DropDownList id="ddlhour" runat="server" CssClass="content" >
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
<td class="contentField">
Expected Discharge Date<sup>*</sup>
</td>
<td>
<input id="txtToDate" runat="server" style="width: 121px" type="text" onchange='date1()' enableviewstate="true" maxlength="10" />
<a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar5.jpg"/></a>
</td>
</tr>
<tr>
<td class="contentField">
Room/Ward Type<sup>*</sup>
</td>
<td>
<input id="TxtRoomType" runat="server" style="width: 98%" type="text" maxlength="20" />
</td>
<td class="contentField">
Room No./Bed No.
</td>
<td>
 <asp:TextBox ID="TxtRoomNo" runat="server" Width="43%" MaxLength="15"></asp:TextBox>/<asp:TextBox ID="TxtBedNo" runat="server" Width="43%" MaxLength="15"></asp:TextBox> 
</td>
</tr>
<tr class="contentBack">
 <td class="contentField" >
 Duration of Stay (Days)</td>
 <td >
 <input id="txtdurstay" type="text" runat="server" style="width: 98%" maxlength="10" /></td>

 <td class="contentField">
 Request Type <sup>*</sup>
 </td>
 <td ><asp:RadioButtonList ID="RadioButtonList1" runat="server" 
 RepeatDirection="Horizontal">
 <asp:ListItem >EMERGENCY</asp:ListItem>
 <asp:ListItem Selected="true">SUBMITTED</asp:ListItem>
 </asp:RadioButtonList>
 <asp:label ID="LblReqType" runat="server" />
 </td>
 </tr>
 <tr >
  <td class="contentField">
 Treating Doctor (Dr.)<sup>*</sup></td>
 <td >
 <asp:TextBox ID="TxtDocName" runat="server" Width="98%" MaxLength="30"></asp:TextBox></td>
 <td class="contentField" >
 Doctor's Phone No.</td>
 <td >
 <input id="txtdphone" type="text" runat="server" style="width: 98%" maxlength="15" /></td>

 </tr>
 <tr><td class="contentField" >
 Doctor Registration No.</td>
 <td >
 <input id="txtregno" type="text" runat="server" style="width: 98%" maxlength="20" /></td>
  <td class="contentField" >
     Consultation fees</td>
 <td >
 <input id="txtdfee" type="text" runat="server" style="width: 98%" maxlength="10" />
 </td>
 
 </tr>
 
 <tr><td class="contentField" >
  Duty Doctor Charges</td>
 <td >
 <input id="Txtdutydoctor" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 <td class="contentField" >
 Nursing Charges</td>
 <td >
 <input id="Txtnursingcharges" type="text" runat="server" style="width:98%" maxlength="10" />
 </td>
  
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 <asp:Label runat="server" ID="LblRoomCharge_H"> Room Charges/Day<sup>*</sup></asp:Label>

 </td>
 <td >
 <input id="txtrrent" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
  <td class="contentField" >
 ICU Charges/Day</td>
 <td >
 <input id="txticucharge" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 </tr>
   <tr >
 <td class="contentField" >
 Medicine Charges</td>
 <td >
 <input id="txtmedicine" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
 <td class="contentField" >
 Investigation Charges</td>
 <td >
 <input id="txticharge" type="text" runat="server" style="width: 98%" maxlength="10" />
 </td>
 </tr>
  <tr class="contentBack">
 <td class="contentField" >
 Surgeon Charges</td>
 <td >
 <input id="TxtSurgeonCharges" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 <td class="contentField" >
 Assistant Surgeon Charges</td>
 <td >
 <input id="TxtAsstSurgeon" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 </tr>
 <tr>
 <td class="contentField" >
Anesthesia Charges</td>
 <td >
 <input id="TxtAnesthesia" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 <td class="contentField" >
 OT Charges</td>
 <td >
 <input id="txtexpen" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 
 </tr>
 <tr  class="contentBack">
 <td class="contentField" >
 Implant/Stent Name</td>
 <td >
 <asp:TextBox ID="TxtImplantName" runat="server" MaxLength="50" Width="98%" ></asp:TextBox></td>
 
 <td class="contentField" >
 Implant/Stent Charges</td>
 <td >
 <input id="TxtImplantCharge" type="text" runat="server" style="width:98%" maxlength="10" />
 </td>
 </tr>
 <tr >
 <td class="contentField" >
 Consumables Charges</td>
 <td >
 <input id="TxtConsumables" type="text" runat="server" style="width:98%" maxlength="10" />
 </td>
 <td class="contentField" >
 Diet Charges</td>
 <td >
 <asp:TextBox ID="TxtDiet" runat="server" MaxLength="10" Width="98%" ></asp:TextBox></td>
 
 
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 BedSide Procedure Charges</td>
 <td >
 <input id="TxtBedsidecharges" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 <td class="contentField" >
 Other Charges</td>
 <td >
 <input id="txtothers" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
 </tr>
 <tr >
 <td class="contentField" >
 <asp:Label runat="server" id="LblPackageH1">  Treatment/Procedure Package 1</asp:Label>
</td>
 <td colspan="3" >
 <asp:TextBox ID="TxtPackage" runat="server" style="width:65%"></asp:TextBox>
 <asp:DropDownList ID="DdlPackageRate" runat="server" Width="100px" EnableViewState="true" /> <asp:LinkButton ID="Lb1" runat="server" OnClientClick="showpre('TR_Package2'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtPackage" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/PackagerateAuto.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate" />
<input type="hidden" runat="server" id="TxtHidRebind" />
<input type="hidden" runat="server" id="TxtHisMandatory" />
 </td>
 </tr>
 <tr class="contentBack" id="TR_Package2">
 <td class="contentField" >
 Treatment/Procedure Package 2</td>
 <td colspan="3" >
 <asp:TextBox ID="TxtPackage1" runat="server" style="width:65%"></asp:TextBox>
 <asp:DropDownList ID="DdlPackageRat1" runat="server" Width="100px" EnableViewState="true" /> <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="showpre('TR_Package3'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server" TargetControlID="TxtPackage1" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender10" BehaviorID="PackageBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/PackagerateAuto.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage1" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate1" />
<input type="hidden" runat="server" id="TxtHidRebind1" />
 </td>
 </tr>
 <tr id="TR_Package3">
 <td class="contentField" >
 Treatment/Procedure Package 3</td>
 <td colspan="3" >
 <asp:TextBox ID="TxtPackage2" runat="server" style="width:65%"></asp:TextBox>
 <asp:DropDownList ID="DdlPackageRat2" runat="server" Width="100px" EnableViewState="true" /> <asp:LinkButton ID="LinkButton2" runat="server" OnClientClick="showpre('TR_Package4'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender20" runat="server" TargetControlID="TxtPackage2" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender11" BehaviorID="PackageBehavior3" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/PackagerateAuto.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage2" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate2" />
<input type="hidden" runat="server" id="TxtHidRebind2" />
 </td>
 </tr>
 <tr class="contentBack" id="TR_Package4">
 <td class="contentField" >
 Treatment/Procedure Package 4</td>
 <td colspan="3" >
 <asp:TextBox ID="TxtPackage3" runat="server" style="width:65%"></asp:TextBox>
 <asp:DropDownList ID="DdlPackageRat3" runat="server" Width="100px" EnableViewState="true" /> <asp:LinkButton ID="LinkButton3" runat="server" OnClientClick="showpre('TR_Package5'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender21" runat="server" TargetControlID="TxtPackage3" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender12" BehaviorID="PackageBehavior4" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/PackagerateAuto.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage3" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate3" />
<input type="hidden" runat="server" id="TxtHidRebind3" />
 </td>
 </tr>
 <tr id="TR_Package5">
 <td class="contentField" >
 Treatment/Procedure Package 5</td>
 <td colspan="3" >
 <asp:TextBox ID="TxtPackage4" runat="server" style="width:65%"></asp:TextBox>
 <asp:DropDownList ID="DdlPackageRat4" runat="server" Width="100px" EnableViewState="true" />
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender22" runat="server" TargetControlID="TxtPackage4" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender13" BehaviorID="PackageBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/PackagerateAuto.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage4" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate4" />
<input type="hidden" runat="server" id="TxtHidRebind4" />
 </td>
 </tr>
 <tr class="contentBack" valign="top" >
 <td class="contentField" >
 Treatment Cost<sup>*</sup></td>
 <td >
 <input id="txttcost" onkeyup="return validate(this)" type="text" runat="server" style="width: 98%" maxlength="15" /></td>
 <td class="contentField" >
 Cost (In Words)</td>
 <td >
 <asp:TextBox ID="Txttcostwords" runat="server" Width="96%" EnableViewState="true" MaxLength="200"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Case Sheet/Remarks</td>
 <td colspan="3">
 <textarea id="txtcasheet" style="width: 96%;" runat="server" rows="4" cols="2"></textarea></td>
 </tr>
<tr class="gridheader">
 <td colspan="2" >
 Upload Files/Reports/ID Details(Scanned PDF and JPG files)
 </td>
 <td colspan="2">
 Remarks
</td>
</tr>

<tr>
<td colspan="2">
&nbsp;1.&nbsp; <asp:FileUpload ID="File1" runat="server" />
</td>
<td colspan="2">
<asp:TextBox ID="txtremark1" runat="server" MaxLength="150" Width="96%"></asp:TextBox>
</td>
</tr>
<tr >
<td colspan="2" >
&nbsp;2.&nbsp;  <asp:FileUpload ID="File2" runat="server" />
</td>
<td colspan="2">
<asp:TextBox ID="txtremark2" runat="server" MaxLength="150" Width="96%"></asp:TextBox>
</td>
</tr>
<tr>
<td colspan="2">
&nbsp;3.&nbsp; <asp:FileUpload ID="File3" runat="server" />
</td>
<td colspan="2">
<asp:TextBox ID="txtremark3" runat="server" MaxLength="150" Width="96%"></asp:TextBox>
</td>
</tr>
<tr >
<td colspan="2">
&nbsp;4.&nbsp; <asp:FileUpload ID="File4" runat="server" />
</td>
<td colspan="2">
<asp:TextBox ID="txtremark4" runat="server" MaxLength="150" Width="96%"></asp:TextBox>
</td>
</tr> 
 <tr style="width:100%">
 <td colspan ="4">
 <table class="content" id="TBRereqFiles" runat="server" visible="false" style="width:100%" >  
 <tr>
 <td style="width:50%;">
 5.&nbsp; <asp:FileUpload ID="File5" runat="server" /></td>
 <td style="width:50%;">
 <asp:TextBox ID="txtremark5" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr class="gridheader"> 
 <td >
 Medical Information</td>
 <td >
 Remarks</td>
 </tr>
 <tr> 
 <td >
 6.&nbsp; <asp:FileUpload ID="File6" runat="server" /></td>
 <td >
 <asp:TextBox ID="txtremark6" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr> 
 <td >
 7.&nbsp; <asp:FileUpload ID="File7" runat="server" /></td>
 <td >
 <asp:TextBox ID="txtremark7" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 8.&nbsp; <asp:FileUpload ID="File8" runat="server" /></td>
 <td >
 <asp:TextBox ID="txtremark8" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 9.&nbsp; <asp:FileUpload ID="File9" runat="server" /></td>
 <td >
 <asp:TextBox ID="txtremark9" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
10. <asp:FileUpload ID="File10" runat="server" /></td>
 <td >
 <asp:TextBox ID="txtremark10" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr class="gridheader">
 <td >
 Bill Information
 </td>
 <td >
 Remarks</td>
 </tr>
 <tr>
 <td >
 11.<asp:FileUpload ID="File11" runat="server" /></td>
 <td >
 <asp:TextBox ID="txtremark11" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 12.<asp:FileUpload ID="File12" runat="server" /></td>
 <td >
 <asp:TextBox ID="txtremark12" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 13.<asp:FileUpload ID="File13" runat="server" /></td>
 <td >
 <asp:TextBox ID="txtremark13" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 14.<asp:FileUpload ID="File14" runat="server" /></td>
 <td >
 <asp:TextBox ID="txtremark14" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 15.<asp:FileUpload ID="File15" runat="server" /></td>
 <td >
 <asp:TextBox ID="txtremark15" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr class="gridheader">
 <td style="width: 384px" >
 Other Information</td>
 <td style="width: 384px" >
 Remarks</td>
 </tr>
 <tr>
 <td >
 16.<asp:FileUpload ID="File16" runat="server" /></td>
 <td >
 <asp:TextBox ID="txtremark16" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 17.<asp:FileUpload ID="File17" runat="server" /></td>
 <td >
 <asp:TextBox ID="txtremark17" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 18.<asp:FileUpload ID="File18" runat="server" /></td>
 <td >
 <asp:TextBox ID="txtremark18" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 19.<asp:FileUpload ID="File19" runat="server" /></td>
 <td >
 <asp:TextBox ID="txtremark19" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 20.<asp:FileUpload ID="File20" runat="server" /></td>
 <td >
 <asp:TextBox ID="txtremark20" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 </table>
 </td>
 </tr> 
 <tr>
 <td colspan="4" align="center"> 
 <asp:Button ID="BtnSubmit" runat="server" Text="Submit !!" CssClass="formbutton" Width="120px" OnClick="BtnSubmit_Click" />
 &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
 <input id="Reset1" type="reset" value="Reset" style="width:120px" class="formbutton" />
 </td>
 </tr>
 
</table>
 </form>

</body>
</html>
