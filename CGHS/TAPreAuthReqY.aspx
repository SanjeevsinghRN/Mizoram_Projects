<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TAPreAuthReqY.aspx.cs" Inherits="CGHS_TAPreAuthReqY"  ValidateRequest="false" EnableEventValidation="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
 <title> MSHCS : RTA PreAuth Request</title>
 <link rel="stylesheet" href="../Style.css" type="text/css" />
 <link type="text/css" href="../Progress.css" rel="stylesheet" />
 <script type="text/javascript" language="JavaScript" src="../CalendarPopup.js"></script>
 <script type="text/javascript" language="javascript" src="../DateValidation1.js"></script>
 <script type="text/javascript" language="javascript" src="../ClaimTPA.js"></script>
  <script type="text/javascript" language="javascript" src="../LoginValidate.js"></script>
 
 <script type="text/javascript" language="javascript">

     function onUpdating() {
         var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
     pnlPopup.style.display = '';
     var x = 400;
     var y = document.body.scrollHeight - 100;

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
     var cal2x = new CalendarPopup("testdiv2");
     cal2x.showNavigationDropdowns();
     var cal3x = new CalendarPopup("testdiv3");
     cal3x.showNavigationDropdowns();
 </script>
 
 <script language="javascript" type="text/javascript">
     function showEnrolmentPopup() {
         $find('MPsave_AadhaarSeeding').hide();
         var etype = document.getElementById('<%=hidEnrolmentType.ClientID %>').value;
         if (etype == "0" || etype == "6") {
             $find('MPsave').show();
             return false;
         }
         return true;
     }

     function Confirmation(btn_name) {
         var retvalue = true;
         var etype = document.getElementById('<%=hidEnrolmentType.ClientID %>').value;
    var aaSeeding = document.getElementById('<%=hidAadhaarSeeding.ClientID %>').value;


    if (btn_name == "confirm") {
        retvalue = FinalValidation();
        if (retvalue == false) {
            return false;
        }
    }


    //if (btn_name == "confirm" && (aaSeeding == "N")) {
    //    $find('MPsave_AadhaarSeeding').show();
    //    return false;
    //}

    if (btn_name == "confirm" && (etype == "0" || etype == "6")) {
        $find('MPsave').show();
        return false;
    }

    return true;
}
//function FinalValidate(btntype)
//{
//    $find('MPsave').hide(); 
//}

function date1() {
    if (document.getElementById('<%=txtToDate.ClientID%>').value) {
        var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
    var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;

    if (compareDate(date1, date2) == false) {
        document.getElementById('<%=txtToDate.ClientID%>').value = "";
     return false;
 }
 else {
     return true;
 }

}
}

function ValidateMinute() {
    var Min = document.getElementById("<%=TxtMin.ClientID%>").value;
    if (parseInt(Min) > 59) {
        document.getElementById("<%=TxtMin.ClientID%>").value = "59";
 }
    if (parseInt(Min) < 0) {
        document.getElementById("<%=TxtMin.ClientID%>").value = "0";
 }
}
function ValidateDate() {
    var lmpdt = document.getElementById('<%=txtlmp.ClientID %>');
    if (lmpdt) {
        if (lmpdt.value.length > 0) {
            if (isDate1(lmpdt.value) == false) {
                lmpdt.focus();
                return false;
            }
        }
    }


    var edddt = document.getElementById('<%=txtedd.ClientID %>');
    if (edddt) {
        if (edddt.value.length > 0) {
            if (isDate1(edddt.value) == false) {
                edddt.focus();
                return false;
            }
        }
    }

    var injdt = document.getElementById('<%=txtinjurydate.ClientID %>');
    if (injdt) {
        if (injdt.value.length > 0) {
            if (isDate1(injdt.value) == false) {
                injdt.focus();
                return false;
            }
        }
    }

    var dt = document.getElementById('<%=txtFromDate.ClientID %>');
    var dt1 = document.getElementById('<%=txtToDate.ClientID %>');
    if (dt.value.length > 0) {
        if (isDate1(dt.value) == false) {
            dt.focus();
            return false;
        }
        if (isDate1(dt1.value) == false) {
            dt1.focus();
            return false;
        }
        return date1();
    }

    return true
}

</script> 
 
 <script type="text/javascript" language="javascript">
     function SetMasterContextKey() {
         a = document.getElementById('<%=DdlProvider.ClientID %>').value;
     if ($find('ACBCorporate')) {
         $find('ACBCorporate').set_contextKey(a);
     }
     if ($find('ACBVillage')) {
         $find('ACBVillage').set_contextKey(a);
     }
     if ($find('ACBVillage1')) {
         $find('ACBVillage1').set_contextKey(a);
     }
     if ($find('ACBTaluk')) {
         $find('ACBTaluk').set_contextKey(a);
     }
     if ($find('ACBTaluk1')) {
         $find('ACBTaluk1').set_contextKey(a);
     }
     if ($find('ACBDistrict')) {
         $find('ACBDistrict').set_contextKey(a);
     } if ($find('ACBDistrict1')) {
         $find('ACBDistrict1').set_contextKey(a);
     }

 }

 var isvalid = false;
 function SetContextKey(flag) {
     a = document.getElementById('<%=DdlProvider.ClientID %>').value;
     a = 'H|' + a + '|RTA';
     if ($find('PackageBehavior1')) {
         $find('PackageBehavior1').set_contextKey(a);
     }
     if ($find('PackageBehavior2')) {
         $find('PackageBehavior2').set_contextKey(a);
     }
     if ($find('PackageBehavior3')) {
         $find('PackageBehavior3').set_contextKey(a);
     }
     if ($find('PackageBehavior4')) {
         $find('PackageBehavior4').set_contextKey(a);
     }
     if ($find('PackageBehavior5')) {
         $find('PackageBehavior5').set_contextKey(a);
     }
     if ($find('PackageBehavior6')) {
         $find('PackageBehavior6').set_contextKey(a);
     }
     if ($find('PackageBehavior7')) {
         $find('PackageBehavior7').set_contextKey(a);
     }
     if ($find('PackageBehavior8')) {
         $find('PackageBehavior8').set_contextKey(a);
     }
     if ($find('PackageBehavior9')) {
         $find('PackageBehavior9').set_contextKey(a);
     }
     if ($find('PackageBehavior10')) {
         $find('PackageBehavior10').set_contextKey(a);
     }
     if ($find('PackageBehavior11')) {
         $find('PackageBehavior11').set_contextKey(a);
     }
     if ($find('PackageBehavior12')) {
         $find('PackageBehavior12').set_contextKey(a);
     }
     if ($find('PackageBehavior13')) {
         $find('PackageBehavior13').set_contextKey(a);
     }
     if ($find('PackageBehavior14')) {
         $find('PackageBehavior14').set_contextKey(a);
     }
     if ($find('PackageBehavior15')) {
         $find('PackageBehavior15').set_contextKey(a);
     }
     if ($find('PackageBehavior16')) {
         $find('PackageBehavior16').set_contextKey(a);
     }
     if ($find('PackageBehavior17')) {
         $find('PackageBehavior17').set_contextKey(a);
     }
     if ($find('PackageBehavior18')) {
         $find('PackageBehavior18').set_contextKey(a);
     }
     if ($find('PackageBehavior19')) {
         $find('PackageBehavior19').set_contextKey(a);
     }
     if ($find('PackageBehavior20')) {
         $find('PackageBehavior20').set_contextKey(a);
     }
     if (flag == 'onchange') {
         document.getElementById('<%=TxtPackage.ClientID %>').value = "";
     document.getElementById('<%=DdlPackageRate.ClientID %>').value = "";
     document.getElementById('<%=DdlPackageRate.ClientID %>').disabled = true;
     document.getElementById('<%=txtPackage_Count.ClientID %>').disabled = true;
 }
    ShowHideMaternity();
}

function ValidatePackageAval(control, hidcontrol, eventRef) {
    if (document.getElementById('<%=DdlProvider.ClientID %>').value == "Select Provider") {
        alert("Please Select Provider");
        control.value = "";
        document.getElementById('<%=DdlProvider.ClientID %>').focus();
 return false;
}
else {
    var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
    if (keyCode != 13) {
        hidcontrol.value = "";
        isvalid = false;
    }
}
}

function PackageSelected(source, eventArgs) {
    //debugger
    var noofstayCount = 0;
    console.log(source);
    console.log(eventArgs);
    var rates = eventArgs.get_value();
    var pkg = rates.split("-");
    rates = pkg[0];
    var txtid = source.get_element().id;

    var noofStay = pkg[2];
    noofstayCount = pkg[3];
    
    var TxtControl = new Array("TxtPackage", "TxtPackage1", "TxtPackage2", "TxtPackage3", "TxtPackage4", "TxtPackage5", "TxtPackage6", "TxtPackage7", "TxtPackage8", "TxtPackage9", "TxtPackage10", "TxtPackage11", "TxtPackage12", "TxtPackage13", "TxtPackage14", "TxtPackage15", "TxtPackage16", "TxtPackage17", "TxtPackage18", "TxtPackage19")
    var HidControl = new Array("<%=TxtHidRebind.ClientID %>", "<%=TxtHidRebind1.ClientID %>", "<%=TxtHidRebind2.ClientID %>", "<%=TxtHidRebind3.ClientID %>", "<%=TxtHidRebind4.ClientID %>", "<%=TxtHidRebind5.ClientID %>", "<%=TxtHidRebind6.ClientID %>", "<%=TxtHidRebind7.ClientID %>", "<%=TxtHidRebind8.ClientID %>", "<%=TxtHidRebind9.ClientID %>", "<%=TxtHidRebind10.ClientID %>", "<%=TxtHidRebind11.ClientID %>", "<%=TxtHidRebind12.ClientID %>", "<%=TxtHidRebind13.ClientID %>", "<%=TxtHidRebind14.ClientID %>", "<%=TxtHidRebind15.ClientID %>", "<%=TxtHidRebind16.ClientID %>", "<%=TxtHidRebind17.ClientID %>", "<%=TxtHidRebind18.ClientID %>", "<%=TxtHidRebind19.ClientID %>")
    var DdlControl = new Array("<%=DdlPackageRate.ClientID %>", "<%=DdlPackageRat1.ClientID %>", "<%=DdlPackageRat2.ClientID %>", "<%=DdlPackageRat3.ClientID %>", "<%=DdlPackageRat4.ClientID %>", "<%=DdlPackageRat5.ClientID %>", "<%=DdlPackageRat6.ClientID %>", "<%=DdlPackageRat7.ClientID %>", "<%=DdlPackageRat8.ClientID %>", "<%=DdlPackageRat9.ClientID %>", "<%=DdlPackageRat10.ClientID %>", "<%=DdlPackageRat11.ClientID %>", "<%=DdlPackageRat12.ClientID %>", "<%=DdlPackageRat13.ClientID %>", "<%=DdlPackageRat14.ClientID %>", "<%=DdlPackageRat15.ClientID %>", "<%=DdlPackageRat16.ClientID %>", "<%=DdlPackageRat17.ClientID %>", "<%=DdlPackageRat18.ClientID %>", "<%=DdlPackageRat19.ClientID %>")
    var pack = new Array("<%=hidpack1.ClientID %>", "<%=hidpack2.ClientID %>", "<%=hidpack3.ClientID %>", "<%=hidpack4.ClientID %>", "<%=hidpack5.ClientID %>", "<%=hidpack6.ClientID %>", "<%=hidpack7.ClientID %>", "<%=hidpack8.ClientID %>", "<%=hidpack9.ClientID %>", "<%=hidpack10.ClientID %>", "<%=hidpack11.ClientID %>", "<%=hidpack12.ClientID %>", "<%=hidpack13.ClientID %>", "<%=hidpack14.ClientID %>", "<%=hidpack15.ClientID %>", "<%=hidpack16.ClientID %>", "<%=hidpack17.ClientID %>", "<%=hidpack18.ClientID %>", "<%=hidpack19.ClientID %>", "<%=hidpack20.ClientID %>")

    //var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay.ClientID %>", "<%=hidPackage1_NoofStay.ClientID %>", "<%=hidPackage2_NoofStay.ClientID %>", "<%=hidPackage3_NoofStay.ClientID %>", "<%=hidPackage4_NoofStay.ClientID %>,"<%=hidPackage5_NoofStay.ClientID %>","<%=hidPackage6_NoofStay.ClientID %>","<%=hidPackage7_NoofStay.ClientID %>","<%=hidPackage8_NoofStay.ClientID %>","<%=hidPackage9_NoofStay.ClientID %>","<%=hidPackage10_NoofStay.ClientID %>","<%=hidPackage11_NoofStay.ClientID %>","<%=hidPackage12_NoofStay.ClientID %>","<%=hidPackage13_NoofStay.ClientID %>","<%=hidPackage14_NoofStay.ClientID %>","<%=hidPackage15_NoofStay.ClientID %>","<%=hidPackage16_NoofStay.ClientID %>","<%=hidPackage17_NoofStay.ClientID %>","<%=hidPackage18_NoofStay.ClientID %>","<%=hidPackage19_NoofStay.ClientID %>")
    var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay.ClientID %>", "<%=hidPackage1_NoofStay.ClientID %>", "<%=hidPackage2_NoofStay.ClientID %>", "<%=hidPackage3_NoofStay.ClientID %>", "<%=hidPackage4_NoofStay.ClientID %>","<%=hidPackage5_NoofStay.ClientID %>", "<%=hidPackage6_NoofStay.ClientID %>", "<%=hidPackage7_NoofStay.ClientID %>", "<%=hidPackage8_NoofStay.ClientID %>", "<%=hidPackage9_NoofStay.ClientID %>", "<%=hidPackage10_NoofStay.ClientID %>", "<%=hidPackage11_NoofStay.ClientID %>", "<%=hidPackage12_NoofStay.ClientID %>", "<%=hidPackage13_NoofStay.ClientID %>", "<%=hidPackage14_NoofStay.ClientID %>", "<%=hidPackage15_NoofStay.ClientID %>", "<%=hidPackage16_NoofStay.ClientID %>", "<%=hidPackage17_NoofStay.ClientID %>", "<%=hidPackage18_NoofStay.ClientID %>", "<%=hidPackage19_NoofStay.ClientID %>")
    var PkgCntControl = new Array("<%=txtPackage_Count.ClientID %>", "<%=txtPackage1_Count.ClientID %>", "<%=txtPackage2_Count.ClientID %>", "<%=txtPackage3_Count.ClientID %>", "<%=txtPackage4_Count.ClientID %>", "<%=txtPackage5_Count.ClientID %>", "<%=txtPackage6_Count.ClientID %>", "<%=txtPackage7_Count.ClientID %>", "<%=txtPackage8_Count.ClientID %>", "<%=txtPackage9_Count.ClientID %>", "<%=txtPackage10_Count.ClientID %>", "<%=txtPackage11_Count.ClientID %>", "<%=txtPackage12_Count.ClientID %>", "<%=txtPackage13_Count.ClientID %>", "<%=txtPackage14_Count.ClientID %>", "<%=txtPackage15_Count.ClientID %>", "<%=txtPackage16_Count.ClientID %>", "<%=txtPackage17_Count.ClientID %>", "<%=txtPackage18_Count.ClientID %>", "<%=txtPackage19_Count.ClientID %>")
    var PkgSubTotControl = new Array("<%=lblPackage_SubTotal.ClientID %>", "<%=lblPackage1_SubTotal.ClientID %>", "<%=lblPackage2_SubTotal.ClientID %>", "<%=lblPackage3_SubTotal.ClientID %>", "<%=lblPackage4_SubTotal.ClientID %>", "<%=lblPackage5_SubTotal.ClientID %>", "<%=lblPackage6_SubTotal.ClientID %>", "<%=lblPackage7_SubTotal.ClientID %>", "<%=lblPackage8_SubTotal.ClientID %>", "<%=lblPackage9_SubTotal.ClientID %>", "<%=lblPackage10_SubTotal.ClientID %>", "<%=lblPackage11_SubTotal.ClientID %>", "<%=lblPackage12_SubTotal.ClientID %>" ,"<%=lblPackage13_SubTotal.ClientID %>", "<%=lblPackage14_SubTotal.ClientID %>", "<%=lblPackage15_SubTotal.ClientID %>", "<%=lblPackage16_SubTotal.ClientID %>", "<%=lblPackage17_SubTotal.ClientID %>", "<%=lblPackage18_SubTotal.ClientID %>", "<%=lblPackage19_SubTotal.ClientID %>")
    var pkgNoofStayCountControl = new Array("<%=hidPackage_NoofStay_Count.ClientID %>", "<%=hidPackage1_NoofStay_Count.ClientID %>", "<%=hidPackage2_NoofStay_Count.ClientID %>", "<%=hidPackage3_NoofStay_Count.ClientID %>", "<%=hidPackage4_NoofStay_Count.ClientID %>", "<%=hidPackage5_NoofStay_Count.ClientID %>", "<%=hidPackage6_NoofStay_Count.ClientID %>", "<%=hidPackage7_NoofStay_Count.ClientID %>", "<%=hidPackage8_NoofStay_Count.ClientID %>", "<%=hidPackage9_NoofStay_Count.ClientID %>", "<%=hidPackage10_NoofStay_Count.ClientID %>", "<%=hidPackage11_NoofStay_Count.ClientID %>", "<%=hidPackage12_NoofStay_Count.ClientID %>", "<%=hidPackage13_NoofStay_Count.ClientID %>", "<%=hidPackage14_NoofStay_Count.ClientID %>", "<%=hidPackage15_NoofStay_Count.ClientID %>", "<%=hidPackage16_NoofStay_Count.ClientID %>", "<%=hidPackage17_NoofStay_Count.ClientID %>", "<%=hidPackage18_NoofStay_Count.ClientID %>", "<%=hidPackage19_NoofStay_Count.ClientID %>")
    var txtHidstayhid = new Array("<%=txtHidstay.ClientID %>", "<%=txtHidstay1.ClientID %>", "<%=txtHidstay2.ClientID %>", "<%=txtHidstay3.ClientID %>", "<%=txtHidstay4.ClientID %>", "<%=txtHidstay5.ClientID %>", "<%=txtHidstay6.ClientID %>", "<%=txtHidstay7.ClientID %>", "<%=txtHidstay8.ClientID %>", "<%=txtHidstay9.ClientID %>", "<%=txtHidstay10.ClientID %>", "<%=txtHidstay11.ClientID %>", "<%=txtHidstay12.ClientID %>", "<%=txtHidstay13.ClientID %>", "<%=txtHidstay14.ClientID %>", "<%=txtHidstay15.ClientID %>", "<%=txtHidstay16.ClientID %>", "<%=txtHidstay17.ClientID %>", "<%=txtHidstay18.ClientID %>", "<%=txtHidstay19.ClientID %>")
         document.getElementById("TR_UploadAppFile").style.display = 'none';
         document.getElementById("hidUploadAppFile").value = '0';

         for (var i = 0; i < TxtControl.length; i++) {
             if (txtid == TxtControl[i]) {
                 if (pkg[1] == 'True') {
                     document.getElementById(pack[i]).value = '1';
                 }
                 else {
                     document.getElementById(pack[i]).value = '0';
                 }

                 //document.getElementById(PkgCntControl[i]).value = "0";                
                 document.getElementById(pkgNoofStayControl[i]).value = noofStay;
                 document.getElementById(pkgNoofStayCountControl[i]).value = noofstayCount;
                 document.getElementById(txtHidstayhid[i]).value = "";
                 if (noofStay.toLowerCase() == "ta") {
                     //document.getElementById(PkgCntControl[i]).removeAttribute('disabled');
                     document.getElementById(PkgCntControl[i]).disabled = false;
                 }
                 else {
                     //document.getElementById(PkgCntControl[i]).setAttribute('disabled', true);
                     document.getElementById(PkgCntControl[i]).disabled = true;
                 }

             }
             if (document.getElementById(pack[i]).value == '1') {

                 document.getElementById("TR_UploadAppFile").style.display = 'Inline';
                 document.getElementById("TR_UploadAppFile").style.display = 'table-row';
                 document.getElementById("FileCommte").style.display = 'table-row';
                 document.getElementById("FileCommte").style.display = 'Inline';
                 document.getElementById("hidUploadAppFile").value = '1';
                 document.getElementById("hidUploadAppFileVAL").value = '1';
             }
         }

         for (var i = 0; i < TxtControl.length; i++) {
             if (txtid == TxtControl[i]) {
                 var select = document.getElementById(PkgCntControl[i]);
                 var length = select.options.length;
                 for (var k = length - 1; k >= 0; k--) {
                     select.options[k] = null;
                 }
                 var counts = noofstayCount.split("|");
                 var countEl = document.getElementById(PkgCntControl[i]);
                 var theOption = new Option;
                 theOption.text = "Select";
                 theOption.value = "Select";
                 countEl.options[0] = theOption;

                 for (var j = 0; j < counts.length; j++) {
                     theOption = new Option;
                     theOption.text = counts[j];
                     theOption.value = counts[j];
                     countEl.options[j + 1] = theOption;

                 }

             }
         }


         for (var i = 0; i < TxtControl.length; i++) {
             if (txtid == TxtControl[i]) {
                 document.getElementById(HidControl[i]).value = rates;
                 if (rates.length > 2) {
                     isvalid = true;
                     document.getElementById(DdlControl[i]).disabled = false;
                     var pkgRate = rates.split("|");

                     var ddl = document.getElementById(DdlControl[i]);
                     var theOption = new Option;
                     theOption.text = "Select";
                     theOption.value = "Select";
                     ddl.options[0] = theOption;
                     for (var j = 0; j < pkgRate.length; j++) {
                         if (pkgRate[j].length > 0) {
                             theOption = new Option;
                             theOption.text = pkgRate[j];
                             theOption.value = pkgRate[j];
                             ddl.options[j + 1] = theOption;
                         }
                     }
                 }
                 else {
                     //document.getElementById(txtid).value = "";
                 }
             }
         }

     }

     function ValidatePackagename(control, ddlcontrol, ddlpkgCntCtrl) {
         if (control.value.length > 0) {             
             if (!isvalid) {
                 alert('Please Enter Valid Packagename');
                 control.value = "";
                 var theOption1 = new Option;
                 theOption1.text = "Select";
                 theOption1.value = "Select";
                 ddlcontrol.options[0] = theOption1;
                 ddlcontrol.options[1] = theOption1;

                 ddlpkgCntCtrl.value = "0";

                 isvalid = true;
                 CalculateTrCost();
                 return false;
             }
         }
         else {
             ddlcontrol.value = "Select";
             ddlcontrol.disabled = true;

             ddlpkgCntCtrl.value = "0";
             ddlpkgCntCtrl.disabled = true;

             if (!isvalid) {
                 isvalid = true;
                 CalculateTrCost();
             }
         }

     }
     function GetSelRate(ddlcontrol, hidcontrol) {
         hidcontrol.value = ddlcontrol.value; 
         CalculateTrCost();
     }
     function GetStaycount(ddlcontrol, hidcontrol) {
         hidcontrol.value = ddlcontrol.value;
         CalculateTrCost();
     }

     function CalculateTrCost() {
        

         var PkgCntControl = new Array("<%=txtPackage_Count.ClientID %>", "<%=txtPackage1_Count.ClientID %>", "<%=txtPackage2_Count.ClientID %>", "<%=txtPackage3_Count.ClientID %>", "<%=txtPackage4_Count.ClientID %>", "<%=txtPackage5_Count.ClientID %>", "<%=txtPackage6_Count.ClientID %>", "<%=txtPackage7_Count.ClientID %>", "<%=txtPackage8_Count.ClientID %>", "<%=txtPackage9_Count.ClientID %>", "<%=txtPackage10_Count.ClientID %>", "<%=txtPackage11_Count.ClientID %>", "<%=txtPackage12_Count.ClientID %>", "<%=txtPackage13_Count.ClientID %>", "<%=txtPackage14_Count.ClientID %>", "<%=txtPackage15_Count.ClientID %>", "<%=txtPackage16_Count.ClientID %>", "<%=txtPackage17_Count.ClientID %>", "<%=txtPackage18_Count.ClientID %>", "<%=txtPackage19_Count.ClientID %>");
         var PkgSubTotControl = new Array("<%=lblPackage_SubTotal.ClientID %>", "<%=lblPackage1_SubTotal.ClientID %>", "<%=lblPackage2_SubTotal.ClientID %>", "<%=lblPackage3_SubTotal.ClientID %>", "<%=lblPackage4_SubTotal.ClientID %>", "<%=lblPackage5_SubTotal.ClientID %>", "<%=lblPackage6_SubTotal.ClientID %>", "<%=lblPackage7_SubTotal.ClientID %>", "<%=lblPackage8_SubTotal.ClientID %>", "<%=lblPackage9_SubTotal.ClientID %>", "<%=lblPackage10_SubTotal.ClientID %>", "<%=lblPackage11_SubTotal.ClientID %>", "<%=lblPackage12_SubTotal.ClientID %>", "<%=lblPackage13_SubTotal.ClientID %>", "<%=lblPackage14_SubTotal.ClientID %>", "<%=lblPackage15_SubTotal.ClientID %>", "<%=lblPackage16_SubTotal.ClientID %>", "<%=lblPackage17_SubTotal.ClientID %>", "<%=lblPackage18_SubTotal.ClientID %>", "<%=lblPackage19_SubTotal.ClientID %>");
         var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay.ClientID %>", "<%=hidPackage1_NoofStay.ClientID %>", "<%=hidPackage2_NoofStay.ClientID %>", "<%=hidPackage3_NoofStay.ClientID %>", "<%=hidPackage4_NoofStay.ClientID %>", "<%=hidPackage5_NoofStay.ClientID %>", "<%=hidPackage6_NoofStay.ClientID %>", "<%=hidPackage7_NoofStay.ClientID %>", "<%=hidPackage8_NoofStay.ClientID %>", "<%=hidPackage9_NoofStay.ClientID %>", "<%=hidPackage10_NoofStay.ClientID %>", "<%=hidPackage11_NoofStay.ClientID %>", "<%=hidPackage12_NoofStay.ClientID %>", "<%=hidPackage13_NoofStay.ClientID %>", "<%=hidPackage14_NoofStay.ClientID %>", "<%=hidPackage15_NoofStay.ClientID %>", "<%=hidPackage16_NoofStay.ClientID %>", "<%=hidPackage17_NoofStay.ClientID %>", "<%=hidPackage18_NoofStay.ClientID %>", "<%=hidPackage19_NoofStay.ClientID %>")

         var DdlControl = new Array("<%=DdlPackageRate.ClientID %>", "<%=DdlPackageRat1.ClientID %>", "<%=DdlPackageRat2.ClientID %>", "<%=DdlPackageRat3.ClientID %>", "<%=DdlPackageRat4.ClientID %>", "<%=DdlPackageRat5.ClientID %>", "<%=DdlPackageRat6.ClientID %>", "<%=DdlPackageRat7.ClientID %>", "<%=DdlPackageRat8.ClientID %>", "<%=DdlPackageRat9.ClientID %>", "<%=DdlPackageRat10.ClientID %>", "<%=DdlPackageRat11.ClientID %>", "<%=DdlPackageRat12.ClientID %>", "<%=DdlPackageRat13.ClientID %>", "<%=DdlPackageRat14.ClientID %>", "<%=DdlPackageRat15.ClientID %>", "<%=DdlPackageRat16.ClientID %>", "<%=DdlPackageRat17.ClientID %>", "<%=DdlPackageRat18.ClientID %>", "<%=DdlPackageRat19.ClientID %>");

         var trcost = 0;
    for (var i = 0; i < DdlControl.length; i++) {
        if (document.getElementById(DdlControl[i])) {
            var pkgrate = document.getElementById(DdlControl[i]).value;
            var pkgcnt = document.getElementById(PkgCntControl[i]).value;
            var pkgNoofStay = document.getElementById(pkgNoofStayControl[i]).value;

            //if ((pkgrate.length > 1) && (pkgrate != "Select")) {
            //    trcost += parseFloat(pkgrate);
            //}
            document.getElementById(PkgSubTotControl[i]).value = "";
            if ((pkgrate.length > 1) && (pkgrate != "Select")) {
                var subTotal = 0;
                if (pkgNoofStay.toLowerCase() == "ta") {
                    if (pkgcnt.length > 0 && pkgcnt != "0") {
                        subTotal = parseFloat(pkgrate) * parseFloat(pkgcnt);
                    }
                }
                else {
                    subTotal = parseFloat(pkgrate);
                }

                document.getElementById(PkgSubTotControl[i]).value = subTotal               
                trcost += parseFloat(subTotal);
                //alert(DdlControl[i]);
            }
        }
    }
    trcost = Math.round(trcost);
    
    //document.getElementById("txttcost").value=trcost; 
    //Added by Nithya on 27/10/2014 - procedure capping 
    var tAppCost = document.getElementById("txtTotalAppAmt").value;
    document.getElementById("txttcost").value = trcost - tAppCost;
    document.getElementById("hidtcost").value = document.getElementById("txttcost").value;
    //END
    //alert(trcost);
    var costwords = convert1(document.getElementById("txttcost").value) + " Rupees Only";
    document.getElementById('<%=Txttcostwords.ClientID%>').value = costwords;
 document.getElementById('<%=HidCostWords.ClientID%>').value = costwords;

}

function ICDSelected(source, eventArgs) {
    var txtid = source.get_element().id;
    var icdcode = eventArgs.get_value();
    if (icdcode.length > 3) {
        document.getElementById(txtid).value = icdcode;
    }
    else {
        document.getElementById(txtid).value = icdcode;
    }
}

function CorporateAutoSelected(source, eventArgs) {
    var txtid = source.get_element().id;
    var corporatename = eventArgs.get_value();
    if (corporatename.length > 3) {
        document.getElementById(txtid).value = corporatename;
    }
    else {
        document.getElementById(txtid).value = corporatename;
    }
}

function VillageAutoSelected(source, eventArgs) {
    var txtid = source.get_element().id;
    var villagename = eventArgs.get_value();
    if (villagename.length > 3) {
        document.getElementById(txtid).value = villagename;
    }
    else {
        document.getElementById(txtid).value = villagename;
    }
}

function TalukAutoSelected(source, eventArgs) {
    var txtid = source.get_element().id;
    var talukname = eventArgs.get_value();
    if (talukname.length > 3) {
        document.getElementById(txtid).value = talukname;
    }
    else {
        document.getElementById(txtid).value = talukname;
    }
}

function DistrictAutoSelected(source, eventArgs) {
    var txtid = source.get_element().id;
    var districtname = eventArgs.get_value();
    if (districtname.length > 3) {
        document.getElementById(txtid).value = districtname;
    }
    else {
        document.getElementById(txtid).value = districtname;
    }
}

 </script>
 
 <script type="text/javascript" language="javascript">
     function hidecell() {
         var pkgArray = new Array("<%=TxtPackage1.ClientID %>", "<%=TxtPackage2.ClientID %>", "<%=TxtPackage3.ClientID %>", "<%=TxtPackage4.ClientID %>", "<%=TxtPackage5.ClientID %>", "<%=TxtPackage6.ClientID %>", "<%=TxtPackage7.ClientID %>", "<%=TxtPackage8.ClientID %>", "<%=TxtPackage9.ClientID %>", "<%=TxtPackage10.ClientID %>", "<%=TxtPackage11.ClientID %>", "<%=TxtPackage12.ClientID %>", "<%=TxtPackage13.ClientID %>", "<%=TxtPackage14.ClientID %>", "<%=TxtPackage15.ClientID %>", "<%=TxtPackage16.ClientID %>", "<%=TxtPackage17.ClientID %>", "<%=TxtPackage18.ClientID %>", "<%=TxtPackage19.ClientID %>");           
    var msgtext = "Enter at least 3 Character of Package Name";

    if (document.getElementById('TR_Package2')) {
        if ((document.getElementById(pkgArray[0]).value.length < 3) || document.getElementById(pkgArray[0]).value == msgtext) {
            document.getElementById('TR_Package2').style.display = 'none';            
        }
    }
    if (document.getElementById('TR_Package3')) {
        if ((document.getElementById(pkgArray[1]).value.length < 3) || document.getElementById(pkgArray[1]).value == msgtext) {
            document.getElementById('TR_Package3').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package4')) {
        if ((document.getElementById(pkgArray[2]).value.length < 3) || document.getElementById(pkgArray[2]).value == msgtext) {
            document.getElementById('TR_Package4').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package5')) {
        if ((document.getElementById(pkgArray[3]).value.length < 3) || document.getElementById(pkgArray[3]).value == msgtext) {
            document.getElementById('TR_Package5').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package6')) {
        if ((document.getElementById(pkgArray[4]).value.length < 3) || document.getElementById(pkgArray[4]).value == msgtext) {
            document.getElementById('TR_Package6').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package7')) {
        if ((document.getElementById(pkgArray[5]).value.length < 3) || document.getElementById(pkgArray[5]).value == msgtext) {
            document.getElementById('TR_Package7').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package8')) {
        if ((document.getElementById(pkgArray[6]).value.length < 3) || document.getElementById(pkgArray[6]).value == msgtext) {
            document.getElementById('TR_Package8').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package9')) {
        if ((document.getElementById(pkgArray[7]).value.length < 3) || document.getElementById(pkgArray[7]).value == msgtext) {
            document.getElementById('TR_Package9').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package10')) {
        if ((document.getElementById(pkgArray[8]).value.length < 3) || document.getElementById(pkgArray[8]).value == msgtext) {
            document.getElementById('TR_Package10').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package11')) {
        if ((document.getElementById(pkgArray[9]).value.length < 3) || document.getElementById(pkgArray[9]).value == msgtext) {
            document.getElementById('TR_Package11').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package12')) {
        if ((document.getElementById(pkgArray[10]).value.length < 3) || document.getElementById(pkgArray[10]).value == msgtext) {
            document.getElementById('TR_Package12').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package13')) {
        if ((document.getElementById(pkgArray[11]).value.length < 3) || document.getElementById(pkgArray[11]).value == msgtext) {
            document.getElementById('TR_Package13').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package14')) {
        if ((document.getElementById(pkgArray[12]).value.length < 3) || document.getElementById(pkgArray[12]).value == msgtext) {
            document.getElementById('TR_Package14').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package15')) {
        if ((document.getElementById(pkgArray[13]).value.length < 3) || document.getElementById(pkgArray[13]).value == msgtext) {
            document.getElementById('TR_Package15').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package16')) {
        if ((document.getElementById(pkgArray[14]).value.length < 3) || document.getElementById(pkgArray[14]).value == msgtext) {
            document.getElementById('TR_Package16').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package17')) {
        if ((document.getElementById(pkgArray[15]).value.length < 3) || document.getElementById(pkgArray[15]).value == msgtext) {
            document.getElementById('TR_Package17').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package18')) {
        if ((document.getElementById(pkgArray[16]).value.length < 3) || document.getElementById(pkgArray[16]).value == msgtext) {
            document.getElementById('TR_Package18').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package19')) {
        if ((document.getElementById(pkgArray[17]).value.length < 3) || document.getElementById(pkgArray[17]).value == msgtext) {
            document.getElementById('TR_Package19').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package20')) {
        if ((document.getElementById(pkgArray[18]).value.length < 3) || document.getElementById(pkgArray[18]).value == msgtext) {
            document.getElementById('TR_Package20').style.display = 'none';
        }
    }
    //ShowHideMaternity();
}

     function hidecell() {
         var pkgArray = new Array("<%=TxtPackage1.ClientID %>", "<%=TxtPackage2.ClientID %>", "<%=TxtPackage3.ClientID %>", "<%=TxtPackage4.ClientID %>", "<%=TxtPackage5.ClientID %>", "<%=TxtPackage6.ClientID %>", "<%=TxtPackage7.ClientID %>", "<%=TxtPackage8.ClientID %>", "<%=TxtPackage9.ClientID %>", "<%=TxtPackage10.ClientID %>", "<%=TxtPackage11.ClientID %>", "<%=TxtPackage12.ClientID %>", "<%=TxtPackage13.ClientID %>", "<%=TxtPackage14.ClientID %>", "<%=TxtPackage15.ClientID %>", "<%=TxtPackage16.ClientID %>", "<%=TxtPackage17.ClientID %>", "<%=TxtPackage18.ClientID %>", "<%=TxtPackage19.ClientID %>");
    var msgtext = "Enter at least 3 Character of Package Name";

    if (document.getElementById('TR_Package2')) {
        if ((document.getElementById(pkgArray[0]).value.length < 3) || document.getElementById(pkgArray[0]).value == msgtext) {
            document.getElementById('TR_Package2').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package3')) {
        if ((document.getElementById(pkgArray[1]).value.length < 3) || document.getElementById(pkgArray[1]).value == msgtext) {
            document.getElementById('TR_Package3').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package4')) {
        if ((document.getElementById(pkgArray[2]).value.length < 3) || document.getElementById(pkgArray[2]).value == msgtext) {
            document.getElementById('TR_Package4').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package5')) {
        if ((document.getElementById(pkgArray[3]).value.length < 3) || document.getElementById(pkgArray[3]).value == msgtext) {
            document.getElementById('TR_Package5').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package6')) {
        if ((document.getElementById(pkgArray[4]).value.length < 3) || document.getElementById(pkgArray[4]).value == msgtext) {
            document.getElementById('TR_Package6').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package7')) {
        if ((document.getElementById(pkgArray[5]).value.length < 3) || document.getElementById(pkgArray[5]).value == msgtext) {
            document.getElementById('TR_Package7').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package8')) {
        if ((document.getElementById(pkgArray[6]).value.length < 3) || document.getElementById(pkgArray[6]).value == msgtext) {
            document.getElementById('TR_Package8').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package9')) {
        if ((document.getElementById(pkgArray[7]).value.length < 3) || document.getElementById(pkgArray[7]).value == msgtext) {
            document.getElementById('TR_Package9').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package10')) {
        if ((document.getElementById(pkgArray[8]).value.length < 3) || document.getElementById(pkgArray[8]).value == msgtext) {
            document.getElementById('TR_Package10').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package11')) {
        if ((document.getElementById(pkgArray[9]).value.length < 3) || document.getElementById(pkgArray[9]).value == msgtext) {
            document.getElementById('TR_Package11').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package12')) {
        if ((document.getElementById(pkgArray[10]).value.length < 3) || document.getElementById(pkgArray[10]).value == msgtext) {
            document.getElementById('TR_Package12').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package13')) {
        if ((document.getElementById(pkgArray[11]).value.length < 3) || document.getElementById(pkgArray[11]).value == msgtext) {
            document.getElementById('TR_Package13').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package14')) {
        if ((document.getElementById(pkgArray[12]).value.length < 3) || document.getElementById(pkgArray[12]).value == msgtext) {
            document.getElementById('TR_Package14').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package15')) {
        if ((document.getElementById(pkgArray[13]).value.length < 3) || document.getElementById(pkgArray[13]).value == msgtext) {
            document.getElementById('TR_Package15').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package16')) {
        if ((document.getElementById(pkgArray[14]).value.length < 3) || document.getElementById(pkgArray[14]).value == msgtext) {
            document.getElementById('TR_Package16').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package17')) {
        if ((document.getElementById(pkgArray[15]).value.length < 3) || document.getElementById(pkgArray[15]).value == msgtext) {
            document.getElementById('TR_Package17').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package18')) {
        if ((document.getElementById(pkgArray[16]).value.length < 3) || document.getElementById(pkgArray[16]).value == msgtext) {
            document.getElementById('TR_Package18').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package19')) {
        if ((document.getElementById(pkgArray[17]).value.length < 3) || document.getElementById(pkgArray[17]).value == msgtext) {
            document.getElementById('TR_Package19').style.display = 'none';
        }
    }
    if (document.getElementById('TR_Package20')) {
        if ((document.getElementById(pkgArray[18]).value.length < 3) || document.getElementById(pkgArray[18]).value == msgtext) {
            document.getElementById('TR_Package20').style.display = 'none';
        }
    }
    //ShowHideMaternity();
}




 function ShowHideMaternity() {
     var sex = document.getElementById('<%=ddlsex.ClientID %>').value;

    if (sex == "Female") {
        document.getElementById('TRMAT0').style.display = '';
        document.getElementById('TRMAT1').style.display = '';
        document.getElementById('TRMAT2').style.display = '';
        document.getElementById('TRMAT3').style.display = '';
    }
    else {
        // document.getElementById('TRMAT0').style.display = 'none';
        // document.getElementById('TRMAT1').style.display = 'none';
        // document.getElementById('TRMAT2').style.display = 'none'; 
        // document.getElementById('TRMAT3').style.display = 'none'; 
    }



}

function NumValidate(eventRef) {
    var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
    var returnValue = false;
    if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8))
        returnValue = true;
    if (navigator.appName.indexOf('Microsoft') != -1)
        window.event.returnValue = returnValue;
    return returnValue;
}

function FinalValidation() {
    var IsValid = true;
    if (IsValid && document.getElementById('<%=txtAttendeeName.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtAttendeeName.ClientID%>").value, "Attendee Name");
     }
     if (IsValid && document.getElementById('<%=txtReferredHospital.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtReferredHospital.ClientID%>").value, "Referred Hospital");
     }
     if (IsValid && document.getElementById('<%=txtPatinetHCvillage.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPatinetHCvillage.ClientID%>").value, "Patient village");
    }

    if (IsValid && document.getElementById('<%=txtailment.ClientID %>').value.length < 3) {
         alert("Please Enter Admission Ailment");
         document.getElementById('<%=txtailment.ClientID %>').focus();
         IsValid = false;
     }
     if (IsValid && document.getElementById('<%=txtailment.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtailment.ClientID%>").value, "Chief Complaints/Admission Ailment");
     }
     if (IsValid && document.getElementById('<%=txtdofpail.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtdofpail.ClientID%>").value, "Duration of Present Ailment");
     }
     if (IsValid && document.getElementById('<%=txtehistory.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtehistory.ClientID%>").value, "Past History of Present Ailment");
     }
     if (IsValid && document.getElementById('<%=txtcfinding.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtcfinding.ClientID%>").value, "Relevant Clinical Findings");
     }
     if (IsValid && document.getElementById('<%=TxtComplication.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtComplication.ClientID%>").value, "Chronic/ Pre-Existing Disease/ Operation");
     }
     if (IsValid && document.getElementById('<%=txtpdiagnosis1.ClientID %>').value.length < 3) {
         alert("Please Enter Diagnosis");
         document.getElementById('<%=txtpdiagnosis1.ClientID %>').focus();
         IsValid = false;
     }
     if (IsValid && document.getElementById('<%=txtpdiagnosis1.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtpdiagnosis1.ClientID%>").value, "Diagnosis");
     }
     if (IsValid && document.getElementById('<%=txtpdiagnosis2.ClientID%>')) {
         if (IsValid && document.getElementById('<%=txtpdiagnosis2.ClientID%>').value.length > 0) {
             IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtpdiagnosis2.ClientID%>").value, "Diagnosis 2");
         }
     }
     if (IsValid && document.getElementById('<%=TxtICD1.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtICD1.ClientID%>").value, "Diagnosis ICD Code");
     }
     if (IsValid && document.getElementById('<%=TxtICD2.ClientID%>')) {
         if (IsValid && document.getElementById('<%=TxtICD2.ClientID%>').value.length > 0) {
             IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtICD2.ClientID%>").value, "Diagnosis ICD Code2");
         }
     }
     if (IsValid && window.document.forms[0].rbtnTreatementType[0].checked == true) {
         if (IsValid && document.getElementById("txtmedical").value < 3) {
             alert("Please Enter Medical Management");
             document.getElementById('<%=txtmedical.ClientID %>').focus();
             IsValid = false;
         }
     }
     else {
         if (IsValid && document.getElementById("txtsmanage").value < 3) {
             alert("Please Enter Surgical Management");
             document.getElementById('<%=txtsmanage.ClientID %>').focus();
            IsValid = false;
        }
    }
    if (IsValid && document.getElementById('<%=txtinvest.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtinvest.ClientID%>").value, "Investigations");
     }
     if (IsValid && document.getElementById('<%=TxtCPT1.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCPT1.ClientID%>").value, "Investigations ICD 10 PCS Code");
     }

     if (IsValid && document.getElementById('<%=txtintensive.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtintensive.ClientID%>").value, "Intensive Care");
     }
     if (IsValid && document.getElementById('<%=TxtCPT2.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCPT2.ClientID%>").value, "Intensive Care ICD 10 PCS Code");
     }
     if (IsValid && document.getElementById('<%=txtmedical.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtmedical.ClientID%>").value, "Medical Management");
     }
     if (IsValid && document.getElementById('<%=TxtCPT3.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCPT3.ClientID%>").value, "Medical Management ICD 10 PCS Code");
     }
     if (IsValid && document.getElementById('<%=txtsmanage.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtsmanage.ClientID%>").value, "Surgical Management");
     }
     if (IsValid && document.getElementById('<%=TxtCPT4.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCPT4.ClientID%>").value, "Surgical Management ICD 10 PCS Code");
     }
     if (IsValid && document.getElementById('<%=txtprothers.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtprothers.ClientID%>").value, "Other Treatments");
     }
     if (IsValid && document.getElementById('<%=TxtCPT5.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCPT5.ClientID%>").value, "Other Treatments ICD 10 PCS Code");
     }
     if (IsValid && document.getElementById('<%=txtBP.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtBP.ClientID%>").value, "Clinical Findings BP");
     }
     if (IsValid && document.getElementById('<%=Txtpulse.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txtpulse.ClientID%>").value, "Clinical Findings Pulse");
     }
     if (IsValid && document.getElementById('<%=txtCVS.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtCVS.ClientID%>").value, "Clinical Findings C.V.S");
     }
     if (IsValid && document.getElementById('<%=txtPA.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtPA.ClientID%>").value, "Clinical Findings P.A");
     }
     if (IsValid && document.getElementById('<%=txtRS.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRS.ClientID%>").value, "Clinical Findings R.S");
     }
     if (IsValid && document.getElementById('<%=TxtCNS.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCNS.ClientID%>").value, "Clinical Findings CNS");
     }
     if (IsValid && document.getElementById('<%=txtTemperature.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtTemperature.ClientID%>").value, "Clinical Findings Temperature");
     }
     if (IsValid && document.getElementById('<%=txtHT.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtHT.ClientID%>").value, "Pre-Existing Diseases Hyper Tension");
     }
     if (IsValid && document.getElementById('<%=txtDiabetic.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtDiabetic.ClientID%>").value, "Pre-Existing Diseases Diabetes");
     }
     if (IsValid && document.getElementById('<%=txtHeart.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtHeart.ClientID%>").value, "Pre-Existing Diseases Heart");
     }
     if (IsValid && document.getElementById('<%=txtcopd.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtcopd.ClientID%>").value, "Pre-Existing Diseases COPD");
     }
     if (IsValid && document.getElementById('<%=txtstd.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtstd.ClientID%>").value, "Pre-Existing Diseases S.T.D./HIV");
     }
     if (IsValid && document.getElementById('<%=txtAsthama.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtAsthama.ClientID%>").value, "Pre-Existing Diseases Asthama");
     }
     if (IsValid && document.getElementById('<%=TxtEpilepsy.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtEpilepsy.ClientID%>").value, "Pre-Existing Diseases Epilepsy");
     }
     if (IsValid && document.getElementById('<%=TxtCancer.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtCancer.ClientID%>").value, "Pre-Existing Diseases Cancer");
     }
     if (IsValid && document.getElementById('<%=TxtArthritis.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtArthritis.ClientID%>").value, "Pre-Existing Diseases Arthritis");
     }
     if (IsValid && document.getElementById('<%=txtDiseases.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtDiseases.ClientID%>").value, "Pre-Existing Diseases Other Diseases");
     }
     if (IsValid && document.getElementById('<%=txtAlcoholDrug.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtAlcoholDrug.ClientID%>").value, "Alcohol/Drugs Intoxication");
     }
     if (IsValid && document.getElementById('<%=TxtSmoking.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtSmoking.ClientID%>").value, "Smoking History");
     }
     if (IsValid && document.getElementById('<%=txtg.ClientID%>') && document.getElementById('<%=txtg.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtg.ClientID%>").value, "Maternity Details G");
     }
     if (IsValid && document.getElementById('<%=txtp.ClientID%>') && document.getElementById('<%=txtp.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtp.ClientID%>").value, "Maternity Details P");
     }
     if (IsValid && document.getElementById('<%=txtl.ClientID%>') && document.getElementById('<%=txtl.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtl.ClientID%>").value, "Maternity Details L");
     }
     if (IsValid && document.getElementById('<%=txta.ClientID%>') && document.getElementById('<%=txta.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txta.ClientID%>").value, "Maternity Details A");
     }
     if (IsValid && document.getElementById('<%=txtlmp.ClientID%>') && document.getElementById('<%=txtlmp.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtlmp.ClientID%>").value, "Maternity Details LMP [dd/mm/yyyy]");
     }
     if (IsValid && document.getElementById('<%=txtedd.ClientID%>') && document.getElementById('<%=txtedd.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtedd.ClientID%>").value, "Maternity Details EDD [dd/mm/yyyy]");
     }
     if (IsValid && document.getElementById('<%=txtinjuri.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtinjuri.ClientID%>").value, "Cause of Injury");
     }
     if (IsValid && document.getElementById('<%=txtinjurydate.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtinjurydate.ClientID%>").value, "Date of Accident [dd/mm/yyyy]");
     }




     var IsYeshswini = document.getElementById('<%=TxtHisMandatory.ClientID %>').value;

     if (IsValid && IsYeshswini == "Y") {
         if (IsValid && document.getElementById('<%=txtcorporate.ClientID %>').value.length < 3 || document.getElementById('<%=txtcorporate.ClientID %>').value == "Enter Cooperative Society Name") {
             alert("Please Enter Cooperative Society Name");
             document.getElementById('<%=txtcorporate.ClientID %>').focus();
IsValid = false;
}

    if (IsValid && document.getElementById('<%=txtpolno.ClientID %>').value.length < 1) {
             alert("Please Enter Family Card No./Membership ID#");
             document.getElementById('<%=txtpolno.ClientID %>').focus();
IsValid = false;
}
}

    var isempid = false;
    if (IsValid && document.getElementById('<%=txtpolno.ClientID %>').value.length < 1) {
    if (document.getElementById('<%=txttpaid.ClientID %>')) {
        if (document.getElementById('<%=txttpaid.ClientID %>').value.length < 1) {
              if (document.getElementById('<%=txtEmpID.ClientID %>')) {
                if (document.getElementById('<%=txtEmpID.ClientID %>').value.length < 1) {
                  alert("Please Enter Family Card/Policy No. or Payer Id Or Employee ID");
                  IsValid = false;
              }
              else {
                  isempid = true;
              }
          }
      }
  }
  else {
      if (IsValid && document.getElementById('<%=txtEmpID.ClientID %>')) {
              if (document.getElementById('<%=txtEmpID.ClientID %>').value.length < 1) {
                  alert("Please Enter Family Card/Policy No. Or Employee ID");
                  IsValid = false;
              }
              else {
                  isempid = true;
              }
          }
      }
  }


    if (IsValid && isempid) {
        if (IsValid && document.getElementById('<%=txtcorporate.ClientID %>').value.length < 3 || document.getElementById('<%=txtcorporate.ClientID %>').value == "Enter Employer/Corporate") {
             alert("Please Enter Corporate");
             document.getElementById('<%=txtcorporate.ClientID %>').focus();
  IsValid = false;
}
    if (IsValid && document.getElementById('<%=txtEmpName.ClientID %>').value.length < 1) {
             alert("Please Enter Employee Name");
             document.getElementById('<%=txtEmpName.ClientID %>').focus();
  IsValid = false;
}
    if (IsValid && document.getElementById('<%=DdlRelation.ClientID %>').value == "0") {
             alert("Please Select Relation");
             document.getElementById('<%=DdlRelation.ClientID %>').focus();
  IsValid = false;
}
}
    if (IsValid && document.getElementById('<%=DdlProvider.ClientID %>').value == "0") {
         alert("Please Select Tpa/Payer");
         document.getElementById('<%=DdlProvider.ClientID %>').focus();
 IsValid = false;
}
     // Karthick Aadhar Card No on 09/04/2015
    if (IsValid && document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length > 0) {
         if (IsValid && isNaN(parseInt(document.getElementById('<%=txtAadharCardNo.ClientID%>').value))) {
             alert("Please Enter Aadhar CardNo in Numbers");
             document.getElementById("<%=txtAadharCardNo.ClientID%>").focus();
            IsValid = false;
        }
        else if (IsValid && parseInt(document.getElementById('<%=txtAadharCardNo.ClientID%>').value.length) != 12) {
             alert("Please Enter 12 digit Aadhar CardNo");
             document.getElementById("<%=txtAadharCardNo.ClientID%>").focus();
            IsValid = false;
        }
}



    if (IsValid && IsYeshswini == "Y") {
        if (IsValid && document.getElementById('<%=txtinvest.ClientID %>')) {
             if (IsValid && document.getElementById('<%=txtinvest.ClientID %>').value.length < 3) {
                 alert("Please Enter Investigations");
                 document.getElementById('<%=txtinvest.ClientID %>').focus();
 IsValid = false;
}
}

    if (IsValid && document.getElementById('<%=txtmedical.ClientID %>').value.length < 3) {
             if (IsValid && document.getElementById('<%=txtsmanage.ClientID %>').value.length < 3) {
                 alert("Please Enter either Medical Management or Surgical Management");
                 document.getElementById('<%=txtmedical.ClientID %>').focus();
 IsValid = false;
}
}
}
else {
    if (IsValid && document.getElementById('<%=txtinvest.ClientID %>')) {
             if (document.getElementById('<%=txtinvest.ClientID %>').value.length < 3) {
                 if (document.getElementById('<%=txtintensive.ClientID %>').value.length < 3) {
         if (document.getElementById('<%=txtmedical.ClientID %>').value.length < 3) {
         if (document.getElementById('<%=txtsmanage.ClientID %>').value.length < 3) {
         if (document.getElementById('<%=txtprothers.ClientID %>').value.length < 3) {
         alert("Please Enter Atleast One Proposed Line of Treatment");
         document.getElementById('<%=txtinvest.ClientID %>').focus();
 IsValid = false;
}
}
}
}
}
}
}

    if (IsValid && document.getElementById('<%=txtFromDate.ClientID %>').value.length < 3) {
         alert("Please Enter Admission Date");
         document.getElementById('<%=txtFromDate.ClientID %>').focus();
 IsValid = false;
}
    if (IsValid && document.getElementById('<%=txtFromDate.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtFromDate.ClientID%>").value, "Admission Date/Time");
     }
     if (IsValid && document.getElementById('<%=txtToDate.ClientID %>').value.length < 3) {
         alert("Please Enter Expected Discharge Date");
         document.getElementById('<%=txtToDate.ClientID %>').focus();
 IsValid = false;
}
    if (IsValid && document.getElementById('<%=txtToDate.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtToDate.ClientID%>").value, "Expected Discharge Date");
     }
     var objFromDate1 = document.getElementById("txtFromDate").value;
     var objToDate1 = document.getElementById("txtToDate").value;

     if (IsValid && document.getElementById('<%=txtFromDate.ClientID %>').value.length < 10) {
       alert("Please Enter Admission Date in DD/MM/YYYY format");
       document.getElementById('<%=txtFromDate.ClientID %>').focus();
 IsValid = false;
}
    if (IsValid && document.getElementById('<%=txtFromDate.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtFromDate.ClientID %>').value) == false) {
         document.getElementById('<%=txtFromDate.ClientID %>').focus();
         IsValid = false;
     }
     if (IsValid && document.getElementById('<%=txtToDate.ClientID %>').value.length < 10) {
         alert("Please Enter Expected Discharge Date in DD/MM/YYYY format");
         document.getElementById('<%=txtToDate.ClientID %>').focus();
 IsValid = false;
}
    if (IsValid && document.getElementById('<%=txtToDate.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtToDate.ClientID %>').value) == false) {
         document.getElementById('<%=txtToDate.ClientID %>').focus();
         IsValid = false;
     }
     if (IsValid && document.getElementById('<%=txtinjurydate.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtinjurydate.ClientID %>').value) == false) {
         document.getElementById('<%=txtinjurydate.ClientID %>').focus();
         IsValid = false;
     }

     if (IsValid && compareDate(objToDate1, objFromDate1)) {
         alert("Expected Discharge Date should be Greater Than Admission Date");
         IsValid = false;
     }



     if (IsValid && window.document.forms[0].rbtnTreatementType[1].checked == true) {
         var objFromDate = document.getElementById("txtFromDate").value;
         var objToDate = document.getElementById("txtToDate").value;


         var date3 = document.getElementById("txtExpectedDateSurgery").value;
         if (IsValid && document.getElementById('<%=txtExpectedDateSurgery.ClientID %>').value.length > 0 && isDate1(document.getElementById('<%=txtExpectedDateSurgery.ClientID %>').value) == false) {
       document.getElementById('<%=txtExpectedDateSurgery.ClientID %>').focus();
       IsValid = false;
   }
    if (IsValid && date3.length >= 10) {
        /*if (IsValid && compareDate(date3, objFromDate))
{
    alert("Expected Date of Surgery should be Greater Than Admission Date");
    IsValid = false;
}
        else if (IsValid && compareDate(objToDate, date3))
{
    alert("Expected Date of Surgery should be less than Expected Discharge Date");
    IsValid = false;
}*/
        var date1 = document.getElementById('<%=txtFromDate.ClientID%>').value;
             var date2 = document.getElementById('<%=txtToDate.ClientID%>').value;
             var date3 = document.getElementById('<%=txtExpectedDateSurgery.ClientID%>').value;
             var array1 = date1.split("/");
             var array2 = date2.split("/");
             var array3 = date3.split("/");
             var month1 = array1[1];
             var day1 = array1[0];
             var year1 = array1[2];
             var month2 = array2[1];
             var day2 = array2[0];
             var year2 = array2[2];
             var month3 = array3[1];
             var day3 = array3[0];
             var year3 = array3[2];
             var admDate = new Date(parseInt(year1, 10), parseInt(month1, 10) - 1, parseInt(day1, 10));
             var disDate = new Date(parseInt(year2, 10), parseInt(month2, 10) - 1, parseInt(day2, 10));
             var surDate = new Date(parseInt(year3, 10), parseInt(month3, 10) - 1, parseInt(day3, 10));
             //alert(surDate  + " -- " + admDate + " -- " + disDate);
             if (surDate < admDate || surDate > disDate) {
                 alert("Date of surgery should be between Date of Admission and Date of Discharge");
                 IsValid = false;
             }
         }
         else {
             alert("Please Enter Expected Date of Surgery");
             document.getElementById('<%=txtExpectedDateSurgery.ClientID %>').focus();
     IsValid = false;
 }
}

    var objFromDate2 = document.getElementById("txtFromDate").value;
    var dateAccident = document.getElementById("txtinjurydate").value;
    if (IsValid && dateAccident.length >= 10) {
        if (IsValid && !compareDate(dateAccident, objFromDate2)) {
            alert("Date of Accident should be Less Than or Equal to Admission Date");
            document.getElementById("txtinjurydate").focus();
            IsValid = false;
        }
    }

    if (IsValid && document.getElementById("txtdurstay").value.length > 0) {
        var maxValue;
        if (IsValid && document.getElementById("txtICUStay").value >= document.getElementById("txtRoomStay").value) {
            maxValue = document.getElementById("txtICUStay").value;
        }
        else {
            maxValue = document.getElementById("txtRoomStay").value;
        }
        if (IsValid && maxValue > document.getElementById("txtdurstay").value) {
            alert("Total Duration of Stay should be Greater than or Equal to Duration of stay in ICU or Room");
            document.getElementById('<%=txtICUStay.ClientID %>').focus();
     IsValid = false;
 }
}

     //if(document.getElementById("txtDateReportingNWH").value.length >=10)
     //{
     //   var objDateNWH = document.getElementById("txtDateReportingNWH").value;
     //  var objAdmDateNWH = document.getElementById("txtFromDate").value;

     //   if(!compareDate(objDateNWH,objAdmDateNWH))
     //   {
     //     alert("Admission Date should be Greater than or Equal to Reporting Date to Hospital");
     //     document.getElementById('<%=txtFromDate.ClientID %>').focus();
     //     return false; 
     //   }
     // }

     if (IsValid && document.getElementById('<%=TxtRoomType.ClientID %>').value.length < 1) {
         alert("Please Enter Room Type");
         document.getElementById('<%=TxtRoomType.ClientID %>').focus();
 IsValid = false;
}
    if (IsValid && document.getElementById('<%=TxtRoomType.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtRoomType.ClientID%>").value, "Room/Ward Type");
     }
     if (IsValid && document.getElementById('<%=TxtRoomNo.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtRoomNo.ClientID%>").value, "Room No");
     }
     if (IsValid && document.getElementById('<%=TxtBedNo.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtBedNo.ClientID%>").value, "Bed No");
     }
     if (IsValid && document.getElementById('<%=TxtDocName.ClientID %>').value.length < 3) {
         alert("Please Enter Treating Doctor Name1");
         document.getElementById('<%=TxtDocName.ClientID %>').focus();
         IsValid = false;
     }
     if (IsValid && document.getElementById('<%=TxtDocName.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocName.ClientID%>").value, "Treating Doctor Name1");
     }
     if (IsValid && document.getElementById('<%=ddlDocDesign.ClientID %>').value == "Select") {
         alert("Please Select Doctor Designation1");
         document.getElementById('<%=ddlDocDesign.ClientID %>').focus();
 IsValid = false;
}
    if (IsValid && document.getElementById('<%=txtExpectedDateSurgery.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtExpectedDateSurgery.ClientID%>").value, "Expected Date of Surgery1");
     }
     if (IsValid && document.getElementById('<%=txtdphone.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtdphone.ClientID%>").value, "Doctor's Phone No1");
     }
     if (IsValid && document.getElementById('<%=txtregno.ClientID %>').value.length < 3) {
         alert("Please Enter the Doctor Registration No");
         document.getElementById('<%=txtregno.ClientID %>').focus();
 IsValid = false;
}
    if (IsValid && document.getElementById('<%=txtregno.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtregno.ClientID%>").value, "Doctor Registration No");
 }
    if (IsValid && (document.getElementById('<%=TxtDocName2.ClientID%>').value.length > 0 || document.getElementById('<%=ddlDocDesign2.ClientID %>').value != "Select" || document.getElementById('<%=txtregno2.ClientID%>').value.length > 0)) {

         if (IsValid && document.getElementById('<%=TxtDocName2.ClientID %>').value.length < 3) {
         alert("Please Enter Treating Doctor Name 2");
         document.getElementById('<%=TxtDocName2.ClientID %>').focus();
         IsValid = false;
     }
     if (IsValid && document.getElementById('<%=TxtDocName2.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocName2.ClientID%>").value, "Treating Doctor Name 2");
     }
     if (IsValid && document.getElementById('<%=ddlDocDesign2.ClientID %>').value == "Select") {
         alert("Please Select Doctor Designation2");
         document.getElementById('<%=ddlDocDesign2.ClientID %>').focus();
 IsValid = false;
}

    if (IsValid && document.getElementById('<%=txtregno2.ClientID %>').value.length < 3) {
         alert("Please Enter the Doctor Registration No 2");
         document.getElementById('<%=txtregno2.ClientID %>').focus();
 IsValid = false;
}
    if (IsValid && document.getElementById('<%=txtregno2.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtregno2.ClientID%>").value, "Doctor Registration No 2");
     }
 }
    if (IsValid && document.getElementById('<%=txtdphone2.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtdphone2.ClientID%>").value, "Doctor's Phone No 2");
}

    if (IsValid && (document.getElementById('<%=TxtDocName3.ClientID%>').value.length > 0 || document.getElementById('<%=ddlDocDesign3.ClientID %>').value != "Select" || document.getElementById('<%=txtregno3.ClientID%>').value.length > 0)) {

         if (IsValid && document.getElementById('<%=TxtDocName3.ClientID %>').value.length < 3) {
        alert("Please Enter Treating Doctor Name 3");
        document.getElementById('<%=TxtDocName3.ClientID %>').focus();
         IsValid = false;
     }
     if (IsValid && document.getElementById('<%=TxtDocName3.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtDocName3.ClientID%>").value, "Treating Doctor Name 3");
     }
     if (IsValid && document.getElementById('<%=ddlDocDesign3.ClientID %>').value == "Select") {
        alert("Please Select Doctor Designation3");
        document.getElementById('<%=ddlDocDesign3.ClientID %>').focus();
 IsValid = false;
}

    if (IsValid && document.getElementById('<%=txtregno3.ClientID %>').value.length < 3) {
        alert("Please Enter the Doctor Registration No 3");
        document.getElementById('<%=txtregno3.ClientID %>').focus();
 IsValid = false;
}
    if (IsValid && document.getElementById('<%=txtregno3.ClientID%>').value.length > 0) {
        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtregno3.ClientID%>").value, "Doctor Registration No 3");
     }
 }
    if (IsValid && document.getElementById('<%=txtdphone3.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtdphone3.ClientID%>").value, "Doctor's Phone No 3");
}

    if (IsValid && document.getElementById('<%=txtICUStay.ClientID%>').value.length > 0) {
         IsValid = isNumeric(document.getElementById("<%=txtICUStay.ClientID%>").value, "Duration of stay in ICU (Days)");
     }
     if (IsValid && document.getElementById('<%=txtRoomStay.ClientID%>').value.length > 0) {
         IsValid = isNumeric(document.getElementById("<%=txtRoomStay.ClientID%>").value, "Duration of Stay in Room (Days)");
          }
          if (IsValid && document.getElementById('<%=txtdurstay.ClientID%>').value.length > 0) {
         IsValid = isNumeric(document.getElementById("<%=txtdurstay.ClientID%>").value, "Total Duration of Stay (Days)");
     }
     if (IsValid && document.getElementById('<%=Txtdutydoctor.ClientID%>')) {
         if (IsValid && document.getElementById('<%=Txtdutydoctor.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=Txtdutydoctor.ClientID%>"), "Duty Doctor Charges");
         }
     }
     if (IsValid && document.getElementById('<%=Txtnursingcharges.ClientID%>')) {
         if (IsValid && document.getElementById('<%=Txtnursingcharges.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=Txtnursingcharges.ClientID%>"), "Nursing Charges");
         }
     }
     if (IsValid && document.getElementById('<%=txtrrent.ClientID%>')) {
         if (IsValid && document.getElementById('<%=txtrrent.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=txtrrent.ClientID%>"), "Room Charges/Day");
         }
     }
     if (IsValid && document.getElementById('<%=txtdfee.ClientID%>')) {
         if (IsValid && document.getElementById('<%=txtdfee.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=txtdfee.ClientID%>"), "Consultation Charges");
         }
     }
     if (IsValid && document.getElementById('<%=txticucharge.ClientID%>')) {
         if (IsValid && document.getElementById('<%=txticucharge.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=txticucharge.ClientID%>"), "ICU Charges/Day");
         }
     }
     if (IsValid && document.getElementById('<%=txtmedicine.ClientID%>')) {
         if (IsValid && document.getElementById('<%=txtmedicine.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=txtmedicine.ClientID%>"), "Medicine Charges");
         }
     }
     if (IsValid && document.getElementById('<%=txticharge.ClientID%>')) {
         if (IsValid && document.getElementById('<%=txticharge.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=txticharge.ClientID%>"), "Investigation Charges");
         }
     }
     if (IsValid && document.getElementById('<%=TxtSurgeonCharges.ClientID%>')) {
         if (IsValid && document.getElementById('<%=TxtSurgeonCharges.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=TxtSurgeonCharges.ClientID%>"), "Surgeon Charges");
         }
     }
     if (IsValid && document.getElementById('<%=TxtAsstSurgeon.ClientID%>')) {
         if (IsValid && document.getElementById('<%=TxtAsstSurgeon.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=TxtAsstSurgeon.ClientID%>"), "Assistant Surgeon Charges");
         }
     }
     if (IsValid && document.getElementById('<%=TxtAnesthesia.ClientID%>')) {
         if (IsValid && document.getElementById('<%=TxtAnesthesia.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=TxtAnesthesia.ClientID%>"), "Anesthesia Charges");
         }
     }
     if (IsValid && document.getElementById('<%=txtexpen.ClientID%>')) {
         if (IsValid && document.getElementById('<%=txtexpen.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=txtexpen.ClientID%>"), "OT Charges");
         }
     }
     if (IsValid && document.getElementById('<%=TxtImplantName.ClientID%>')) {
         if (IsValid && document.getElementById('<%=TxtImplantName.ClientID%>').value.length > 0) {
             IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtImplantName.ClientID%>").value, "Implant/Stent Name");
         }
     }
     if (IsValid && document.getElementById('<%=TxtImplantCharge.ClientID%>')) {
         if (IsValid && document.getElementById('<%=TxtImplantCharge.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=TxtImplantCharge.ClientID%>"), "Implant/Stent Charges");
         }
     }
     if (IsValid && document.getElementById('<%=TxtConsumables.ClientID%>')) {
         if (IsValid && document.getElementById('<%=TxtConsumables.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=TxtConsumables.ClientID%>"), "Consumables Charges");
         }
     }
     if (IsValid && document.getElementById('<%=TxtDiet.ClientID%>')) {
         if (IsValid && document.getElementById('<%=TxtDiet.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=TxtDiet.ClientID%>"), "Diet Charges");
         }
     }
     if (IsValid && document.getElementById('<%=TxtBedsidecharges.ClientID%>')) {
         if (IsValid && document.getElementById('<%=TxtBedsidecharges.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=TxtBedsidecharges.ClientID%>"), "BedSide Procedure Charges");
         }
     }
     if (IsValid && document.getElementById('<%=txtothers.ClientID%>')) {
         if (IsValid && document.getElementById('<%=txtothers.ClientID%>').value.length > 0) {
             IsValid = isDouble(document.getElementById("<%=txtothers.ClientID%>"), "Other Charges");
         }
     }
     //if(IsYeshswini!="Y")
     //{
     // if(document.getElementById('<%=txtrrent.ClientID %>').value.length<3)
     // {
     // alert("Please Enter Room Rent");
     // document.getElementById('<%=txtrrent.ClientID %>').focus();
     // return false;
     // }
     // }
     //cmchistn mandatory start 
     var pacakegename = document.getElementById('<%=TxtPackage.ClientID %>').value;
     if (IsValid && ((pacakegename.length < 3) || (pacakegename == "Enter at least 3 Character of Package Name"))) {
         alert("Please Select atleast One Treatment/Procedure Package");
         document.getElementById('<%=TxtPackage.ClientID %>').focus();
 IsValid = false;
}
else {
    if (IsValid && document.getElementById('<%=DdlPackageRate.ClientID %>').value == "Select") {
             alert("Please Select Package Rate");
             document.getElementById('<%=DdlPackageRate.ClientID %>').focus();
 IsValid = false;
}
}
     //cmchistn mandatory end

    pacakegename = document.getElementById('<%=TxtPackage.ClientID %>').value;
     if (IsValid && ((pacakegename.length < 3) || (pacakegename == "Enter at least 3 Character of Package Name"))) {
         if (IsValid && document.getElementById('<%=TxtHisMandatory.ClientID %>').value == "Y") {
             alert("Please Select atleast One Treatment/Procedure Package");
             document.getElementById('<%=TxtPackage.ClientID %>').focus();
 IsValid = false;
}
}
else {
    if (IsValid && document.getElementById('<%=DdlPackageRate.ClientID %>').value == "Select") {
             alert("Please Select Package Rate");
             document.getElementById('<%=DdlPackageRate.ClientID %>').focus();
 IsValid = false;
}
         //if (IsValid && document.getElementById('<%=TxtPackage.ClientID%>').value.length > 0) {
         //    IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage.ClientID%>").value, "Package");
         //} 
         //if (IsValid && document.getElementById('<%=TxtPackage1.ClientID%>')) {
         //    if (IsValid && document.getElementById('<%=TxtPackage1.ClientID%>').value.length > 0) {
         //        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage1.ClientID%>").value, "Package 2");
         //   } 
         //}
         //if (IsValid && document.getElementById('<%=TxtPackage2.ClientID%>')) {
         //    if (IsValid && document.getElementById('<%=TxtPackage2.ClientID%>').value.length > 0) {
         //        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage2.ClientID%>").value, "Package 3");
         //    } 
         //}
         //if (IsValid && document.getElementById('<%=TxtPackage3.ClientID%>')) {
         //    if (IsValid && document.getElementById('<%=TxtPackage3.ClientID%>').value.length > 0) {
         //        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage3.ClientID%>").value, "Package 4");
         //    } 
         //}
         //if (IsValid && document.getElementById('<%=TxtPackage4.ClientID%>')) {
         //    if (IsValid && document.getElementById('<%=TxtPackage4.ClientID%>').value.length > 0) {
         //        IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=TxtPackage4.ClientID%>").value, "Package 5");
         //    } 
         //}
         if (IsValid && document.getElementById('<%=Txttcostwords.ClientID%>').value.length > 0) {
             IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=Txttcostwords.ClientID%>").value, "Cost (In Words)");
         }

         var TxtPackageCtrl = new Array("<%=TxtPackage.ClientID %>", "<%=TxtPackage1.ClientID %>", "<%=TxtPackage2.ClientID %>", "<%=TxtPackage3.ClientID %>", "<%=TxtPackage4.ClientID %>", "<%=TxtPackage5.ClientID %>", "<%=TxtPackage6.ClientID %>", "<%=TxtPackage7.ClientID %>", "<%=TxtPackage8.ClientID %>", "<%=TxtPackage9.ClientID %>", "<%=TxtPackage10.ClientID %>", "<%=TxtPackage11.ClientID %>", "<%=TxtPackage12.ClientID %>", "<%=TxtPackage13.ClientID %>", "<%=TxtPackage14.ClientID %>", "<%=TxtPackage15.ClientID %>", "<%=TxtPackage16.ClientID %>", "<%=TxtPackage17.ClientID %>", "<%=TxtPackage18.ClientID %>", "<%=TxtPackage19.ClientID %>")
         var HidPackageCtrl = new Array("<%=TxtHidRebind.ClientID %>", "<%=TxtHidRebind1.ClientID %>", "<%=TxtHidRebind2.ClientID %>", "<%=TxtHidRebind3.ClientID %>", "<%=TxtHidRebind4.ClientID %>", "<%=TxtHidRebind5.ClientID %>", "<%=TxtHidRebind6.ClientID %>", "<%=TxtHidRebind7.ClientID %>", "<%=TxtHidRebind8.ClientID %>", "<%=TxtHidRebind9.ClientID %>", "<%=TxtHidRebind10.ClientID %>", "<%=TxtHidRebind11.ClientID %>", "<%=TxtHidRebind12.ClientID %>", "<%=TxtHidRebind13.ClientID %>", "<%=TxtHidRebind14.ClientID %>", "<%=TxtHidRebind15.ClientID %>", "<%=TxtHidRebind16.ClientID %>", "<%=TxtHidRebind17.ClientID %>", "<%=TxtHidRebind18.ClientID %>", "<%=TxtHidRebind19.ClientID %>")          
         var DdlPackageCtrl = new Array("<%=DdlPackageRate.ClientID %>", "<%=DdlPackageRat1.ClientID %>", "<%=DdlPackageRat2.ClientID %>", "<%=DdlPackageRat3.ClientID %>", "<%=DdlPackageRat4.ClientID %>", "<%=DdlPackageRat5.ClientID %>", "<%=DdlPackageRat6.ClientID %>", "<%=DdlPackageRat7.ClientID %>", "<%=DdlPackageRat8.ClientID %>", "<%=DdlPackageRat9.ClientID %>", "<%=DdlPackageRat10.ClientID %>", "<%=DdlPackageRat11.ClientID %>", "<%=DdlPackageRat12.ClientID %>", "<%=DdlPackageRat13.ClientID %>", "<%=DdlPackageRat14.ClientID %>", "<%=DdlPackageRat15.ClientID %>", "<%=DdlPackageRat16.ClientID %>", "<%=DdlPackageRat17.ClientID %>", "<%=DdlPackageRat18.ClientID %>", "<%=DdlPackageRat19.ClientID %>")            
             

         for (var i = 0; i < TxtPackageCtrl.length; i++) {
             if (IsValid && document.getElementById(TxtPackageCtrl[i])) {
                 var pacakegename1 = document.getElementById(TxtPackageCtrl[i]).value;
                 if (IsValid && (pacakegename1.length > 2) && (pacakegename1 != "Enter at least 3 Character of Package Name")) {
                     if (IsValid && document.getElementById(HidPackageCtrl[i]).value.length < 3) {
                         document.getElementById(TxtPackageCtrl[i]).value = "";
                         document.getElementById(DdlPackageCtrl[i]).value = "Select";
                         CalculateTrCost();
                         IsValid = false;
                     }
                     else {
                         if (IsValid && document.getElementById(DdlPackageCtrl[i]).value == "Select") {
                             alert("Please Select Package Rate");
                             document.getElementById(DdlPackageCtrl[i]).focus();
                             IsValid = false;
                         }
                     }
                 }
             }
         }

     }


     if (IsValid && document.getElementById("hidUploadAppFileVAL").value == '1') {
         if (IsValid && document.getElementById('<%=FileCommte.ClientID %>').value < 3) {
             if (IsValid && document.getElementById('<%=FileCommte.ClientID %>').value.length < 3) {
                 alert("Please upload Commitee approved File");
                 document.getElementById('<%=FileCommte.ClientID %>').focus();
  IsValid = false;
}
}
}
    if (IsValid && document.getElementById('<%=txttcost.ClientID %>').value.length == 0) {
         alert("Please Enter Treatment Cost");
         document.getElementById('<%=txttcost.ClientID %>').focus();
 IsValid = false;
}
    if (IsValid && isNaN(document.getElementById('<%=txttcost.ClientID %>').value)) {
         alert("Please Enter Valid Treatment Cost");
         document.getElementById('<%=txttcost.ClientID %>').focus();
 IsValid = false;
}

    if (IsValid && document.getElementById('<%=txttcost.ClientID%>').value.length > 0) {
         IsValid = isNumeric(document.getElementById("<%=txttcost.ClientID%>").value, "Treatment Cost");
     }

     if (IsValid && document.getElementById('<%=txtcasheet.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtcasheet.ClientID%>").value, "High Risk Consent Remarks");
     }
     if (IsValid && document.getElementById('<%=txtCounselingRemarks.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtCounselingRemarks.ClientID%>").value, "Counseling Doctor Remarks");
     }
     if (IsValid && document.getElementById('<%=txtRelatedRefNo.ClientID%>').value.length > 0) {
         IsValid = chkSpecialCharsByCntrl(document.getElementById("<%=txtRelatedRefNo.ClientID%>").value, "Earlier Related Preauth Ref. No");
     }
     var controlfileremarks = new Array("<%=txtremark1.ClientID%>", "<%=txtremark2.ClientID%>", "<%=txtremark3.ClientID%>", "<%=txtremark4.ClientID%>", "<%=txtremark5.ClientID%>", "<%=txtremark6.ClientID%>", "<%=txtremark7.ClientID%>", "<%=txtremark8.ClientID%>", "<%=txtremark9.ClientID%>", "<%=txtremark10.ClientID%>", "<%=txtremark11.ClientID%>", "<%=txtremark12.ClientID%>", "<%=txtremark13.ClientID%>", "<%=txtremark14.ClientID%>", "<%=txtremark15.ClientID%>", "<%=txtremark16.ClientID%>", "<%=txtremark17.ClientID%>", "<%=txtremark18.ClientID%>", "<%=txtremark19.ClientID%>", "<%=txtremark20.ClientID%>");
     for (var i = 0; i < 20; i++) {
         if (IsValid && document.getElementById(controlfileremarks[i])) {
             if (IsValid && document.getElementById(controlfileremarks[i]).value.length > 0) {
                 if (document.getElementById(controlfileremarks[i]).disabled == true) { //here
                     //alert("disabled");
                 } else {
                     IsValid = chkSpecialCharsByCntrl(document.getElementById(controlfileremarks[i]).value, "File Remarks " + (i + 1));
                 }
                 if (!IsValid) {
                     return false;
                 }
             }
         }
     }

     var controlfileVideoremarks = new Array("<%=txtVideoRemarks1.ClientID%>", "<%=txtVideoRemarks2.ClientID%>", "<%=txtVideoRemarks3.ClientID%>", "<%=txtVideoRemarks4.ClientID%>", "<%=txtVideoRemarks5.ClientID%>");
     for (var i = 0; i < 5; i++) {
         if (IsValid && document.getElementById(controlfileVideoremarks[i])) {
             if (IsValid && document.getElementById(controlfileVideoremarks[i]).value.length > 0) {
                 IsValid = chkSpecialCharsByCntrl(document.getElementById(controlfileVideoremarks[i]).value, "File Video Remarks " + (i + 1));
                 if (!IsValid) {
                     return false;
                 }
             }
         }
     }


     var regexpr = /(.JPG|.JPEG|.PDF|.jpeg|.jpg|.pdf)$/;
     var flag = true;
     var control = new Array("<%=File1.ClientID%>", "<%=File2.ClientID%>", "<%=File3.ClientID%>", "<%=File4.ClientID%>", "<%=File5.ClientID%>", "<%=File6.ClientID%>", "<%=File7.ClientID%>", "<%=File8.ClientID%>", "<%=File9.ClientID%>", "<%=File10.ClientID%>", "<%=File11.ClientID%>", "<%=File12.ClientID%>", "<%=File13.ClientID%>", "<%=File14.ClientID%>", "<%=File15.ClientID%>", "<%=File16.ClientID%>", "<%=File17.ClientID%>", "<%=File18.ClientID%>", "<%=File19.ClientID%>", "<%=File20.ClientID%>", '<%=FileCommte.ClientID%>');
     // added by karthi 28/04/2014
 var upload_size = '<%=ViewState["upload_size"]%>';
     var upload_size_mb = Math.floor(upload_size / 1024);
     upload_size_mb = Math.floor(upload_size_mb / 1024);

     if ('<%=ViewState["btnType"]%>' != 'Re-Request') {
    var filechecking = false;
    for (var i = 0; i < 21; i++) {
        if (IsValid && document.getElementById(control[i])) {
            if (IsValid && document.getElementById(control[i]).value.length > 3) {
                filechecking = true;
            }
        }
    }
    if (IsValid && !filechecking) {
        alert('Please upload the files');
        IsValid = false;
    }
}
for (var i = 0; i < 21; i++) {
    if (IsValid && document.getElementById(control[i])) {
        if (IsValid && document.getElementById(control[i]).value.length > 3) {
            if (IsValid && document.getElementById(control[i]).value.search(regexpr) == -1) {
                flag = false;
                break;
            }
            // added by karthi 28/04/2014 
            if (IsValid && parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                IsValid = false;
                break;
            }
            var upload_filelength = '<%=ViewState["upload_filelength"]%>';
             if (IsValid && parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
                 alert('The fileName ' + document.getElementById(control[i]).files[0].name + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload...');
                 IsValid = false;
             }
         }
     }
 }


    if (IsValid && !flag) {
        alert("Only pdf, jpg and jpeg File Format is Allowed");
        IsValid = false;
    }

     //Added by Nithya on 28/3/2014 - upload video files
    if (IsValid && ValidateVideoFileExtAndUpload() == false) {
        IsValid = false;
    }

    if (IsValid && ValidateDuplicateVideoFileUpload() == false) {
        IsValid = false;
    }

     //END
     //added by Karthick on 25-06-2015 - file upload validation same file name
    if (IsValid && ValidateDuplicateFileUpload() == false) {
        return false;
    }

    if (IsValid && !ValidateDate()) {
        return false;
    }
    if (!IsValid) {
        return false;
    }
     //if (Confirmation('confirm') == false) {
     //    return false;
     //}
    document.getElementById('<%=BtnSubmit.ClientID%>').style.display = 'none';
 setTimeout("document.getElementById('<%=BtnSubmit.ClientID%>').style.display=''", 10000);

     //onUpdating();  
 }


 function ValidateVideoFileExtAndUpload() {
     var regexpr = /(.AVI|.FLV|.3GP|.MP4|.WMV|.MKV|.MPG|.avi|.flv|.3gp|.mp4|.wmv|.mkv|.mpg)$/;   // karthi added on 28/04/2014
     var flag = true;
     var control = new Array("<%=FileVideo1.ClientID%>", "<%=FileVideo2.ClientID%>", "<%=FileVideo3.ClientID%>", "<%=FileVideo4.ClientID%>", "<%=FileVideo5.ClientID%>");
    var isupload = false;
    // added by karthi 28/04/2014
    var upload_size = '<%=ViewState["vid_upload_size"]%>';
    var upload_size_mb = Math.floor(upload_size / 1024);
    upload_size_mb = Math.floor(upload_size_mb / 1024);

    for (var i = 0; i < 5; i++) {
        if (document.getElementById(control[i]).value.length > 3) {
            if (document.getElementById(control[i]).value.search(regexpr) == -1) {
                flag = false;
                break;
            }
            else {
                isupload = true;
            }
            // added by karthi 28/04/2014 
            if (parseInt(document.getElementById(control[i]).files[0].size) > upload_size) {
                alert('Upload File With Size More Than ' + upload_size_mb + ' MB Not Allowed for ' + document.getElementById(control[i]).value + ' ');
                return false;
                break;
            }
            var upload_filelength = '<%=ViewState["upload_filelength"]%>';
            if (parseInt(document.getElementById(control[i]).files[0].name.length) > upload_filelength) {
                alert('The fileName ' + document.getElementById(control[i]).files[0].name + ' length should be less than or equal to ' + upload_filelength + '. Please rename and upload...');
                return false;
            }
        }
    }
    var j = 0;

    for (var i = 0; i < 5; i++) {

        if (document.getElementById(control[i]).disabled == true) {
            j++;
        }
    }
    if (j == 5) {
        return true;
    }
    if (!flag) {
        alert(" Please Upload Video File. Only avi, flv, wmv, mp4, mkv, mpg and 3gp  File Format is Allowed ");
        return false;
    }

}

function ValidateDuplicateVideoFileUpload() {
    var control = new Array("<%=FileVideo1.ClientID%>", "<%=FileVideo2.ClientID%>", "<%=FileVideo3.ClientID%>", "<%=FileVideo4.ClientID%>", "<%=FileVideo5.ClientID%>");
    var x = 0;
    var y = 0;

    for (var x = 0; x < 5; x++) {
        for (var y = 0; y < 5; y++) {
            if (document.getElementById(control[x]).value.length > 3 && document.getElementById(control[y]).value.length > 3) {
                if (x != y) {
                    if (document.getElementById(control[x]).value.toLowerCase() == document.getElementById(control[y]).value.toLowerCase()) {
                        //y += 6;
                        alert("Uploaded Video File  Name " + document.getElementById(control[y]).value + " is Duplicated,, Please check the File");
                        return false;
                    }
                }
            }
        }
    }
}
//added by Karthick on 25-06-2015 - file upload validation same file name
function ValidateDuplicateFileUpload() {
    var control = new Array("<%=File1.ClientID%>", "<%=File2.ClientID%>", "<%=File3.ClientID%>", "<%=File4.ClientID%>", "<%=File5.ClientID%>", "<%=File6.ClientID%>", "<%=File7.ClientID%>", "<%=File8.ClientID%>", "<%=File9.ClientID%>", "<%=File10.ClientID%>", "<%=File11.ClientID%>", "<%=File12.ClientID%>", "<%=File13.ClientID%>", "<%=File14.ClientID%>", "<%=File15.ClientID%>", "<%=File16.ClientID%>", "<%=File17.ClientID%>", "<%=File18.ClientID%>", "<%=File19.ClientID%>", "<%=File20.ClientID%>");
    var x = 0;
    var y = 0;

    for (var x = 0; x < 20; x++) {
        if (document.getElementById(control[x])) {
            for (var y = 0; y < 20; y++) {
                if (document.getElementById(control[y])) {
                    if (document.getElementById(control[x]).value.length > 3 && document.getElementById(control[y]).value.length > 3) {
                        if (x != y) {
                            if (document.getElementById(control[x]).value.toLowerCase() == document.getElementById(control[y]).value.toLowerCase()) {
                                alert("Uploaded Filename  " + document.getElementById(control[x]).value + " is Duplicated,, Please check the File");
                                return false;
                            }
                        }
                    }
                }
            }
        }
    }
}

function compareDate(fromDate, toDate) {
    var array1 = fromDate.split("/");
    var array2 = toDate.split("/");

    var month1 = array1[1];
    var day1 = array1[0];
    var year1 = array1[2];
    var month2 = array2[1];
    var day2 = array2[0];
    var year2 = array2[2];
    var flag = false;

    if (parseInt(year1, 10) < parseInt(year2, 10)) {
        return true;
    }
    else if (parseInt(year1, 10) == parseInt(year2, 10)) {
        if (parseInt(month1, 10) < parseInt(month2, 10)) {
            return true;
        }
        else if (parseInt(month1, 10) == parseInt(month2, 10)) {
            if (parseInt(day1, 10) <= parseInt(day2, 10)) {
                return true;
            }
            else {
                flag = true;
            }
        }
        else {
            flag = true;
        }
    }
    else {
        flag = true;
    }
    if (flag) {
        return false;
    }

}



function validate(thisObject) {
    var input = thisObject.value;
    if (input.length > 0) {
        convert(input);
    }
    else {
        document.getElementById('<%=Txttcostwords.ClientID%>').value = "";
	     document.getElementById('<%=HidCostWords.ClientID%>').value = "";
	 }
 }

 function d1(x) {
     switch (x) {
         case '0': n = ""; break;
         case '1': n = " One "; break;
         case '2': n = " Two "; break;
         case '3': n = " Three "; break;
         case '4': n = " Four "; break;
         case '5': n = " Five "; break;
         case '6': n = " Six "; break;
         case '7': n = " Seven "; break;
         case '8': n = " Eight "; break;
         case '9': n = " Nine "; break;
         default: n = "Not a Number";
     }
     return n;
 }

 function d2(x) {
     switch (x) {
         case '0': n = ""; break;
         case '1': n = ""; break;
         case '2': n = " Twenty "; break;
         case '3': n = " Thirty "; break;
         case '4': n = " Fourty "; break;
         case '5': n = " Fifty "; break;
         case '6': n = " Sixty "; break;
         case '7': n = " Seventy "; break;
         case '8': n = " Eighty "; break;
         case '9': n = " Ninety "; break;
         default: n = "Not a Number";
     }
     return n;
 }

 function d3(x) {
     switch (x) {
         case '0': n = " Ten "; break;
         case '1': n = " Eleven "; break;
         case '2': n = " Twelve "; break;
         case '3': n = " Thirteen "; break;
         case '4': n = " Fourteen "; break;
         case '5': n = " Fifteen "; break;
         case '6': n = " Sixteen "; break;
         case '7': n = " Seventeen "; break;
         case '8': n = " Eighteen "; break;
         case '9': n = " Nineteen "; break;
         default: n = "Not a Number";
     }
     return n;
 }

 function convert(input) {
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

     for (i = 0; i < inputlength; i++) {
         digit[inputlength - i] = input.charAt(i)
     };

     store = new Array(9);

     for (i = 0; i < inputlength; i++) {
         x = inputlength - i;
         switch (x) {
             case x = 9: d1(digit[x]); store[x] = n; break;
             case x = 8: if (digit[x] == "1") { teen3 = "yes" }
             else { teen3 = "" }; d2(digit[x]); store[x] = n; break;
             case x = 7: if (teen3 == "yes") { teen3 = ""; d3(digit[x]) }
             else { d1(digit[x]) }; store[x] = n; break;
             case x = 6: d1(digit[x]); store[x] = n; break;
             case x = 5: if (digit[x] == "1") { teen2 = "yes" }
             else { teen2 = "" }; d2(digit[x]); store[x] = n; break;
             case x = 4: if (teen2 == "yes") { teen2 = ""; d3(digit[x]) }
             else { d1(digit[x]) }; store[x] = n; break;
             case x = 3: d1(digit[x]); store[x] = n; break;
             case x = 2: if (digit[x] == "1") { teen1 = "yes" }
             else { teen1 = "" }; d2(digit[x]); store[x] = n; break;
             case x = 1: if (teen1 == "yes") { teen1 = ""; d3(digit[x]) }
             else { d1(digit[x]) }; store[x] = n; break;
         }

         if (store[x] == "Not a Number") { invalidNum = "yes" };

         switch (inputlength) {
             case 1: store[2] = "";
             case 2: store[3] = "";
             case 3: store[4] = "";
             case 4: store[5] = "";
             case 5: store[6] = "";
             case 6: store[7] = "";
             case 7: store[8] = "";
             case 8: store[9] = "";
         }

         if (store[9] != "") { a1 = " Hundred, " } else { a1 = "" };
         if ((store[9] != "") || (store[8] != "") || (store[7] != ""))
         { a2 = " Million, " } else { a2 = "" };
         if (store[6] != "") { a3 = " Hundred " } else { a3 = "" };
         if ((store[6] != "") || (store[5] != "") || (store[4] != ""))
         { a4 = " Thousand, " } else { a4 = "" };
         if (store[3] != "") { a5 = " Hundred " } else { a5 = "" };
     }

     if (invalidNum == "yes") { numName = "Invalid Input" }
     else
     {
         numName = store[9] + a1 + store[8] + store[7]
		 + a2 + store[6] + a3 + store[5] + store[4]
		 + a4 + store[3] + a5 + store[2] + store[1];
     }

     store[1] = ""; store[2] = ""; store[3] = "";
     store[4] = ""; store[5] = ""; store[6] = "";
     store[7] = ""; store[8] = ""; store[9] = "";
     if (numName == "") { numName = "Zero" };

     document.getElementById('<%=Txttcostwords.ClientID%>').value = numName + " Only";
	 document.getElementById('<%=HidCostWords.ClientID%>').value = numName + " Only";
     return true;
 }

     function showpre(eId, state) {
     if (e = document.getElementById(eId)) {
         if (state == null) {
             e.style.display = (state ? 'none' : '');
             state = e.style.display == 'none';
         }
     }
 }

 function ShowHideExpectedDateSurgery() {
     if (window.document.forms[0].rbtnTreatementType[0].checked == true) {
         window.document.forms[0].txtExpectedDateSurgery.blur();
         window.document.forms[0].txtExpectedDateSurgery.disabled = true;
     }
     else {
         window.document.forms[0].txtExpectedDateSurgery.blur();
         window.document.forms[0].txtExpectedDateSurgery.disabled = false;
     }
 }

 function validateRelatedRenNo() {
     var RelatedRefNo = document.getElementById('<%=txtRelatedRefNo.ClientID%>').value;
    if (RelatedRefNo.length == 0) {
        alert('Please Enter Earlier Related Preauth Ref. No. ');
        document.getElementById('<%=txtRelatedRefNo.ClientID%>').focus();
return false;
}
    if (RelatedRefNo.length < 5 || RelatedRefNo.length > 30) {
        alert('Please Enter Valid Earlier Related Preauth Ref. No. ');
        document.getElementById('<%=txtRelatedRefNo.ClientID%>').focus();
return false;
}
}

function ConfirmSave() {
    var Ok = confirm('Are You Sure To Delete This Item?');
    if (Ok) {
        document.getElementById('<%=txtRelatedRefNo.ClientID%>').value = "";
    document.getElementById('<%=txtRelatedRefNo.ClientID%>').focus();
    return true;
}
else {
    return false;
}
}
function CheckBoxListSelect() {
    var chkBoxList = document.getElementById('<%=CBLIllnessReasons.ClientID%>');
    var chkBoxCount = chkBoxList.getElementsByTagName("input");
    if (chkBoxCount[7].checked) {
        for (var i = 0; i < chkBoxCount.length - 1; i++) {
            chkBoxCount[i].checked = false;
        }
    }
}

function isNumberKey(evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    if (charCode > 31 && (charCode < 48 || charCode > 57))
        return false;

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
<body ondragstart="return false" draggable="false" onload="hidecell();">
<center>
 <form id="form1" runat="server" autocomplete="off" oncontextmenu="return false">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>  
<table width="99%" style="text-align:left;" class="content">
<tr>
 <td colspan="4" >
 <a id="a_ppnhome" href="../PPN/Hospital/UI/HospitalPreauthInbox.aspx" runat="server" class="formbutton" visible="false" > &nbsp; Home &nbsp; </a> 
 <asp:Label ID="MessageLBL" runat="server" CssClass="bluecontentbold"></asp:Label> 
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
<tr >
<td  colspan="4" class="gridheader">
 Ref ID: <asp:Label ID="LBLRefId" runat="server"></asp:Label> 
  &nbsp; <asp:Label ID="LblLockedBy" runat="server" Width="48%" ForeColor="red"></asp:Label> 
 </td>
 </tr>
<tr class="contentBack">
<td class="contentField" style="width:25%" >
Patient Name<sup>*</sup></td>
<td style="width:25%">
<input id="txtpname" style="width: 98%;" type="text" runat="server" maxlength="100" /></td>
<td class="contentField" style="width:25%">
   Date of Birth of the Member<sup>*</sup>
</td>
<td style="width:25%">
<input id="txtDateOfBirth" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
 <a id="a3" onclick="cal1x.select(document.getElementById('<%=txtDateOfBirth.ClientID%>'),'a3','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="Div3" style="visibility: hidden; position: absolute; background-color:#f8f8ff" ondeactivate='date1()' />

</td>
</tr>
<tr>
<td class="contentField" >
<asp:Label ID="LblEmployer" runat="server"> Age
    </asp:Label> 
</td>
<td >
<input id="txtage" type="text" runat="server" maxlength="3" style="width: 31px" />
&nbsp;&nbsp;<asp:DropDownList ID="DDlage" runat="server" Width="59px">
<asp:ListItem Value="0">Select</asp:ListItem>
<asp:ListItem Value="01">Years</asp:ListItem>
<asp:ListItem Value="02">Months</asp:ListItem>
<asp:ListItem Value="03">Days</asp:ListItem>
</asp:DropDownList>&nbsp; &nbsp;&nbsp; 
<span class="contentField">Sex</span><sup>*</sup>&nbsp;<asp:DropDownList ID="ddlsex" runat="server"
Width="100px">
<asp:ListItem Value="Male">Male</asp:ListItem>
<asp:ListItem Value="Female">Female</asp:ListItem>
<asp:ListItem Value="Transgender">Transgender</asp:ListItem>
</asp:DropDownList>


</td>
<td class="contentField" >
<asp:Label ID="LblEmployee" runat="server">Family Head Name
</asp:Label>
</td>
<td >
<input id="txtEmpName" style="width: 98%;" type="text" runat="server" maxlength="30" /></td>
</tr>
<tr class="contentBack">
<td class="contentField" >
    <asp:Label ID="LblTPAPayer" runat="server" > TPA/Payer <sup>*</sup></asp:Label></td>
<td >
<asp:DropDownList ID="DdlProvider" runat="server" Width="98%" OnSelectedIndexChanged="DdlProvider_SelectedIndexChanged" AutoPostBack="true" >
</asp:DropDownList>
</td>
<td class="contentField">
 <asp:Label ID="LblTPAZone" runat="server" > TPA/Payer Zone<sup>*</sup></asp:Label>
 </td>
<td >
<asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
<asp:DropDownList ID="DDLtpaZone" runat="server" Width="98%" >
</asp:DropDownList>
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
<input id="txtEnrolmentTypeDesc" type="text" runat="server" style="width: 98%;" maxlength="100" readonly=true />
<input id="hidEnrolmentType" type="hidden" runat="server" />
</td>
<%--Karthick Aadhar Card No on 19/01/2015--%>
<td class="contentField">Aadhar Card No ( <font color="red">Optional </font>)</td>
<td style="width: 315px"> <asp:TextBox ID="txtAadharCardNo" runat="server"  MaxLength="12" style="width: 98%;" TextMode="Password" readonly onfocus="this.removeAttribute('readonly');"></asp:TextBox> </td>
</tr>

<tr class="contentBack" style="display:none">
<td class="contentField">Aadhaar Seeding</td>
<td class="content" ><asp:Label ID="lblAadhaarSeeding" runat="server" /> 
<asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
</td>
<td class="contentField">PMJAY Flag</td>
<td class="content"><asp:Label ID="lblPmjayFlag" runat="server" /> 
<input id="hidPmjayFlag" type="hidden" runat="server"/></td>
</tr>

<tr>
<td class="contentField" >
  <asp:Label ID="LblTpaid_H" runat="server">Family Card No</asp:Label></td>
<td >
<input id="txtpolno" runat="server" type="text" style="width: 98%;" maxlength="50" /></td>
<td class="contentField">   
<asp:Label ID="LblTpaid_H1" runat="server">TA URN Number</asp:Label>
</td>
<td >
<input id="txttpaid" style="width: 98%;" type="text" runat="server" maxlength="30" /></td>
</tr>
<tr class="contentBack">
<td class="contentField" >
 <asp:Label ID="LblMembCast" runat="server" >Member Caste/Category</asp:Label>  
</td>
<td >
<asp:DropDownList ID="DdlMembCategory" runat="server"></asp:DropDownList>
</td>
 <td class="contentField">
 <asp:Label ID="LblRelation" runat="server" >Relation with Primary Insured/Main Member</asp:Label> 
</td>
<td >
<asp:DropDownList ID="DdlRelation" runat="server" Width="98%" ></asp:DropDownList>
</td>
</tr>
<tr  runat="server" id="TR_PolicyProduct">
<td class="contentField" >
 Card/Policy Product Type 
</td>
<td >
 <asp:TextBox ID="txtcardtype" runat="server" Width="98%" maxlength="60"></asp:TextBox>
 </td>
<td class="contentField" >
Employee ID
</td>
<td >
<input id="txtEmpID" runat="server" type="text" style="width: 98%;" maxlength="20" /></td>
</tr>
<tr>
<td class="contentField"><asp:Label ID="LblTokenVal" runat="server">Card Issue Date</asp:Label> 
 </td>
<td>
 <input id="txtCardIssueDate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
 <a id="a1" onclick="cal1x.select(document.getElementById('<%=txtCardIssueDate.ClientID%>'),'a1','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg" visible="false"/></a>
 <div id="Div1" style="visibility: hidden; position: absolute; background-color:#f8f8ff" onDeactivate='date1()' />
 </td>
<td class="contentField">
  If Patient Has Child                      
</td>
<td >
  <asp:DropDownList ID="ddlChildYesNo" runat="server">
 <asp:ListItem Text="Yes" Value="Y" Selected="True"></asp:ListItem>
 <asp:ListItem Text="No"  Value="N" ></asp:ListItem>
 </asp:DropDownList>
</td>
</tr>
<tr>
<td class="contentField">Reporting Date to Hospital</td>
<td>
 <input id="txtDateReportingNWH" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
 <a id="anchor121" onclick="cal1x.select(document.getElementById('<%=txtDateReportingNWH.ClientID%>'),'anchor121','dd/MM/yyyy'); return false;" ><img alt="" src="../images/calendar.jpg"/></a>
 <div id="Div2" style="visibility: hidden; position: absolute; background-color:#f8f8ff" onDeactivate='date1()' />
 </td>
<td class="contentField">Marital Status</td>
 <td><asp:DropDownList ID="ddlMaritalStatus" runat="server"></asp:DropDownList></td>
</tr>
<tr>
<td class="contentField">
<asp:Label ID="LblPrmNum" runat="server" Text="Premium paid receipt number" Visible="false"></asp:Label>  
</td>
 <td>
 <asp:TextBox ID="TxtPrmNum" runat="server" style="width: 98%;" maxlength="50" Visible="false"></asp:TextBox>
</td>
<td class="contentField" id="TD_Corporate_lbl" runat="server">     Employer/Corporate   </td>
 <td  id="TD_Corporate_Val" runat="server" > 
 <asp:TextBox ID="txtcorporate"  runat="server" maxlength="50" style="width: 98%;" Visible="false"/>
<ajaxToolkit:AutoCompleteExtender ID="ACECorporate" BehaviorID="ACBCorporate" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCorporate" ServicePath="~/CGHS/CorporateAuto.asmx" TargetControlID="txtcorporate" OnClientItemSelected ="CorporateAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEACECorporate" runat="server"  TargetControlID="txtcorporate" WatermarkText="Enter Employer/Corporate" WatermarkCssClass="watermarked" />
 </td>
</tr>
<tr class="contentBack" id="Tr_Occupation" visible="false" runat="server" >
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
<tr class="contentBack" visible="false" runat="server" id="TR_AnnualIncome">
<td class="contentField" >
Telephone No. (with STD)</td>
<td >
<input id="TxtPhone" type="text" runat="server" style="width: 98%;" maxlength="15" /></td>
<td class="contentField">
  <asp:Label ID="LblMainMemberIncome" runat="server"  Text="Main Member Annual Income" ></asp:Label>   
</td>
<td >
<input id="TxtMainMemIncome" type="text"  runat="server" maxlength="10" style="width: 98%;" /></td>
</tr>
<tr >
<td class="contentField" >
Mobile No.</td>
<td >
<input id="txtmobile" type="text" runat="server" style="width: 98%;" maxlength="15" /></td>
<td class="contentField" >
 Patient IP No.</td>
 <td >
 <input id="TXTIPNum" style="width: 98%;" type="text" runat="server" maxlength="25" /></td>
</tr>
<tr class="contentBack">
<td colspan="4">
<asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
<table style="width:100%">
 <tr id="TR_familyType" runat="server"  visible="false" >
  <td class="contentField" style="width:25%">
   <asp:Label ID="LblFamilyType" runat="server"  >Family Type</asp:Label>
   </td>
  <td style="width:25%">
  <asp:DropDownList ID="DdlFamilyType" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList>
  </td>
  <td class="contentField" style="width:25%">
   Family Card Type</td>
  <td style="width:25%">
  <asp:DropDownList ID="DdlFamilyCardType" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList>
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
<td class="contentField" >
 <asp:Label ID="LblAddress" runat="server" >Address </asp:Label>
</td>
<td>
<textarea id="txtaddr" runat="server" rows="2" style="width: 98%;"  cols="2"></textarea></td>
<td class="contentField" >
E-Mail <asp:RegularExpressionValidator ID="revmailtor1" runat="server" ControlToValidate="txtmail"
ErrorMessage="Enter Correct Mail Format" Font-Size="XX-Small" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
 >Enter Correct Mail Format</asp:RegularExpressionValidator></td>
<td >
<input id="txtmail" runat="server" type="text" style="width: 98%;" maxlength="45" /></td>
</tr>
<tr>
<td colspan="4">
<asp:UpdatePanel ID="UpdatePanel3" UpdateMode="Conditional" runat="server">
 <ContentTemplate>
<table style="width:100%">
<tr  id="TR_Village" runat="server" visible="false">
<td class="contentField" style="width:25%">
 <asp:Label ID="LblVillageH" runat="server">Patient Village </asp:Label>
</td>
<td style="width:25%">
<asp:TextBox ID="TxtVillage" runat="server" Width="98%" MaxLength="50"></asp:TextBox> 
<ajaxToolkit:AutoCompleteExtender ID="ACEVillage" BehaviorID="ACBVillage" runat="server" MinimumPrefixLength="3" ServiceMethod="GetVillage" ServicePath="~/CGHS/VillageAuto.asmx" TargetControlID="TxtVillage" OnClientItemSelected ="VillageAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBEVillage" runat="server"  TargetControlID="TxtVillage" WatermarkText="Enter Village Name" WatermarkCssClass="watermarked" />
</td>
<td class="contentField" style="width:25%" >
<asp:Label ID="LblCity" runat="server" >Patient City/Taluk  </asp:Label>
</td>
<td style="width:25%">
<asp:TextBox ID="CityTB" runat="server" Width="98%" MaxLength="20"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACETaluk" BehaviorID="ACBTaluk" runat="server" MinimumPrefixLength="3" ServiceMethod="GetTaluk" ServicePath="~/CGHS/TalukAuto.asmx" TargetControlID="CityTB" OnClientItemSelected ="TalukAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWETaluk" runat="server"  TargetControlID="CityTB" WatermarkText="Enter Taluk Name" WatermarkCssClass="watermarked" />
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
<td class="contentField" >
 <asp:Label ID="LblPatDistrict" runat="server" >Patient District </asp:Label></td>
<td>
<asp:TextBox ID="TxtDistrict" runat="server" Width="98%" MaxLength="50"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACEDistrict" BehaviorID="ACBDistrict" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx" TargetControlID="TxtDistrict" OnClientItemSelected ="DistrictAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict" runat="server"  TargetControlID="TxtDistrict" WatermarkText="Enter Patient District" WatermarkCssClass="watermarked" />

</td>
<td class="contentField" >
State</td>
<td>
<asp:TextBox ID="TxtState" runat="server" Width="98%" MaxLength="50"></asp:TextBox></td>
</tr>
<tr runat="server" id="TR_Country" >
<td class="contentField" >
<asp:Label ID="LblCountryH" runat="server" >Country </asp:Label>
</td>
<td >
<asp:TextBox ID="CountryTB" runat="server" Width="98%" MaxLength="20"></asp:TextBox></td>
<td class="contentField" >
Postal Code</td>
<td >
<asp:TextBox ID="PostalCodeTB" runat="server" Width="98%" MaxLength="10"></asp:TextBox></td>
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
<tr class="contentBack">
<td class="contentField" >
 Insurance Company </td>
 <td >
 <asp:DropDownList ID="DdlInsComp" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList>
 </td> 
<td class="contentField" >
<asp:Label ID="LblEmployerDistrict" runat="server"  Visible="false">Employer/Cooperative Society District
</asp:Label></td>
<td>
<asp:TextBox ID="TxtEmployerDistrict" runat="server" Width="98%" MaxLength="50" Visible="false"></asp:TextBox>
<ajaxToolkit:AutoCompleteExtender ID="ACEDistrict1" BehaviorID="ACBDistrict1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetDistrict" ServicePath="~/CGHS/DistrictAuto.asmx" TargetControlID="TxtEmployerDistrict" OnClientItemSelected ="DistrictAutoSelected" > </ajaxToolkit:AutoCompleteExtender>
<ajaxToolkit:TextBoxWatermarkExtender ID="TBWEDistrict1" runat="server"  TargetControlID="TxtEmployerDistrict" WatermarkText="Enter Cooperative Society District" WatermarkCssClass="watermarked" />
</td>
</tr>


    <tr class="contentBack">
<td class="contentField" >
 Patient Orgin </td>
 <td >
 <asp:TextBox ID="txtpatientOrgin" runat="server" Width="98%" MaxLength="50" Visible="true"></asp:TextBox>
 </td> 

</tr>


<tr>
<td colspan="4" class="gridheader" >Referrer Details</td>
</tr>
<tr>
<td class="contentField">Referrer Type</td>
<td ><asp:DropDownList ID="ddlReferrer" runat="server" Width="98%" ></asp:DropDownList></td>
<td class="contentField">Date of Referal</td>
<td><input id="txtreferaldate" runat="server" style="width: 121px" type="text" enableviewstate="true" maxlength="10" />
 <a id="a5" onclick="cal1x.select(document.getElementById('<%=txtreferaldate.ClientID%>'),'a5','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="Div5" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" onDeactivate='date1()' /> 
 </td>
</tr>
<tr>
<td class="contentField">Attendee Name</td>
<td><asp:TextBox ID="txtAttendeeName" runat="server" Width="98%" MaxLength="30" ></asp:TextBox></td>
<td class="contentField">Referal ID</td>
<td><asp:TextBox ID="TxtReferalId" runat="server" Width="98%" MaxLength="30"/></td>
</tr>
<tr>
<td class="contentField">Referred Hospital</td>
<td><asp:TextBox ID="txtReferredHospital" runat="server" Width="98%" MaxLength="30"></asp:TextBox></td>
<td class="contentField">Patient village</td>
<td><asp:TextBox ID="txtPatinetHCvillage" runat="server" Width="98%" MaxLength="30" ></asp:TextBox></td>
</tr>

<tr>
<td class="contentField">Referal Remarks</td>
<td><asp:TextBox ID="txtReferrerRemarks" runat="server" Width="98%" MaxLength="500" TextMode="MultiLine"></asp:TextBox></td>
<td></td>
<td></td>
</tr>
<tr>
 <td class="gridheader" colspan="4" >
 Patient Medical Details 
 </td>
</tr>
<tr class="contentBack">
<td class="contentField">
    Chief Complaints/Admission Ailment<sup>*</sup>
</td>
<td >
<input id="txtailment" runat="server" style="width:98%;" type="text" maxlength="200" />
</td>
<td class="contentField">
     Patient Injury Category <sup>*</sup>
</td>

<td style="width:25%" >
  <asp:DropDownList ID="ddlinjurycategory" runat="server" Width="98%" CssClass="content">
      <asp:ListItem Value="0">Select</asp:ListItem>
<asp:ListItem Value="1">RED</asp:ListItem>
<asp:ListItem Value="2">YELLOW</asp:ListItem>
<asp:ListItem Value="3">GREEN</asp:ListItem>
 </asp:DropDownList>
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
 <input id="txtdofpail" runat="server" type="text" style="width:98%" maxlength="200" />
</td>
</tr>
<tr>
<td class="contentField">
    Past History of Present Ailment
</td>
<td colspan="3">
 <input id="txtehistory" runat="server" type="text" style="width:98%" maxlength="200" />
</td>
</tr>
<tr class="contentBack" id="TR_RelevantClinical" runat="server" >
<td class="contentField">
Relevant Clinical Findings
</td>
<td colspan="3">
 <input id="txtcfinding" runat="server" type="text" style="width:98%" maxlength="200" />
</td>
</tr>
<tr id="TR_PEDComplication" runat="server" >
 <td class="contentField">
 Whether Present Ailment is a Complication of any Chronic/
 Pre-Existing Disease/ Operation
 </td>
 <td colspan="3">
 <asp:RadioButtonList ID="rbPredis" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem >No</asp:ListItem>
 <asp:ListItem Selected="True" >Not Mentioned</asp:ListItem>
 </asp:RadioButtonList> 
 <asp:TextBox ID="TxtComplication" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server"
 TargetControlID="TxtComplication"
 WatermarkText="If Yes, Since When and Remarks"
 WatermarkCssClass="watermarked" />
 </td>
 </tr>
<tr id="TR_Causes" runat="server" >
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
 Diagnosis<sup>*</sup>
 </td>
 <td><asp:Label runat="server" ID="LblIcd_H" >ICD Code</asp:Label></td>
</tr>
<tr>
<td colspan="3" >
 <asp:TextBox ID="txtpdiagnosis1" runat="server" Rows="3" TextMode="MultiLine" Width="98%" MaxLength="200"></asp:TextBox>
</td>
<td><asp:TextBox ID="TxtICD1" runat="server" MaxLength="15" Width="95%"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="AutoCompleteBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="TxtICD1" OnClientItemSelected ="ICDSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server"
 TargetControlID="TxtICD1" WatermarkText="Enter ICD code" WatermarkCssClass="watermarked" /> </td>
</tr>
<tr class="gridheader" id="TR_Diff1" runat="server">
 <td colspan="3">
 Differential Diagnosis
 </td>
 <td>ICD Code</td>
</tr>
<tr id="TR_Diff2" runat="server">
<td colspan="3">
<asp:TextBox ID="txtpdiagnosis2" runat="server" Rows="3" TextMode="MultiLine" Width="98%" MaxLength="200"></asp:TextBox>
</td>
<td><asp:TextBox ID="TxtICD2" runat="server" MaxLength="15" Width="95%"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender3" BehaviorID="AutoCompleteBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetICD" ServicePath="~/hComm/ICDAuto.asmx" TargetControlID="TxtICD2" OnClientItemSelected ="ICDSelected" > </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender7" runat="server"
 TargetControlID="TxtICD2" WatermarkText="Enter ICD code" WatermarkCssClass="watermarked" /> </td>
</tr>
<tr class="gridheader">
 <td colspan="3" >
 Plan of Treatment<sup>*</sup>
 </td>
 <td><asp:Label runat="server" ID="LblIcd_H1" >ICD 10 PCS Code</asp:Label></td>
</tr>
<tr>
<td class="contentField" >Treatment Type</td>
<td colspan="3">
<asp:RadioButtonList ID="rbtnTreatementType" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem Selected="True" Value="M">Medical Management</asp:ListItem>
 <asp:ListItem Value="S">Surgical Management</asp:ListItem>
 </asp:RadioButtonList>
</td>
</tr>
<tr class="contentBack">
<td class="contentField">
 Investigations
</td>
<td colspan="2">
<input id="txtinvest" runat="server" style="width:98%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT1" runat="server" MaxLength="15" Width="95%"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender5" BehaviorID="AutoCompleteBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT1" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server"
 TargetControlID="TxtCPT1" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr >
<td class="contentField">
 Intensive Care
</td>
<td colspan="2">
<input id="txtintensive" runat="server" style="width:98%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT2" runat="server" MaxLength="15" Width="95%"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender6" BehaviorID="AutoCompleteBehavior6" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT2" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server"
 TargetControlID="TxtCPT2" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="watermarked" /> </td>
</tr>
<tr class="contentBack">
<td class="contentField">
 Medical Management
</td>
<td colspan="2">
<input id="txtmedical" runat="server" style="width:98%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT3" runat="server" MaxLength="15" Width="95%"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender7" BehaviorID="AutoCompleteBehavior7" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT3" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender8" runat="server"
 TargetControlID="TxtCPT3" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr>
<td class="contentField">
 Surgical Management
</td>
<td colspan="2">
<input id="txtsmanage" runat="server" style="width:98%;" type="text" maxlength="200" />
</td>
<td> <asp:TextBox ID="TxtCPT4" runat="server" MaxLength="15" Width="95%"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender8" BehaviorID="AutoCompleteBehavior8" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT4" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender9" runat="server"
 TargetControlID="TxtCPT4" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr class="contentBack">
<td class="contentField">
 Other Treatments
</td>
<td colspan="2">
<input id="txtprothers" runat="server" style="width:98%;" type="text" maxlength="200" />
</td>
<td><asp:TextBox ID="TxtCPT5" runat="server" MaxLength="15" Width="95%"></asp:TextBox> 
 <ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender9" BehaviorID="AutoCompleteBehavior9" runat="server" MinimumPrefixLength="3" ServiceMethod="GetCPT" ServicePath="~/hComm/CPTAuto.asmx" TargetControlID="TxtCPT5" OnClientItemSelected ="ICDSelected"> </ajaxToolkit:AutoCompleteExtender>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender10" runat="server"
 TargetControlID="TxtCPT5" WatermarkText="Enter ICD PCS Description " WatermarkCssClass="watermarked" /></td>
</tr>
<tr id="TR_TypeOfAnesthesia" runat="server" >
<td class="contentField">If surgery, type of Anesthesia
</td>
<td colspan="3"> 
    <asp:CheckBoxList ID="CBLAnesthesiaType" runat="server" RepeatDirection="Horizontal">
    </asp:CheckBoxList>
</td>
</tr>
<tr  id="TR_ClinicalFindings" runat="server" >
<td colspan="4" >
 <div class="gridheader">Clinical Findings </div>
 <table style="width:100%">
 <tr class="contentField">
 <td> B.P. </td>
 <td>Pulse </td>
  <td>C.V.S.</td>
  <td> P.A.</td>
   
 </tr>
 <tr>
 <td style="width:16%" >
 <asp:TextBox ID="txtBP" runat="server" MaxLength="15" style="width:95%" ></asp:TextBox> </td>
 <td style="width:16%" class="contentField">  
 <asp:TextBox ID="Txtpulse" runat="server" MaxLength="15" style="width:95%" ></asp:TextBox></td>
 <td style="width:16%" >
 <asp:TextBox ID="txtCVS" runat="server" MaxLength="15" style="width:95%" ></asp:TextBox></td>
 <td style="width:16%" >
<asp:TextBox ID="txtPA" runat="server" MaxLength="15" style="width:95%" ></asp:TextBox></td>
 
 </tr>
<tr class="contentField">
<td> R.S.</td>
    <td >CNS</td>
<td> Temperature</td>
<td></td>
</tr>
<tr>
<td >
 <asp:TextBox ID="txtRS" runat="server" MaxLength="15" style="width:95%" ></asp:TextBox></td>
 <td >
 <asp:TextBox ID="TxtCNS" runat="server" MaxLength="100" style="width:95%" ></asp:TextBox></td>
<td> <asp:TextBox ID="txtTemperature" runat="server" MaxLength="100" style="width:95%" ></asp:TextBox></td>
<td ></td>
</tr>
 </table>
 </td>
 </tr>
<tr id="TR_PEDTable" runat="server">
<td colspan="4" >
 <table style="width:100%">
 
            
 <tr class="gridheader">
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
 <asp:TextBox ID="txtHT" runat="server" MaxLength="300" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server"
 TargetControlID="txtHT"
 WatermarkText="If Yes, Since When and Remarks"
 WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr>
 <td class="contentField" >
  Diabetes</td>
 <td >
 <asp:RadioButtonList ID="rbDiabetic" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtDiabetic" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="txtDiabetic" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="watermarked" />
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
 <asp:TextBox ID="txtHeart" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="txtHeart" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="watermarked" />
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
 <asp:TextBox ID="txtcopd" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender16" runat="server" TargetControlID="txtcopd" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="watermarked" />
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
 <asp:TextBox ID="txtstd" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server" TargetControlID="txtstd" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr>
 <td class="contentField" >
  Asthama</td>
 <td >
 <asp:RadioButtonList ID="rbAsthama" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 <asp:ListItem Selected="True">Not Mentioned</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td colspan="2" >
 <asp:TextBox ID="txtAsthama" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="txtAsthama" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="watermarked" />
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
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender25" runat="server" TargetControlID="TxtEpilepsy" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="watermarked" />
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
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender23" runat="server" TargetControlID="TxtCancer" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="watermarked" />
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
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender24" runat="server" TargetControlID="TxtArthritis" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 <tr class="contentBack">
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
 <tr>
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
 <asp:TextBox ID="txtDiseases" runat="server" MaxLength="185" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server" TargetControlID="txtDiseases" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 
 <tr  class="gridheader">
 <td colspan="2">Alcohol and Smoking Information</td>
 <td colspan="2"> Since When & Remarks</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Alcohol/Drugs Intoxication
 </td>
 <td >
 <asp:RadioButtonList ID="rbDrugsIntox" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem>No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td colspan="2" >
 <asp:TextBox ID="txtAlcoholDrug" runat="server" MaxLength="195" Width="98%"></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtAlcoholDrug" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="watermarked" />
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
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="TxtSmoking" WatermarkText="If Yes, Since When and Remarks" WatermarkCssClass="watermarked" />
 </td>
 </tr>
 </table>
 </td>
 </tr>
 <tr id="TRMAT0" runat="server">
 <td class="gridheader" colspan="4">
 Maternity Details</td>
 </tr> 
 <tr class="contentBack" id="TRMAT1" runat="server">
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
 <tr id="TRMAT2" runat="server">
 <td class="contentField" >
 LMP [dd/mm/yyyy]</td>
 <td >
 <input id="txtlmp" runat="server" readonly="readonly" maxlength="10" type="text" />
<a id="anchor4x" onclick="cal2x.select(document.getElementById('<%=txtlmp.ClientID%>'),'anchor4x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
     <div id="testdiv2" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" />
</td>
 <td class="contentField" >
 EDD [dd/mm/yyyy]</td>
 <td >
 <input id="txtedd" runat="server" readonly="readonly" maxlength="10" type="text" />
<a id="anchor5x" onclick="cal2x.select(document.getElementById('<%=txtedd.ClientID%>'),'anchor5x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
</td>
 </tr>
 <tr class="contentBack" id="TRMAT3" runat="server">
 <td class="contentField" >
Expected Delivery Mode</td>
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
 In case of Accident/ Injury</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Cause of Injury</td>
 <td >
 <textarea id="txtinjuri" runat="server" rows="4" cols="2" style="width:98%"></textarea></td>
 <td class="contentField" >
 Date of Accident [dd/mm/yyyy]
 </td>
 <td >
 <asp:TextBox ID="txtinjurydate" MaxLength="10"  ReadOnly="true"  runat="server"></asp:TextBox>
 <a id="anchor3x" onclick="cal3x.select(document.getElementById('<%=txtinjurydate.ClientID%>'),'anchor3x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
     <div id="testdiv3" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" />
  </td>
 </tr>
 <tr>
 <td class="contentField" >
 MLC/Non-MLC </td>
 <td >
<asp:RadioButtonList ID="RBMLC" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>MLC</asp:ListItem>
 <asp:ListItem>Non MLC</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 <td class="contentField" >
 F.I.R/M.L.C/Non-MLC/Doc Certificate </td>
 <td >
<asp:RadioButtonList ID="rbDocCer" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem>Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList>
 
 </td>
 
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
<input id="txtFromDate" runat="server" style="width:70px" readonly="readonly" type="text" enableviewstate="true" maxlength="10"/><a id="anchor1x" onclick="cal1x.select(document.getElementById('<%=txtFromDate.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a><div id="testdiv1" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" ondeactivate='date1()'></div> <asp:DropDownList id="ddlhour" runat="server" CssClass="content" >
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
 </asp:DropDownList><asp:TextBox ID="TxtMin" MaxLength="2" Text="0" runat="server" onkeypress="return isNumberKey(event)" CssClass="content" ></asp:TextBox><asp:DropDownList id="ddlampm" runat="server" CssClass="content">
 <asp:ListItem>AM</asp:ListItem>
 <asp:ListItem>PM</asp:ListItem>
 </asp:DropDownList><ajaxToolkit:NumericUpDownExtender ID="NUD1" runat="server" Step="1" TargetControlID="TxtMin" Minimum="0" Maximum="59" Width="39" Tag="1" /> 
 </td>
<td class="contentField">
Expected Discharge Date<sup>*</sup>
</td>
<td>
<input id="txtToDate" runat="server" style="width: 121px" readonly="readonly" type="text" onchange='date1()' enableviewstate="true" maxlength="10" />
<a id="anchor2x" onclick="cal1x.select(document.getElementById('<%=txtToDate.ClientID%>'),'anchor2x','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
</td>
</tr>
<tr>
    <td class="contentField">FollowUp Date</td>
    <td>
    <input id="txtFollowUpDate" runat="server" style="width: 121px" readonly="readonly" type="text" onchange='date1()' enableviewstate="true" maxlength="10" />
    <a id="anchorFollowup" onclick="cal1x.select(document.getElementById('<%=txtFollowUpDate.ClientID%>'),'anchorFollowup','dd/MM/yyyy'); return false;"><img alt="Calendar" src="../images/calendar.jpg"/></a>
    </td>
    <td></td>
    <td></td>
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
 <td class="contentField">
     First Submission Time</td>
 <td >
     <asp:Label ID="lblFirstSubmitTime" runat="server"></asp:Label></td>
 <td class="contentField">
 Request Type <sup>*</sup>
 </td>
 <td ><asp:HiddenField ID="hidHospRequest" runat="server" />
  <asp:DropDownList ID="RadioButtonList1" runat="server" Width="98%" CssClass="content">
 </asp:DropDownList> 
 </td>
 </tr>

 <tr class="contentBack">
 <td class="contentField">
Expected Date of Surgery</td>
 <td><input id="txtExpectedDateSurgery" runat="server" style="width: 121px" type="text" readonly="readonly" enableviewstate="true" maxlength="10" disabled="disabled"/>
 <a id="a4" onclick="cal1x.select(document.getElementById('<%=txtExpectedDateSurgery.ClientID%>'),'anchor1x','dd/MM/yyyy'); return false;"><img alt="" src="../images/calendar.jpg"/></a>
 <div id="Div4" style="VISIBILITY: hidden; POSITION: absolute; background-color:#f8f8ff" onDeactivate='date1()' /></td>
 <td class="contentField">Duration of stay in ICU (Days) </td>
 <td ><input id="txtICUStay" type="text" runat="server" style="width:98%" maxlength="5" /></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
Duration of Stay in Room (Days) 
 </td>
 <td >
 <input id="txtRoomStay" type="text" runat="server" style="width:98%" maxlength="5" />
 </td>
 <td class="contentField" >
 Total Duration of Stay (Days)
  </td>
 <td >
 <input id="txtdurstay" type="text" runat="server" style="width:98%" maxlength="20" />
 </td>
 </tr>
 <tr id="TR_DutyDrChg" runat="server"><td class="contentField" >
  Duty Doctor Charges</td>
 <td >
 <input id="Txtdutydoctor" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 <td class="contentField" >
 Nursing Charges</td>
 <td >
 <input id="Txtnursingcharges" type="text" runat="server" style="width:98%" maxlength="10" />
 </td>
  
 </tr>
 <tr class="contentBack" id="Tr_RoomChg" runat="server">
 <td class="contentField" >
 <asp:Label ID="LblRoomCharge_H" runat="server" > Room Charges/Day<sup>*</sup></asp:Label>
 Consultation Charges
 </td>
 <td >
 <input id="txtrrent" type="text" runat="server" style="width: 98%" maxlength="10" />
 <input id="txtdfee" type="text" runat="server" style="width:98%" maxlength="10" />
 </td>
<td class="contentField" >
 ICU Charges/Day</td>
 <td >
 <input id="txticucharge" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 </tr>
   <tr id="TR_medicineChg" runat="server">
 <td class="contentField" >
 Medicine Charges</td>
 <td >
 <input id="txtmedicine" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 <td class="contentField" >
 Investigation Charges</td>
 <td >
 <input id="txticharge" type="text" runat="server" style="width:98%" maxlength="10" />
 </td>
 </tr>
 <tr class="contentBack" id="TR_SurgeonChg" runat="server">
 <td class="contentField">
 Surgeon Charges</td>
 <td >
 <input id="TxtSurgeonCharges" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 <td class="contentField" >
 Assistant Surgeon Charges</td>
 <td >
 <input id="TxtAsstSurgeon" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 </tr>
 <tr id="TR_AnethesiaChg" runat="server">
 <td class="contentField" >
Anesthesia Charges</td>
 <td >
 <input id="TxtAnesthesia" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 <td class="contentField" >
 OT Charges</td>
 <td >
 <input id="txtexpen" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 </tr>
 <tr  class="contentBack" id="TR_ImplantName" runat='server'>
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
 <tr id="TR_ConSumeChg" runat="server">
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
 <tr class="contentBack" id="TR_BedSideChg" runat="server">
 <td class="contentField" >
 BedSide Procedure Charges</td>
 <td >
 <input id="TxtBedsidecharges" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 <td class="contentField" >
 Other Charges</td>
 <td >
 <input id="txtothers" type="text" runat="server" style="width:98%" maxlength="10" /></td>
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
 <asp:TextBox ID="TxtDocName" runat="server" Width="98%" MaxLength="30"></asp:TextBox></td>
         <td style="width:25%;"><asp:DropDownList ID="ddlDocDesign" runat="server" Width="98%"></asp:DropDownList>
         </td>
         <td style="width:25%;">
 <input id="txtregno" type="text" runat="server" style="width:98%" maxlength="20" /></td>
         <td style="width:25%;">
             <input id="txtdphone" type="text" runat="server" style="width:98%" maxlength="15" /></td>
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
     <td class="bluecontentbold"  colspan="4">
     <table style="width: 100%">
                            <tr class="gridheader">
                                 <td class="contentField" style="width: 50%">
                                    <asp:Label runat="server" ID="Label1"> Treatment/Procedure Code & Package</asp:Label></td>
                                <td class="contentField" style="width: 10%">Package Cost</td>
                                <%--<td class="contentField" style="width: 10%">No of days</td>--%>
                                <td class="contentField" style="width: 10%">Count</td>
                                <td class="contentField" style="width: 10%">Package Sub Total</td>
                                <td></td>
                            </tr>

 <tr>
 <td class="contentField" >
 <asp:Label runat="server" ID="LblPackageH1" Visible="false"> Treatment/Procedure Code & Package 1</asp:Label>
 <asp:TextBox ID="TxtPackage" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRate" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage_Count" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
				 <asp:TextBox runat="server" ID="lblPackage_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="Lb1" runat="server" OnClientClick="showpre('TR_Package2'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtPackage" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<%--<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="PackagerateAuto.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>--%>
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate" />
<input type="hidden" runat="server" id="TxtHidRebind" />
<input type="hidden" runat="server" id="TxtHisMandatory" />
<input type="hidden" runat="server"  id="hidIsCommitApp" />
<input type="hidden" runat="server"  id="hidpack1" />
<input type="hidden" runat="server"  id="hidPackage_NoofStay" />
 <input type="hidden" runat="server"  id="hidPackage_NoofStay_Count" />
 <input type="hidden" runat="server"  id="txtHidstay" />

                     
 </td>
 </tr>

 <tr class="contentBack" id="TR_Package2">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage1" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat1" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage1_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage1_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="showpre('TR_Package3'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server" TargetControlID="TxtPackage1" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender4" BehaviorID="PackageBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage1" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate1" />
<input type="hidden" runat="server" id="TxtHidRebind1" />
<input type="hidden" runat="server"  id="hidpack2" />
<input type="hidden" runat="server"  id="hidPackage1_NoofStay" />
    <input type="hidden" runat="server"  id="hidPackage1_NoofStay_Count" />
<input type="hidden" runat="server"  id="txtHidstay1" />


 </td>
 </tr>
 <tr id="TR_Package3">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage2" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat2" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage2_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage2_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton2" runat="server" OnClientClick="showpre('TR_Package4'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender20" runat="server" TargetControlID="TxtPackage2" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender10" BehaviorID="PackageBehavior3" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage2" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate2" />
<input type="hidden" runat="server" id="TxtHidRebind2" />
<input type="hidden" runat="server"  id="hidpack3" />
     <input type="hidden" runat="server"  id="hidPackage2_NoofStay" />
    <input type="hidden" runat="server"  id="hidPackage2_NoofStay_Count" />
 <input type="hidden" runat="server"  id="txtHidstay2" />
 </td>
 </tr>
 <tr class="contentBack" id="TR_Package4">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage3" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat3" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage3_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage3_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton3" runat="server" OnClientClick="showpre('TR_Package5'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender21" runat="server" TargetControlID="TxtPackage3" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender11" BehaviorID="PackageBehavior4" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage3" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate3" />
<input type="hidden" runat="server" id="TxtHidRebind3" />
<input type="hidden" runat="server"  id="hidpack4" />
     <input type="hidden" runat="server"  id="hidPackage3_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage3_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay3" />
 </td>
 </tr>

 <tr class="contentBack" id="TR_Package5">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage4" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat4" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage4_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage4_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton4" runat="server" OnClientClick="showpre('TR_Package6'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender22" runat="server" TargetControlID="TxtPackage4" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender12" BehaviorID="PackageBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage4" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate4" />
<input type="hidden" runat="server" id="TxtHidRebind4" />
<input type="hidden" runat="server"  id="hidpack5" />
     <input type="hidden" runat="server"  id="hidPackage4_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage4_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay4" />
 </td>
 </tr>



 <tr class="contentBack" id="TR_Package6">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage5" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat5" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage5_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage5_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton5" runat="server" OnClientClick="showpre('TR_Package7'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="TxtPackage5" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender13" BehaviorID="PackageBehavior6" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage5" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate5" />
<input type="hidden" runat="server" id="TxtHidRebind5" />
<input type="hidden" runat="server"  id="hidpack6" />
     <input type="hidden" runat="server"  id="hidPackage5_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage5_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay5" />
 </td>
 </tr>

         <tr class="contentBack" id="TR_Package7">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage6" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat6" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage6_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage6_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton6" runat="server" OnClientClick="showpre('TR_Package8'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender28" runat="server" TargetControlID="TxtPackage6" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender14" BehaviorID="PackageBehavior7" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage6" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate6" />
<input type="hidden" runat="server" id="TxtHidRebind6" />
<input type="hidden" runat="server"  id="hidpack7" />
     <input type="hidden" runat="server"  id="hidPackage6_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage6_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay6" />
 </td>
 </tr>

 <tr class="contentBack" id="TR_Package8">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage7" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat7" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage7_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage7_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton7" runat="server" OnClientClick="showpre('TR_Package9'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender29" runat="server" TargetControlID="TxtPackage7" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender15" BehaviorID="PackageBehavior8" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage7" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate7" />
<input type="hidden" runat="server" id="TxtHidRebind7" />
<input type="hidden" runat="server"  id="hidpack8" />
     <input type="hidden" runat="server"  id="hidPackage7_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage7_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay7" />
 </td>
 </tr>

 <tr class="contentBack" id="TR_Package9">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage8" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat8" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage8_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage8_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton8" runat="server" OnClientClick="showpre('TR_Package10'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender30" runat="server" TargetControlID="TxtPackage8" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender16" BehaviorID="PackageBehavior9" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage8" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate8" />
<input type="hidden" runat="server" id="TxtHidRebind8" />
<input type="hidden" runat="server"  id="hidpack9" />
     <input type="hidden" runat="server"  id="hidPackage8_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage8_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay8" />
 </td>
 </tr>

 <tr class="contentBack" id="TR_Package10">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage9" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat9" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage9_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage9_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton9" runat="server" OnClientClick="showpre('TR_Package11'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender31" runat="server" TargetControlID="TxtPackage9" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender17" BehaviorID="PackageBehavior10" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage9" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate9" />
<input type="hidden" runat="server" id="TxtHidRebind9" />
<input type="hidden" runat="server"  id="hidpack10" />
     <input type="hidden" runat="server"  id="hidPackage9_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage9_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay9" />
 </td>
 </tr>

 <tr class="contentBack" id="TR_Package11">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage10" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat10" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage10_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage10_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton10" runat="server" OnClientClick="showpre('TR_Package12'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender32" runat="server" TargetControlID="TxtPackage10" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender18" BehaviorID="PackageBehavior11" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage10" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate10" />
<input type="hidden" runat="server" id="TxtHidRebind10" />
<input type="hidden" runat="server"  id="hidpack11" />
     <input type="hidden" runat="server"  id="hidPackage10_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage10_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay10" />
 </td>
 </tr>

 <tr class="contentBack" id="TR_Package12">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage11" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat11" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage11_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage11_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton11" runat="server" OnClientClick="showpre('TR_Package13'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender33" runat="server" TargetControlID="TxtPackage11" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender19" BehaviorID="PackageBehavior12" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage11" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate11" />
<input type="hidden" runat="server" id="TxtHidRebind11" />
<input type="hidden" runat="server"  id="hidpack12" />
     <input type="hidden" runat="server"  id="hidPackage11_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage11_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay11" />
 </td>
 </tr>

 <tr class="contentBack" id="TR_Package13">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage12" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat12" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage12_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage12_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton12" runat="server" OnClientClick="showpre('TR_Package14'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender34" runat="server" TargetControlID="TxtPackage12" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender20" BehaviorID="PackageBehavior13" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage12" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate12" />
<input type="hidden" runat="server" id="TxtHidRebind12" />
<input type="hidden" runat="server"  id="hidpack13" />
     <input type="hidden" runat="server"  id="hidPackage12_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage12_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay12" />
 </td>
 </tr>


<tr class="contentBack" id="TR_Package14">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage13" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat13" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage13_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage13_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton13" runat="server" OnClientClick="showpre('TR_Package15'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender35" runat="server" TargetControlID="TxtPackage13" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender21" BehaviorID="PackageBehavior14" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage13" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate13" />
<input type="hidden" runat="server" id="TxtHidRebind13" />
<input type="hidden" runat="server"  id="hidpack14" />
     <input type="hidden" runat="server"  id="hidPackage13_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage13_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay13" />
 </td>
 </tr>


<tr class="contentBack" id="TR_Package15">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage14" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat14" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage14_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage14_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton14" runat="server" OnClientClick="showpre('TR_Package16'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender36" runat="server" TargetControlID="TxtPackage14" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender22" BehaviorID="PackageBehavior15" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage14" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate14" />
<input type="hidden" runat="server" id="TxtHidRebind14" />
<input type="hidden" runat="server"  id="hidpack15" />
     <input type="hidden" runat="server"  id="hidPackage14_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage14_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay14" />
 </td>
 </tr>



 <tr class="contentBack" id="TR_Package16">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage15" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat15" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage15_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage15_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton15" runat="server" OnClientClick="showpre('TR_Package17'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender37" runat="server" TargetControlID="TxtPackage15" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender23" BehaviorID="PackageBehavior16" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage15" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate15" />
<input type="hidden" runat="server" id="TxtHidRebind15" />
<input type="hidden" runat="server"  id="hidpack16" />
     <input type="hidden" runat="server"  id="hidPackage15_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage15_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay15" />
 </td>
 </tr>

 <tr class="contentBack" id="TR_Package17">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage16" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat16" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage16_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage16_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton16" runat="server" OnClientClick="showpre('TR_Package18'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender38" runat="server" TargetControlID="TxtPackage16" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender24" BehaviorID="PackageBehavior17" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage16" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate16" />
<input type="hidden" runat="server" id="TxtHidRebind16" />
<input type="hidden" runat="server"  id="hidpack17" />
     <input type="hidden" runat="server"  id="hidPackage16_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage16_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay16" />
 </td>
 </tr>

<tr class="contentBack" id="TR_Package18">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage17" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat17" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage17_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage17_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton17" runat="server" OnClientClick="showpre('TR_Package19'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender39" runat="server" TargetControlID="TxtPackage17" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender25" BehaviorID="PackageBehavior18" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage17" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate17" />
<input type="hidden" runat="server" id="TxtHidRebind17" />
<input type="hidden" runat="server"  id="hidpack18" />
     <input type="hidden" runat="server"  id="hidPackage17_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage17_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay17" />
 </td>
 </tr>

 <tr class="contentBack" id="TR_Package19">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage18" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat18" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage18_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage18_SubTotal" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton18" runat="server" OnClientClick="showpre('TR_Package20'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender40" runat="server" TargetControlID="TxtPackage18" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender26" BehaviorID="PackageBehavior19" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage18" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate18" />
<input type="hidden" runat="server" id="TxtHidRebind18" />
<input type="hidden" runat="server"  id="hidpack19" />
     <input type="hidden" runat="server"  id="hidPackage18_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage18_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay18" />
 </td>
 </tr>




 <tr class="contentBack" id="TR_Package20">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage19" runat="server" style="width:98%" onDrop="blur();return false;"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat19" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage19_Count" runat="server" Style="width: 100px"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage19_SubTotal" Text="" ></asp:TextBox></td><td>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender41" runat="server" TargetControlID="TxtPackage19" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender27" BehaviorID="PackageBehavior20" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage19" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate19" />
<input type="hidden" runat="server" id="TxtHidRebind19" />
<input type="hidden" runat="server"  id="hidpack20" />
     <input type="hidden" runat="server"  id="hidPackage19_NoofStay" />
     <input type="hidden" runat="server"  id="hidPackage19_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay19" />
 </td>
 </tr>

 

</table>
</td>
</tr>

<tr id="TR_UploadAppFile" style="display:none;width:100%;" runat="server">
<td class="contentField" ><asp:Label ID="lblCommteApp"  runat="server" >Upload Commite Approved File<sup>*</sup></asp:Label></td>
<td colspan="3"><asp:FileUpload ID="FileCommte" runat="server" /> 
<asp:LinkButton ID="lnkCommteAppFile" runat="server"  OnClick="lnkCommteAppFile_Click"></asp:LinkButton>
<asp:HiddenField ID="hidUploadAppFile" runat="server" Value="0"/>
<asp:HiddenField ID="hidUploadAppFileVAL" runat="server" Value="0"/>
</td>
  </tr>
 <tr class="contentBack" valign="top" >
 <td class="contentField" >
 Treatment Cost<span style="color: red">*<asp:RegularExpressionValidator ID="revrrent"
 runat="server" ControlToValidate="txttcost" ErrorMessage="Enter Rent In Numbers"
 Font-Size="XX-Small" ValidationExpression="^[0-9]*$">Enter Numbers
 </asp:RegularExpressionValidator></span></td>
 <td >
 <input id="txttcost" readonly="true" onkeyup="return validate(this)" onblur="return validate(this)"  type="text" runat="server" style="width:98%" maxlength="15" />
 <input id="txtTotalAppAmt" type="hidden" runat="server" style="width:98%"/><input id="hidtcost" type="hidden" runat="server" style="width:98%"/></td>
 <td class="contentField" >
 Cost (In Words)</td>
 <td >
 <asp:TextBox ID="Txttcostwords" runat="server" Width="98%" EnableViewState="true" MaxLength="200" ReadOnly="true"></asp:TextBox>
 <input type="hidden" runat="server" id="HidCostWords" />
 </td>
 </tr>
 <tr>
 <td class="contentField" >
 High Risk Consent Remarks</td>
 <td colspan="3">
 <textarea id="txtcasheet" style="width:98%;" runat="server" rows="5" cols="4"></textarea></td>
 </tr>
  <tr>
 <td class="contentField" >
 Counseling Doctor Remarks</td>
 <td colspan="3">
 <textarea id="txtCounselingRemarks" style="width:98%;" runat="server" rows="5" cols="4" maxlength="500"></textarea></td>
 </tr>
 <tr>
 <td class="contentField" >
 Earlier Related Preauth Ref. No.</td>
 <td colspan="2">
 <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
<ContentTemplate>
     <asp:TextBox ID="txtRelatedRefNo" runat="server" MaxLength="30" Width="98%"></asp:TextBox>
     </ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnRelRefAdd" />
</Triggers>
</asp:UpdatePanel>
 </td>
  <td>
    <asp:Button ID="btnRelRefAdd" runat="server" Text="Add" CssClass="formbutton" Width="100px" OnClientClick ="return validateRelatedRenNo();" OnClick="btnRelRefAdd_Click"/>
 </td>
 </tr>
<tr>
<td >

</td>
<td colspan="2">
<asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<asp:GridView RowStyle-CssClass="content" ID="GV_RelRefNo" runat="server" Width="100%" HeaderStyle-CssClass="gridheader" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" 
CaptionAlign="Left"  Visible="false" OnRowDeleting="GV_RelRefNo_RowDeleting" OnRowCommand="GV_RelRefNo_RowCommand" OnRowDataBound="GV_RelRefNo_RowDataBound"> 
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
<td ></td>
</tr> 
   
    <tr class="gridheader" id="trhispatientdetails" runat="server" visible="false">
        <td colspan="4" style="height: 22px">
            HIS Aplication Patient Details
        </td>       
    </tr> 
    <tr  id="trhispatientdetailsgrid" runat="server" visible="false">
        <td colspan="4" >
 <asp:UpdatePanel ID="updpnlhispatientdetails" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<asp:GridView RowStyle-CssClass="content" ID="grid_hispatientdetails" runat="server" Width="100%" HeaderStyle-CssClass="gridheader" AutoGenerateColumns="False" AllowSorting="True" HorizontalAlign="Left" 
CaptionAlign="Left" > 
<Columns>
<asp:BoundField DataField="serialno" HeaderText="S No." ></asp:BoundField>
<asp:BoundField DataField="lab_result" HeaderText="Lab Result" ></asp:BoundField>
<asp:BoundField DataField="radiology_result" HeaderText="Radiology Result" ></asp:BoundField>
<asp:BoundField DataField="investigation_result" HeaderText="Investigation Result" ></asp:BoundField>
<asp:BoundField DataField="other_uploads" HeaderText="Other Uploads"></asp:BoundField>
<asp:BoundField DataField="comments" HeaderText="Comments"></asp:BoundField>
<asp:BoundField DataField="submission_date" HeaderText="Submission Date"></asp:BoundField>
<asp:BoundField DataField="doctor_name" HeaderText="Doctor Name"></asp:BoundField>
<asp:BoundField DataField="department" HeaderText="Department"></asp:BoundField>
<asp:BoundField DataField="institution_name" HeaderText="Institution Name"></asp:BoundField>
</Columns>
<HeaderStyle CssClass="headerContent2" HorizontalAlign="Left" />
<AlternatingRowStyle BackColor="GhostWhite" />
</asp:GridView>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnRelRefAdd" />
</Triggers>
</asp:UpdatePanel>
            <asp:LinkButton ID="linkhisfile" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="Hisfile"></asp:LinkButton>
        </td>
    </tr>  
           
    <tr class="gridheader">
         <td colspan="4">Mandatory:            
                     1. AR Copy    
                 2. Assessment Sheet
    </td>
    </tr>             
<tr class="gridheader">
   
 <td colspan="2" style="height: 22px" >
Upload Files/Reports/ID /Scanned details 
     <asp:Label ID="lblupl_1" runat="server"></asp:Label></td>
 <td colspan="2" style="height: 22px">
 Remarks
</td>
</tr>
<tr >
<td colspan="2">
1.&nbsp;  <asp:FileUpload ID="File1" runat="server"/>
    <asp:LinkButton ID="lbFile1" runat="server" Visible="false"  OnCommand="lnkUploadFile_Command" CommandArgument="File1"></asp:LinkButton>
</td>
<td colspan="2">
 <asp:TextBox ID="txtremark1" runat="server" MaxLength="150" Width="98%"></asp:TextBox>
</td>
</tr>
<tr>
<td colspan="2">
2.&nbsp; <asp:FileUpload ID="File2" runat="server"  />
<asp:LinkButton ID="lbFile2" runat="server" Visible="false"  OnCommand="lnkUploadFile_Command" CommandArgument="File2"></asp:LinkButton>
</td>
<td colspan="2">
<asp:TextBox ID="txtremark2" runat="server" MaxLength="150" Width="98%"></asp:TextBox>
</td>
</tr>
<tr >
<td colspan="2">
3.&nbsp; <asp:FileUpload ID="File3" runat="server" />
<asp:LinkButton ID="lbFile3" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File3"></asp:LinkButton>
</td>
<td colspan="2">
<asp:TextBox ID="txtremark3" runat="server" MaxLength="150" Width="98%"></asp:TextBox>
</td>
</tr>
<tr>
<td colspan="2">
4.&nbsp; <asp:FileUpload ID="File4" runat="server" />
<asp:LinkButton ID="lbFile4" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File4"></asp:LinkButton>
</td>
<td colspan="2">
<asp:TextBox ID="txtremark4" runat="server" MaxLength="150" Width="98%"></asp:TextBox>
</td>
</tr>

<tr style="width:100%">
 <td colspan ="4">
 <table class="content" id="TBRereqFiles" runat="server"   style="width:100%" >  
 <tr>
 <td style="width:50%;">
 5.&nbsp; <asp:FileUpload ID="File5" runat="server" />
<asp:LinkButton ID="lbFile5" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File5"></asp:LinkButton>
     </td>
 <td style="width:50%;">
 <asp:TextBox ID="txtremark5" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr class="gridheader"> 
 <td >
 Medical Information ( 
     <asp:Label ID="lblupl_2" runat="server"></asp:Label>
     )</td>
 <td style="width: 632px" >
 Remarks</td>
 </tr>
 <tr> 
 <td >
 6.&nbsp; <asp:FileUpload ID="File6" runat="server" />
<asp:LinkButton ID="lbFile6" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File6"></asp:LinkButton>
     </td>
 <td >
 <asp:TextBox ID="txtremark6" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr> 
 <td >
 7.&nbsp; <asp:FileUpload ID="File7" runat="server" />
<asp:LinkButton ID="lbFile7" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File7"></asp:LinkButton>
     </td>
 <td >
 <asp:TextBox ID="txtremark7" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 8.&nbsp; <asp:FileUpload ID="File8" runat="server" />
<asp:LinkButton ID="lbFile8" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File8"></asp:LinkButton>
     </td>
 <td >
 <asp:TextBox ID="txtremark8" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 9.&nbsp; <asp:FileUpload ID="File9" runat="server" />
<asp:LinkButton ID="lbFile9" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File9"></asp:LinkButton>
     </td>
 <td >
 <asp:TextBox ID="txtremark9" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
10. <asp:FileUpload ID="File10" runat="server" />
<asp:LinkButton ID="lbFile10" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File10"></asp:LinkButton>
     </td>
 <td >
 <asp:TextBox ID="txtremark10" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr class="gridheader">
 <td >
 Bill Information ( 
     <asp:Label ID="lblupl_3" runat="server"></asp:Label>
     )</td>
 <td style="width: 632px" >
 Remarks</td>
 </tr>
 <tr>
 <td >
 11.<asp:FileUpload ID="File11" runat="server" />
<asp:LinkButton ID="lbFile11" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File11"></asp:LinkButton>
     </td>
 <td >
 <asp:TextBox ID="txtremark11" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 12.<asp:FileUpload ID="File12" runat="server" />
<asp:LinkButton ID="lbFile12" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File12"></asp:LinkButton>
     </td>
 <td >
 <asp:TextBox ID="txtremark12" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 13.<asp:FileUpload ID="File13" runat="server" />
<asp:LinkButton ID="lbFile13" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File13"></asp:LinkButton>
     </td>
 <td >
 <asp:TextBox ID="txtremark13" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 14.<asp:FileUpload ID="File14" runat="server" />
<asp:LinkButton ID="lbFile14" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File14"></asp:LinkButton>
     </td>
 <td >
 <asp:TextBox ID="txtremark14" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 15.<asp:FileUpload ID="File15" runat="server" />
<asp:LinkButton ID="lbFile15" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File15"></asp:LinkButton>
     </td>
 <td >
 <asp:TextBox ID="txtremark15" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr class="gridheader">
 <td style="width: 384px" >
 Other Information ( 
     <asp:Label ID="lblupl_4" runat="server"></asp:Label>
     )</td>
 <td style="width: 632px" >
 Remarks</td>
 </tr>
 <tr>
 <td >
 16.<asp:FileUpload ID="File16" runat="server" />
<asp:LinkButton ID="lbFile16" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File16"></asp:LinkButton>
     </td>
 <td >
 <asp:TextBox ID="txtremark16" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 17.<asp:FileUpload ID="File17" runat="server" />
<asp:LinkButton ID="lbFile17" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File17"></asp:LinkButton>
     </td>
 <td >
 <asp:TextBox ID="txtremark17" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 18.<asp:FileUpload ID="File18" runat="server" />
<asp:LinkButton ID="lbFile18" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File18"></asp:LinkButton>
     </td>
 <td >
 <asp:TextBox ID="txtremark18" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 19.<asp:FileUpload ID="File19" runat="server" />
<asp:LinkButton ID="lbFile19" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File19"></asp:LinkButton>
     </td>
 <td >
 <asp:TextBox ID="txtremark19" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 <tr>
 <td >
 20.<asp:FileUpload ID="File20" runat="server" />
<asp:LinkButton ID="lbFile20" runat="server" Visible="false" OnCommand="lnkUploadFile_Command" CommandArgument="File20"></asp:LinkButton>
     </td>
 <td >
 <asp:TextBox ID="txtremark20" runat="server" MaxLength="150" Width="96%"></asp:TextBox></td>
 </tr>
 </table>
 </td>
 </tr>

 <tr class="gridheader">
 <td colspan="2" >
 Video Files ( 
     <asp:Label ID="lblvidupl_1" runat="server"></asp:Label>)</td>
 <td colspan="2" >
 Remarks</td>
 </tr>

<tr id="tr1" runat="server">
 <td colspan="2" >
 1. 
 <asp:FileUpload id="FileVideo1" runat="server" />
 <asp:LinkButton ID="lblFileVideo1" runat="server" Visible="false"></asp:LinkButton>
 </td>
 <td colspan="2" >
 <input id="txtVideoRemarks1" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
  <tr id="tr2" runat="server">
 <td colspan="2" >
 2. 
 <asp:FileUpload id="FileVideo2" runat="server" />
 <asp:LinkButton ID="lblFileVideo2" runat="server" Visible="false"></asp:LinkButton>
 </td>
 <td colspan="2" >
 <input id="txtVideoRemarks2" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
   <tr id="tr3" runat="server">
 <td colspan="2" >
 3. 
 <asp:FileUpload id="FileVideo3" runat="server" />
 <asp:LinkButton ID="lblFileVideo3" runat="server" Visible="false"></asp:LinkButton>
 </td>
 <td colspan="2" >
 <input id="txtVideoRemarks3" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
<tr id="tr4" runat="server">
 <td colspan="2" >
 4. 
 <asp:FileUpload id="FileVideo4" runat="server"/>
 <asp:LinkButton ID="lblFileVideo4" runat="server" Visible="false"></asp:LinkButton>
 </td>
 <td colspan="2" >
 <input id="txtVideoRemarks4" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
 <tr id="tr5" runat="server">
 <td colspan="2" >
5. 
 <asp:FileUpload id="FileVideo5" runat="server" />
 <asp:LinkButton ID="lblFileVideo5" runat="server" Visible="false"></asp:LinkButton>
 </td>
 <td colspan="2" >
 <input id="txtVideoRemarks5" runat="server" type="text" maxlength="150" style="width:98%" /></td>
 </tr>
 
 <tr>
 <td colspan="4" align="center"> 
 <asp:Button ID="BtnSubmit" runat="server" Text="Submit !!" CssClass="formbutton" Width="120px"  OnClientClick="return Confirmation('confirm');" OnClick="BtnSaveYes_Click" />
 &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
 <input id="Reset1" type="reset" value="Reset" style="width:120px" class="formbutton" runat="server"/>
 </td>
 </tr>
 
</table>
    
    <asp:Panel ID="pnlEnrolmentSave" runat="server" Style="display: none;width: 300px;" CssClass="modalPopup">
        <div class="headerContent1">
            Enrolment Type
        </div>
        <br />
        <span class="contentField">Enrolment Type is not available. Do you want to proceed?</span>        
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
 
     <asp:Panel ID="pnlAadhaarSeedingSave" runat="server" Style="display: none;width: 300px;" CssClass="modalPopup">
        <div class="headerContent1">
            Aadhaar Seeding
        </div>
        <br />
        <span class="contentField">Aadhaar Seeding is not available. Do you want to save?</span>        
        <div style="text-align: center;">
            <asp:Button Text="Yes" runat="server" ID="btnSaveYes_AadhaarSeeding" CssClass="formbutton"  OnClientClick="return showEnrolmentPopup()" OnClick="btnSaveYes_AadhaarSeeding_Click"/>
            &nbsp;
            <asp:Button Text="No" runat="server" ID="btnSaveNo_AadhaarSeeding" CssClass="formbutton" OnClick="btnSaveNo_AadhaarSeeding_Click"/>  
            <asp:Button Text="Cancel" runat="server" ID="btnSaveCancel_AadhaarSeeding" CssClass="formbutton" style="display:none" />             
            <input type="hidden" id="Hidden5" runat="server" />
        </div>
    </asp:Panel>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave_AadhaarSeeding" runat="server" BackgroundCssClass="modalBackground"
        TargetControlID="Hidden5" BehaviorID="MPsave_AadhaarSeeding" RepositionMode="None"
        PopupControlID="pnlAadhaarSeedingSave" CancelControlID="btnSaveCancel_AadhaarSeeding" PopupDragHandleControlID="pnlAadhaarSeedingSave" />
 </form>
 </center>
</body>
</html>
