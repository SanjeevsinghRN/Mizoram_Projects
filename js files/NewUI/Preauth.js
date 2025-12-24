function NumValidate(eventRef) {
    var keyCode = (eventRef.which) ? eventRef.which : (window.event) ? window.event.keyCode : -1;
    var returnValue = false;
    if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8))
        returnValue = true;
    if (navigator.appName.indexOf('Microsoft') != -1)
        window.event.returnValue = returnValue;
    return returnValue;
}

function SelectAllCheckboxes(ControlId, chekbox) {
    if ($("#" + chekbox.id).is(":checked")) {
        $("#" + $("[id$=" + ControlId + "]")[0].id + ' input[type="checkbox"]').attr('checked', 'checked');
    }
    else {
        $("#" + $("[id$=" + ControlId + "]")[0].id + ' input[type="checkbox"]').removeAttr('checked');
    }
}

function UnCheckAllCheckboxes(ControlId) {
    $("#" + $.clientID(ControlId).attr('id') + ' input[type="checkbox"]').removeAttr('checked');
}

function UnSelectAllRadio(ControlId) {
    $("#" + $.clientID(ControlId).attr('id') + ' input[type="radio"]').removeAttr('checked');
}

function SingleRadiobtnSelect(ControlId, rdbtn) {
    $("#" + $("[id$=" + ControlId + "]")[0].id + ' input[type="radio"]').removeAttr('checked');
    $('#' + rdbtn.id).attr('checked', 'checked');
}

function validate_checkbox(rdo) {
    all = document.getElementsByTagName("input");
    count = 0;

    for (i = 1; i < all.length; i++) {

        if (all[i].type == "radio") {

            if (all[i].checked == true) {
                count++;
            }
        }
    }

    if (count > 1) {
        for (i = 1; i < all.length; i++) {
            if (all[i].type == "radio") {
                all[i].checked = false;
            }
        }
    }
    if (count != 0) {
        rdo.checked = true;
    }

}

function Confirming() {
    var x = confirm("Are you sure to Delete the selected Attachment?");
    if (x == false) {
        return false;
    }
    return true;
}

//copay
function SetCopayType(type) {
    document.getElementById('<%=TxtHidCoPayType.ClientID %>').value = type;
}
//function showHideCoPayment(type) {
//    var rdocontrol = document.getElementById('<%=rbCopayType.ClientID%>');
//    var rdo = rdocontrol.getElementsByTagName("input");

//    if (document.getElementById('<%=TxtCopayPercent.ClientID %>')) {
//        if (type == "Yes") {
//            document.getElementById('<%=TxtCopayPercent.ClientID %>').disabled = false;
//            for (j = 0; j < rdo.length; j++) {
//                rdo[j].disabled = false;
//            }

//        }
//        else {
//            document.getElementById('<%=TxtCopayPercent.ClientID %>').disabled = true;
//            for (j = 0; j < rdo.length; j++) {
//                rdo[j].disabled = true;
//                if (rdo[j].checked) {
//                    rdo[j].checked = false;
//                }
//            }
//            document.getElementById('<%=TxtHidCoPayType.ClientID %>').value = "";
//            document.getElementById('<%=TxtCopayPercent.ClientID %>').value = "";
//            document.getElementById('<%=txtHidAbsValue.ClientID %>').value = "";
//            document.getElementById('<%=LblAbsValue.ClientID %>').innerHTML = "";
//        }
//        document.getElementById('<%=TxtHidCopayment.ClientID %>').value = type;
//    }
//}
//copay end
//Convert in to word Start
function ConvertNumToWords(input) {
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

    store = new Array(9); // store output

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
    return numName;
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
        case '4': n = " Forty "; break;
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
//Convert into word End

function getPolicydetails(id) {
    try {
        $('#' + id).click();
        return false;
    }
    catch (err) {
        alert("Preatuh/getPolicydetails Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function callbuttonclick(id) {
    try {
        $.clientID("divprogress").show();
        $('#' + id).click();
        return false;
    }
    catch (err) {
        alert("Preatuh/callbuttonclick Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}

function ShowValidationtabPA(tab) {
    try {
        if (tab == '1') {
            $('#valid').hide();
            if ($('#HidValidationType').val() != '0')
                $('#a_validation').show();
            else
                $('#a_validation').hide();
        }
        else if (tab == '3') {
            $('#valid').hide();
            if ($('#HidValidationType').val() != '0')
                $('#a_validation').show();
            else
                $('#a_validation').hide();
        }
        else {
            $('#valid').show();
        }
        

    } catch (err) {
        alert("Preatuh/ShowValidationtabPA Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function preauthtarrifSelected(source, eventArgs) {
    var txtid = source.get_element().id;
    var v = eventArgs.get_value().split("~");
    if (v.length > 0) {
        if (CheckDuplicate(v[1])) {
            $.clientID("hdntariff1code").val(v[1]);
            $.clientID("HdnProviderTariff1Code").val(v[0]);
            $.clientID("txtTariff1_Amt").val(v[2]);
            $.clientID("hdntarifftye").val(v[3]);
            $.clientID("hdnmappingid").val(v[4]);
            if ($.clientID('txttcost').val() != '') {
                if (confirm("Bill amount will be overwritten. Are you wanted to proceed?")) {
                    $.clientID("txttcost").val(v[2]);
                }
            }
            else {
                $.clientID("txttcost").val(v[2]);
            }
        }
        else {
            $.clientID("txtTariff1_Amt").val('');
            $.clientID("txt_Tariff").val('');
            alert("Selected tariff/procedure is already added.");
        }
    }
    $.clientID("btnTariffSelect").click();
}

function preauthtarrifSelected_1(source, eventArgs) {
    var $elementID = source.get_element().id;
    $elementTr = $("#" + $elementID).closest("tr");
    $elementTxtRate = $elementTr.find("td input.PutValueInTextBox");
    $elementtxtTariffName = $elementTr.find("td input.txtTariffName");
    var v = eventArgs.get_value().split("~");
    if (v.length > 0) {
        if (CheckDuplicate(v[1])) {
            $elementTr.find('[id$="hdntariff1code_1"]').val(v[1]);
            $elementTr.find('[id$="HdnProviderTariff1Code_1"]').val(v[0]);
            $elementTr.find('[id$="hdntarifftye_1"]').val(v[3]);
            $elementTr.find('[id$="hdnmappingid_1"]').val(v[4]);

            //if ($elementTxtRate.val() != '') {
            //    if (confirm("Bill amount will be overwritten. Are you wanted to proceed?")) {
            //        $elementTxtRate.val(v[2])
            //    }
            //}
            //else {
            $elementTxtRate.val(v[2]);
            //}
        }
        else {
            $elementtxtTariffName.val('');
            $elementTxtRate.val('');
            alert("Selected tariff/procedure is already added.");
        }
    }
    $.clientID("btnTariffSelect").click();
}

function CheckDuplicate(Checkid) {
    var matchCount = 0
    $(".GrdTariff tr").each(function (index, value) {
        if (index != 0) {
            var $tariffId = $(this).find('[id$="hdntariff1code_1"]').val();
            if (Checkid == $tariffId) {
                matchCount++;
            }
        }
    });
    var $singleTariffValue = $.clientID("hdntariff1code").val();
    if (Checkid == $singleTariffValue) {
        matchCount++;
    }
    if (matchCount > 0) return false; else return true;
}


function preauthtxt_Tariff_Onchange(from) {
    try {
        //document.getElementById('hdntariffcode').value = 0;   
        if (from == "div") {
            var text = $.clientID("txt_Tariff").val();
            if (text.length == 0) {
                $.clientID("hidebutton").click();
            }
            else {
                $.clientID("btnTariffSelect").click();
            }
        }

        if (from == "main") {
            var text = document.getElementById('txttariffmain').value;
            if (text.length == 0) {
                $.clientID("#hidebutton").click();
            }
            else {
                $.clientID("#btnTariffSelect").click();
            }
        }
    }
    catch (err) {
        alert("claimsv3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function rateoverwritten() {
    if ($.clientID("hdnchecktariff").val() == 'Y') {
        if ($.clientID('ctl00_CPB_txttcost').val().trim() != '') {
            $.clientID("hdnchecktariff").val(confirm("Bill amount will be overwritten. Are you wanted to proceed?"));
        }
        else {
            $.clientID("hdnchecktariff").val('true');
        }
    }
}
function setoverwrittenflag() {
    $.clientID("hdnchecktariff").val('Y');
}


function setReasonForDelayTooltip() {
    $("#ddlReasonFrDelay").attr("title", $("#ddlReasonFrDelay option:selected").text());
}
function ProviderStatus() {

    try {
        if ($.clientID('hidisDualEntity').val() == "1") {
            $.clientID("BtnProviderStatusdual").click();
        }
        if (document.getElementById('RadioButtonList1').value != 'Final Enhancement') {
            $.clientID("lblProvisonalTreatment").text("Provisional Treatment");
            $.clientID("LblProvisionalDiagnosis").text("Provisional Diagnosis");
            $.clientID("BtnProviderStatus").click();
        }
        if ($("#RadioButtonList1 option:selected").text() == "ENHANCE - QUERY REPLIED") {

            $.clientID("lblProvisonalTreatment").text("Final Treatment");
            $.clientID("LblProvisionalDiagnosis").text("Final Diagnosis");
        }

        if (parseInt($("#hdnIsProviderEnabledForDelayReason").val()) == 1 && document.getElementById('RadioButtonList1').value == 'INFO SUBMITTED') {
            $(".divReasonFrDelayContainer").css("display", "block");
            $("#ddlReasonFrDelay").attr("title", $("#ddlReasonFrDelay option:selected").text());
        }
        else {
            $(".divReasonFrDelayContainer").css("display", "none"); $("#ddlReasonFrDelay").removeAttr("title");
        }
        if (document.getElementById('RadioButtonList1').value == 'Final Enhancement')
        {
            var d = new Date();
            var date = d.getDate();
            var month = d.getMonth() + 1;
            var year = d.getFullYear();
            $.clientID("txtToDate").val((date < 10 ? '0' : '') + date + '/' + (month < 10 ? '0' : '') + month + '/' + year);
            $.clientID("BtnProviderStatus").click();
            return true;
        }
        else if (document.getElementById('RadioButtonList1').value == 'CLAIM SUBMIT') {
            var d = new Date();
            var date = d.getDate();
            var month = d.getMonth() + 1;
            var year = d.getFullYear();
            //$.clientID("txtToDate").val((date < 10 ? '0' : '') + date + '/' + (month < 10 ? '0' : '') + month + '/' + year);
            $.clientID("BtnProviderStatus").click();
            return true;
        }
        else if (document.getElementById('RadioButtonList1').value.toUpperCase() == 'ENHANCE' && ($("#RadioButtonList1 :selected").text().toUpperCase() == "ENHANCE-INTERIM" ||
            $("#RadioButtonList1 :selected").text().toUpperCase() == "ENHANCE - INTERIM"))
        {
            // var result = confirm("Is it a DISCHARGE Case?");
            if ($.clientID('hdnEnhance_WF').val() == "Y")
            {
                CustomConfirm("Is it a DISCHARGE Case?", null);
            }
            document.getElementById('txttcost').value = "";
           
            //return result = confirm_YesORNo(this);
            //var result = document.getElementById('hdnconfiryesno').value;
            
            //if (result=='Yes')
            //{
            //    $.clientID('RadioButtonList1').val('Final Enhancement');
            //    var d = new Date();
            //    var date = d.getDate();
            //    var month = d.getMonth() + 1;
            //    var year = d.getFullYear();
            //    $.clientID("txtToDate").val((date < 10 ? '0' : '') + date + '/' + (month < 10 ? '0' : '') + month + '/' + year);
            //    $.clientID("BtnProviderStatus").click();
               
            //    return true;
            //}
            //else
            //{
            //    $.clientID("txttcost").val('');
            //    document.getElementById('DDL_EnhanceType').value = 'Interim';
            //    return false;
            //}
            
        }
        else
        {
            document.getElementById('DDL_EnhanceType').value = 'Interim';
            return false;
        }
        
    }
    catch (err)
    {
        alert("Preauth/ProviderStatus Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }


}

function CustomConfirm(message, callback) {

    $('#confirm').modal({
        closeHTML: "<a href='#' title='Close' class='modal-close'>x</a>",
        position: ["20%", ],
        overlayId: 'confirm-overlay',
        containerId: 'confirm-container',
        onShow: function (dialog) {
            var modal = this;

            $('.message', dialog.data[0]).val(message);

            // if the user clicks "yes"
            $('.yes', dialog.data[0]).click(function () {
                // call the callback
                if ($.isFunction(callback)) {
                    callback.apply();
                }
                // close the dialog

                modal.close(); // or $.modal.close();
            }

            );
        }
    });

}
function confirm_YesORNo(arg)
{
    if (arg == 'Yes')
    {
        $.clientID('RadioButtonList1').val('Final Enhancement');
        var d = new Date();
        var date = d.getDate();
        var month = d.getMonth() + 1;
        var year = d.getFullYear();
        $.clientID("txtToDate").val((date < 10 ? '0' : '') + date + '/' + (month < 10 ? '0' : '') + month + '/' + year);
        $.clientID("BtnProviderStatus").click();
    }
    else
    {
        $.clientID("lblProvisonalTreatment").text("Provisional Treatment");
        $.clientID("LblProvisionalDiagnosis").text("Provisional Diagnosis");
        $.clientID("txttcost").val('');
        document.getElementById('DDL_EnhanceType').value = 'Interim';
        return false;
    }
    
}

//Bugid:6607
function clickUploadCtrl1(id) {
    try {
        //$.clientID("divprogress").show();
        $('#' + $.clientID(id).attr('id') + ' [type="file"]').click();
        return false;
    }
    catch (err) {
        alert("Preauth_New_v3.js Line No:\n" + err.lineNumber + "\n\n" + "Error Msg:\n" + err.message + "\n\n");
    }
}
function displayCompletedmsg1() {
    $("#divprogress").hide();
    $("#btnupdoc").click();
}
function displayFileCompletedmsg1() {
    //$("#divprogress").hide();
    $("#divprogressPreauth").hide();
    $("#btnupFile1").click();
}
function displayFileCompletedmsg2() {
    $("#divprogressPreauth").hide();
    $("#btnupFile2").click();
}
function displayFileCompletedmsg3() {
    $("#divprogressPreauth").hide();
    $("#btnupFile3").click();
}
function displayFileCompletedmsg4() {
    $("#divprogressPreauth").hide();
    $("#btnupFile4").click();
}
function displayFileCompletedmsg5() {
    $("#divprogressPreauth").hide();
    $("#btnupFile5").click();
}


function displayFileCompletedmsg6() {
    $("#divprogressPreauth").hide();
    $("#btnupFile6").click();
}
function displayFileCompletedmsg7() {
    $("#divprogressPreauth").hide();
    $("#btnupFile7").click();
}
function displayFileCompletedmsg8() {
    $("#divprogressPreauth").hide();
    $("#btnupFile8").click();
}
function displayFileCompletedmsg9() {
    $("#divprogressPreauth").hide();
    $("#btnupFile9").click();
}
function displayFileCompletedmsg10() {
    $("#divprogressPreauth").hide();
    $("#btnupFile10").click();
}

function displayFileCompletedmsg11() {
    $("#divprogressPreauth").hide();
    $("#btnupFile11").click();
}
function displayFileCompletedmsg12() {
    $("#divprogressPreauth").hide();
    $("#btnupFile12").click();
}
function displayFileCompletedmsg13() {
    $("#divprogressPreauth").hide();
    $("#btnupFile13").click();
}
function displayFileCompletedmsg14() {
    $("#divprogressPreauth").hide();
    $("#btnupFile14").click();
}
function displayFileCompletedmsg15() {
    $("#divprogressPreauth").hide();
    $("#btnupFile15").click();
}


function displayFileCompletedmsg16() {
    $("#divprogressPreauth").hide();
    $("#btnupFile16").click();
}
function displayFileCompletedmsg17() {
    $("#divprogressPreauth").hide();
    $("#btnupFile17").click();
}
function displayFileCompletedmsg18() {
    $("#divprogressPreauth").hide();
    $("#btnupFile18").click();
}
function displayFileCompletedmsg19() {
    $("#divprogressPreauth").hide();
    $("#btnupFile19").click();
}
function displayFileCompletedmsg20() {
    $("#divprogressPreauth").hide();
    $("#btnupFile20").click();
}

function displayUploadStart1() {
    $("#divprogressPreauth").show();
}

function displayUploadError1() {
    alert("Upload Failed");
}

//AjaxFile Upload changes

function FileProgress() {
    $("#divFileProgress").hide();
}
function UploadButtonClick() {
    $(document).ready(function () {
        $("#btnAttachUpload").click();
    });
}
function UploadMoreAttachButtonClick() {
    $(document).ready(function () {
        $("#btnMoreAttachUpload").click();
    });
}
function UploadStarted() {
    $.clientID('divAjaxProgress').show();
}
function EnableFile(obj) {
    $('#' + obj + ' input:file ').prop('disabled', false);
}
function UploadCompleted() {
    $.clientID('divAjaxProgress').hide();
}
function UploadFailMsg() {
   
    $.clientID('divAjaxProgress').hide();
    alert("Upload Failed");
}
function showloader() {
    $.clientID('divprogress').show();
}
function showConf() {
    var role = $.clientID('role').val();
    if (role != '110') {
        $.clientID('AggConf').show();
    }
    else {
        $.clientID('btnsubmit').click();
    }
}

function Hide() {
    $.clientID('AggConf').hide();
    $.clientID('divprogress').show();
}



function UploadbtnviewClick() {
    $("#divAjaxProgress").hide();
    $("#btnview").click();
}




