<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClaimTA.aspx.cs" Inherits="CGHS_ClaimTA" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<title>Online Insurance Claims Submission </title>
<link rel="stylesheet" href="../Stylehcon.css" type="text/css" />
<link type="text/css" href="../Progress.css" rel="stylesheet" />
<script type="text/javascript" language="javascript" src="../ClaimTPA.js"></script>
    <script type="text/javascript" src="../LoginValidate.js">
<link rel="stylesheet" href="../dhtmlwindow/dhtmlwindow.css" type="text/css" />
<script type="text/javascript" src="../dhtmlwindow/dhtmlwindow.js">
</script>
<script type="text/javascript" language="javascript">
    function onUpdating() {
        var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');

     pnlPopup.style.display = '';
     var gridViewBounds = Sys.UI.DomElement.getBounds(gridView);
     var pnlPopupBounds = Sys.UI.DomElement.getBounds(pnlPopup);

     var x = gridViewBounds.x;
     var y = gridViewBounds.y;
     Sys.UI.DomElement.setLocation(pnlPopup, x, y);
 }


 function onUpdated() {
     var pnlPopup = $get('<%= this.pnlPopup.ClientID %>');
     pnlPopup.style.display = 'none';
 }
</script>

<script language="javascript" type="text/javascript">

    function ShowPopup() {
        $find('MPE1').show();
        return false;
    }

    function ShowFieldVisit() {
        $find('MPE2').show();
        var pnlPopup = $get('<%= this.PanelFieldVisit.ClientID %>');
 var x = 200;
 var y = document.body.scrollHeight - 300;
 Sys.UI.DomElement.setLocation(pnlPopup, x, y);
 document.getElementById('<%=DdlFieldDoc.ClientID %>').focus();
 return false;
}

function ShowM_and_M() {
    $find('MPE3').show();
    var pnlPopup = $get('<%= this.PanelM_and_M.ClientID %>');
     var x = 200;
     var y = document.body.scrollHeight - 300;
     Sys.UI.DomElement.setLocation(pnlPopup, x, y);
     document.getElementById('<%=txtM_and_M_Remarks.ClientID %>').focus();
     return false;
 }

 var refno;
 name = 'refno';
 name = name.replace(/[\[]/, "\\\[").replace(/[\]]/, "\\\]");
 var regexS = "[\\?&]" + name + "=([^&#]*)";
 var regex = new RegExp(regexS);
 var results = regex.exec(window.location.href);
 if (results == null)
     refno = "";
 else
     refno = results[1];

 function loadValidationRule() {
     dhtmlwindow.open("googlebox", "iframe", "../LabSync/ClaimsValidationScoreCard.aspx?type=C&refno=" + refno + "", "Preauth/Claims Assessment ScoreCard", "width=1000px,height=350px,resize=1,scrolling=1,center=1", "recal")
     return false;
 }

 function FloatValidate(eventRef) {
     if (NumValidate(eventRef) == false) {
         var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
         if (keyCode == 46)
         { return true; }
         else
         { return false; }
     }
     else { return true; }
 }


 function validate(thisObject) {
     var input = thisObject.value;

     if (input.length == 0) {
         alert('Please Enter Approved amount');
         document.myform.textver.value = "";
         return true;
     }
     else {
         convert(input);
     }
 }

 function convert(input) {
     document.getElementById('<%=txtappinwords.ClientID%>').value = convert1(input) + " Only";
     return true;
 }

 function validateRemarks() {
     if (document.getElementById('<%=TxtValidation.ClientID %>').value.length < 5) {
            alert("Please Enter Claims Validation Remarks");
            document.getElementById('<%=TxtValidation.ClientID %>').focus();
            return false;
        }

        if (document.getElementById('<%=TxtValidation.ClientID %>').value.length > 0) {
            if (!chkSpecialCharsByCntrl(document.getElementById('<%=TxtValidation.ClientID %>').value, "Claims Validation Remarks")) {
                return false;
            }
        }

        if (document.getElementById('<%=lnkCommteAppFile.ClientID %>')) {
            if (document.getElementById('<%=lnkCommteAppFile.ClientID %>').innerHTML.length > 3) {
                if (document.getElementById('<%=hidCommteAppFile.ClientID %>').value == '0') {
                    document.getElementById('<%=hidCommteAppFile.ClientID %>').value = 1;
                    alert(" Please download Commite Approved File ");
                    return false;
                }
            }
        }
    }

    function validateSeRemarks() {
        var status = document.getElementById('<%=ddlstatus.ClientID %>').value;
    if (status == "Select Status") {
        alert("Please Select Status ");
        document.getElementById('<%=ddlstatus.ClientID %>').focus();
 return false;
}
    if (document.getElementById('<%=txtSeValRemarks.ClientID %>').value.length < 5) {
        alert("Please Enter Senior Validation Remarks ");
        document.getElementById('<%=txtSeValRemarks.ClientID %>').focus();
 return false;
}
}

function CalculatePkgRatePayable() {

    var ChkControl = new Array("<%=ChkPkgPayable1.ClientID%>", "<%=ChkPkgPayable2.ClientID%>", "<%=ChkPkgPayable3.ClientID%>", "<%=ChkPkgPayable4.ClientID%>", "<%=ChkPkgPayable5.ClientID%>", "<%=ChkPkgPayable6.ClientID%>", "<%=ChkPkgPayable7.ClientID%>", "<%=ChkPkgPayable8.ClientID%>", "<%=ChkPkgPayable9.ClientID%>", "<%=ChkPkgPayable10.ClientID%>", "<%=ChkPkgPayable11.ClientID%>", "<%=ChkPkgPayable12.ClientID%>", "<%=ChkPkgPayable13.ClientID%>", "<%=ChkPkgPayable14.ClientID%>", "<%=ChkPkgPayable15.ClientID%>", "<%=ChkPkgPayable16.ClientID%>", "<%=ChkPkgPayable17.ClientID%>", "<%=ChkPkgPayable18.ClientID%>", "<%=ChkPkgPayable19.ClientID%>", "<%=ChkPkgPayable20.ClientID%>");
    var LblPkgControl = new Array("<%=LblPackage1.ClientID%>", "<%=LblPackage2.ClientID%>", "<%=LblPackage3.ClientID%>", "<%=LblPackage4.ClientID%>", "<%=LblPackage5.ClientID%>", "<%=LblPackage6.ClientID%>", "<%=LblPackage7.ClientID%>", "<%=LblPackage8.ClientID%>", "<%=LblPackage9.ClientID%>", "<%=LblPackage10.ClientID%>", "<%=LblPackage11.ClientID%>", "<%=LblPackage12.ClientID%>", "<%=LblPackage13.ClientID%>", "<%=LblPackage14.ClientID%>", "<%=LblPackage15.ClientID%>", "<%=LblPackage16.ClientID%>", "<%=LblPackage17.ClientID%>", "<%=LblPackage18.ClientID%>", "<%=LblPackage19.ClientID%>", "<%=LblPackage20.ClientID%>");
    var isCheked = false;
    var PkgPaybleAmt = 0;
    var PkgPaybleName = "";
    for (i = 0; i < ChkControl.length; i++) {
        if (document.getElementById(ChkControl[i])) {
            if (document.getElementById(ChkControl[i]).checked) {
                var PkgName = document.getElementById(LblPkgControl[i]).innerHTML;
                var PkgRate = PkgName.split(":");
                if (PkgRate[PkgRate.length - 1].length > 1) {
                    isCheked = true;
                    PkgPaybleAmt += parseFloat(PkgRate[PkgRate.length - 1]);
                    for (j = 0; j < PkgRate.length - 1; j++) {
                        PkgPaybleName += PkgRate[j] + ":";
                    }
                    PkgPaybleName = PkgPaybleName.substring(0, PkgPaybleName.length - 1);
                    PkgPaybleName += ",";
                }

            }
        }
    }
    if (isCheked) {
        PkgPaybleName = PkgPaybleName.substring(0, PkgPaybleName.length - 1);
        document.getElementById("<%=TextBox382.ClientID%>").value = PkgPaybleAmt;
 document.getElementById("<%=TextBox381.ClientID%>").value = PkgPaybleName;
 }
 else {
     document.getElementById("<%=TextBox382.ClientID%>").value = "";
     document.getElementById("<%=TextBox381.ClientID%>").value = "";
 }
}

</script>
 <script language="javascript" type="text/javascript">

     function calculate() {
         var grand = 0;
         var total = 0;
         var value1 = 0;

         var bill = 0;
         var diff = 0;
         var sum = new Array();
         sum[0] = 0.0;
         sum[1] = 0.0;
         sum[2] = 0.0;
         sum[3] = 0.0;
         sum[4] = 0.0;
         sum[5] = 0.0;
         sum[6] = 0.0;

         sum[7] = 0.0;
         sum[8] = 0.0;
         sum[9] = 0.0;
         sum[10] = 0.0;
         sum[11] = 0.0;
         sum[12] = 0.0;
         sum[13] = 0.0;
         var BillAmnt = new Array("<%=BillAmnt1.ClientID%>", "<%=BillAmnt2.ClientID%>", "<%=BillAmnt3.ClientID%>", "<%=BillAmnt4.ClientID%>", "<%=BillAmnt5.ClientID%>", "<%=BillAmnt6.ClientID%>", "<%=BillAmnt7.ClientID%>", "<%=BillAmnt8.ClientID%>", "<%=BillAmnt9.ClientID%>", "<%=BillAmnt10.ClientID%>", "<%=BillAmnt11.ClientID%>", "<%=BillAmnt12.ClientID%>", "<%=BillAmnt13.ClientID%>", "<%=BillAmnt14.ClientID%>", "<%=BillAmnt15.ClientID%>", "<%=BillAmnt16.ClientID%>", "<%=BillAmnt17.ClientID%>", "<%=BillAmnt18.ClientID%>", "<%=BillAmnt19.ClientID%>", "<%=BillAmnt20.ClientID%>", "<%=BillAmnt21.ClientID%>", "<%=BillAmnt22.ClientID%>", "<%=BillAmnt23.ClientID%>", "<%=BillAmnt24.ClientID%>", "<%=BillAmnt25.ClientID%>", "<%=BillAmnt26.ClientID%>", "<%=BillAmnt27.ClientID%>", "<%=BillAmnt28.ClientID%>", "<%=BillAmnt29.ClientID%>", "<%=BillAmnt30.ClientID%>", "<%=BillAmnt31.ClientID%>", "<%=BillAmnt32.ClientID%>", "<%=BillAmnt33.ClientID%>", "<%=BillAmnt34.ClientID%>", "<%=BillAmnt35.ClientID%>", "<%=BillAmnt36.ClientID%>", "<%=BillAmnt37.ClientID%>", "<%=BillAmnt38.ClientID%>", "<%=BillAmnt39.ClientID%>", "<%=BillAmnt40.ClientID%>", "<%=BillAmnt41.ClientID%>", "<%=BillAmnt42.ClientID%>", "<%=BillAmnt43.ClientID%>", "<%=BillAmnt44.ClientID%>", "<%=BillAmnt45.ClientID%>", "<%=BillAmnt46.ClientID%>", "<%=BillAmnt47.ClientID%>", "<%=BillAmnt48.ClientID%>", "<%=BillAmnt49.ClientID%>", "<%=BillAmnt50.ClientID%>", "<%=BillAmnt51.ClientID%>", "<%=BillAmnt52.ClientID%>", "<%=BillAmnt53.ClientID%>", "<%=BillAmnt54.ClientID%>", "<%=BillAmnt55.ClientID%>", "<%=BillAmnt56.ClientID%>", "<%=BillAmnt57.ClientID%>", "<%=BillAmnt58.ClientID%>", "<%=BillAmnt59.ClientID%>", "<%=BillAmnt60.ClientID%>", "<%=BillAmnt61.ClientID%>", "<%=BillAmnt62.ClientID%>", "<%=BillAmnt63.ClientID%>", "<%=BillAmnt64.ClientID%>", "<%=BillAmnt65.ClientID%>", "<%=BillAmnt66.ClientID%>", "<%=BillAmnt67.ClientID%>", "<%=BillAmnt68.ClientID%>", "<%=BillAmnt69.ClientID%>", "<%=BillAmnt70.ClientID%>", "<%=BillAmnt71.ClientID%>");
 var Payable = new Array("<%=TextBox166.ClientID%>", "<%=TextBox169.ClientID%>", "<%=TextBox172.ClientID%>", "<%=TextBox175.ClientID%>", "<%=TextBox178.ClientID%>", "<%=TextBox181.ClientID%>", "<%=TextBox184.ClientID%>", "<%=TextBox187.ClientID%>", "<%=TextBox190.ClientID%>", "<%=TextBox193.ClientID%>", "<%=TextBox196.ClientID%>", "<%=TextBox199.ClientID%>", "<%=TextBox202.ClientID%>", "<%=TextBox205.ClientID%>", "<%=TextBox208.ClientID%>", "<%=TextBox211.ClientID%>", "<%=TextBox214.ClientID%>", "<%=TextBox217.ClientID%>", "<%=TextBox220.ClientID%>", "<%=TextBox223.ClientID%>", "<%=TextBox226.ClientID%>", "<%=TextBox229.ClientID%>", "<%=TextBox232.ClientID%>", "<%=TextBox235.ClientID%>", "<%=TextBox238.ClientID%>", "<%=TextBox241.ClientID%>", "<%=TextBox244.ClientID%>", "<%=TextBox247.ClientID%>", "<%=TextBox250.ClientID%>", "<%=TextBox253.ClientID%>", "<%=TextBox256.ClientID%>", "<%=TextBox259.ClientID%>", "<%=TextBox262.ClientID%>", "<%=TextBox265.ClientID%>", "<%=TextBox268.ClientID%>", "<%=TextBox271.ClientID%>", "<%=TextBox274.ClientID%>", "<%=TextBox277.ClientID%>", "<%=TextBox280.ClientID%>", "<%=TextBox283.ClientID%>", "<%=TextBox286.ClientID%>", "<%=TextBox289.ClientID%>", "<%=TextBox292.ClientID%>", "<%=TextBox295.ClientID%>", "<%=TextBox298.ClientID%>", "<%=TextBox301.ClientID%>", "<%=TextBox304.ClientID%>", "<%=TextBox307.ClientID%>", "<%=TextBox310.ClientID%>", "<%=TextBox313.ClientID%>", "<%=TextBox316.ClientID%>", "<%=TextBox319.ClientID%>", "<%=TextBox322.ClientID%>", "<%=TextBox325.ClientID%>", "<%=TextBox328.ClientID%>", "<%=TextBox331.ClientID%>", "<%=TextBox334.ClientID%>", "<%=TextBox337.ClientID%>", "<%=TextBox340.ClientID%>", "<%=TextBox343.ClientID%>", "<%=TextBox346.ClientID%>", "<%=TextBox349.ClientID%>", "<%=TextBox352.ClientID%>", "<%=TextBox355.ClientID%>", "<%=TextBox358.ClientID%>", "<%=TextBox361.ClientID%>", "<%=TextBox364.ClientID%>", "<%=TextBox367.ClientID%>", "<%=TextBox370.ClientID%>", "<%=TextBox373.ClientID%>", "<%=TextBox376.ClientID%>");
     var NPayable = new Array("<%=TextBox167.ClientID%>", "<%=TextBox170.ClientID%>", "<%=TextBox173.ClientID%>", "<%=TextBox176.ClientID%>", "<%=TextBox179.ClientID%>", "<%=TextBox182.ClientID%>", "<%=TextBox185.ClientID%>", "<%=TextBox188.ClientID%>", "<%=TextBox191.ClientID%>", "<%=TextBox194.ClientID%>", "<%=TextBox197.ClientID%>", "<%=TextBox200.ClientID%>", "<%=TextBox203.ClientID%>", "<%=TextBox206.ClientID%>", "<%=TextBox209.ClientID%>", "<%=TextBox212.ClientID%>", "<%=TextBox215.ClientID%>", "<%=TextBox218.ClientID%>", "<%=TextBox221.ClientID%>", "<%=TextBox224.ClientID%>", "<%=TextBox227.ClientID%>", "<%=TextBox230.ClientID%>", "<%=TextBox233.ClientID%>", "<%=TextBox236.ClientID%>", "<%=TextBox239.ClientID%>", "<%=TextBox242.ClientID%>", "<%=TextBox245.ClientID%>", "<%=TextBox248.ClientID%>", "<%=TextBox251.ClientID%>", "<%=TextBox254.ClientID%>", "<%=TextBox257.ClientID%>", "<%=TextBox260.ClientID%>", "<%=TextBox263.ClientID%>", "<%=TextBox266.ClientID%>", "<%=TextBox269.ClientID%>", "<%=TextBox272.ClientID%>", "<%=TextBox275.ClientID%>", "<%=TextBox278.ClientID%>", "<%=TextBox281.ClientID%>", "<%=TextBox284.ClientID%>", "<%=TextBox287.ClientID%>", "<%=TextBox290.ClientID%>", "<%=TextBox293.ClientID%>", "<%=TextBox296.ClientID%>", "<%=TextBox299.ClientID%>", "<%=TextBox302.ClientID%>", "<%=TextBox305.ClientID%>", "<%=TextBox308.ClientID%>", "<%=TextBox311.ClientID%>", "<%=TextBox314.ClientID%>", "<%=TextBox317.ClientID%>", "<%=TextBox320.ClientID%>", "<%=TextBox323.ClientID%>", "<%=TextBox326.ClientID%>", "<%=TextBox329.ClientID%>", "<%=TextBox332.ClientID%>", "<%=TextBox335.ClientID%>", "<%=TextBox338.ClientID%>", "<%=TextBox341.ClientID%>", "<%=TextBox344.ClientID%>", "<%=TextBox347.ClientID%>", "<%=TextBox350.ClientID%>", "<%=TextBox353.ClientID%>", "<%=TextBox356.ClientID%>", "<%=TextBox359.ClientID%>", "<%=TextBox362.ClientID%>", "<%=TextBox365.ClientID%>", "<%=TextBox368.ClientID%>", "<%=TextBox371.ClientID%>", "<%=TextBox374.ClientID%>", "<%=TextBox377.ClientID%>");


     for (var i = 0; i < 71; i++) {
         if (document.getElementById(BillAmnt[i])) {
             if (document.getElementById(Payable[i])) {
                 value1 = document.getElementById(Payable[i]).value;

                 if (value1.length > 0) {
                     bill = document.getElementById(BillAmnt[i]).innerHTML;
                     if (bill.length > 0) {
                         diff = parseFloat(bill) - parseFloat(value1);
                         document.getElementById(NPayable[i]).value = parseFloat(diff);

                         if (i >= 0 && i < 6) {
                             sum[0] += parseFloat(value1);
                             sum[7] += parseFloat(diff);
                         }

                         if (i >= 6 && i < 15) {
                             sum[1] += parseFloat(value1);
                             sum[8] += parseFloat(diff);
                         }
                         if (i >= 15 && i < 25) {
                             sum[2] += parseFloat(value1);
                             sum[9] += parseFloat(diff);
                         }
                         if (i >= 25 && i < 34) {
                             sum[3] += parseFloat(value1);
                             sum[10] += parseFloat(diff);
                         }
                         if (i >= 34 && i < 39) {
                             sum[4] += parseFloat(value1);
                             sum[11] += parseFloat(diff);
                         }
                         if (i >= 39 && i < 66) {
                             sum[5] += parseFloat(value1);
                             sum[12] += parseFloat(diff);
                         }
                         if (i >= 66 && i < 71) {
                             sum[6] += parseFloat(value1);
                             sum[13] += parseFloat(diff);
                         }

                     }
                 }
             }
         }
     }


     if (document.getElementById("<%=TextBox384.ClientID%>")) {
     document.getElementById("<%=TextBox384.ClientID%>").innerHTML = parseFloat(sum[0]);
 }
    if (document.getElementById("<%=TextBox385.ClientID%>")) {
         document.getElementById("<%=TextBox385.ClientID%>").innerHTML = parseFloat(sum[1]);
 }
    if (document.getElementById("<%=TextBox386.ClientID%>")) {
         document.getElementById("<%=TextBox386.ClientID%>").innerHTML = parseFloat(sum[2]);
 }
    if (document.getElementById("<%=TextBox387.ClientID%>")) {
         document.getElementById("<%=TextBox387.ClientID%>").innerHTML = parseFloat(sum[3]);
 }
    if (document.getElementById("<%=TextBox388.ClientID%>")) {
         document.getElementById("<%=TextBox388.ClientID%>").innerHTML = parseFloat(sum[4]);
 }
    if (document.getElementById("<%=TextBox389.ClientID%>")) {
         document.getElementById("<%=TextBox389.ClientID%>").innerHTML = parseFloat(sum[5]);
 }
    if (document.getElementById("<%=TextBox390.ClientID%>")) {
         document.getElementById("<%=TextBox390.ClientID%>").innerHTML = parseFloat(sum[6]);
 }

    if (document.getElementById("<%=LblNonPay1.ClientID%>")) {
         document.getElementById("<%=LblNonPay1.ClientID%>").innerHTML = parseFloat(sum[7]);
}
    if (document.getElementById("<%=LblNonPay2.ClientID%>")) {
         document.getElementById("<%=LblNonPay2.ClientID%>").innerHTML = parseFloat(sum[8]);
 }
    if (document.getElementById("<%=LblNonPay3.ClientID%>")) {
         document.getElementById("<%=LblNonPay3.ClientID%>").innerHTML = parseFloat(sum[9]);
 }
    if (document.getElementById("<%=LblNonPay4.ClientID%>")) {
         document.getElementById("<%=LblNonPay4.ClientID%>").innerHTML = parseFloat(sum[10]);
 }
    if (document.getElementById("<%=LblNonPay5.ClientID%>")) {
         document.getElementById("<%=LblNonPay5.ClientID%>").innerHTML = parseFloat(sum[11]);
 }
    if (document.getElementById("<%=LblNonPay6.ClientID%>")) {
         document.getElementById("<%=LblNonPay6.ClientID%>").innerHTML = parseFloat(sum[12]);
 }
    if (document.getElementById("<%=LblNonPay7.ClientID%>")) {
         document.getElementById("<%=LblNonPay7.ClientID%>").innerHTML = parseFloat(sum[13]);
 }

    total = sum[0] + sum[1] + sum[2] + sum[3] + sum[4] + sum[5] + sum[6];
    document.getElementById("<%=TextBox380.ClientID%>").value = total;

}
 </script>
 
 <script language="javascript" type="text/javascript">
     function CalculatePkgRatePayable() {

         var ChkControl = new Array("<%=ChkPkgPayable1.ClientID%>", "<%=ChkPkgPayable2.ClientID%>", "<%=ChkPkgPayable3.ClientID%>", "<%=ChkPkgPayable4.ClientID%>", "<%=ChkPkgPayable5.ClientID%>", "<%=ChkPkgPayable6.ClientID%>", "<%=ChkPkgPayable7.ClientID%>", "<%=ChkPkgPayable8.ClientID%>", "<%=ChkPkgPayable9.ClientID%>", "<%=ChkPkgPayable10.ClientID%>", "<%=ChkPkgPayable11.ClientID%>", "<%=ChkPkgPayable12.ClientID%>", "<%=ChkPkgPayable13.ClientID%>", "<%=ChkPkgPayable14.ClientID%>", "<%=ChkPkgPayable15.ClientID%>", "<%=ChkPkgPayable16.ClientID%>", "<%=ChkPkgPayable17.ClientID%>", "<%=ChkPkgPayable18.ClientID%>", "<%=ChkPkgPayable19.ClientID%>", "<%=ChkPkgPayable20.ClientID%>");
         var LblPkgControl = new Array("<%=LblPackage1.ClientID%>", "<%=LblPackage2.ClientID%>", "<%=LblPackage3.ClientID%>", "<%=LblPackage4.ClientID%>", "<%=LblPackage5.ClientID%>", "<%=LblPackage6.ClientID%>", "<%=LblPackage7.ClientID%>", "<%=LblPackage8.ClientID%>", "<%=LblPackage9.ClientID%>", "<%=LblPackage10.ClientID%>", "<%=LblPackage11.ClientID%>", "<%=LblPackage12.ClientID%>", "<%=LblPackage13.ClientID%>", "<%=LblPackage14.ClientID%>", "<%=LblPackage15.ClientID%>", "<%=LblPackage16.ClientID%>", "<%=LblPackage17.ClientID%>", "<%=LblPackage18.ClientID%>", "<%=LblPackage19.ClientID%>", "<%=LblPackage20.ClientID%>");
    var isCheked = false;
    var PkgPaybleAmt = 0;
    var PkgPaybleName = "";
    for (i = 0; i < ChkControl.length; i++) {
        if (document.getElementById(ChkControl[i])) {
            if (document.getElementById(ChkControl[i]).checked) {
                var PkgName = document.getElementById(LblPkgControl[i]).innerHTML;
                var PkgRate = PkgName.split(":");
                if (PkgRate[PkgRate.length - 1].length > 1) {
                    isCheked = true;
                    PkgPaybleAmt += parseFloat(PkgRate[PkgRate.length - 1]);
                    for (j = 0; j < PkgRate.length - 1; j++) {
                        PkgPaybleName += PkgRate[j] + ":";
                    }
                    PkgPaybleName = PkgPaybleName.substring(0, PkgPaybleName.length - 1);
                    PkgPaybleName += ",";
                }

            }
        }
    }
    if (isCheked) {
        PkgPaybleName = PkgPaybleName.substring(0, PkgPaybleName.length - 1);
        document.getElementById("<%=TextBox382.ClientID%>").value = PkgPaybleAmt;
 document.getElementById("<%=TextBox381.ClientID%>").value = PkgPaybleName;
 }
 else {
     document.getElementById("<%=TextBox382.ClientID%>").value = "";
     document.getElementById("<%=TextBox381.ClientID%>").value = "";
 }
}
function validatePayable() {
    var status = document.getElementById('<%=ddlstatus.ClientID %>').value;
         if (status == "Select Status") {
             alert("Please Select Status...");
             document.getElementById('<%=ddlstatus.ClientID %>').focus();
             return false;
         }

         if ((status == "2") || (status == "13")) {
             var total = 0;
             var value1;
             var bill = 0;
             var diff;
             var minus;
             var sum = new Array();
             sum[0] = 0;
             sum[1] = 0;
             sum[2] = 0;
             sum[3] = 0;
             sum[4] = 0;
             sum[5] = 0;
             sum[6] = 0;
             var BillAmnt = new Array("<%=BillAmnt1.ClientID%>", "<%=BillAmnt2.ClientID%>", "<%=BillAmnt3.ClientID%>", "<%=BillAmnt4.ClientID%>", "<%=BillAmnt5.ClientID%>", "<%=BillAmnt6.ClientID%>", "<%=BillAmnt7.ClientID%>", "<%=BillAmnt8.ClientID%>", "<%=BillAmnt9.ClientID%>", "<%=BillAmnt10.ClientID%>", "<%=BillAmnt11.ClientID%>", "<%=BillAmnt12.ClientID%>", "<%=BillAmnt13.ClientID%>", "<%=BillAmnt14.ClientID%>", "<%=BillAmnt15.ClientID%>", "<%=BillAmnt16.ClientID%>", "<%=BillAmnt17.ClientID%>", "<%=BillAmnt18.ClientID%>", "<%=BillAmnt19.ClientID%>", "<%=BillAmnt20.ClientID%>", "<%=BillAmnt21.ClientID%>", "<%=BillAmnt22.ClientID%>", "<%=BillAmnt23.ClientID%>", "<%=BillAmnt24.ClientID%>", "<%=BillAmnt25.ClientID%>", "<%=BillAmnt26.ClientID%>", "<%=BillAmnt27.ClientID%>", "<%=BillAmnt28.ClientID%>", "<%=BillAmnt29.ClientID%>", "<%=BillAmnt30.ClientID%>", "<%=BillAmnt31.ClientID%>", "<%=BillAmnt32.ClientID%>", "<%=BillAmnt33.ClientID%>", "<%=BillAmnt34.ClientID%>", "<%=BillAmnt35.ClientID%>", "<%=BillAmnt36.ClientID%>", "<%=BillAmnt37.ClientID%>", "<%=BillAmnt38.ClientID%>", "<%=BillAmnt39.ClientID%>", "<%=BillAmnt40.ClientID%>", "<%=BillAmnt41.ClientID%>", "<%=BillAmnt42.ClientID%>", "<%=BillAmnt43.ClientID%>", "<%=BillAmnt44.ClientID%>", "<%=BillAmnt45.ClientID%>", "<%=BillAmnt46.ClientID%>", "<%=BillAmnt47.ClientID%>", "<%=BillAmnt48.ClientID%>", "<%=BillAmnt49.ClientID%>", "<%=BillAmnt50.ClientID%>", "<%=BillAmnt51.ClientID%>", "<%=BillAmnt52.ClientID%>", "<%=BillAmnt53.ClientID%>", "<%=BillAmnt54.ClientID%>", "<%=BillAmnt55.ClientID%>", "<%=BillAmnt56.ClientID%>", "<%=BillAmnt57.ClientID%>", "<%=BillAmnt58.ClientID%>", "<%=BillAmnt60.ClientID%>", "<%=BillAmnt61.ClientID%>", "<%=BillAmnt62.ClientID%>", "<%=BillAmnt63.ClientID%>", "<%=BillAmnt64.ClientID%>", "<%=BillAmnt65.ClientID%>", "<%=BillAmnt66.ClientID%>", "<%=BillAmnt67.ClientID%>", "<%=BillAmnt68.ClientID%>", "<%=BillAmnt69.ClientID%>", "<%=BillAmnt70.ClientID%>", "<%=BillAmnt71.ClientID%>");
             var Payable = new Array("<%=TextBox166.ClientID%>", "<%=TextBox169.ClientID%>", "<%=TextBox172.ClientID%>", "<%=TextBox175.ClientID%>", "<%=TextBox178.ClientID%>", "<%=TextBox181.ClientID%>", "<%=TextBox184.ClientID%>", "<%=TextBox187.ClientID%>", "<%=TextBox190.ClientID%>", "<%=TextBox193.ClientID%>", "<%=TextBox196.ClientID%>", "<%=TextBox199.ClientID%>", "<%=TextBox202.ClientID%>", "<%=TextBox205.ClientID%>", "<%=TextBox208.ClientID%>", "<%=TextBox211.ClientID%>", "<%=TextBox214.ClientID%>", "<%=TextBox217.ClientID%>", "<%=TextBox220.ClientID%>", "<%=TextBox223.ClientID%>", "<%=TextBox226.ClientID%>", "<%=TextBox229.ClientID%>", "<%=TextBox232.ClientID%>", "<%=TextBox235.ClientID%>", "<%=TextBox238.ClientID%>", "<%=TextBox241.ClientID%>", "<%=TextBox244.ClientID%>", "<%=TextBox247.ClientID%>", "<%=TextBox250.ClientID%>", "<%=TextBox253.ClientID%>", "<%=TextBox256.ClientID%>", "<%=TextBox259.ClientID%>", "<%=TextBox262.ClientID%>", "<%=TextBox265.ClientID%>", "<%=TextBox268.ClientID%>", "<%=TextBox271.ClientID%>", "<%=TextBox274.ClientID%>", "<%=TextBox277.ClientID%>", "<%=TextBox280.ClientID%>", "<%=TextBox283.ClientID%>", "<%=TextBox286.ClientID%>", "<%=TextBox289.ClientID%>", "<%=TextBox292.ClientID%>", "<%=TextBox295.ClientID%>", "<%=TextBox298.ClientID%>", "<%=TextBox301.ClientID%>", "<%=TextBox304.ClientID%>", "<%=TextBox307.ClientID%>", "<%=TextBox310.ClientID%>", "<%=TextBox313.ClientID%>", "<%=TextBox316.ClientID%>", "<%=TextBox319.ClientID%>", "<%=TextBox322.ClientID%>", "<%=TextBox325.ClientID%>", "<%=TextBox328.ClientID%>", "<%=TextBox331.ClientID%>", "<%=TextBox334.ClientID%>", "<%=TextBox337.ClientID%>", "<%=TextBox340.ClientID%>", "<%=TextBox343.ClientID%>", "<%=TextBox346.ClientID%>", "<%=TextBox349.ClientID%>", "<%=TextBox352.ClientID%>", "<%=TextBox355.ClientID%>", "<%=TextBox358.ClientID%>", "<%=TextBox361.ClientID%>", "<%=TextBox364.ClientID%>", "<%=TextBox367.ClientID%>", "<%=TextBox370.ClientID%>", "<%=TextBox373.ClientID%>", "<%=TextBox376.ClientID%>");
             var NPayable = new Array("<%=TextBox167.ClientID%>", "<%=TextBox170.ClientID%>", "<%=TextBox173.ClientID%>", "<%=TextBox176.ClientID%>", "<%=TextBox179.ClientID%>", "<%=TextBox182.ClientID%>", "<%=TextBox185.ClientID%>", "<%=TextBox188.ClientID%>", "<%=TextBox191.ClientID%>", "<%=TextBox194.ClientID%>", "<%=TextBox197.ClientID%>", "<%=TextBox200.ClientID%>", "<%=TextBox203.ClientID%>", "<%=TextBox206.ClientID%>", "<%=TextBox209.ClientID%>", "<%=TextBox212.ClientID%>", "<%=TextBox215.ClientID%>", "<%=TextBox218.ClientID%>", "<%=TextBox221.ClientID%>", "<%=TextBox224.ClientID%>", "<%=TextBox227.ClientID%>", "<%=TextBox230.ClientID%>", "<%=TextBox233.ClientID%>", "<%=TextBox236.ClientID%>", "<%=TextBox239.ClientID%>", "<%=TextBox242.ClientID%>", "<%=TextBox245.ClientID%>", "<%=TextBox248.ClientID%>", "<%=TextBox251.ClientID%>", "<%=TextBox254.ClientID%>", "<%=TextBox257.ClientID%>", "<%=TextBox260.ClientID%>", "<%=TextBox263.ClientID%>", "<%=TextBox266.ClientID%>", "<%=TextBox269.ClientID%>", "<%=TextBox272.ClientID%>", "<%=TextBox275.ClientID%>", "<%=TextBox278.ClientID%>", "<%=TextBox281.ClientID%>", "<%=TextBox284.ClientID%>", "<%=TextBox287.ClientID%>", "<%=TextBox290.ClientID%>", "<%=TextBox293.ClientID%>", "<%=TextBox296.ClientID%>", "<%=TextBox299.ClientID%>", "<%=TextBox302.ClientID%>", "<%=TextBox305.ClientID%>", "<%=TextBox308.ClientID%>", "<%=TextBox311.ClientID%>", "<%=TextBox314.ClientID%>", "<%=TextBox317.ClientID%>", "<%=TextBox320.ClientID%>", "<%=TextBox323.ClientID%>", "<%=TextBox326.ClientID%>", "<%=TextBox329.ClientID%>", "<%=TextBox332.ClientID%>", "<%=TextBox335.ClientID%>", "<%=TextBox338.ClientID%>", "<%=TextBox341.ClientID%>", "<%=TextBox344.ClientID%>", "<%=TextBox347.ClientID%>", "<%=TextBox350.ClientID%>", "<%=TextBox353.ClientID%>", "<%=TextBox356.ClientID%>", "<%=TextBox359.ClientID%>", "<%=TextBox362.ClientID%>", "<%=TextBox365.ClientID%>", "<%=TextBox368.ClientID%>", "<%=TextBox371.ClientID%>", "<%=TextBox374.ClientID%>", "<%=TextBox377.ClientID%>");

             for (var i = 0; i < 71; i++) {
                 if (document.getElementById(Payable[i])) {
                     if (document.getElementById(Payable[i]).value.length > 0) {
                         if (!isDouble(document.getElementById(Payable[i]), "Payable Amount")) {
                             return false;
                         }
                     }
                 }
                 if (document.getElementById(NPayable[i])) {
                     if (document.getElementById(NPayable[i]).value.length > 0) {
                         if (!isDouble(document.getElementById(NPayable[i]), "Bill Amount")) {
                             return false;
                         }
                     }
                 }
             }

             for (var i = 0; i < 71; i++) {
                 if (document.getElementById(NPayable[i])) {
                     if (parseFloat(document.getElementById(NPayable[i]).value) < 0) {
                         alert("Payable Amount Cannot be greater than Bill Amount");
                         document.getElementById(Payable[i]).focus();
                         return false;
                     }
                 }
             }

             var appamt = document.getElementById('<%=txtappamount.ClientID %>').value;
             if (appamt.length < 1) {
                 alert('Please enter Approved amount');
                 document.getElementById('<%=txtappamount.ClientID %>').focus();
                 return false;
             }
             else {
                 if (parseInt(appamt, 10) < 1) {
                     alert('Approved Amount should be greater than 0');
                     document.getElementById('<%=txtappamount.ClientID %>').focus();
                     return false;
                 }
                 else if (parseInt(appamt) > 100000) {
                     alert('Approved Amount should be less than 100000');
                     document.getElementById('<%=txtappamount.ClientID %>').focus();
                     return false;
                 }
             }

             var billamt = document.getElementById('<%=TextBox163.ClientID %>').innerHTML;
             if (billamt.length > 0) {
                 if (parseInt(appamt, 10) > parseInt(billamt, 10)) {
                     alert("Approved Amount Cannot Exceed The Total Bill Amount");
                     document.getElementById('<%=txtappamount.ClientID %>').focus();
                     return false;
                 }
             }

             if (document.getElementById('<%=TR_BalanceSumAssured.ClientID %>')) {
                 var rem_amount = document.getElementById('<%=TxtHidRemAmt.ClientID %>').value;
                 if (parseInt(appamt, 10) > parseInt(rem_amount, 10)) {
                     alert("Approved Amount Cannot Exceed The Remaining Amount ");
                     document.getElementById('<%=txtappamount.ClientID%>').focus();
                     return false;
                 }
                 var Member_PolicyValid = document.getElementById('<%=LblMember_PolicyValid.ClientID%>').innerHTML;
                 if (Member_PolicyValid.search("No") >= 0 || Member_PolicyValid.search("Expired") >= 0) {
                     alert("You Cannot Approve This Case as Member is Invalid or Policy Expired");
                     document.getElementById('<%=ddlstatus.ClientID%>').focus();
                     return false;
                 }
             }

             //Added by Nithya on 3/6/2021 - covid package yes
             var isStay = false;
             var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay.ClientID %>", "<%=hidPackage1_NoofStay.ClientID %>", "<%=hidPackage2_NoofStay.ClientID %>", "<%=hidPackage3_NoofStay.ClientID %>", "<%=hidPackage4_NoofStay.ClientID %>")
             for (i = 0; i < pkgNoofStayControl.length; i++) {
                 if (document.getElementById(pkgNoofStayControl[i]).value.toLowerCase() == "yes") {
                     isStay = true;
                     break;
                 }
             }

             var preauthamt = document.getElementById('<%=lblpreauthamt.ClientID %>').innerHTML;
             if (preauthamt.length > 0) {
                 if (parseInt(appamt, 10) > parseInt(preauthamt, 10) && isStay == false) {
                     alert("Approved Amount Cannot Exceed The Preauth Amount");
                     document.getElementById('<%=txtappamount.ClientID %>').focus();
                     return false;
                 }
             }
         }


         if (document.getElementById('<%=lnkCommteAppFile.ClientID %>')) {
             if (document.getElementById('<%=lnkCommteAppFile.ClientID %>').innerHTML.length > 3) {
                 if (document.getElementById('<%=hidCommteAppFile.ClientID %>').value == '0') {
                     document.getElementById('<%=hidCommteAppFile.ClientID %>').value = 1;
                     alert(" Please download Commite Approved File ");
                     return false;
                 }
             }
         }


         var capDet = new Array("<%=txtrrent.ClientID%>", "<%=txtmedicine.ClientID%>", "<%=TxtSurgeonChargesCAP.ClientID%>", "<%=TxtAnesthesiaCAP.ClientID%>", "<%=txtdfee.ClientID%>", "<%=TxtDurationCAP.ClientID%>", "<%=TxtICUCap.ClientID%>", "<%=txticharge.ClientID%>", "<%=TxtAsstSurgeonCAP.ClientID%>", "<%=txtexpenCAP.ClientID%>", "<%=txtothers.ClientID%>", "<%=TxtOTPackageCAP.ClientID%>");
         var capDetText = new Array("Room Charges/Day CAP", "Medicine Charges CAP", "Surgeon Charges CAP", "Anesthesia Charges CAP", "Consultant Charges CAP", "Duration of Stay(Days) CAP", "ICU Charges/Day CAP", "Investigation Charges CAP", "Assistant Surgeon Charges CAP", "OT Charges CAP", "Other CAP", "OT Package CAP");
         for (var i = 0; i < 12; i++) {
             if (document.getElementById(capDet[i])) {
                 if (document.getElementById(capDet[i]).value.length > 0) {
                     if (!isNumeric(document.getElementById(capDet[i]).value, capDetText[i])) {
                         return false;
                     }
                 }
             }
         }

         var chkNum = new Array("<%=TextBox379.ClientID%>", "<%=TextBox382.ClientID%>", "<%=txtappamount.ClientID%>");
         var chkNumText = new Array("AMOUNT PAYABLE", "TOTAL PACKAGE RATE APPLICABLE", "Approved Amount (INR)");
         for (var i = 0; i < 3; i++) {
             if (document.getElementById(chkNum[i])) {
                 if (document.getElementById(chkNum[i]).value.length > 0) {
                     if (!isDouble(document.getElementById(chkNum[i]), chkNumText[i])) {
                         return false;
                     }
                 }
             }
         }

         var spChar = new Array("<%=TxtCoPayRemarks.ClientID%>", "<%=TextBox381.ClientID%>");
         var spCharText = new Array("Co-Payment Remarks", "Package Code Description");
         for (var i = 0; i < 2; i++) {
             if (document.getElementById(spChar[i])) {
                 if (document.getElementById(spChar[i]).value.length > 0) {
                     if (!chkSpecialCharsByCntrl(document.getElementById(spChar[i]).value, spCharText[i])) {
                         return false;
                     }
                 }
             }
         }

         if (document.getElementById('<%=LBLauthNo.ClientID %>').value.length > 0) {
             if (!chkSpecialCharsByCntrl(document.getElementById('<%=LBLauthNo.ClientID %>').value, "Claim No")) {
                 return false;
             }
         }

         if (document.getElementById('<%=TxtCopayPercent.ClientID %>').value.length > 0) {
             if (!isNumeric(document.getElementById('<%=TxtCopayPercent.ClientID %>').value, "Co-Payment %")) {
                 return false;
             }
         }
         var status = document.getElementById('<%=ddlstatus.ClientID %>').value;
         if (status == "1" && document.getElementById('<%=txtaremarks.ClientID %>').value.length < 5 || status == "3" && document.getElementById('<%=txtaremarks.ClientID %>').value.length < 5) {
             alert("Please enter the remarks minimum 5 characters");
             document.getElementById('<%=txtaremarks.ClientID %>').focus();
        return false;
    }
    if (document.getElementById('<%=txtaremarks.ClientID %>').value.length > 0) {
             if (!chkSpecialCharsByCntrl(document.getElementById('<%=txtaremarks.ClientID %>').value, "Claims Approver Remarks")) {
                return false;
            }
        }

        document.getElementById('<%=BtnSubmit.ClientID%>').style.display = 'none';
         setTimeout("document.getElementById('<%=BtnSubmit.ClientID%>').style.display=''", 10000);
     }



     function CalculateCopayAbsValue() {
         var copaytype = document.getElementById('<%=TxtHidCoPayType.ClientID %>').value;
    var baseval = 0;
    if (copaytype.length > 0) {
        if (copaytype == "01") {
            var appamount = parseFloat(document.getElementById('<%=txtappamount.ClientID %>').value);
      if (appamount > 0) {
          baseval = appamount;
      }
      else {
          alert("Please Enter Approved Amount ");
          document.getElementById('<%=txtappamount.ClientID %>').focus();
            document.getElementById('<%=LblAbsValue.ClientID%>').innerHTML = "";
         document.getElementById('<%=TxtCopayPercent.ClientID %>').value = "";
         return false;
     }
 }
 else {
     baseval = parseFloat(document.getElementById('<%=TextBox163.ClientID%>').innerHTML);
  }
    var copaymentperc = 0;
    if (document.getElementById('<%=TxtCopayPercent.ClientID %>').value.length > 0) {
      copaymentperc = parseFloat(document.getElementById('<%=TxtCopayPercent.ClientID %>').value);
  }
    var absvalue = baseval * copaymentperc / 100;
    document.getElementById('<%=LblAbsValue.ClientID%>').innerHTML = Math.round(absvalue);
  document.getElementById('<%=txtHidAbsValue.ClientID%>').value = Math.round(absvalue);
}
else {
    alert("Please select Co-Payment Type ");
    document.getElementById('<%=TxtCopayPercent.ClientID %>').value = "";
return false;
}
}

function SetCopayType(type) {
    document.getElementById('<%=TxtHidCoPayType.ClientID %>').value = type;
}
function showHideCoPayment(type) {
    if (type == "Yes") {
        document.getElementById('<%=TxtCopayPercent.ClientID %>').disabled = false;
    document.getElementById('rbCopayType_0').disabled = false;
    document.getElementById('rbCopayType_1').disabled = false;
}
else {
    document.getElementById('<%=TxtCopayPercent.ClientID %>').disabled = true;
    document.getElementById('rbCopayType_0').disabled = true;
    document.getElementById('rbCopayType_1').disabled = true;
    document.getElementById('rbCopayType_0').checked = false;
    document.getElementById('rbCopayType_1').checked = false;
    document.getElementById('<%=TxtHidCoPayType.ClientID %>').value = "";
document.getElementById('<%=TxtCopayPercent.ClientID %>').value = "";
    document.getElementById('<%=txtHidAbsValue.ClientID %>').value = "";
    document.getElementById('<%=LblAbsValue.ClientID %>').innerHTML = "";


}
    document.getElementById('<%=TxtHidCopayment.ClientID %>').value = type;
}

function ValidateFieldDoc() {
    if (document.getElementById('<%=DdlFieldDoc.ClientID %>').value == "Select Field Doctor") {
         alert("Please Select Assigned Doctor ");
         document.getElementById('<%=DdlFieldDoc.ClientID %>').focus();
 return false;
}
    if (document.getElementById('<%=TxtFieldRemarks.ClientID %>').value.length < 3) {
         alert("Please Enter Remarks ");
         document.getElementById('<%=TxtFieldRemarks.ClientID %>').focus();
 return false;
}
    if (document.getElementById('<%=TxtFieldRemarks.ClientID %>').value.length > 0) {
         if (!chkSpecialCharsByCntrl(document.getElementById('<%=TxtFieldRemarks.ClientID %>').value, "Remarks")) {
             return false;
         }
     }
     document.getElementById('<%=BtnSubmitVisit.ClientID%>').style.visibility = 'hidden';
     setTimeout("document.getElementById('<%=BtnSubmitVisit.ClientID%>').style.visibility='visible';", 20000);
 }


 function ValidateMoveTo_MM() {
     if (document.getElementById('<%=txtM_and_M_Remarks.ClientID %>').value.length < 3) {
             alert("Please Enter M & M Remarks ");
             document.getElementById('<%=txtM_and_M_Remarks.ClientID %>').focus();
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

<script type="text/javascript">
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

        var userrole = '<%=Session["userrole"]%>';



        if (btn_name == "confirmValidator") {
            retvalue = validateRemarks();
            if (retvalue == false) {
                return false;
            }

            if (btn_name == "confirmValidator" && (aaSeeding == "N")) {
                $find('MPsave_AadhaarSeeding').show();
                return false;
            }

            if (btn_name == "confirmValidator" && (etype == "0" || etype == "6")) {
                $find('MPsave').show();
                return false;
            }
        }

        if (btn_name == "confirm") {
            retvalue = validatePayable();
            if (retvalue == false) {
                return false;
            }

            //if (btn_name == "confirm" && (aaSeeding == "N")) {
            //    $find('MPsave_AadhaarSeeding').show();
            //    return false;
            //}

            if (btn_name == "confirm" && (etype == "0" || etype == "6")) {
                $find('MPsave').show();
                return false;
            }
        }

        return true;
    }
</script>


<script language="javascript" type="text/javascript">

    function showpre(eId, state) {
        if (e = document.getElementById(eId)) {
            if (state == null) {
                e.style.display = (state ? 'none' : '');
                state = e.style.display == 'none';
            }
        }
    }

    function hidecell() {
        if (document.getElementById('TR_Package2')) {
            if (document.getElementById('<%=TxtPackage1_AP.ClientID%>').value == "Enter at least 3 Character of Package Name" || document.getElementById('<%=TxtPackage1_AP.ClientID%>').value == "") {
                document.getElementById('TR_Package2').style.display = 'none';
            }
        }
        if (document.getElementById('TR_Package3')) {
            if (document.getElementById('<%=TxtPackage2_AP.ClientID%>').value == "Enter at least 3 Character of Package Name" || document.getElementById('<%=TxtPackage2_AP.ClientID%>').value == "") {
                document.getElementById('TR_Package3').style.display = 'none';
            }
        }
        if (document.getElementById('TR_Package4')) {
            if (document.getElementById('<%=TxtPackage3_AP.ClientID%>').value == "Enter at least 3 Character of Package Name" || document.getElementById('<%=TxtPackage3_AP.ClientID%>').value == "") {
                document.getElementById('TR_Package4').style.display = 'none';
            }
        }
        if (document.getElementById('TR_Package5')) {
            if (document.getElementById('<%=TxtPackage4_AP.ClientID%>').value == "Enter at least 3 Character of Package Name" || document.getElementById('<%=TxtPackage4_AP.ClientID%>').value == "") {
                document.getElementById('TR_Package5').style.display = 'none';
            }
        }
    }

    var isvalid = true;
    function ValidatePackageAval(control, eventRef) {
        var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
        if (!(keyCode == 13 || keyCode == 9)) {
            isvalid = false;
        }
    }

    function PackageSelected(source, eventArgs) {
        console.log(source);
        console.log(eventArgs);
        var rates = eventArgs.get_value();
        var pkg = rates.split("-");
        rates = pkg[0];
        var txtid = source.get_element().id;
        var noofStay = pkg[2];
        var noofstayCount = pkg[3];
        var TxtControl = new Array("TxtPackage_AP", "TxtPackage1_AP", "TxtPackage2_AP", "TxtPackage3_AP", "TxtPackage4_AP")
        var HidControl = new Array("<%=TxtHidRebind_AP.ClientID %>", "<%=TxtHidRebind1_AP.ClientID %>", "<%=TxtHidRebind2_AP.ClientID %>", "<%=TxtHidRebind3_AP.ClientID %>", "<%=TxtHidRebind4_AP.ClientID %>")
        var DdlControl = new Array("<%=DdlPackageRate_AP.ClientID %>", "<%=DdlPackageRat1_AP.ClientID %>", "<%=DdlPackageRat2_AP.ClientID %>", "<%=DdlPackageRat3_AP.ClientID %>", "<%=DdlPackageRat4_AP.ClientID %>")

        var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay_AP.ClientID %>", "<%=hidPackage1_NoofStay_AP.ClientID %>", "<%=hidPackage2_NoofStay_AP.ClientID %>", "<%=hidPackage3_NoofStay_AP.ClientID %>", "<%=hidPackage4_NoofStay_AP.ClientID %>")
        var PkgCntControl = new Array("<%=txtPackage_Count_AP.ClientID %>", "<%=txtPackage1_Count_AP.ClientID %>", "<%=txtPackage2_Count_AP.ClientID %>", "<%=txtPackage3_Count_AP.ClientID %>", "<%=txtPackage4_Count_AP.ClientID %>");
        var PkgSubTotControl = new Array("<%=lblPackage_SubTotal_AP.ClientID %>", "<%=lblPackage1_SubTotal_AP.ClientID %>", "<%=lblPackage2_SubTotal_AP.ClientID %>", "<%=lblPackage3_SubTotal_AP.ClientID %>", "<%=lblPackage4_SubTotal_AP.ClientID %>");
        var pkgNoofStayCountControl = new Array("<%=hidPackage_NoofStay_Count.ClientID %>", "<%=hidPackage1_NoofStay_Count.ClientID %>", "<%=hidPackage2_NoofStay_Count.ClientID %>", "<%=hidPackage3_NoofStay_Count.ClientID %>", "<%=hidPackage4_NoofStay_Count.ClientID %>")
        var txtHidstayhid = new Array("<%=txtHidstay.ClientID %>", "<%=txtHidstay1.ClientID %>", "<%=txtHidstay2.ClientID %>", "<%=txtHidstay3.ClientID %>", "<%=txtHidstay4.ClientID %>")
        for (i = 0; i < TxtControl.length; i++) {
            if (txtid == TxtControl[i]) {

                document.getElementById(PkgCntControl[i]).value = "";
                document.getElementById(PkgSubTotControl[i]).value = "";
                document.getElementById(pkgNoofStayControl[i]).value = noofStay;
                document.getElementById(pkgNoofStayCountControl[i]).value = noofstayCount;
                document.getElementById(txtHidstayhid[i]).value = "";
                if (noofStay.toLowerCase() == "yes") {
                    document.getElementById(PkgCntControl[i]).disabled = false;
                }
                else {
                    document.getElementById(PkgCntControl[i]).disabled = true;

                }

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
                    // ddl.options[1] = pkgRate;
                    for (j = 0; j < pkgRate.length; j++) {
                        if (pkgRate[j].length > 0) {
                            theOption = new Option;
                            theOption.text = pkgRate[j];
                            theOption.value = pkgRate[j];
                            ddl.options[j + 1] = theOption;
                        }
                    }
                }
                else {
                    document.getElementById(txtid).value = "";
                }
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

    }

    function ValidatePackagename(control, ddlcontrol, ddlpkgCntCtrl) {
        if (control.value.length > 0) {
            if (!isvalid) {
                alert('Please Enter Valid Packagename');
                control.value = "";
                var theOption = new Option;
                theOption.text = "Select";
                theOption.value = "Select";
                ddlcontrol.options[0] = theOption;
                ddlcontrol.options[1] = theOption;
                ddlpkgCntCtrl.value = "0";
                isvalid = true;
                CalculateTrCost();
                return false;
            }
        }
        else {
            var theOption = new Option;
            theOption.text = "Select";
            theOption.value = "Select";
            ddlcontrol.options[0] = theOption;
            ddlcontrol.options[1] = theOption;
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
        var PkgCntControl = new Array("<%=txtPackage_Count_AP.ClientID %>", "<%=txtPackage1_Count_AP.ClientID %>", "<%=txtPackage2_Count_AP.ClientID %>", "<%=txtPackage3_Count_AP.ClientID %>", "<%=txtPackage4_Count_AP.ClientID %>", "<%=txtPackage5_Count_AP.ClientID %>", "<%=txtPackage6_Count_AP.ClientID %>", "<%=txtPackage7_Count_AP.ClientID %>", "<%=txtPackage8_Count_AP.ClientID %>", "<%=txtPackage9_Count_AP.ClientID %>", "<%=txtPackage10_Count_AP.ClientID %>", "<%=txtPackage11_Count_AP.ClientID %>", "<%=txtPackage12_Count_AP.ClientID %>", "<%=txtPackage13_Count_AP.ClientID %>", "<%=txtPackage14_Count_AP.ClientID %>", "<%=txtPackage15_Count_AP.ClientID %>", "<%=txtPackage16_Count_AP.ClientID %>", "<%=txtPackage17_Count_AP.ClientID %>", "<%=txtPackage18_Count_AP.ClientID %>", "<%=txtPackage19_Count_AP.ClientID %>");
        var PkgSubTotControl = new Array("<%=lblPackage_SubTotal_AP.ClientID %>", "<%=lblPackage1_SubTotal_AP.ClientID %>", "<%=lblPackage2_SubTotal_AP.ClientID %>", "<%=lblPackage3_SubTotal_AP.ClientID %>", "<%=lblPackage4_SubTotal_AP.ClientID %>", "<%=lblPackage5_SubTotal_AP.ClientID %>", "<%=lblPackage6_SubTotal_AP.ClientID %>", "<%=lblPackage7_SubTotal_AP.ClientID %>", "<%=lblPackage8_SubTotal_AP.ClientID %>", "<%=lblPackage9_SubTotal_AP.ClientID %>", "<%=lblPackage10_SubTotal_AP.ClientID %>", "<%=lblPackage11_SubTotal_AP.ClientID %>", "<%=lblPackage12_SubTotal_AP.ClientID %>", "<%=lblPackage13_SubTotal_AP.ClientID %>", "<%=lblPackage14_SubTotal_AP.ClientID %>", "<%=lblPackage15_SubTotal_AP.ClientID %>", "<%=lblPackage16_SubTotal_AP.ClientID %>", "<%=lblPackage17_SubTotal_AP.ClientID %>", "<%=lblPackage18_SubTotal_AP.ClientID %>", "<%=lblPackage19_SubTotal_AP.ClientID %>");
        var pkgNoofStayControl = new Array("<%=hidPackage_NoofStay_AP.ClientID %>", "<%=hidPackage1_NoofStay_AP.ClientID %>", "<%=hidPackage2_NoofStay_AP.ClientID %>", "<%=hidPackage3_NoofStay_AP.ClientID %>", "<%=hidPackage4_NoofStay_AP.ClientID %>", "<%=hidPackage5_NoofStay_AP.ClientID %>", "<%=hidPackage6_NoofStay_AP.ClientID %>", "<%=hidPackage7_NoofStay_AP.ClientID %>", "<%=hidPackage8_NoofStay_AP.ClientID %>", "<%=hidPackage9_NoofStay_AP.ClientID %>", "<%=hidPackage10_NoofStay_AP.ClientID %>", "<%=hidPackage11_NoofStay_AP.ClientID %>", "<%=hidPackage12_NoofStay_AP.ClientID %>", "<%=hidPackage13_NoofStay_AP.ClientID %>", "<%=hidPackage14_NoofStay_AP.ClientID %>", "<%=hidPackage15_NoofStay_AP.ClientID %>", "<%=hidPackage16_NoofStay_AP.ClientID %>", "<%=hidPackage17_NoofStay_AP.ClientID %>", "<%=hidPackage18_NoofStay_AP.ClientID %>", "<%=hidPackage19_NoofStay_AP.ClientID %>");
        debugger
        var DdlControl = new Array("<%=DdlPackageRate_AP.ClientID %>", "<%=DdlPackageRat1_AP.ClientID %>", "<%=DdlPackageRat2_AP.ClientID %>", "<%=DdlPackageRat3_AP.ClientID %>", "<%=DdlPackageRat4_AP.ClientID %>", "<%=DdlPackageRat5_AP.ClientID %>", "<%=DdlPackageRat6_AP.ClientID %>", "<%=DdlPackageRat7_AP.ClientID %>", "<%=DdlPackageRat8_AP.ClientID %>", "<%=DdlPackageRat9_AP.ClientID %>", "<%=DdlPackageRat10_AP.ClientID %>", "<%=DdlPackageRat11_AP.ClientID %>", "<%=DdlPackageRat12_AP.ClientID %>", "<%=DdlPackageRat13_AP.ClientID %>", "<%=DdlPackageRat14_AP.ClientID %>", "<%=DdlPackageRat15_AP.ClientID %>", "<%=DdlPackageRat15_AP.ClientID %>", "<%=DdlPackageRat16_AP.ClientID %>", "<%=DdlPackageRat17_AP.ClientID %>", "<%=DdlPackageRat18_AP.ClientID %>", "<%=DdlPackageRat19_AP.ClientID %>");
        var trcost = 0;
        for (var i = 0; i < DdlControl.length; i++) {
            if (document.getElementById(DdlControl[i])) {
                var pkgrate = document.getElementById(DdlControl[i]).value;
                var pkgcnt = document.getElementById(PkgCntControl[i]).value;
                var pkgNoofStay = document.getElementById(pkgNoofStayControl[i]).value;


                document.getElementById(PkgSubTotControl[i]).value = "";
                if ((pkgrate.length > 1) && (pkgrate != "Select")) {
                    var subTotal = 0;
                    if (pkgNoofStay.toLowerCase() == "yes") {
                        if (pkgcnt.length > 0 && pkgcnt != "0") {
                            subTotal = parseFloat(pkgrate) * parseFloat(pkgcnt);
                        }
                    }
                    else {
                        subTotal = parseFloat(pkgrate);
                    }

                    document.getElementById(PkgSubTotControl[i]).value = subTotal
                    trcost += parseFloat(subTotal);
                }
            }
        }
        if (document.getElementById("txtHigenddrugApprovalamt").value.length > 0) {
            trcost = Math.round(trcost) + parseFloat(document.getElementById("txtHigenddrugApprovalamt").value)
        }
        if (document.getElementById("txtInvestigationApprovalamt").value.length > 0) {
            trcost = Math.round(trcost) + parseFloat(document.getElementById("txtInvestigationApprovalamt").value)
        }
        trcost = Math.round(trcost);
        document.getElementById("txttcost_AP").value = trcost;
    }

</script>

</head>
<body ondragstart="return false" draggable="false" oncontextmenu="return false" onload="hidecell();" > 
 <form id="form1" runat="server" autocomplete="off">
 <ajaxToolkit:ToolkitScriptManager ID="ScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager> 
<a id="a_ppnhome" href="../PPN/TPA/UI/TPAClaimInbox.aspx" class="formbutton" runat="server"> &nbsp; Home &nbsp; </a> 
&nbsp; &nbsp; &nbsp;
<asp:HyperLink ID="HyperLinkRefId" Target="_blank" runat="server" Text="PreAuth Information" CssClass="headerContent"></asp:HyperLink> 
&nbsp; <a id="a_ViewClaims" runat="server" target="_blank" class="headerContent" visible="false">Previous Claims</a>
     &nbsp;
    <asp:LinkButton ID="preDocument" runat="server" Text="Preauth Documents " OnClick="preDocument_Click" ForeColor="blue"  class="headerContent" Visible="False"  ></asp:LinkButton>&nbsp;&nbsp;
    <asp:LinkButton ID="claimDocument" runat="server" Text="Claims Documents" OnClick="claimDocument_Click" ForeColor="blue"  class="headerContent" Visible="False"  ></asp:LinkButton>
&nbsp;&nbsp;<asp:LinkButton ID="btnCaseWithHeld"  runat="server" OnClick="btnCaseWithHeld_Click" class="headerContent" ForeColor="blue" Text="Case Withheld" Visible="false" Font-Underline="true"></asp:LinkButton>
 <div style="width:100%;" class="headerContent"> Online Claims Processing Web Form  &nbsp; &nbsp; 
     Ref ID: <asp:Label ID="lblRefId" runat="server"></asp:Label> &nbsp; &nbsp;
     <asp:Label ID="lblEmergencySubmit_Text" runat="server" Visible="false"></asp:Label>
     <asp:Label ID="lblEmergencySubmit_Time" runat="server" Visible="false"></asp:Label>&nbsp; &nbsp; 
     <asp:Label ID="LblLockedBy" runat="server" ForeColor="red"></asp:Label> 
 </div>
 <asp:GridView ID="HistoryGridView" runat="server" Width="100%" CssClass="content" RowStyle-HorizontalAlign="Center" OnRowDataBound="HistoryGridView_RowDataBound"
 AutoGenerateColumns="False">
 <HeaderStyle CssClass="gridheader1" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns>
 <asp:HyperLinkField DataTextField="historyid" DataNavigateUrlFields="historyid,refno"
 DataNavigateUrlFormatString="ClaimHistory.aspx?refno={1}&amp;historyid={0}"
 HeaderText="History Id" />
 <asp:BoundField DataField="HOSPCLAIMREQ" HeaderText="Hospital Request" />
 <asp:BoundField DataField="CLAIMRESPSTATUS" HeaderText="Payer Response" />
 <asp:BoundField DataField="CLAIMSTATUS" HeaderText="Claim Status" />
 <asp:BoundField DataField="CLAIMSUBTIME" HeaderText="Submission Time" />
 <asp:BoundField DataField="CLAIMPROTIME" HeaderText="Process Time" />
 <asp:BoundField DataField="CLAIMAPPAMOUNT" HeaderText="Approved Amount" />
<asp:TemplateField HeaderText="Remarks"> 
 <ItemTemplate>
 <asp:LinkButton ID="lblRemarks" runat="server" Text="View"   OnClick="lblRemarks_Click" ></asp:LinkButton>
 </ItemTemplate>
 </asp:TemplateField>
 </Columns>
 </asp:GridView>
 <div style="width:100%;" class="gridheader">Patient Information</div>
 <table style="width:100%;" class="contents">
 <tr>
 <td class="contentField" style="width:25%;">Patient Name</td>
 <td style="width:25%;"> <asp:Label ID="TextBox1" runat="server" ></asp:Label></td>
 <td class="contentField" style="width:25%;"> <asp:Label ID="LblTPAIdH" runat="server">URN Number</asp:Label>
 </td>
 <td style="width:25%;"><asp:Label ID="TextBox2" runat="server" ></asp:Label>
 <asp:HyperLink ID="HLFindIdData" runat="server" Text="Member Data" NavigateUrl="" Target="_blank"></asp:HyperLink>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 <asp:Label ID="LblcardHolder1" runat="server"></asp:Label></td>
 <td><asp:Label ID="TextBox3" runat="server" ></asp:Label></td>
 <td class="contentField">
 <asp:Label ID="lblcardno" runat="server"></asp:Label></td>
 <td><asp:Label ID="TextBox4" runat="server" ></asp:Label>
 
 <asp:LinkButton runat="server" Text="Card Data" ID="LBFindCardData" OnClientClick="return ShowPopup();" ></asp:LinkButton>
 </td>
 </tr>
 
 <tr>
    <td class="contentField">Enrolled Type</td>
    <td class="content" ><asp:Label ID="lblEnrolmentTypeDesc" runat="server" /> 
    <asp:HiddenField ID="hidEnrolmentType" runat="server" />                
    </td>
    <%--Karthick Aadhar Card No on 19/01/2015--%>
    <td class="contentField"><asp:Label id="lblAadharText" runat="server" style="width: 85%;" Visible="false"></asp:Label></td>
    <td class="content"><asp:Label id="LblAadharCardNo" runat="server" style="width: 85%;" Visible="false"></asp:Label></td>
</tr> 

<tr class="contentBack">
<td class="contentField">Aadhaar Seeding</td>
<td class="content" ><asp:Label ID="lblAadhaarSeeding" runat="server" /> 
<asp:HiddenField ID="hidAadhaarSeeding" runat="server" />
</td>
<td class="contentField">Payer Zone</td>
<td class="content">
 <asp:Label ID="LblPayerZone" runat="server" ></asp:Label></td>
</tr>

<tr style="display:none">
    <td colspan="4">
         <table style="width:100%">
            <tr>
                <td style="width: 25%;" class="contentField">Sex</td>
                <td style="width: 25%;" ><asp:Label ID="lblsex" runat="server"></asp:Label></td>
                <td style="width: 25%;" class="contentField">Date of Birth of the Member</td>
                <td style="width: 25%;" ><asp:Label ID="lblDateOfBirth" runat="server"></asp:Label></td>
            </tr>

            <tr>               
                <td style="width: 25%;" class="contentField">Age</td>
                <td style="width: 25%;"><asp:Label ID="lblage" runat="server"></asp:Label>
                    <asp:HiddenField ID="hidTotalClaimAmount" runat="server" Value="0"></asp:HiddenField>
                </td>
                  <td class="contentField">Address</td>
                <td><asp:Label ID="lbladdr" runat="server"></asp:Label></td>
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

            <tr class="contentBack">           
                <td class="contentField">Mobile No.</td>
                <td><asp:Label ID="lblmobile" runat="server"></asp:Label></td>
                <td class="contentField"></td>
                <td></td>
            </tr>
             
         </table>
    </td>
</tr>
      
 <tr>
 <td class="contentField">Patient IP No.</td>
 <td><asp:Label ID="TextBox5" runat="server" ></asp:Label></td>
 <td class="contentField">
 Hospital</td>
 <td>
 <asp:Label ID="LblHospital" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack" id="Tr_Employer" runat="server">
 <td class="contentField">
 <asp:Label ID="lblemployer" runat="server">Employer/Corporate</asp:Label></td>
 <td><asp:Label ID="TextBox7" runat="server" ></asp:Label></td>
 <td class="contentField">
 <asp:Label ID="Lblempid" runat="server">Employee Id
    </asp:Label>
    </td>
 <td><asp:Label ID="TextBox8" runat="server" ></asp:Label></td>
 </tr>
 <tr id="TR_PolicyProduct" runat="server">
 <td class="contentField">
 <asp:Label ID="lblcardholder" runat="server">Employee/ Primary Insured/ Main Member Name</asp:Label></td>
 <td>
 <asp:Label ID="lblempname" runat="server"></asp:Label></td>
 
 <td class="contentField">
 <asp:Label ID="lblcardtype" runat="server"></asp:Label></td>
 <td>
 <asp:Label ID="lblpoltype" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 PreAuth Authorization No.</td>
 <td>
 <asp:Label ID="Label9" runat="server"></asp:Label></td>
 <td class="contentField">
 <asp:Label ID="LblPayerDispensary" runat="server"></asp:Label></td>
 <td>
 <asp:Label ID="Lblcghsdisp1" runat="server"></asp:Label></td>
 </tr>
 <tr>
 <td class="contentField">
 Pre-Auth Status</td>
 <td>
 <asp:Label ID="lblpreauth" runat="server" CssClass="bluecontentbold"></asp:Label></td>
 <td class="contentField">
 Pre-Auth Amount</td>
 <td> <asp:Label ID="lblpreauthamt" runat="server" CssClass="bluecontentbold"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Admission Date and Time</td>
 <td><asp:Label ID="lbladmittime" runat="server"></asp:Label> </td>
 <td class="contentField">
 First Occurence Date</td>
 <td><asp:Label ID="FODateTB" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField">
 Discharge Date and Time</td>
 <td>
 <asp:Label ID="Label1" runat="server"></asp:Label>
</td>
 <td class="contentField">
 Patient Status</td>
 <td><asp:Label ID="TextBox9" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >FollowUp Date</td>
 <td><asp:Label ID="lblFollowupDate" runat="server" ></asp:Label></td>
 <td class="contentField" ></td>
 <td ></td>
 </tr>
 <tr>
  <td class="contentField">Treatment Type</td>
 <td><asp:Label ID="lblTreatmentType" runat="server"></asp:Label></td>
 <td class="contentField">Surgery Date and Time</td>
 <td><asp:Label ID="lblSurgeryDate" runat="server"></asp:Label></td>
 </tr>

 <tr>
 <td class="contentField">Treating Doctor 1(Dr.)</td>
 <td>
 <asp:Label ID="lbldoctor1" runat="server" ></asp:Label></td>
 <td class="contentField">Doctors Specialization 1</td>
 <td>
     <asp:Label ID="lblDocDesign1" runat="server" ></asp:Label></td>
 </tr>

 <tr>
 <td class="contentField">Doctor Registration No. 1</td>
 <td>
 <asp:Label ID="lblregistrationno1" runat="server" ></asp:Label>
     </td>
 <td class="contentField">Doctor&#39;s Phone No. 1</td>
 <td>
 <asp:Label ID="lbldphone1" runat="server" ></asp:Label></td>
 </tr>

 <tr>
 <td class="contentField">Treating Doctor 2(Dr.)</td>
 <td>
 <asp:Label ID="lbldoctor2" runat="server" ></asp:Label>
     </td>
 <td class="contentField">Doctors Specialization 2</td>
 <td>
     <asp:Label ID="lblDocDesign2" runat="server" ></asp:Label></td>
 </tr>

 <tr>
 <td class="contentField">Doctor Registration No. 2</td>
 <td>
 <asp:Label ID="lblregistrationno2" runat="server" ></asp:Label></td>
 <td class="contentField">Doctor&#39;s Phone No. 2</td>
 <td>
 <asp:Label ID="lbldphone2" runat="server" ></asp:Label></td>
 </tr>

 <tr>
 <td class="contentField">Treating Doctor 3(Dr.)</td>
 <td>
 <asp:Label ID="lbldoctor3" runat="server" ></asp:Label>
     </td>
 <td class="contentField">Doctors Specialization 3</td>
 <td>
     <asp:Label ID="lblDocDesign3" runat="server" ></asp:Label></td>
 </tr>

 <tr>
 <td class="contentField">Doctor Registration No. 3</td>
 <td>
 <asp:Label ID="lblregistrationno3" runat="server" ></asp:Label></td>
 <td class="contentField">Doctor&#39;s Phone No. 3</td>
 <td>
 <asp:Label ID="lbldphone3" runat="server" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Principal Diagnosis</td>
 <td colspan="3"><asp:Label ID="TextBox10" runat="server" ></asp:Label>
 </td>
 
 </tr>
 <tr id="TR_Diff1" runat="server">
 <td class="contentField">
 Differential Diagnosis</td>
 <td colspan="3">
 <asp:Label ID="TextBox11" runat="server" ></asp:Label>
 </td>
 
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Final Diagnosis</td>
 <td colspan="3">
 <asp:Label ID="TextBox12" runat="server" ></asp:Label>
 </td>
 </tr>
 <tr>
 <td class="contentField">
 Procedure Code</td>
 <td ><asp:Label ID="TextBox13" runat="server" ></asp:Label></td>
 <td class="contentField">
 Patient Paid Amount</td>
 <td><asp:Label ID="TextBox14" runat="server" CssClass="bluecontentbold" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">Procedure description</td>
 <td colspan="3">
 <asp:Label ID="TextBox15" runat="server" ></asp:Label>
 </td>
 </tr>
  
<tr>
<td class="contentField">Implants Used</td>
<td colspan="3"> <asp:Label ID="lblImplantsUsed" runat="server"></asp:Label></td>
</tr>

 <tr class="contentBack" id="tr_Implants" runat="server">
<td><asp:Label ID="lblImplantsOption_hdr" runat="server" Text="Implants Option" visible="false"></asp:Label></td>
<td><asp:Label ID="lblImplantsOption" runat="server" visible="false"></asp:Label></td>
<td><asp:Label ID="lblNoOfStendUsed_hdr" runat="server" Text="No of Stend Used" visible="false"></asp:Label></td>
<td><asp:Label ID="lblNoOfStendUsed" runat="server" visible="false"></asp:Label></td>
</tr>

<tr>
<td colspan="4">
    <table style="width:100%">
    <tr id="tr_implants_hdr" runat="server">
         <td style="width:15%;" class="contentField">Implants Type</td>
         <td style="width:20%;" class="contentField">Name/Brand Name/Model</td>
         <td style="width:20%;" class="contentField">Bar Code Number</td>
         <td style="width:15%;" class="contentField">Expiry Date</td>
         <td style="width:30%;" class="contentField">Upload Bar Code Image or Sticker (pdf/jpeg)</td>
    </tr>
    <tr id="tr_implants1" runat="server" visible="false">
         <td style="width:20%;"><asp:Label ID="lblImplantsType" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsName" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsBarCodeNo" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsExpiryDate" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:LinkButton ID="lnkUploadFileImplants" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants"></asp:LinkButton></td>
    </tr>
    <tr id="tr_implants2" runat="server" visible="false">
         <td style="width:20%;"><asp:Label ID="lblImplantsType2" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsName2" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsBarCodeNo2" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsExpiryDate2" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:LinkButton ID="lnkUploadFileImplants2" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants2"></asp:LinkButton></td>
    </tr>
    <tr id="tr_implants3" runat="server" visible="false">
         <td style="width:20%;"><asp:Label ID="lblImplantsType3" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsName3" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsBarCodeNo3" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsExpiryDate3" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:LinkButton ID="lnkUploadFileImplants3" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants3"></asp:LinkButton></td>
    </tr>
    <tr id="tr_implants4" runat="server" visible="false">
         <td style="width:20%;"><asp:Label ID="lblImplantsType4" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsName4" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsBarCodeNo4" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsExpiryDate4" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:LinkButton ID="lnkUploadFileImplants4" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants4"></asp:LinkButton></td>
    </tr>
    <tr id="tr_implants5" runat="server" visible="false">
         <td style="width:20%;"><asp:Label ID="lblImplantsType5" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsName5" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsBarCodeNo5" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:Label ID="lblImplantsExpiryDate5" runat="server" ></asp:Label></td>
         <td style="width:20%;"><asp:LinkButton ID="lnkUploadFileImplants5" runat="server" OnCommand="lnkUploadFileImplants_Command" CommandArgument="lnkUploadFileImplants5"></asp:LinkButton></td>
    </tr>
    </table>
</td>
</tr>

     <tr>
<td class="contentField">
Highend Committee Approved Reference id</td>
<td><asp:Label ID="lblhighendrefid" runat="server"></asp:Label></td>
</tr>
  
  <tr id="TR_CommteAppFile" runat="server" visible="false" >
<td class="contentField" >Upload Commite Approved File</td>
<td colspan="3" class="bluecontentbold">
 <asp:LinkButton ID="lnkCommteAppFile" runat="server"  OnClick="lnkCommteAppFile_Click"></asp:LinkButton>
 <asp:HiddenField ID="hidCommteAppFile" runat="server" Value="1"/>
</td>
</tr>
 
   <tr>
                <td colspan="4">
                    &nbsp;
  <a id="a_intMessages" runat="server" target="_blank" class="headerContent">
                            <img runat="server" alt="Internal Messages" id="ImgInternalmsg" src="~/images/ReadMail.gif"
                                style="vertical-align: middle; border: 0;" />Internal Messages</a>
                </td>
            </tr>
 <td colspan="4">
 
 <asp:Button ID="LbDownloadAll" Text="Download Consolidated Claims File" OnClick="LbDownloadAll_OnClick" runat="server" CssClass="formbutton" Width="280px"></asp:Button>
     <br />
 <asp:GridView ID="GridViewShowUploadedFiles5" runat="server" AutoGenerateColumns="False" CssClass="content"
 OnSelectedIndexChanged="GridViewShowUploadedFiles5_SelectedIndexChanged" 
 Width="100%">
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="Discharge Summary Reports" >
 <HeaderStyle Width="38%" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" >
 <HeaderStyle Width="50%" />
 </asp:BoundField>
 <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True" >
<HeaderStyle Width="12%" />
 </asp:CommandField>
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 <br /> 
 <asp:GridView ID="GridViewShowUploadedFiles1" runat="server" AutoGenerateColumns="False" CssClass="content"
 OnSelectedIndexChanged="GridViewShowUploadedFiles_SelectedIndexChanged" 
 Width="100%">
 <AlternatingRowStyle BackColor="GhostWhite" />
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="Claim Reports" >
 <HeaderStyle Width="38%" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" >
 <HeaderStyle Width="50%" />
 </asp:BoundField>
 <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True" >
<HeaderStyle Width="12%" />
 </asp:CommandField>
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 <br />
 <asp:GridView ID="GridViewShowUploadedFiles2" runat="server" AutoGenerateColumns="False" CssClass="content"
 Width="100%" OnSelectedIndexChanged="GridViewShowUploadedFiles2_SelectedIndexChanged">
 <AlternatingRowStyle BackColor="GhostWhite" />
 
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="Investigation Reports" >
 <HeaderStyle Width="38%" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" >
 <HeaderStyle Width="50%" />
 </asp:BoundField>
 <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True" >
<HeaderStyle Width="12%" />
 </asp:CommandField>
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 <br />
 <asp:GridView ID="GridViewShowUploadedFiles3" runat="server" AutoGenerateColumns="False" CssClass="content"
 Width="100%" OnSelectedIndexChanged="GridViewShowUploadedFiles3_SelectedIndexChanged">
 <AlternatingRowStyle BackColor="GhostWhite" />
 
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="Billing Information" >
 <HeaderStyle Width="38%" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" >
 <HeaderStyle Width="50%" />
 </asp:BoundField>
 <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True" >
<HeaderStyle Width="12%" />
 </asp:CommandField>
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 <br />
 <asp:GridView ID="GridViewShowUploadedFiles4" runat="server" AutoGenerateColumns="False" CssClass="content"
 Width="100%" OnSelectedIndexChanged="GridViewShowUploadedFiles4_SelectedIndexChanged">
 <AlternatingRowStyle BackColor="GhostWhite" />
 
 <Columns>
 <asp:BoundField DataField="uploadedfiles" HeaderText="More Information Files" >
<HeaderStyle Width="38%" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" >
<HeaderStyle Width="50%" />
 </asp:BoundField>
 <asp:CommandField HeaderText="Download" SelectText="Download" ShowSelectButton="True" >
 <HeaderStyle Width="12%" />
</asp:CommandField>
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 <br />
 <asp:GridView ID="GridUploadVedio" runat="server" AutoGenerateColumns="False" CssClass="content" Width="100%" OnSelectedIndexChanged="GridUploadVedio_SelectedIndexChanged" >
 <AlternatingRowStyle BackColor="GhostWhite" /> 
 <Columns>
 <asp:BoundField DataField="uploadedvediosfiles" HeaderText="Uploaded Vedios Files" >
 <HeaderStyle Width="40%" />
 </asp:BoundField>
 <asp:BoundField DataField="remarks" HeaderText="Remarks" >
 <HeaderStyle Width="45%" />
 </asp:BoundField>
 <asp:CommandField ShowSelectButton="True" HeaderText="Download" SelectText="Download" />
 </Columns>
 <HeaderStyle CssClass="gridheader" HorizontalAlign="Left" />
 </asp:GridView>
 </td> 
 </tr>
 <tr>
 <td class="contentField">
 </td>
 <td></td>
 <td class="contentField"></td>
 <td></td>
 </tr>
 
  <tr class="gridheader" runat="server" id="TR_fieldDoc2">
 <td>Assigned Doctor
 </td>
 <td>Remarks
 </td>
 <td>Assigned By
 </td>
 <td> Assign Time
 </td>
 
 </tr>
 <tr runat="server" id="TR_fieldDoc3">
 <td> <asp:Label ID="LblAssignedDoc" runat="server"></asp:Label>
 </td>
 <td><asp:Label ID="LblAssignDocRem" runat="server"></asp:Label>
 </td>
 <td><asp:Label ID="LblAssignedBy" runat="server"></asp:Label>
 </td>
 <td><asp:Label ID="LblAssignedOn" runat="server"></asp:Label>
 </td>
 </tr> 
 <tr  class="gridheader" runat="server" id="TR_fieldDoc">
 <td>Field Doctor Report
 </td>
 <td>Field Doctor Remarks
 </td>
 <td>Doctor Name
 </td>
 <td> Report Time
 </td>
   
 </tr>
 <tr  runat="server" id="TR_fieldDoc1">
 <td> <asp:LinkButton ID="LBFieldReport" runat="server" OnClick="LBFieldReport_Click"></asp:LinkButton> 
 </td>
 <td><asp:Label ID="LblFieldRem" runat="server"></asp:Label>
 </td>
 <td><asp:Label ID="LblFieldDoctor" runat="server"></asp:Label>
 </td>
 <td><asp:Label ID="LblReoprtTime" runat="server"></asp:Label>
 </td>
 </tr>
 
 <tr id="Detailedserv" runat="server" class="headerContent" style="height:20px">
 <td colspan="3" >
 Detailed Services & Billing Break Up
 </td>
 <td>
<%--  <asp:UpdatePanel id="UpdatePanel2" runat="server" UpdateMode="Conditional">
<contenttemplate>--%>
<%--<ul>--%>
<asp:LinkButton ID="lnkMoUs" runat="server" OnClick="lnkMoUs_Click" CssClass="formbutton">Package MoU File</asp:LinkButton>
 <asp:LinkButton ID="View_PackageRate" runat="server" OnClick="View_PackageRate_Click" CssClass="formbutton">View Package Rate</asp:LinkButton>
<%--</ul>--%>
  <asp:Label ID="LblHospcode" runat="server" Visible="False"></asp:Label> 
<%-- </contenttemplate>
 </asp:UpdatePanel>--%>
 </td>
 </tr>
 <tr>
 <td colspan="4">
 <table style="width:100%;" class="contents">
 
 <tr class="headerContent2" id="Servicemain" runat="server">
 <td style="width:10%;">Service Description</td>
 <td style="width:22%;"> Details</td>
 <td style="width:79px;"> Bill Amount<sup>*</sup></td>
 <td style="width:10%;"> Is Part of Package<sup>*</sup></td>
 <td style="width:10%;">Package Confirmation<sup>*</sup></td>
 <td style="width:9%;">Amount Payable<sup>*</sup></td>
 <td style="width:9%;">Amount Not Payable</td>
 <td style="width:22%;">Payer Remarks</td>
 </tr>
 <tr id="header1" runat="server"><td colspan="8" class="headerContent">
 Hospital / Nursing Home Charges
 </td>
 </tr>
 
 <tr class="contentBack" id="TR1" runat="server" >
 <td class="contentField">
 Room Rent<sup>*</sup></td>
 <td>
 <asp:Label ID="Details1" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt1" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl1" runat="server" >
 </asp:Label>
 </td>
 <td>
 <asp:RadioButtonList ID="Rbl72" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox166" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox167" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox168" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 
 </tr>
 <tr id="TR2" runat="server">
 <td class="contentField">
 Nursing Charges<sup>*</sup></td><td>
 <asp:Label ID="Details2" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt2" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl2" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl73" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox169" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox170" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox171" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR3" runat="server">
 <td class="contentField">
 ICU Charges</td><td>
 <asp:Label ID="Details3" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt3" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl3" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl74" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox172" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox173" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox174" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR4" runat="server">
 <td class="contentField">
 ICU Nursing Charges</td><td>
 <asp:Label ID="Details4" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt4" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl4" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl75" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox175" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox176" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox177" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR5" runat="server">
 <td class="contentField">
 Labour Room Charges</td><td>
 <asp:Label ID="Details5" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt5" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl5" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl76" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox178" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox179" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox180" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR6" runat="server">
 <td class="contentField">
 Post operative Charges</td><td>
 <asp:Label ID="Details6" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt6" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl6" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl77" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox181" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox182" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox183" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
<tr class="contentBack" id="TRow2" runat="server">
<td >
</td>
<td></td>
<td class="contentField" >
<asp:Label ID="Label2" runat="server"></asp:Label></td>
<td></td>
<td></td>
<td class="contentField"><asp:Label ID="TextBox384" runat="server" Width="97%"></asp:Label></td>
<td class="contentField"><asp:Label ID="LblNonPay1" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
<td></td>
</tr>
<tr id="header2" runat="server">
 <td colspan="8" class="headerContent2">
Consultant Charges
 </td>
 </tr>
 <tr id="TR7" runat="server">
 <td class="contentField">
 Specialist<sup>*</sup></td><td>
 <asp:Label ID="Details7" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt7" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl7" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl78" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox184" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox185" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox186" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR8" runat="server">
 <td class="contentField">
 Visit Charges</td><td>
 <asp:Label ID="Details8" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt8" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl8" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl79" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox187" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox188" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox189" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR9" runat="server">
 <td class="contentField">
 DMO Charges</td><td>
 <asp:Label ID="Details9" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt9" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl9" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl80" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox190" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox191" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox192" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR10" runat="server">
 <td class="contentField">
 Medical Attendance</td><td>
 <asp:Label ID="Details10" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt10" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl10" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl81" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox193" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox194" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox195" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR11" runat="server">
 <td class="contentField">
 Duty Doctors</td><td>
 <asp:Label ID="Details11" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt11" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl11" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl82" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox196" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox197" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox198" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR12" runat="server">
 <td class="contentField">
 Surgeon Charges</td><td>
 <asp:Label ID="Details12" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt12" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl12" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl83" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox199" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox200" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox201" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR13" runat="server">
 <td class="contentField">
 Asistant Surgeon</td><td>
 <asp:Label ID="Details13" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt13" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl13" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl84" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox202" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox203" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox204" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR14" runat="server">
 <td class="contentField">
 Anaesthaetist Charges</td><td>
 <asp:Label ID="Details14" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt14" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl14" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl85" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox205" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox206" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox207" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR15" runat="server">
 <td class="contentField">
 Other Consultation Charges</td><td>
 <asp:Label ID="Details15" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt15" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl15" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl86" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox208" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox209" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox210" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
<tr class="contentBack" id="TRow3" runat="server">
<td ></td>
<td></td>
<td class="contentField" >
<asp:Label ID="Label3" runat="server"></asp:Label></td>
<td></td>
<td></td>
<td class="contentField"><asp:Label ID="TextBox385" runat="server" Width="97%"></asp:Label></td>
<td class="contentField"><asp:Label ID="LblNonPay2" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
<td></td>
</tr>
 <tr id="header3" runat="server">
 <td colspan="8" class="headerContent2">
Investigation / Lab Charges
 </td>
 </tr>
 
 <tr id="TR16" runat="server">
 <td class="contentField" >
 X-Ray</td><td>
 <asp:Label ID="Details16" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt16" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl16" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl87" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox211" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox212" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox213" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR17" runat="server">
 <td class="contentField">
 ECG</td><td>
 <asp:Label ID="Details17" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt17" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl17" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl88" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox214" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox215" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox216" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR18" runat="server">
 <td class="contentField">
 USG</td><td>
 <asp:Label ID="Details18" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt18" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl18" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl89" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox217" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox218" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox219" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR19" runat="server">
 <td class="contentField" style="height: 41px">
 MRI/CT/PET</td><td style="height: 41px">
 <asp:Label ID="Details19" runat="server" ></asp:Label></td>
 <td style="width: 79px; height: 41px">
 <asp:Label ID="BillAmnt19" runat="server" ></asp:Label></td>
 <td style="height: 41px">
 <asp:Label ID="Rbl19" runat="server" >
 </asp:Label></td>
 <td style="height: 41px">
 <asp:RadioButtonList ID="Rbl90" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td style="height: 41px">
 <asp:TextBox ID="TextBox220" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td style="height: 41px">
 <asp:TextBox ID="TextBox221" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td style="height: 41px">
 <asp:TextBox ID="TextBox222" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR20" runat="server">
 <td class="contentField">
 HPE</td><td>
 <asp:Label ID="Details20" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt20" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl20" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl91" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox223" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox224" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox225" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR21" runat="server">
 <td class="contentField">
 LAB</td><td>
 <asp:Label ID="Details21" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt21" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl21" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl92" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox226" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox227" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox228" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR22" runat="server">
 <td class="contentField">
 Biochemistry</td><td>
 <asp:Label ID="Details22" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt22" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl22" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl93" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox229" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox230" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox231" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR23" runat="server">
 <td class="contentField">
 Haematology</td><td>
 <asp:Label ID="Details23" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt23" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl23" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl94" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox232" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox233" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox234" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR24" runat="server">
 <td class="contentField">
 Microbiology</td><td>
 <asp:Label ID="Details24" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt24" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl24" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl95" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox235" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox236" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox237" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR25" runat="server">
 <td class="contentField">
 Other Diagnostic Materials</td><td>
 <asp:Label ID="Details25" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt25" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl25" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl96" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox238" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox239" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox240" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TRow4" runat="server" class="contentField">
 <td >
 </td>
 <td></td>
 <td  >
 <asp:Label ID="Label4" runat="server"></asp:Label></td>
 <td></td>
 <td></td>
 <td  ><asp:Label ID="TextBox386" runat="server" Width="97%"></asp:Label></td>
 <td><asp:Label ID="LblNonPay3" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
 <td></td>
 </tr>
 <tr id="header4" runat="server">
 <td colspan="8" class="headerContent2">
Pharmary / Medicine Charges
 </td>
 </tr>
 <tr class="contentBack" id="TR26" runat="server">
 <td class="contentField" style="height: 41px">
 Blood Charges</td><td style="height: 41px">
 <asp:Label ID="Details26" runat="server" ></asp:Label></td>
 <td style="width: 79px; height: 41px">
 <asp:Label ID="BillAmnt26" runat="server" ></asp:Label></td>
 <td style="height: 41px">
 <asp:Label ID="Rbl26" runat="server" >
 </asp:Label></td>
 <td style="height: 41px">
 <asp:RadioButtonList ID="Rbl97" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td style="height: 41px">
 <asp:TextBox ID="TextBox241" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td style="height: 41px">
 <asp:TextBox ID="TextBox242" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td style="height: 41px">
 <asp:TextBox ID="TextBox243" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR27" runat="server">
 <td class="contentField">
 Medicines/Drugs<sup>*</sup></td><td>
 <asp:Label ID="Details27" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt27" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl27" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl98" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox244" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox245" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox246" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR28" runat="server">
 <td class="contentField">
 OT Consumables</td><td>
 <asp:Label ID="Details28" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt28" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl28" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl99" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox247" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox248" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox249" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR29" runat="server">
 <td class="contentField">
 Consumables</td><td>
 <asp:Label ID="Details29" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt29" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl29" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl100" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox250" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox251" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox252" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR30" runat="server">
 <td class="contentField">
 Implants</td><td>
 <asp:Label ID="Details30" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt30" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl30" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl101" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox253" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox254" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox255" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR31" runat="server">
 <td class="contentField">
 Miscellaneous Pharmacy Bills</td><td>
 <asp:Label ID="Details31" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt31" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl31" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl102" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox256" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox257" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox258" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR32" runat="server">
 <td class="contentField">
 Artificial Limbs</td><td>
 <asp:Label ID="Details32" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt32" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl32" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl103" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox259" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox260" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox261" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR33" runat="server">
 <td class="contentField">
 External Durable Appliances</td><td>
 <asp:Label ID="Details33" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt33" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl33" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl104" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox262" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox263" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox264" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR34" runat="server">
 <td class="contentField">
 IV Fluids</td><td>
 <asp:Label ID="Details34" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt34" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl34" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl105" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox265" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox266" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox267" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TRow5" runat="server" class="contentField">
 <td >
 </td>
 <td></td>
 <td >
 <asp:Label ID="Label5" runat="server"></asp:Label></td>
 <td></td>
 <td></td>
 <td><asp:Label ID="TextBox387" runat="server" Width="97%"></asp:Label></td>
 <td><asp:Label ID="LblNonPay4" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
 <td></td>
 </tr>
 <tr id="header5" runat="server">
 <td colspan="8" class="headerContent2">
Surgery Charges
 </td>
 </tr>
 <tr class="contentBack" id="TR35" runat="server">
 <td class="contentField">
 Operation Charges</td><td>
 <asp:Label ID="Details35" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt35" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl35" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl106" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox268" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox269" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox270" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR36" runat="server">
 <td class="contentField">
 Instrument Charges</td><td>
 <asp:Label ID="Details36" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt36" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl36" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl107" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox271" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox272" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox273" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR37" runat="server">
 <td class="contentField">
 Surgery Charges</td><td>
 <asp:Label ID="Details37" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt37" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl37" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl108" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox274" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox275" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox276" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR38" runat="server">
 <td class="contentField">
 OT Charges</td><td>
 <asp:Label ID="Details38" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt38" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl38" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl109" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox277" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox278" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox279" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR39" runat="server">
 <td class="contentField">
 Other Surgical Items</td><td>
 <asp:Label ID="Details39" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt39" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl39" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl110" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox280" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox281" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox282" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TRow6" runat="server" class="contentField">
 <td>
 </td>
 <td></td>
 <td >
 <asp:Label ID="Label6" runat="server"></asp:Label></td>
 <td></td>
 <td></td>
 <td ><asp:Label ID="TextBox388" runat="server" Width="97%"></asp:Label></td>
 <td><asp:Label ID="LblNonPay5" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
 <td></td>
 </tr>
 <tr id="header6" runat="server">
 <td colspan="8" class="headerContent2">
Miscellaneous Charges
 </td>
 </tr>
 <tr class="contentBack" id="TR40" runat="server">
 <td class="contentField">
 Dialysis Charges</td><td>
 <asp:Label ID="Details40" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt40" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl40" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl111" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox283" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox284" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox285" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR41" runat="server">
 <td class="contentField" style="height: 49px">
 Chemotherapy</td><td style="height: 49px">
 <asp:Label ID="Details41" runat="server" ></asp:Label></td>
 <td style="width: 79px; height: 49px">
 <asp:Label ID="BillAmnt41" runat="server" ></asp:Label></td>
 <td style="height: 49px">
 <asp:Label ID="Rbl41" runat="server" >
 </asp:Label></td>
 <td style="height: 49px">
 <asp:RadioButtonList ID="Rbl112" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td style="height: 49px">
 <asp:TextBox ID="TextBox286" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td style="height: 49px">
 <asp:TextBox ID="TextBox287" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td style="height: 49px">
 <asp:TextBox ID="TextBox288" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR42" runat="server">
 <td class="contentField">
 Radiotherapy</td><td>
 <asp:Label ID="Details42" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt42" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl42" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl113" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox289" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox290" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox291" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR43" runat="server">
 <td class="contentField">
 Admission</td><td>
 <asp:Label ID="Details43" runat="server" 
 ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt43" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl43" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl114" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox292" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox293" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox294" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR44" runat="server">
 <td class="contentField">
 Administration</td><td>
 <asp:Label ID="Details44" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt44" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl44" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl115" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox295" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox296" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox297" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR45" runat="server">
 <td class="contentField">
 Registration</td><td>
 <asp:Label ID="Details45" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt45" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl45" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl116" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox298" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox299" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox300" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR46" runat="server">
 <td class="contentField">
 Service Charges</td><td>
 <asp:Label ID="Details46" runat="server" 
 ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt46" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl46" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl117" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox301" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox302" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox303" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR47" runat="server">
 <td class="contentField">
 Telephone Charges</td><td>
 <asp:Label ID="Details47" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt47" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl47" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl118" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox304" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox305" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox306" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR48" runat="server">
 <td class="contentField">
 Diet Charges</td><td>
 <asp:Label ID="Details48" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt48" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl48" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl119" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox307" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox308" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox309" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR49" runat="server">
 <td class="contentField">
 Ambulance Charges</td><td>
 <asp:Label ID="Details49" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt49" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl49" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl120" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox310" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox311" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox312" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR50" runat="server">
 <td class="contentField">
 Procedure Charges</td><td>
 <asp:Label ID="Details50" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt50" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl50" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl121" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox313" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox314" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox315" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR51" runat="server">
 <td class="contentField">
 MLC Charges</td><td>
 <asp:Label ID="Details51" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt51" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl51" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl122" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox316" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox317" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox318" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR52" runat="server">
 <td class="contentField">
 Phototherapy</td><td>
 <asp:Label ID="Details52" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt52" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl52" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl123" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox319" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox320" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox321" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR53" runat="server">
 <td class="contentField">
 Physiotherapy</td><td>
 <asp:Label ID="Details53" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt53" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl53" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl124" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox322" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox323" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox324" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR54" runat="server">
 <td class="contentField">
 Dressing</td><td>
 <asp:Label ID="Details54" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt54" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl54" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl125" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox325" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox326" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox327" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR55" runat="server">
 <td class="contentField">
 Nebulization</td><td>
 <asp:Label ID="Details55" runat="server" 
 ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt55" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl55" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl126" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox328" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox329" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox330" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR56" runat="server">
 <td class="contentField">
 Oxygen Charges</td><td>
 <asp:Label ID="Details56" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt56" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl56" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl127" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox331" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox332" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox333" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR57" runat="server">
 <td class="contentField">
 Monitor Charges</td><td>
 <asp:Label ID="Details57" runat="server" 
 ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt57" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl57" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl128" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox334" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox335" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox336" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR58" runat="server">
 <td class="contentField">
 Ventilator Charges</td><td>
 <asp:Label ID="Details58" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt58" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl58" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl129" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox337" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox338" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox339" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR59" runat="server">
 <td class="contentField">
 Miscellaneous Charges</td><td>
 <asp:Label ID="Details59" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt59" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl59" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl130" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox340" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox341" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox342" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR60" runat="server">
 <td class="contentField">
 Establishment Charges</td><td>
 <asp:Label ID="Details60" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt60" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl60" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl131" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox343" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox344" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox345" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR61" runat="server">
 <td class="contentField">
 Other Miscellaneous Charges</td><td>
 <asp:Label ID="Details61" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt61" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl61" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl132" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox346" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox347" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox348" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR62" runat="server">
 <td class="contentField">
 Documentation Charges</td><td>
 <asp:Label ID="Details62" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt62" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl62" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl133" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox349" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox350" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox351" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR63" runat="server">
 <td class="contentField">
 TPA Charges</td><td>
 <asp:Label ID="Details63" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt63" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl63" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl134" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox352" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox353" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox354" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR64" runat="server">
 <td class="contentField" style="height: 41px">
 Surcharges</td><td style="height: 41px">
 <asp:Label ID="Details64" runat="server" ></asp:Label></td>
 <td style="width: 79px; height: 41px">
 <asp:Label ID="BillAmnt64" runat="server" ></asp:Label></td>
 <td style="height: 41px">
 <asp:Label ID="Rbl64" runat="server" >
 </asp:Label></td>
 <td style="height: 41px">
 <asp:RadioButtonList ID="Rbl135" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td style="height: 41px">
 <asp:TextBox ID="TextBox355" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td style="height: 41px">
 <asp:TextBox ID="TextBox356" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td style="height: 41px">
 <asp:TextBox ID="TextBox357" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR65" runat="server">
 <td class="contentField">
 Luxury Tax</td><td>
 <asp:Label ID="Details65" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt65" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl65" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl136" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox358" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox359" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox360" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR66" runat="server">
 <td class="contentField">
 Other Taxes Levied By Hospital</td><td>
 <asp:Label ID="Details66" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt66" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl66" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl137" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox361" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox362" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox363" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
<tr id="TRow7" runat="server" class="contentField">
<td>
</td>
<td></td>
<td >
<asp:Label ID="Label7" runat="server"></asp:Label></td>
<td></td>
<td></td>
<td><asp:Label ID="TextBox389" runat="server" Width="97%"></asp:Label></td>
<td><asp:Label ID="LblNonPay6" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
<td></td>
</tr>
 <tr id="header7" runat="server">
 <td colspan="8" class="headerContent2">
Additional Charges, If any, 
 </td>
 </tr>
 <tr class="contentBack" id="TR67" runat="server">
 <td class="contentField">
 <asp:Label ID="Add1" runat="server" ></asp:Label></td><td>
 <asp:Label ID="Details67" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt67" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl67" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl138" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox364" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox365" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox366" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr id="TR68" runat="server">
 <td class="contentField">
 <asp:Label ID="Add2" runat="server" ></asp:Label></td><td>
 <asp:Label ID="Details68" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt68" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl68" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl139" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox367" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox368" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox369" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR69" runat="server">
 <td class="contentField">
 <asp:Label ID="Add3" runat="server" ></asp:Label></td><td>
 <asp:Label ID="Details69" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt69" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl69" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl140" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox370" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox371" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox372" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 
 <tr id="TR70" runat="server">
 <td class="contentField">
 <asp:Label ID="Add4" runat="server" ></asp:Label></td><td>
 <asp:Label ID="Details70" runat="server" ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt70" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl70" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl141" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox373" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox374" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox375" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" id="TR71" runat="server">
 <td class="contentField">
 <asp:Label ID="Add5" runat="server" ></asp:Label></td><td>
 <asp:Label ID="Details71" runat="server" 
 ></asp:Label></td>
 <td >
 <asp:Label ID="BillAmnt71" runat="server" ></asp:Label></td>
 <td>
 <asp:Label ID="Rbl71" runat="server" >
 </asp:Label></td>
 <td>
 <asp:RadioButtonList ID="Rbl142" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem >Yes</asp:ListItem>
 <asp:ListItem Selected="True">No</asp:ListItem>
 </asp:RadioButtonList></td>
 <td>
 <asp:TextBox ID="TextBox376" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td>
 <asp:TextBox ID="TextBox377" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
<td>
 <asp:TextBox ID="TextBox378" runat="server" Width="98%" TextMode="MultiLine" MaxLength="300"></asp:TextBox>
 </td>
 </tr>
<tr id="TRow8" runat="server" class="contentField">
<td>
</td>
<td>
</td>
<td>
<asp:Label ID="Label8" runat="server"></asp:Label></td>
<td>
</td>
<td></td>
<td ><asp:Label ID="TextBox390" runat="server" Width="97%"></asp:Label></td>
<td><asp:Label ID="LblNonPay7" runat="server" Width="97%" ForeColor="red"></asp:Label></td>
<td></td>
</tr>
 </table>
 </td>
 </tr>
 
 
 <tr class="headerContent2" runat="server" id="TRPkgAvailH">
<td>Treatment/Procedure Code & Package</td>
     <td>Package Cost</td>
     <td>No of days</td>
 <td>Package Sub Total/Payable</td>
   
 </tr>
 <tr runat="server" id="TRPkgAvail1">
<td > <asp:Label ID="LblPackage1" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage1" runat="server" ></asp:HiddenField> 
    <asp:Label ID="TxtPackage" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage_NoofStay" />
</td>
     <td><asp:Label runat="server" id="TxtSelrate" /></td>
     <td><asp:Label ID="txtPackage_Count" runat="server" Style="width: 00px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage_SubTotal" Text="" ></asp:Label>&nbsp;
     <asp:CheckBox ID="ChkPkgPayable1" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
 <tr runat="server" id="TRPkgAvail2">
<td> <asp:Label ID="LblPackage2" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage2" runat="server" ></asp:HiddenField> 
    <asp:Label ID="TxtPackage1" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage1_NoofStay" />
</td>
     <td><asp:Label runat="server" id="TxtSelrate1" /></td>
    <td><asp:Label ID="txtPackage1_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage1_SubTotal" Text="" ></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable2" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
 <tr runat="server" id="TRPkgAvail3">
<td > <asp:Label ID="LblPackage3" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage3" runat="server" ></asp:HiddenField> 
    <asp:Label ID="TxtPackage2" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage2_NoofStay" />
</td>
    <td><asp:Label runat="server" id="TxtSelrate2" /></td>
    <td><asp:Label ID="txtPackage2_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td> <asp:Label runat="server" ID="lblPackage2_SubTotal" Text="" ></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable3" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
 <tr runat="server" id="TRPkgAvail4">
<td> <asp:Label ID="LblPackage4" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage4" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage3" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage3_NoofStay" />
</td>
     <td><asp:Label runat="server" id="TxtSelrate3" /></td>
    <td><asp:Label ID="txtPackage3_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage3_SubTotal" Text="" ></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable4" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
 <tr runat="server" id="TRPkgAvail5">
<td> <asp:Label ID="LblPackage5" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage5" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage4" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage4_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate4" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage4_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage4_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable5" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
     <tr runat="server" id="TRPkgAvail6">
<td> <asp:Label ID="LblPackage6" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage6" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage5" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage5_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate5" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage5_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage5_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable6" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
<tr runat="server" id="TRPkgAvail7">
<td> <asp:Label ID="LblPackage7" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage7" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage6" runat="server" Style="width: 97%"></asp:Label><input type="hidden" runat="server"  id="hidPackage6_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate6" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage6_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage6_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable7" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
<tr runat="server" id="TRPkgAvail8">
<td> <asp:Label ID="LblPackage8" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage8" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage7" runat="server" Style="width: 98%"></asp:Label><input type="hidden" runat="server"  id="hidPackage7_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate7" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage7_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage7_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable8" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
<tr runat="server" id="TRPkgAvail9">
<td> <asp:Label ID="LblPackage9" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage9" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage8" runat="server" Style="width: 99%"></asp:Label><input type="hidden" runat="server"  id="hidPackage8_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate8" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage8_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage8_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable9" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
     <tr runat="server" id="TRPkgAvail10">
<td> <asp:Label ID="LblPackage10" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage10" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage9" runat="server" Style="width: 1010%"></asp:Label><input type="hidden" runat="server"  id="hidPackage9_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate9" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage9_Count" runat="server" Style="width: 100px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage9_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable10" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
<tr runat="server" id="TRPkgAvail11">
<td> <asp:Label ID="LblPackage11" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage11" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage10" runat="server" Style="width: 1111%"></asp:Label><input type="hidden" runat="server"  id="hidPackage10_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate10" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage10_Count" runat="server" Style="width: 110px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage10_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable11" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
<tr runat="server" id="TRPkgAvail12">
<td> <asp:Label ID="LblPackage12" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage12" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage11" runat="server" Style="width: 1212%"></asp:Label><input type="hidden" runat="server"  id="hidPackage11_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate11" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage11_Count" runat="server" Style="width: 120px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage11_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable12" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
<tr runat="server" id="TRPkgAvail13">
<td> <asp:Label ID="LblPackage13" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage13" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage12" runat="server" Style="width: 1313%"></asp:Label><input type="hidden" runat="server"  id="hidPackage12_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate12" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage12_Count" runat="server" Style="width: 130px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage12_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable13" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
<tr runat="server" id="TRPkgAvail14">
<td> <asp:Label ID="LblPackage14" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage14" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage13" runat="server" Style="width: 1414%"></asp:Label><input type="hidden" runat="server"  id="hidPackage13_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate13" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage13_Count" runat="server" Style="width: 140px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage13_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable14" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
<tr runat="server" id="TRPkgAvail15">
<td> <asp:Label ID="LblPackage15" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage15" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage14" runat="server" Style="width: 1515%"></asp:Label><input type="hidden" runat="server"  id="hidPackage14_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate14" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage14_Count" runat="server" Style="width: 150px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage14_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable15" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
<tr runat="server" id="TRPkgAvail16">
<td> <asp:Label ID="LblPackage16" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage16" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage15" runat="server" Style="width: 1616%"></asp:Label><input type="hidden" runat="server"  id="hidPackage15_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate15" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage15_Count" runat="server" Style="width: 160px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage15_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable16" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
<tr runat="server" id="TRPkgAvail17">
<td> <asp:Label ID="LblPackage17" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage17" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage16" runat="server" Style="width: 1717%"></asp:Label><input type="hidden" runat="server"  id="hidPackage16_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate16" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage16_Count" runat="server" Style="width: 170px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage16_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable17" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
<tr runat="server" id="TRPkgAvail18">
<td> <asp:Label ID="LblPackage18" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage18" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage17" runat="server" Style="width: 1818%"></asp:Label><input type="hidden" runat="server"  id="hidPackage17_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate17" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage17_Count" runat="server" Style="width: 180px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage17_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable18" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
<tr runat="server" id="TRPkgAvail19">
<td> <asp:Label ID="LblPackage19" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage19" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage18" runat="server" Style="width: 1919%"></asp:Label><input type="hidden" runat="server"  id="hidPackage18_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate18" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage18_Count" runat="server" Style="width: 190px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage18_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable19" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>
<tr runat="server" id="TRPkgAvail20">
<td> <asp:Label ID="LblPackage20" runat="server" ></asp:Label><asp:HiddenField ID="hidPackage20" runat="server" ></asp:HiddenField> 
     <asp:Label ID="TxtPackage19" runat="server" Style="width: 2020%"></asp:Label><input type="hidden" runat="server"  id="hidPackage19_NoofStay" />
</td>
     <td><asp:Label runat="server" ID="TxtSelrate19" Text=""></asp:Label></td>
    <td><asp:Label ID="txtPackage19_Count" runat="server" Style="width: 200px"></asp:Label></td>
    <td><asp:Label runat="server" ID="lblPackage19_SubTotal" Text=""></asp:Label>
    <asp:CheckBox ID="ChkPkgPayable20" runat="server" onclick="CalculatePkgRatePayable();" /></td>
 </tr>



 
 <tr runat="server" id="TRPkgAvail21" visible="false">  
<td class="contentField">
 Package Code : Description : Rate</td>
 <td colspan="3">
 <asp:Label ID="Label10" runat="server" ></asp:Label></td> 
 </tr>
  <tr >
<td class="contentField">
 Total Package Rate</td>
 <td>
 <asp:Label ID="Label11" runat="server" CssClass="greencontent" ></asp:Label></td>
 <td></td>
 <td></td>
 </tr>
 
 <tr class="contentBack">
 <td class="contentField">
 Total Bill Amount</td>
 <td>
 <asp:Label ID="TextBox163" runat="server" CssClass="greencontent" ></asp:Label></td>
 <td class="contentField"></td>
 <td>
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">Discharge Type</td>
 <td>
 <asp:Label ID="LblDischargeType" runat="server" ></asp:Label>
 </td>
 <td class="contentField"></td>
 <td>
 </td>
 </tr>
 
 <tr id="TR_PKGNameCode" visible="false" runat="server">
<td class="contentField">
 Package Name/Code</td>
 <td>
 <asp:Label ID="TextBox165" runat="server" ></asp:Label></td>
 <td class="contentField">
 Total Package Rate</td>
 <td>
 <asp:Label ID="TextBox164" runat="server" CssClass="greencontent" ></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Provider Remarks</td>
 <td colspan="3">
 <asp:Label ID="TxtBox166" runat="server"></asp:Label></td> 
 </tr>

<tr>
    <td class="contentField"></td>
    <td></td>
    <td class="contentField">Total Claims Package Cost</td>
    <td class="contentField"><asp:Label ID="txttcost" runat="server"></asp:Label></td>
</tr>

      <tr>
    <td class="contentField">Highend Drug</td>
    <td><asp:Label ID="lblHighendDrug" runat="server"></asp:Label></td>
    <td class="contentField">Investigation</td>
    <td><asp:Label ID="lblInvestigation" runat="server"></asp:Label></td>
</tr>


 <tr ID="TR_PackageApprove"  runat="server" visible="false">  
    <td class="bluecontentbold"  colspan="4">
     <table style="width: 100%">
        <tr class="gridheader">
                <td class="contentField" style="width: 50%">
                <asp:Label runat="server" ID="Label12"> Treatment/Procedure Code & Package - Approver</asp:Label></td>
            <td class="contentField" style="width: 10%">Package Cost</td>
            <td class="contentField" style="width: 10%">No of days</td>
            <td class="contentField" style="width: 10%">Package Sub Total</td>
            <td></td>
            </tr>
  <tr id="TR_Package1">  
 <td class="contentField">
 <asp:TextBox ID="TxtPackage_AP" runat="server" style="width:98%"></asp:TextBox></td>
 <td><asp:DropDownList ID="DdlPackageRate_AP" runat="server" Width="100px" EnableViewState="true" /> </td>
 <td><asp:DropDownList ID="txtPackage_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td>
 <td><asp:TextBox runat="server" ID="lblPackage_SubTotal_AP" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="Lb1" runat="server" OnClientClick="showpre('TR_Package2'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="TxtPackage_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="PackageBehavior1" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate_AP" />
<input type="hidden" runat="server" id="TxtHidRebind_AP" />
<input type="hidden" runat="server"  id="hidPackage_NoofStay_AP" />
 <input type="hidden" runat="server"  id="hidPackage_NoofStay_Count" />
 <input type="hidden" runat="server"  id="txtHidstay" />
 </td>
 </tr>
  <tr  class="contentBack" id="TR_Package2">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage1_AP" runat="server" style="width:98%"></asp:TextBox></td>
 <td><asp:DropDownList ID="DdlPackageRat1_AP" runat="server" Width="100px" EnableViewState="true" /></td>
 <td><asp:DropDownList ID="txtPackage1_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage1_SubTotal_AP" Text="" ></asp:TextBox></td>
<td><asp:LinkButton ID="LinkButton1" runat="server" OnClientClick="showpre('TR_Package3'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender11" runat="server" TargetControlID="TxtPackage1_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender4" BehaviorID="PackageBehavior2" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage1_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate1_AP" />
<input type="hidden" runat="server" id="TxtHidRebind1_AP" />
<input type="hidden" runat="server"  id="hidPackage1_NoofStay_AP" />
 <input type="hidden" runat="server"  id="hidPackage1_NoofStay_Count" />
<input type="hidden" runat="server"  id="txtHidstay1" />
 </td>
 </tr>
  <tr  id="TR_Package3">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage2_AP" runat="server" style="width:98%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat2_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage2_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage2_SubTotal_AP" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton2" runat="server" OnClientClick="showpre('TR_Package4'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender12" runat="server" TargetControlID="TxtPackage2_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender10" BehaviorID="PackageBehavior3" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage2_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate2_AP" />
<input type="hidden" runat="server" id="TxtHidRebind2_AP" />
<input type="hidden" runat="server"  id="hidPackage2_NoofStay_AP" />
 <input type="hidden" runat="server"  id="hidPackage2_NoofStay_Count" />
 <input type="hidden" runat="server"  id="txtHidstay2" />
 </td>
 </tr>
 <tr  class="contentBack"  id="TR_Package4">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage3_AP" runat="server" style="width:98%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat3_AP" runat="server" Width="100px" EnableViewState="true" /> </td><td>
     <asp:DropDownList ID="txtPackage3_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage3_SubTotal_AP" Text="" ></asp:TextBox></td><td>
     <asp:LinkButton ID="LinkButton3" runat="server" OnClientClick="showpre('TR_Package5'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender13" runat="server" TargetControlID="TxtPackage3_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender11" BehaviorID="PackageBehavior4" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage3_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate3_AP" />
<input type="hidden" runat="server" id="TxtHidRebind3_AP" />
          <input type="hidden" runat="server"  id="hidPackage3_NoofStay_AP" />
             <input type="hidden" runat="server"  id="hidPackage3_NoofStay_Count" />
   <input type="hidden" runat="server"  id="txtHidstay3" />
 </td>
 </tr>
  <tr  id="TR_Package5">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage4_AP" runat="server" style="width:98%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat4_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage4_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage4_SubTotal_AP" Text="" ></asp:TextBox></td><td>
 <asp:LinkButton ID="LinkButton4" runat="server" OnClientClick="showpre('TR_Package6'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender14" runat="server" TargetControlID="TxtPackage4_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender12" BehaviorID="PackageBehavior5" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage4_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate4_AP" />
<input type="hidden" runat="server" id="TxtHidRebind4_AP" />
     <input type="hidden" runat="server"  id="hidPackage4_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage4_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay4" />

     </td>
      </tr>
         <tr  id="TR_Package6">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage5_AP" runat="server" style="width:98%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat5_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage5_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage5_SubTotal_AP" Text="" ></asp:TextBox></td><td>
         <asp:LinkButton ID="LinkButton5" runat="server" OnClientClick="showpre('TR_Package7'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender15" runat="server" TargetControlID="TxtPackage5_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender2" BehaviorID="PackageBehavior6" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage5_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate5_AP" />
<input type="hidden" runat="server" id="TxtHidRebind5_AP" />
     <input type="hidden" runat="server"  id="hidPackage5_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage5_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay5" />

     </td>
      </tr>
<tr  id="TR_Package7">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage6_AP" runat="server" style="width:98%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat6_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage6_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage6_SubTotal_AP" Text="" ></asp:TextBox></td><td>
         <asp:LinkButton ID="LinkButton6" runat="server" OnClientClick="showpre('TR_Package8'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender16" runat="server" TargetControlID="TxtPackage6_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender3" BehaviorID="PackageBehavior7" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage6_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate6_AP" />
<input type="hidden" runat="server" id="TxtHidRebind6_AP" />
     <input type="hidden" runat="server"  id="hidPackage6_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage6_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay6" />

     </td>
      </tr>
<tr  id="TR_Package8">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage7_AP" runat="server" style="width:98%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat7_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage7_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage7_SubTotal_AP" Text="" ></asp:TextBox></td><td>
         <asp:LinkButton ID="LinkButton7" runat="server" OnClientClick="showpre('TR_Package9'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender17" runat="server" TargetControlID="TxtPackage7_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender5" BehaviorID="PackageBehavior8" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage7_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate7_AP" />
<input type="hidden" runat="server" id="TxtHidRebind7_AP" />
     <input type="hidden" runat="server"  id="hidPackage7_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage7_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay7" />

     </td>
      </tr>
<tr  id="TR_Package9">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage8_AP" runat="server" style="width:99%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat8_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage8_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage8_SubTotal_AP" Text="" ></asp:TextBox></td><td>
         <asp:LinkButton ID="LinkButton8" runat="server" OnClientClick="showpre('TR_Package10'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender18" runat="server" TargetControlID="TxtPackage8_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender6" BehaviorID="PackageBehavior9" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage8_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate8_AP" />
<input type="hidden" runat="server" id="TxtHidRebind8_AP" />
     <input type="hidden" runat="server"  id="hidPackage8_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage8_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay8" />

     </td>
      </tr>
<tr  id="TR_Package10">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage9_AP" runat="server" style="width:99%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat9_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage9_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage9_SubTotal_AP" Text="" ></asp:TextBox></td><td>
         <asp:LinkButton ID="LinkButton9" runat="server" OnClientClick="showpre('TR_Package11'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender19" runat="server" TargetControlID="TxtPackage9_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender7" BehaviorID="PackageBehavior10" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage9_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate9_AP" />
<input type="hidden" runat="server" id="TxtHidRebind9_AP" />
     <input type="hidden" runat="server"  id="hidPackage9_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage9_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay9" />

     </td>
      </tr>
<tr  id="TR_Package11">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage10_AP" runat="server" style="width:99%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat10_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage10_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage10_SubTotal_AP" Text="" ></asp:TextBox></td><td>
         <asp:LinkButton ID="LinkButton10" runat="server" OnClientClick="showpre('TR_Package12'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender20" runat="server" TargetControlID="TxtPackage10_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender8" BehaviorID="PackageBehavior11" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage10_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate10_AP" />
<input type="hidden" runat="server" id="TxtHidRebind10_AP" />
     <input type="hidden" runat="server"  id="hidPackage10_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage10_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay10" />

     </td>
      </tr>
<tr  id="TR_Package12">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage11_AP" runat="server" style="width:99%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat11_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage11_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage11_SubTotal_AP" Text="" ></asp:TextBox></td><td>
<asp:LinkButton ID="LinkButton11" runat="server" OnClientClick="showpre('TR_Package13'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender21" runat="server" TargetControlID="TxtPackage11_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender9" BehaviorID="PackageBehavior12" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage11_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate11_AP" />
<input type="hidden" runat="server" id="TxtHidRebind11_AP" />
     <input type="hidden" runat="server"  id="hidPackage11_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage11_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay11" />

     </td>
      </tr>
<tr  id="TR_Package13">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage12_AP" runat="server" style="width:99%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat12_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage12_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage12_SubTotal_AP" Text="" ></asp:TextBox></td><td>
         <asp:LinkButton ID="LinkButton12" runat="server" OnClientClick="showpre('TR_Package14'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender22" runat="server" TargetControlID="TxtPackage12_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender13" BehaviorID="PackageBehavior13" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage12_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate12_AP" />
<input type="hidden" runat="server" id="TxtHidRebind12_AP" />
     <input type="hidden" runat="server"  id="hidPackage12_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage12_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay12" />

     </td>
      </tr>
<tr  id="TR_Package14">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage13_AP" runat="server" style="width:99%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat13_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage13_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage13_SubTotal_AP" Text="" ></asp:TextBox></td><td>
         <asp:LinkButton ID="LinkButton13" runat="server" OnClientClick="showpre('TR_Package14'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender23" runat="server" TargetControlID="TxtPackage13_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender14" BehaviorID="PackageBehavior14" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage13_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate13_AP" />
<input type="hidden" runat="server" id="TxtHidRebind13_AP" />
     <input type="hidden" runat="server"  id="hidPackage13_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage13_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay13" />

     </td>
      </tr>
<tr  id="TR_Package15">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage14_AP" runat="server" style="width:99%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat14_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage14_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage14_SubTotal_AP" Text="" ></asp:TextBox></td><td>
         <asp:LinkButton ID="LinkButton14" runat="server" OnClientClick="showpre('TR_Package15'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender24" runat="server" TargetControlID="TxtPackage14_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender15" BehaviorID="PackageBehavior15" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage14_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate14_AP" />
<input type="hidden" runat="server" id="TxtHidRebind14_AP" />
     <input type="hidden" runat="server"  id="hidPackage14_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage14_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay14" />

     </td>
      </tr>
<tr  id="TR_Package16">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage15_AP" runat="server" style="width:99%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat15_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage15_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage15_SubTotal_AP" Text="" ></asp:TextBox></td><td>
         <asp:LinkButton ID="LinkButton15" runat="server" OnClientClick="showpre('TR_Package16'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender25" runat="server" TargetControlID="TxtPackage15_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender16" BehaviorID="PackageBehavior16" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage15_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate15_AP" />
<input type="hidden" runat="server" id="TxtHidRebind15_AP" />
     <input type="hidden" runat="server"  id="hidPackage15_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage15_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay15" />

     </td>
      </tr>
<tr  id="TR_Package17">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage16_AP" runat="server" style="width:99%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat16_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage16_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage16_SubTotal_AP" Text="" ></asp:TextBox></td><td>
         <asp:LinkButton ID="LinkButton16" runat="server" OnClientClick="showpre('TR_Package17'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender26" runat="server" TargetControlID="TxtPackage16_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender17" BehaviorID="PackageBehavior17" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage16_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate16_AP" />
<input type="hidden" runat="server" id="TxtHidRebind16_AP" />
     <input type="hidden" runat="server"  id="hidPackage16_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage16_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay16" />

     </td>
      </tr>
<tr  id="TR_Package18">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage17_AP" runat="server" style="width:99%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat17_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage17_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage17_SubTotal_AP" Text="" ></asp:TextBox></td><td>
         <asp:LinkButton ID="LinkButton17" runat="server" OnClientClick="showpre('TR_Package18'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender27" runat="server" TargetControlID="TxtPackage17_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender18" BehaviorID="PackageBehavior18" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage17_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate17_AP" />
<input type="hidden" runat="server" id="TxtHidRebind17_AP" />
     <input type="hidden" runat="server"  id="hidPackage17_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage17_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay17" />

     </td>
      </tr>
<tr  id="TR_Package19">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage18_AP" runat="server" style="width:99%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat18_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage18_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage18_SubTotal_AP" Text="" ></asp:TextBox></td><td>
         <asp:LinkButton ID="LinkButton18" runat="server" OnClientClick="showpre('TR_Package19'); return false;" Text="Add"></asp:LinkButton>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender28" runat="server" TargetControlID="TxtPackage18_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender19" BehaviorID="PackageBehavior19" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage18_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate18_AP" />
<input type="hidden" runat="server" id="TxtHidRebind18_AP" />
     <input type="hidden" runat="server"  id="hidPackage18_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage18_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay18" />

     </td>
      </tr>
<tr  id="TR_Package20">
 <td class="contentField" >
 <asp:TextBox ID="TxtPackage19_AP" runat="server" style="width:99%"></asp:TextBox></td><td>
 <asp:DropDownList ID="DdlPackageRat19_AP" runat="server" Width="100px" EnableViewState="true" /></td><td>
     <asp:DropDownList ID="txtPackage19_Count_AP" runat="server" Style="width: 100px" EnableViewState="true"></asp:DropDownList></td><td>
<asp:TextBox runat="server" ID="lblPackage19_SubTotal_AP" Text="" ></asp:TextBox>
 <ajaxToolkit:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender29" runat="server" TargetControlID="TxtPackage19_AP" WatermarkText="Enter at least 3 Character of Package Name" WatermarkCssClass="watermarked" />
<ajaxToolkit:AutoCompleteExtender ID="AutoCompleteExtender20" BehaviorID="PackageBehavior20" runat="server" MinimumPrefixLength="3" ServiceMethod="GetPackageRate" ServicePath="../CGHS/packagemasterTA.asmx" OnClientItemSelected ="PackageSelected" TargetControlID="TxtPackage19_AP" UseContextKey="true" EnableCaching="false" > </ajaxToolkit:AutoCompleteExtender>
<input type="hidden" runat="server" id="TxtSelrate19_AP" />
<input type="hidden" runat="server" id="TxtHidRebind19_AP" />
     <input type="hidden" runat="server"  id="hidPackage19_NoofStay_AP" />
                    <input type="hidden" runat="server"  id="hidPackage19_NoofStay_Count" />
    <input type="hidden" runat="server"  id="txtHidstay19" />

     </td>
      </tr>
<tr>
<td class="contentField">
 Highend Drug Amount </td>
 <td >
 <asp:TextBox ID="txtHigenddrugApprovalamt" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>

 </tr>

  <tr>
 <td class="contentField">
Investigation Amount
 </td>
 <td >
 <asp:TextBox ID="txtInvestigationApprovalamt" runat="server" MaxLength="15" Width="98%"></asp:TextBox>
 </td>
 </tr>

 <tr class="contentBack" valign="top">
 <td class="contentField" >
 Total Claim Package Cost<span style="color: red">*<asp:RegularExpressionValidator ID="revrrent"
 runat="server" ControlToValidate="txttcost_AP" ErrorMessage="Enter In Numbers"
 Font-Size="XX-Small" ValidationExpression="^[0-9]*$">Enter Numbers
 </asp:RegularExpressionValidator></span></td>
 <td >
 <input id="txttcost_AP" readonly="true" onkeyup="return validate(this)" onblur="return validate(this)"  type="text" runat="server" style="width:98%" maxlength="15" />
<%-- <input id="txtTotalAppAmt" type="hidden" runat="server" style="width:98%"/><input id="hidtcost" type="hidden" runat="server" style="width:98%"/>--%>
</td>

<%-- <td class="contentField">Cost (In Words)</td>
 <td>
<asp:TextBox ID="Txttcostwords" runat="server" Width="98%" EnableViewState="true" MaxLength="200" ReadOnly="true"></asp:TextBox>
<input type="hidden" runat="server" id="HidCostWords" />
 </td>--%>
 </tr>
</table>
</td>
</tr>




<tr runat="server" id="TR_CAP0">
 <td colspan="4" class="gridheader" >
 Payer/TPA CAP Details</td>
 </tr>
 <tr valign="top" class="contentBack" runat="server" id="TR_CAP1">
 <td class="contentField" >
 Room Charges/Day CAP</td>
 <td >
 <input id="txtrrent" runat="server" type="text" maxlength="10" style="width:98%" /></td>
 <td class="contentField" >
 ICU Charges/Day CAP</td>
 <td >
 <input id="TxtICUCap" runat="server" type="text" maxlength="10" style="width:98%" /></td>
 </tr>
 <tr >
 <td class="contentField" >
 Medicine Charges CAP</td>
 <td >
 <input id="txtmedicine" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 <td class="contentField" >
 Investigation Charges CAP</td>
 <td >
 <input id="txticharge" type="text" runat="server" style="width:98%" maxlength="10" />
 </td>
 </tr>
 <tr class="contentBack">
 <td class="contentField" >
 Surgeon Charges CAP</td>
 <td >
 <input id="TxtSurgeonChargesCAP" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 <td class="contentField" >
 Assistant Surgeon Charges CAP</td>
 <td >
 <input id="TxtAsstSurgeonCAP" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 </tr>
 <tr>
 <td class="contentField" >
Anesthesia Charges CAP</td>
 <td >
 <input id="TxtAnesthesiaCAP" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 <td class="contentField" >
 OT Charges CAP</td>
 <td >
 <input id="txtexpenCAP" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 
 </tr>
 <tr class="contentBack" runat="server" id="TR_CAP3">
 <td class="contentField" >
 Consultant Charges CAP</td>
 <td >
 <input id="txtdfee" runat="server" type="text" maxlength="10" style="width:98%"  /></td>
 <td class="contentField">
 Other CAP</td>
 <td >
 <input id="txtothers" runat="server" style="width: 98%;" type="text" maxlength="10" /></td>
 </tr>
 <tr>
 <td class="contentField" >
Duration of Stay(Days) CAP</td>
 <td >
 <input id="TxtDurationCAP" type="text" runat="server" style="width:98%" maxlength="3" /></td>
 <td class="contentField" >
 OT Package CAP</td>
 <td >
 <input id="TxtOTPackageCAP" type="text" runat="server" style="width:98%" maxlength="10" /></td>
 
 </tr>
 <tr>
 <td colspan="4" class="gridheader">
 Payer/TPA/CGHS/ECHS Approved Details</td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
 Claim No. </td>
 <td >
 <asp:TextBox ID="LBLauthNo" runat="server" MaxLength="25" Width="98%"></asp:TextBox></td>
 <td class="contentField"> <asp:Label ID="lblCopaymentAny" runat="server" Visible="false">CO-PAYMENT, IF ANY</asp:Label>
 </td>
 <td ><asp:TextBox ID="TextBox383" runat="server" MaxLength="100" Width="98%" Visible="false"></asp:TextBox>
 </td>
 </tr>
 
  <tr class="headerContent" runat="server" id="TR_BalanceSumAssured" visible="false">
 <td >Valid Member & Policy</td>
 <td >Remaining Sum Assured+Pre-Auth Amt.</td>
 <td>Open PreAuth</td>
 <td>Open Claims</td>
 </tr>
 <tr runat="server" id="TR_BalanceSumAssured1" visible="false" class="bluecontentbold">
 <td><asp:Label ID="LblMember_PolicyValid" runat="server" ></asp:Label></td>
 <td><asp:Label ID="lblRemAmt" runat="server" ></asp:Label>
   <input type="hidden" id="TxtHidRemAmt" runat="server" />
 </td>
 <td><asp:Label ID="LblPreAuthCount" runat="server" ></asp:Label></td>
 <td><asp:Label ID="LblClaim" runat="server" ></asp:Label></td>
 </tr>
 <tr class="gridheader" runat="server" id="TR_PackageBuffer">
<td >Package Buffer<asp:Label ID="lblCmoBuffer" runat="server"></asp:Label><asp:Label ID="lblCHBuffer" runat="server" ></asp:Label></td>
<td >Policy Sum Assured / Max Buffer</td>
<td>Total Claimed Amount / Requested Amount</td>
<td>Remaining Sum Assured</td>
</tr>
<tr runat="server" id="TR72" class="blueContentbold">
<td><asp:Label ID="lblIsPkgBuffer" runat="server" ></asp:Label><asp:Label ID="lblIsCmoBuffer" runat="server" ></asp:Label>
    <asp:Label ID="lblIsCHBuffer" runat="server" ></asp:Label></td>
<td><asp:Label ID="lblPolicySum" runat="server"></asp:Label>
<input type="hidden" id="Hidden3" runat="server" />
</td>
<td><asp:Label ID="lblTotalClaimed" runat="server"></asp:Label><asp:HiddenField ID="hidTotalClaimed" runat="server"/><asp:HiddenField ID="hidPackageRateBuffer" runat="server" /></td>
<td><asp:Label ID="lblPkgBuffer" runat="server"></asp:Label></td>
</tr>
 <tr class="headerContent" id="TR_copayment1" runat="server">
 <td>Co-Payment</td>
 <td>Co-Payment Type</td> 
 <td>Co-Payment % / Absolute</td>
 <td>Co-Payment Remarks</td>
 </tr>
 <tr id="TR_copayment2" runat="server">
 <td><asp:RadioButtonList ID="rbCopayment" runat="server" CssClass="content" RepeatDirection="Horizontal">
 <asp:ListItem Text="Yes" Value="Yes" Selected="true" onclick="showHideCoPayment('Yes');" />
 <asp:ListItem Value="No"  Text="No" onclick="showHideCoPayment('No');" />
 </asp:RadioButtonList>
 <input type="hidden" id="TxtHidCopayment" runat="server" />
 </td>
 <td>
 <asp:RadioButtonList ID="rbCopayType" CssClass="content" runat="server" RepeatDirection="Horizontal">
 <asp:ListItem Value="01" Text="Approved Amount" onclick="SetCopayType('01');CalculateCopayAbsValue();" />
 <asp:ListItem Value="02" Text="Bill Amount" onclick="SetCopayType('02');CalculateCopayAbsValue();"/>
 </asp:RadioButtonList>
 <input type="hidden" id="TxtHidCoPayType" runat="server" />
 </td>
 <td> <input id="TxtCopayPercent" type="text" runat="server" style="width:80px" maxlength="5" /> / <asp:Label ID="LblAbsValue" runat="server"></asp:Label>
 <input type="hidden" id="txtHidAbsValue" runat="server" />
 </td>
 <td>
 <asp:TextBox ID="TxtCoPayRemarks" runat="server" Width="98%" maxlength="500"/>
 </td>
 </tr> 
 
 <tr >
 <td class="contentField">
 TOTAL CLAIMED AMOUNT </td>
 <td >
 <asp:TextBox ID="TextBox379" runat="server" MaxLength="12" Width="98%"></asp:TextBox></td>
 <td class="contentField">
 AMOUNT PAYABLE
 </td>
 <td >
 <asp:TextBox ID="TextBox380" runat="server" MaxLength="15" Width="98%"></asp:TextBox>
 </td>
 </tr>
 <tr class="contentBack" >
 <td class="contentField">
 Package Code : Description : Rate
 </td>
 <td>
 <asp:TextBox ID="TextBox381" runat="server" MaxLength="300" Width="98%"></asp:TextBox>
 </td>
 <td class="contentField">
 TOTAL PACKAGE RATE APPLICABLE
 </td>
 <td>
 <asp:TextBox ID="TextBox382" runat="server" MaxLength="12" Width="98%"></asp:TextBox>
 </td>
 </tr>

 <tr>
 <td class="contentField" >
 Approved Amount (INR)
 </td>
 <td >
 <asp:TextBox ID="txtappamount" onkeypress="return NumValidate(event);" onkeyup="return validate(this)" runat="server" BackColor="GhostWhite" Width="98%" MaxLength="14"></asp:TextBox>

 </td>
 <td class="contentField" >
 Approved Amount ( in words )</td>
 <td >
 <input id="txtappinwords" runat="server" type="text" style="width: 98%; background-color:#f8f8ff" maxlength="200" /></td>
 </tr> 
 <tr class="contentBack">
 <td class="contentField">
 Status<sup>*</sup></td>
 <td >
 <asp:DropDownList ID="ddlstatus" runat="server" CssClass="content">
 </asp:DropDownList><asp:Label ID="LblStatus" runat="server" Visible="False" CssClass="bluecontentbold"></asp:Label></td>
 <td class="contentField" >
 Approved By</td>
 <td >
 <asp:Label ID="llblappname" runat="server"></asp:Label></td>
 </tr>
 <tr class="contentBack">
 <td class="contentField">
     Confirm the Discharge Summary</td>
 <td class="contentField">
     <asp:CheckBox ID="chkDischargeConfirm" Text="Confirm" runat="server" />
     </td>
 <td class="contentField" >
     First Submission Time</td>
 <td >
     <asp:Label ID="lblFirstSubmitTime" runat="server"></asp:Label><br />
     <asp:CheckBox ID="chkFirstSubmitTime_APVR" runat="server" Text="Verified By Approver" />
     <asp:CheckBox ID="chkFirstSubmitTime_CMO" runat="server" Text="Verified By CMO" /><br />
     <asp:CheckBox ID="chkFirstSubmitTime_CH" runat="server" Text="Verified BY Claims Head" />
 </td>
 </tr>
 <tr>
 <td class="contentField" > Remarks </td>
 <td colspan="3" >
 <textarea id="txtaremarks" runat="server" rows="5" style="width: 100%;" cols="3"></textarea></td>
 </tr>
 <tr id="TR_CGHS_ECHS" runat="server" visible="false">
 <td class="contentField">
 Claims Validation Remarks <a id="aValidation" href="#" runat="server" target="_blank" visible="false" >Extended Audit Form</a>
 </td>
 <td colspan="3">
 <asp:TextBox id="TxtValidation" runat="server" TextMode="MultiLine" Width="100%" Rows="7" MaxLength="1000" ReadOnly="true"></asp:TextBox>
 <asp:Label ID="LblValidatorTime" runat="server" CssClass="bluecontentbold"></asp:Label> 
 </td>
 </tr>
  <tr id="tr_SE_VALIDATOR" runat="server" visible="false">
 <td class="contentField">
 Senior Validation Remarks
 </td>
 <td colspan="3">
 <asp:TextBox id="txtSeValRemarks" runat="server" TextMode="MultiLine" Width="98%" Rows="5" MaxLength="1000" ></asp:TextBox> 
 </td>
 </tr>
 </table>
 <asp:UpdatePanel id="UpdatePanel1" runat="server" UpdateMode="Conditional" >
 <contenttemplate>
 <asp:Button ID="BtnClaimRem" runat="server" Text="Update Validation Remarks" CssClass="formbutton" Visible="false" OnClientClick="return Confirmation('confirmValidator');" OnClick="BtnSaveYes_Click" />
 <asp:Button ID="BtnSubmit" runat="server" Text="Process Claim" CssClass="formbutton" OnClientClick="return Confirmation('confirm');" OnClick="BtnSaveYes_Click" />&nbsp; 
 <asp:Button ID="BtnFieldVisit" runat="server" Text="Field Doctor Visit" CssClass="formbutton" OnClientClick="return ShowFieldVisit();" Visible="false" /> &nbsp; 
 <asp:Button ID="btnM_and_M" runat="server" Text="Move To M&M" CssClass="formbutton" OnClientClick="return ShowM_and_M();" Visible="false" /> &nbsp; 
 <asp:Button runat="server" ID="BtnUnlock" Text="Unlock" CssClass="formbutton" Visible="false" OnClick="BtnUnlock_Click" />  
  &nbsp;  <a href="#" id="a_scorecard" runat="server" onclick="return loadValidationRule();" visible="false" class="content">Auto Adjudication Assessment ScoreCard   </a>

 </contenttemplate>
  <Triggers>
 <asp:AsyncPostBackTrigger ControlID="btnCaseWithHeld" />    
 </Triggers>
 </asp:UpdatePanel>
 
 
 <asp:Panel ID="PanelCardData" runat="server" Style="display: none; width:300px" CssClass="modalPopup"> 
 <div class="headerContent1"> 
 Policy Card Data 
 </div>
 <br /> 
 <asp:Label ID="LblMsg" runat="server" CssClass="bluecontentbold"></asp:Label>
 <asp:GridView ID="GridCardData" runat="server" Width="95%" CssClass="content"
 AutoGenerateColumns="False" >
 <HeaderStyle CssClass="gridheader" />
 <AlternatingRowStyle BackColor="GhostWhite" />
 <RowStyle HorizontalAlign="Center" />
 <Columns>
 <asp:HyperLinkField DataTextField="MEMBERID" HeaderText="Memeber ID" DataNavigateUrlFields="MEMBERID,POLICYNO" DataNavigateUrlFormatString="~/Payer/PayerMemberInfo.aspx?MEMBERID={0}&sid=000&POLICYNO={1}" Target="_blank"/>
 </Columns>
 </asp:GridView>
 <br />
 <input type="hidden" id="HidTarget" runat="server" />
<div style="text-align: center;"> 
 <asp:Button Text="Close" runat="server" ID="BtnClose" CssClass="formbutton" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="HidTarget" BehaviorID="MPE1" 
 PopupControlID="PanelCardData" CancelControlID="BtnClose" X="300" Y="300" PopupDragHandleControlID="PanelCardData" /> 
 
  <asp:Panel ID="PanelFieldVisit" runat="server" Style="display: none; width:700px;" CssClass="modalPopup"> 
 <div class="headerContent1"> 
 Field Doctor Visit
 </div>
 <br />  
 <table class="content" style="width:100%">
 <tr>
 <td  class="contentField" style="width:22%">Assigned Field Doctor<sup>*</sup></td>
 <td><asp:DropDownList ID="DdlFieldDoc" runat="server"> </asp:DropDownList></td>
 </tr>
 <tr>
 <td class="contentField">Remarks<sup>*</sup></td>
 <td><asp:TextBox id="TxtFieldRemarks" runat="server" MaxLength="1000" Width="100%"></asp:TextBox> </td>
 </tr>
 </table>
 
   <br />
 <input type="hidden" id="Hidden1" runat="server" />
 <div style="text-align: center;"> 
 <asp:Button Text="Submit" runat="server" ID="BtnSubmitVisit" CssClass="formbutton" OnClientClick="return ValidateFieldDoc();" OnClick="BtnSubmitVisit_Click" /> &nbsp; 
 <asp:Button Text="Cancel" runat="server" ID="BtnCancel" CssClass="formbutton" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender2" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="Hidden1" BehaviorID="MPE2"  RepositionMode="None" 
 PopupControlID="PanelFieldVisit" CancelControlID="BtnCancel" PopupDragHandleControlID="PanelFieldVisit" /> 
 
  <asp:Panel ID="PanelM_and_M" runat="server" Style="display: none; width:700px;" CssClass="modalPopup"> 
 <div class="headerContent1"> 
  M & M Details
 </div>
 <br />  
 <table class="content" style="width:100%">
 <tr>
 <td class="contentField">Remarks<sup>*</sup></td>
 <td><asp:TextBox id="txtM_and_M_Remarks" runat="server" MaxLength="2000" Width="98%" TextMode="MultiLine"></asp:TextBox> </td>
 </tr>
 </table>
 
   <br />
 <input type="hidden" id="Hidden2" runat="server" />
 <div style="text-align: center;"> 
 <asp:Button Text="Submit" runat="server" ID="btnMM_Submit" CssClass="formbutton" OnClientClick="return ValidateMoveTo_MM();" OnClick="btnMM_Submit_Click" /> &nbsp; 
 <asp:Button Text="Cancel" runat="server" ID="btnMM_Cancel" CssClass="formbutton" />
 </div> 
 </asp:Panel> 
 <ajaxToolkit:ModalPopupExtender ID="ModalPopupExtender3" runat="server" BackgroundCssClass="modalBackground" 
 TargetControlID="Hidden2" BehaviorID="MPE3"  RepositionMode="None" 
 PopupControlID="PanelM_and_M" CancelControlID="btnMM_Cancel" PopupDragHandleControlID="PanelM_and_M" /> 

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
		<input  type="hidden" id="hidenrolled" runat="server" />
    </div>
    </asp:Panel>
    <ajaxToolkit:ModalPopupExtender ID="ModalPopupSave" runat="server" BackgroundCssClass="modalBackground"
    TargetControlID="hidenrolled" BehaviorID="MPsave" RepositionMode="None"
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
 
 <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="UpdatePanel1" >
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

