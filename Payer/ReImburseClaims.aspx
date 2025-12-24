<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReImburseClaims.aspx.cs" Inherits="Payer_ReImburseClaims" EnableEventValidation="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title> MSHCS : Claims Management Platform </title>
 <link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
 <link rel="StyleSheet" href="../calendar.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="javascript" src="../CalendarPopup.js"></script>
 <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
 <script type="text/javascript" language="javascript" src="../ClaimReImbVal.js"></script>

<script type="text/javascript" language="javascript" id="jscal1x">
	document.write(getCalendarStyles());
	var cal1x = new CalendarPopup("testdiv1");
 </script>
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
 
 function EmailIDChk()
 {
 var emailid=document.getElementById('<%=txtmail.ClientID%>').value;
 if(emailid.length>1)
 {
 if(!echeck(emailid))
 { document.getElementById('<%=txtmail.ClientID%>').focus();
 return false;
 }
 }
 }
 
function date1()
{
if(!ValidateFromToDate(document.getElementById('<%=txtFromDate.ClientID%>').value,document.getElementById('<%=txtToDate.ClientID%>').value))
{ document.getElementById('<%=txtToDate.ClientID%>').value="";
 return false;}
else
{return true;}
}

function ValidateMinute()
{
 var Min = document.getElementById("<%=TxtMin.ClientID%>").value; 
 if(parseInt(Min)>59)
 {document.getElementById("<%=TxtMin.ClientID%>").value="59";} 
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
 }
 if(dt1.value.length>0)
 {
 if (isDate1(dt1.value)==false)
 {
	 dt1.focus();
	 return false;
 }
 }
 
 if(document.getElementById('<%=txtlmp.ClientID %>'))
 {
 var dt2=document.getElementById('<%=txtlmp.ClientID %>');
 if(dt2.value.length>0)
 {
 if (isDate1(dt2.value)==false)
 {
	 dt2.focus();
	 return false;
 }
 }
 }
 if(document.getElementById('<%=txtedd.ClientID %>'))
 {
var dt3=document.getElementById('<%=txtedd.ClientID %>');
if(dt3.value.length>0)
 {
 if (isDate1(dt3.value)==false)
 {
	 dt3.focus();
	 return false;
 }
 }
 }
if(document.getElementById('<%=txtinjurydate.ClientID %>'))
 {
 var dt4=document.getElementById('<%=txtinjurydate.ClientID %>');
 if(dt4.value.length>0)
 {
 if (isDate1(dt4.value)==false)
 {
	 dt4.focus();
	 return false;
 }
 }
 }
 return date1();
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

 function FinalValidation()
 { 
 var claimtype="IP";
 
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
 
 if(document.getElementById('<%=txttpaid.ClientID %>').value.length<3)
 {
 alert("Please Enter Payer/TPA ID !!");
 document.getElementById('<%=txttpaid.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=txtmobile.ClientID %>').value.length<10)
 {
 alert("Please Enter a Valid Mobile No. !!");
 document.getElementById('<%=txtmobile.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=txtpolno.ClientID %>').value.length<3)
 {
 alert("Please Enter Policy No !!");
 document.getElementById('<%=txtpolno.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=txtaddr.ClientID %>').value.length<3)
 {
 alert("Please Enter Address !!");
 document.getElementById('<%=txtaddr.ClientID %>').focus();
 return false;
 } 
 if(document.getElementById('<%=CityTB.ClientID %>').value.length<3)
 {
 alert("Please Enter City !!");
 document.getElementById('<%=CityTB.ClientID %>').focus();
 return false;
 } 
 
 if(document.getElementById('<%=PostalCodeTB.ClientID %>').value.length<3)
 {
 alert("Please Enter Pincode !!");
 document.getElementById('<%=PostalCodeTB.ClientID %>').focus();
 return false;
 } 
 if((document.getElementById('<%=TxtHospName.ClientID %>').value=="Enter Hospital/Lab/Clinic Name")||(document.getElementById('<%=TxtHospName.ClientID %>').value.length<3))
 {
 alert("Please Enter Hospital/Lab/Clinic Name !!");
 document.getElementById('<%=TxtHospName.ClientID %>').focus();
 return false;
 } 

 if(document.getElementById('<%=txthospcity.ClientID %>').value.length<3)
 {
 alert("Please Enter Hospital/Lab/Clinic Location !!");
 document.getElementById('<%=txthospcity.ClientID %>').focus();
 return false;
 } 
 
if(document.getElementById('<%=CBSpecialClaim.ClientID %>'))
{ 
var SpecialClaimType=document.getElementById('<%=CBSpecialClaim.ClientID%>').getElementsByTagName('input');
var isSpchkd=false;
for (var x = 0; x < SpecialClaimType.length; x++) 
{          
if (SpecialClaimType[x].checked) 
{ 
isSpchkd=true;
 break;
}
} 
if(!isSpchkd)
{
alert("Please Select Special Claim Type !!");
return false;
}
}  
 
 if(document.getElementById('<%=txtailment.ClientID %>').value.length<3)
 {
 alert("Please Enter Admission Ailment !!");
 document.getElementById('<%=txtailment.ClientID %>').focus();
 return false;
 }

if(document.getElementById('<%=txtpdiagnosis1.ClientID %>'))
{

 if(document.getElementById('<%=txtpdiagnosis1.ClientID %>').value.length<3)
 {
 alert("Please Enter Provisional Diagnosis !!");
 document.getElementById('<%=txtpdiagnosis1.ClientID %>').focus();
 return false;
 } 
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

 if(document.getElementById('<%=txtFromDate.ClientID %>').value.length<1)
 {
 alert("Please Select Admission/Visit Date/Time!!");
 document.getElementById('<%=txtFromDate.ClientID %>').focus();
 return false;
 }
 if(document.getElementById('<%=txtToDate.ClientID %>'))
 {
 if(document.getElementById('<%=txtToDate.ClientID %>').value.length<1)
 {
 alert("Please Select Discharge Date !!");
 document.getElementById('<%=txtToDate.ClientID %>').focus();
 return false;
 }
 }
    var objFromDate1 = document.getElementById("txtFromDate").value;
   var objToDate1 = document.getElementById("txtToDate").value;
 if(compareDate(objToDate1,objFromDate1))
 {
     alert("Expected Discharge Date should be Greater Than Admission Date");
     return false; 
 }
  var objFromDate2 = document.getElementById("txtFromDate").value;
 var dateAccident = document.getElementById("txtinjurydate").value;
 if(dateAccident.length >=10)
  {
  if(!compareDate(dateAccident,objFromDate2))
     {
         alert("Date of Accident should be Less Than or Equal to Admission Date");
         document.getElementById("txtinjurydate").focus();
         return false; 
     }
  }
 if(document.getElementById('<%=TxtRoomType.ClientID %>'))
{
if(document.getElementById('<%=TxtRoomType.ClientID %>').value.length<1)
{
 alert("Please Enter Room Type !!");
 document.getElementById('<%=TxtRoomType.ClientID %>').focus();
 return false;
} 
}
 if(document.getElementById('<%=TxtDocName.ClientID %>').value.length<3)
 {
 alert("Please Enter Doctor Name !!");
 document.getElementById('<%=TxtDocName.ClientID %>').focus();
 return false;
 }

if(document.getElementById('<%=txtrrent.ClientID %>'))
 {
 if(document.getElementById('<%=txtrrent.ClientID %>').value.length<2)
 {
 alert("Please Enter Room Rent !!");
 document.getElementById('<%=txtrrent.ClientID %>').focus();
 return false;
 }
}
 if(document.getElementById('<%=txttcost.ClientID %>').value.length<3)
 {
 alert("Please Enter Treatment Cost !!");
 document.getElementById('<%=txttcost.ClientID %>').focus();
 return false;
 } 
 
 if(!FileExtValidate())
 {
 return false;
 }
 if(!ValidateDate())
 { 
 return false;
 } 
 
var chklist=document.getElementById('<%=ChkBoxCheckList.ClientID%>').getElementsByTagName('input');
var ischkd=false;
for (var x = 0; x < chklist.length; x++) 
{          
if (chklist[x].checked) 
{ ischkd=true;
 break;
}
} 
if(!ischkd)
{
alert("Please Select Enclosed Documents  !!");
return false;
}

 if(document.getElementById('<%=GVUploadedFiles.ClientID %>'))
 { 
 if(!confirm("Have You Upload New Files for Claims Processing?If Yes Click Ok else Cancel"))
 {
 return false
 } 
 }
 else
 {
 var control=new Array("<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>","<%=File4.ClientID%>","<%=File5.ClientID%>");
 isfile=false;
 for(i=0;i<5;i++)
 {
 if(document.getElementById(control[i]))
 {
 if(document.getElementById(control[i]).value.length>3)
 {
 isfile=true;
 break;
 }
 }
 }
 if(!isfile)
 {
 alert("Please Upload Bill/Discharge Summary/Reports/ID details Files for Claims Processing !!");
 return false; 
 }
 }

 document.getElementById('<%=BtnSubmit.ClientID%>').style.display='none';
 onUpdating(); 
 } 
 
 function BtnUploadValidate()
 { 
 if(document.getElementById('<%=File0.ClientID%>').value.length>3)
 {
 if(!FileExtValidate())
 {
 return false;
 }
 }
 else
 {
 alert("Please choose one File !!");
 return false;
 }
 }
function FileExtValidate()
{
 var control=new Array("<%=File0.ClientID%>","<%=File1.ClientID%>","<%=File2.ClientID%>","<%=File3.ClientID%>","<%=File4.ClientID%>","<%=File5.ClientID%>");
 return FileExtVal(control);
}
function validate(thisObject) 
{
 var input = thisObject.value;	 
 if(input.length > 0) 
 {
 document.getElementById('<%=Txttcostwords.ClientID%>').value=convert(input);	 
 }
 else
 {
 document.getElementById('<%=Txttcostwords.ClientID%>').value ="";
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
break;
}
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
 }
 } 
 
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
 if(document.getElementById('TR_Package2'))
 { 
 if(document.getElementById('TxtHidRebind').value.length<1)
 { 
 document.getElementById('TR_Package2').style.display = 'none';
 }
 }
 if(document.getElementById('TR_Package3'))
 {
 if(document.getElementById('TxtHidRebind2').value.length<1)
 {
   document.getElementById('TR_Package3').style.display = 'none';
 }
 }
 if(document.getElementById('TR_Package4'))
 {
 if(document.getElementById('TxtHidRebind3').value.length<1)
 {
 document.getElementById('TR_Package4').style.display = 'none';
 }
 }
 if(document.getElementById('TR_Package5'))
 {
 if(document.getElementById('TxtHidRebind4').value.length<1)
 {
 document.getElementById('TR_Package5').style.display = 'none';
 }
 }
 }
 
 function OnPageLoad()
 {
 hidecell();
 ShowHideMaternity();
 SetContextKey('onload');
  if(top.location!=document.location){parent.resizeCaller();}
 }
 
function GetSelRate(ddlcontrol,hidcontrol)
{
 hidcontrol.value=ddlcontrol.value; 
}

function SetMasterContextKey()
 {
 var a='<%=(string)Session["entitycode"]%>'; 
 if($find('ACBVillage'))
 {
 $find('ACBVillage').set_contextKey(a); 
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

 </script>
 
 <script language="javascript"  type="text/javascript">
 
 
   function GetData()
    {
    var entitycode = '<%=(string)Session["entitycode"]%>';
 
     var memid=document.getElementById('<%=txttpaid.ClientID%>').value.trim();
     Sys.Net.WebServiceProxy.invoke("GetMemberData.asmx","GetMemberDetail", true,{"param1":memid,"param2":entitycode}, OnSucceeded,OnFailed,"user",1000000);
    }

  function OnSucceeded(result, eventArgs)
   {
    if(result[38] != "0")
     { 
       document.getElementById('<%=LblPayer.ClientID%>').innerHTML=result[39];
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
        if(result[5]== "")
         $find("TBEVillage").set_Text("");
        else
        $find("TBEVillage").set_Text(result[5]);
        
        document.getElementById('<%=Lblpayerzone.ClientID%>').innerHTML=result[7];
        
        if(result[40] != "")
        AssignDropdown1('<%=DdlRelation.ClientID%>',result[40]);
        else if(result[8] != "")
        AssignDropdown('<%=DdlRelation.ClientID%>',result[8]);
        else
        document.getElementById('<%=DdlRelation.ClientID%>').selectedIndex =0;
        
        if(result[9] != "")
        AssignDropdown1('<%=DdlFamilyCardType.ClientID%>',result[9]);
        else
        document.getElementById('<%=DdlFamilyCardType.ClientID%>').selectedIndex =0;
        if(result[10] != "")
        AssignDropdown1('<%=DdlFamilyType.ClientID%>',result[10]);
         else
        document.getElementById('<%=DdlFamilyType.ClientID%>').selectedIndex =0;
        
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

        var tempArr = new Array();
           if(document.getElementById('<%=rbHT.ClientID%>'))
{
        if(result[23] != "" )
          {
        tempArr = result[23].split('-');
        if (tempArr.length > 1)
         {
          var radio =  document.getElementsByName('<%=rbHT.ClientID%>'); 
          RadioBtnCheck(radio,tempArr[0]);
           if(tempArr[1] != "")
          $find("TextBoxWatermarkExtender11").set_Text(tempArr[1]);
          else
           $find("TextBoxWatermarkExtender11").set_Text("");
           if (tempArr.length > 2)
            {
            $find("TextBoxWatermarkExtender11").set_Text(tempArr[1]+ " " + tempArr[2]);
            }
         }
         else
          {
           document.getElementById('<%=txtHT.ClientID%>').value = result[23];
          }
          }
          else
          {
          var radio = document.getElementsByName('<%=rbHT.ClientID%>');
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
           if(tempArr[1] != "")
           $find("TextBoxWatermarkExtender12").set_Text(tempArr[1]);
           else
           $find("TextBoxWatermarkExtender12").set_Text("");
           if (tempArr.length > 2)
            {
             $find("TextBoxWatermarkExtender12").set_Text(tempArr[1]+ " " + tempArr[2]);
            }
           }
          else
           {
            document.getElementById('<%=txtDiabetic.ClientID%>').value = result[24];
           }
           }
           else
          {
          var radio = document.getElementsByName('<%=rbDiabetic.ClientID%>');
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
           if(tempArr[1] != "")
            $find("TextBoxWatermarkExtender13").set_Text(tempArr[1]);
             else
           $find("TextBoxWatermarkExtender13").set_Text("");
                if (tempArr.length > 2)
                {
                $find("TextBoxWatermarkExtender13").set_Text(tempArr[1]+ " " + tempArr[2]);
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
            if(tempArr[1] != "") 
            $find("TextBoxWatermarkExtender16").set_Text(tempArr[1]);
             else
           $find("TextBoxWatermarkExtender16").set_Text("");
                if (tempArr.length > 2)
                {
                $find("TextBoxWatermarkExtender16").set_Text(tempArr[1]+ " " + tempArr[2]);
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
            if(tempArr[1] != "") 
            $find("TextBoxWatermarkExtender17").set_Text(tempArr[1]);
             else
           $find("TextBoxWatermarkExtender17").set_Text("");
                if (tempArr.length > 2)
                {
                $find("TextBoxWatermarkExtender17").set_Text(tempArr[1]+ " " + tempArr[2]);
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
            if(tempArr[1] != "")
             $find("TextBoxWatermarkExtender14").set_Text(tempArr[1]);
              else
           $find("TextBoxWatermarkExtender14").set_Text("");
                if (tempArr.length > 2)
                {
                $find("TextBoxWatermarkExtender14").set_Text(tempArr[1]+ " " + tempArr[2]);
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
           if(tempArr[1] != "")
            $find("TextBoxWatermarkExtender15").set_Text(tempArr[1]);
            else
           $find("TextBoxWatermarkExtender15").set_Text("");
                if (tempArr.length > 2)
                {
                $find("TextBoxWatermarkExtender15").set_Text(tempArr[1]+ " " + tempArr[2]);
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
            
           
            if(result[31] != "")
            {
            tempArr = result[31].split('-');
            if (tempArr.length > 1)
            {
            var radio =  document.getElementsByName('<%=RadEpilepsy.ClientID%>'); 
            RadioBtnCheck(radio,tempArr[0]); 
             if(tempArr[1] != "")
            $find("TextBoxWatermarkExtender25").set_Text(tempArr[1]);
            else
           $find("TextBoxWatermarkExtender25").set_Text("");
                if (tempArr.length > 2)
                {
                $find("TextBoxWatermarkExtender25").set_Text(tempArr[1]+ " " + tempArr[2]);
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
           if(tempArr[1] != "")
           $find("TextBoxWatermarkExtender23").set_Text(tempArr[1]);
           else
           $find("TextBoxWatermarkExtender23").set_Text("");
                if (tempArr.length > 2)
                {
                $find("TextBoxWatermarkExtender23").set_Text(tempArr[1]+ " " + tempArr[2]);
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
            if(tempArr[1] != "")
             $find("TextBoxWatermarkExtender24").set_Text(tempArr[1]);
             else
           $find("TextBoxWatermarkExtender24").set_Text("");
                if (tempArr.length > 2)
                {
                $find("TextBoxWatermarkExtender24").set_Text(tempArr[1]+ " " + tempArr[2]);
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
            
            
          }
            
            if(result[36] != "")
            {
            tempArr = result[36].split('-');
            if (tempArr.length > 1)
            {
            var radio =  document.getElementsByName('<%=RdoSmoking.ClientID%>'); 
            RadioBtnCheck(radio,tempArr[0]); 
            if(tempArr[1] != "")
             $find("TextBoxWatermarkExtender21").set_Text(tempArr[1]);
             else
           $find("TextBoxWatermarkExtender21").set_Text("");
                if (tempArr.length > 2)
                {
                $find("TextBoxWatermarkExtender21").set_Text(tempArr[1]+ " " + tempArr[2]);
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
          $find("TextBoxWatermarkExtender21").set_Text("");
          }
          
           if(result[30] != "")
            {
            tempArr = result[30].split('-');
            if (tempArr.length > 1)
            {
             var radio =  document.getElementsByName('<%=rbDrugsIntox.ClientID%>'); 
            RadioBtnCheck(radio,tempArr[0]); 
             if(tempArr[1] != "")
            $find("TextBoxWatermarkExtender3").set_Text(tempArr[1]);
             else
           $find("TextBoxWatermarkExtender3").set_Text("");
                if (tempArr.length > 2)
                {
                $find("TextBoxWatermarkExtender3").set_Text(tempArr[1]+ " " + tempArr[2]);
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
            
            document.getElementById('<%=txtcorporate.ClientID%>').value = result[37];
            
     }
     else
      {
      document.getElementById('<%=LblPayer.ClientID%>').innerHTML="";
       document.getElementById('<%=txttpaid.ClientID%>').value="";
       document.getElementById('<%=txtpname.ClientID%>').value="";
       document.getElementById('<%=txtEmpName.ClientID%>').value="";
        document.getElementById('<%=txtage.ClientID%>').value="";
       
       document.getElementById('<%=DDlage.ClientID%>').value="01";
   
        document.getElementById('<%=ddlsex.ClientID%>').selectedIndex =0;
      
         $find("TBEVillage").set_Text("");
     
        document.getElementById('<%=Lblpayerzone.ClientID%>').innerHTML="";
        
         document.getElementById('<%=DdlRelation.ClientID%>').selectedIndex =0;
        document.getElementById('<%=DdlFamilyCardType.ClientID%>').selectedIndex =0;
         document.getElementById('<%=DdlFamilyType.ClientID%>').selectedIndex =0;
         document.getElementById('<%=DdlInsComp.ClientID%>').selectedIndex =0;  
         document.getElementById('<%=txtcorporate.ClientID%>').value="";
        document.getElementById('<%=txtmobile.ClientID%>').value="";
        document.getElementById('<%=txtcardtype.ClientID%>').value="";
        document.getElementById('<%=txtpolno.ClientID%>').value="";
        document.getElementById('<%=txtaddr.ClientID%>').value="";
        document.getElementById('<%=txtmail.ClientID%>').value="";
        document.getElementById('<%=CityTB.ClientID%>').value="";
        document.getElementById('<%=CountryTB.ClientID%>').value="";
        document.getElementById('<%=PostalCodeTB.ClientID%>').value="";       
        document.getElementById('<%=TxtCGHSCardValidity.ClientID%>').value="";
        document.getElementById('<%=txtEmpID.ClientID%>').value="";
        
         radio = document.getElementsByName('<%=rbHT.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender11").set_Text("");
         
          
        radio = document.getElementsByName('<%=rbDiabetic.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender12").set_Text("");
         
         radio = document.getElementsByName('<%=rbHeart.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender13").set_Text("");
          
          
            radio = document.getElementsByName('<%=rbCOPD.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender16").set_Text("");
          
            
            radio = document.getElementsByName('<%=rbSTD.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender17").set_Text("");
          
            
            radio = document.getElementsByName('<%=rbAsthama.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender14").set_Text("");
          
            
             radio = document.getElementsByName('<%=rbDiseases.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender15").set_Text("");
          
            
           
             radio = document.getElementsByName('<%=RadEpilepsy.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender25").set_Text("");
          
            
            radio = document.getElementsByName('<%=RadCancer.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender23").set_Text("");
          
            
             radio = document.getElementsByName('<%=RadArthritis.ClientID%>');
          RadioBtnCheck(radio,"Not Mentioned");
          $find("TextBoxWatermarkExtender24").set_Text("");
          
            
             radio =  document.getElementsByName('<%=RadCongDis.ClientID%>'); 
             RadioBtnCheck(radio,"No"); 
           
            
          radio =  document.getElementsByName('<%=RadConsangMarriage.ClientID%>'); 
             RadioBtnCheck(radio,"No"); 
           
         radio = document.getElementsByName('<%=RdoSmoking.ClientID%>');
          RadioBtnCheck(radio,"No");
          $find("TextBoxWatermarkExtender21").set_Text("");
         
          
           radio = document.getElementsByName('<%=rbDrugsIntox.ClientID%>');
          RadioBtnCheck(radio,"No");
          $find("TextBoxWatermarkExtender3").set_Text("");
        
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
 
  function AssignDropdown1(controlid,value) 
  {
   var mySelect = document.getElementById(controlid);
   for (var index = 0, roof = mySelect.options.length; index < roof; index++) {
   if (value == mySelect.options[index].text) {
      mySelect.options[index].selected = true;
      break;
    }
   }
  }
 function CheckBoxListSelect()
{   
var chkBoxList = document.getElementById('<%=CBLIllnessReasons.ClientID%>');
var chkBoxCount= chkBoxList.getElementsByTagName("input");
if(chkBoxCount[7].checked)
{
for(var i=0;i<chkBoxCount.length-1;i++)
{
chkBoxCount[i].checked = false;
}
}
}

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
 
 
 </script>
 
</head>
<body ondragstart="return false" draggable="false" onload=" OnPageLoad();">
<center>
<form id="form1" runat="server">
<ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<table width="100%" style="text-align:left" class="content" >
<tr >
 <td colspan="4" align="center"> <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label> &nbsp;  
 
 <asp:Panel ID="pnlPopup" runat="server" CssClass="progress" style="display:none;">
 <div class="container">
 <div class="header">Please Wait...Your Request is Submitting...</div>
 <div class="body">
 <img src="../imagesNew/activity.gif" alt="" />
 </div>
 </div>
 </asp:Panel> 
 <asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center"
 AutoGenerateColumns="False" >
 <HeaderStyle CssClass="gridheader1" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns> 
 <asp:HyperLinkField DataTextField="HID" DataNavigateUrlFields="HID,refno,claimtype"
 DataNavigateUrlFormatString="~/hConnect/ClaimsHistory.aspx?ctype={2}&refno={1}&HID={0}"
 HeaderText="History Id" />
 <asp:BoundField DataField="CUS_REQUEST" HeaderText="Request" />
 <asp:BoundField DataField="TPARESPONSE" HeaderText="Payer Response" />
 <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Claim Status" />
 <asp:BoundField DataField="DATETIME" HeaderText="Submission Time" />
 <asp:BoundField DataField="AUTHORIZEDTIME" HeaderText="Process Time" />
 <asp:BoundField DataField="TOTALAPPAMOUNT" HeaderText="App. Amt." />
 <asp:BoundField DataField="approvedby" HeaderText="Processed By" />
 </Columns>
 </asp:GridView>
 </td>
 </tr>
<tr>
<td colspan="4" class="gridheader" >
Patient/Member Information
</td>
</tr>

<tr>
<td class="contentField">
    Payer/TPA Id <sup>*</sup>
</td>
<td>
<asp:TextBox ID="txttpaid" runat="server" Width="65%" MaxLength="30"></asp:TextBox>

    <input id="BtnMemberSearch" type="button" runat="server" class="formbutton"  value="Search" onclick="GetData();" style="width:30%;" />

<%--<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender10" BehaviorID="AutoCompleteBehavior4" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPayerMember" ServicePath="PayerMemberAuto.asmx" TargetControlID="txttpaid"  OnClientItemSelected ="MemberSelected" > </ajaxToolkit:AutoCompleteExtender>
--%>
</td>
<td class="contentField" >
 Policy No./Family Card No. <sup>*</sup> </td>
<td >
<input id="txtpolno" runat="server" type="text" style="width: 95%;" maxlength="50" /></td>

</tr>
<tr class="contentBack">
<td class="contentField" style="width:25%" >
Patient Name<sup>*</sup></td>
<td style="width:25%">
<asp:TextBox ID="txtpname" runat="server" Width="95%" MaxLength="100"></asp:TextBox>
</td>
<td class="contentField" style="width:25%">
 Employer/Corporate 
</td>
<td style="width:25%">
<input id="txtcorporate" type="text" runat="server" maxlength="50" style="width: 95%;" /></td>
</tr>
<tr>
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
<td class="contentField" >
Employee/ Primary Policy Holder
</td>
<td >
<input id="txtEmpName" style="width: 95%;" type="text" runat="server" maxlength="30" /></td>
</tr>
<tr class="contentBack">
<td class="contentField">
    Payer<sup>*</sup></td>
<td>
 <asp:Label ID="LblPayer" runat="server" CssClass="bluecontentbold"></asp:Label>
</td>
<td class="contentField">
 Payer Zone<sup>*</sup></td>
<td>
<asp:Label ID="Lblpayerzone" runat="server" CssClass="bluecontentbold"></asp:Label>
</td>
</tr>

<tr class="contentBack">
<td class="contentField"><asp:Label ID="LblTokenVal" runat="server"></asp:Label> Card Validity
 </td>
<td >
 <asp:TextBox ID="TxtCGHSCardValidity" runat="server" style="width: 95%;" MaxLength="50"></asp:TextBox>
</td>
<td class="contentField" >
Employee ID
</td>
<td >
<input id="txtEmpID" runat="server" type="text" style="width: 95%;" maxlength="20" /></td>
</tr>
<tr>
<td class="contentField" >
Mobile No.<sup>*</sup></td>
<td>
<input id="txtmobile" type="text" runat="server" style="width: 95%;" maxlength="15" /></td>
<td class="contentField">
Relation with Main Member/ Employee</td>
<td>
<asp:DropDownList ID="DdlRelation" runat="server" CssClass="content" Width="95%" ></asp:DropDownList>

</td>
</tr>
<tr>
<td class="contentField">
LandLine Phone No.<sup>*</sup></td>
<td>
<input id="TxtPhone" type="text" runat="server" style="width: 95%;" maxlength="15" /></td>
<td class="contentField" >
 Policy Product/Card Type 
</td>
<td >
 <asp:TextBox ID="txtcardtype" runat="server" Width="95%" MaxLength="60"></asp:TextBox></td>
</tr>
<tr class="contentBack">
<td class="contentField" >
 Patient IP No.</td>
 <td >
 <input id="TXTIPNum" style="width: 95%;" type="text" runat="server" maxlength="30" /></td>
<td></td>
<td></td>
</tr>
 <tr id="TR_familyType" runat="server"  >
  <td class="contentField">
 Family Type</td>
  <td>  
  <asp:DropDownList ID="DdlFamilyType" runat="server" CssClass="content" Width="95%"></asp:DropDownList>
  </td>
  <td class="contentField">
 Family Card Type</td>
  <td>
  <asp:DropDownList ID="DdlFamilyCardType" runat="server" CssClass="content" Width="95%"></asp:DropDownList>
  </td>
 </tr>
 <tr  id="TR_Village" runat="server">
  <td class="contentField">
 Village</td>
  <td>
 <%-- <asp:DropDownList ID="DdlVillage" runat="server" CssClass="content" Width="95%"></asp:DropDownList>--%>
  <asp:TextBox ID="TxtVillage" runat="server" Width="98%" MaxLength="50"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="ACEVillage" BehaviorID="ACBVillage" runat="server" MinimumPrefixLength="3" ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx" TargetControlID="TxtVillage" OnClientItemSelected ="VillageAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBEVillage" runat="server"  TargetControlID="TxtVillage" WatermarkText="Enter Village Name" WatermarkCssClass="watermarked" />
  </td>
  <td class="contentField">
  </td>
  <td>
  </td>
 </tr>
<tr>
<td class="contentField">
Address<sup>*</sup></td>
<td>
<textarea id="txtaddr" runat="server" rows="2" cols="2" style="width: 95%; height: 48px"></textarea></td>
<td class="contentField" >
E-Mail</td>
<td >
<input id="txtmail" runat="server" type="text" style="width: 95%;" maxlength="50" /></td>
</tr>
<tr class="contentBack">
<td class="contentField" >
City<sup>*</sup></td>
<td >
<asp:TextBox ID="CityTB" runat="server" Width="95%" MaxLength="30"></asp:TextBox></td>
<td class="contentField" >
Postal Code<sup>*</sup></td>
<td >
<asp:TextBox ID="PostalCodeTB" runat="server" Width="95%" MaxLength="10"></asp:TextBox></td>
</tr>
<tr>
<td class="contentField" >
Country</td>
<td >
<asp:TextBox ID="CountryTB" runat="server" Width="95%" MaxLength="30"></asp:TextBox></td>
<td class="contentField" >
 Insurance Company </td>
 <td >
 <asp:DropDownList ID="DdlInsComp" runat="server" CssClass="content" Width="95%">
 </asp:DropDownList>
 </td> 
</tr>


<tr class="contentBack">
 <td class="contentField" style="width:25%">
 Hospital/Lab/Clinic Name<sup>*</sup></td>
 <td style="width:25%">
 <asp:TextBox ID="TxtHospName" runat="server" style="width:95%;" MaxLength="50"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender20" runat="server" TargetControlID="TxtHospName" WatermarkText="Enter Hospital/Lab/Clinic Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender4" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCompletionListHospital" ServicePath="../hConnect/Hospdc.asmx" TargetControlID="TxtHospName" OnClientItemSelected ="HospcodeSelected"> </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="HidHospcode" />
 </td>
 <td class="contentField" style="width:25%">
 Hospital/Lab/Clinic Phone No.
 </td>
 <td style="width:25%">
 <asp:TextBox ID="TxtProviderPhone" runat="server" style="width:95%;" MaxLength="15"></asp:TextBox>
 </td>
 </tr>
<tr>
<td class="contentField" >
 Hospital/Lab/Clinic Address</td>
<td >
<asp:TextBox ID="txthospadd" runat="server" Width="95%" MaxLength="100"></asp:TextBox></td>
<td class="contentField" >
 Hospital/Lab/Clinic City<sup>*</sup> </td>
 <td > <asp:TextBox ID="txthospcity" runat="server" Width="95%" MaxLength="30"></asp:TextBox>
 </td> 
</tr>

<tr class="contentBack">
<td class="contentField" >
 Hospital/Lab/Clinic Reg. No.</td>
<td >
<asp:TextBox ID="TxtHospRegno" runat="server" Width="95%" MaxLength="50"></asp:TextBox></td>
<td class="contentField" >
 Hospital/Lab/Clinic Size (No. of Beds)</td>
 <td > <asp:TextBox ID="TxtHospSize" runat="server" Width="95%" MaxLength="50"></asp:TextBox>
 </td> 
</tr>
<tr >
<td class="contentField" >
 Customer's Bank Name</td>
<td >
<asp:TextBox ID="txtbankname" runat="server" Width="95%" MaxLength="50"></asp:TextBox></td>
<td class="contentField" >
 Bank MICR/IFSC Code </td>
 <td > <asp:TextBox ID="txtbankmicr" runat="server" Width="95%" MaxLength="10"></asp:TextBox>
 </td> 
</tr>
<tr class="contentBack">
 <td class="contentField">
 Customer Bank A/C No.</td>
 <td>
 <asp:TextBox ID="txtbankac" runat="server" style="width:95%;" MaxLength="30"></asp:TextBox>
 </td>
 <td class="contentField">
 Bank Branch City 
 </td>
 <td><asp:TextBox ID="txtbankcity" runat="server" style="width:95%;" MaxLength="30"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR_special" runat="server" visible="false">
 <td class="contentField">
 Special Claim Type<sup>*</sup>
 </td>
 <td colspan="3">
    <asp:CheckBoxList ID="CBSpecialClaim" runat="server" CssClass="content" RepeatDirection="Horizontal">
    </asp:CheckBoxList>
 </td>
 </tr>
<tr>
 <td class="gridheader" colspan="4" >
 Patient Medical Details
 </td>
</tr>
<tr class="contentBack">
<td class="contentField">
 Admission Ailment/Visit Purpose<sup>*</sup>
</td>
<td colspan="3">
<input id="txtailment" runat="server" style="width: 98%;" type="text" maxlength="200" />
</td>
</tr>
<tr  id="TRVisitType" runat="server" visible="false">
<td class="contentField">
 Visit Type<sup>*</sup>
</td>
<td colspan="3">
    <asp:RadioButtonList ID="RdoVisitType" runat="server" RepeatDirection="Horizontal">
    <asp:ListItem  Value="0" Text="Pre-Hospitalization" Selected="true"></asp:ListItem>
    <asp:ListItem  Value="1" Text="Post-Hospitalization"></asp:ListItem>
    </asp:RadioButtonList>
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
 <input id="txtdofpail" runat="server" type="text" style="width: 98%" maxlength="200" />
</td>
</tr>
<tr>
<td class="contentField">
Earlier History of Present Ailment
</td>
<td colspan="3">
 <input id="txtehistory" runat="server" type="text" style="width: 98%" maxlength="200" />
</td>
</tr>
<tr class="contentBack">
<td class="contentField">
Relevant Clinical Findings
</td>
<td colspan="3">
 <input id="txtcfinding" runat="server" type="text" style="width: 98%" maxlength="200" />
</td>
</tr>
<tr>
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
 <asp:TextBox ID="TxtComplication" runat="server" MaxLength="300" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server"
 TargetControlID="TxtComplication"
 WatermarkText="If Yes, Since When & Remarks"
 WatermarkCssClass="watermarked" />
 </td>
 </tr>
   <tr>
<td class="contentField">
Whether present illness is due to 
</td>
<td colspan="3" >
    <asp:CheckBoxList ID="CBLIllnessReasons" runat="server" RepeatDirection="Horizontal">   
    </asp:CheckBoxList>
</td>
</tr>
<tr class="gridheader" id="TR_provdiag" runat="server">
 <td colspan="3" >
 Provisional Diagnosis<sup>*</sup>
 </td>
 <td>ICD Code</td>
</tr>
<tr id="TR_provdiag1" runat="server">
<td colspan="3" >
 <asp:TextBox ID="txtpdiagnosis1" runat="server" Rows="3" TextMode="MultiLine" Width="98%" MaxLength="500"></asp:TextBox>
</td>
<td><asp:TextBox ID="TxtICD1" runat="server" Width="95%" MaxLength="15"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="TxtICD1" OnClientItemSelected ="ICDSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server"
 TargetControlID="TxtICD1" WatermarkText="Enter ICD code" WatermarkCssClass="watermarked" /> </td>
</tr>
<tr class="gridheader" id="TR_provdiag2" runat="server">
 <td colspan="3" >
 Final & Differential Diagnosis
 </td>
 <td>ICD Code</td>
</tr>
<tr id="TR_provdiag3" runat="server">
<td colspan="3">
<asp:TextBox ID="txtpdiagnosis2" runat="server" Rows="3" TextMode="MultiLine" Width="98%" MaxLength="500"></asp:TextBox>
</td>
<td><asp:TextBox ID="TxtICD2" runat="server" Width="95%" MaxLength="15"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender3" BehaviorID="AutoCompleteBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="TxtICD2" OnClientItemSelected ="ICDSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server"
 TargetControlID="TxtICD2" WatermarkText="Enter ICD code" WatermarkCssClass="watermarked" /> </td>
</tr>

<tr class="gridheader" id="TR_TreatmentLine" runat="server">
 <td colspan="3" >
Line of Treatment<sup>*</sup>
 </td>
 <td>ICD PCS Code</td>
</tr>
<tr class="contentBack" id="TR_TreatmentLine1" runat="server">
<td class="contentField">
 Investigations
</td>
<td colspan="2">
<input id="txtinvest" runat="server" style="width: 98%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT1" runat="server" Width="95%" maxlength="15"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender5" BehaviorID="AutoCompleteBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT1" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server"
 TargetControlID="TxtCPT1" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr id="TR_TreatmentLine2" runat="server">
<td class="contentField">
 Intensive Care
</td>
<td colspan="2">
<input id="txtintensive" runat="server" style="width: 98%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT2" runat="server" Width="95%" maxlength="15"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender6" BehaviorID="AutoCompleteBehavior6" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT2" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server"
 TargetControlID="TxtCPT2" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="watermarked" /> </td>
</tr>
<tr class="contentBack" id="TR_TreatmentLine3" runat="server">
<td class="contentField">
 Medical Management
</td>
<td colspan="2">
<input id="txtmedical" runat="server" style="width: 98%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT3" runat="server" Width="95%" maxlength="15"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender7" BehaviorID="AutoCompleteBehavior7" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT3" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server"
 TargetControlID="TxtCPT3" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr id="TR_TreatmentLine4" runat="server">
<td class="contentField">
 Surgical Management
</td>
<td colspan="2">
<input id="txtsmanage" runat="server" style="width: 98%;" type="text" maxlength="200" />
</td>
<td> <asp:TextBox ID="TxtCPT4" runat="server" Width="95%" maxlength="15"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender8" BehaviorID="AutoCompleteBehavior8" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT4" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server"
 TargetControlID="TxtCPT4" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr class="contentBack" id="TR_TreatmentLine5" runat="server">
<td class="contentField">
 Other Treatments
</td>
<td colspan="2">
<input id="txtprothers" runat="server" style="width: 98%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT5" runat="server" Width="95%" maxlength="15"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender9" BehaviorID="AutoCompleteBehavior9" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT5" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server"
 TargetControlID="TxtCPT5" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr runat="server" id="TR_TypeOfAnesthesia">
<td class="contentField">If surgery, type of Anesthesia
</td>
<td colspan="3"> 
    <asp:CheckBoxList ID="CBLAnesthesiaType" runat="server" RepeatDirection="Horizontal">
    </asp:CheckBoxList>
</td>
</tr>
<tr id="TR_ClinicalFind" runat="server">
<td colspan="4" >
 <div class="gridheader">Clinical Findings </div>
 <table style="width:100%" id="TR_BP" runat="server">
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
 <asp:TextBox ID="txtBP" runat="server" MaxLength="15" Width="96%" ></asp:TextBox> </td>
 <td style="width:16%" class="contentField"> 
 
 <asp:TextBox ID="Txtpulse" runat="server" MaxLength="15" Width="96%" ></asp:TextBox></td>
 <td style="width:16%" >
 <asp:TextBox ID="txtCVS" runat="server" MaxLength="15" Width="96%" ></asp:TextBox></td>
 <td style="width:16%" >
<asp:TextBox ID="txtPA" runat="server" MaxLength="15" Width="96%" ></asp:TextBox></td>
 <td style="width:16%" >
 <asp:TextBox ID="txtRS" runat="server" MaxLength="15" Width="96%" ></asp:TextBox></td>
 <td style="width:20%" >
 <asp:TextBox ID="TxtCNS" runat="server" MaxLength="15" Width="96%" ></asp:TextBox></td>
 </tr>
 
 </table>
 </td>
 </tr>

 <tr class="gridheader" id="TR_Pre" runat="server">
 <td colspan="2" >
 Pre-Existing Diseases</td>
 <td colspan="2"> Since When & Remarks</td>
 </tr>
 <tr class="contentBack" id="TR_Pre1" runat="server">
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
 <asp:TextBox ID="txtHT" runat="server" MaxLength="200" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server"
 TargetControlID="txtHT"
 WatermarkText="If Yes, Since When & Remarks"
 WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr id="TR_Pre2" runat="server">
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
 <asp:TextBox ID="txtDiabetic" runat="server" MaxLength="200" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="txtDiabetic" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr class="contentBack" id="TR_Pre3" runat="server">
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
 <asp:TextBox ID="txtHeart" runat="server" MaxLength="200" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="txtHeart" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr id="TR_Pre4" runat="server">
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
 <asp:TextBox ID="txtcopd" runat="server" MaxLength="200" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender16" runat="server" TargetControlID="txtcopd" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr class="contentBack" id="TR_Pre5" runat="server">
 <td class="contentField" >
 HIV/S.T.D.</td>
 <td >
 <asp:RadioButtonList ID="rbSTD" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2">
 <asp:TextBox ID="txtstd" runat="server" MaxLength="300" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server" TargetControlID="txtstd" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr id="TR_Pre6" runat="server">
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
 <asp:TextBox ID="txtAsthama" runat="server" MaxLength="200" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="txtAsthama" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr id="TR_Epilepsy" runat="server">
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
 <tr class="contentBack" runat="server" id="TR_Cancer">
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
 <tr runat="server" id="TR_Arthritis">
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
 <tr class="contentBack" runat="server" id="TR_Congenital">
 <td class="contentField" >
 Congenital Disease</td>
 <td >
 <asp:RadioButtonList ID="RadCongDis" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td class="contentField" >
  Consanguineous Marriage
 </td>
 <td >
 <asp:RadioButtonList ID="RadConsangMarriage" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 </tr>
 <tr class="contentBack" id="TR_Pre7" runat="server">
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
 <asp:TextBox ID="txtDiseases" runat="server" MaxLength="200" Width="98%"></asp:TextBox>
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
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td colspan="2" >
 <asp:TextBox ID="txtAlcoholDrug" runat="server" MaxLength="300" Width="98%"></asp:TextBox>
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
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender21" runat="server" TargetControlID="TxtSmoking" WatermarkText="If Yes, Since When & Remarks" WatermarkCssClass="watermarked" />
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
 LMP(Last Menstrual Period)</td>
 <td >
 <input id="txtlmp" runat="server" maxlength="10" type="text"  /> <a id="anchor5x" onclick="cal1x.select(document.getElementById('<%=txtlmp.ClientID%>'),'anchor5x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a></td>
 <td class="contentField" >
EDD (Expected Delivery Date)</td>
 <td >
 <input id="txtedd" runat="server" maxlength="10" type="text" /> <a id="anchor4x" onclick="cal1x.select(document.getElementById('<%=txtedd.ClientID%>'),'anchor4x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a></td>
 </tr>
 <tr class="contentBack" id="TRMAT3">
 <td class="contentField" >
Expected</td>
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
 <td >
 <textarea id="txtinjuri" runat="server" rows="4" style="width: 98%"></textarea></td>
 <td class="contentField" >
 Date of Accident 
 </td>
 <td >
 <asp:TextBox ID="txtinjurydate" MaxLength="10" runat="server"></asp:TextBox>
 <a id="anchor3x" onclick="cal1x.select(document.getElementById('<%=txtinjurydate.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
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
 Hospital/Lab/Clinic Details
 </td>
</tr>
<tr class="contentBack">
<td class="contentField">
 Admission/Visit Date/Time<sup>*</sup>
</td>
<td>
<input id="txtFromDate" runat="server" style="width:70px" type="text" enableviewstate="true" maxlength="10"/><a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a><DIV id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></DIV> 
<asp:DropDownList id="ddlhour" runat="server" CssClass="content" >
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
 </asp:DropDownList><asp:TextBox ID="TxtMin" MaxLength="2" Text="0" runat="server" CssClass="content" ></asp:TextBox><asp:DropDownList id="ddlampm" runat="server" CssClass="content">
 <asp:ListItem>AM</asp:ListItem>
 <asp:ListItem>PM</asp:ListItem>
 </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NUD1" runat="server" Step="1" TargetControlID="TxtMin" Minimum="0" Maximum="59" Width="39" Tag="1" /> 
 </td>
<td class="contentField">
Discharge Date/Time<sup>*</sup>
</td>
<td>
<input id="txtToDate" runat="server" style="width:65px" type="text" onchange='date1()' enableviewstate="true" maxlength="10" />
<a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
<asp:DropDownList id="DdlHour1" runat="server" CssClass="content" >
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
 </asp:DropDownList><asp:TextBox ID="TxtMin1" MaxLength="2" Text="0" runat="server" CssClass="content" Width="50" ></asp:TextBox><asp:DropDownList id="DdlAMPM1" runat="server" CssClass="content">
 <asp:ListItem>AM</asp:ListItem>
 <asp:ListItem>PM</asp:ListItem>
 </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NumericUpDownExtender1" runat="server" Step="1" TargetControlID="TxtMin1" Minimum="0" Maximum="59" Width="39" Tag="1" /> 
 
</td>
</tr>
<tr id="TR_Roomtype" runat="server">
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
 <td class="contentField">
 Treating Doctor (Dr.)<sup>*</sup></td>
 <td >
 <asp:TextBox ID="TxtDocName" runat="server" Width="98%" MaxLength="30"></asp:TextBox></td>
 <td class="contentField" >
 Doctor Registration No.</td>
 <td >
 <input id="txtregno" type="text" runat="server" style="width: 98%" maxlength="20" /></td>
 
 </tr>
 <tr >
  <td class="contentField" >
 Consultation fees</td>
 <td >
 <input id="txtdfee" type="text" runat="server" style="width: 98%" maxlength="10" />
 </td>
 <td class="contentField" >
 Doctor's Phone No.</td>
 <td >
 <input id="txtdphone" type="text" runat="server" style="width: 98%" maxlength="15" /></td>

 </tr>
 <tr class="contentBack" id="TR_Roomrent" runat="server">
 <td class="contentField" >
 Room Charges/Day<sup>*</sup>
 </td>
 <td >
 <input id="txtrrent" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
 <td class="contentField" >
 Duration of Stay (in Days)</td>
 <td >
 <input id="txtdurstay" type="text" runat="server" style="width: 98%" maxlength="20" /></td>
 </tr> 
 <tr>
 <td class="contentField" >
  Duty Doctor Charges</td>
 <td >
 <input id="Txtdutydoctor" type="text" runat="server" style="width:98%" maxlength="20" /></td>
 <td class="contentField" >
 Nursing Charges</td>
 <td >
 <asp:TextBox ID="TxtNursCharge" runat="server" MaxLength="10" Width="98%" ></asp:TextBox></td>
 </tr>
 <tr class="contentBack"  id="TR_SurgeonFee" runat="server">
 <td class="contentField" >
 Surgeon Fees</td>
 <td >
 <asp:TextBox ID="TxtSurgeonFees" runat="server" MaxLength="10" Width="98%" ></asp:TextBox></td>
  <td class="contentField" >
 Assistant Surgeon Charges</td>
 <td >
 <input id="TxtAsstSurgeon" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 
 </tr>  
 
 <tr id="TR_OTCharge" runat="server" class="contentBack">
 <td class="contentField" >
 OT Charges</td>
 <td >
 <input id="txtexpen" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
  <td class="contentField" >
Anesthesia Charges</td>
 <td >
 <input id="TxtAnesthesia" type="text" runat="server" style="width:98%" maxlength="10" /></td>

 </tr>
 <tr id="TR_Implant" runat="server">
 <td class="contentField" >
     Implant/Stent Name</td>
 <td >
 <asp:TextBox ID="TxtImplantName" runat="server" MaxLength="50" Width="98%" ></asp:TextBox></td>
 <td class="contentField" >
     Implant/Stent Charges
 </td>
 <td ><asp:TextBox ID="TxtImplantCharge" runat="server" MaxLength="10" Width="98%" ></asp:TextBox>
 </td>
 </tr>
 <tr id="TR_ICU" runat="server">
 <td class="contentField" >
 ICU Charges/Day</td>
 <td >
 <input id="TxtICUCharge" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
 <td class="contentField" >
 BedSide Procedure Charges</td>
 <td >
 <input id="TxtBedsidecharges" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 </tr>
 <tr >
 
 <td class="contentField" >
 Consumables Charges</td>
 <td >
 <input id="TxtConsumables" type="text" runat="server" style="width:98%" maxlength="10" />
 </td>
<td></td>
<td></td>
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
 <tr >
 
 <td class="contentField" >
 Diet Charges</td>
 <td >
 <asp:TextBox ID="TxtDiet" runat="server" MaxLength="10" Width="98%" ></asp:TextBox></td>
  <td class="contentField" >
 Other Charges</td>
 <td >
 <input id="txtothers" type="text" runat="server" style="width: 98%" maxlength="10" /></td>
 </tr>
 
<tr id="TR_Packagerate" runat="server">
<td class="contentField" >
Treatment/Procedure Package 1</td>
<td colspan="3" >
<asp:TextBox ID="TxtPackage" runat="server" style="width:66%" MaxLength="100"></asp:TextBox>
<asp:DropDownList ID="DdlPackageRate" runat="server" Width="100px" EnableViewState="true" /><asp:LinkButton ID="LinkButton4" runat="server" OnClientClick="showpre('TR_Package2'); return false;" Text="Add"></asp:LinkButton>
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtPackage" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="~/CGHS/PackagerateAuto.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate" />
<input type="hidden" runat="server" id="TxtHidRebind" />
 </td>
 </tr>
  <tr class="contentBack" id="TR_Package2">
 <td class="contentField" >
 Treatment/Procedure Package 2</td>
 <td colspan="3" >
 <asp:TextBox ID="TxtPackage1" runat="server" style="width:66%"></asp:TextBox>
 <asp:DropDownList ID="DdlPackageRat1" runat="server" Width="100px" EnableViewState="true" /> <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="showpre('TR_Package3'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender22" runat="server" TargetControlID="TxtPackage1" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender11" BehaviorID="PackageBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="~/CGHS/PackagerateAuto.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage1" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate1" />
<input type="hidden" runat="server" id="TxtHidRebind1" />
 </td>
 </tr>
 <tr id="TR_Package3">
 <td class="contentField" >
 Treatment/Procedure Package 3</td>
 <td colspan="3" >
 <asp:TextBox ID="TxtPackage2" runat="server" style="width:66%"></asp:TextBox>
 <asp:DropDownList ID="DdlPackageRat2" runat="server" Width="100px" EnableViewState="true" /> <asp:LinkButton ID="LinkButton2" runat="server" OnClientClick="showpre('TR_Package4'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender26" runat="server" TargetControlID="TxtPackage2" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender12" BehaviorID="PackageBehavior3" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="~/CGHS/PackagerateAuto.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage2" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate2" />
<input type="hidden" runat="server" id="TxtHidRebind2" />
 </td>
 </tr>
 <tr class="contentBack" id="TR_Package4">
 <td class="contentField" >
 Treatment/Procedure Package 4</td>
 <td colspan="3" >
 <asp:TextBox ID="TxtPackage3" runat="server" style="width:66%"></asp:TextBox>
 <asp:DropDownList ID="DdlPackageRat3" runat="server" Width="100px" EnableViewState="true" /> <asp:LinkButton ID="LinkButton3" runat="server" OnClientClick="showpre('TR_Package5'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="TxtPackage3" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender13" BehaviorID="PackageBehavior4" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="~/CGHS/PackagerateAuto.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage3" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate3" />
<input type="hidden" runat="server" id="TxtHidRebind3" />
 </td>
 </tr>
 <tr id="TR_Package5">
 <td class="contentField" >
 Treatment/Procedure Package 5</td>
 <td colspan="3" >
 <asp:TextBox ID="TxtPackage4" runat="server" style="width:66%"></asp:TextBox>
 <asp:DropDownList ID="DdlPackageRat4" runat="server" Width="100px" EnableViewState="true" />
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender28" runat="server" TargetControlID="TxtPackage4" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender14" BehaviorID="PackageBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="~/CGHS/PackagerateAuto.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage4" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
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
 <asp:TextBox ID="Txttcostwords" runat="server" Width="98%" EnableViewState="true" MaxLength="200"></asp:TextBox>
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 Case Sheet/Remarks</td>
 <td colspan="3">
 <textarea id="txtcasheet" style="width: 98%;" runat="server" rows="5" cols="4" ></textarea></td>
 </tr>
<tr class="gridheader1" id="TR_FileHeaderRow" runat="server">
 <td colspan="2" >
 Upload Bills/Discharge Summary/Reports/Policy/ID (Scanned PDF files)
 </td>
 <td colspan="2">
 Remarks
</td>
</tr>
<tr class="contentBack" id="TR_File1" runat="server">
<td colspan="2" >
 <asp:FileUpload ID="File1" runat="server" />
</td>
<td colspan="2">
 <asp:TextBox ID="txtremark1" runat="server" MaxLength="150" Width="98%"></asp:TextBox>
</td>
</tr>
<tr id="TR_File2" runat="server">
<td colspan="2">
<asp:FileUpload ID="File2" runat="server" />
</td>
<td colspan="2">
<asp:TextBox ID="txtremark2" runat="server" MaxLength="150" Width="98%"></asp:TextBox>
</td>
</tr>
<tr class="contentBack" id="TR_File3" runat="server">
<td colspan="2">
<asp:FileUpload ID="File3" runat="server" />
</td>
<td colspan="2">
<asp:TextBox ID="txtremark3" runat="server" MaxLength="150" Width="98%"></asp:TextBox>
</td>
</tr>
<tr id="TR_File4" runat="server">
<td colspan="2">
<asp:FileUpload ID="File4" runat="server" />
</td>
<td colspan="2">
<asp:TextBox ID="txtremark4" runat="server" MaxLength="150" Width="98%"></asp:TextBox>
</td>
</tr>
<tr class="contentBack" id="TR_File5" runat="server">
<td colspan="2">
<asp:FileUpload ID="File5" runat="server" />
</td>
<td colspan="2">
<asp:TextBox ID="txtremark5" runat="server" MaxLength="150" Width="98%"></asp:TextBox>
</td>
</tr>
<tr id="TR_AddNewFile" runat="server" visible="false">
 <td colspan="4">
 <asp:GridView ID="GVUploadedFiles" runat="server" AutoGenerateColumns="False" CssClass="content" 
 Width="100%" OnSelectedIndexChanged="GridViewFiles_SelectedIndexChanged">
 <AlternatingRowStyle BackColor="GhostWhite" HorizontalAlign="Left" />
 <Columns>
 <asp:BoundField DataField="FILENAME" HeaderText="Uploaded Reports/Files" />
 <asp:BoundField DataField="REMARKS" HeaderText="Remarks" />
 <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>

 <br />
&nbsp;
 <asp:FileUpload ID="File0" runat="server" />
 &nbsp;
 <asp:TextBox ID="txtremark0" runat="server" MaxLength="150" Width="60%"></asp:TextBox>
<ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server" TargetControlID="txtremark0" WatermarkText="Enter File Related Remarks" WatermarkCssClass="watermarked" />
<br />
 &nbsp; <asp:Button ID="BtnUpload" runat="server" Text="Upload New File" CssClass="formbutton" Width="120px" OnClientClick="return BtnUploadValidate();" OnClick="BtnUpload_Click"/>
  

 </td>
 </tr>
 
 <tr class="gridheader1">
 <td colspan="4" >
 Enclosed Documents
 </td> 
</tr>
<tr>
 <td colspan="4" class="contentField">
     <asp:CheckBoxList ID="ChkBoxCheckList" runat="server"  RepeatDirection="Horizontal">
     <asp:ListItem Text="Bills" Selected="True"/> 
     <asp:ListItem Text="Discharge Summary"/>
     <asp:ListItem Text="Investigation Reports"/>     
     <asp:ListItem Text="Policy/ID"/>
     <asp:ListItem Text="Implants Bill"/>
     <asp:ListItem Text="Pharmacy Bills"/>
     <asp:ListItem Text="FIR/MLC"/>
     </asp:CheckBoxList>
 </td> 
</tr>
 
 <tr id="TR_BtnSubmit" runat="server">
 <td colspan="4" align="center"> 
  <asp:Label ID="LblCancelRem" runat="server" CssClass="bluecontentbold"></asp:Label> 
 <div id="DivTPARes" runat="server" style="width:100%" visible="false">
 <table style="width:100%; text-align:left"  class="content">
 <tr>
 <td class="gridheader" colspan="4" >
 Payer Approved Details</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">Claims No.</td>
 <td >
 <asp:Label ID="lblClaimNum" runat="server" ></asp:Label></td>
 <td >
 </td>
 <td >
 </td>
 </tr>
 <tr id="TR_Special_Process" runat="server" visible="false">
 <td class="contentField">
 Special Claim Type<sup>*</sup>
 </td>
 <td colspan="3">
<asp:GridView ID="GridSpecialClaim" runat="server" AutoGenerateColumns="False" CssClass="content" 
 Width="100%">
 <AlternatingRowStyle BackColor="GhostWhite" HorizontalAlign="Left" />
 <Columns>
 <asp:BoundField DataField="FILENAME" HeaderText="Special Claim Type" />
 <asp:BoundField DataField="REMARKS" HeaderText="CAP" /> 
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 </td>
 </tr>
 <tr>
 <td class="contentField" style="width:25%;">
 Approved Amount</td>
 <td class="bluecontentbold" style="width:25%;" >
 <asp:Label ID="lblClaimappamt" runat="server" ></asp:Label></td>
 <td class="contentField" style="width:25%;">Amount In Words</td>
 <td class="bluecontentbold" style="width:25%;">
 <asp:Label ID="lblClaimamtinwords" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Room Rent CAP</td>
 <td >
 <asp:Label ID="lblClaimroomrent" runat="server" ></asp:Label></td>
 <td class="contentField">Doctor's Fee CAP</td>
 <td >
 <asp:Label ID="lbldoctorsfee" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Other CAPs</td>
 <td colspan="3">
 <asp:Label ID="lblclaimothers" runat="server" ></asp:Label></td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Claim Status</td>
 <td class="bluecontentbold" >
 <asp:Label ID="lblClaimStatus" runat="server" ></asp:Label></td>
 <td class="contentField" >Approved By</td>
 <td >
 <asp:Label ID="lblClaimapprovedBy" runat="server" ></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField" >
 Payer Remarks</td>
 <td colspan="3" style="height: 60px" >
 <asp:Label ID="lblClaimremarks" runat="server" ></asp:Label></td>
 </tr>
 </table>
 </div>
 <br />
 <asp:Button ID="BtnSubmit" runat="server" Text="Submit !!" CssClass="formbutton" Width="120px" OnClick="BtnSubmit_Click" />
 &nbsp; &nbsp; &nbsp; &nbsp; 
 <input id="Reset1" type="reset" value="Reset" style="width:120px" class="formbutton" />
 <br />
 <br />
 </td>
 </tr>
</table>
 </form>
 </center>
</body>
</html>
